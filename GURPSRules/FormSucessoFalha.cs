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
    public partial class FormSucessoFalha : Form
    {
        public FormSucessoFalha()
        {
            InitializeComponent();
        }

        private void nuNH_ValueChanged(object sender, EventArgs e)
        {
            if (nuNH.Value <= 14)
                lblSucesso.Text = "3 ou 4";
            else
            {
                lblSucesso.Text = (nuNH.Value - 10).ToString() + " ou menos";
            }

            if (nuNH.Value > 15)
            {
                lblFalha.Text = "18";
            }
            else if ((nuNH.Value <= 15) && (nuNH.Value > 6))
            {
                lblFalha.Text = "17 ou 18";
            }
            else
            {
                lblFalha.Text = (nuNH.Value + 10).ToString() + " ou mais";
            }

        }

        private void btnTabelas_Click(object sender, EventArgs e)
        {
            FormFulminante form = new FormFulminante();
            form.ShowDialog();
        }
    }
}
 