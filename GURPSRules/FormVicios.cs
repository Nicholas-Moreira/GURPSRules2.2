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
    public partial class FormVicios : Form
    {
        int resultado = 0;

        public FormVicios()
        {
            InitializeComponent();

            cbxCusto.SelectedIndex = 0;
            cbxEfeitos.SelectedIndex = 0;
            cbxLegalidade.SelectedIndex = 0;

            // assuma que estes eventos estão ligados no Designer:
            cbxCusto.SelectedIndexChanged += (s, e) => CalcularResultado();
            cbxEfeitos.SelectedIndexChanged += (s, e) => CalcularResultado();
            cbxLegalidade.SelectedIndexChanged += (s, e) => CalcularResultado();
            nudRecursos.ValueChanged += (s, e) => CalcularResultado();
            ckAlucinogena.CheckedChanged += (s, e) => CalcularResultado();

            CalcularResultado();
        }

        private void CalcularResultado()
        {
            // 1. Mostrar explicação do custo financeiro com base no cbxCusto
            AtualizarExplicacaoCusto();

            // 2. Extrair os valores numéricos dos três combos
            int valorCusto = ExtrairValorEntreColchetes(cbxCusto.Text);
            int valorEfeitos = ExtrairValorEntreColchetes(cbxEfeitos.Text);
            int valorLegalidade = ExtrairValorEntreColchetes(cbxLegalidade.Text);

            lblCusto.Text = valorCusto.ToString();
            lblEfeitos.Text = valorEfeitos.ToString();
            lblLegalidade.Text = valorLegalidade.ToString();

            // 3. Somar
            int total = valorCusto + valorEfeitos + valorLegalidade;

            // 4. Ajuste por alucinógena
            if (ckAlucinogena.Checked)
                total -= 10;

            // 5. Nunca deixar 0 ou positivo
            if (total >= 0)
                total = -1;

            resultado = total;
            lblCustoFinal.Text = resultado.ToString();

            // 6. Texto de equivalência (ordem corrigida)
            if (resultado == -1)
            {
                lblEquivalencia.Text = "(Vício muito leve; trate como Peculiaridade)";
            }
            else if (resultado == -5)
            {
                lblEquivalencia.Text = "(Equivalente a tabagismo)";
            }
            else if (resultado <= -40)
            {
                lblEquivalencia.Text = "(Equivalente ao vício em heroína!)";
            }
            else if (resultado <= -20)
            {
                lblEquivalencia.Text = "(Equivalente a alcoolismo, onde beber é ilegal!)";
            }
            else if (resultado <= -15)
            {
                lblEquivalencia.Text = "(Equivalente a alcoolismo, num lugar onde beber é legal)";
            }
            else
            {
                // faixa intermediária (ex.: -10)
                lblEquivalencia.Text = "(Vício moderado)";
            }
        }

        private void AtualizarExplicacaoCusto()
        {
            try
            {
                if (cbxCusto.SelectedIndex == 0)
                {
                    lblExplicacaoCusto.ForeColor = Color.Black;
                    lblExplicacaoCusto.Text = "Custo = " + (Convert.ToDouble(nudRecursos.Value) * 0.0001).ToString("C2") + "/dia";
                }
                else if (cbxCusto.SelectedIndex == 1)
                {
                    lblExplicacaoCusto.ForeColor = Color.Blue;
                    lblExplicacaoCusto.Text = "Custo = " + (Convert.ToDouble(nudRecursos.Value) * 0.0005).ToString("C2") + "/dia";
                }
                else if (cbxCusto.SelectedIndex == 2)
                {
                    lblExplicacaoCusto.ForeColor = Color.Red;
                    lblExplicacaoCusto.Text = "Custo > " + (Convert.ToDouble(nudRecursos.Value) * 0.0005).ToString("C2") + "/dia";
                }
                else if (cbxCusto.SelectedIndex == 3)
                {
                    lblExplicacaoCusto.ForeColor = Color.Black;
                    lblExplicacaoCusto.Text = "Sem custo financeiro mensurável\nExemplos: Navegar na Internet, mexer no celular, contato telepático com qualquer pessoa.";
                }
                else if (cbxCusto.SelectedIndex == 4)
                {
                    lblExplicacaoCusto.ForeColor = Color.Red;
                    lblExplicacaoCusto.Text = "Sem custo financeiro mensurável; porém, exige dedicação maníaca.\nExemplo: Contato telepático com uma pessoa específica.";
                }
                else
                {
                    lblExplicacaoCusto.Text = "";
                }
            }
            catch
            {
                lblExplicacaoCusto.Text = "";
            }
        }

        private int ExtrairValorEntreColchetes(string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return 0;

            int p1 = texto.IndexOf('[');
            int p2 = texto.IndexOf(']');

            if (p1 == -1 || p2 == -1 || p2 <= p1 + 1)
                return 0;

            string meio = texto.Substring(p1 + 1, p2 - p1 - 1).Trim();

            int valor;
            if (int.TryParse(meio, out valor))
                return valor;

            return 0;
        }
    }
}
