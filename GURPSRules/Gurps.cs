using System;
using System.Collections.Generic;
using System.Collections.Concurrent;
using System.Data;
using System.Drawing;
using System.ComponentModel;
using System.Windows.Forms;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows.Media;
using System.Net.NetworkInformation;

namespace ExtensionMethods
{
    public static class MyExtensions
    {
        public static int WordCount(this string str)
        {
            return str.Split(new char[] { ' ', '.', '?' },
                             StringSplitOptions.RemoveEmptyEntries).Length;
        }
        public static string RemoveBrackets(this string str)
        {
            return str.Replace("[", "").Replace("]", "").Replace("%", "").Replace("+", "");
        }

        public static string InsertBrackets(this string str)
        {
            return "[" + str + "]";
        }
    }
    public static class GurpsEstruturas
    {
        public static List<Gurps.ObjetoEstrutural> ListarObjetos()
        {
            var lista = new List<Gurps.ObjetoEstrutural>();

            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Corda Fina (1 cm de diâmetro)", RD = 1, PV = 2, Observacoes = "Queimável; ignora contusão", Categoria = "Cabos e Cordas" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Corda Grossa (2 cm de diâmetro)", RD = 2, PV = 3, Observacoes = "Queimável; ignora contusão", Categoria = "Cabos e Cordas" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Cabo de Aço (6 mm de diâmetro)", RD = 14, PV = 22, Observacoes = "Ignora contusão", Categoria = "Cabos e Cordas" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Cabo de Aço (12 mm de diâmetro)", RD = 28, PV = 28, Observacoes = "Ignora contusão", Categoria = "Cabos e Cordas" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Cabo de Aço (25 mm de diâmetro)", RD = 56, PV = 36, Observacoes = "Ignora contusão", Categoria = "Cabos e Cordas" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Barra de Ferro/Bronze (12 mm)", RD = 6, PV = 12, Observacoes = "", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Barra de Ferro/Bronze (25 mm)", RD = 12, PV = 23, Observacoes = "", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Barra de Ferro/Bronze (50 mm)", RD = 24, PV = 46, Observacoes = "", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Aço Maleável (12 mm)", RD = 11, PV = 22, Observacoes = "", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Aço Maleável (25 mm)", RD = 22, PV = 44, Observacoes = "", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Aço Maleável (50 mm)", RD = 44, PV = 88, Observacoes = "", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (2,5 cm)", RD = 1, PV = 14, Observacoes = "Queimável", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (5 cm)", RD = 2, PV = 18, Observacoes = "Queimável", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (10 cm)", RD = 4, PV = 23, Observacoes = "Queimável", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (20 cm)", RD = 8, PV = 30, Observacoes = "Queimável", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (40 cm)", RD = 16, PV = 37, Observacoes = "Queimável", Categoria = "Barras, Hastes, Toras e Árvores" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Tijolo (7,5 cm)", RD = 8, PV = 54, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Tijolo (15 cm)", RD = 16, PV = 67, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Tijolo (22,5 cm)", RD = 24, PV = 77, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Tijolo (45 cm)", RD = 48, PV = 97, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Concreto Reforçado (20 cm)", RD = 96, PV = 80, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Concreto Reforçado (60 cm)", RD = 288, PV = 115, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Concreto Reforçado (1,5 m)", RD = 720, PV = 156, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Placa de Vidro (5 mm)", RD = 1, PV = 3, Observacoes = "Quebradiça", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Ferro/Bronze (6 mm)", RD = 12, PV = 36, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Ferro (12 mm)", RD = 25, PV = 46, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Ferro (25 mm)", RD = 50, PV = 58, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Placa de Aço (3 mm)", RD = 7, PV = 30, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Placa de Aço (6 mm)", RD = 14, PV = 38, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Placa de Aço (12 mm)", RD = 28, PV = 47, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Placa de Aço (25 mm)", RD = 56, PV = 60, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Placa de Aço (50 mm)", RD = 112, PV = 75, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Pedra (30 cm)", RD = 156, PV = 94, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Pedra (90 cm)", RD = 468, PV = 135, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Pedra (2,4 m)", RD = 1250, PV = 188, Observacoes = "", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira Compensada (12 mm)", RD = 1, PV = 18, Observacoes = "Queimável", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (2,5 cm)", RD = 1, PV = 23, Observacoes = "Queimável", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (5 cm)", RD = 2, PV = 29, Observacoes = "Queimável", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (7,5 cm)", RD = 3, PV = 33, Observacoes = "Queimável", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (15 cm)", RD = 6, PV = 42, Observacoes = "Queimável", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Madeira (30 cm)", RD = 12, PV = 54, Observacoes = "Queimável", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Adamant (30 cm)", RD = 468, PV = 282, Observacoes = "Semi-ablativa; RD min 9", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Parede de Adamant (90 cm)", RD = 1404, PV = 405, Observacoes = "Semi-ablativa; RD min 9", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Orichalcum (6 mm)", RD = 36, PV = 108, Observacoes = "Pesa 1/3 do equivalente em Bronze.", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Orichalcum (12 mm)", RD = 75, PV = 138, Observacoes = "Pesa 1/3 do equivalente em Bronze.", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Orichalcum (25 mm)", RD = 150, PV = 174, Observacoes = "Pesa 1/3 do equivalente em Bronze.", Categoria = "Portas e Paredes (por 1 hexágono ou área de 1 m²)" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Casa de Fazenda (100 m²)", RD = 2, PV = 370, Observacoes = "Queimável", Categoria = "Construções" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Mansão (1.000 m²)", RD = 6, PV = 1000, Observacoes = "Queimável", Categoria = "Construções" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Casa Moderna (200 m²)", RD = 6, PV = 580, Observacoes = "Queimável", Categoria = "Construções" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Casamata (3 m de concreto)", RD = 1440, PV = 460, Observacoes = "", Categoria = "Construções" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Arranha-Céu (50 andares)", RD = 10, PV = 3700, Observacoes = "Queimável", Categoria = "Construções" });
            lista.Add(new Gurps.ObjetoEstrutural { Nome = "Fortaleza de Pedra (1,5 m)", RD = 780, PV = 1200, Observacoes = "", Categoria = "Construções" });

            return lista;
        }

