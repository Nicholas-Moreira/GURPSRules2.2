using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;

/*
 * 
rco 1 -> margem de sucesso 0, 1, 2, 3, 4, 5, 6, 7, 8, 9...
rco 2 -> margem de sucesso 0 1, 2 3, 4 5, 6 7, 8 9...
rco 3 -> margem de sucesso 0 1 2, 3 4 5, 6 7 8, 9 10 11...

27 tiros com margem de sucesso 4 e...

com rco 1 -> 5 tiros	4/1 + 1 = 5
com rco 2 -> 3 tiros	4/2 + 1 = 3
com rco 3 -> 2 tiros	4/3 + 1 = 2

27 tiros com margem de sucesso 5 e...

com rco 1 -> 6 tiros	5/1 + 1 = 6
com rco 2 -> 3 tiros	5/2 + 1 = 3
com rco 3 -> 2 tiros	5/3 + 1 = 2

27 tiros com margem de sucesso 6 e...

com rco 1 -> 7 tiros	6/1 + 1 = 7
com rco 2 -> 4 tiros	6/2 + 1 = 4
com rco 3 -> 3 tiros	6/3 + 1 = 3 * 
 */

namespace GURPSRules
{
    public partial class FormFogoContinuo : Form
    {
        String arquivo = null;
        DataSet ds;
        NumberFormatInfo nfi = new NumberFormatInfo();
        Boolean auto = false;

        public FormFogoContinuo()
        {
            InitializeComponent();

            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            arquivo = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);

