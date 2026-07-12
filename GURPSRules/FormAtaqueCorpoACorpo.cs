using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using Newtonsoft.Json;
using System.Globalization;

namespace GURPSRules
{
    public partial class FormAtaqueCorpoACorpo : Form
    {
        String arquivo = null;
        DataSet ds;
        NumberFormatInfo nfi = new NumberFormatInfo();
        public FormAtaqueCorpoACorpo()
        {
            InitializeComponent();

            //dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            //dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.ScrollBars = ScrollBars.Vertical;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(0, dgv.ColumnHeadersDefaultCellStyle.Padding.Top, dgv.ColumnHeadersDefaultCellStyle.Padding.Right, dgv.ColumnHeadersDefaultCellStyle.Padding.Bottom);

            dgv.Font = new Font(dgv.Font.FontFamily, 7);

            arquivo = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);

            cbxParteCorpo.SelectedIndex = 9;
            cbxPosicao.SelectedIndex = 0;
            cbxVisibilidade.SelectedIndex = 0;
            cbxDistracao.SelectedIndex = 0;

            GetData();

            CalculaModificador();
        }

        private void GetData()
        {
            String db, sql;

            string pattern = "*";
            if (tbProcura.Text != "") pattern = tbProcura.Text;

            db = "ArmasMao";
            if (!ckCorporal.Checked)
                sql = "Nome LIKE '%" + pattern + "%'";
            else
                sql = "Nome LIKE '%" + pattern + "%' AND Alcance LIKE '%C%'";

            DataRow[] resultado = ds.Tables[db].Select(sql);

            if (resultado.Length > 0)
            {
                DataTable dataTableFiltrado = new DataTable();

                dataTableFiltrado.Columns.Add("Nome", typeof(string));
                dataTableFiltrado.Columns.Add("Tipo", typeof(string));
                dataTableFiltrado.Columns.Add("Alcance", typeof(string));
                dataTableFiltrado.Columns.Add("Aparar", typeof(string));
                dataTableFiltrado.Columns.Add("STMin", typeof(string));
                dataTableFiltrado.Columns.Add("Turnos", typeof(string));
                dataTableFiltrado.Columns.Add("Observações", typeof(string));

                foreach (DataRow row in resultado)
                {
                    string obs = "";
                    if (row["Alcance"].ToString().Contains("*"))
                    {
                        obs = "Exige Preparar p/ alterar Alcance. ";
                    }

                    if (row["Aparar"].ToString().Contains("E"))
                    {
                        obs = obs + "Arma de Esgrima. ";
                    }

                    if (row["Aparar"].ToString().Contains("D"))
                    {
                        obs = obs + "Desbalanceada. ";
                    }

                    if (row["Aparar"].ToString().Contains("Não"))
                    {
                        obs = obs + "Não pode ser usada para Aparar. ";
                    }

                    dataTableFiltrado.Rows.Add(row["Nome"], row["Tipo"], row["Alcance"], row["Aparar"], row["STmin"], row["Turnos"], obs);
                }

                dgv.DataSource = dataTableFiltrado;

                dgv.Columns[0].Width = 180;
                dgv.Columns[1].Width = 35;
                dgv.Columns[2].Width = 38;
                dgv.Columns[3].Width = 38;
                dgv.Columns[4].Width = 38;
                dgv.Columns[5].Width = 38;
                dgv.Columns[6].Width = 275;

                dgv.Rows[0].Selected = true;
            }
        }

        private void nudBDEscudo_ValueChanged(object sender, EventArgs e)
        {
            if ((sender as NumericUpDown).Name == "nudBDEscudo")
                lblBDEscudo.Text = (nudBDEscudo.Value * -1).ToString();
            else if ((sender as NumericUpDown).Name == "nudAtaqueEscudo")
                lblAtaqueEscudo.Text = "+" + nudAtaqueEscudo.Value;
            else if ((sender as NumericUpDown).Name == "nudST")
                lblSTMin.Text = (nudST.Value * -1).ToString();
            else if ((sender as NumericUpDown).Name == "nudEnganoso")
                lblEnganoso.Text = (nudEnganoso.Value * 2).ToString();
            else if ((sender as NumericUpDown).Name == "nudChoque")
                lblChoque.Text = (nudChoque.Value * -1).ToString();
            else if ((sender as NumericUpDown).Name == "nudAvaliar")
                lblAvaliar.Text = "+" + (nudAvaliar.Value).ToString();
            else if ((sender as NumericUpDown).Name == "nudAtribulacao")
                lblAtribulacao.Text = nudAtribulacao.Value.ToString();
            else if ((sender as NumericUpDown).Name == "nudGolpeRapido")
            {
                if (nudGolpeRapido.Value > 0)
                {
                    rbtnEsforcoAdicionalRajada.Text = "Rajada de Golpes (1-" + (nudGolpeRapido.Value + 1) + " PF)";
                    lblObs.Text = "Nota sobre Ataques Adicionais: É possível usar um AA para aplicar um Golpe Rápido apenas, e os demais ataques não sofrem modificação.";
                }
                else
                {
                    rbtnEsforcoAdicionalRajada.Text = "Rajada de Golpes";
                    lblObs.Text = "";

                    if (rbtnEsforcoAdicionalRajada.Checked)
                        rbtnSemEsforçoAdicional.Checked = true;
                }

                rbtnEsforcoAdicionalRajada_CheckedChanged(null, null);
            }

            CalculaModificador();
        }

