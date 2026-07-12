using System;
using System.Data;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormAudicao : Form
    {
        private readonly DataTable dt = new DataTable();

        public FormAudicao()
        {
            InitializeComponent();

            dt = new DataTable();
            dt.Columns.Add("EVENTO", typeof(String));
            dt.Columns.Add("DISTÂNCIA MAX. PARA OUVIR SEM REDUTOR", typeof(String));
            dt.Columns.Add("MODIFICADOR PARA A DISTÂNCIA SELECIONADA", typeof(String));
            dgv.DataSource = dt;

            // Preenchimento do combo de distâncias
            for (int i = 1; i < 500; i++)
            {
                if (i <= 50 || (i <= 100 && i % 10 == 0) || (i % 50 == 0))
                    cbxDist.Items.Add(i);
            }
            cbxDist.SelectedIndex = 0;
        }

        private void tbxNivel_TextChanged(object sender, EventArgs e)
        {
            lblAgucada.Text = "[" + nudAudicaoAgucada.Value * 2 + "]";
            lblParabolica.Text = "[" + nudAudicaoParabolica.Value * 4 + "]";

            int custo = Gurps.SomarCustosMarcados(this);
            custo += Convert.ToInt32(nudAudicaoAgucada.Value * 2);
            custo += Convert.ToInt32(nudAudicaoParabolica.Value * 4);

            int mod = Convert.ToInt32(nudAudicaoAgucada.Value);

            int dist = Convert.ToInt32(cbxDist.Text)-1;
            if (ckDuro.Checked) mod += -4;
            if (ckDiscriminat.Checked) mod += 4;
            mod -= dist; // -1 para cada metro mais distante do que se tenta escutar

            Gurps.TrataLabel(mod, lblMod);

            int mult = Convert.ToInt32(Math.Pow(2, Convert.ToInt16(nudAudicaoParabolica.Value)));
            if (mult == 0) mult = 1;

            dt.Clear();

            AdicionarLinha("Sussurro nítido", 0.1, mod, mult);
            AdicionarLinha("Passos leves sobre madeira", 0.3, mod, mult);
            AdicionarLinha("Ruído de Folhas", 0.25, mod, mult);
            AdicionarLinha("Respiração ofegante", 0.5, mod, mult);
            AdicionarLinha("Conversa baixa", 0.5, mod, mult);
            AdicionarLinha("Relógio de parede", 1, mod, mult);
            AdicionarLinha("Conversa normal", 1, mod, mult);
            AdicionarLinha("Animal pequeno em mato seco", 1.5, mod, mult);
            AdicionarLinha("Tráfego leve", 2, mod, mult);
            AdicionarLinha("Pessoa caminhando com sapato duro", 3, mod, mult);
            AdicionarLinha("Conversa alta", 4, mod, mult);
            AdicionarLinha("Escritório barulhento", 8, mod, mult);
            AdicionarLinha("Latido de cachorro distante", 10, mod, mult);
            AdicionarLinha("Tráfego normal", 16, mod, mult);
            AdicionarLinha("Grito humano", 15, mod, mult);
            AdicionarLinha("Banda de rock \"calma\"", 32, mod, mult);
            AdicionarLinha("Sirene de ambulância (cidade)", 50, mod, mult);
            AdicionarLinha("Tráfego pesado", 64, mod, mult);
            AdicionarLinha("Decolagem de avião a jato", 128, mod, mult);
            AdicionarLinha("Sinos de igreja", 150, mod, mult);
            AdicionarLinha("Marteladas de construção civil", 200, mod, mult);
            AdicionarLinha("Banda de rock barulhenta", 256, mod, mult);
            AdicionarLinha("Explosão moderada (ex: botijão)", 300, mod, mult);
            AdicionarLinha("Banda de death metal", 512, mod, mult);
            AdicionarLinha("Sirene aérea (pré-guerra)", 500, mod, mult);
            AdicionarLinha("Trovoada forte", 1500, mod, mult);
            AdicionarLinha("Erupção vulcânica à distância", 4000, mod, mult);
            
            dgv.DataSource = dt;

            lblCusto.Text = custo.ToString();
        }

        private void AdicionarLinha(string nome, double baseDist, int mod, int mult)
        {
            double distReal = baseDist * mult;
            double valorMod = distReal + mod - 1;

            string distStr = distReal + " m";
            string modStr;

            if (valorMod > 15)
            {
                modStr = "SUCESSO AUTOMÁTICO";
            }
            else if (Math.Round(valorMod) > 0)
            {
                modStr = "+" + Math.Round(valorMod);
            }
            else if (valorMod < -15)
            {
                modStr = "IMPOSSÍVEL DE ESCUTAR";
            }
            else
            {
                modStr = Math.Round(valorMod).ToString();
            }

            dt.Rows.Add(nome, distStr, modStr);
        }

        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv.Columns[e.ColumnIndex].Name == "MODIFICADOR")
            {
                if (Convert.ToInt32(e.Value) > 60)
                    e.Value = "Desnecessário";
                else if (Convert.ToInt32(e.Value) < -60)
                    e.Value = "Impossível";

                int mod = 0;
                if (int.TryParse(e.Value.ToString(), out mod))
                {
                    if (mod > 0) e.Value = "+" + e.Value;
                }
            }
        }
    }
}