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
    public partial class FormRiquezaStatus : Form
    {
        double recurso = 0, salarioTipico = 0, salario = 0, dividaMensal = 0, rendaMensal = 0, 
            custoVida = 0, multRiqueza;
        double realismo = 1;
        int status = 0, statusRiqueza = 0, statusHierarquia = 0, 
            pontosRiqueza = 0, pontosStatus = 0, pontosRenda = 0, pontosDivida = 0, pontosHierarquia = 0;

        public FormRiquezaStatus()
        {
            InitializeComponent();
            cbxNT.SelectedIndex = 3;
            cbxRiquezaInicial.SelectedIndex = 3;
            cbxStatus.SelectedIndex = 2;
            cbxRenda.SelectedIndex = 0;
            cbxDivida.SelectedIndex = 0;
            cbxRiquezaEmprego.SelectedIndex = 3;
            cbxHierarquia.SelectedIndex = 0;
            ckRealista.Checked = true;
        }

        private void cbxNT_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxNT.SelectedIndex == 0) lblNT.Text = "$ 250 (Salário típico: $ 625)";
            else if (cbxNT.SelectedIndex == 1) lblNT.Text = "$ 500 (Salário típico: $ 650)";
            else if (cbxNT.SelectedIndex == 2) lblNT.Text = "$ 750 (Salário típico: $ 675)";
            else if (cbxNT.SelectedIndex == 3) lblNT.Text = "$ 1.000 (Salário típico: $ 700)";
            else if (cbxNT.SelectedIndex == 4) lblNT.Text = "$ 2.000 (Salário típico: $ 800)";
            else if (cbxNT.SelectedIndex == 5) lblNT.Text = "$ 5.000 (Salário típico: $ 1.100)";
            else if (cbxNT.SelectedIndex == 6) lblNT.Text = "$ 10.000 (Salário típico: $ 1.600)";
            else if (cbxNT.SelectedIndex == 7) lblNT.Text = "$ 15.000 (Salário típico: $ 2.100)";
            else if (cbxNT.SelectedIndex == 8) lblNT.Text = "$ 20.000 (Salário típico: $ 2.600)";
            else if (cbxNT.SelectedIndex == 9) lblNT.Text = "$ 30.000 (Salário típico: $ 3.600)";
            else if (cbxNT.SelectedIndex == 10) lblNT.Text = "$ 50.000 (Salário típico: $ 5.600)";
            else if (cbxNT.SelectedIndex == 11) lblNT.Text = "$ 75.000 (Salário típico: $ 8.100)";
            else if (cbxNT.SelectedIndex == 12) lblNT.Text = "$ 1.000.000 (Salário típico: $ 10.600)";
            else lblNT.Text = "$ 10000 (Salário típico: $ 1.600)"; 

            recurso = Convert.ToDouble(lblNT.Text.Split(' ')[1].Replace(".", ""));
            salarioTipico = Convert.ToDouble(lblNT.Text.Split(' ')[5].Replace(")", "").Replace(".", ""));

            cbxRiqueza_SelectedIndexChanged(null, null);
            cbxRiquezaEmprego_SelectedIndexChanged(null, null);
            /*
             * O custo de vida não muda de acordo com o NT, pois o GURPS
             * admite que, quanto mais evoluida a sociedade, mais dinheiro
             * sobra para cada pessoa (ao contrário de países como o Brasil, onde 
             * o Estado pega todo o dinheiro e procura prover serviços em troca).
             */
        }

        private void cbxRiqueza_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxRiquezaInicial.SelectedIndex == 0) { multRiqueza = 0; pontosRiqueza = -25; cbxRiquezaEmprego.SelectedIndex = 0; }
            else if (cbxRiquezaInicial.SelectedIndex == 1) { multRiqueza = 0.2; pontosRiqueza = -15; cbxRiquezaEmprego.SelectedIndex = 1; }
            else if (cbxRiquezaInicial.SelectedIndex == 2) { multRiqueza = 0.5; pontosRiqueza = -10; cbxRiquezaEmprego.SelectedIndex = 2; }
            else if (cbxRiquezaInicial.SelectedIndex == 3) { multRiqueza = 1; pontosRiqueza = 0; cbxRiquezaEmprego.SelectedIndex = 3; }
            else if (cbxRiquezaInicial.SelectedIndex == 4) { multRiqueza = 2; pontosRiqueza = 10; cbxRiquezaEmprego.SelectedIndex = 4; }
            else if (cbxRiquezaInicial.SelectedIndex == 5) { multRiqueza = 5; pontosRiqueza = 20; cbxRiquezaEmprego.SelectedIndex = 5; }
            else if (cbxRiquezaInicial.SelectedIndex == 6) { multRiqueza = 20; pontosRiqueza = 30; cbxRiquezaEmprego.SelectedIndex = 6; }
            else if (cbxRiquezaInicial.SelectedIndex == 7) { multRiqueza = 100; pontosRiqueza = 50; cbxRiquezaEmprego.SelectedIndex = 7; }
            else if (cbxRiquezaInicial.SelectedIndex == 8) { multRiqueza = 1000; pontosRiqueza = 75; cbxRiquezaEmprego.SelectedIndex = 8; }
            else if (cbxRiquezaInicial.SelectedIndex == 9) { multRiqueza = 10000; pontosRiqueza = 100; cbxRiquezaEmprego.SelectedIndex = 9; }
            else if (cbxRiquezaInicial.SelectedIndex == 10) { multRiqueza = 100000; pontosRiqueza = 125; cbxRiquezaEmprego.SelectedIndex = 10; }
            else if (cbxRiquezaInicial.SelectedIndex == 11) { multRiqueza = 1000000; pontosRiqueza = 150; cbxRiquezaEmprego.SelectedIndex = 11; }
            else { multRiqueza = 1; pontosRiqueza = 0; }

            if (cbxRiquezaInicial.SelectedIndex == 0) // Esses atributos estão disponíveis apenas para quem tem algum Recurso inicial
            {
                cbxRenda.Enabled = false;
                cbxDivida.Enabled = false;
            }
            else
            {
                cbxRenda.Enabled = true;
                cbxDivida.Enabled = true;
            }

            /*
             * Na abordagem realista o nível de Riqueza afeta automaticamente
             * o nível de Status
             */
            cbxRenda_SelectedIndexChanged(null, null);
            cbxDivida_SelectedIndexChanged(null, null);

            lblRiqueza.Text = String.Format("Riqueza inicial: $ {0:0,0}", (multRiqueza * recurso));

            atualizaRecursoEquip();
            ckRealista_CheckedChanged(null, null);

            atualizaPontos();
        }

        private void atualizaPontos()
        {
            lblPontosGastos.Text = (pontosRiqueza + pontosDivida + pontosRenda + pontosStatus + pontosHierarquia).ToString();
        }

        private void ckRealista_CheckedChanged(object sender, EventArgs e)
        {
            if (ckStatusAutomatico.Checked == true)
            {
                if (cbxRiquezaInicial.SelectedIndex < 5) statusRiqueza = 0;
                else if (cbxRiquezaInicial.SelectedIndex < 8) statusRiqueza = 1;
                else if (cbxRiquezaInicial.SelectedIndex < 9) statusRiqueza = 2;
                else if (cbxRiquezaInicial.SelectedIndex >= 9) statusRiqueza = 3;
            }
            else
            {
                statusRiqueza = 0;
            }
            lblStatusRiqueza.Text = statusRiqueza.ToString();

            atualizaStatusReal();
        }

        private void cbxStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            pontosStatus = Convert.ToInt16(cbxStatus.Text) * 5;

            atualizaStatusReal();
            atualizaPontos();
        }

        private void cbxRiquezaEmprego_SelectedIndexChanged(object sender, EventArgs e)
        {
            double mult;
            int statusEmprego;

            if (cbxRiquezaEmprego.SelectedIndex == 0) { mult = 0; statusEmprego = -2; }
            else if (cbxRiquezaEmprego.SelectedIndex == 1) { mult = 0.2; statusEmprego = -2; }
            else if (cbxRiquezaEmprego.SelectedIndex == 2) { mult = 0.5; statusEmprego = -1; }
            else if (cbxRiquezaEmprego.SelectedIndex == 3) { mult = 1; statusEmprego = 0; }
            else if (cbxRiquezaEmprego.SelectedIndex == 4) { mult = 2; statusEmprego = 1; }
            else if (cbxRiquezaEmprego.SelectedIndex == 5) { mult = 5; statusEmprego = 2; }
            else if (cbxRiquezaEmprego.SelectedIndex == 6) { mult = 20; statusEmprego = 3; }
            else if (cbxRiquezaEmprego.SelectedIndex == 7) { mult = 100; statusEmprego = 4; }
            else if (cbxRiquezaEmprego.SelectedIndex == 8) { mult = 1000; statusEmprego = 5; }
            else if (cbxRiquezaEmprego.SelectedIndex == 9) { mult = 10000; statusEmprego = 6; }
            else if (cbxRiquezaEmprego.SelectedIndex == 10) { mult = 100000; statusEmprego = 7; }
            else if (cbxRiquezaEmprego.SelectedIndex == 11) { mult = 1000000; statusEmprego = 8; }
            else { mult = 1; statusEmprego = 1; }

            lblStatusEmprego.Text = statusEmprego.ToString();

            salario = salarioTipico * mult;
            lblRiquezaEmprego.Text = String.Format("$ {0:0,0}", salario);

            atualizaSalarioMensal();
            atualizaStatusReal();
        }

        private void cbxRenda_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                double renda = Convert.ToDouble(cbxRenda.Text.Replace("%", ""));
                double multRenda = renda * (0.01);
                rendaMensal = recurso * multRenda * multRiqueza;
                pontosRenda = Convert.ToInt16(renda);

                lblRenda.Text = String.Format("$ {0:0,0} por mês", rendaMensal);
            }
            catch { }
            atualizaSalarioMensal();
            atualizaPontos();
        }

        private void cbxDivida_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                double divida = Convert.ToDouble(cbxDivida.Text.Replace("%", ""));
                double multDivida = divida * (0.01);
                dividaMensal = recurso * multDivida * multRiqueza;
                pontosDivida = (Convert.ToInt16(divida) * -1);
                
                lblDivida.Text = String.Format("$ {0:0,0} por mês", dividaMensal);
            }
            catch { }
            atualizaSalarioMensal();
            atualizaPontos();
        }

        private void atualizaSalarioMensal()
        {
            lblSalarioMensal.Text = String.Format("$ {0:0,0} por mês", (salario - dividaMensal + rendaMensal - custoVida));
        }

        private void atualizaRecursoEquip()
        {
            lblRecursoEquip.Text = String.Format("$ {0:0,0}", (recurso * realismo * multRiqueza));
        }

        private void atualizaStatusReal()
        {
            int statusInicial = 0;
            try
            {
                /*
                 * O custo de vida é pago apenas para o status obtido sem Hierarquia, isto é, 
                 * um personagem de Status 1 que se torna presidente de um país (Status 7)
                 * não arca com todas as despesas referentes a esse cargo... o Estado arca! (MB, pag.265)
                 * 
                 * Entretanto, o personagem deve arcar com o custo de vida do Status Inicial 
                 * (se essa regra for usada) e do Status escolhido, se for o caso.
                 * 
                 * O status da Hierarquia não mexe no valor do custo de vida. A hierarquia, para sua manutenção, 
                 * atribui um DEVER, e não uma necessidade de gasto.
                 */
                statusInicial = statusRiqueza + Convert.ToInt16(cbxStatus.Text);
                if (statusInicial <= -2) lblCustoVida.Text = "$ 100"; 
                else if (statusInicial == -1) lblCustoVida.Text = "$ 300";
                else if (statusInicial == 0) lblCustoVida.Text = "$ 600";
                else if (statusInicial == 1) lblCustoVida.Text = "$ 1.200";
                else if (statusInicial == 2) lblCustoVida.Text = "$ 3.000";
                else if (statusInicial == 3) lblCustoVida.Text = "$ 12.000";
                else if (statusInicial == 4) lblCustoVida.Text = "$ 60.000";
                else if (statusInicial == 5) lblCustoVida.Text = "$ 600.000";
                else if (statusInicial == 6) lblCustoVida.Text = "$ 6.000.000";
                else if (statusInicial == 7) lblCustoVida.Text = "$ 60.000.000";
                else if (statusInicial == 8) lblCustoVida.Text = "$ 600.000.000";
                else lblCustoVida.Text = "$ 600";

                custoVida = Convert.ToDouble(lblCustoVida.Text.Split(' ')[1]);
                
                lblCustoVida.Text = lblCustoVida.Text + " (ref. Status " + (statusRiqueza + Convert.ToInt16(cbxStatus.Text)).ToString() + ")";

                if (ckSemPosses.Checked == false)
                    status = statusInicial + Convert.ToInt16(lblStatusEmprego.Text) + statusHierarquia;
                else
                    status = statusInicial + statusHierarquia;

                if (status > 8) status = 8;

                if (status < -2) status = -2;

                lblStatusFinal.Text = status.ToString();

                if (status == -2)
                    lblDescStatus.Text = "vivem em ambientes compartilhados e pouco confortáveis... ou em qualquer espaço\nque consigam para viver!";
                else if (status == -1)
                    lblDescStatus.Text = "podem morar em pequenas propriedades pertencentes ao seu senhor feudal, em\nquartinhos alugados de uma cidade pequena ou em áreas mínimas e barulhentas\nde algum grande estabelecimento. Possuem roupas adequadas para trabalhar, e\nprovavelmente alguns farrapos para o caso de uma emergência.";
                else if (status == 0)
                    lblDescStatus.Text = "possuem uma propriedade rural (possivelmente mantida em um feudo ou alugada),\nou vários quartinhos alugados na cidade. Um servo ou dois, ou, pelo menos,\nmembros da família que possam ajudá-lo nos negócios. Uma ou duas boas mudas de\nroupa. Uma mula ou um boi. Crédito suficiente na cidade para pedir emprestada uma\npequena quantia para viajar distâncias menores.";
                else if (status == 1)
                    lblDescStatus.Text = "possuem uma casa de campo confortável ou uma casa adeqauada na cidade ou\num bom local no estabelecimento de um empregador ou patrono. Vários servos,\nalguns possivelmente armados. Várias mudas de roupas. Um cavalo para prover\nnecessidades de transporte e provavelmente uma ou duas mulas para os servos.";
                else if (status == 2)
                    lblDescStatus.Text = "possuem uma casa rural razoável, uma boa casa na cidade ou um ótimo local\nnum grande estabelecimento. Criados para gerenciar seu lar, incluindo um\nescudeiro e um ou dois guerreiros bem armados. Um bom guarda-roupas, incluindo\ntrajes formais. Montarias de guerra adequadas para si mesmo, ou montarias civis\nbem cuidadas para seus serventes armados. ";
                else if (status == 3)
                    lblDescStatus.Text = "possuem uma mansão, um forte ou uma grande casa na cidade com servos,\nalguns deles levemente armados. Um ou dois escudeiros e capitães para apoiá-lo em\nbatalhas, quando necessário. Muitas mudas de roupas, incluindo trajes finos.\nCavalos decentes para si e seus companheiros de Status superior, e um ou dois\ncavalos-reserva.";
                else if (status == 4)
                    lblDescStatus.Text = "possuem um castelo, uma mansão fortificada ou uma grande casa na cidade,\ne possivelmente propriedades subsidiárias, dotadas dos servos para gerenciá-las.\nAlguns soldados comuns e seus capitães como guardas. Um guarda-roupas\nsubstancial. Um ou dois bons cavalos e montarias para os membros de maior\nStatus da sua casa, e montarias-reserva.";
                else if (status == 5)
                    lblDescStatus.Text = "possuem um bom castelo ou mansão fortificada, e algumas propriedades menores.\nVários servos para gerenciar suas residências, incluindo guardas treinados.\nUm grande guarda-roupas, vários bons cavalos e uma infinidade de montarias\nadequadas para seus familiares e servos pessoais. ";
                else if (status == 6)
                    lblDescStatus.Text = "possuem um palácio de tamanho moderado, um grande castelo ou uma belíssima\nmansão, e provavelmente várias outras propriedades. Alguns guardas competentes\ne um modesto exército de servos. Um grande guarda-roupas e estábulos cheios\nde bons cavalos. "; 
                else if (status == 7)
                    lblDescStatus.Text = "possuem um grande palácio ou um castelo formidável, e provavelmente vários\noutros castelos e mansões. Guardas profissionais, cavaleiros ou outros de\nHierarquia similar às de seus melhores servos. Um staff de centenas de servos\nmenores. Um guarda-roupas vasto, com mais peças do que é possível usar,\nprofissionalmente gerenciado. Estábulos cheios de excelentes cavalos. ";
                else if (status == 8)
                    lblDescStatus.Text = "possuem ao menos um grande palácio, e vários palácios ou castelos menores,\ndotados de reservas de caça com casas de campo. Guardas formidáveis.\nNobres de alto calibre competindo entre si para atuar como seus servos. Vários\ndepartamentos e governanças dedicados a gerenciar seus guarda-roupas,\ncavalos e carruagens.";

            }
            catch { }

            atualizaSalarioMensal();
        }

        private void ckRealista_CheckedChanged_1(object sender, EventArgs e)
        {
            if (ckRealista.Checked == true) 
                realismo = 0.2;
            else 
                realismo = 1;

            atualizaRecursoEquip();
        }

        private void ckSemPosses_CheckedChanged(object sender, EventArgs e)
        {
            if (ckSemPosses.Checked == true)
            {
                cbxRiquezaEmprego.SelectedIndex = 0;
                cbxRiquezaEmprego.Enabled = false;
            }
            else
            {
                cbxRiquezaEmprego.Enabled = true;
            }
            atualizaStatusReal();
        }

        private void cbxHierarquia_SelectedIndexChanged(object sender, EventArgs e)
        {
            int hierarquia = Convert.ToInt16(cbxHierarquia.Text.Replace('+', ' '));

            if (hierarquia < 2)
                statusHierarquia = 0;
            else if (hierarquia < 5)
                statusHierarquia = 1;
            else if (hierarquia < 8)
                statusHierarquia = 2;
            else
                statusHierarquia = 3;

            lblStatusHierarquia.Text = statusHierarquia.ToString();

            pontosHierarquia = hierarquia * 5;

            atualizaPontos();
            atualizaStatusReal();
        }
    }
}
