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
    public partial class FormPVObjetos : Form
    {
        public FormPVObjetos()
        {
            InitializeComponent();
            rbComplexoNaoVivo_CheckedChanged(null, null);
        }

        private void rbComplexoNaoVivo_CheckedChanged(object sender, EventArgs e)
        {
            decimal peso = 0;
            try
            {
                peso = Convert.ToDecimal(tbxPeso.Text);
            }
            catch { }

            if (peso > 0)
            {
                double pv = 0;

                if (rbComplexoNaoVivo.Checked == true)
                {
                    double radicando = Convert.ToDouble(peso);
                    double potencia = 1.0 / 3.0;
                    pv = Math.Ceiling((Math.Pow(radicando, potencia) * 5)); 
                }
                else
                {
                    double radicando = Convert.ToDouble(peso);
                    double potencia = 1.0 / 3.0;
                    pv = Math.Ceiling((Math.Pow(radicando, potencia) * 10));
                }

                lblPV.Text = "PV "+Convert.ToInt16(pv);
            }
            else
            {
                lblPV.Text = "PV 0";
            }
        }
    }
}
