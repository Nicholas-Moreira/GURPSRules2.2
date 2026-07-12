using System;
using System.Drawing;
using System.Windows.Forms;

namespace GURPSRules
{
    public partial class FormMagiaCerimonial : Form
    {
        public FormMagiaCerimonial()
        {
            InitializeComponent();
            RecalcularCerimonia();
        }

        private void RecalcularCerimonia()
        {
            int tempoBase = LerInt(tbxTempoPadrao);
            lblTempoNecessario.Text = (tempoBase * 10) + " (ajustar unidade)";

            int energiaReq = LerInt(tbxEnergiaRequerida);
            if (energiaReq < 0) energiaReq = 0;

            int energiaG = LerInt(tbxEnergiaGemas);
            if (energiaG < 0) energiaG = 0;

            int energiaOperador = LerInt(tbxPFOperador);
            if (energiaOperador < 0) energiaOperador = 0;

            int energiaM = LerInt(lblPFMagos);
            int energiaNM = LerInt(lblPFNaoMagos);
            int energiaObs = LerInt(lblPFObservadores);
            int energiaOp = LerInt(lblPFOpositores);

            int energiaTotal = energiaOperador + energiaM + energiaNM + energiaObs + energiaOp + energiaG;
            if (energiaTotal < 0) energiaTotal = 0;
            lblTotalEnergia.Text = energiaTotal.ToString();

            int bonus = CalcularBonus(energiaReq, energiaTotal);
            lblBonus.Text = "+" + bonus;

            int nhOperador = LerInt(tbxNHOperador);
            if (nhOperador < 0) nhOperador = 0;
            lblNHEfetivoOperador.Text = (nhOperador + bonus).ToString();

            if (energiaTotal >= energiaReq && energiaReq > 0)
            {
                lblPossivel.ForeColor = Color.Blue;
                lblPossivel.Text = "Sim";
            }
            else
            {
                lblPossivel.ForeColor = Color.Red;
                lblPossivel.Text = "Não";
            }
        }

        private int CalcularBonus(int energiaReq, int energiaTotal)
        {
            if (energiaReq <= 0) return 0;

            int ereq20 = energiaReq + ((energiaReq * 20) / 100);
            int ereq40 = energiaReq + ((energiaReq * 40) / 100);
            int ereq60 = energiaReq + ((energiaReq * 60) / 100);
            int ereq100 = energiaReq * 2; // mesmo que +100%

            if (energiaTotal <= energiaReq) return 0;

            if (energiaTotal >= ereq100)
            {
                // bônus escalonado, mas com teto
                int multbonus = (energiaTotal / energiaReq) - 1;
                int bonus = 3 + multbonus;
                if (bonus > 6) bonus = 6; // opcional: teto
                return bonus;
            }
            else if (energiaTotal >= ereq60) return 3;
            else if (energiaTotal >= ereq40) return 2;
            else if (energiaTotal >= ereq20) return 1;
            else return 0;
        }

        private int LerInt(TextBox tb)
        {
            int v;
            return int.TryParse(tb.Text, out v) ? v : 0;
        }

        private int LerInt(Label lbl)
        {
            int v;
            return int.TryParse(lbl.Text, out v) ? v : 0;
        }

        private void tbxTempoPadrao_TextChanged(object sender, EventArgs e)
        {
            RecalcularCerimonia();
        }

        private void tbxEnergiaRequerida_TextChanged(object sender, EventArgs e)
        {
            RecalcularCerimonia();
        }

        private void tbxMagosNH15_TextChanged(object sender, EventArgs e)
        {
            int magos = LerInt(tbxMagosNH15);
            int pfPorMago = LerInt(tbxPFMagosNH15);
            if (magos < 0) magos = 0;
            if (pfPorMago < 0) pfPorMago = 0;

            lblPFMagos.Text = (magos * pfPorMago).ToString();
            RecalcularCerimonia();
        }

        private void tbxNaoMagosNH15_TextChanged(object sender, EventArgs e)
        {
            int naomagos = LerInt(tbxNaoMagosNH15);
            if (naomagos < 0) naomagos = 0;
            lblPFNaoMagos.Text = (naomagos * 3).ToString();
            RecalcularCerimonia();
        }

        private void tbxObservadores_TextChanged(object sender, EventArgs e)
        {
            int observadores = LerInt(tbxObservadores);
            if (observadores < 0) observadores = 0;
            else if (observadores > 100) observadores = 100;
            lblPFObservadores.Text = observadores.ToString();
            RecalcularCerimonia();
        }

        private void tbxOpositores_TextChanged(object sender, EventArgs e)
        {
            int opositores = LerInt(tbxOpositores);
            if (opositores < 0) opositores = 0;
            else if (opositores > 100) opositores = 100;
            lblPFOpositores.Text = (opositores * -5).ToString();
            RecalcularCerimonia();
        }
    }
}
