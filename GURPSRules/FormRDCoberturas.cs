using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormRDCoberturas : Form
    {
        public FormRDCoberturas()
        {
            InitializeComponent();
            cbTipo.SelectedIndex = 1;
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("Material (Espessura)");
            dt.Columns.Add("RD");
            dt.Columns.Add("Observações");

            decimal limite1 = 0, limite2 = 0;
            String obs = "", ast = "";

            if (cbTipo.SelectedIndex == 0) // Alumínio
            {
                limite1 = 8;
                limite2 = 12;
            }
            else if (cbTipo.SelectedIndex == 1) // Tijolo
            {
                limite1 = 2;
                limite2 = 3.2M;
                ast = "*";
            }
            else if (cbTipo.SelectedIndex == 2) // Concreto
            {
                limite1 = 2.4M;
                limite2 = 3.6M;
                ast = "*";
            }
            else if (cbTipo.SelectedIndex == 3) // Concreto Ref.
            {
                limite1 = 4;
                limite2 = 5;
                ast = "*";
            }
            else if (cbTipo.SelectedIndex == 4) // Janela de Vidro
            {
                limite1 = 2;
                limite2 = 3.2M;
                obs = "Frágil";
            }
            else if (cbTipo.SelectedIndex == 5) // Vidro a prova de balas.
            {
                limite1 = 4;
                limite2 = 8;
                obs = "Frágil";
            }
            else if (cbTipo.SelectedIndex == 6) // Ferro
            {
                limite1 = 16;
                limite2 = 24;
            }
            else if (cbTipo.SelectedIndex == 7) // Saco de areia
            {
                limite1 = 1.2M;
                limite2 = 1.2M;
            }
            else if (cbTipo.SelectedIndex == 8) // Aço maleavel
            {
                limite1 = 20;
                limite2 = 24;
            }
            else if (cbTipo.SelectedIndex == 9) // Aço rigido
            {
                limite1 = 24;
                limite2 = 28;
            }
            else if (cbTipo.SelectedIndex == 10) // Pedra
            {
                limite1 = 3.2M;
                limite2 = 5;
                ast = "*";
            }
            else if (cbTipo.SelectedIndex == 11) // Madeira
            {
                limite1 = 0.2M;
                limite2 = 0.4M;
                obs = "Queimável";
                ast = "*";
            }
            else if (cbTipo.SelectedIndex == 12) // Adamant
            {
                limite1 = 9.6M;
                limite2 = 15;
                obs = "Semi-ablativa; RD min 9";
            }
            else if (cbTipo.SelectedIndex == 13) // Orichalcum
            {
                limite1 = 48;
                limite2 = 72;
                obs = "Pesa 1/3 do equivalente em Bronze";
            }

            List<int> espessuras = new List<int>(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 15, 20, 25, 30, 35, 40, 50, 100 });
            foreach (int esp in espessuras)
            {
                if (limite1 != limite2)
                    dt.Rows.Add(cbTipo.Text.Split('(')[0] + " (" + esp + " cm)", Math.Round(limite1 * esp) + " - " + Math.Round(limite2 * esp) + ast, obs);
                else
                    dt.Rows.Add(cbTipo.Text.Split('(')[0] + " (" + esp + " cm)", Math.Round(limite1 * esp) + ast, obs);
            }

            dgv.DataSource = dt;
            dgv.Columns[0].Width = 200;
            dgv.Columns[1].Width = 70;
            dgv.Columns[2].Width = 200;

            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.Columns[2].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            int dgv_width = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible) + 25;
            int dgv_height = dgv.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            this.Width = dgv_width + 10;
            this.Height = dgv_height + 200;

            dgv.ClearSelection();
        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (Convert.ToInt16(e.RowIndex) % 2 == 0)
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
    }
}
