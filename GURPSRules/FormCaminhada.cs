using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class formCaminhada : Form
    {
        public decimal modTipoMovimento = 1;

        private const decimal FATOR_MILHA_PARA_KM = 1.6093M;
        private const decimal FATOR_KM_PARA_MILHA = 0.621371192M;
        private const decimal FATOR_METRO_POR_MILHA = 3.2186M;

        private readonly Dictionary<int, decimal> modsTerreno = new Dictionary<int, decimal>
        {
            {1, 0.2M}, {2, 0.2M}, {3, 0.2M}, {4, 0.2M}, {5, 0.2M},
            {7, 0.5M}, {8, 0.5M}, {9, 0.5M}, {10, 0.5M},
            {12, 1M}, {13, 1M}, {14, 1M},
            {16, 1.25M}, {17, 1.25M}, {18, 1.25M}, {19, 1.25M}
        };

        private readonly Dictionary<int, decimal> modsClima = new Dictionary<int, decimal>
        {
            {0, 1M}, {1, 0.25M}, {2, 0.5M}, {3, 1M}, {4, 0.5M}, {5, 0.5M}
        };

        public formCaminhada()
        {
            InitializeComponent();

            cbxTerreno.SelectedIndex = 14;
            cbxClima.SelectedIndex = 0;
            cbxMontarias.SelectedIndex = 12;
            tbxMilhas.Text = "100";
            tbxKm.Text = (100 * FATOR_MILHA_PARA_KM).ToString("F2");
            lblPF.Text = "Role Corrida ou HT (o maior valor) a cada 15 seg de Disparada ou a cada 1 min de\nCorrida Ritmada. Um fracasso implica na perda de 1 PF + Nível de Carga.";
            /*
             * Configura o ComboBox para exibir itens coloridos e em negrito.
             * IMPORTANTE!! Esse tipo de combo não pode ser DropDownList, senão dá um pau fudido!
             */
            cbxTerreno.DrawMode = DrawMode.OwnerDrawFixed;
            AtualizarCalculosDeslocamento();
        }

        private string TextoViagem(decimal kmDia, decimal milhas, int horas, int nivelCarga)
        {
            decimal total = kmDia;
            decimal totalPericia = total * 1.2M;

            decimal distanciaKm = milhas * FATOR_MILHA_PARA_KM;

            decimal diasRaw = total > 0 ? distanciaKm / total : 0;
            decimal diasPericiaRaw = totalPericia > 0 ? distanciaKm / totalPericia : 0;

            string DiasTexto(decimal dias)
            {
                if (dias < 1)
                    return "menos de 1 dia de viagem";
                else if (dias < 2)
                    return "1 dia de viagem";
                else
                    return $"{Math.Ceiling(dias)} dias de viagem";
            }

            string resultado = Math.Round(total, 2) + " Km/dia (" + DiasTexto(diasRaw) + "). Com perícia específica: " +
                               Math.Round(totalPericia, 2) + " Km/dia (" + DiasTexto(diasPericiaRaw) + ").";

            if (horas > 8)
            {
                int penalidadeHT = 0;
                switch (nivelCarga)
                {
                    case 2: penalidadeHT = -1; break; // Carga Média
                    case 3: penalidadeHT = -2; break; // Carga Pesada
                    case 4: penalidadeHT = -3; break; // Muito Pesada
                }

                resultado += penalidadeHT != 0
                    ? $" Role HT{penalidadeHT} por cada hora > 8, perdendo 1 FP em caso de falha."
                    : " Role HT por cada hora > 8, perdendo 1 FP em caso de falha.";
            }

            return resultado;
        }

        private void AtualizarCalculosDeslocamento()
        {
            decimal modTerreno = 1M, modClima = 1M;
            decimal milhas = 100;

            int idxTerreno = cbxTerreno.SelectedIndex;
            int idxClima = cbxClima.SelectedIndex;
            if (modsTerreno.ContainsKey(idxTerreno)) modTerreno = modsTerreno[idxTerreno];
            if (modsClima.ContainsKey(idxClima)) modClima = modsClima[idxClima];

            decimal.TryParse(tbxMilhas.Text, out milhas);

            int horasDia = rbModuloBasico.Checked ? 6 : Convert.ToInt32(nudHoras.Value);

            // Nível (preferível inteiro; ajuste se você quiser aceitar frações)
            int nivelDesl = Decimal.ToInt32(nudDeslAmpliado.Value);
            decimal deslAmpliado = (nivelDesl > 0) ? (decimal)Math.Pow(2, nivelDesl) : 1M;

            // Base (você está tratando como m/s na interface)
            decimal moveBase = Math.Truncate(nudVelocidadeBasica.Value * modTipoMovimento);
            if (moveBase < 1) moveBase = 1;

            // Velocidade máxima (aplicando Deslocamento Ampliado)
            decimal velMax = moveBase * deslAmpliado;

            decimal[] cargas = { 1M, 0.8M, 0.6M, 0.4M, 0.2M };
            Label[] lbls2 = { lblSemCarga, lblCargaLeve, lblCargaMedia, lblCargaPesada, lblCargaMPesada };

            for (int i = 0; i < 5; i++)
            {
                decimal distKmNoPeriodo = 0;

                if (rbHighTech.Checked)
                {
                    // (m/s) * (3600 s/h) * (h) = metros; / (m/mi) = milhas; * (km/mi) = km
                    decimal milhasNoPeriodo = (velMax * 3600M * horasDia) / FATOR_METRO_POR_MILHA;
                    distKmNoPeriodo = milhasNoPeriodo * FATOR_MILHA_PARA_KM;

                    distKmNoPeriodo *= cargas[i] * modClima * modTerreno;
                }
                else if (rbModuloBasico.Checked)
                {
                    // Mantive sua fórmula, mas aplicando velMax (se essa for sua intenção)
                    distKmNoPeriodo = (velMax * cargas[i] * 16M * modClima * modTerreno) / 24M;
                }

                lbls2[i].Text = TextoViagem(distKmNoPeriodo, milhas, horasDia, i);
            }

            // Exibição: base e máxima
            lblVelocidadeMax.Text = $"{velMax} m/s ({(velMax * 3.6M):F1} Km/h)";

            // Corrida por carga (se isso for "moveBase" ou "velMax", decida; aqui usei velMax)
            decimal[] velocidades = new decimal[5];
            for (int i = 0; i < 5; i++)
            {
                velocidades[i] = velMax - i;
                if (velocidades[i] < 1) velocidades[i] = 1;
            }

            lblCorridaSC.Text = $"{velocidades[0]} m/s ({velocidades[0] * 3.6M:F1} Km/h)";
            lblCorridaL.Text = $"{velocidades[1]} m/s ({velocidades[1] * 3.6M:F1} Km/h)";
            lblCorridaM.Text = $"{velocidades[2]} m/s ({velocidades[2] * 3.6M:F1} Km/h)";
            lblCorridaP.Text = $"{velocidades[3]} m/s ({velocidades[3] * 3.6M:F1} Km/h)";
            lblCorridaMP.Text = $"{velocidades[4]} m/s ({velocidades[4] * 3.6M:F1} Km/h)";

            AtualizarDisparada(nudVelocidadeBasica.Value, nudDeslAmpliado.Value);

            decimal distanciaKm = milhas * FATOR_MILHA_PARA_KM;

            // km no período (sem carga) para estimar duração
            decimal kmNoPeriodoFinal = 0;
            if (rbHighTech.Checked)
            {
                decimal milhasNoPeriodo = (velMax * 3600M * horasDia) / FATOR_METRO_POR_MILHA;
                kmNoPeriodoFinal = milhasNoPeriodo * FATOR_MILHA_PARA_KM * modClima * modTerreno;
            }
            else
            {
                kmNoPeriodoFinal = (velMax * 16M * modClima * modTerreno) / 24M;
            }

            decimal diasViagem = kmNoPeriodoFinal > 0 ? distanciaKm / kmNoPeriodoFinal : 0;
        }

        private void AtualizarDisparada(decimal velBasica, decimal nivelDesl)
        {
            StringBuilder sb = new StringBuilder();

            decimal deslocamento = Math.Truncate(velBasica);
            if (deslocamento < 1) deslocamento = 1;

            decimal velFinal = 0;

            if (nivelDesl == 0)
            {
                velFinal = deslocamento * 1.2M;
                sb.Append($"{velFinal:F1} m/s ({(velFinal * 3.6M):F1} Km/h) após 1 segundo correndo em linha reta");
            }
            else
            {
                int maxSegundos = (int)(nivelDesl + 1);
                for (int i = 0; i < maxSegundos; i++)
                {
                    decimal v = deslocamento * (i + 1);
                    if (i > 0)
                    {
                        if (i % 2 == 0)
                            sb.Append("\n");
                        else
                            sb.Append(", ");
                    }
                    sb.Append($"{v} m/s ({v * 3.6M:F1} Km/h) no {i + 1}° seg");

                    if (i == maxSegundos - 1)
                        velFinal = v;
                }
            }

            lblDisparada.Text = sb.ToString();

            // Corrida Ritmada com base na velocidade final
            decimal corridaRitmada = velFinal / 2;
            lblCorridaRitmada.Text = $"{corridaRitmada:F1} m/s ({(corridaRitmada * 3.6M):F1} Km/h)";
        }
        private void cbxTerreno_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cbxTerreno.SelectedIndex;
            if (idx == 0 || idx == 6 || idx == 11 || idx == 15)
            {
                cbxTerreno.SelectedIndex++;
            }
            else
            {
                decimal mod = modsTerreno.ContainsKey(idx) ? modsTerreno[idx] : 1M;
                lblModTerreno.Text = mod.ToString();
                lblModTerreno.Tag = mod;
            }
            AtualizarCalculosDeslocamento();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int idx = cbxClima.SelectedIndex;
            decimal mod = modsClima.ContainsKey(idx) ? modsClima[idx] : 1M;
            lblModClima.Text = mod.ToString();
            lblModClima.Tag = mod;
            AtualizarCalculosDeslocamento();
        }

        private void cbxTerreno_DrawItem(object sender, DrawItemEventArgs e)
        {
            Font font = new Font(cbxTerreno.Font, FontStyle.Bold);
            e.DrawBackground();
            string text = cbxTerreno.Items[e.Index].ToString();
            Brush brush = text.StartsWith("--") ? Brushes.Blue : Brushes.Black;
            e.Graphics.DrawString(text, font, brush, e.Bounds);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbTerrestre.Checked)
                modTipoMovimento = 1;
            else if (rbVoo.Checked)
                modTipoMovimento = 2;
            else
                modTipoMovimento = 0.2M;

            cbxTerreno.SelectedIndex = 14;
            cbxClima.SelectedIndex = 0;

            cbxTerreno.Enabled = rbTerrestre.Checked;
            cbxClima.Enabled = rbTerrestre.Checked;

            AtualizarCalculosDeslocamento();
        }

        private void cbxMontarias_SelectedIndexChanged(object sender, EventArgs e)
        {
            string[] valores = { "7", "8", "5", "6", "7", "6", "7", "9", "6", "5", "4", "4", "5,5" };
            if (cbxMontarias.SelectedIndex >= 0 && cbxMontarias.SelectedIndex < valores.Length)
                nudVelocidadeBasica.Value = Convert.ToDecimal(valores[cbxMontarias.SelectedIndex]);

            if ((cbxMontarias.SelectedIndex == 2) || (cbxMontarias.SelectedIndex == 5) || (cbxMontarias.SelectedIndex == 9))
                nudDeslAmpliado.Value = 0.5M;
            else if ((cbxMontarias.SelectedIndex == -1) || (cbxMontarias.SelectedIndex == 12))
                nudDeslAmpliado.Value = 0M;
            else
                nudDeslAmpliado.Value = 1M;
        }

        private void tbxMilhas_TextChanged(object sender, EventArgs e)
        {
            double milhas;
            if (tbxMilhas.Focused && double.TryParse(tbxMilhas.Text, out milhas))
                tbxKm.Text = (milhas * (double)FATOR_MILHA_PARA_KM).ToString("F2");
            AtualizarCalculosDeslocamento();
        }

        private void tbxKm_TextChanged(object sender, EventArgs e)
        {
            double km;
            if (tbxKm.Focused && double.TryParse(tbxKm.Text, out km))
                tbxMilhas.Text = (km * (double)FATOR_KM_PARA_MILHA).ToString("F2");
            AtualizarCalculosDeslocamento();
        }

        private void rbHighTech_CheckedChanged(object sender, EventArgs e)
        {
            if (rbHighTech.Checked)
            {
                nudHoras.Enabled = true;
                AtualizarCalculosDeslocamento();
            }
        }

        private void rbModuloBasico_CheckedChanged(object sender, EventArgs e)
        {
            if (rbModuloBasico.Checked)
            {
                nudHoras.Value = 6;
                nudHoras.Enabled = false;
                AtualizarCalculosDeslocamento();
            }
        }

        private void nudHoras_ValueChanged(object sender, EventArgs e)
        {
            AtualizarCalculosDeslocamento();
        }

        private void nudDeslAmpliado_ValueChanged(object sender, EventArgs e)
        {
            AtualizarCalculosDeslocamento();
        }
    }
}
