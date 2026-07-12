using System;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.IO;
using Newtonsoft.Json;
using System.Globalization;

namespace GURPSRules
{
    public partial class FormTabelas : Form
    {
        String arquivo = null;
        DataSet ds;
        String db, sql, ordenador;
        double peso = 0;
        double custo = 0;
        bool loaded = false;

        NumberFormatInfo nfi = new NumberFormatInfo();

        public FormTabelas()
        {
            InitializeComponent();

            nfi.NumberGroupSeparator = ",";
            nfi.NumberDecimalSeparator = ".";
            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv.Parent = panel2;
            arquivo = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            tbProcura.Focus();

            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);
        }

        private void configuraModulo()
        {
                if (db == "ArmasMao")
                {
                    this.Text = "Armas de Mão";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Tipo LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "ArmasLAlcance")
                {
                    this.Text = "Armas de Longo Alcance";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Tipo LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "ArmasFogoFeixe")
                {
                    this.Text = "Armas de Fogo e Feixe (Lasers)";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Tipo LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "GranadasBombas")
                {
                    this.Text = "Granadas e Bombas";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Tipo LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "Escudos")
                {
                    this.Text = "Capas e Escudos";
                    sql = "Nome LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Indice";
                }
                else if (db == "Equipamentos")
                {
                    this.Text = "Equipamento de Campanha";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "Armaduras")
                {
                    this.Text = "Armaduras e Proteções";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR [Local] LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "Terrestres")
                {
                    this.Text = "Veículos Terrestres";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "Aereos")
                {
                    this.Text = "Veículos Aéreos";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "Aquaticos")
                {
                    this.Text = "Veículos Aquáticos";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Obs LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                    ordenador = "Conjunto";
                }
                else if (db == "Empregos")
                {
                    this.Text = "Empregos";
                    sql = "Conjunto LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR Requisitos LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                }
                else
                    this.Text = "ERRO";
        }

        private void GetData(string selectCommand)
        {
            try
            {
                DataRow[] resultado = ds.Tables[db].Select(selectCommand);
                if (resultado.Length > 0)
                {
                    dgv.DataSource = resultado.CopyToDataTable();
                    dgv.Columns[0].Visible = false;
                    if (db != "Empregos")
                        dgv.Sort(dgv.Columns[ordenador], ListSortDirection.Ascending);
                    lbl.Text = dgv.Rows.Count + " itens";
                    dgv.ClearSelection();
                }
                else
                {
                    MessageBox.Show("A busca não mostrou resultados.");
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Não consigo obter os dados!\n\n" + ex);
            }

        }

        private void FormPrincipal_Load(object sender, EventArgs e)
        {
            Left = Top = 0;
            Width = Screen.PrimaryScreen.WorkingArea.Width;
            Height = Screen.PrimaryScreen.WorkingArea.Height;
            tbProcura.Focus();
        }

        private void tbProcura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (tbProcura.Text.Length > 3)
                {
                    configuraModulo();
                    GetData(sql);
                    dgv.ClearSelection();
                }
                else if (tbProcura.Text.Length == 0)
                {
                    cbTabelas_SelectedIndexChanged(null, null);
                }
            }
        }

        // Metodo superrapido para saber se existem apenas digitos numa string, para fazer o CellFormatting ficar mais veloz!
        static bool IsDigitsOnly(string str)
        {
            foreach (char c in str)
            {
                if ((c > '0' && c <= '9') || c == '.')
                    return true;
            }

            return false;
        }
        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (IsDigitsOnly(e.Value.ToString()))
            {
                if (dgv.Columns[e.ColumnIndex].Name == "Custo")
                {
                    e.Value = String.Format("$ {0}", e.Value);
                }

                if (db == "Aereos" || db == "Aquaticos" || db == "Terrestres")
                {
                    if ((dgv.Columns[e.ColumnIndex].Name == "PcC") || (dgv.Columns[e.ColumnIndex].Name == "Carga"))
                    {
                        decimal valor = Convert.ToDecimal(e.Value.ToString().Replace('.', ','));
                        if (valor < 1)
                            e.Value = String.Format("{0:n0} Kg", valor*1000);
                        else
                            e.Value = String.Format("{0:n0} T", valor);
                    }

                    if (dgv.Columns[e.ColumnIndex].Name == "Estol") // Aereos
                    {
                        if (Convert.ToInt32(e.Value) > 0)
                            e.Value = String.Format("{0,0} m/s", e.Value);
                        else
                            e.Value = String.Format("Não", e.Value);
                    }

                    if (dgv.Columns[e.ColumnIndex].Name == "Calado") // Aquaticos
                    {
                        e.Value = String.Format("{0,0} m", e.Value);
                    }
                }
                else
                {
                    if ((dgv.Columns[e.ColumnIndex].Name == "Peso") || (dgv.Columns[e.ColumnIndex].Name == "PesoMun"))
                    {
                        e.Value = String.Format("{0:n0} Kg", e.Value);
                    }
                }
            }
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            peso = 0;
            custo = 0;

            if ((dgv.SelectedCells.Count > 0) && (loaded == true))
            {
                foreach (DataGridViewRow dr in dgv.SelectedRows)
                {
                    try
                    {
                        custo = custo + Convert.ToDouble(dr.Cells["Custo"].Value, nfi);
                    }
                    catch { }

                    try
                    {
                        peso = peso + Convert.ToDouble(dr.Cells["Peso"].Value.ToString().Split('/')[0], nfi);
                    }
                    catch { }
                }
            }
            lblSelecao.Text = "Seleção: " + String.Format("{0:n2} Kg", peso) + " (" + String.Format("$ {0:n2}", custo) + ")";
          
        }

        private void dgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            loaded = true;
        }

        private void cbTabelas_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbProcura.Text = "";

            if (tbProcura.Enabled == false) tbProcura.Enabled = true;

            if (cbTabelas.SelectedIndex == 0) db = "ArmasMao";
            else if (cbTabelas.SelectedIndex == 1) db = "ArmasFogoFeixe";
            else if (cbTabelas.SelectedIndex == 2) db = "ArmasLAlcance";
            else if (cbTabelas.SelectedIndex == 3) db = "Armaduras";
            else if (cbTabelas.SelectedIndex == 4) db = "Escudos";
            else if (cbTabelas.SelectedIndex == 5) db = "GranadasBombas";
            else if (cbTabelas.SelectedIndex == 6) db = "Equipamentos";
            else if (cbTabelas.SelectedIndex == 7) db = "Terrestres";
            else if (cbTabelas.SelectedIndex == 8) db = "Aquaticos";
            else if (cbTabelas.SelectedIndex == 9) db = "Aereos";
            else if (cbTabelas.SelectedIndex == 10) db = "Empregos";
            else db = "";
            configuraModulo();
            if (File.Exists(arquivo))
            {
                GetData("");
            }
        }

        private void ckCores_CheckedChanged(object sender, EventArgs e)
        {

        }

    }
}