            GetData();
        }
        private void GetData()
        {
            String db, sql;

            db = "ArmasFogoFeixe";
            sql = "Conjunto LIKE '%Armas de Fogo%' AND CdT NOT LIKE '%x%' AND CdT NOT LIKE '%X%' AND CdT > '1'";

            try
            {
                DataRow[] resultado = ds.Tables[db].Select(sql);

                if (resultado.Length > 0)
                {
                    DataTable dataTableFiltrado = new DataTable();

                    dataTableFiltrado.Columns.Add("Nome", typeof(string));
                    dataTableFiltrado.Columns.Add("Dano", typeof(string));
                    dataTableFiltrado.Columns.Add("Tipo", typeof(string));
                    dataTableFiltrado.Columns.Add("Alcance", typeof(string));
                    dataTableFiltrado.Columns.Add("Prec", typeof(string));
                    dataTableFiltrado.Columns.Add("CdT", typeof(string));
                    dataTableFiltrado.Columns.Add("Tiros", typeof(string));
                    dataTableFiltrado.Columns.Add("STMin", typeof(string));
                    dataTableFiltrado.Columns.Add("Mag", typeof(string));
                    dataTableFiltrado.Columns.Add("RCO", typeof(string));
                    dataTableFiltrado.Columns.Add("Mauf", typeof(string));

                    foreach (DataRow row in resultado)
                    {
                        dataTableFiltrado.Rows.Add(row["Nome"], row["Dano"], row["Tipo"], row["Alcance"], row["Prec"], row["CdT"], row["Tiros"], row["STMin"], row["Mag"], row["RCO"], row["Mauf"]);
                    }

                    dgv.DataSource = dataTableFiltrado;
                    dgv.Rows[0].Selected = true;
                }

            }
            catch { }
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            auto = false;
            if (dgv.SelectedRows.Count > 0)
            {
                int rowIndex = dgv.SelectedRows[0].Index;

                String cdt = dgv.Rows[rowIndex].Cells["CdT"].Value.ToString();
                if (cdt.Contains("x"))
                {
                    nudCdt.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["CdT"].Value.ToString().Split('x')[0]);
                }
                else if (cdt.Contains("!")) // Só possui modo totalmente automatico, com CdT mínima igual a 1/4 da listada, arr. para cima
                {
                    nudCdt.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["CdT"].Value.ToString().Split('!')[0]);
                    nudDisparos.Minimum = Math.Floor(nudCdt.Value/4);
                    auto = true;
                }
                else
                    nudCdt.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["CdT"].Value);

                nudRco.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["RCO"].Value);
            }
        }
        private void nudCdt_ValueChanged(object sender, EventArgs e)
        {
            if (nudCdt.Value >= 2)
            {
                gbAtaque.Enabled = true;

                if (nudCdt.Value < 5)
                {
                    nudAlvos.Value = 1;
                    nudAlvos.Visible = false;
                    nudDistancias.Value = 0;
                    nudDistancias.Visible = false;
                    lblDescAlvos.Visible = false;
                }
                else
                {
                    nudAlvos.Value = 1;
                    nudAlvos.Visible = true;
                    nudDistancias.Value = 0;
                    nudDistancias.Visible = true;
                    lblDescAlvos.Visible = true;
                }
            }
            else
            {
                gbAtaque.Enabled = false;
                nudDisparos.Value = nudDisparos.Minimum;
                lblBonus.Text = "0";
            }

            if (nudCdt.Value >= 5)
            {
                lblExplicacaoCdt.Text = "Você pode atacar com Fogo Contínuo, disparando " + nudCdt.Value + " tiros por ataque em 1 ou vários alvos, ou usar Fogo de Retenção (MB.407)";
            }
            else
            {
                lblExplicacaoCdt.Text = "Você pode atacar com Fogo Contínuo, disparando " + nudCdt.Value + " tiros por ataque, porém em apenas um alvo por turno";
            }

            if (auto == true) lblExplicacaoCdt.Text = "Arma totalmente automática! " + lblExplicacaoCdt.Text;

            nudDisparos.Maximum = nudCdt.Value;
            nudDisparos.Value = nudCdt.Value;
            nudAlvos.Maximum = nudCdt.Value;

            nudDisparos.Maximum = nudCdt.Value;

            int bonus = Gurps.bonusTiros(nudDisparos.Value);
            if (bonus > 0)
                lblBonus.Text = "+" + bonus + " na jogada de ataque";
            else
                lblBonus.Text = "Sem bônus na jogada de ataque";

            if (nudCdt.Value > 4)
            {
                if (nudCdt.Value < 10)
                    lblExpRetencao.Text = "Escolha uma área de 2 hexes e execute Ataque Total (Fogo de Retenção), informando a\nquantidade de disparos em cada hex";
                else
                    lblExpRetencao.Text = "Escolha uma área de 2 ou mais hexes adjacentes e execute Ataque Total (Fogo de Retenção),\ninformando a quantidade de disparos em cada hex (mínimo de 5 tiros em cada)";

                gbRequisitos.Enabled = true;
                int NHEfetivo = 0;

                if (ckTripe.Checked == true)
                {
                    NHEfetivo = 8;
                }
                else
                {
                    NHEfetivo = 6;
                }

                if (nudDisparos.Value < 2)
                {
                    lblExecucao.Text = "Para executar Fogo de Retenção é necessário disparar ao menos um tiro por hex coberto";
                }
                else
                {
                    lblExecucao.Text = "Role para atacar qualquer alvo — amigo ou inimigo — que entrar na área protegida, ou numa margem de 1 hex para cada lado de uma linha imaginária traçada entre o personagem e o centro da área protegida. Todos os modificadores de ataque se aplicam.\nAtenção: O NH efetivo da maioria das armas não pode exceder " + (NHEfetivo + bonus);
                }
            }
            else
            {
                gbRequisitos.Enabled = false;

                lblExpRetencao.Text = "Não é possível atacar com Ataque Total (Fogo de Retenção) com CdT " + nudCdt.Value;

                lblExecucao.Text = "";
            }
        }

        private void nudTirosAtaque_ValueChanged(object sender, EventArgs e)
        {
            int bonus = Gurps.bonusTiros(nudDisparos.Value);
            if (bonus > 0)
                lblBonus.Text = "+" + bonus + " na jogada de ataque";
            else
                lblBonus.Text = "0 na jogada de ataque";

            if (nudAlvos.Value > 1)
            {
                ckAlvoImovel.Visible = false;
                pnDistancias.Visible = true;
                nudDistancias.Value = nudAlvos.Value - 1;
            }
            else
            {
                ckAlvoImovel.Visible = true;
                ckAlvoImovel.Checked = false;
                pnDistancias.Visible = false;
                nudDistancias.Value = 0;
            }

            nudDistancias_ValueChanged(null, null);
        }

        private void nudRolagem_ValueChanged(object sender, EventArgs e)
        {
            nudDistancias_ValueChanged(null, null);
        }

        private void nudDistancias_ValueChanged(object sender, EventArgs e)
        {
            int distancias = (int)nudDistancias.Value;
            int alvos = (int)nudAlvos.Value;
            int perdas = distancias - (alvos - 1);

            if (nudCdt.Value > 16)
                perdas = perdas * 2;

            if (perdas > (int)nudCdt.Value)
                perdas = (int)nudCdt.Value;

            if (ckAlvoImovel.Checked == false)
            {
                if (perdas > 1)
                    lblPerdidos.Text = "Serão perdidos " + perdas + " tiros nas transições entre os alvos";
                else if (perdas == 1)
                    lblPerdidos.Text = "Será perdido " + perdas + " tiro na transição entre os alvos";
                else
                    lblPerdidos.Text = "Nenhum tiro perdido";

                int restantes = (int)nudCdt.Value - perdas;

                if (alvos > 1)
                    if (restantes > 1)
                        lblPerdas.Text = "Você pode realizar até " + alvos + " rolagens de ataque neste turno, distribuindo seus " + restantes + " tiros entre elas";
                    else
                        lblPerdas.Text = "Você pode realizar apenas uma rolagem de ataque neste turno porque só possui 1 tiro, então escolha bem o alvo";
                else
                    if (restantes > 1)
                    lblPerdas.Text = "Você pode realizar apenas uma rolagem de ataque neste turno com seus " + restantes + " tiros";
                else
                    lblPerdas.Text = "Você pode realizar apenas uma rolagem de ataque neste turno com seus único tiro";

                if (alvos > 3)
                    lblRecuos.Text = "Execute o primeiro ataque com Rco " + nudRco.Value + ", o segundo com Rco " + (nudRco.Value + 1) + ", o terceiro com Rco " + (nudRco.Value + 2) + " e assim por diante";
                else if (alvos == 3)
                    lblRecuos.Text = "Execute o primeiro ataque com Rco " + nudRco.Value + ", o segundo com Rco " + (nudRco.Value + 1) + " e o terceiro com Rco " + (nudRco.Value + 2);
                else if (alvos == 2)
                    lblRecuos.Text = "Execute o primeiro ataque com Rco " + nudRco.Value + " e o segundo com Rco " + (nudRco.Value + 1);
                else if (alvos == 1)
                    lblRecuos.Text = "Execute seu ataque com Rco " + nudRco.Value;
            }
            else
            {
                decimal tiros = Math.Ceiling(nudDisparos.Value / 2);

                if (tiros > 1)
                {
                    lblPerdas.Text = "Execute apenas um ataque com Rco " + nudRco.Value + ". O sucesso na jogada indica que os " + tiros + " tiros atingiram o alvo";
                    lblRecuos.Text = "Se a margem de sucesso do ataque foi maior ou igual a " + nudRco.Value + ", todos os disparos atingiram o alvo";
                }
                else
                {
                    lblPerdas.Text = "Execute apenas um ataque com Rco " + nudRco.Value;
                }
            }
        }
    }
}
