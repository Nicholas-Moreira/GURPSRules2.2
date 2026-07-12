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
    public partial class formAtaque : Form
    {
        public formAtaque()
        {
            InitializeComponent();
            cbxTipoAtaque.SelectedIndex = 0;
            cbxVisibilidade.SelectedIndex = 0;
            cbxAlvo.SelectedIndex = 9;
            cbxPosicao.SelectedIndex = 0;
            cbxTipoAtaque.Focus();
        }

        private void btnCalculaRedutorFinalAtaque_Click(object sender, EventArgs e)
        {
            int redAtaque = Convert.ToInt16(lblRedutorAtaque.Text);
            int redAlvo = Convert.ToInt16(lblRedutorAlvo.Text);
            int redVisibilidade = Convert.ToInt16(lblRedutorVisibilidade.Text);
            int redPosicao = Convert.ToInt16(lblRedutorPosicao.Text);
            int redChoque = 0;
            try
            {
                redChoque = Convert.ToInt16(nudChoque.Value) * -1;
            }
            catch { }
            int redSTMin = 0;
            try
            {
                redSTMin = Convert.ToInt16(nudST.Value) * -1;
            }
            catch { }

            int redDuasArmas1 = 0, redDuasArmas2 = 0;
            if (lblRedutorDuasArmas.Text == "-4/-4")
            {
                redDuasArmas1 = -4;
                redDuasArmas2 = -4;
            }
            else if (lblRedutorDuasArmas.Text == "-4/-8")
            {
                redDuasArmas1 = -4;
                redDuasArmas2 = -8;
            }
            else
            {
                redDuasArmas1 = 0;
                redDuasArmas2 = 0;
            }

            int redDesenfreadoRapido = 0;
            if (lblRedutorDesenfreadoRapido.Text == "Recebe -6 nos dois ataques")
            {
                redDesenfreadoRapido = -6;
            }
            else if (lblRedutorDesenfreadoRapido.Text == "Recebe -3 nos dois ataques")
            {
                redDesenfreadoRapido = -3;
            }
            else
            {
                redDesenfreadoRapido = Convert.ToInt16(lblRedutorDesenfreadoRapido.Text.Split(' ')[0]);
            }

            int redDistracao = Convert.ToInt16(lblDistracao.Text.Split(' ')[0]);
            int redEscudoGrande = Convert.ToInt16(lblEscudoGrande.Text);
            int redPisoRuim = Convert.ToInt16(lblPisoRuim.Text);
            int redAgarrado = Convert.ToInt16(lblAgarrado.Text);

            int redAtaqueCAC1 = 0, redAtaqueCAC2 = 0;
            if (lblRedutorTipoAtaqueCorpoACorpo.Text == "0/0")
            {
                redAtaqueCAC1 = 0;
                redAtaqueCAC2 = 0;
            }
            else if (lblRedutorTipoAtaqueCorpoACorpo.Text == "0/-4")
            {
                redAtaqueCAC1 = 0;
                redAtaqueCAC2 = -4;
            }
            else
            {
                redAtaqueCAC1 = Convert.ToInt16(lblRedutorTipoAtaqueCorpoACorpo.Text);
                redAtaqueCAC2 = 0;
            }

            int redCACMontado = Convert.ToInt16(lblCACMontado.Text);
            int redAtaqueAD = Convert.ToInt16(lblRedutorTipoAtaqueADistancia.Text);
            int redVelocDist = Convert.ToInt16(lblRedutorVelocDist.Text);
            int redMT = Convert.ToInt16(lblRedutorMT.Text);
            int bonusAtingir = Convert.ToInt16(lblBonusParaAtingir.Text);
            int redFalhaControleMontaria = Convert.ToInt16(tbxFalhaControleMontaria.Text) * (-1);
            int redOcupanteExposto = Convert.ToInt16(lblOcupanteExposto.Text);
            int redMontariaEsquivou = Convert.ToInt16(lblMontariaEsquivou.Text);
            int redVirandoSela = Convert.ToInt16(lblVirandoSela.Text);
            int bonusArmaFirmada = Convert.ToInt16(lblArmaFirmada.Text);
            int redAtaqueSubito = Convert.ToInt16(lblAtaqueSubito.Text);
            int bonusPrecisao = Convert.ToInt16(lblPrecisao.Text);
            int bonusMiraLaser = Convert.ToInt16(lblMiraLaser.Text);
            int redAtaqueoportunidade = Convert.ToInt16(lblAtaqueOportunidade.Text);

            int redFinal = 0;

            if (redDuasArmas1 == 0)
            {
                if (lblRedutorTipoAtaqueCorpoACorpo.Text == "0/0")
                {
                    redFinal = redAtaque + redAlvo + redVisibilidade + redPosicao + redChoque +
                        redSTMin + redDesenfreadoRapido + redDistracao + redEscudoGrande +
                        redPisoRuim + redAgarrado + redAtaqueCAC1 + redCACMontado + redAtaqueAD + redVelocDist +
                        redMT + bonusAtingir + redFalhaControleMontaria + redOcupanteExposto +
                        redMontariaEsquivou + redVirandoSela + bonusArmaFirmada + redAtaqueSubito + bonusPrecisao +
                        bonusMiraLaser + redAtaqueoportunidade;

                    lblRedutorFinalAtaque.Text = redFinal.ToString();
                }
                else if (lblRedutorTipoAtaqueCorpoACorpo.Text == "0/-4")
                {
                    int redFinal1 = redAtaque + redAlvo + redVisibilidade + redPosicao + redChoque +
                        redSTMin + redDesenfreadoRapido + redDistracao + redEscudoGrande +
                        redPisoRuim + redAgarrado + redAtaqueCAC1 + redCACMontado + redAtaqueAD + redVelocDist +
                        redMT + bonusAtingir + redFalhaControleMontaria + redOcupanteExposto +
                        redMontariaEsquivou + redVirandoSela + bonusArmaFirmada + redAtaqueSubito + bonusPrecisao +
                        bonusMiraLaser + redAtaqueoportunidade;

                    int redFinal2 = redAtaque + redAlvo + redVisibilidade + redPosicao + redChoque +
                        redSTMin + redDesenfreadoRapido + redDistracao + redEscudoGrande +
                        redPisoRuim + redAgarrado + redAtaqueCAC2 + redCACMontado + redAtaqueAD + redVelocDist +
                        redMT + bonusAtingir + redFalhaControleMontaria + redOcupanteExposto +
                        redMontariaEsquivou + redVirandoSela + bonusArmaFirmada + redAtaqueSubito + bonusPrecisao +
                        bonusMiraLaser + redAtaqueoportunidade;

                    lblRedutorFinalAtaque.Text = redFinal1.ToString() + "/" + redFinal2.ToString();
                }
                else
                {
                    redFinal = redAtaque + redAlvo + redVisibilidade + redPosicao + redChoque +
                        redSTMin + redDesenfreadoRapido + redDistracao + redEscudoGrande +
                        redPisoRuim + redAgarrado + redAtaqueCAC1 + redCACMontado + redAtaqueAD + redVelocDist +
                        redMT + bonusAtingir + redFalhaControleMontaria + redOcupanteExposto +
                        redMontariaEsquivou + redVirandoSela + bonusArmaFirmada + redAtaqueSubito + bonusPrecisao +
                        bonusMiraLaser + redAtaqueoportunidade;

                    lblRedutorFinalAtaque.Text = redFinal.ToString();
                }
            }
            else
            {
                int redFinal1 = redDuasArmas1 + redAtaque + redAlvo + redVisibilidade + redPosicao +
                    redChoque + redSTMin + redDesenfreadoRapido + redDistracao + redEscudoGrande +
                    redPisoRuim + redAgarrado + redAtaqueCAC1 + redCACMontado + redAtaqueAD + redVelocDist +
                    redMT + bonusAtingir + redFalhaControleMontaria + redOcupanteExposto +
                    redMontariaEsquivou + redVirandoSela + bonusArmaFirmada + redAtaqueSubito + bonusPrecisao +
                    bonusMiraLaser + redAtaqueoportunidade;

                int redFinal2 = redDuasArmas2 + redAtaque + redAlvo + redVisibilidade + redPosicao +
                    redChoque + redSTMin + redDesenfreadoRapido + redDistracao + redEscudoGrande +
                    redPisoRuim + redAgarrado + redAtaqueCAC1 + redCACMontado + redAtaqueAD + redVelocDist +
                    redMT + bonusAtingir + redFalhaControleMontaria + redOcupanteExposto +
                    redMontariaEsquivou + redVirandoSela + bonusArmaFirmada + redAtaqueSubito + bonusPrecisao +
                    bonusMiraLaser + redAtaqueoportunidade;

                lblRedutorFinalAtaque.Text = redFinal1.ToString() + "/" + redFinal2.ToString();
            }

            if ((rbtnADAvancarAtacar.Checked == true) || (rbtnAvancarAtacarCAC.Checked == true) || (rbtnGolpeDesenfreado.Checked == true))
            {
                lblObservacoes.Visible = true;
                lblObservacoes.Text = "NH máximo igual a 9";
            }
            else if (rbGolpeEnganoso.Checked == true)
            {
                lblObservacoes.Visible = true;
                lblObservacoes.Text = "Necessário possuir NH mínimo igual 10";
            }
            else if (rbtnAtaqueTotalForte.Checked == true)
            {
                lblObservacoes.Visible = true;
                lblObservacoes.Text = "Dano+4";
            }
            else
                lblObservacoes.Visible = false;
        }

        private void cbxTipoAtaque_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTipoAtaque.SelectedIndex == 0)
            {
                tcAtaque.SelectedTab = tpCorpoACorpo;
                tpCorpoACorpo.Enabled = true;
                tpDistancia.Enabled = false;
                lblRedutorAtaque.Text = "0";
                zeraAtaqueAD();
            }
            else if (cbxTipoAtaque.SelectedIndex == 1)
            {
                tcAtaque.SelectedTab = tpDistancia;
                tpDistancia.Enabled = true;
                tpCorpoACorpo.Enabled = false;
                lblRedutorAtaque.Text = "0";
                zeraAtaqueCAC();
            }
            else if (cbxTipoAtaque.SelectedIndex == 2)
            {
                tpCorpoACorpo.Enabled = true;
                tpDistancia.Enabled = false;
                tcAtaque.SelectedTab = tpCorpoACorpo;
                lblRedutorAtaque.Text = "-2";
                zeraAtaqueAD();
            }
            else
            {
                tcAtaque.SelectedTab = tpCorpoACorpo;
                lblRedutorAtaque.Text = "0";
            }

            if (tcAtaque.SelectedTab == tpCorpoACorpo)
            {
                rbtnSemAtaqueOportunidade.Checked = true;
                ckbxOcupanteExposto.Checked = false;
                ckbxMontariaEsquivou.Checked = false;
                ckbxVirandoSela.Checked = false;
                tbxFalhaControleMontaria.Text = "0";
                ckbxAtaqueSubito.Checked = false;
                rbtnADComum.Checked = true;
                tbxDistancia.Text = "0";
                tbxVelocidade.Text = "0";
                tbxTamanho.Text = "1.90";
                nudRco.Value = 1;
                tbxPrecisao.Text = "0";
                tbxTiros.Text = "1";
                tbxApontandoTurnos.Text = "0";
                tbxMagnitude.Text = "0";
                ckbxArmaFirmada.Checked = false;
                ckbxMiraLaser.Checked = false;
                lblRedutorMT.Text = "0";
            }
            else
            {
                rbtnAtaqueCACComum.Checked = true;
                rbtnGolpeComum.Checked = true;
                rbtnCACDesmontado.Checked = true;
            }

        }

        private void cbxVisibilidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxVisibilidade.SelectedIndex == 0)
            {
                lblRedutorVisibilidade.Text = "0";
            }
            else if (cbxVisibilidade.SelectedIndex == 1)
            {
                lblRedutorVisibilidade.Text = "-3";
            }
            else if (cbxVisibilidade.SelectedIndex == 2)
            {
                lblRedutorVisibilidade.Text = "-6";
            }
            else if (cbxVisibilidade.SelectedIndex == 3)
            {
                lblRedutorVisibilidade.Text = "-4";
            }
            else if (cbxVisibilidade.SelectedIndex == 4)
            {
                lblRedutorVisibilidade.Text = "-6";
            }
            else if (cbxVisibilidade.SelectedIndex == 5)
            {
                lblRedutorVisibilidade.Text = "-10";
            }
            else
            {
                lblRedutorVisibilidade.Text = "0";
            }
        }

        private void cbxPosicao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxPosicao.SelectedIndex == 0)
            {
                lblRedutorPosicao.Text = "0";
            }
            else if (cbxPosicao.SelectedIndex == 1)
            {
                lblRedutorPosicao.Text = "-2";
            }
            else if (cbxPosicao.SelectedIndex == 2)
            {
                lblRedutorPosicao.Text = "-2";
            }
            else if (cbxPosicao.SelectedIndex == 3)
            {
                lblRedutorPosicao.Text = "-4";
            }
            else if (cbxPosicao.SelectedIndex == 4)
            {
                lblRedutorPosicao.Text = "-2";
            }
            else if (cbxPosicao.SelectedIndex == 5)
            {
                lblRedutorPosicao.Text = "-4";
            }
            else
            {
                lblRedutorVisibilidade.Text = "0";
            }
        }

        private void cbxAlvo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxAlvo.SelectedIndex == 0) lblRedutorAlvo.Text = "-9";
            else if (cbxAlvo.SelectedIndex == 1) lblRedutorAlvo.Text = "-7";
            else if (cbxAlvo.SelectedIndex == 2) lblRedutorAlvo.Text = "-7";
            else if (cbxAlvo.SelectedIndex == 3) lblRedutorAlvo.Text = "-5";
            else if (cbxAlvo.SelectedIndex == 4) lblRedutorAlvo.Text = "-7";
            else if (cbxAlvo.SelectedIndex == 5) lblRedutorAlvo.Text = "-5";
            else if (cbxAlvo.SelectedIndex == 6) lblRedutorAlvo.Text = "-6";
            else if (cbxAlvo.SelectedIndex == 7) lblRedutorAlvo.Text = "-2";
            else if (cbxAlvo.SelectedIndex == 8) lblRedutorAlvo.Text = "-2";
            else if (cbxAlvo.SelectedIndex == 9) lblRedutorAlvo.Text = "0";
            else if (cbxAlvo.SelectedIndex == 10) lblRedutorAlvo.Text = "-3";
            else if (cbxAlvo.SelectedIndex == 11) lblRedutorAlvo.Text = "-2";
            else if (cbxAlvo.SelectedIndex == 12) lblRedutorAlvo.Text = "-2";
            else if (cbxAlvo.SelectedIndex == 13) lblRedutorAlvo.Text = "-4";
            else if (cbxAlvo.SelectedIndex == 14) lblRedutorAlvo.Text = "-4";
            else if (cbxAlvo.SelectedIndex == 15) lblRedutorAlvo.Text = "-5";
            else if (cbxAlvo.SelectedIndex == 16) lblRedutorAlvo.Text = "-5";
            else if (cbxAlvo.SelectedIndex == 17) lblRedutorAlvo.Text = "-7";
            else if (cbxAlvo.SelectedIndex == 18) lblRedutorAlvo.Text = "-5";
            else if (cbxAlvo.SelectedIndex == 19) lblRedutorAlvo.Text = "-8";
            else if (cbxAlvo.SelectedIndex == 20) lblRedutorAlvo.Text = "-3";
            else if (cbxAlvo.SelectedIndex == 21) lblRedutorAlvo.Text = "-8";
            else if (cbxAlvo.SelectedIndex == 22) lblRedutorAlvo.Text = "-10";
            else if (cbxAlvo.SelectedIndex == 23) lblRedutorAlvo.Text = "-5";
            else if (cbxAlvo.SelectedIndex == 24) lblRedutorAlvo.Text = "-4";
            else if (cbxAlvo.SelectedIndex == 25) lblRedutorAlvo.Text = "-3";
            else lblRedutorAlvo.Text = "0";
        }

        private void tbxTamanho_TextChanged(object sender, EventArgs e)
        {
            try
            {
                decimal tamanhoUser = Convert.ToDecimal(tbxTamanho.Text);
                if (tamanhoUser > 0)
                {
                    lblRedutorMT.Text = Gurps.RedutorTamanho(tamanhoUser, false).ToString();
                }
                else
                {
                    lblRedutorMT.Text = "0";
                }
            }
            catch { }
        }

        private void rbtnAtaqueCACComum_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnAtaqueCACComum.Checked == true)
            {
                lblRedutorTipoAtaqueCorpoACorpo.Text = "0";
                pnDuasArmas.Enabled = true;
            }
            else if (rbtnAtaqueTotalDeterminado.Checked == true)
            {
                lblRedutorTipoAtaqueCorpoACorpo.Text = "+4";
                pnDuasArmas.Enabled = true;
            }
            else if (rbtnAtaqueTotalForte.Checked == true)
            {
                lblRedutorTipoAtaqueCorpoACorpo.Text = "0";
                pnDuasArmas.Enabled = true;
            }
            else if (rbtnAvancarAtacarCAC.Checked == true)
            {
                lblRedutorTipoAtaqueCorpoACorpo.Text = "-4";
                pnDuasArmas.Enabled = true;
            }
            else if (rbtnAtaqueTotalDuploCAmb.Checked == true)
            {
                rbtnUmaArma.Checked = true;
                pnDuasArmas.Enabled = false;
                lblRedutorTipoAtaqueCorpoACorpo.Text = "0/0";
            }
            else if (rbtnAtaqueTotalDuploSAmb.Checked == true)
            {
                rbtnUmaArma.Checked = true;
                pnDuasArmas.Enabled = false;
                lblRedutorTipoAtaqueCorpoACorpo.Text = "0/-4";
            }
            else
            {
                lblRedutorTipoAtaqueCorpoACorpo.Text = "0";
                pnDuasArmas.Enabled = true;
            }
        }

        private void rbtnUmaArma_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnComAmbidestria.Checked == true)         lblRedutorDuasArmas.Text = "-4/-4";
            else if (rbtnSemAmbidestria.Checked == true)    lblRedutorDuasArmas.Text = "-4/-8";
            else                                            lblRedutorDuasArmas.Text = "0";
        }

        private void rbtnGolpeComum_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnGolpeComum.Checked == true) lblRedutorDesenfreadoRapido.Text = "0";
            else if (rbtnGolpeDesenfreado.Checked == true) lblRedutorDesenfreadoRapido.Text = "-5";
            else if (rbtnGolpeRapido.Checked == true) lblRedutorDesenfreadoRapido.Text = "-6 \r\n nos dois \r\n ataques";
            else if (rbtnGolpeRapidoTPUM.Checked == true) lblRedutorDesenfreadoRapido.Text = "-3 \r\n nos dois \r\n ataques";
            else lblRedutorDesenfreadoRapido.Text = "0";

            if (rbtnGolpeDesenfreado.Checked == true)
            {
                rbtnAtaqueTotalDeterminado.Checked = false;
                MessageBox.Show("- Um Golpe Desenfreado não precisa ser um golpe em balanço. Contudo, não é permitido realizar um 'golpe de ponta desenfreado' contra um alvo a mais de um metro de distância.\n\n- O Golpe Desenfreado pode ser combinado com Ataque Total, mas a opção 'Determinado' não é possível.\n\n- É possível realizar Golpe Desenfreado durante uma manobra Avançar e Atacar; neste caso, utilize a pior das duas penalidades.\n\n- Um personagem com Visão Periférica pode desferir ataques com armas de duas mãos contra os hexágonos laterais e ataques com armas de uma mão contra o hexágono do lado da arma (ex., hexágono direito para armas na mão direita) sem ter que se sujeitar ao Golpe Desenfreado. No entanto, ataques com armas de uma mão contra o lado oposto (ex., hexágono esquerdo para armas na mão direita) e ataques contra oponentes nas costas ainda são considerados Golpes Desenfreados.\n\n- Um personagem com Visão 360 Graus pode desferir ataques contra os hexágonos laterais e nas costas sem se sujeitar ao Golpe Desenfreado, mas ainda sofre penalidade de -2 para atacar o hexágono nas costas devido do ângulo desajeitado do ataque.\n\n- Algumas técnicas de artes marciais (ex.: Chute para Trás) permitem que o personagem ataque oponentes em suas costas sem se sujeitar ao Golpe Desenfreado.");
            }
        }

        private void ckbxAgarrado_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxAgarrado.Checked == true) lblAgarrado.Text = "-4";
            else lblAgarrado.Text = "0";
        }

        private void rbtnCACDesmontado_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnCACDesmontado.Checked == true) lblCACMontado.Text = "0";
            else if (rbtnCACMontadoMontariaAtacou.Checked == true) lblCACMontado.Text = "-2";
            else if (rbtnCACMontadoVelocidadeRelativa.Checked == true) lblCACMontado.Text = "-1";
            else lblCACMontado.Text = "0";
        }

        private void rbtnSemDistracao_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnSemDistracao.Checked == true) lblDistracao.Text = "0";
            else if (rbtnDistracaoPequena.Checked == true) lblDistracao.Text = "-2";
            else if (rbtnDistracaoGrande.Checked == true) lblDistracao.Text = "-3 \nou\nmais";
            else lblDistracao.Text = "0";
        }

        private void ckbxEscudoGrande_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxEscudoGrande.Checked == true) lblEscudoGrande.Text = "-2";
            else lblEscudoGrande.Text = "0";
        }

        private void ckbxPisoRuim_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxPisoRuim.Checked == true) lblPisoRuim.Text = "-2";
            else lblPisoRuim.Text = "0";
        }

        private void ckbxOcupanteExposto_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxOcupanteExposto.Checked == true) lblOcupanteExposto.Text = "-6";
            else lblOcupanteExposto.Text = "0";
        }

        private void ckbxMontariaEsquivou_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxMontariaEsquivou.Checked == true) lblMontariaEsquivou.Text = "-2";
            else lblMontariaEsquivou.Text = "0";
        }

        private void ckbxVirandoSela_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxVirandoSela.Checked == true) lblVirandoSela.Text = "-4";
            else lblVirandoSela.Text = "0";
        }

        private void rbtnADComum_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnADComum.Checked == true) lblRedutorTipoAtaqueADistancia.Text = "0";
            else if (rbtnADDeterminado.Checked == true) lblRedutorTipoAtaqueADistancia.Text = "1";
            else if (rbtnADAvancarAtacar.Checked == true)
            {
                tbxMagnitude_TextChanged(null, null);
                /*
                 * Ou redutor por Avançar e Atacar ou Bulk, o que for pior.
                 */
                if (Convert.ToInt16(lblMagnitude.Text) < -4)
                {
                    MessageBox.Show("Assumindo o redutor por Magnitude, que é pior.");
                    lblRedutorTipoAtaqueADistancia.Text = "0";
                }
                else
                {
                    lblRedutorTipoAtaqueADistancia.Text = "-4";
                }
            }
            else lblRedutorTipoAtaqueADistancia.Text = "0";
        }

        private void ckbxArmaFirmada_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxArmaFirmada.Checked == true) lblArmaFirmada.Text = "1";
            else lblArmaFirmada.Text = "0";
        }

        private void ckbxAtaqueSubito_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxAtaqueSubito.Checked == true)
            {
                lblAtaqueSubito.Text = "-2";
                tbxApontandoTurnos.Text = "0";
                rbtnSemAtaqueOportunidade.Checked = true;
            }
            else
            {
                lblAtaqueSubito.Text = "0";
            }
        }

        private void zeraAtaqueCAC()
        {
            rbtnAtaqueCACComum.Checked = true;
            rbtnCACDesmontado.Checked = true;
            rbtnGolpeComum.Checked = true;
        }

        private void zeraAtaqueAD()
        {
            rbtnADComum.Checked = true;
            tbxFalhaControleMontaria.Text = "0";
            ckbxOcupanteExposto.Checked = false;
            ckbxMontariaEsquivou.Checked = false;
            ckbxVirandoSela.Checked = false;
            tbxDistancia.Text = "0";
            tbxVelocidade.Text = "0";
            tbxTamanho.Text = "0";
            nudRco.Value = 1;
            tbxTiros.Text = "0";
            tbxMagnitude.Text = "0";
            tbxPrecisao.Text = "0";
            tbxApontandoTurnos.Text = "0";
            ckbxArmaFirmada.Checked = false;
            ckbxAtaqueSubito.Checked = false;
        }

        private void tbxDistancia_TextChanged(object sender, EventArgs e)
        {
            decimal velDistUser = 0;
            try
            {
                if (btnUnidade.Text == "m/s")
                    velDistUser = Convert.ToDecimal(tbxDistancia.Text) + Convert.ToDecimal(tbxVelocidade.Text);
                else // Converter de km/h para m/s
                {
                    velDistUser = Convert.ToDecimal(tbxDistancia.Text) + (Convert.ToDecimal(tbxVelocidade.Text)/3.6M) ;
                }
            }
            catch { }

            lblRedutorVelocDist.Text = Gurps.RedutorVelocidadeDistancia(velDistUser).ToString();
        }

        private void tbxTiros_TextChanged(object sender, EventArgs e)
        {
            int tiros = 0;

            try
            {
                tiros = Convert.ToInt16(tbxTiros.Text);
            }
            catch { }

            if (tiros > 4)
            {
                if (tiros <= 8) lblBonusParaAtingir.Text = "+1";
                else if (tiros <= 12) lblBonusParaAtingir.Text = "+2";
                else if (tiros <= 16) lblBonusParaAtingir.Text = "+3";
                else if (tiros <= 24) lblBonusParaAtingir.Text = "+4";
                else if (tiros <= 49) lblBonusParaAtingir.Text = "+5";
                else if (tiros <= 99) lblBonusParaAtingir.Text = "+6";
                else
                {
                    lblBonusParaAtingir.Text = "+" + ((tiros / 100)+6).ToString();
                }
            }
            else
            {
                lblBonusParaAtingir.Text = "0";
            }
        }

        private void tbxRecuo_TextChanged(object sender, EventArgs e)
        {
            if (nudRco.Value == 1)
            {
                MessageBox.Show("Para descobrir quantos disparos ADICIONAIS atingiram o alvo, divida a margem de sucesso da jogada de ataque pelo valor de RCO.\n\nPor exemplo, para uma arma com RCO 2:\n\n- Uma margem de sucesso de 0 ou 1 indica que apenas um disparo atingiu o alvo, i.e nenhum disparo ADICIONAL foi acertado;\n\n- Uma margem de sucesso de 2 ou 3 indica que somente um disparo ADICIONAL atingiu o alvo;\n\n- Uma margem de sucesso de 4 ou 5 indica que dois disparos ADICIONAIS atingiram o alvo;\n\nE assim por diante.");
            }
        }

        private void tbxMagnitude_TextChanged(object sender, EventArgs e)
        {
            /*
             * Só influi se o personagem estiver realizando a manobra Avançar e Atacar
             */
            if (rbtnADAvancarAtacar.Checked == true)
            {
                int magnitude = 0;

                try
                {
                    magnitude = Convert.ToInt16(tbxMagnitude.Text);
                }
                catch { }

                if (magnitude > 4)
                {
                    lblMagnitude.Text = "-" + magnitude;
                    lblRedutorTipoAtaqueADistancia.Text = "0";
                }
                else
                {
                    lblMagnitude.Text = "0";
                    lblRedutorTipoAtaqueADistancia.Text = "-4";
                }
            }
            else
            {
                lblMagnitude.Text = "0";
            }
        }

        private void tbxPrecisao_TextChanged(object sender, EventArgs e)
        {
            int turnos = 0, precisao = 0;

            try
            {
                precisao = Convert.ToInt16(tbxPrecisao.Text);
                turnos = Convert.ToInt16(tbxApontandoTurnos.Text);
            }
            catch { }

            if (turnos > 0)
            {
                /*
                 * Recebe +1 por turno apontando, até o Prec maximo da arma
                 */
                if (turnos > precisao) turnos = precisao;

                lblPrecisao.Text = "+" + turnos;
                ckbxAtaqueSubito.Checked = false;
            }
            else
            {
                lblPrecisao.Text = "0";
            }
        }

        private void ckbxMiraLaser_CheckedChanged(object sender, EventArgs e)
        {
            if (ckbxMiraLaser.Checked == true) lblMiraLaser.Text = "+1";
            else lblMiraLaser.Text = "0";
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtn1hex.Checked == true)
            {
                /*
                 * Apenas neste caso os bonus por mira não são perdidos
                 */
                lblAtaqueOportunidade.Text = "0";
            }
            else if (rbtn2hexes.Checked == true)
            {
                lblAtaqueOportunidade.Text = "-1";
            }
            else if (rbtn34hexes.Checked == true)
            {
                lblAtaqueOportunidade.Text = "-2";
            }
            else if (rbtn56hexes.Checked == true)
            {
                lblAtaqueOportunidade.Text = "-3";
            }
            else if (rbtn710hexes.Checked == true)
            {
                lblAtaqueOportunidade.Text = "-4";
            }
            else if (rbtn11maishexes.Checked == true)
            {
                lblAtaqueOportunidade.Text = "-5";
            }
            else
            {
                lblAtaqueOportunidade.Text = "0";
            }

            if (lblAtaqueOportunidade.Text != "0")
            {
                ckbxAtaqueSubito.Checked = false;
                tbxApontandoTurnos.Text = "0";
                tbxPrecisao.Text = "0";
            }
        }

        private void btnUnidade_Click(object sender, EventArgs e)
        {
            if (btnUnidade.Text == "m/s")
            {
                btnUnidade.Text = "km/h";
            }
            else
            {
                btnUnidade.Text = "m/s";
            }
            tbxDistancia_TextChanged(null, null);
        }

        private void rbGolpeEnganoso_CheckedChanged(object sender, EventArgs e)
        {
            if (rbGolpeEnganoso.Checked == true)
            {
                cbxEnganoso.Enabled = true;
                cbxEnganoso.SelectedIndex = 0;
                lblRedutorDesenfreadoRapido.Text = cbxEnganoso.Text;
            }
            else
            {
                cbxEnganoso.Enabled = false;
                cbxEnganoso.SelectedIndex = -1;
            }
        }

        private void cbxEnganoso_SelectedIndexChanged(object sender, EventArgs e)
        {
            lblRedutorDesenfreadoRapido.Text = cbxEnganoso.Text;
        }

        private void tcAtaque_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Preciso zerar todos os valores do outro tab quando houver uma mudança, senão valores passados anteriormente vão entrar no cálculo
        }

        private void lblCACMontado_TextChanged(object sender, EventArgs e)
        {
            btnCalculaRedutorFinalAtaque_Click(null, null);
        }
    }
}