        public static Gurps.ObjetoEstrutural BuscarPorNome(string nome)
        {
            return ListarObjetos().FirstOrDefault(o => o.Nome == nome);
        }
    }
}
public static class Gurps
{
    public class ObjetoEstrutural
    {
        public string Nome { get; set; }
        public int RD { get; set; }
        public int PV { get; set; }
        public string Observacoes { get; set; }
        public string Categoria { get; set; }
    }
    public class DanoBasico
    {
        public string GdP;
        public string GeB;
        public DataTable tbDanos;

        public DanoBasico()
        {
            GdP = "";
            GeB = "";
        }
        public DanoBasico(string _GdP, string _GeB)
        {
            GdP = _GdP;
            GeB = _GeB;
        }

        public override string ToString() => "GdP: " + GdP + " \\ GeB: " + GeB;
    }
    public class DecimalTrackBar : TrackBar
    {
        private decimal _minimum = 0;
        private decimal _maximum = 100;
        private decimal _value = 0;

        public DecimalTrackBar()
        {
            base.Minimum = 0;
            base.Maximum = 100;
            base.Value = 0;
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DefaultValue(0)]
        public new decimal Minimum
        {
            get { return _minimum; }
            set
            {
                if (value >= _maximum)
                    throw new ArgumentException("O mínimo tem que ser menor que o máximo, mané.");

                _minimum = value;
                base.Minimum = 0;
                base.Maximum = (int)((_maximum - _minimum) / TickFrequency);
                base.Value = (int)((_value - _minimum) / TickFrequency);
                base.Invalidate();
            }
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DefaultValue(100)]
        public new decimal Maximum
        {
            get { return _maximum; }
            set
            {
                if (value <= _minimum)
                    throw new ArgumentException("O máximo tem que ser maior que o mínimo.");

                _maximum = value;
                base.Maximum = (int)((_maximum - _minimum) / TickFrequency);
                base.Value = (int)((_value - _minimum) / TickFrequency);
                base.Invalidate();
            }
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DefaultValue(0)]
        public new decimal Value
        {
            get { return _value; }
            set
            {
                if (value < _minimum || value > _maximum)
                    throw new ArgumentException("O valor precisa estar entre o máximo e o mínimo.");

                _value = value;
                base.Value = (int)((_value - _minimum) / TickFrequency);
                base.Invalidate();
            }
        }

        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DefaultValue(1)]
        public decimal TickFrequency { get; set; } = 1;

