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
    public partial class FormQueda : Form
    {
        public FormQueda()
        {
            InitializeComponent();
            cbxGravidade.SelectedIndex = 0;
            tbxDesc.Text = "1) Quedas e Armaduras: Mesmo que a vítima tenha RD suficiente na armadura para anular todo o dano da queda, ele sofre 1 PV de dano para cada 5 pontos de dano da queda. V.Armadura Flexível e Trauma por Impacto (pág. 379). 2) Quedas Controladas: Um personagem com movimentos desimpedidos pode usar a perícia Acrobacia para aterrissar de forma mais adequada. Em caso de sucesso, reduza a distância da queda em 5 metros. Numa queda na água, o personagem pode usar esta opção ou tentar um mergulho mais apropriado — decida antes! 3) Quando um objeto cai sobre alguém, trate como se fosse uma colisão comum. Para atingir uma pessoa com um objeto que se solta, use a perícia Soltar (pág. 223). A maior parte dos objetos soltados tem Prec 1. O alvo não pode evitar o objeto a menos que ele saiba que algo está se aproximando. Se estiver ciente, ele pode tentar se esquivar.Um objeto em queda com MT maior ou igual ao MT do indivíduo sobre o qual ele cai impede o movimento da vítima, que só poderá se mover um metro em seu próximo turno, e suas defesas ativas sofrem -3.Isso é resultado da magnitude do objeto, não da massa, portanto a ST é irrelevante.";
            radioButton4_CheckedChanged(null, null);
    }

        private void cbxGravidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxGravidade.SelectedIndex == 0) lblGravidade.Text = "1";
            else if (cbxGravidade.SelectedIndex == 1) lblGravidade.Text = "0,17";
            else if (cbxGravidade.SelectedIndex == 2) lblGravidade.Text = "0,38";
            else lblGravidade.Text = "1";
        }

        private void btnDanoEstrutural_Click(object sender, EventArgs e)
        {
            FormDanoEstrutural form = new FormDanoEstrutural();
            MessageBox.Show("Na tela a seguir, dê duplo clique no material atingido pela queda.");
            form.ShowDialog();
            try
            {
                nudPVObjeto.Value = form.pv;
                nudRDObjeto.Value = form.rd;
            }
            catch { }
        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            pnElastico.Visible = false;
            pnRigido.Visible = false;
            Decimal gravidade = Convert.ToDecimal(lblGravidade.Text);
            lblVelocidadeTerminal.Text = "Velocidade terminal: " + Gurps.VelocidadeColisaoAte112m((int)nudAltura.Value) + " m/s";

            if (rbDuro.Checked == true)
            {
                lblDano.Text = Gurps.DanoQueda(nudPV.Value, nudAltura.Value, gravidade) + " cont";
            }
            else if (rbMole.Checked == true)
            {
                lblDano.Text = Gurps.DanoColisao(nudPV.Value, nudAltura.Value, gravidade) + " cont";
            }
            else if (rbElastico.Checked == true)
            {
                pnElastico.Visible = true;

                Decimal danoPossivel = Gurps.DanoMaximo(Gurps.DanoColisao(nudPV.Value, nudAltura.Value, gravidade)) - nudRDElastico.Value;

                if (danoPossivel > 0)
                    lblDano.Text = Gurps.DanoColisao(nudPV.Value, nudAltura.Value, gravidade) + "-" + nudRDElastico.Value + " cont";
                else
                    lblDano.Text = "Inexistente ou irrisório";
            }
            else if (rbDestrutivel.Checked == true)
            {
                pnRigido.Visible = true;

                Decimal danoMax = nudRDObjeto.Value + nudPVObjeto.Value;
                Decimal danoPossivel = Gurps.DanoMaximo(Gurps.DanoQueda(nudPV.Value, nudAltura.Value, gravidade)) - nudRDObjeto.Value;

                if (danoPossivel > 0)
                    lblDano.Text = Gurps.DanoQueda(nudPV.Value, nudAltura.Value, gravidade) + " cont no objeto em queda, " + Gurps.DanoQueda(nudPV.Value, nudAltura.Value, gravidade) + "-" + nudRDObjeto.Value + " cont no obstáculo";
                else
                    lblDano.Text = Gurps.DanoQueda(nudPV.Value, nudAltura.Value, gravidade) + " cont no objeto em queda, irrisório no obstáculo";

                Decimal danoPossivelObjeto = Gurps.DanoMaximo(Gurps.DanoQueda(nudPV.Value, nudAltura.Value, gravidade));

                if (danoPossivelObjeto >= danoMax)
                    lblDano.Text = lblDano.Text + "; objeto em queda não pode sofrer ou causar dano superior a " + danoMax;

            }
        }
    }
}
