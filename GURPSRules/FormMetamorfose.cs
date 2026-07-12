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
    public partial class FormMetamorfose : Form
    {
        decimal sumcusto = 0, summod = 0, maiscara = 0;

        IDictionary<string, int> soAnimais = null;
        IDictionary<string, int> soRacas = null;
        IDictionary<string, int> soMeta = null;
        public FormMetamorfose()
        {
            InitializeComponent();

            // Adicionado em 08/08, para facilitar encontrar os modelos por pontos. Obrigado, ChatGPT
            var sortedModelos = Gurps.modelos.OrderBy(item => GetNumberFromBracket(item.Key)).ToDictionary(item => item.Key, item => item.Value);
            Dictionary<string, int> modelosPorCusto = new Dictionary<string, int>(sortedModelos);

            cbxTemplatePrincipal.DataSource = new BindingSource(modelosPorCusto, null);
            cbxTemplatePrincipal.DisplayMember = "Key";
            cbxTemplatePrincipal.ValueMember = "Value";

            cbxTemplateMorfose.DataSource = new BindingSource(modelosPorCusto, null);
            cbxTemplateMorfose.DisplayMember = "Key";
            cbxTemplateMorfose.ValueMember = "Value";

            cbxFormasAlternativas.DataSource = new BindingSource(modelosPorCusto, null);
            cbxFormasAlternativas.DisplayMember = "Key";
            cbxFormasAlternativas.ValueMember = "Value";

            soAnimais = modelosPorCusto.Where(pair => pair.Value > 54).ToDictionary(pair => pair.Key, pair => pair.Value); // Selecao do dicionario apenas com bichos :)
            soRacas = modelosPorCusto.Where(pair => pair.Value > 125 || pair.Value < 45).ToDictionary(pair => pair.Key, pair => pair.Value); // Selecao do dicionario apenas com racas :)
            soMeta = modelosPorCusto.Where(pair => pair.Value > 45 && pair.Value < 55).ToDictionary(pair => pair.Key, pair => pair.Value); // Selecao do dicionario apenas com metacaracteristicas :)

            int index = cbxTemplatePrincipal.FindString("Humano [0]");
            cbxTemplatePrincipal.SelectedIndex = index;
            cbxTemplateMorfose.SelectedIndex = index;
            cbxAmostraMorfose.SelectedIndex = 0;
            cbxAbsorcaoMorfose.SelectedIndex = 0;
            nudPontuacaoMaxima_ValueChanged(null, null);
        }

        private void ckCosmetico_CheckedChanged(object sender, EventArgs e)
        {
            calculaCustoFormas();
        }

        private void splitContainer1_Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnZerar_Click_1(object sender, EventArgs e)
        {
            lbxTemplates.Items.Clear();

            sumcusto = 0;
            maiscara = 0;
            summod = 0;

            nudTemplate.Value = 0;

            tbxNomeTemplate.Text = "Template não listado";
            lblCustoFormaAlternada.Text = "0";
        }

        private void nudPontuacaoMaxima_ValueChanged(object sender, EventArgs e)
        {
            lbxDisponiveis.Items.Clear();

            if (rbTodos.Checked == true)
            {
                foreach (var item in Gurps.modelos.Keys)
                {
                    int custo = Convert.ToInt16(item.Split('[')[1].Split(']')[0]);

                    if (custo < nudPontuacaoMaxima.Value) lbxDisponiveis.Items.Add(item);
                }
            }
            else
            {
                foreach (var item in soAnimais.Keys)
                {
                    int custo = Convert.ToInt16(item.Split('[')[1].Split(']')[0]);

                    if (custo < nudPontuacaoMaxima.Value) lbxDisponiveis.Items.Add(item);
                }
            }

            cbxTemplateMorfose_SelectedIndexChanged(null, null);
        }

        private void cbxTemplateMorfose_SelectedIndexChanged(object sender, EventArgs e)
        {
            decimal custo = 0, summod = 0;

            string key = ((KeyValuePair<string, int>)cbxTemplateMorfose.SelectedItem).Key;
            int value = ((KeyValuePair<string, int>)cbxTemplateMorfose.SelectedItem).Value;

            int valor = Convert.ToInt16(key.Split('[')[1].Split(']')[0]);

            if (sender != null)
                nudPontuacaoMaxima.Value = valor - 1; // nao esta funcionando

            if (valor > nudPontuacaoMaxima.Value)
                custo = 100;
            else
            {
                custo = 100 + (nudPontuacaoMaxima.Value - valor);
            }

            foreach (Control c in splitContainer1.Panel2.Controls)
            {
                if (c is CheckBox)
                {
                    if (((CheckBox)c).Checked == true)
                    {
                        summod = summod + Convert.ToDecimal(c.Text.Split('[')[1].Split('%')[0]);
                    }
                }
            }

            if (cbxAbsorcaoMorfose.Text.Length > 0)
            {
                summod = summod + Convert.ToDecimal(cbxAbsorcaoMorfose.Text.Split('[')[1].Split('%')[0]);
            }

            if (cbxAmostraMorfose.Text.Length > 0)
            {
                summod = summod + Convert.ToDecimal(cbxAmostraMorfose.Text.Split('[')[1].Split('%')[0]);
            }

            if (summod < -80) summod = -80; // Evitar vantagem 0800 :)

            decimal porc = summod / 100;

            custo = custo + (custo * porc);

            lblCustoMorfose.Text = Math.Ceiling(custo).ToString();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            cbxTemplateMorfose_SelectedIndexChanged(null, null);
        }

        private void btnAnimais_Click(object sender, EventArgs e)
        {
            cbxTemplateMorfose.DataSource = new BindingSource(soAnimais, null);
            cbxTemplateMorfose.DisplayMember = "Key";
            cbxTemplateMorfose.ValueMember = "Value";
            Application.DoEvents();
        }

        private void btnAnimais2_Click(object sender, EventArgs e)
        {
        }

        private void rbAnimais_CheckedChanged(object sender, EventArgs e)
        {
            nudPontuacaoMaxima_ValueChanged(null, null);
        }

        private void label10_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show("Se o personagem possuir apenas uma Forma Alternativa, ela custa 15 pontos para um modelo racial construído com um número de pontos de personagem menor ou igual ao da forma original. Uma forma mais poderosa custa 15 pontos mais 90 % da diferença de custo entre o modelo original e a Forma Alternativa. Se o personagem tiver várias formas, pague o custo total da mais cara. As Formas Alternativas menos poderosas custam 15 pontos cada. O custo mínimo por forma continua sendo 15 pontos.\n\nO processo de transformação para qualquer forma e para voltar leva 10 segundos. Perdas de PV e PF são escalonadas na proporção dos valores totais da PV e PF da nova forma.");
        }

        private void label11_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show("Se o personagem for capaz de assumir qualquer modelo racial cujo valor em pontos é menor que o valor em pontos do seu modelo original, a Morfose custa 100 pontos. Isso coloca muitas formas à disposição do personagem — qualquer tipo de criatura que não for mais poderosa que sua forma original. No caso de um ser humano, isso significa gatos, insetos, corujas e lobos. Se o personagem for capaz de assumir formas mais poderosas, some a diferença entre o custo do modelo racial mais alto e o custo do modelo original aos 100 pontos básicos. Exemplo: um ser humano capaz de assumir qualquer modelo racial de até 75 pontos, pagaria 175 pontos pela Morfose. É possível aumentar esse limite com pontos de personagem adquiridos.\n\nO personagem sempre será capaz de assumir a forma de uma criatura que pode ser vista ou tocada por ele, desde que o custo do novo modelo racial não exceda o valor máximo permitido. Depois de assumir uma forma, o personagem pode memorizá-la ao se concentrar durante um minuto. Isso permite que ele assuma aquela forma a qualquer momento. O personagem é capaz de memorizar um número de formas igual à sua IQ. Se todos os seus “espaços” estiverem ocupados, será necessário eliminar uma criatura previamente memorizada (à escolha dele) para memorizar uma nova forma.\n\nO processo de transformação para qualquer forma e para voltar leva 10 segundos. Perdas de PV e PF são escalonadas na proporção dos valores totais da PV e PF da nova forma.");
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton[] radioButtons = { rbt1, rbt2, rbt3, rbt4 };

            if ((sender as RadioButton).Text.Contains("Animais"))
            {
                cbxFormasAlternativas.DataSource = new BindingSource(soAnimais, null);
                cbxFormasAlternativas.DisplayMember = "Key";
                cbxFormasAlternativas.ValueMember = "Value";
            }
            else if ((sender as RadioButton).Text.Contains("Meta"))
            {
                cbxFormasAlternativas.DataSource = new BindingSource(soMeta, null);
                cbxFormasAlternativas.DisplayMember = "Key";
                cbxFormasAlternativas.ValueMember = "Value";
            }
            else if ((sender as RadioButton).Text.Contains("Fantasia"))
            {
                cbxFormasAlternativas.DataSource = new BindingSource(soRacas, null);
                cbxFormasAlternativas.DisplayMember = "Key";
                cbxFormasAlternativas.ValueMember = "Value";
            }
            else
            {
                cbxFormasAlternativas.DataSource = new BindingSource(Gurps.modelos, null);
                cbxFormasAlternativas.DisplayMember = "Key";
                cbxFormasAlternativas.ValueMember = "Value";
            }
            
            Application.DoEvents();

        }

        private void rbCarga0_CheckedChanged(object sender, EventArgs e)
        {
            calculaCustoFormas();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (cbxFormasAlternativas.Items.Count > 0)
            {
                if (lbxTemplates.FindStringExact(cbxFormasAlternativas.Text) == -1)
                    lbxTemplates.Items.Add(cbxFormasAlternativas.Text);

                calculaCustoFormas();
            }
        }

        static int GetNumberFromBracket(string input)
        {
            int startIndex = input.IndexOf('[') + 1;
            int endIndex = input.IndexOf(']');

            if (startIndex >= 0 && endIndex >= 0)
            {
                string numberStr = input.Substring(startIndex, endIndex - startIndex);
                if (int.TryParse(numberStr, out int number))
                {
                    return number;
                }
            }

            return int.MaxValue; // Default value if parsing fails
        }

        private void cbxFormasAlternativas_DropDownClosed(object sender, EventArgs e)
        {
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            lbxTemplates.Items.Add(tbxNomeTemplate.Text + " [" + nudTemplate.Value + "]");

            calculaCustoFormas();
        }

        private void nudTemplate_ValueChanged(object sender, EventArgs e)
        {
        }

        private void calculaCustoFormas()
        {
            string key = ((KeyValuePair<string, int>)cbxTemplatePrincipal.SelectedItem).Key;
            int value = ((KeyValuePair<string, int>)cbxTemplatePrincipal.SelectedItem).Value;

            decimal templatePrincipal = Convert.ToDecimal(key.Split('[')[1].Split(']')[0]);

            // 1) Acho a forma mais cara dentre todas
            // Mudança em 19/09/23: Descobri no GCA que os modificadores incidem apenas nos 15 (x formas) pontos, não no valor total!
            // 2) Cada forma vale 15

            maiscara = 0;
            sumcusto = 0;
            summod = 0;

            foreach (String s in lbxTemplates.Items)
            {
                decimal custo = Convert.ToDecimal(s.Split('[')[1].Split(']')[0]);

                if (maiscara == 0 || custo > maiscara)
                    maiscara = custo;

                sumcusto += 15;
            }

            if (maiscara > templatePrincipal) // Paga-se 90% da diferença apenas uma vez, e apenas se a mais cara for maior que o template principal
                maiscara = maiscara * 0.9m;
            else
                maiscara = 0;

            foreach (Control c in splitContainer1.Panel1.Controls)
            {
                if (c is CheckBox)
                {
                    if (((CheckBox)c).Checked == true)
                    {
                        summod = summod + Convert.ToDecimal(c.Text.Split('[')[1].Split('%')[0]);
                    }
                }
            }

            if (rbCarga0.Checked == false)
            {
                foreach (Control c in gbxAbsorcao.Controls)
                {
                    if (c is RadioButton)
                    {
                        if (((RadioButton)c).Checked == true)
                        {
                            summod = summod + Convert.ToDecimal(c.Text.Split('[')[1].Split('%')[0]);
                        }
                    }
                }
            }

            if (summod < -80) summod = -80; // Evitar vantagem 0800 :)

            decimal aumento = (summod / 100) * sumcusto;

            sumcusto = sumcusto + aumento + maiscara;

            lblCustoFormaAlternada.Text = Math.Ceiling(sumcusto).ToString();
        }
    }
}