        private void ckCombateCorporal_CheckedChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void cbxDistracao_TextChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void lblSTMin_TextChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void rbtnAtaqueCACComum_CheckedChanged(object sender, EventArgs e)
        {
            lblObs.Text = "";

            if (rbtnATDuploFinta.Checked)
                lblObs.Text = "A finta se aplica aos dois ataques para o próximo turno!";
            
            CalculaModificador();
        }

        private void nudTamanho_ValueChanged(object sender, EventArgs e)
        {
            decimal modMT = Gurps.RedutorTamanho(nudTamanho.Value, false);

            if (modMT >= 0)
                lblRedutorMT.Text = "+" + modMT;
            else
                lblRedutorMT.Text = modMT.ToString();
        }

        private void CalculaModificador()
        {
            int mod = 0;

            mod = mod + Gurps.PegaModCombobox(cbxParteCorpo);
            mod = mod + Gurps.PegaModCombobox(cbxPosicao);
            mod = mod + Gurps.PegaModCombobox(cbxVisibilidade);
            mod = mod + Gurps.PegaModCombobox(cbxDistracao);

            mod = mod + Convert.ToInt16(lblSTMin.Text);
            mod = mod + Convert.ToInt16(lblChoque.Text);
            mod = mod + Convert.ToInt16(lblRedutorMT.Text);
            mod = mod + Convert.ToInt16(lblAtribulacao.Text);
            mod = mod + Convert.ToInt16(lblAvaliar.Text);
            mod = mod + Convert.ToInt16(lblEnganoso.Text);
            mod = mod + Convert.ToInt16(lblBDEscudo.Text);
            mod = mod + Convert.ToInt16(lblGolpeRapido.Text.Split('/')[0]);
            mod = mod + Convert.ToInt16(lblAtaqueEscudo.Text);

            if (rbtnCACMontadoMontariaAtacou.Checked) mod = mod - 2;
            if (rbtnCACMontadoVelocidadeRelativa.Checked) mod = mod - 1;
            if (radioButton1.Checked) mod = mod + 2;
            if (radioButton2.Checked) mod = mod - 2;
            if (radioButton3.Checked) mod = mod + 1;
            if (radioButton4.Checked) mod = mod - 2;
            if (rbtnATDeterminado.Checked) mod = mod + 4;
            if (rbtnAvancarAtacar.Checked) mod = mod - 4;
            if (rbtnGolpeDesenfreado.Checked) mod = mod - 5;

            if (ckTelegrafico.Checked) mod = mod + 4;
            if (ckbxAgarrado.Checked) mod = mod - 4;
            if (ckbxPisoRuim.Checked) mod = mod - 2;
            if (ckbxEscudoGrande.Checked) mod = mod - 2;
            if (ckAtaqueCima.Checked) mod = mod - 2;
            if (ckEntrandoCombateCorporal.Checked) mod = mod - 2;

            if (ckAmbidestria.Checked)
            {
                Gurps.TrataLabel(mod, lblMod1ArmaMaoHabil);
                Gurps.TrataLabel(mod, lblMod1ArmaMaoInabil);
                Gurps.TrataLabel(mod - 4, lblMod2ArmasMaoHabil);
                Gurps.TrataLabel(mod - 4, lblMod2ArmasMaoInabil);
            }
            else
            {
                Gurps.TrataLabel(mod, lblMod1ArmaMaoHabil);
                Gurps.TrataLabel(mod - 4, lblMod1ArmaMaoInabil);
                Gurps.TrataLabel(mod - 4, lblMod2ArmasMaoHabil);
                Gurps.TrataLabel(mod - 8, lblMod2ArmasMaoInabil);
            }

        }

