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
    public partial class FormAnagramas : Form
    {
        char ultimaInicial = ' ';
        int key = 0;
        Dictionary<int, string> dict = new Dictionary<int, string>();

        public FormAnagramas()
        {
            InitializeComponent();
        }

        private static void Swap(ref char a, ref char b)
        {
            if (a == b) return;
            a ^= b;
            b ^= a;
            a ^= b;
        }

        public void GetPer(char[] list)
        {
            int m = list.Length - 1;
            GetPer(list, 0, m);
        }

        private void GetPer(char[] list, int k, int m)
        {
            if (k == m)
            {
                string anag = new string(list);

                if (dict.ContainsValue(anag) == false)
                {
                    if (!lbxAnagramas.Items.Contains(anag))
                    {
                        lbxAnagramas.Items.Add(anag);
                    }
                }
            }
            else
            {
                for (int i = k; i <= m; i++)
                {
                    Swap(ref list[k], ref list[i]);
                    GetPer(list, k + 1, m);
                    Swap(ref list[k], ref list[i]);
                }
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            lbxAnagramas.Items.Clear();
            lblAnagramas.Text = "calculando...";

            lbxResultados.Items.Clear();
            lblResultados.Text = "0";
            tbxBusca.Text = "";

            Application.DoEvents();

            if (tbxPalavra.Text.Count() > 0)
            {
                if (tbxPalavra.Text.Count() > 8)
                {
                    lbxAnagramas.Items.Clear();
                    lblAnagramas.Text = "Resultados\ndemais";
                }
                else
                {
                    ultimaInicial = tbxPalavra.Text[0];
                    char[] arr = tbxPalavra.Text.ToCharArray();
                    GetPer(arr);
                    lblAnagramas.Text = lbxAnagramas.Items.Count.ToString();
                }
            }
            else
            {
                lblAnagramas.Text = "0";
            }
        }

        private void tbxBusca_TextChanged(object sender, EventArgs e)
        {
            if (tbxBusca.Text.Length > 2)
            {
                lbxAnagramas.SelectedItems.Clear();
                lbxResultados.Items.Clear();

                for (int i = 0; i < lbxAnagramas.Items.Count; i++)
                {
                    if (System.Text.RegularExpressions.Regex.IsMatch(lbxAnagramas.Items[i].ToString(), tbxBusca.Text, System.Text.RegularExpressions.RegexOptions.None))
                    //if (lbxAnagramas.Items[i].ToString().Contains(tbxBusca.Text)) - Descontinuado por não permitir ^ e $
                    {
                        lbxAnagramas.SetSelected(i, true);
                        lbxResultados.Items.Add(lbxAnagramas.Items[i].ToString());
                    }
                }

                lblResultados.Text = lbxResultados.Items.Count.ToString();
            }
            else
            {
                lblResultados.Text = "0";
                lbxResultados.Items.Clear();
            }
        }
    }
}
