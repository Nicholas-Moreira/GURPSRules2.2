using ExtensionMethods;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormDanoEstrutural : Form
    {
        public decimal rd { get; private set; }
        public decimal pv { get; private set; }

        private readonly string[] categorias = new string[]
        {
            "Cabos e Cordas", "Barras, Hastes, Toras e Árvores", "Portas e Paredes (por 1 hexágono ou área de 1 m²)", "Construções"
        };

        public FormDanoEstrutural()
        {
            InitializeComponent();
            cbTipo.Items.AddRange(categorias);
            cbTipo.SelectedIndex = 2;
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string categoriaSelecionada = cbTipo.SelectedItem.ToString();
            var objetos = GurpsEstruturas.ListarObjetos()
                .Where(o => o.Categoria == categoriaSelecionada)
                .ToList();

            DataTable dt = new DataTable();
            dt.Columns.Add("Objeto");
            dt.Columns.Add("RD");
            dt.Columns.Add("PV");
            dt.Columns.Add("Observações");

            foreach (var obj in objetos)
            {
                string rdStr = obj.RD.ToString();
                if (obj.Observacoes != null && obj.Observacoes.Contains("*"))
                    rdStr += "*";

                dt.Rows.Add(obj.Nome, rdStr, obj.PV.ToString(), obj.Observacoes ?? "");
            }

            dgv.DataSource = dt;
            dgv.Columns[0].Width = 300;
            dgv.Columns[1].Width = 50;
            dgv.Columns[2].Width = 50;
            dgv.Columns[3].Width = 200;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.Columns[2].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            int dgv_width = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + 20;
            int dgv_height = dgv.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            this.Width = dgv_width + 10;
            this.Height = dgv_height + 200;

            dgv.ClearSelection();
        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (e.RowIndex % 2 == 0)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            }
        }

        private void FormPartesCorpo_Shown(object sender, EventArgs e)
        {
            dgv.ClearSelection();
        }

        private void FormPartesCorpo_Load(object sender, EventArgs e)
        {
            Left = Top = 0;
        }

        private void dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgv.Rows[e.RowIndex];
                rd = Convert.ToDecimal(row.Cells[1].Value.ToString().Replace("*", ""));
                pv = Convert.ToDecimal(row.Cells[2].Value.ToString().Replace("*", ""));
                this.Close();
            }
        }
    }
}

