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
    public partial class FormRedutorCarga : Form
    {
        decimal ultimoValorST = 0;
        public FormRedutorCarga()
        {
            InitializeComponent();

            nudCarga_ValueChanged(null, null);
        }

        private void nudCarga_ValueChanged(object sender, EventArgs e)
        {
            lblCustoST.Text = "[" + (nudST.Value-10) * 10 + "]";

            lblRedutor.Text = Gurps.RedutorCarga(nudST.Value + nudSTLevantamento.Value, nudCarga.Value).ToString();

            if (lblRedutor.Text == "0")
                lblRedutor.Text = lblRedutor.Text + " (Nenhuma)";
            else if (lblRedutor.Text == "-1")
                lblRedutor.Text = lblRedutor.Text + " (Leve)";
            else if (lblRedutor.Text == "-2")
                lblRedutor.Text = lblRedutor.Text + " (Média)";
            else if (lblRedutor.Text == "-3")
                lblRedutor.Text = lblRedutor.Text + " (Pesada)";
            else if (lblRedutor.Text == "-4")
                lblRedutor.Text = lblRedutor.Text + " (Muito Pesada)";
            else
                lblRedutor.Text = "Carga impossível para ST " + nudST.Value;

            lblCustoFinal.Text = (((nudST.Value - 10)*10) + (nudSTLevantamento.Value * 3)).ToString();
        }

        private void nudSTLevantamento_ValueChanged(object sender, EventArgs e)
        {
            lblCusto.Text = "[" + nudSTLevantamento.Value * 3 + "]";

            if (ultimoValorST == 0)
                MessageBox.Show("Adicione a ST de Levantamento do personagem à sua ST normal quando for calcular a Base de Carga (pág.15) para carregar, levantar, empurrar e puxar objetos. O valor desta vantagem também é adicionado à ST em situações onde o personagem precisa aplicar uma pressão lenta e constante (agarrar, asfixiar, etc.). A ST de Levantamento não deve ser adicionada à ST (nem à Base de Carga) na hora de calcular os PV iniciais, a distância de arremesso e o dano causado por ataques corpo a corpo ou armas de arremesso.");

            ultimoValorST = nudSTLevantamento.Value;

            nudCarga_ValueChanged(null, null);
        }
    }
}
