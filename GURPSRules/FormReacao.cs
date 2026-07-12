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
    public partial class FormReacao : Form
    {
        String explicacaoCompleta; 
        String desastrosa = "Reação geral: O PdM odeia os PdJs e faz o possível para serem prejudicados.\n\nEm uma situação de combate iminente, os PdMs atacam violentamente sem pedir nem oferecer clemência.\n\nTransações comerciais estão condenadas. O comerciante não quer nada com os PdJs. Faça um teste de \"combate iminente\" com penalidade de - 2.\n\nPedidos de ajuda são totalmente negados. Faça um teste de \"combate iminente\" com penalidade de -4.\n\nSe a situação exigir um combate, mas não for possível realizá-lo por algum motivo, o PdM deve fazer o possível para prejudicar os PdJs.\n\nPedidos de informação são recebidos com fúria. Faça um teste de \"combate iminente\" com penalidade de -2.\n\nLealdade: O PdM odeia os PdJs ou está na folha de pagamento do inimigo, e irá aproveitar a primeira oportunidade para traí-los.";
        String muitoRuim = "Reação geral: O PdM antipatiza com os PdJs e tenta prejudicá-los se isso lhe for conveniente.\n\nEm uma situação de combate iminente, os PdMs atacam e fogem se perceberem que não têm chance(um combate em andamento continua normalmente).\n\nTransações comerciais são praticamente impossíveis.O comerciante pede três vezes o preço justo ou oferece 1/3 do preço justo.\n\nPedidos de ajuda são negados.Faça um teste de \"combate iminente\": nenhuma reação melhor que \"Neutra\" é possível.\n\nPedidos de informação são respondidos com mentiras maliciosas.\n\nLealdade: O PdM antipatiza com os PdJs e abandona o emprego(provavelmente levando tudo que puder carregar) ou trai os PdJs assim que possível.";
        String ruim = "Reação geral: O PdM dá pouca importância para os PdJs e irá prejudicá-los se isso lhe trouxer algum benefício.\n\nEm uma situação de combate iminente, os PdMs atacam, a menos que estejam em menor número -- neste caso eles fogem, provavelmente para tentar uma emboscada mais tarde (um combate em andamento continua).\n\nTransações comerciais vão mal. O comerciante pede o dobro do preço justo ou oferece a metade do preço justo.\n\nPedidos de ajuda são negados. Os PdMs seguem seu rumo, ignorando os PdJs.\n\nPedidos de informação são negados. Os PdMs mentem maliciosamente ou exigem uma recompensa pela informação. Se forem pagos, eles darão informações verdadeiras, mas incompletas.\n\nLealdade: O PdM não respeita os PdJs. Ele os abandona ou trai, e será um funcionário preguiçoso.";
        String fraca = "Reação geral: O PdM não se deixa impressionar. Ele pode se tornar hostil se isso lhe trouxer um lucro muito grande ou houver pouco perigo.\n\nEm uma situação de combate iminente, os PdMs desafiam e insultam os PdJs, exigindo que eles saíam da região. Se os PdJs permanecerem, os PdMs os atacam a não ser que estejam em menor número; nesse caso, eles fogem (um combate em andamento continua).\n\nTransações comerciais são improfícuas. O comerciante pede 120% do preço justo ou oferece 75% do preço justo.\n\nPedidos de ajuda são negados, mas subornos, súplicas e ameaças podem funcionar. Os PdJs podem fazer um novo teste com uma penalidade de -2.\n\nPedidos de informação são improdutivos. Os PdMs alegam não ter a informação ou fornecem dados incompletos. Um suborno pode ajudar a refrescar a memória; faça um novo teste se um suborno for oferecido.\n\nLealdade: O PdM não fica muito impressionado com os PdJs ou não gosta do emprego; ele acredita que trabalha muito e ganha pouco. Ele provavelmente trairá os PdJs se a oferta for boa e certamente trocará de emprego se achar que encontrou algo \"melhor\".";
        String neutra = "Reação geral: O PdM ignora os PdJs tanto quanto possível. Ele está totalmente desinteressado.\n\nEm uma situação de combate iminente, os PdMs ficam inclinados a seguir seus caminhos e deixar os PdJs seguirem o deles (se um combate estiver em andamento, os PdMs tentam bater em retirada).\n\nTransações comerciais seguem de modo rotineiro. O comerciante compra e vende pelo preço justo.\n\nPedidos de ajuda são concedidos, se forem simples. Pedidos complexos são negados, mas os PdJs podem tentar novamente com uma penalidade de -2.\n\nPedidos de informação são bem-sucedidos. O PdM dá a informação pedida se for simples. Se a pergunta for complexa, a resposta pode ser vaga.\n\nLealdade: O PdM vê os PdJs como \"só mais um patrão\" e esse é só mais um emprego. Ele trabalha suficientemente para manter o patrão satisfeito, nada mais. Ele não deixa o emprego a não ser que tenha certeza de ter encontrado algo melhor, e não trairá os PdJs a não ser que a tentação seja muito grande.";
        String boa = "Reação geral: O PdM gosta dos PdJs e será prestativo dentro de limites cotidianos razoáveis.\n\nEm uma situação de combate iminente, os PdMs acham os PdJs dignos de estima ou muito fortes para serem atacados.\n\nOs PdJs podem pedir ajuda ou informações; faça um novo teste com um bônus de +1 (se um combate já estiver em andamento, os PdMs fogem).\n\nTransações comerciais serão boas. O comerciante compra e vende pelo preço justo e oferece voluntariamente algumas informações úteis ou ajuda, se possível.\n\nPedidos de ajuda são concedidos se forem razoáveis. A atitude dos PdMs é prestativa. Mesmo que o pedido seja absurdo e devesse ser negado, eles oferecem conselhos úteis.\n\nPedidos de informação são bem-sucedidos. A pergunta é respondida com precisão.\n\nLealdade: O PdM gosta dos PdJs ou do emprego. Ele é leal, trabalha duro e aceita qualquer risco razoável que os PdJs também aceitem.";
        String muitoBoa = "Reação geral: O PdM tem os PdJs em alta conta e é bastante prestativo e amistoso.\n\nEm uma situação de combate iminente, os PdMs serão amigáveis. Os PdJs podem pedir ajuda ou informações (faça um novo teste com um bônus de +3). Até mesmo inimigos jurados acham uma desculpa para deixar os PdJs em paz... por enquanto (se um combate já estiver em andamento, os PdMs fogem, se possível; caso contrário, se rendem).\n\nTransações comerciais serão muito boas. O comerciante aceita a oferta dos PdJs, a não ser que eles queiram comprar seus bens por menos de 80% do preço justo, ou vender acima de 150% do preço justo. Neste caso, ele oferece esses valores. Ele também oferece ajuda e conselhos.\n\nPedidos de ajuda são concedidos, a não ser que sejam totalmente absurdos. Quaisquer informações úteis que os PdMs tenham a dar serão dadas voluntariamente.\n\nPedidos de informação são bem-sucedidos. O PdM responde com detalhes e oferece voluntariamente quaisquer outras informações relacionadas com aquele pedido.\n\nLealdade: O PdM trabalha muito duro e arriscará a vida, se necessário. Na maioria das vezes, ele coloca os interesses dos PdJs à frente dos seus próprios.";
        String excelente = "Reação geral: O PdM fica extremamente impressionado com os PdJs e os ajuda da melhor forma possível, dentro dos limites de suas capacidades.\n\nEm uma situação de combate iminente, os PdMs serão extremamente amigáveis. Eles podem até se juntar ao grupo temporariamente.Os PdJs podem pedir ajuda ou informações; faça um novo teste com um bônus de +5(se um combate já estiver em andamento, os PdMs se rendem).\n\nTransações comerciais serão extremamente boas.O comerciante aceita a oferta dos PdJs, a não ser que eles queiram comprar seus bens por menos de 50 % do preço justo, ou vender acima de 200 % do preço justo. Neste caso, ele oferecerá esses valores. Ele também oferece ajuda e conselhos.\n\nPedidos de ajuda são concedidos.Os PdMs ajudam como puderem, até mesmo oferecendo ajuda adicional.\n\nPedidos de informação são extremamente bem-sucedidos.A pergunta é respondida completamente. Se o PdM não souber tudo que os PdJs precisam, ele tentará descobrir. Ele pode até se oferecer para ajudar: faça um teste para pedido de ajuda com bônus de +2, sendo impossível qualquer reação pior que \"Fraca\".\n\nLealdade: O PdM adora os PdJs ou a causa deles, trabalha com disposição incrível, coloca os interesses dos PdJs sempre à frente dos seus e até morreria por eles.";
        public FormReacao()
        {
            InitializeComponent();
        }

        private void tbxAparencia_TextChanged(object sender, EventArgs e)
        {
            Gurps.TrataLabel((int)(nudPericias.Value + nudPreconceito.Value + nudAparenciaCarisma.Value + nudComportamento.Value), lblAparencia);
        }

        private void tbxPdJMaisForte_TextChanged(object sender, EventArgs e)
        {
            int idioma = ckIdioma.Checked ? -2 : 0;
            int intruso = ckIntruso.Checked ? -2 : 0;
            Gurps.TrataLabel((int)(nudPdJMaisForte.Value + idioma + intruso), lblCombate);
        }

        private void tbxPrecoFavorecePdJ_TextChanged(object sender, EventArgs e)
        {
            int comercio = rbComercio20.Checked ? 2 : (rbComercio.Checked ? 1 : 0);
            Gurps.TrataLabel((int)(nudPrecoFavorecePdJ.Value + comercio), lblComercio);
        }

        private void rbPedidoSimples_CheckedChanged(object sender, EventArgs e)
        {
            int pedido = rbPedidoIrracional.Checked ? -3 : (rbPedidoComplexo.Checked ? -1 : (rbPedidoSimples.Checked ? 1 : 0));
            int inconveniente = ckPedidoIncoveniente.Checked ? -1 : 0;
            int perigo = ckPedidoPdMPerigo.Checked ? -3 : 0;
            int risco = ckPedidoPdMRisco.Checked ? -2 : 0;

            Gurps.TrataLabel((int)(pedido + inconveniente + risco + perigo), lblAjuda);
        }

        private void rbQuestaoMuitoComplexa_CheckedChanged(object sender, EventArgs e)
        {
            int complexa = rbQuestaoMuitoComplexa.Checked ? -2 : (rbQuestaoComplexa.Checked ? -1 : 0);
            int conta = ckNaoContaPdJ.Checked ? -3 : 0;
            int perigo = ckInfoColocaPdMPerigo.Checked ? -3 : 0;
            Gurps.TrataLabel((int)(complexa + conta + perigo + nudSuborno.Value + nudHistoriador.Value), lblInformacao);
        }

        private void tbxSalarioAcima_TextChanged(object sender, EventArgs e)
        {
            int causa = ckPdMLeal.Checked ? 2 : 0;
            Gurps.TrataLabel((int)(causa + nudSalarioAcima.Value), lblLealdade);
        }

        private void lblLealdade_TextChanged(object sender, EventArgs e)
        {
            int GetLabelValue(Label lbl) => Convert.ToInt16(lbl.Text);

            int aparencia = GetLabelValue(lblAparencia);
            int combate = GetLabelValue(lblCombate);
            int comerciais = GetLabelValue(lblComercio);
            int ajuda = GetLabelValue(lblAjuda);
            int info = GetLabelValue(lblInformacao);
            int lealdade = GetLabelValue(lblLealdade);

            int mod = lealdade + info + ajuda + comerciais + combate + aparencia;

            Gurps.TrataLabel(mod, lblMod);
        }


        private void nudResultado_ValueChanged(object sender, EventArgs e)
        {
            Color color;
            string resultadoTexto;

            if (nudResultado.Value < 1)
            {
                color = Color.SaddleBrown;
                resultadoTexto = "0 ou menos: Desastrosa";
                explicacaoCompleta = desastrosa;
            }
            else if (nudResultado.Value < 4)
            {
                color = Color.Red;
                resultadoTexto = "1 a 3: Muito Ruim";
                explicacaoCompleta = muitoRuim;
            }
            else if (nudResultado.Value < 7)
            {
                color = Color.Orange;
                resultadoTexto = "4 a 6: Ruim";
                explicacaoCompleta = ruim;
            }
            else if (nudResultado.Value < 10)
            {
                color = Color.Yellow;
                resultadoTexto = "7 a 9: Fraca";
                explicacaoCompleta = fraca;
            }
            else if (nudResultado.Value < 13)
            {
                color = Color.White;
                resultadoTexto = "10 a 12: Neutra";
                explicacaoCompleta = neutra;
            }
            else if (nudResultado.Value < 16)
            {
                color = Color.RoyalBlue;
                resultadoTexto = "13 a 15: Boa";
                explicacaoCompleta = boa;
            }
            else if (nudResultado.Value < 19)
            {
                color = Color.LightGreen;
                resultadoTexto = "16 a 18: Muito boa";
                explicacaoCompleta = muitoBoa;
            }
            else
            {
                color = Color.Green;
                resultadoTexto = "19 ou mais: Excelente";
                explicacaoCompleta = excelente;
            }

            tbxResultado.BackColor = color;
            tbxResultado.Text = resultadoTexto;
        }

        private void tbxResultado_DoubleClick(object sender, EventArgs e)
        {
            MessageBox.Show(explicacaoCompleta);
        }
    }
}
