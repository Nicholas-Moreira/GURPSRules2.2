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
    public partial class formQueimadura : Form
    {
        public formQueimadura()
        {
            InitializeComponent();
            cbxTipoQueimadura.SelectedIndex = 0;
            cbxMateriais.SelectedIndex = 0;
            cbxVestimentas.SelectedIndex = 0;
        }

        private void cbxTipoQueimadura_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxTipoQueimadura.SelectedIndex == 0)
            {
                lblDano.Text = "1d-3 qmd";
                tbxDesc.Text = "Receber 3 ou mais pontos de dano ateiam fogo a parte das roupas, provocando 1d-4 pontos de dano/seg e DX-2 enquanto o fogo não for abafado com as mãos (manobra Preparar + rolagem de DX). Receber 10 ou mais pontos de dano ateia fogo a toda a roupa, provocando 1d-1 pontos de dano/seg e DX-3, exceto nos testes para apagar o fogo (normalmente rolar no chão com teste de DX a cada 3 manobras Preparar, ou pular na água).";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 1)
            {
                lblDano.Text = "1d-1 qmd";
                tbxDesc.Text = "Receber 3 ou mais pontos de dano ateiam fogo a parte das roupas, provocando 1d-4 pontos de dano/seg e DX-2 enquanto o fogo não for abafado com as mãos (manobra Preparar + rolagem de DX). Receber 10 ou mais pontos de dano ateia fogo a toda a roupa, provocando 1d-1 pontos de dano/seg e DX-3, exceto nos testes para apagar o fogo (normalmente rolar no chão com teste de DX a cada 3 manobras Preparar, ou pular na água).";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 2)
            {
                lblDano.Text = "3d qmd";
                tbxDesc.Text = "Receber 3 ou mais pontos de dano ateiam fogo a parte das roupas, provocando 1d-4 pontos de dano/seg e DX-2 enquanto o fogo não for abafado com as mãos (manobra Preparar + rolagem de DX). Receber 10 ou mais pontos de dano ateia fogo a toda a roupa, provocando 1d-1 pontos de dano/seg e DX-3, exceto nos testes para apagar o fogo (normalmente rolar no chão com teste de DX a cada 3 manobras Preparar, ou pular na água).";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 3)
            {
                lblDano.Text = "1d-1 qmd";
                tbxDesc.Text = "Receber 3 ou mais pontos de dano ateiam fogo a parte das roupas, provocando 1d-4 pontos de dano/seg e DX-2 enquanto o fogo não for abafado com as mãos (manobra Preparar + rolagem de DX). Receber 10 ou mais pontos de dano ateia fogo a toda a roupa, provocando 1d-1 pontos de dano/seg e DX-3, exceto nos testes para apagar o fogo (normalmente rolar no chão com teste de DX a cada 3 manobras Preparar, ou pular na água).";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 4)
            {
                lblDano.Text = "3d qmd";
                tbxDesc.Text = "Receber 3 ou mais pontos de dano ateiam fogo a parte das roupas, provocando 1d-4 pontos de dano/seg e DX-2 enquanto o fogo não for abafado com as mãos (manobra Preparar + rolagem de DX). Receber 10 ou mais pontos de dano ateia fogo a toda a roupa, provocando 1d-1 pontos de dano/seg e DX-3, exceto nos testes para apagar o fogo (normalmente rolar no chão com teste de DX a cada 3 manobras Preparar, ou pular na água).";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 5)
            {
                lblDano.Text = "Uma bola de fogo de 2d qmd basta";
                tbxDesc.Text = "O portador do escudo sofre DX-2 e 1d-5 pontos de dano por segundo até se livrar do objeto. Receber 3 ou mais pontos de dano ateiam fogo a parte das roupas, provocando 1d-4 pontos de dano/seg e DX-2 enquanto o fogo não for abafado com as mãos (manobra Preparar + rolagem de DX). Receber 10 ou mais pontos de dano ateia fogo a toda a roupa, provocando 1d-1 pontos de dano/seg e DX-3, exceto nos testes para apagar o fogo (normalmente rolar no chão com teste de DX a cada 3 manobras Preparar, ou pular na água).";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 6)
            {
                lblDano.Text = "1d-3";
                tbxDesc.Text = "Sentindo bastante desconforto!";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 7)
            {
                lblDano.Text = "6d-3";
                tbxDesc.Text = "Esse dano é uma sugestão, pois o MB diz que o indivíduo ficaria às portas da morte. Se vira.";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 8)
            {
                lblDano.Text = "Irrisório";
                tbxDesc.Text = "O MB diz que provavelmente esses indivíduos ficarão apenas com coceiras na pele, mas os detalhes ficam por conta do GM.";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 9)
            {
                lblDano.Text = "Depende";
                tbxDesc.Text = "A pele humana começa a queimar a partir dos 70 °C. Mesmo que nenhum dano penetre a RD, o personagem rapidamente se superaquece se a temperatura ambiente estiver acima de 9x sua zona de conforto (em um incêndio, por exemplo). Depois de 3 × RD segundos, é necessário fazer um teste de HT a cada segundo. Em caso de fracasso, perde 1 PF. A RD fornece sua proteção normal contra o dano por queimadura, mas não surte efeito sobre a perda de PF. A partir de 5°C do fim da zona de conforto, role contra HT ou Sobrevivência (Deserto, baseada em HT), a cada 30 minutos, com penalidade igual ao nível de carga. Fracassar custa 1 PF (falha crítica: 1d PF)";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 10)
            {
                lblDano.Text = "Depende";
                tbxDesc.Text = "A cada 30 min num clima congelante, role HT ou Sobrevivência (Polar, baseada em HT), o que for menor. Sob vento leve (15+ km/h) o teste deve ser feito a cada 15 min, e sob vento forte (50+ km/h), a cada 10 min. Fracassar custa 1 PF. Para recuperar PF e PV perdidos por frio é necessário estar em abrigo adequado e uma fonte de calor.";
            }
            else if (cbxTipoQueimadura.SelectedIndex == 11)
            {
                lblDano.Text = "Depende";
                tbxDesc.Text = "A imersão repentina em águas gélidas ou em um ambiente criogênico podem provocar a morte por choque térmico. Observe que a água impura (como a água salgada dos oceanos) pode ficar mais fria que a temperatura normal de congelamento da água! Se estiver vestindo um traje seco de mergulho inteiramente à prova d’água o personagem só sofrerá os efeitos normais do congelamento.Caso contrário, ele precisa fazer um teste de HT a cada minuto de imersão. Não modifique este teste em função das roupas. Em caso de sucesso, ele perde 1 PF.Em caso de fracasso, ele perde um número de PF igual à margem de fracasso.";
            }
            else
            {
                lblDano.Text = "Shit";
                tbxDesc.Text = "Shit[2]";
            }
        }

        private void cbxMateriais_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxMateriais.SelectedIndex == 0) lblQueima.Text = "Qualquer";
            else if (cbxMateriais.SelectedIndex == 1) lblQueima.Text = "1";
            else if (cbxMateriais.SelectedIndex == 2) lblQueima.Text = "3";
            else if (cbxMateriais.SelectedIndex == 3) lblQueima.Text = "10";
            else if (cbxMateriais.SelectedIndex == 4) lblQueima.Text = "30";
            else if (cbxMateriais.SelectedIndex == 5) lblQueima.Text = "N/A";
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cbxVestimentas_SelectedIndexChanged(object sender, EventArgs e)
        {
            int mod = 0;

            mod = mod + Gurps.PegaModCombobox(cbxVestimentas);
            if (ckRoupasMolhadas.Checked) mod = mod - 5;
            mod = mod + Convert.ToInt16(lblTemperatura.Text);

            Gurps.TrataLabel(mod, lblModFrio);
        }

        private void nudTemperatura_ValueChanged(object sender, EventArgs e)
        {
            lblTemperatura.Text = Math.Round((nudTemperatura.Value + 18)/5, 0).ToString();
        }
    }
}
