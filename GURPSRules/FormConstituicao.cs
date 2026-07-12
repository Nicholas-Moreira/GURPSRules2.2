using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormConstituicao : Form
    {
        private DataTable _dt;

        public FormConstituicao()
        {
            InitializeComponent();
            PrepararDataGrid();
            // Popular combo se necessário (ordem: Magro, Médio, Sobrepeso, Gordo, Muito Gordo)
            if (cbxConstituicao.Items.Count == 0)
            {
                cbxConstituicao.Items.Add("Magro");
                cbxConstituicao.Items.Add("Médio");
                cbxConstituicao.Items.Add("Acima do Peso");
                cbxConstituicao.Items.Add("Gordo");
                cbxConstituicao.Items.Add("Muito Gordo");
            }
            if (cbxConstituicao.SelectedIndex < 0) cbxConstituicao.SelectedIndex = 1; // Médio por padrão

            // Eventos
            cbxConstituicao.DropDownClosed += cbxConstituicao_DropDownClosed;

            MontaTabela();
        }
        private void PrepararDataGrid()
        {
            _dt = new DataTable();
            _dt.Columns.Add("ST", typeof(int));
            _dt.Columns.Add("MT", typeof(int));
            _dt.Columns.Add("Variação de Altura", typeof(string));
            _dt.Columns.Add("Variação de Peso", typeof(string));
            _dt.Columns.Add("GdP", typeof(string)); // swing
            _dt.Columns.Add("GeB", typeof(string)); // thrust
            dgvTabela.DataSource = _dt;
            dgvTabela.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvTabela.AllowUserToAddRows = false;
            dgvTabela.AllowUserToResizeRows = false;
            dgvTabela.RowHeadersVisible = false;
        }

        private struct Faixa
        {
            public decimal AltMin, AltMax, PesoMin, PesoMax;
            public Faixa(decimal aMin, decimal aMax, decimal pMin, decimal pMax)
            { AltMin = aMin; AltMax = aMax; PesoMin = pMin; PesoMax = pMax; }
        }

        private readonly Faixa[] _faixasST1a14 = new Faixa[]
        {
            // ST 1..14 – valores humanos estilizados; os ST baixos representam biótipos significativamente menores
            new Faixa(1.20M, 1.35M, 28M, 38M), // ST 1
            new Faixa(1.25M, 1.40M, 30M, 42M), // ST 2
            new Faixa(1.30M, 1.45M, 33M, 46M), // ST 3
            new Faixa(1.35M, 1.50M, 36M, 50M), // ST 4
            new Faixa(1.40M, 1.55M, 40M, 55M), // ST 5
            new Faixa(1.45M, 1.60M, 45M, 60M), // ST 6
            new Faixa(1.50M, 1.65M, 50M, 66M), // ST 7
            new Faixa(1.55M, 1.70M, 55M, 72M), // ST 8
            new Faixa(1.60M, 1.75M, 60M, 78M), // ST 9
            new Faixa(1.65M, 1.80M, 65M, 85M), // ST 10
            new Faixa(1.70M, 1.85M, 72M, 95M), // ST 11
            new Faixa(1.75M, 1.90M, 78M, 105M), // ST 12
            new Faixa(1.80M, 1.95M, 82M, 120M), // ST 13
            new Faixa(1.85M, 2.10M, 85M, 135M) // ST 14 (referência)
        };

        private decimal GetMultiplicadorTipoCorporal()
        {
            switch (cbxConstituicao.SelectedIndex)
            {
                case 0: return 0.67M; // Magro
                case 1: return 1.00M; // Médio
                case 2: return 1.50M; // Sobrepeso / Acima do Peso
                case 3: return 2.00M; // Gordo
                case 4: return 3.00M; // Muito Gordo
                default: return 1.00M;
            }
        }

        private void CalcularPesoEscaladoPorAltura(decimal alturaRef, out decimal pesoMinEscalado, out decimal pesoMaxEscalado)
        {
            const decimal ALT_REF = (1.85M + 2.10M) / 2M; // 1,975 m
            const decimal PESO_MIN_REF = 85M;
            const decimal PESO_MAX_REF = 135M;
            const double EXPOENTE = 2.7; // massa ~ altura^2.7 (ajustável)
            double fator = Math.Pow((double)(alturaRef / ALT_REF), EXPOENTE);
            pesoMinEscalado = PESO_MIN_REF * (decimal)fator;
            pesoMaxEscalado = PESO_MAX_REF * (decimal)fator;
        }

        private void CalcularDanoST(int st, out string gdp, out string geb)
        {
            geb = Gurps.DanoBasicoPorST(st).GeB;
            gdp = Gurps.DanoBasicoPorST(st).GdP;
        }

        public void MontaTabela()
        {
            _dt.Rows.Clear();
            decimal mult = GetMultiplicadorTipoCorporal();

            // Construção de faixas por ST
            for (int st = 1; st <= 300; st++)
            {
                bool pular = (st > 100) && (st % 2 == 1); // acima de 100, mostra só pares
                if (pular) continue;

                decimal altMin, altMax, pesoMin, pesoMax;

                if (st <= 14)
                {
                    var f = _faixasST1a14[st - 1];
                    altMin = f.AltMin;
                    altMax = f.AltMax;
                    pesoMin = f.PesoMin;
                    pesoMax = f.PesoMax;
                }
                else
                {
                    CalcularAlturaEscaladaPorST(st, out altMin, out altMax);

                    CalcularPesoEscaladoPorAltura(altMin, out decimal pesoMinDaAltMin, out _);
                    CalcularPesoEscaladoPorAltura(altMax, out _, out decimal pesoMaxDaAltMax);

                    pesoMin = pesoMinDaAltMin;
                    pesoMax = pesoMaxDaAltMax;
                }

                int mt = (int)Gurps.MT(altMax, false);

                decimal pesMinTipo = Math.Round(pesoMin * mult, 1);
                decimal pesMaxTipo = Math.Round(pesoMax * mult, 1);

                CalcularDanoST(st, out string gdp, out string geb);

                _dt.Rows.Add(st, mt, string.Format("{0:0.00}–{1:0.00} m", altMin, altMax), 
                    string.Format("{0:0.#}–{1:0.#} kg", pesMinTipo, pesMaxTipo), gdp, geb);

                // Estética: destacar ST múltiplos de 10
                int rowIndex = _dt.Rows.Count - 1;
                if ((st % 10) == 0 && rowIndex >= 0 && rowIndex < dgvTabela.Rows.Count)
                {
                    dgvTabela.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(245, 245, 255);
                }
            }

            dgvTabela.Refresh();
        }

        private void CalcularAlturaEscaladaPorST(int st, out decimal altMin, out decimal altMax)
        {
            var fRef = _faixasST1a14[13]; // ST 14

            const double EXPOENTE_ALTURA = 0.5;
            double fator = Math.Pow(st / 14.0, EXPOENTE_ALTURA);

            altMin = fRef.AltMin * (decimal)fator;
            altMax = fRef.AltMax * (decimal)fator;
        }
        private void cbxConstituicao_DropDownClosed(object sender, EventArgs e)
        {
            MontaTabela();
        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (Convert.ToInt32(dgvTabela.Rows[e.RowIndex].Cells[0].Value) % 10 == 0)
            {
                dgvTabela.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.Beige;
            }
        }
    }
}
