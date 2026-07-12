using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormTelecineseMB : Form
    {
        private bool isProcessing = false;
        public FormTelecineseMB()
        {
            InitializeComponent();
        }

        private void ckMagnetica_CheckedChanged(object sender, EventArgs e)
        {
            // Verificar se o código já está sendo processado, pros RadioButtons "SemAlcance" ativados não executarem o código duas vezes (reentrancia)
            if (isProcessing) return;

            isProcessing = true;

            if (sender is RadioButton radioButton && radioButton.Checked)
            {
                // Alcance Ampliado desmarca Alcance Reduzido, e vice versa!
                Control control = sender as Control;
                if (Gurps.IsControlInsideGroupBox(control, gbAlcanceAmpliado))
                    rbSemAlcanceReduzido.Checked = true;
                else
                    rbSemAlcanceAmpliado.Checked = true;

                // Calcula a distância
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

                lblTituloDistancia.Text = "Alcance máximo da Telecinese: " + distancia + " m";

                if (radioButton.Name.Contains("Area"))
                {
                    ckEmanacao.Checked = true;

                    gbAtracaoRepulsao.Visible = gbPoltergeist.Visible = true;

                    rbSemAlcanceReduzido.Checked = rbSemAlcanceAmpliado.Checked = true; // Efeito de Area centrado no personagem não conaduna com variações de alcance 
                }
                else if (radioButton.Name.Contains("SemEfeito"))
                {
                    gbAtracaoRepulsao.Visible = gbPoltergeist.Visible = false;
                    ckEmanacao.Checked = rbAtracao.Checked = rbRepulsao.Checked = rbAtracaoRepulsao.Checked = false;
                    ckSempreAtiva.Checked = ckEfeitoPoltergeist.Checked = false;
                }

                if (radioButton.Name.Contains("rbAlcance")) // i.e, algum valor de Alcance Ampliado ou Reduzido
                {
                    rbSemEfeito.Checked = true;
                    ckEmanacao.Checked = ckSempreAtiva.Checked = ckEfeitoPoltergeist.Checked = false;
                    rbAtracao.Checked = rbRepulsao.Checked = rbAtracaoRepulsao.Checked = false;
                    gbAtracaoRepulsao.Visible = gbPoltergeist.Visible = false;
                }
            }

            if (sender is CheckBox checkBox && checkBox.Name == "ckAnimacao")
            {
                if (checkBox.Checked)
                {
                    ckApenasAnimacao.Visible = ckIndependente.Visible = true;
                }
                else
                {
                    ckApenasAnimacao.Visible = ckIndependente.Visible = false;
                    ckApenasAnimacao.Checked = ckIndependente.Checked = false;
                }
            }

            // Desativa a flag ao final do processamento
            isProcessing = false;

            // Verifique se o controle é um CheckBox ou RadioButton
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

            int custoBasico = (int)Gurps.ExtraiNumero(lblCustoBasico.Text);

            double adjustedValue = Math.Ceiling(custoBasico + (custoBasico * totalSum / 100.0));

            lblCusto.Text = adjustedValue.ToString();
        }

        private void nudNivel_ValueChanged(object sender, EventArgs e)
        {
            lblCustoBasico.Text = "[" + nudNivel.Value * 5 + "]";

            ckMagnetica_CheckedChanged(null, null);
        }
    }
}
