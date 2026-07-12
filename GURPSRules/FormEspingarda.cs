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

namespace GURPSRules
{
    public partial class FormEspingarda : Form
    {
        decimal disparos = 0, municao = 0;
        decimal meioDano = 0, distancia = 0, max = 0;
        decimal mult = 0, velocidade = 0, rco = 1, acertos = 0, prec = 0;
        decimal rd = 0, margem = 0;
        String dano = "";

        String arquivo = null;
        DataSet ds;
        NumberFormatInfo nfi = new NumberFormatInfo();

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                int rowIndex = dgv.SelectedRows[0].Index;

                dano = dgv.Rows[rowIndex].Cells["Dano"].Value.ToString(); // Tem que ser chamado antes de executar os numericupdowns
                nudDisparos.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["CdT"].Value.ToString().Split('x')[0]);
                nudMunicao.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["CdT"].Value.ToString().Split('x')[1]);
                nudRco.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["RCO"].Value);
                nudMeioDano.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["Alcance"].Value.ToString().Split('/')[0]);
                nudMax.Value = Convert.ToDecimal(dgv.Rows[rowIndex].Cells["Alcance"].Value.ToString().Split('/')[1]);
            }
        }

        private void ckAlvoImovel_CheckedChanged(object sender, EventArgs e)
        {
            nudDisparos_ValueChanged(null, null);
        }

        public FormEspingarda()
        {
            InitializeComponent();

            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            arquivo = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);

            GetData();

            nudDisparos_ValueChanged(null, null);
        }

        private void GetData()
        {
            String db, sql;

            db = "ArmasFogoFeixe";
            sql = "Conjunto LIKE '%Espingarda%'";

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


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void nudDisparos_ValueChanged(object sender, EventArgs e)
        {
            meioDano = nudMeioDano.Value;

            max = nudMax.Value;
            nudMeioDano.Maximum = max;

            lblCdTEfetiva.Text = "CdT Efetiva: " + nudDisparos.Value * nudMunicao.Value;

            distancia = nudDistancia.Value;

            rd = nudRd.Value;

            velocidade = nudVelocidade.Value;

            rco = nudRco.Value;

            margem = nudMargemSucesso.Value;

            nudDistancia.Maximum = nudMax.Value + 1; // Distancia maxima permitida = Dano Max + 1 (para fins educativos)

            int redutor = (int)Gurps.RedutorVelocidadeDistancia(nudDistancia.Value + nudVelocidade.Value);
            Gurps.TrataLabel(redutor, lblRedutor);

            int bonus = Gurps.bonusTiros(disparos);
            if (bonus > 0)
                lblBonus.Text = "+" + bonus;
            else if (bonus == 0)
                lblBonus.Text = "0";
            lblCalculoRolagem.Text = "NH +" + bonus + " " + redutor + " + outros modificadores";

            if (distancia > (meioDano / 10))
            {
                disparos = nudDisparos.Value * nudMunicao.Value;
                mult = 1;
            }
            else
            {
                disparos = nudDisparos.Value;
                mult = Math.Floor(nudMunicao.Value / 2);
                rd = rd * mult;
            }
            lblMultProximidade.Text = mult.ToString();
            lblRd.Text = rd.ToString();

            if (ckAlvoImovel.Checked == false)
            {
                acertos = Math.Floor((margem / rco) + 1);

                if (acertos > disparos) acertos = disparos;
            }
            else // Checar essa parte
            {
                if (margem >= rco)
                {
                    acertos = disparos;
                }
                else
                {
                    acertos = Math.Truncate((Math.Ceiling(disparos / 2)));
                }
            }

            if (mult == 1)
                lblAcertos.Text = acertos + " projéteis acertados";
            else
                lblAcertos.Text = acertos + " cartuchos acertados, mas a RD do alvo torna-se igual a " + rd;

            lblDano.Text = modificarNotacao(dano, acertos * mult);
        }
        private string modificarNotacao(string input, decimal multiplier)
        {
            // Regex para capturar o formato "nd+n", "nd-n" ou "nd"
            Regex regex = new Regex(@"(\d+)d([+-]?)(\d*)");
            Match match = regex.Match(input);

            if (match.Success)
            {
                int diceCount = int.Parse(match.Groups[1].Value); // Número de dados 'n'
                string operatorPart = match.Groups[2].Value; // '+' ou '-' ou vazio
                string numberPart = match.Groups[3].Value; // Parte numérica 'n' ou vazio

                // Multiplicando o número de dados pelo valor do NumericUpDown
                int modifiedDiceCount = (int)(diceCount * multiplier);

                // Verifica se há uma parte numérica após o operador e aplica a multiplicação, se necessário
                if (string.IsNullOrEmpty(numberPart))
                {
                    // Apenas 'nd', retorna a quantidade de dados multiplicada
                    return $"{modifiedDiceCount}d";
                }
                else
                {
                    // Multiplicando o número após o operador pelo valor do NumericUpDown
                    int modifiedNumber = (int)(int.Parse(numberPart) * multiplier);
                    return $"{modifiedDiceCount}d{operatorPart}{modifiedNumber}";
                }
            }
            else
            {
                return "Formato inválido!";
            }
        }

    }
}
