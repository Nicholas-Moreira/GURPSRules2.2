using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media.Animation;

namespace GURPSRules
{
    public partial class FormControleMente : Form
    {
        private bool isProcessing = false;
        public FormControleMente()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (var control in GetAllControls(this))
            {
                if (control is RadioButton rb)
                    rb.CheckedChanged += checkedChangeDefault;
                else if (control is CheckBox cb)
                    cb.CheckedChanged += checkedChangeDefault;
            }
        }

        private void checkedChangeDefault(object sender, EventArgs e)
        {
            if (sender is RadioButton rb1 && rb1.Checked)
            {
                if (rb1.Text.Contains("Imprecação 1"))
                    tbxImprecacao.Text = "Obs.: Penalidade de -1 para cada metro de distância, como uma mágica comum";
                else if (rb1.Text.Contains("Imprecação 2"))
                    tbxImprecacao.Text = "Obs.: Penalidades de distância conforme a Tabela de Tamanho e Velocidade/Distância da pág.550 do MB";
                else if (rb1.Text.Contains("Imprecação 3"))
                    tbxImprecacao.Text = "Obs.: Penalidades de distância conforme os Modificadores de Longa Distância da pág.241 do MB";
                else
                    tbxImprecacao.Text = "";
            }

            if (sender is CheckBox cb1 && cb1.Checked)
            {
                // Desativar temporariamente os eventos para evitar loops indesejados
                checkBox1.CheckedChanged -= checkedChangeDefault;
                checkBox4.CheckedChanged -= checkedChangeDefault;
                checkBox15.CheckedChanged -= checkedChangeDefault;
                checkBox17.CheckedChanged -= checkedChangeDefault;
                checkBox18.CheckedChanged -= checkedChangeDefault;
                checkBox16.CheckedChanged -= checkedChangeDefault;
                checkBox9.CheckedChanged -= checkedChangeDefault;

                // Lógica para alternância de CheckBoxes
                if (cb1 == checkBox1)
                    checkBox4.Checked = false;
                else if (cb1 == checkBox4)
                    checkBox1.Checked = false;

                if (cb1 == checkBox15)
                    checkBox17.Checked = false;
                else if (cb1 == checkBox17)
                    checkBox15.Checked = false;

                if (cb1 == checkBox18)
                    checkBox16.Checked = false;
                else if (cb1 == checkBox16)
                    checkBox18.Checked = false;

                if (cb1 == checkBox18)
                    checkBox9.Checked = false;
                else if (cb1 == checkBox9)
                    checkBox18.Checked = false;

                // Reativar os eventos após a alteração para continuar funcionando corretamente
                checkBox1.CheckedChanged += checkedChangeDefault;
                checkBox4.CheckedChanged += checkedChangeDefault;
                checkBox15.CheckedChanged += checkedChangeDefault;
                checkBox17.CheckedChanged += checkedChangeDefault;
                checkBox18.CheckedChanged += checkedChangeDefault;
                checkBox16.CheckedChanged += checkedChangeDefault;
                checkBox9.CheckedChanged += checkedChangeDefault;
            }

            //return;

            int totalSum = 0;

            foreach (var control in GetAllControls(this))
            {
                if ((control is RadioButton rb && rb.Checked) ||
                    (control is CheckBox cb && cb.Checked))
                {
                    totalSum += (int)Gurps.ExtraiNumero(control.Text);
                }
            }

            if (totalSum < -80) totalSum = -80;

            double adjustedValue = Math.Ceiling(50 + (50 * totalSum / 100.0));
            lblCusto.Text = adjustedValue.ToString();
        }

        private IEnumerable<Control> GetAllControls(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                yield return c;
                foreach (var subControl in GetAllControls(c))
                {
                    yield return subControl;
                }
            }
        }

    }
}
