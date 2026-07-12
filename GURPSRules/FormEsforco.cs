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
    public partial class FormEsforco : Form
    {
        public FormEsforco()
        {
            InitializeComponent();
            tbxCk.Text = "Motivado por medo, raiva ou envolvimento de um ente querido, tendo porém fracassado em Verificação de Pânico, em teste de Autocontrole (com desvantagem apropriada) ou tendo sido vítima de tentativa de Intimidação bem-sucedida.";
            numericUpDown1_ValueChanged(null, null);
            cbxSituacao.SelectedIndex = 7;
            tbxObs.Text = "Atenção! Em caso de sucesso, o personagem recebe o aumento desejado em suas capacidades físicas. Contudo, isso não garante o sucesso na tarefa em questão — ele ainda pode fracassar no teste de DX para um salto com esforço adicional, por exemplo. Em caso de sucesso decisivo, não é preciso pagar o PF pelo esforço adicional. Em caso de fracasso, o personagem só consegue realizar o que conseguiria sem o esforço adicional. Numa falha crítica, ele perde um número de PV igual aos PF usados na tentativa — incluindo quaisquer PF que a tarefa exigiria independente do esforço adicional — e a tarefa fracassa automaticamente! Se o resultado nos dados for 18, o personagem também precisa fazer imediatamente um teste de HT para não adquirir uma desvantagem temporária adequada à tarefa. Trate a recuperação dessa desvantagem como descrito em Duração de Lesões Incapacitantes (pág.422). Um resultado muito ruim no teste de HT pode até mesmo resultar numa desvantagem permanente!";
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            decimal ganho = nudAumento.Value;

            lblGanho.Text = "Ganho real: " + Math.Floor(nudST.Value + (nudST.Value * ganho/100));

            decimal modificador = (ganho / 5) * -1;

            if (ckFracasso.Checked == true) modificador = modificador + 5;

            modificador = modificador - nudFadiga.Value;

            if (modificador == 0)
            {
                lblRedutor.ForeColor = Color.Black;
                lblRedutor.Text = modificador.ToString();
            }
            else if (modificador > 0)
            {
                lblRedutor.ForeColor = Color.Blue;
                lblRedutor.Text = "+" + modificador.ToString();
            }
            else
            {
                lblRedutor.ForeColor = Color.Crimson;
                lblRedutor.Text = modificador.ToString();
            }
        }

        private void cbxSituacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxSituacao.SelectedIndex == 0) // Arremesso
                tbxDesc.Text = "Custa 1 PF por tentativa. Os aumentos na ST afetam tanto o dano quanto a distância, mas não a Base de Carga usada para calcular o peso do objeto que o personagem é capaz de arremessar. Adicione os bônus referentes às perícias Arremesso ou Arte do Arremesso depois do esforço adicional.";
            else if (cbxSituacao.SelectedIndex == 1) // Caminhada
                tbxDesc.Text = "Faça um teste de esforço adicional por dia. O EA aumenta em 2 o custo em PF que ele gasta ao interromper a marcha (v.Fadiga, pág. 426). Aplique o dano devido à falha crítica no final do dia e tenha como base o valor modificado de PF. Por exemplo, se um personagem normalmente perderia 5 PF ao parar uma marcha, ele perde 7 PF se usar esforço adicional — além disso, se ele obteve uma falha crítica, o personagem também termina o dia com uma lesão de 7 PV! Se estiver usando a perícia Caminhada, o personagem faz um único teste de Caminhada baseado em Vontade, -1 a cada 5% de aumento na quilometragem, além do acréscimo básico de +20% em função do sucesso no teste de Caminhada (-1 para + 25%, -2 para +30% e assim por diante).";
            else if (cbxSituacao.SelectedIndex == 2) // Corrida
                tbxDesc.Text = "Para cada 15 segundos de disparada ou minuto de corrida ritmada, o personagem deve fazer um teste de esforço adicional e pagar 1 PF. Esse custo é adicional ao custo normal em PF de um fracasso no teste de HT durante a corrida! Em caso de falha crítica, o personagem sofre uma lesão em uma perna; num resultado de 18, ele temporariamente adquire a desvantagem Perna Incapacitada (v. Deficiência Física, pág. 130).";
            else if (cbxSituacao.SelectedIndex == 3) // Escavacao
                tbxDesc.Text = "Ação contínua, custa 1 PF por teste. Para cada hora de escavação, o personagem deve fazer um teste de esforço adicional e pagar 1 PF. Esse custo é adicional ao custo normal em PF. Em caso de falha crítica, o personagem sofre uma lesão nas costas que só pode ser curada com descanso(não Primeiros Socorros); num resultado de 18, ele temporariamente adquire a desvantagem Problemas na Coluna (pág. 153).";
            else if (cbxSituacao.SelectedIndex == 4) // Levantar e mover objetos
                tbxDesc.Text = "Para cada minuto de esforço contínuo, o personagem deve fazer um teste de esforço adicional e pagar 1 PF. (Esse custo é adicional ao custo normal de 1 PF por segundo por carregar uma carga mais pesada que 10×BC.) Em caso de falha crítica, o personagem sofre uma lesão nas costas que só pode ser curada com descanso (não Primeiros Socorros); num resultado de 18, ele temporariamente adquire a desvantagem Problemas na Coluna (pág. 153). Quando estiver usando a perícia Levantamento, o personagem faz um único teste de Levantamento baseado em Vontade, com -1 para cada 10% de aumento na Base de Carga. Esse acréscimo substitui o bônus normal de 5% por ponto de margem de sucesso.";
            else if (cbxSituacao.SelectedIndex == 5) // Natação
                tbxDesc.Text = "Para cada minuto de natação, o personagem deve fazer um teste de esforço adicional e pagar 1 PF. Esse custo é adicional ao custo normal em PF por um fracasso no teste de HT durante o nado.";
            else if (cbxSituacao.SelectedIndex == 6) // Salto
                tbxDesc.Text = "Custa 1 PF por tentativa. Numa falha crítica, o personagem sofre uma lesão no pé ou na perna (a critério do Mestre, ou determinado aleatoriamente); num resultado de 18, ele temporariamente adquire a desvantagem Perna Incapacitada (v.Deficiência Física, pág. 129).";
            else if (cbxSituacao.SelectedIndex == 7) // Defesa Exaltada
                tbxDesc.Text = "Se executar uma manobra que não seja um Ataque Total, o personagem pode gastar 1 PF para receber um bônus de +2 em um único teste de defesa. Ele pode usar esse bônus para compensar a penalidade por aparar várias vezes com uma mão; v. Aparar, pág. 376.";
            else if (cbxSituacao.SelectedIndex == 8) //Rajada de Golpes
                tbxDesc.Text = "Se executar uma manobra Ataque, o personagem pode reduzir pela metade a penalidade por Golpe Rápido (v. Golpe Rápido, pág. 370). Custa 1 PF por ataque.";
            else if (cbxSituacao.SelectedIndex == 9) // Golpe Poderoso
                tbxDesc.Text = "Se executar uma manobra Ataque em combate corpo a corpo, o personagem pode gastar PF para receber o mesmo bônus de dano de um Ataque Total (Forte) (v. Ataque Total, pág. 365) sem sacrificar as defesas. Custa 1 PF por ataque.";
        }
    }
}
