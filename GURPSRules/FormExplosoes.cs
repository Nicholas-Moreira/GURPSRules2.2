using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;

namespace GURPSRules
{
    public partial class FormExplosoes : Form
    {
        String arquivo = null;
        DataSet ds;
        NumberFormatInfo nfi = new NumberFormatInfo();
        String nome = "";
        Int16 hex = 0;
        public FormExplosoes()
        {
            InitializeComponent();

            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            arquivo = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);

            GetData();

            lblObs.Text = "Observações: Defina aleatoriamente os pontos de impacto. Atenção: A cada 3 pontos na margem de sucesso da fragmentação, um fragmento adicional atinge o alvo!";
        }



        private void GetData()
        {
            String db, sql;

            string pattern = "*";
            if (tbProcura.Text != "") pattern = tbProcura.Text;

            db = "GranadasBombas";
            sql = "Nome LIKE '%" + pattern + "%'";

            try
            {
                DataRow[] resultado = ds.Tables[db].Select(sql);

                if (resultado.Length > 0)
                {
                    DataTable dataTableFiltrado = new DataTable();

                    dataTableFiltrado.Columns.Add("Nome", typeof(string));
                    dataTableFiltrado.Columns.Add("Dano", typeof(string));
                    dataTableFiltrado.Columns.Add("Tipo", typeof(string));
                    dataTableFiltrado.Columns.Add("Estopim", typeof(string));
                    dataTableFiltrado.Columns.Add("Observações", typeof(string));

                    foreach (DataRow row in resultado)
                    {
                        dataTableFiltrado.Rows.Add(row["Nome"], row["Dano"], row["Tipo"], row["Estopim"], row["Obs"]);
                    }

                    dgv.DataSource = dataTableFiltrado;
                    dgv.Rows[0].Selected = true;
                }

            }
            catch { }
        }

        private void tbxDano_TextChanged(object sender, EventArgs e)
        {
            Explosao_Recalcular(sender, e);
        }

        private void tbxFragmentacao_TextChanged(object sender, EventArgs e)
        {
            int dados = 0;
            tbxFragmentacao.Text = tbxFragmentacao.Text.ToLower();
            try
            {
                dados = Convert.ToInt32(tbxFragmentacao.Text.Split('d')[0]);
            }
            catch { }

            if (dados > 0)
                lblFragmentacao.Text = (dados * 5) + " m";
            else
                lblFragmentacao.Text = "-";
            
            tbxDano_TextChanged(null, null);
        }

        private void Explosao_Recalcular(object sender, EventArgs e)
        {
            // Normalização mínima do dano
            if (tbxDano.Text.IndexOf("HT", StringComparison.OrdinalIgnoreCase) < 0)
                tbxDano.Text = tbxDano.Text.ToLowerInvariant();

            lbxDano.Items.Clear();

            // Dispersão
            int margemBaseJardas = (int)nudMargem.Value;
            bool perfilAmpliado = ckSituacao.Checked; // voo/submerso/soltar/artilharia
            int dir = (int)nudDirecao.Value;

            var scatter = GurpsExplosao.ComputeScatter(margemBaseJardas, perfilAmpliado, dir);
            if (scatter.Metros == 0)
                lblMargem.Text = "0 m (epicentro no hex alvo)" + scatter.Direcao;
            else
                lblMargem.Text = scatter.Metros + " m" + scatter.Direcao;

            // Itens especiais
            if (string.Equals(nome, "Coquetel Molotov", StringComparison.OrdinalIgnoreCase))
            {
                GurpsExplosao.RenderMolotov(tbxDano.Text, lblTipo.Text, lbxDano, lblRaio);
                return;
            }
            if (string.Equals(nome, "Química", StringComparison.OrdinalIgnoreCase))
            {
                GurpsExplosao.RenderQuimica(2, 80, 2, "atordoamento/lacrimejamento", lbxDano, lblRaio);
                return;
            }
            if (hex > 0 && nome.IndexOf("Química", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                GurpsExplosao.RenderQuimica(hex, 80, 2, "atordoamento", lbxDano, lblRaio);
                return;
            }

            // Explosão convencional
            GurpsExplosao.DiceSpec spec;
            bool ok = GurpsExplosao.TryParseDice(tbxDano.Text, out spec);
            int avgCenter = ok ? GurpsExplosao.AverageCenterDamage(spec.Nd, spec.Bonus, spec.Multiplicador) : 0;

            bool temFragmentos =
                !string.IsNullOrWhiteSpace(tbxFragmentacao.Text) &&
                System.Text.RegularExpressions.Regex.IsMatch(tbxFragmentacao.Text, @"\d+d", System.Text.RegularExpressions.RegexOptions.IgnoreCase);

            GurpsExplosao.RenderExplosion(spec, avgCenter, temFragmentos, lblTipo.Text, lbxDano, lblRaio, tbxDano);
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                hex = 0;
                int rowIndex = dgv.SelectedRows[0].Index;
                lblTipo.Text = "";

                nome = dgv.Rows[rowIndex].Cells["Nome"].Value.ToString(); // Precisa ser coletado primeiro que o dano!
                String tipo = dgv.Rows[rowIndex].Cells["Tipo"].Value.ToString();

                try
                {
                    lblTipo.Text = tipo.Split(' ')[0];
                }
                catch { }

                if (tipo.Contains("("))
                {
                    hex = Convert.ToInt16(tipo.Split('(')[1].Split('m')[0]);
                }

                if (tipo.Contains("[")) // Fragmentação
                {
                    tbxFragmentacao.Text = tipo.Split('[')[1].Split(']')[0];
                    pnFrag1.Visible = true;
                    lblObs.Visible = true;
                }
                else
                {
                    tbxFragmentacao.Text = "-";
                    pnFrag1.Visible = false;
                    lblObs.Visible = false;
                }

                tbxDano.Text = dgv.Rows[rowIndex].Cells["Dano"].Value.ToString(); // Tem que ser por último
            }
        }

