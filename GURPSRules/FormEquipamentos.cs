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
    public partial class FormEquipamentos : Form
    {
        public FormEquipamentos()
        {
            InitializeComponent();
            this.cbTipoEquipamento.Items.AddRange(new object[] {
            "Sem equipamento (-5)",
            "Equipamento improvisado (-2)",
            "Equipamento básico (0)",
            "Equipamento de boa qualidade (+1)",
            "Equipamento de qualidade superior (+2)",
            "Melhor equipamento possível para o NT 2 (+2)",
            "Melhor equipamento possível para o NT 3 (+2)",
            "Melhor equipamento possível para o NT 4 (+2)",
            "Melhor equipamento possível para o NT 5 (+2)",
            "Melhor equipamento possível para o NT 6 (+3)",
            "Melhor equipamento possível para o NT 7 (+3)",
            "Melhor equipamento possível para o NT 8 (+4)",
            "Melhor equipamento possível para o NT 9 (+4)",
            "Melhor equipamento possível para o NT 10 (+5)",
            "Melhor equipamento possível para o NT 11 (+5)",
            "Melhor equipamento possível para o NT 12 (+6)"});
            cbTipoEquipamento.SelectedIndex = 2;
        }

        private void cbTipoEquipamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            int indice = cbTipoEquipamento.SelectedIndex;
            cbTipoEquipamento.Items.Clear();
            if (rbPericiaOutra.Checked)
            {
                this.cbTipoEquipamento.Items.AddRange(new object[] {
                "Sem equipamento (-5)",
                "Equipamento improvisado (-2)"});
            }
            else
            {
                this.cbTipoEquipamento.Items.AddRange(new object[] {
                "Sem equipamento (-10)",
                "Equipamento improvisado (-5)"});
            }

            this.cbTipoEquipamento.Items.AddRange(new object[] {
            "Equipamento básico (0)",
            "Equipamento de boa qualidade (+1)",
            "Equipamento de qualidade superior (+2)",
            "Melhor equipamento possível para o NT 2 (+2)",
            "Melhor equipamento possível para o NT 3 (+2)",
            "Melhor equipamento possível para o NT 4 (+2)",
            "Melhor equipamento possível para o NT 5 (+2)",
            "Melhor equipamento possível para o NT 6 (+3)",
            "Melhor equipamento possível para o NT 7 (+3)",
            "Melhor equipamento possível para o NT 8 (+4)",
            "Melhor equipamento possível para o NT 9 (+4)",
            "Melhor equipamento possível para o NT 10 (+5)",
            "Melhor equipamento possível para o NT 11 (+5)",
            "Melhor equipamento possível para o NT 12 (+6)"});

            cbTipoEquipamento.SelectedIndex = indice;
        }

        private void somaMod(object sender, EventArgs e)
        {
            int mod = 0;
            lblModEquip.Text = "0";
            gbEquipamentoBasico.Enabled = true;

            if (cbTipoEquipamento.SelectedIndex < 2)
            {
                nudItem.Value = 0;
                rbNormal.Checked = true;
                gbEquipamentoBasico.Enabled = false;
            }

            lblObs.Text = "Custo normal";
            mod = Gurps.PegaModCombobox(cbTipoEquipamento);

            if (cbTipoEquipamento.SelectedIndex == 3)
            {
                lblObs.Text = "Custa 5x mais!";
            }
            else if (cbTipoEquipamento.SelectedIndex == 4)
            {
                lblObs.Text = "Custa 20x mais!";
            }
            else if (cbTipoEquipamento.SelectedIndex == 5)
            {
                lblObs.Text = "Não está a venda!";
            }

            mod = mod + (int)(nudItem.Value * -1);

            if (rbPouco.Checked == true) mod = mod - 1;
            else if (rbRazoavel.Checked == true) mod = mod - 2;
            else if (rbMuito.Checked == true) mod = mod - 3;

            Gurps.TrataLabel(mod, lblMod);
        }
    }
}
