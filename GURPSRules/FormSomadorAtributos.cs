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
    public partial class FormSomadorAtributos : Form
    {
        public FormSomadorAtributos()
        {
            InitializeComponent();
        }

        private void tbxAtributos_TextChanged(object sender, EventArgs e)
        {
            int bracketsIn = 0;
            int bracketsOut = 0;
            foreach (char c in tbxAtributos.Text)
            {
                if (c == '[') bracketsIn++;
                if (c == ']') bracketsOut++;
            }

            if (bracketsIn == bracketsOut)
            {
                int soma = 0;
                for (int i = 0; i < bracketsIn + 1; i++)
                {
                    int val = 0;
                    try
                    {
                        val = Convert.ToInt16(tbxAtributos.Text.Split('[')[i].Split(']')[0]);
                    }
                    catch { }
                    soma = val + soma;
                }

                lblSoma.Text = soma.ToString();
            }
        }
    }
}
