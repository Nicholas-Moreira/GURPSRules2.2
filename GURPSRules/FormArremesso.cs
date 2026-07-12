using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class formArremesso : Form
    {
        public formArremesso()
        {
            InitializeComponent();
            cbxGravidade.SelectedIndex = 0;
            tbxST_TextChanged(null, null);

            tbxDesc.Text = "O dano normalmente é por contusão, mas o GM pode definir que um objeto afiado causa dano perfurante, por corte ou por perfuração.Um objeto frágil (ou um personagem arremessado) sofre o mesmo dano; contudo, faça diferentes avaliações de dano para o objeto e o alvo.";
        }

        private void tbxST_TextChanged(object sender, EventArgs e)
        {
            decimal ST = 0m;
            decimal BC = 0m;
            decimal peso = 0m;
            decimal coefPeso = 0m;
            decimal gravidade = 1m;

            // 1) Leitura dos controles
            ST = nudST.Value;
            BC = Gurps.BaseCarga(ST);

            // Aplicar bônus de levantamento (se houver) ANTES de validar teto de peso
            int levant = 0;
            try { levant = Convert.ToInt16(nudLevantamento.Value); } catch { levant = 0; }
            if (levant > 0)
            {
                // Cada margem de sucesso em Levantamento = +5% na BC
                BC = BC + (BC * (0.05m * levant));
            }
            lblLevant.Text = "+" + (levant * 5) + "% sobre BC";

            // Validar teto de peso com BC possivelmente ajustada
            peso = nudPeso.Value;
            decimal pesoMaxArremessavel = BC * 8m;
            if (peso > pesoMaxArremessavel)
            {
                nudPeso.Value = pesoMaxArremessavel;
                peso = nudPeso.Value;
            }

            // Gravidade a partir do label (usa cultura atual, adequado ao "0,17")
            gravidade = ParseDecimalSafe(lblGravidade.Text, 1m);
            if (gravidade <= 0m) gravidade = 1m;

            // 2) Exibição de BC, coeficiente e limites
            coefPeso = (BC > 0m) ? (peso / BC) : 0m;
            lblBC.Text = "Base de Carga: " + BC.ToString("N2") + " Kg";
            lblCoeficiente.Text = "Coeficiente de Peso: " + Math.Round(coefPeso, 2).ToString();
            lblPesoLimite.Text = "Peso máximo arremessável: " + (BC * 8m).ToString("N2") + " Kg (com uma mão: " + (BC * 2m).ToString("N2") + " Kg)";

            // 3) Ajuste de ST por NH (regra da casa)
            decimal stAjusteNH = 0m;
            if (rbtnNHDX1.Checked) stAjusteNH = 1m;
            else if (rbtnNHDX2.Checked) stAjusteNH = 2m;
            else if (rbtnNHArteDX1.Checked) stAjusteNH = 1m;
            else if (rbtnNHArteDX2.Checked) stAjusteNH = 2m;

            decimal STparaAlcance = ST + stAjusteNH;

            // 4) Alcance (padronizado: a função retorna alcance JÁ com gravidade aplicada)
            //    => NÃO dividir novamente por gravidade na UI
            decimal alcance = Gurps.DistanciaArremesso(coefPeso, STparaAlcance, gravidade);
            lblAlcance.Text = alcance.ToString("N2") + " m";

            // 5) Dano básico (por ST "base", como no seu código original)
            string danoBasico = Gurps.DanoBasicoPorST(Convert.ToInt16(nudST.Value)).GdP;

            // 6) Modificador "por dado" em função do peso relativo (mantendo sua lógica)
            decimal dadoAMais = 0m;

            // Bônus de NH-arte oferece +dados (regra da casa) – preservado
            if (rbtnNHArteDX1.Checked) dadoAMais += 1m;
            else if (rbtnNHArteDX2.Checked) dadoAMais += 2m;

            if (peso <= (BC / 8m)) dadoAMais += -2m;
            else if (peso <= (BC / 4m)) dadoAMais += -1m;
            else if (peso <= (BC / 2m)) dadoAMais += 0m;
            else if (peso <= BC) dadoAMais += 1m;
            else if (peso <= (BC * 2m)) dadoAMais += 0m;
            else if (peso <= (BC * 4m)) dadoAMais += -0.5m; // manter se for regra da casa
            else if (peso <= (BC * 8m)) dadoAMais += -1m;
            else
            {
                lblDano.Text = "Não contemplado no Módulo Básico!";
                AtualizarRotulosLevantamento(BC, gravidade);
                return;
            }

            // 7) Formatar dano exibido
            string complementoDano = "";
            if (dadoAMais > 0m) complementoDano = ", +" + dadoAMais.ToString() + " por dado";
            else if (dadoAMais < 0m) complementoDano = ", " + dadoAMais.ToString() + " por dado";
            lblDano.Text = danoBasico + complementoDano;

            // 8) Rotulagem de capacidades (já com BC ajustada por Levantamento e gravidade)
            AtualizarRotulosLevantamento(BC, gravidade);
        }

        private void cbxGravidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Observação: usar vírgula para separar decimais no label, pois a cultura é pt-BR
            if (cbxGravidade.SelectedIndex == 0) lblGravidade.Text = "1";
            else if (cbxGravidade.SelectedIndex == 1) lblGravidade.Text = "0,17";
            else if (cbxGravidade.SelectedIndex == 2) lblGravidade.Text = "0,38";
            else lblGravidade.Text = "1";

            // Recalcular imediatamente após troca de gravidade
            tbxST_TextChanged(null, null);
        }

        // ---------- Helpers ----------

        private static decimal ParseDecimalSafe(string s, decimal fallback)
        {
            decimal v;
            if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.CurrentCulture, out v))
                return fallback;
            return v;
        }

        private void AtualizarRotulosLevantamento(decimal BCajustada, decimal gravidade)
        {
            // Proteção contra divisão por zero
            if (gravidade <= 0m) gravidade = 1m;

            lblLevantar1Mao.Text = "até " + ((BCajustada * 2m) / gravidade).ToString("N2") + " Kg (leva 2 segundos)";
            lblLevantar2Maos.Text = "até " + ((BCajustada * 8m) / gravidade).ToString("N2") + " Kg (leva 4 segundos)";
            lblEmpurrarDerrubar.Text = "até " + ((BCajustada * 12m) / gravidade).ToString("N2") + " Kg (ou até " + ((BCajustada * 24m) / gravidade).ToString("N2") + " Kg, se tomar impulso antes)";
            lblCarregarCostas.Text = "até " + ((BCajustada * 15m) / gravidade).ToString("N2") + " Kg (com carga M. Pesada, perdendo 1 PF/seg)";
            lblDeslocarLigeiramente.Text = "até " + ((BCajustada * 50m) / gravidade).ToString("N2") + " Kg";
            lblPesoMaximo.Text = ((BCajustada * 15m) / gravidade).ToString("N2") + " Kg";
        }
    }
}
