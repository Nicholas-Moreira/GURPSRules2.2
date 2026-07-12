using System;
using System.Drawing;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormColisao : Form
    {
        // Constantes de configuração
        const decimal DANO_ESCALA = 0.01M; // Equivale a "/ 100"
        const int RD_CINTO = 5;
        const int RD_AIRBAG = 10;
        public FormColisao()
        {
            InitializeComponent();
            tbxPVColisao_TextChanged(null, null);
        }

        private static void SetTextSafe(Label lbl, string text)
        {
            if (lbl != null) lbl.Text = text;
        }

        private static void ClearFormatting(RichTextBox rtb)
        {
            if (rtb == null) return;
            rtb.SelectAll();
            rtb.SelectionFont = rtb.Font; // remove bold/itálico etc.
            rtb.SelectionLength = 0;
        }

        private static void BoldRange(RichTextBox rtb, int start, int length)
        {
            if (rtb == null) return;
            if (start < 0 || length <= 0) return;
            if (start + length > rtb.TextLength) return;
            rtb.Select(start, length);
            rtb.SelectionFont = new Font(rtb.Font, FontStyle.Bold);
            rtb.SelectionLength = 0;
        }

        private static void BoldFirst(RichTextBox rtb, string term)
        {
            if (rtb == null) return;
            int idx = rtb.Text.IndexOf(term);
            if (idx >= 0) BoldRange(rtb, idx, term.Length);
        }

        private static void BoldExact(RichTextBox rtb, string phrase)
        {
            // Útil quando queremos negritar "12 cont (frontal)" exatamente
            BoldFirst(rtb, phrase);
        }

        private static string ToKmH(decimal mps)
        {
            // 1 m/s = 3,6 km/h
            decimal kmh = mps * 3.6M;
            // Evitar dependência de cultura ao exibir decimal (opcional)
            return kmh.ToString("0.##") + " km/h";
        }

        // Cálculos de dano
        private struct DanoColisao
        {
            public decimal Frontal1;
            public decimal Frontal2;
            public decimal Traseiro1;
            public decimal Traseiro2;
            public decimal Lateral1;
            public decimal Lateral2;
        }

        private static DanoColisao CalcularDanosVeiculos(decimal pv1, decimal pv2, decimal v1, decimal v2)
        {
            // v1 e v2 assumidos em m/s
            decimal somaVel = v1 + v2;
            decimal deltaVel = Math.Abs(v1 - v2);

            DanoColisao d;

            // Frontal (impacto cabeça-a-cabeça ou velocidade combinada)
            d.Frontal1 = pv2 * somaVel * DANO_ESCALA;
            d.Frontal2 = pv1 * somaVel * DANO_ESCALA;

            // Traseiro (velocidade relativa)
            d.Traseiro1 = pv2 * deltaVel * DANO_ESCALA;
            d.Traseiro2 = pv1 * deltaVel * DANO_ESCALA;

            // Lateral
            // Mantive sua lógica base: dano depende da velocidade do impactante contra o outro.
            // Se o veículo 1 é o impactante lateral, o veículo 2 sofre dano proporcional a v1.
            // Para o dano no próprio veículo 1, você usava v1 também; mantive para não alterar a balança.
            d.Lateral1 = pv2 * v1 * DANO_ESCALA; // dano no veículo 1
            d.Lateral2 = pv1 * v1 * DANO_ESCALA; // dano no veículo 2

            return d;
        }

        private struct DanoOcupantes
        {
            public string V1_Frontal;
            public string V1_Lateral;
            public string V1_Traseiro;
            public string V2_Frontal;
            public string V2_Lateral;
            public string V2_Traseiro;
        }

        private static DanoOcupantes CalcularDanoOcupantes(decimal pv1, decimal pv2, decimal v1, decimal v2)
        {
            decimal somaVel = v1 + v2;
            decimal deltaVel = Math.Abs(v1 - v2);

            DanoOcupantes occ;

            // “2 * pvX * (velocidade...) / 100” conforme seu código original
            decimal v1F = 2 * pv2 * somaVel * DANO_ESCALA;
            decimal v1L = 2 * pv2 * deltaVel * DANO_ESCALA;     // seu código original usava delta aqui (apesar do rótulo "lateral")
            decimal v1T = 2 * pv2 * v1 * DANO_ESCALA;

            decimal v2F = 2 * pv1 * somaVel * DANO_ESCALA;
            decimal v2L = 2 * pv1 * deltaVel * DANO_ESCALA;
            decimal v2T = 2 * pv1 * v1 * DANO_ESCALA;

            // MontaDano formata como sua função espera (ex.: “3d-1” ou valor arredondado)
            occ.V1_Frontal = Gurps.MontaDano(v1F);
            occ.V1_Lateral = Gurps.MontaDano(v1L);
            occ.V1_Traseiro = Gurps.MontaDano(v1T);

            occ.V2_Frontal = Gurps.MontaDano(v2F);
            occ.V2_Lateral = Gurps.MontaDano(v2L);
            occ.V2_Traseiro = Gurps.MontaDano(v2T);

            return occ;
        }

        private static string DanoBasicoPorSTDePV(decimal pv)
        {
            // sua regra: ST ≈ PV/2 (arredondado)
            int st = Convert.ToInt16(Math.Round(pv / 2M));
            return Gurps.DanoBasicoPorST(st).GdP; // retorna string (ex.: “1d-1”)
        }

        public void AtualizarColisaoEAtropelamento()
        {
            // 1) Leitura de entradas (NumericUpDown → decimal)
            decimal pv1 = nudPV != null ? nudPV.Value : 0M;
            decimal pv2 = nudPVObstaculo != null ? nudPVObstaculo.Value : 0M;
            decimal v1 = nudVelocidade != null ? nudVelocidade.Value : 0M;        // m/s
            decimal v2 = nudVelocidadeAngulo != null ? nudVelocidadeAngulo.Value : 0M; // m/s

            // 2) Exibição de km/h (somente rótulos)
            SetTextSafe(lblKm, ToKmH(v1));
            SetTextSafe(lblKmO, ToKmH(v2));

            // 3) Cálculo de danos veiculares
            DanoColisao d = CalcularDanosVeiculos(pv1, pv2, v1, v2);

            // 4) Exibição de danos veiculares
            // Evito interpolação para compatibilidade com C# antigo
            SetTextSafe(
                lblDanoFrontal,
                Gurps.MontaDano(d.Frontal1) + " no veículo 1, " + Gurps.MontaDano(d.Frontal2) + " no veículo 2"
            );

            SetTextSafe(
                lblDanoLateral,
                Gurps.MontaDano(d.Lateral1) + " no veículo 1, " + Gurps.MontaDano(d.Lateral2) + " no veículo 2"
            );

            // Corrigido o texto: velocidade relativa importa para colisão traseira
            SetTextSafe(
                lblDanoTraseiro,
                Gurps.MontaDano(d.Traseiro1) + " no veículo 1, " + Gurps.MontaDano(d.Traseiro2) + " no veículo 2 (baseado na velocidade relativa)"
            );

            SetTextSafe(
                lblDanoMaximo,
                "Se o veículo 2 puder ser quebrado, o veículo 1 não pode causar ou sofrer mais dano que PV + RD do veículo 2."
            );

            // 5) Texto de atropelamento / pisoteamento
            string danoAtrop1 = DanoBasicoPorSTDePV(pv1);
            string danoAtrop2 = DanoBasicoPorSTDePV(pv2);

            string textoAtrop =
                "Se o MT do veículo 1 for igual ou superior a 2x o MT do veículo 2, ocorrerá um atropelamento ou pisoteamento. " +
                "Nesse caso, o atacante rola contra o maior valor entre DX ou NH em Briga, e a única defesa ativa permitida para o alvo é a Esquiva. " +
                "Assim, em caso de sucesso, além do dano normal, ocorrerá dano igual a " + danoAtrop1 + " cont se o veículo 2 for atropelado pelo veículo 1, " +
                "ou dano igual a " + danoAtrop2 + " cont se o veículo 1 for atropelado pelo veículo 2. " +
                "Se o veículo 1 for um atacante com Cascos, acrescente +1 por dado de dano. " +
                "Se o MT do veículo 1 exceder o da vítima por 3 ou mais, ignore o ponto de impacto (v. Lesões de Grande Escala, MB pág. 400).";

            if (tbxDesc != null)
            {
                ClearFormatting(tbxDesc);
                tbxDesc.Text = textoAtrop;

                // Destaques
                BoldFirst(tbxDesc, "atropelamento");
                BoldFirst(tbxDesc, "pisoteamento");
                BoldFirst(tbxDesc, "Esquiva");

                // Negritar “<Xd±y> cont” com o sufixo usado
                BoldExact(tbxDesc, danoAtrop1 + " cont");
                BoldExact(tbxDesc, danoAtrop2 + " cont");
            }

            // 6) Dano a ocupantes
            DanoOcupantes occ = CalcularDanoOcupantes(pv1, pv2, v1, v2);

            string textoOcup =
                "Numa parada súbita, pessoas dentro do veículo 1 sofrerão dano igual a " + occ.V1_Frontal + " cont (frontal), " +
                occ.V1_Lateral + " cont (lateral) e " + occ.V1_Traseiro + " cont (traseiro). " +
                "Pessoas no veículo 2 sofrerão dano igual a " + occ.V2_Frontal + " cont (frontal), " +
                occ.V2_Lateral + " cont (lateral) e " + occ.V2_Traseiro + " cont (traseiro). " +
                "Cintos de segurança ou correias conferem RD " + RD_CINTO + ", e airbags conferem RD " + RD_AIRBAG + ". " +
                "Se o veículo for do tipo aberto, a projeção de quem não estiver preso por um cinto de segurança será de 1 m para cada múltiplo de ST-2 do dano sofrido (sem RD). " +
                "Por exemplo, um homem com ST 10 seria projetado um metro para trás para cada 8 pontos do dano básico.";

            if (tbxDesc2 != null)
            {
                ClearFormatting(tbxDesc2);
                tbxDesc2.Text = textoOcup;

                // Destaques principais (palavras-chave e blocos de dano)
                BoldFirst(tbxDesc2, "parada súbita");
                BoldExact(tbxDesc2, occ.V1_Frontal + " cont (frontal)");
                BoldExact(tbxDesc2, occ.V1_Lateral + " cont (lateral)");
                BoldExact(tbxDesc2, occ.V1_Traseiro + " cont (traseiro)");
                BoldExact(tbxDesc2, occ.V2_Frontal + " cont (frontal)");
                BoldExact(tbxDesc2, occ.V2_Lateral + " cont (lateral)");
                BoldExact(tbxDesc2, occ.V2_Traseiro + " cont (traseiro)");
                BoldFirst(tbxDesc2, "RD " + RD_CINTO);
                BoldFirst(tbxDesc2, "RD " + RD_AIRBAG);
            }
        }

        private void tbxPVColisao_TextChanged(object sender, EventArgs e)
        {
            /*
            decimal danoFrontal1, danoFrontal2, danoLateral1, danoLateral2, danoTraseiro1, danoTraseiro2, pv1, pv2, velocidade1, velocidade2;

            pv1 = nudPV.Value;
            pv2 = nudPVObstaculo.Value;
            velocidade1 = nudVelocidade.Value;
            lblKm.Text = velocidade1 * 3.6M + " km/h";
            velocidade2 = nudVelocidadeAngulo.Value;
            lblKmO.Text = velocidade2 * 3.6M + " km/h";

            danoFrontal1 = (pv2 * (velocidade1 + velocidade2)) / 100;
            danoFrontal2 = (pv1 * (velocidade1 + velocidade2)) / 100;

            danoTraseiro1 = (pv2 * Math.Abs(velocidade1 - velocidade2)) / 100;
            danoTraseiro2 = (pv1 * Math.Abs(velocidade1 - velocidade2)) / 100;

            danoLateral1 = (pv2 * velocidade1) / 100;
            danoLateral2 = (pv1 * velocidade1) / 100;

            lblDanoFrontal.Text = Gurps.MontaDano(danoFrontal1) + " no veículo 1, " + Gurps.MontaDano(danoFrontal2) + " no veículo 2";
            lblDanoLateral.Text = Gurps.MontaDano(danoLateral1) + " no veículo 1, " + Gurps.MontaDano(danoLateral2) + " no veículo 2";
            lblDanoTraseiro.Text = Gurps.MontaDano(danoTraseiro1) + "no veículo 1, " + Gurps.MontaDano(danoTraseiro2) + " no veículo 2 (a velocidade do veículo 2 é irrelevante)";
            lblDanoMaximo.Text = "Se o veículo 2 puder ser quebrado, o veículo 1 não pode causar ou sofrer mais dano que PV + RD do veículo 2.";

            string danoAtrop1 = Gurps.DanoBasicoPorST(Convert.ToInt16(Math.Round(pv1 / 2))).GdP;
            string danoAtrop2 = Gurps.DanoBasicoPorST(Convert.ToInt16(Math.Round(pv2 / 2))).GdP;

            tbxDesc.Text = "Se o MT do veículo 1 for igual ou superior a 2x o MT do veículo 2, ocorrerá um atropelamento ou pisoteamento. Nesse caso, o atacante rola contra o maior valor entre DX ou NH em Briga, e a única defesa ativa pemitida para o alvo é a Esquiva. Assim, em caso de sucesso, além do dano normal, ocorrerá dano igual a " + danoAtrop1 + " cont se o veículo 2 for atropelado pelo veículo 1, ou dano igual a " + danoAtrop2 + " cont se o veículo 1 for atropelado pelo veículo 2. Se o veículo 1 for um atacante com Cascos, acrescente +1 por dado de dano. Se o MT do veículo 1 exceder o da vítima por 3 ou mais, ignore o ponto de impacto (v. Lesões de Grande Escala, MB pág. 400).";

            int posicaoVariavel = 0;

            posicaoVariavel = tbxDesc.Text.IndexOf("atropelamento");
            tbxDesc.Select(posicaoVariavel, 13);
            tbxDesc.SelectionFont = new Font(tbxDesc.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc.Text.IndexOf("pisoteamento");
            tbxDesc.Select(posicaoVariavel, 12);
            tbxDesc.SelectionFont = new Font(tbxDesc.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc.Text.IndexOf(danoAtrop1);
            tbxDesc.Select(posicaoVariavel, danoAtrop1.Length + 5);
            tbxDesc.SelectionFont = new Font(tbxDesc.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc.Text.IndexOf(danoAtrop2);
            tbxDesc.Select(posicaoVariavel, danoAtrop2.Length + 5);
            tbxDesc.SelectionFont = new Font(tbxDesc.Font, FontStyle.Bold);

            tbxDesc.SelectionLength = 0;

            string danoOcupante1F, danoOcupante1L, danoOcupante1T, danoOcupante2F, danoOcupante2L, danoOcupante2T;

            danoOcupante1F = Gurps.MontaDano(2 * pv2 * (velocidade1 + velocidade2) / 100);
            danoOcupante1L = Gurps.MontaDano(2 * pv2 * Math.Abs(velocidade1 - velocidade2) / 100);
            danoOcupante1T = Gurps.MontaDano(2 * pv2 * (velocidade1) / 100);

            danoOcupante2F = Gurps.MontaDano(2 * pv1 * (velocidade1 + velocidade2) / 100);
            danoOcupante2L = Gurps.MontaDano(2 * pv1 * Math.Abs(velocidade1 - velocidade2) / 100);
            danoOcupante2T = Gurps.MontaDano(2 * pv1 * (velocidade1) / 100);

            tbxDesc2.Text = "Numa parada súbita, pessoas dentro do veículo 1 sofrerão dano igual a " + danoOcupante1F + " cont (frontal), " + danoOcupante1L + " cont (lateral) e " + danoOcupante1T + " cont (traseiro). Pessoas no veículo 2 sofrerão dano igual a " + danoOcupante2F + " cont (frontal), " + danoOcupante2L + " cont (lateral) e " + danoOcupante2T + " cont (traseiro). Cintos de segurança ou correias conferem RD 5, e airbags conferem RD 10. Se o veículo for do tipo aberto, a projeção de quem não estiver preso por um cinto de segurança será de 1 m para cada múltiplo de ST-2 do dano sofrido (sem RD). Por exemplo, um homem com ST 10 seria projetado um metro para trás para cada 8 pontos do dano básico.";

            posicaoVariavel = tbxDesc2.Text.IndexOf("parada");
            tbxDesc2.Select(posicaoVariavel, 13);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf(danoOcupante1F + " cont (frontal)");
            tbxDesc2.Select(posicaoVariavel, danoOcupante1F.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf(danoOcupante1L + " cont (lateral)");
            tbxDesc2.Select(posicaoVariavel, danoOcupante1L.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf(danoOcupante1T + " cont (traseiro)");
            tbxDesc2.Select(posicaoVariavel, danoOcupante1T.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf("Pessoas no veículo 2 sofrerão dano igual a");
            tbxDesc2.Select(posicaoVariavel + 63, danoOcupante2F.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf(danoOcupante2F + " cont (frontal)");
            tbxDesc2.Select(posicaoVariavel, danoOcupante2F.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf(danoOcupante2L + " cont (lateral)");
            tbxDesc2.Select(posicaoVariavel, danoOcupante2L.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf(danoOcupante2T + " cont (traseiro)");
            tbxDesc2.Select(posicaoVariavel, danoOcupante2T.Length + 5);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);

            posicaoVariavel = tbxDesc2.Text.IndexOf("2 sofrerão ") + 11;
            tbxDesc2.Select(posicaoVariavel, 45);
            tbxDesc2.SelectionFont = new Font(tbxDesc2.Font, FontStyle.Bold);
            */
            AtualizarColisaoEAtropelamento();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormPontosVida form = new FormPontosVida();
            MessageBox.Show("Na tela a seguir, dê duplo clique no PV correspondente à massa atingida na colisão.");
            form.ShowDialog();
            try
            {
                nudPVObstaculo.Value = form.pv;
            }
            catch { }
        }
    }
}
