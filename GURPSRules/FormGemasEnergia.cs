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
    public partial class FormGemasEnergia : Form
    {
        int custoMin = 0;

        public FormGemasEnergia()
        {
            InitializeComponent();
            lblObs.Text = "Observações:\n- NH Mínimo do encantamento igual a 16\n- 17 e 18 constituem SEMPRE Falha Crítica\n- Falhas comuns atribuem Peculiaridades (Quirks) à gema\n- Duas falhas consecutivas implicam que nenhum ponto a mais pode ser inserido na gema\n- Uma Falha Crítica destruirá a gema e o material usado\n- Apenas a mágica \"Analisar Magia\" pode informar quais Peculiaridades estão contidas numa gema";
            cbxEnergizar.SelectedIndex = 3;
        }

        private void cbxEnergizar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxEnergizar.SelectedIndex == 0) lblCusto.Text = "70";
            else if (cbxEnergizar.SelectedIndex == 1) lblCusto.Text = "165";
            else if (cbxEnergizar.SelectedIndex == 2) lblCusto.Text = "280";
            else if (cbxEnergizar.SelectedIndex == 3) lblCusto.Text = "425";
            else if (cbxEnergizar.SelectedIndex == 4) lblCusto.Text = "595";
            else if (cbxEnergizar.SelectedIndex == 5) lblCusto.Text = "790";
            else if (cbxEnergizar.SelectedIndex == 6) lblCusto.Text = "1000";
            else if (cbxEnergizar.SelectedIndex == 7) lblCusto.Text = "1300";
            else if (cbxEnergizar.SelectedIndex == 8) lblCusto.Text = "1550";
            else if (cbxEnergizar.SelectedIndex == 9) lblCusto.Text = "1900";
            else if (cbxEnergizar.SelectedIndex == 10) lblCusto.Text = "2650";
            else if (cbxEnergizar.SelectedIndex == 11) lblCusto.Text = "4050";
            else if (cbxEnergizar.SelectedIndex == 12) lblCusto.Text = "7350";
            else if (cbxEnergizar.SelectedIndex == 13) lblCusto.Text = "12000";
            else if (cbxEnergizar.SelectedIndex == 14) lblCusto.Text = "18500";
            else if (cbxEnergizar.SelectedIndex == 15) lblCusto.Text = "27000";
            else if (cbxEnergizar.SelectedIndex == 16) lblCusto.Text = "38000";
            else if (cbxEnergizar.SelectedIndex == 17) lblCusto.Text = "52000";
            else if (cbxEnergizar.SelectedIndex == 18) lblCusto.Text = "69500";
            else if (cbxEnergizar.SelectedIndex == 19) lblCusto.Text = "120000";
            else if (cbxEnergizar.SelectedIndex == 20) lblCusto.Text = "195000";
            else if (cbxEnergizar.SelectedIndex == 21) lblCusto.Text = "300000";
            else if (cbxEnergizar.SelectedIndex == 22) lblCusto.Text = "460000";
            else if (cbxEnergizar.SelectedIndex == 23) lblCusto.Text = "675000";
            else if (cbxEnergizar.SelectedIndex == 24) lblCusto.Text = "";
            else lblCusto.Text = "0";
            lblCusto.Text = "Custo no mercado: $ " + lblCusto.Text;

            int valorGema = 0;
            int custo = 0;
            int capacidade = 0;
            int valorInt = 0;

            try
            {
                valorGema = Convert.ToInt32(tbxValorGema.Text);
                custo = Convert.ToInt32(lblCusto.Text.Split('$')[1].Trim());
                capacidade = Convert.ToInt32(cbxEnergizar.Text);
            }
            catch { }

            if ((valorGema > 0) && (capacidade > 0))
            {
                valorInt = (10 * capacidade * capacidade) + (40 * capacidade);
                lblValorIntrinseco.Text = "Valor intrínseco mínimo para a gema: $ " + valorInt;
            }
            else
            {
                lblValorIntrinseco.Text = "Valor intrínseco mínimo para a gema: $ " + 0;
            }

            ckUmaEscola_CheckedChanged(null, null);
        }

        private void ckUmaEscola_CheckedChanged(object sender, EventArgs e)
        {
            int valorGema = 0;
            int custo = 0; 
            int capacidade = 0; 
            int multCusto = 1;
            int energia = 0;
            int pf = 20;

            try
            {
                valorGema = Convert.ToInt32(tbxValorGema.Text);
                custo = Convert.ToInt32(lblCusto.Text.Split('$')[1]);
                capacidade = Convert.ToInt32(cbxEnergizar.Text);
                custoMin = Convert.ToInt32(lblValorIntrinseco.Text.Split('$')[1].Trim());
            }
            catch { }

            if (capacidade > 0)
            {
                int material = (10 * capacidade * capacidade) + (40 * capacidade);
                int labor = capacidade * 20;

                if (valorGema < custoMin)
                    multCusto = 4;

                if (ckUmaEscola.Checked == true)
                    pf = 12;
                else if (rbGemaMana.Checked == true)
                    pf = 5;
                else
                    pf = 20;

                energia = capacidade * pf * multCusto;

                lblCustoFinal.Text = "Material: $" + material;
                lblLabor.Text = "Labor: $" + labor;
                lblCustoEnergia.Text = "Custo em Energia por Conjuração: " + (pf * multCusto);
                lblTempo.Text = "Conjurações: " + capacidade; 
            }
            else
            {
                lblCustoFinal.Text = "Custo de Fabricação: $ " + 0;
                lblLabor.Text = "Labor: $ " + 0;
                lblCustoEnergia.Text = "Custo em Energia por Conjuração: " + 0;
                lblTempo.Text = "Conjurações: " + 0;
            }
        }

        private void ckUmaEscola_CheckedChanged_1(object sender, EventArgs e)
        {
            if (ckUmaEscola.Checked == true)
            {
                rbGemaEnergia.Checked = true;
            }
            ckUmaEscola_CheckedChanged(null, null);
        }

        private void tbxValorGema_TextChanged(object sender, EventArgs e)
        {
            ckUmaEscola_CheckedChanged(null, null);
        }

    }
}
