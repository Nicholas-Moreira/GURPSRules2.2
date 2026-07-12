using System;
using System.Linq;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormClarissenciencia : Form
    {
        private bool isProcessing = false;
        public FormClarissenciencia()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            // Verificar se o código já está sendo processado, pros RadioButtons "SemAlcance" ativados não executarem o código duas vezes (reentrancia)
            if (isProcessing) return;

            isProcessing = true;

            if (sender is RadioButton radioButton && radioButton.Checked)
            {
                // Alcance Ampliado desmarca Alcance Reduzido, e vice versa!
                Control control = sender as Control;
                if (Gurps.IsControlInsideGroupBox(control, gbAlcanceAmpliado)) 
                    rbSemAlcance.Checked = true;
                else 
                    rbSemAlcanceAmpliado.Checked = true; 

                if (radioButton.Name == "rbClarividencia" || radioButton.Name == "rbClarisenciencia")
                {
                    ckVisaoNormal.Visible = true;
                }
                else if (radioButton.Name == "rbClariaudiencia" || radioButton.Name == "rbClariosmia")
                {
                    ckVisaoNormal.Visible = false;
                    ckVisaoNormal.Checked = false;
                }

                // Calcula a distância
                lblTituloDistancia.Text = "Alcance máximo ";
                if (rbClariaudiencia.Checked) lblTituloDistancia.Text += " da Clariaudiência: ";
                else if (rbClariosmia.Checked) lblTituloDistancia.Text += " da Clariosmia: ";
                else if (rbClarividencia.Checked) lblTituloDistancia.Text += "da Clarividência: ";
                else lblTituloDistancia.Text += "da Clarisenciência: ";

                int distancia = 10;
                if (radioButton.Text.Contains("Alcance/")) // Limitação
                {
                    int limitacao = int.Parse(radioButton.Text.Split('/')[1].Split(' ')[0]);
                    distancia /= limitacao;
                }
                else if (radioButton.Text.Contains("x (+")) // Ampliação
                {
                    int ampliacao = int.Parse(radioButton.Text.Split('x')[0]);
                    distancia *= ampliacao;
                }

                lblTituloDistancia.Text += distancia + " m";
            }

            // Desativa a flag ao final do processamento
            isProcessing = false;

            // Verifique se o controle é um CheckBox ou RadioButton
            if (sender is CheckBox || (sender is RadioButton radioButton1 && radioButton1.Checked))
            {
                int totalSum = 0;

                foreach (var groupBox in this.Controls.OfType<GroupBox>())
                {
                    foreach (var control in groupBox.Controls.OfType<Control>())
                    {
                        if ((control is RadioButton rb && rb.Checked) ||
                            (control is CheckBox cb && cb.Checked))
                        {
                            totalSum += (int)Gurps.ExtraiNumero(control.Text);
                        }
                    }
                }

                if (totalSum < -80) totalSum = -80;

                double adjustedValue = Math.Ceiling(50 + (50 * totalSum / 100.0));

                lblCusto.Text = adjustedValue.ToString();
            }
        }
    }
}