        private void lbxDano_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

public static class GurpsExplosao
{
    // Modelos simples para retorno (sem tuplas)
    public sealed class DiceSpec
    {
        public int Nd;              // número de dados
        public int Bonus;           // modificador +/-
        public int Multiplicador;   // xK
        public string Raw;          // texto original
    }

    public sealed class ScatterResult
    {
        public int Jardas;          // distância em jardas (regra base)
        public int Metros;          // distância em metros (para UI)
        public string Direcao;      // texto "à frente...", etc.
    }

    // ---------------- Parsing e cálculos base ----------------

    public static bool TryParseDice(string source, out DiceSpec spec)
    {
        spec = null;
        if (string.IsNullOrWhiteSpace(source)) return false;

        string s = source.IndexOf("HT", StringComparison.OrdinalIgnoreCase) >= 0
                   ? source
                   : source.ToLowerInvariant();

        var rx = new Regex(@"^\s*(?<nd>\d+)\s*d\s*(?<bonus>[+\-]\s*\d+)?\s*(x\s*(?<multiplicador>\d+))?\s*$",
                           RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        var m = rx.Match(s);
        if (!m.Success) return false;

        int nd = 0, bonus = 0, multiplicador = 1;
        int.TryParse(m.Groups["nd"].Value, out nd);

        if (m.Groups["bonus"].Success)
        {
            var raw = m.Groups["bonus"].Value.Replace(" ", "");
            int.TryParse(raw, out bonus);
        }

        if (m.Groups["multiplicador"].Success)
        {
            int.TryParse(m.Groups["multiplicador"].Value, out multiplicador);
            if (multiplicador <= 0) multiplicador = 1;
        }

        spec = new DiceSpec { Nd = nd, Bonus = bonus, Multiplicador = multiplicador, Raw = source };
        return true;
    }

    public static int AverageCenterDamage(int nd, int bonus, int multiplicador)
    {
        if (nd <= 0) return 0;
        double avg = (nd * 3.5 + bonus) * multiplicador;
        return (int)Math.Floor(avg);
    }

    public static int LastUsefulYards(int avgCenter)
    {
        if (avgCenter <= 0) return 0;
        int distancia = 0;
        while (true)
        {
            distancia++;
            double atDist = avgCenter / (3.0 * distancia);
            if (Math.Floor(atDist) < 1) return distancia - 1;
            if (distancia > 10000) return distancia; // segurança
        }
    }

    public static double MetersToYards(double m) { return m / 0.9144; }
    public static int FloorInt(double v) { return (int)Math.Floor(v); }

    // ---------------- Dispersão (scatter) ----------------

    public static ScatterResult ComputeScatter(int margemJardasBase, bool perfilAmpliado, int direcao1a6)
    {
        // margem base (jardas)
        if (margemJardasBase < 0) margemJardasBase = 0;

        if (perfilAmpliado)
        {
            long quad = (long)margemJardasBase * (long)margemJardasBase;
            if (quad > int.MaxValue) quad = int.MaxValue;
            margemJardasBase = (int)quad;
        }

        int metros = (int)Math.Max(0, Math.Round(margemJardasBase * 0.9144));
        string textoDirecao;
        switch (direcao1a6)
        {
            case 1: textoDirecao = " à frente do alvo"; break;
            case 2: textoDirecao = " à frente e à direita do alvo"; break;
            case 3: textoDirecao = " atrás e à direita do alvo"; break;
            case 4: textoDirecao = " atrás do alvo"; break;
            case 5: textoDirecao = " atrás e à esquerda do alvo"; break;
            case 6: textoDirecao = " à frente e à esquerda do alvo"; break;
            default: textoDirecao = " em direção indeterminada"; break;
        }

        var r = new ScatterResult();
        r.Jardas = margemJardasBase;
        r.Metros = metros;
        r.Direcao = textoDirecao;
        return r;
    }

    // ---------------- Renders padronizados ----------------

    public static void RenderMolotov(
        string danoTexto, string tipoTexto,
        ListBox lbxDano, Label lblRaio)
    {
        string danoImpacto = string.IsNullOrWhiteSpace(danoTexto) ? "1d-1" : danoTexto;
        string danoFogoCont = "1d-3 (mín. 1)";
        int duracao = 5;

        lbxDano.Items.Add(danoImpacto + " " + tipoTexto + " no (novo) epicentro da quebra do frasco.");
        lbxDano.Items.Add("Depois: " + danoFogoCont + " de queimadura por segundo por " + duracao + " s, até ser apagado.");
        lbxDano.Items.Add("Use as regras de apagar fogo superficial; pode iniciar incêndio no hex.");
        lblRaio.Text = "—";
    }

    public static void RenderQuimica(
        int raioM, int duracaoSeg, int htPenalty, string efeito,
        ListBox lbxDano, Label lblRaio)
    {
        lbxDano.Items.Add("Nuvem química com raio de " + raioM + " m a partir do novo epicentro;");
        lbxDano.Items.Add("duração ~" + duracaoSeg + " s em condições calmas.");
        lbxDano.Items.Add("Alvos na área: teste de HT-" + htPenalty + " por turno para resistir a " + efeito + ".");
        lbxDano.Items.Add("O vento desloca a nuvem por rodada, a critério do GM.");
        lblRaio.Text = raioM + " m";
    }

    public static void RenderExplosion(
        DiceSpec spec, int avgCenter, bool temFragmentos,
        string tipoTexto, ListBox lbxDano, Label lblRaio,
        TextBox tbxDano // para manter a notação original “Nd±m”
    )
    {
        if (avgCenter <= 0)
        {
            if (temFragmentos)
                lbxDano.Items.Add(tbxDano.Text + " " + tipoTexto + " no centro da explosão + " + " (fragmentos; NH 15 com penalidades de alcance)");
            else
                lbxDano.Items.Add(tbxDano.Text + " " + tipoTexto + " no centro da explosão");

            lblRaio.Text = "—";
            return;
        }

        if (temFragmentos)
            lbxDano.Items.Add(tbxDano.Text + " " + tipoTexto + " no novo epicentro + fragmentos (NH 15, penalidades de alcance)");
        else
            lbxDano.Items.Add(tbxDano.Text + " " + tipoTexto + " no novo epicentro");

        int lastYd = LastUsefulYards(avgCenter);
        int lastM = Math.Max(1, (int)Math.Round(lastYd * 0.9144));
        lblRaio.Text = "≈ " + lastM + " m (" + lastYd + " jd)";

        for (int m = 1; m <= lastM; m++)
        {
            double yd = MetersToYards(m);
            double denom = 3.0 * yd;
            int danoNaDist = FloorInt(avgCenter / denom);
            if (danoNaDist < 1) break;

            int divisorTexto = FloorInt(denom);
            if (!temFragmentos)
                lbxDano.Items.Add(tbxDano.Text + "/" + divisorTexto + " " + tipoTexto + " a " + m + " m do novo epicentro (arred. p/ baixo)");
            else
                lbxDano.Items.Add(tbxDano.Text + "/" + divisorTexto + " " + tipoTexto + " a " + m + " m do novo epicentro (arred. p/ baixo) + fragmentos (NH 15, penalidades de alcance)");
        }
    }
}
