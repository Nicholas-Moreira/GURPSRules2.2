using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

// Usar essas totalizações aqui como padrao para os outros modulos
namespace GURPSRules
{
    public partial class FormAliados : Form
    {
        public FormAliados()
        {
            InitializeComponent();

            cbxPoder.SelectedIndex = 3;
            cbxQuantidade.SelectedIndex = 0;
            cbxFrequencia.SelectedIndex = 3;
        }

        private void cbxPoder_DropDownClosed(object sender, EventArgs e)
        {
            int custo = Gurps.ObterCustoBase(cbxPoder.GetItemText(cbxPoder.SelectedItem));
            lblPoder.Text = custo.ToString();

            /*
            decimal multfreq = 1, multint = 1;
            if (cbxQuantidade.SelectedIndex == 0) multint = 1;
            else if (cbxQuantidade.SelectedIndex == 1) multint = 6;
            else if (cbxQuantidade.SelectedIndex == 2) multint = 8;
            else if (cbxQuantidade.SelectedIndex == 3) multint = 10;
            else if (cbxQuantidade.SelectedIndex == 4) multint = 12;
            else multint = 0;
            lblIntencao.Text = "x" + multint.ToString();

            if (cbxFrequencia.SelectedIndex == 0) multfreq = 4m;
            else if (cbxFrequencia.SelectedIndex == 1) multfreq = 3m;
            else if (cbxFrequencia.SelectedIndex == 2) multfreq = 2m;
            else if (cbxFrequencia.SelectedIndex == 3) multfreq = 1m;
            else if (cbxFrequencia.SelectedIndex == 4) multfreq = 0.5m;
            else multfreq = 0;
            lblFrequencia.Text = "x" + multfreq.ToString();
            */
            /*
             * 1. Foi criada uma lista de multiplicadores, na mesma ordem dos índices dos ComboBoxes
             * 2. ElementAtOrDefault retorna o elemento correspondente ao índice (SelectedIndex); Se o índice estiver fora do intervalo (ex.: -1 ou maior que o array), retorna 0 (valor padrão para decimal). Evita IndexOutOfRangeException de forma segura.
             * 3. Esse código é mais conciso e mais fácil de manter ou adicionar novos itens
             */
            decimal[] intencaoMultipliers = { 1, 6, 8, 10, 12 };
            decimal[] frequenciaMultipliers = { 4m, 3m, 2m, 1m, 0.5m };

            decimal multint = intencaoMultipliers.ElementAtOrDefault(cbxQuantidade.SelectedIndex);
            decimal multfreq = frequenciaMultipliers.ElementAtOrDefault(cbxFrequencia.SelectedIndex);

            lblIntencao.Text = "x" + multint.ToString();
            lblFrequencia.Text = "x" + multfreq.ToString();

            custo = Convert.ToInt32(Math.Ceiling(custo * multint * multfreq));
            int multTotal = Gurps.SomarCustosMarcados(this);
            custo = Convert.ToInt32(Math.Ceiling(custo + (custo * multTotal / 100D)));

            lblCusto.Text = custo.ToString();
        }

        private void ckLacaio_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckLacaio.Checked) ckLacaioEscravo.Checked = false;
        }

        private void ckLacaioEscravo_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckLacaioEscravo.Checked) ckLacaio.Checked = false;
        }

        private void ckAfinidadeMorteSim_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckAfinidadeMorteSim.Checked) ckAfinidadeMorte.Checked = false;
        }

        private void ckAfinidadeMorte_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckAfinidadeMorte.Checked) ckAfinidadeMorteSim.Checked = false;
        }

        private void ckInvocavel_CheckStateChanged(object sender, EventArgs e)
        {
            if (ckInvocavel.Checked) 
                MessageBox.Show("Não é realizado teste de frequência no início da sessão; ao invés disso, é realizada uma manobra Concentrar com o teste de frequência de participação. Em caso de sucesso, o Aliado aparece próximo ao PdJ; em caso de falha, ele só poderá voltar a ser invocado após 24h.");
        }
    }
}
