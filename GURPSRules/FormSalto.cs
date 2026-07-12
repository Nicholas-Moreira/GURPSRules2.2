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
    public partial class formSalto : Form
    {
        public formSalto()
        {
            InitializeComponent();
            cbxSaltoCarga.SelectedIndex = 0;
            cbxGravidade.SelectedIndex = 0;

            tbxDesc.Text = "Observações sobre saltos em combate: 1) Para saltar sobre um objeto pequeno durante um combate (qualquer coisa com MT<3 ou mais níveis que o do personagem), ele deve usar uma manobra Deslocamento, sendo que o salto custa um ponto adicional de movimento. Não é necessário teste de salto! 2) Para saltar sobre um objeto maior (como uma cadeira) ou para cima de algo como uma mesa durante um combate, o personagem gasta um turno inteiro e usa uma manobra Deslocamento. Assim, também não é necessário teste de salto! 3) Saltos maiores ou mais difíceis deverão exigir teste de salto, com penalidades de -1 a -5. 4) Se cair de uma altura menor ou igual ao seu salto em altura máximo, o personagem não sofre nenhum dano. É possível aumentar essa altura em cinco metros com um sucesso num teste de Acrobacia. 5) Para escalar um objeto vertical sem realizar teste de DX ou Salto, o personagem deve gastar dois turnos e realizar duas manobras Deslocamento consecutivas. Nesse caso, o sucesso é automático.";
        }

        private void tbxDeslBasSalto_TextChanged(object sender, EventArgs e)
        {
            decimal carga = 0;
            if (cbxSaltoCarga.SelectedIndex == 0) carga = 1M;
            else if (cbxSaltoCarga.SelectedIndex == 1) carga = 0.8M;
            else if (cbxSaltoCarga.SelectedIndex == 2) carga = 0.6M;
            else if (cbxSaltoCarga.SelectedIndex == 3) carga = 0.4M;
            else if (cbxSaltoCarga.SelectedIndex == 4) carga = 0.2M;

            decimal perSalto = nudSalto.Value;
            decimal deslBas = nudDeslBasico.Value;

            int superSalto = Convert.ToInt16(nudSuperSalto.Value);
            int deslAmpliado = Convert.ToInt16(nudDeslAmpliado.Value);
            decimal impulso = nudImpulso.Value;
            decimal gravidade = Convert.ToDecimal(lblGravidade.Text);
            if (gravidade <= 0) gravidade = 1;

            // Salto usando o DB
            decimal deslBasDA = deslBas;
            for (int i = 0; i < deslAmpliado; i++)
            {
                deslBasDA *= 2;
            }
            lblDBDA.Text = Math.Round(deslBasDA, 2) + " m/s (" + Math.Round(deslBasDA * 3.6M, 2) + " km/h)";

            decimal alt = ((deslBasDA * 15) - 25);
            decimal dist = ((deslBasDA * 60) - 90);
            decimal maxAlt = alt * 2;
            decimal maxDist = dist * 2;
            decimal altImpulso = ((deslBasDA + impulso) * 15) - 25;
            decimal distImpulso = ((deslBasDA + impulso) * 60) - 90;
            if (altImpulso > maxAlt) altImpulso = maxAlt;
            if (distImpulso > maxDist) distImpulso = maxDist;

            for (int i = 0; i < superSalto; i++)
            {
                altImpulso *= 2;
                distImpulso *= 2;
            }

            altImpulso = altImpulso * carga * 1/gravidade;
            distImpulso = distImpulso * carga * 1 / gravidade;

            // Salto usando NH em Salto/2 
            decimal nhDA = Math.Floor(perSalto/2);
            for (int i = 0; i < deslAmpliado; i++)
            {
                nhDA *= 2;
            }
            lblNHDA.Text = Math.Round(nhDA, 2) + " m/s (" + Math.Round(nhDA * 3.6M, 2) + " km/h)";

            decimal altNH = ((nhDA * 15) - 25);
            decimal distNH = ((nhDA * 60) - 90);
            decimal maxNHAlt = alt * 2;
            decimal maxNHDist = dist * 2;
            decimal altNHImpulso = ((nhDA + impulso) * 15) - 25;
            decimal distNHImpulso = ((nhDA + impulso) * 60) - 90;
            if (altNHImpulso > maxAlt) altNHImpulso = maxNHAlt;
            if (distImpulso > maxDist) distNHImpulso = maxNHDist;

            for (int i = 0; i < superSalto; i++)
            {
                altNHImpulso *= 2;
                distNHImpulso *= 2;
            }

            altNHImpulso = altNHImpulso * carga * 1 / gravidade;
            distNHImpulso = distNHImpulso * carga * 1 / gravidade;

            lblAlturaSalto.Text = "Usando o Deslocamento Básico: " + Math.Round(altImpulso/100, 2) + " m; usando NH em Salto: " + Math.Round(altNHImpulso/100, 2) + " m";
            lblDistanciaSalto.Text = "Usando o Deslocamento Básico: " + Math.Round(distImpulso/100, 2) + " m; usando NH em Salto: " + Math.Round(distNHImpulso/100, 2) + " m";
        }

        private void cbxSaltoCarga_SelectedIndexChanged(object sender, EventArgs e)
        {
            tbxDeslBasSalto_TextChanged(null, null);
        }

        private void cbxGravidade_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxGravidade.SelectedIndex == 0) lblGravidade.Text = "1";
            else if (cbxGravidade.SelectedIndex == 1) lblGravidade.Text = "0,17";
            else if (cbxGravidade.SelectedIndex == 2) lblGravidade.Text = "0,38";
            else lblGravidade.Text = "1";
        }
    }
}