        private void rbtnEsforcoAdicionalRajada_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEsforcoAdicionalRajada.Checked)
            {
                if (nudGolpeRapido.Value == 0)
                    nudGolpeRapido.Value = 1;

                if (ckMestre.Checked == false)
                {
                    if (nudGolpeRapido.Value == 1)
                        lblGolpeRapido.Text = "-3/-3";
                    else if (nudGolpeRapido.Value == 2)
                        lblGolpeRapido.Text = "-6/-6/-6";
                    else if (nudGolpeRapido.Value == 3)
                        lblGolpeRapido.Text = "-9/-9/-9/-9";
                }
                else
                {
                    if (nudGolpeRapido.Value == 1)
                        lblGolpeRapido.Text = "-1/-1";
                    else if (nudGolpeRapido.Value == 2)
                        lblGolpeRapido.Text = "-3/-3/-3";
                    else if (nudGolpeRapido.Value == 3)
                        lblGolpeRapido.Text = "-4/-4/-4/-4";
                }
            }
            else
            {
                if (ckMestre.Checked == false)
                {
                    if (nudGolpeRapido.Value == 0)
                        lblGolpeRapido.Text = "0";
                    else if (nudGolpeRapido.Value == 1)
                        lblGolpeRapido.Text = "-6/-6";
                    else if (nudGolpeRapido.Value == 2)
                        lblGolpeRapido.Text = "-12/-12/-12";
                    else if (nudGolpeRapido.Value == 3)
                        lblGolpeRapido.Text = "-18/-18/-18/-18";
                }
                else
                {
                    if (nudGolpeRapido.Value == 0)
                        lblGolpeRapido.Text = "0";
                    else if (nudGolpeRapido.Value == 1)
                        lblGolpeRapido.Text = "-3/-3";
                    else if (nudGolpeRapido.Value == 2)
                        lblGolpeRapido.Text = "-6/-6/-6";
                    else if (nudGolpeRapido.Value == 3)
                        lblGolpeRapido.Text = "-9/-9/-9/-9";
                }
            }

            CalculaModificador();
        }

        private void ckMestre_CheckedChanged(object sender, EventArgs e)
        {
            rbtnEsforcoAdicionalRajada_CheckedChanged(null, null);

            CalculaModificador();
        }

        private void ckCorporal_CheckedChanged(object sender, EventArgs e)
        {
            GetData();

            if (ckCorporal.Checked)
            {
                ckEntrandoCombateCorporal.Enabled = true;
                lblObs.Text = "Em combate corporal só é possível atacar com armas de Alcance “C”, e é preciso teste de DX para preparar a arma ̶  em caso de fracasso, o preparo\nnão ocorreu. Se possuir “Sacar Rápido”, role DX e “Sacar Rápido” ̶  se fracassar no “Sacar Rápido”, a arma foi preparada normalmente mas gastou\numa manobra Preparar completa.";
            }
            else
            {
                ckEntrandoCombateCorporal.Enabled = false;
                lblObs.Text = "";
            }
        }

        private void tbProcura_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void rbtnSemEsforçoAdicional_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnEsforcoAdicionalRajada.Checked)
            {
                lblObs.Text = "Reduz pela metade a penalidade por Golpe Rápido gastando-se 1 PF por golpe. Esse bônus aumenta se o personagem tiver a vantagem “Treinado\npor um Mestre” ou “Mestre de Armas”!";
            }
            else if (rbtnEsforcoAdicionalPoderoso.Checked)
            {
                lblObs.Text = "Pode-se gastar 1 PF no ataque para receber o mesmo bônus de dano de um Ataque Total (Forte) sem sacrificar as Defesas Ativas.";

                if (rbtnATForte.Checked == false)
                    rbtnATForte.Checked = true;
            }
            else
            {
                lblObs.Text = "";
                rbtnATForte.Checked = false;
            }
        }

        private void ckAmbidestria_CheckedChanged(object sender, EventArgs e)
        {
            if (ckAmbidestria.Checked)
            {
                lblDescricao2Armas1.Text = "para uma mão, e";
                lblDescricao2Armas2.Text = "para a outra mão";
                lblATDuplo.Text = "0/0";
                lblFintaATDuplo.Text = "0/0";
            }
            else
            {
                lblDescricao2Armas1.Text = "para a mão hábil,";
                lblDescricao2Armas2.Text = "para a mão inábil";
                lblATDuplo.Text = "0/-4";
                lblFintaATDuplo.Text = "0/-4";
            }

            CalculaModificador();
        }

        private void ckEntrandoCombateCorporal_CheckedChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }
    }
}