        protected override void OnScroll(EventArgs e)
        {
            _value = _minimum + (base.Value * TickFrequency);
            base.OnScroll(e);
        }
    }

    // Nao funciona! Não gera numeros aleatorios em tempo de execução, mas apenas quando usamos o F11!
    public static int rolaDados6Faces(int dados)
    {
        Random rnd = new Random();
        int soma = 0, i = 0;
        while (true)
        {
            int dado = rnd.Next(1, 6);
            soma = soma + dado;
            i++;

            if (i >= dados) break;
        }
        return soma;
    }

    public static bool IsControlInsideGroupBox(Control control, GroupBox groupBox)
    {
        // Navegar na hierarquia para verificar se o Parent corresponde ao GroupBox
        while (control != null)
        {
            if (control.Parent == groupBox)
                return true;

            control = control.Parent;
        }

        return false;
    }

    public static object ExtraiNumero(string input)
    {
        // Expressão regular para capturar números dentro de [] ou (), removendo também o símbolo de porcentagem
        string pattern = @"[\[\(]([-+]?\d*\.?\d+)%?[\]\)]";
        Match match = Regex.Match(input, pattern);

        if (match.Success)
        {
            string numeroStr = match.Groups[1].Value;

            // Primeiro tenta converter para int, se falhar, converte para float
            if (int.TryParse(numeroStr, out int intValue))
                return intValue;
            else if (float.TryParse(numeroStr, NumberStyles.Float, CultureInfo.InvariantCulture, out float floatValue))
                return floatValue;
        }

        return "Nenhum número encontrado";
    }

    public static System.Collections.Generic.Dictionary<string, int> modelos = new System.Collections.Generic.Dictionary<string, int>
    {
            {"Humano [0]", 1},
            {"Kobold [-60]", 2},
            {"Orc (Banestorm) [-22]", 3},
            {"Hobgoblin [-15]", 4},
            {"Orc (Fantasy) [-9]", 5},
            {"Gnomo [-7]", 6},
            {"Halfling ou Hobbit (Banestorm) [0]", 7},
            {"Carniçal [0]", 8},
            {"Gárgula [5]", 9},
            {"Meio-Orc [6]", 10},
            {"Minotauro [13]", 11},
            {"Goblin [19]", 12},
            {"Halfling ou Hobbit (Fantasy) [20]", 13},
            {"Máquina [25]", 14},
            {"Meio-Elfo [27]", 15},
            {"Ogro [28]", 16},
            {"Lobisomem na forma Crinos (Fantasy) [29]", 17},
            {"Elfo Negro [31]", 18},
            {"Anão [35]", 19},
            {"Felinóide [35]", 20},
            {"Elfo (Banestorm) [41]", 21},
            {"Sereia [52]", 22},
            {"Reptante [58]", 23},
            {"Troll (Fantasy) [68]", 24},
            {"Elfo (Fantasy) [70]", 25},
            {"Peixe-Diabo [70]", 26},
            {"Vampiro (Fantasy) [80]", 27},
            {"Wight ou Alma-Penada [80]", 28},
            {"Centauro [90]", 29},
            {"Golfinho (Banestorm) [92]", 30},
            {"Centauro (Banestorm) [100]", 31},
            {"Lich [105]", 32},
            {"Gigante [122]", 33},
            {"Imp [125]", 34},
            {"Espírito Ancestral [125]", 35},
            {"Medusa [139]", 36},
            {"Fada [140]", 37},
            {"Vampiro (MB) [150]", 38},
            {"Entidade Astral (MB) [171]", 39},
            {"Troll (Banestorm) [171]", 40},
            {"Fantasma [175]", 41},
            {"Dragão (MB) [260]", 42},
            {"Espírito (MB) [261]", 43},
            {"Dragão (Fantasy) [300]", 44},
            {"Corpo de Água (Metacaracterística Elemental) [175]", 45},
            {"Corpo de Ar (Metacaracterística Elemental) [36]", 46},
            {"Corpo de Gelo (Metacaracterística Elemental) [99]", 47},
            {"Corpo de Metal (Metacaracterística Elemental) [175]", 48},
            {"Corpo de Pedra (Metacaracterística Elemental) [140]", 49},
            {"Corpo de Terra (Metacaracterística Elemental) [175]", 50},
            {"Ictioide (Metacaracterística Morfológica) [-50]", 51},
            {"Quadrúpede (Metacaracterística Morfológica) [-35]", 52},
            {"Veículo Terrestre (Metacaracterística Morfológica) [-100]", 53},
            {"Vermiforme (Metacaracterística Morfológica) [-35]", 54},
            {"Cavalo [-41]", 55},
            {"Zebra [-17]", 56},
            {"Burro [-24]", 57},
            {"Cavalo Selvagem [-16]", 58},
            {"Cavalo de Batalha [-32]", 59},
            {"Cavalo de Sela [-41]", 60},
            {"Canguru [3]", 61},
            {"Elefante da Savana [175]", 62},
            {"Mamute [238]", 63},
            {"Coelho [-81]", 64},
            {"Capivara [-48]", 64},
            {"Porquinho da Índia [-175]", 64},
            {"Chimpanzé [15]", 64},
            {"Gorila [47]", 64},
            {"Neandertal [-4]", 64},
            {"Gibão [18]", 64},
            {"Lêmur [-17]", 65},
            {"Hiena [10]", 66},
            {"Gato Doméstico [-65]", 67},
            {"Lince [3]", 68},
            {"Leopardo [49]", 69},
            {"Leão [57]", 70},
            {"Tigre [74]", 71},
            {"Tigre Dentes-de-Sabre [78]", 72},
            {"Sabujo [-82]", 73},
            {"Cão de Guarda [-51]", 74},
            {"Pitbull [-78]", 75},
            {"Lobo [9]", 75},
            {"Raposa [-34]", 77},
            {"Urso Negro [71]", 78},
            {"Urso Cinzento [62]", 79},
            {"Urso Panda [11]", 80},
            {"Leão Marinho [88]", 81},
            {"Foca [22]", 82},
            {"Morsa [52]", 83},
            {"Rinocente Negro [32]", 84},
            {"Rinoceronte Branco [45]", 85},
            {"Camelo [47]", 86},
            {"Dromedário [31]", 87},
            {"Lhama [11]", 88},
            {"Hipopótamo [5]", 89},
            {"Baleia Azul [188]", 90},
            {"Golfinho [66]", 91},
            {"Orca [160]", 92},
            {"Porco Selvagem (médio) [14]", 93},
            {"Porco Selvagem (grande) [47]", 94},
            {"Porco Doméstico (médio) [-64]", 95},
            {"Porco Doméstico (grande) [-31]", 96},
            {"Alce [42]", 97},
            {"Cervo [29]", 98},
            {"Girafa [75]", 99},
            {"Boi [-5]", 100},
            {"Vaca [-18]", 101},
            {"Bisão [8]", 102},
            {"Búfalo [1]", 103},
            {"Cabra Doméstica [29]", 104},
            {"Cabra Montesa [60]", 105},
            {"Ovelha [-57]", 106},
            {"Cobra [-89]", 107},
            {"Mamba [-36]", 108},
            {"Cobra Coral [-124]", 109},
            {"Píton (maior) [-7]", 110},
            {"Boa [-9]", 111},
            {"Dragão de Komodo [22]", 112},
            {"Lagarto de Guila [-120]", 113},
            {"Crocodilo (médio) [-6]", 114},
            {"Crocodilo (grande) [75]", 115},
            {"Alossauro [60]", 116},
            {"Giganotossauro [61]", 117},
            {"Velociraptor [43]", 118},
            {"Grande Tubarão Branco [118]", 119},
            {"Tubarão Tigre [92]", 120},
            {"Tubarão Martelo [85]", 121},
            {"Tubarão Comum [-11]", 122},
            {"Manta [-31]", 123},
            {"Arraia (grande) [101]", 124},
            {"Arraia (média) [-41]", 125},
            {"Elfo (Amet-Su) [35]", 126},
            {"Elfo Negro (Amet-Su) [47]", 127},
            {"Anão (Amet-Su) [50]", 128},
            {"Orc (Amet-Su) [17]", 129},
            {"Ogro (Amet-Su) [-20]", 130},
            {"Kooka (Amet-Su) [92]", 131},
            {"Yamani Fêmea (Amet-Su) [65]", 132},
            {"Yamani Macho (Amet-Su) [40]", 133},
            {"Yamani Mohan (Amet-Su) [0]", 134},
            {"Fada (Amet-Su) [86]", 135},
            {"Curupira (Amet-Su) [76]", 136},
            {"Saci (Amet-Su) [45]", 137},
            {"Zumbi Recém-Falecido (Amet-Su) [40]", 138},
            {"Zumbi Putrefato (Amet-Su) [-20]", 139},
            {"Esqueleto Comum (Amet-Su) [-142]", 140},
            {"Golfinho (Amet-Su) [72]", 141},
            {"Forma de Lobo (Amet-Su) [44]", 142},
            {"Forma Crinos (Amet-Su) [110]", 143},
            {"Forma de Javali (Amet-Su) [42]", 144}
    };

    public static decimal[,] arrayBC = new decimal[,] { // o segundo elemento de cada linha representa a BC e a carga Nenhuma (0)
                {1,  0.1m, 0.2m, 0.3m,  0.6m,  1},
                {2,  0.4m, 0.8m, 1.2m,  2.4m,  4},
                {3,  0.9m, 1.8m, 2.7m,  5.4m,  9},
                {4,  1.6m, 3.2m, 4.8m,  9.6m,  16},
                {5,  2.5m, 5m,   7.5m,  15m,   25},
                {6,  3.6m, 7.2m, 10.8m, 21.6m, 36},
                {7,  4.9m, 9.8m, 14.7m, 29.4m, 49},
                {8,  6m,   12m,  18m,   36m,   60},
                {9,  8m,   16m,  24m,   48m,   80},
                {10, 10m,  20m,  30m,   60m,   100},
                {11, 12m,  24m,  36m,   72m,   120},
                {12, 14m,  28m,  42m,   84m,   140},
                {13, 17m,  34m,  51m,   102m,  170},
                {14, 20m,  40m,  60m,   120m,  200},
                {15, 23m,  46m,  69m,   138m,  230},
                {16, 26m,  52m,  78m,   156m,  260},
                {17, 29m,  58m,  87m,   174m,  290},
                {18, 32m,  64m,  96m,   192m,  320},
                {19, 36m,  72m,  102m,  216m,  360},
                {20, 40m,  80m,  120m,  240m,  400}
};

    public static decimal[,] arrayModificadorMT = new decimal[,] { // MP pag 550
                {-15, 0.005M },
                {-14, 0.008M },
                {-13, 0.012M },
                {-12, 0.017M },
                {-11, 0.025M },
                {-10, 0.05M },
                {-9, 0.07M },
                {-8, 0.1M },
                {-7, 0.15M },
                {-6, 0.2M },
                {-5, 0.3M },
                {-4, 0.5M },
                {-3, 0.7M },
                {-2, 1 },
                {-1, 1.5M },
                {0, 2},
                {1, 3},
                {2, 5},
                {3, 7},
                {4, 10},
                {5, 15},
                {6, 20},
                {7, 30},
                {8, 50},
                {9, 70},
                {10, 100},
                {11, 150},
                {12, 200},
                {13, 300},
                {14, 500},
                {15, 700},
                {16, 1000},
                {17, 1500},
                {18, 2000},
                {19, 3000},
                {20, 5000},
                {21, 7000},
                {22, 10000},
                {23, 15000},
                {24, 20000},
                {25, 30000},
                {26, 50000},
                {27, 70000},
                {28, 100000},
                {29, 150000},
                {30, 200000}
            };

    public static decimal[,] arrayMT = new decimal[,] { // MP pag 550
                {-10, 0.005M }, // MT, Maior Proporção
                {-9, 0.007M },
                {-8, 0.1M },
                {-7, 0.15M },
                {-6, 0.2M },
                {-5, 0.3M },
                {-4, 0.5M },
                {-3, 0.7M },
                {-2, 1 },
                {-1, 1.5M },
                {0, 2},
                {1, 3},
                {2, 5},
                {3, 7},
                {4, 10},
                {5, 15},
                {6, 20},
                {7, 30},
                {8, 50},
                {9, 70},
                {10, 100},
                {11, 150},
                {12, 200},
                {13, 300},
                {14, 500},
                {15, 700},
                {16, 1000},
                {17, 1500},
                {18, 2000},
                {19, 3000},
                {20, 5000},
                {21, 7000},
                {22, 10000},
                {23, 15000},
                {24, 20000},
                {25, 30000},
                {26, 50000},
                {27, 70000},
                {28, 100000},
                {29, 150000},
                {30, 200000}
            };

    public static decimal[,] arrayVelDist = new decimal[,] {
                { 0, 2}, // 0 0, 0 1
                {-1, 3}, // 1 0, 1 1
                {-2, 5}, // 2 0, 2 1
                {-3, 7}, // 3 0, 3 1
                {-4, 10},// 4 0, 4 1
                {-5, 15},
                {-6, 20},
                {-7, 30},
                {-8, 50},
                {-9, 70},
                {-10, 100},
                {-11, 150},
                {-12, 200},
                {-13, 300},
                {-14, 500},
                {-15, 700},
                {-16, 1000},
                {-17, 1500},
                {-18, 2000},
                {-19, 3000},
                {-20, 5000},
                {-21, 7000},
                {-22, 10000},
                {-23, 15000},
                {-24, 20000},
                {-25, 30000},
                {-26, 50000},
                {-27, 70000},
                {-28, 100000},
                {-29, 150000},
                {-30, 200000}
            };

    public static decimal[,] arrayPesoDistancia = new decimal[,] { // Pag 349 MB
                {0.05M, 3.5M}, //Coef. Peso, Mod Dist.
                {0.1M, 2.5M},
                {0.15M, 2},
                {0.2M, 1.5M},
                {0.25M, 1.2M},
                {0.3M, 1.1M},
                {0.4M, 1M},
                {0.5M, 0.8M},
                {0.75M, 0.7M},
                {1, 0.6M},
                {1.5M, 0.4M},
                {2, 0.3M},
                {2.5M, 0.25M},
                {3, 0.2M},
                {4, 0.15M},
                {5, 0.12M},
                {6, 0.1M},
                {7, 0.09M},
                {8, 0.08M},
                {9, 0.07M},
                {10, 0.06M},
                {12, 0.05M},
            };

    public static decimal[,] arrayVelocidadeQueda = new decimal[,]
    {
                {1, 5}, // MB 431  Altura da Queda (em m), Velocidade (m/s). Equivale a raiz de (21,4 * dist * gravidade)
                {2, 7},
                {3, 8},
                {4, 9},
                {5, 10},
                {6, 11},
                {7, 12},
                {8, 13},
                {9, 14},
                {10, 15},
                {11, 15},
                {12, 16},
                {13, 17},
                {14, 17},
                {15, 18},
                {16, 19},
                {17, 19},
                {18, 20},
                {19, 20},
                {20, 21},
                {21, 21},
                {22, 22},
                {23, 22},
                {24, 23},
                {25, 23},
                {26, 24},
                {27, 24},
                {28, 25},
                {29, 25},
                {30, 26},
                {31, 26},
                {32, 26},
                {33, 27},
                {34, 27},
                {35, 28},
                {36, 28},
                {37, 28},
                {38, 29},
                {39, 29},
                {40, 30},
                {41, 30},
                {42, 30},
                {43, 31},
                {44, 31},
                {45, 31},
                {46, 32},
                {47, 32},
                {48, 32},
                {49, 33},
                {50, 33},
                {51, 33},
                {52, 34},
                {53, 34},
                {54, 34},
                {55, 35},
                {56, 35},
                {57, 35},
                {58, 36},
                {59, 36},
                {60, 36},
                {61, 36},
                {62, 37},
                {63, 37},
                {64, 37},
                {65, 38},
                {66, 38},
                {67, 38},
                {68, 39},
                {69, 39},
                {70, 39},
                {71, 39},
                {72, 40},
                {73, 40},
                {74, 40},
                {75, 40},
                {76, 41},
                {77, 41},
                {78, 41},
                {79, 41},
                {80, 42},
                {81, 42},
                {82, 42},
                {83, 43},
                {84, 43},
                {85, 43},
                {86, 43},
                {87, 44},
                {88, 44},
                {89, 44},
                {90, 44},
                {91, 45},
                {92, 45},
                {93, 45},
                {94, 45},
                {95, 45},
                {96, 46},
                {97, 46},
                {98, 46},
                {99, 46},
                {100, 47},
                {101, 47},
                {102, 47},
                {103, 47},
                {104, 48},
                {105, 48},
                {106, 48},
                {107, 48},
                {108, 48},
                {109, 49},
                {110, 49},
                {111, 49},
                {112, 49},
    };
    public static decimal VelocidadeBasica(decimal ht, decimal dx)
    {
        return ((ht + dx) / 4);
    }
    public static decimal BaseCarga(decimal st)
    {
        return (st * st) / 10;
    }
    public static decimal RedutorVelocidadeDistancia(decimal velocidadeDistanciaMetros)
    {
        decimal valor = velocidadeDistanciaMetros;

        int rows = Gurps.arrayVelDist.GetLength(0);

        for (int i = 0; i < rows; i++)
        {
            decimal limite = Gurps.arrayVelDist[i, 1];
            decimal mod = Gurps.arrayVelDist[i, 0];

            if (valor <= limite)
                return mod;
        }

        // Se passou de todos os limites, devolve o último modificador (pior caso)
        return Gurps.arrayVelDist[rows - 1, 0];

        /*
        decimal mod = 0;

        if (velocidadeDistanciaMetros > 1)
            for (int x = 0; x < Gurps.arrayVelDist.GetLength(0); x += 1) // Linhas (várias)
            {
                if (Gurps.arrayVelDist[x, 1] > velocidadeDistanciaMetros)
                {
                    mod = Gurps.arrayVelDist[x - 1, 0];
                    break;
                }
            }

        return mod;
        */
    }
    public static decimal RedutorLongaDistanciaMagiasInformacao(decimal distanciaEmMetros)
    {
        if (distanciaEmMetros < 201) return 0;
        else if (distanciaEmMetros > 200 && distanciaEmMetros < 501) return -1;
        else if (distanciaEmMetros > 500 && distanciaEmMetros < 1001) return -2;
        else if (distanciaEmMetros > 1000 && distanciaEmMetros < 3001) return -3;
        else if (distanciaEmMetros > 3000 && distanciaEmMetros < 10001) return -4;
        else if (distanciaEmMetros > 10000 && distanciaEmMetros < 30001) return -5;
        else if (distanciaEmMetros > 30000 && distanciaEmMetros < 100001) return -6;
        else if (distanciaEmMetros > 100000 && distanciaEmMetros < 300001) return -7;
        else if (distanciaEmMetros > 300000 && distanciaEmMetros < 1000001) return -8;
        else
        {
            return -10;
        }
    }
    public static decimal RedutorTamanho(decimal tamanhoMetros, Boolean formatoCaixa)
    {
        decimal mod = 0;
        for (int x = 0; x < arrayModificadorMT.GetLength(0); x++)
        {
            if (Gurps.arrayModificadorMT[x, 1] >= tamanhoMetros)
            {
                mod = Gurps.arrayModificadorMT[x, 0];
                break;
            }
        }

        if (formatoCaixa == true) mod = mod + 2;

        return mod;
    }
    public static decimal DistanciaArremesso(decimal coeficientePeso, decimal ST, decimal gravidade)
    {
        decimal dist = 0;

        for (int x = 0; x < Gurps.arrayPesoDistancia.GetLength(0); x += 1) // Linhas
        {
            if (Gurps.arrayPesoDistancia[x, 0] > coeficientePeso)
            {
                dist = Gurps.arrayPesoDistancia[x, 1] * ST;
                break;
            }
        }

        return dist * 1 / gravidade;
    }
    
    // Caixa é para criaturas em formato de caixa, nao-humano
    public static decimal MT(decimal tamanhoMetros, Boolean caixa)
    {
        decimal mod = Gurps.arrayMT[arrayMT.GetLength(0) - 1, 0];
        for (int x = 0; x < arrayMT.GetLength(0); x++)
        {
            if (Gurps.arrayMT[x, 1] >= tamanhoMetros)
            {
                mod = Gurps.arrayMT[x, 0];
                break;
            }
        }

        if (caixa == true)
            mod = mod + 2;

        return mod;
    }
    public static decimal AlturaMaxima(decimal MT)
    {
        decimal tamanho = 0;
        for (int x = 0; x < arrayMT.GetLength(0); x++)
        {
            if (Gurps.arrayMT[x, 0] > MT)
            {
                tamanho = Gurps.arrayMT[x - 1, 1];
                break;
            }
        }

        return tamanho;
    }
    public static Decimal VelocidadeColisaoAte112m(int alturaMetros) // MB 431
    {
        for (int i = 0; i < Gurps.arrayVelocidadeQueda.GetLength(0); i++)
        {
            if (Gurps.arrayVelocidadeQueda[i, 0] == alturaMetros)
            {
                return arrayVelocidadeQueda[i, 1];
            }
        }

        return -1;
    }

    public static Decimal VelocidadeColisao(decimal alturaMetros, decimal gravidade) // MB 431
    {
        return (Decimal) Math.Round(Math.Sqrt((double)alturaMetros * (double)gravidade * 21.4));
    }

    public static DanoBasico DanoBasicoPorST(int st)
    {
        if (st <= 0)
            throw new ArgumentOutOfRangeException(nameof(st), "ST deve ser maior que zero.");

        Dictionary<int, DanoBasico> tabela = new Dictionary<int, DanoBasico>
        {
        { 1,  new DanoBasico("1d-6", "1d-5") },
        { 2,  new DanoBasico("1d-6", "1d-5") },
        { 3,  new DanoBasico("1d-5", "1d-4") },
        { 4,  new DanoBasico("1d-5", "1d-4") },
        { 5,  new DanoBasico("1d-4", "1d-3") },
        { 6,  new DanoBasico("1d-4", "1d-3") },
        { 7,  new DanoBasico("1d-3", "1d-2") },
        { 8,  new DanoBasico("1d-3", "1d-2") },
        { 9,  new DanoBasico("1d-2", "1d-1") },
        { 10, new DanoBasico("1d-2", "1d") },
        { 11, new DanoBasico("1d-1", "1d+1") },
        { 12, new DanoBasico("1d-1", "1d+2") },
        { 13, new DanoBasico("1d", "2d-1") },
        { 14, new DanoBasico("1d", "2d") },
        { 15, new DanoBasico("1d+1", "2d+1") },
        { 16, new DanoBasico("1d+1", "2d+2") },
        { 17, new DanoBasico("1d+2", "3d-1") },
        { 18, new DanoBasico("1d+2", "3d") },
        { 19, new DanoBasico("2d-1", "3d+1") },
        { 20, new DanoBasico("2d-1", "3d+2") },
        { 21, new DanoBasico("2d", "4d-1") },
        { 22, new DanoBasico("2d", "4d") },
        { 23, new DanoBasico("2d+1", "4d+1") },
        { 24, new DanoBasico("2d+1", "4d+2") },
        { 25, new DanoBasico("2d+2", "5d-1") },
        { 26, new DanoBasico("2d+2", "5d") },
        { 27, new DanoBasico("3d-1", "5d+1") },
        { 28, new DanoBasico("3d-1", "5d+1") },
        { 29, new DanoBasico("3d", "5d+2") },
        { 30, new DanoBasico("3d", "5d+2") },
        { 31, new DanoBasico("3d+1", "6d-1") },
        { 32, new DanoBasico("3d+1", "6d-1") },
        { 33, new DanoBasico("3d+2", "6d") },
        { 34, new DanoBasico("3d+2", "6d") },
        { 35, new DanoBasico("4d-1", "6d+1") },
        { 36, new DanoBasico("4d-1", "6d+1") },
        { 37, new DanoBasico("4d", "6d+2") },
        { 38, new DanoBasico("4d", "6d+2") },
        { 39, new DanoBasico("4d+1", "7d-1") },
        { 40, new DanoBasico("4d+1", "7d-1") },
        { 41, new DanoBasico("4d+2", "7d-1") },
        { 42, new DanoBasico("4d+2", "7d") },
        { 43, new DanoBasico("5d-1", "7d") },
        { 44, new DanoBasico("5d-1", "7d+1") },
        { 45, new DanoBasico("5d", "7d+1") },
        { 46, new DanoBasico("5d", "7d+1") },
        { 47, new DanoBasico("5d+1", "7d+2") },
        { 48, new DanoBasico("5d+1", "7d+2") },
        { 49, new DanoBasico("5d+2", "8d-1") },
        { 50, new DanoBasico("5d+2", "8d-1") },
        { 51, new DanoBasico("5d+2", "8d-1") },
        { 52, new DanoBasico("6d-1", "8d") },
        { 53, new DanoBasico("6d-1", "8d") },
        { 54, new DanoBasico("6d", "8d+1") },
        { 55, new DanoBasico("6d", "8d+1") },
        { 56, new DanoBasico("6d+1", "8d+2") },
        { 57, new DanoBasico("6d+1", "8d+2") },
        { 58, new DanoBasico("6d+2", "9d-1") },
        { 59, new DanoBasico("6d+2", "9d-1") },
        { 60, new DanoBasico("7d-1", "9d") },
        { 61, new DanoBasico("7d-1", "9d") },
        { 62, new DanoBasico("7d", "9d+1") },
        { 63, new DanoBasico("7d", "9d+1") },
        { 64, new DanoBasico("7d+1", "9d+2") },
        { 65, new DanoBasico("7d+1", "9d+2") },
        { 66, new DanoBasico("7d+2", "9d+2") },
        { 67, new DanoBasico("7d+2", "10d-1") },
        { 68, new DanoBasico("8d-1", "10d-1") },
        { 69, new DanoBasico("8d-1", "10d") },
        { 70, new DanoBasico("8d", "10d") },
        { 71, new DanoBasico("8d", "10d") },
        { 72, new DanoBasico("8d+1", "10d+1") },
        { 73, new DanoBasico("8d+1", "10d+1") },
        { 74, new DanoBasico("8d+2", "10d+2") },
        { 75, new DanoBasico("8d+2", "10d+2") },
        { 76, new DanoBasico("8d+2", "10d+2") },
        { 77, new DanoBasico("9d-1", "11d-1") },
        { 78, new DanoBasico("9d-1", "11d-1") },
        { 79, new DanoBasico("9d", "11d") },
        { 80, new DanoBasico("9d", "11d") },
        { 81, new DanoBasico("9d", "11d") },
        { 82, new DanoBasico("9d+1", "11d+1") },
        { 83, new DanoBasico("9d+1", "11d+1") },
        { 84, new DanoBasico("9d+2", "11d+2") },
        { 85, new DanoBasico("9d+2", "11d+2") },
        { 86, new DanoBasico("9d+2", "11d+2") },
        { 87, new DanoBasico("10d-1", "12d-1") },
        { 88, new DanoBasico("10d-1", "12d-1") },
        { 89, new DanoBasico("10d", "12d") },
        { 90, new DanoBasico("10d", "12d") },
        { 91, new DanoBasico("10d", "12d") },
        { 92, new DanoBasico("10d+1", "12d+1") },
        { 93, new DanoBasico("10d+1", "12d+1") },
        { 94, new DanoBasico("10d+2", "12d+2") },
        { 95, new DanoBasico("10d+2", "12d+2") },
        { 96, new DanoBasico("10d+2", "12d+2") },
        { 97, new DanoBasico("11d-1", "13d-1") },
        { 98, new DanoBasico("11d-1", "13d-1") },
        { 99, new DanoBasico("11d", "13d") },
        { 100,new DanoBasico("11d", "13d") }
        };

        if (st <= 100)
            return tabela[st];
        else
            return DanoBasicoAcimaDe100(st);
    }

    public static DanoBasico DanoBasicoPorST(decimal st)
    {
        return DanoBasicoPorST(Convert.ToInt32(st));
    }

    public static string AjustarDano(string dano, int modificador, Boolean porDado)
    {
        dano = dano.Trim().ToLower();

        int posD = dano.IndexOf('d');

        if (posD < 1)
            throw new ArgumentException("Formato inválido.");

        int dados = int.Parse(dano.Substring(0, posD));

        int mod = 0;

        if (posD < dano.Length - 1)
            mod = int.Parse(dano.Substring(posD + 1));

        // Ajuste por dado
        if (porDado)
        {
            mod += modificador * dados;

            if (mod > 0)
                return $"{dados}d+{mod}";
            else if (mod < 0)
                return $"{dados}d{mod}";
            else
                return $"{dados}d";
        }

        // -----------------------------
        // Ajuste normal (sua lógica atual)
        // -----------------------------

        int indice;

        if (dados == 1)
        {
            indice = mod + 6;
        }
        else
        {
            indice = 9 + (dados - 2) * 4 + (mod + 1);
        }

        indice += modificador;

        if (indice < 0)
            indice = 0;

        if (indice <= 8)
        {
            int novoMod = indice - 6;

            if (novoMod > 0)
                return $"1d+{novoMod}";
            else if (novoMod < 0)
                return $"1d{novoMod}";
            else
                return "1d";
        }
        else
        {
            int resto = indice - 9;

            int novosDados = 2 + (resto / 4);

            int[] mods = { -1, 0, 1, 2 };

            int novoMod = mods[resto % 4];

            if (novoMod > 0)
                return $"{novosDados}d+{novoMod}";
            else if (novoMod < 0)
                return $"{novosDados}d{novoMod}";
            else
                return $"{novosDados}d";
        }
    }

    private static DanoBasico DanoBasicoAcimaDe100(int st)
    {
        if (st <= 100)
            throw new ArgumentOutOfRangeException(nameof(st));

        int dezenasAcimaDe100 = (st - 100) / 10;
        int resto = (st - 100) % 10;

        int bonusBase = dezenasAcimaDe100 * 4;
        int bonusInterpolado = (resto * 4) / 10;

        int bonusTotal = bonusBase + bonusInterpolado;

        return new DanoBasico(
            AjustarDano("11d", bonusTotal, false),
            AjustarDano("13d", bonusTotal, false)
        );
    }

    private static int IndiceDano(string dano)
    {
        dano = dano.Trim().ToLower();

        int posD = dano.IndexOf('d');

        int dados = int.Parse(dano.Substring(0, posD));
        int mod = 0;

        if (posD < dano.Length - 1)
            mod = int.Parse(dano.Substring(posD + 1));

        if (dados == 1)
            return mod + 6;

        return 9 + (dados - 2) * 4 + (mod + 1);
    }
    public static int RedutorCarga(decimal st, decimal cargaKg)
    {
        int redutor = 0;

        decimal bc = BaseCarga(st);
        if (st > 8) bc = Math.Round(bc);
        foreach (int mult in new int[] { 1, 2, 3, 6, 10 })
        {
            if (cargaKg <= mult * bc)
            {
                return redutor;
            }
            redutor--;
        }
        return redutor;
    }

    public static void TrataLabel(int mod, Label label)
    {
        if (mod < 0) label.ForeColor = System.Drawing.Color.OrangeRed;
        else if (mod == 0) label.ForeColor = System.Drawing.Color.Black;
        else
        {
            label.ForeColor = System.Drawing.Color.RoyalBlue;
        }

        if (mod > 0)
            label.Text = "+" + mod;
        else
            label.Text = mod.ToString();
    }

    public static String MontaDano(decimal dano)
    {
        String SDano = "";
        if (dano < 1)
        {
            if (dano <= 0.25M)
            {
                SDano = "1d-3";
            }
            else if (dano <= 0.5M)
            {
                SDano = "1d-2";
            }
            else
            {
                SDano = "1d-1";
            }
        }
        else
        {
            decimal fracao = dano - Math.Truncate(dano);

            if (fracao >= 0.5M)
            {
                dano = dano + 1;
            }
            dano = Math.Truncate(dano);

            SDano = dano.ToString() + "d";
        }

        return SDano;
    }

    public static String DanoColisao (Decimal pvObjeto, Decimal distancia, Decimal gravidade) // MB 431
    {
        return Gurps.MontaDano((pvObjeto * Gurps.VelocidadeColisao(distancia, gravidade))/100);
    }

    public static String DanoQueda (Decimal pvObjeto, Decimal distancia, Decimal gravidade)
    {
        return Gurps.MontaDano((pvObjeto * 2 * Gurps.VelocidadeColisao(distancia, gravidade)) / 100);
    }

    public static decimal DanoMaximo(String parada)
    {
        int dados = 0;
        int complemento = 0;
        decimal danomax = 0;

        try
        {
            dados = Convert.ToInt16(parada.Split('d')[0]);

            if (parada.Contains("+"))
                complemento = Convert.ToInt16(parada.Split('+')[1]);
            else if (parada.Contains("-"))
                complemento = Convert.ToInt16(parada.Split('-')[1]);
        }
        catch { }

        if (dados > 0)
        {
            danomax = (Decimal)((dados * 6) + complemento);
        }

        return danomax;
    }

    public static int PegaModCombobox(ComboBox cb)
    {
        int mod = 0;

        try
        {
            mod = Convert.ToInt16(cb.Text.Split('(')[1].Split(')')[0]);
        }
        catch { }

        return mod;
    }
    public static int bonusTiros(decimal tiros)
    {
        if (tiros <= 4) return 0;
        else if (tiros <= 8) return 1;
        else if (tiros <= 12) return 2;
        else if (tiros <= 16) return 3;
        else if (tiros <= 24) return 4;
        else if (tiros <= 49) return 5;
        else if (tiros <= 99) return 6;
        else if (tiros <= 200) return 7;
        else return 8;
    }

    // Sobrecarga para aceitar int
    public static int bonusTiros(int tiros)
    {
        return bonusTiros((decimal)tiros);
    }

    // Obtem numeros entre parenteses ou colchetes, com +, -, %, etc
    public static int ObterCustoBase(string texto)
    {
        var match = System.Text.RegularExpressions.Regex.Match(texto, @"[\[\(][^\d-]*([-+]?\d+)[^\d\)]*[\)\]]");

        return match.Success ? int.Parse(match.Groups[1].Value) : 0;
    }

    // Usa ObterCustoBase em todos os objetos CheckBox ou RadioButton com Checked TRUE em um conteiner e subcontainers
    public static int SomarCustosMarcados(Control container)
    {
        int total = 0;

        foreach (Control ctrl in container.Controls)
        {
            if (ctrl is CheckBox ck && ck.Checked)
            {
                total += ObterCustoBase(ck.Text);
            }
            else if (ctrl is RadioButton rb && rb.Checked)
            {
                total += ObterCustoBase(rb.Text);
            }
            else if (ctrl.HasChildren)
            {
                // Busca recursiva para controles que contêm outros controles
                total += SomarCustosMarcados(ctrl);
            }
        }

        return total;
    }
    public static int SomarCustosMarcados(Control container, string padrao, bool inclusivoExclusivo)
    {
        int total = 0;

        foreach (Control ctrl in container.Controls)
        {
            if (ctrl is CheckBox ck && ck.Checked && ControleAtendeFiltro(ck, padrao, inclusivoExclusivo))
            {
                total += ObterCustoBase(ck.Text);
            }
            else if (ctrl is RadioButton rb && rb.Checked && ControleAtendeFiltro(rb, padrao, inclusivoExclusivo))
            {
                total += ObterCustoBase(rb.Text);
            }

            if (ctrl.HasChildren)
            {
                total += SomarCustosMarcados(ctrl, padrao, inclusivoExclusivo);
            }
        }

        return total;
    }

    private static bool ControleAtendeFiltro(Control ctrl, string padrao, bool inclusivoExclusivo)
    {
        bool contemPadrao =
            (!string.IsNullOrWhiteSpace(ctrl.Name) &&
             ctrl.Name.IndexOf(padrao, StringComparison.OrdinalIgnoreCase) >= 0)
            ||
            (!string.IsNullOrWhiteSpace(ctrl.Text) &&
             ctrl.Text.IndexOf(padrao, StringComparison.OrdinalIgnoreCase) >= 0);

        return inclusivoExclusivo ? contemPadrao : !contemPadrao;
    }

    public static string MultiplicarDano(string dano, int multiplicador)
    {
        if (multiplicador <= 0)
            return "0";

        var match = System.Text.RegularExpressions.Regex.Match(
            dano.Trim(),
            @"^(\d+)d([+-]\d+)?$");

        if (!match.Success)
            throw new ArgumentException("Formato de dano inválido.");

        int dados = int.Parse(match.Groups[1].Value);

        int modificador = 0;
        if (match.Groups[2].Success)
            modificador = int.Parse(match.Groups[2].Value);

        double mediaOriginal = dados * 3.5 + modificador;
        double mediaFinal = mediaOriginal * multiplicador;

        int novosDados = (int)Math.Floor(mediaFinal / 3.5);
        int novoModificador = (int)Math.Round(mediaFinal - (novosDados * 3.5));

        while (novoModificador >= 4)
        {
            novosDados++;
            novoModificador -= 4;
        }

        while (novoModificador <= -4 && novosDados > 1)
        {
            novosDados--;
            novoModificador += 4;
        }

        if (novoModificador > 0)
            return $"{novosDados}d+{novoModificador}";

        if (novoModificador < 0)
            return $"{novosDados}d{novoModificador}";

        return $"{novosDados}d";
    }

}
