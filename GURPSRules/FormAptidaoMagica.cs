using System;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormAptidaoMagica : Form
    {
        public FormAptidaoMagica()
        {
            InitializeComponent();
            nudNivel_ValueChanged(null, null);
        }

        private void nudNivel_ValueChanged(object sender, EventArgs e)
        {
            double custo = Convert.ToDouble((nudNivel.Value * 10) + 5);
            lblCustoNivel.Text = "[" + custo + "]";

            int multTotal = Gurps.SomarCustosMarcados(this);
            custo = Convert.ToInt32(Math.Ceiling(custo + (custo * multTotal / 100D)));
            lblCusto.Text = custo.ToString();
        }
    }
}
