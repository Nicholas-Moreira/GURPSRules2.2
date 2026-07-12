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
    public partial class FormDefesasAtivas : Form
    {
        decimal ultimoValorBD = 0;
        public FormDefesasAtivas()
        {
            InitializeComponent();

            cbxDefesaAtiva.SelectedIndex = 0;
            cbxDefesaTotal.SelectedIndex = 0;
            cbxEquipamentoAtacante.SelectedIndex = 0;
            cbxEquipamentoDefensor.SelectedIndex = 0;
            cbxPosicaoDefesa.SelectedIndex = 0;
            cbxTipoEsquiva.SelectedIndex = 0;
            cbxSituacaoDefensor.SelectedIndex = 3;
        }

        private void ckVisaoPeriferica_CheckedChanged(object sender, EventArgs e)
        {
            if (ckVisaoPeriferica.Checked == true)
            {
                rbAtaqueTras.Enabled = true;
                lblAtaqueTras.Text = "-2";
                lblAtaqueLateral.Text = "0";
                rbAtaqueLateral.ForeColor = Color.Green;
            }
            else
            {
                rbAtaqueFrente.Checked = true;
                rbAtaqueTras.Checked = false;
                rbAtaqueTras.Enabled = false;
                lblAtaqueTras.Text = "Defesa impossível";
                lblAtaqueLateral.Text = "-2";
                rbAtaqueLateral.ForeColor = Color.Black;
            }
            CalculaModificador();
        }

        private void cbxDefesaTotal_SelectedIndexChanged(object sender, EventArgs e)
        {
            cbxSegundaDefesa.Visible = false;
            label3.Visible = false;
            cbxSegundaDefesa.Items.Clear();

            if (cbxDefesaTotal.SelectedIndex == 2)
            {
                string selectedItem = cbxDefesaAtiva.SelectedItem?.ToString();

                foreach (var item in cbxDefesaAtiva.Items)
                {
                    if (item.ToString() != selectedItem)
                    {
                        cbxSegundaDefesa.Items.Add(item);
                    }
                }

                cbxSegundaDefesa.SelectedIndex = 0;
                cbxSegundaDefesa.Visible = true;
                label3.Visible = true;
            }
            CalculaModificador();
        }

        private void cbxDefesaAtiva_SelectedIndexChanged(object sender, EventArgs e)
        {
            gbxEsquiva.Visible = false;
            gbxAparar.Visible = false;
            gbxBloqueio.Visible = false;
            ckAmbidestria.Enabled = false;
            nudCarga.Enabled = true;
            lblDescCarga.Enabled = true;
            ckJudoBoxeCarate.Enabled = true;
            ckMestreArmas.Enabled = false;

            if (cbxSegundaDefesa.Visible == true)
            {
                cbxDefesaTotal_SelectedIndexChanged(null, null);
            }

            if (cbxDefesaAtiva.SelectedIndex == 0)
            {
                gbxEsquiva.Visible = true;
            }
            else if (cbxDefesaAtiva.SelectedIndex == 1)
            {
                gbxAparar.Visible = true;
                ckAmbidestria.Enabled = true;
                ckMestreArmas.Enabled = true;
            }
            else if (cbxDefesaAtiva.SelectedIndex == 2)
            {
                gbxBloqueio.Visible = true;
                nudCarga.Enabled = false;
                lblDescCarga.Enabled = false;
                nudCarga.Value = 0;
                ckJudoBoxeCarate.Enabled = false;
            }

            CalculaModificador();
        }

        private void nudDefesaAmpliada_ValueChanged(object sender, EventArgs e)
        {
            lblDefesaAmpliada.Text = "+" + nudDefesaAmpliada.Value;
            CalculaModificador();
        }

        private void ckReflexosCombate_CheckedChanged(object sender, EventArgs e)
        {
            lblReflexosCombate.Text = "0";
            if (ckReflexosCombate.Checked == true)
                lblReflexosCombate.Text = "+1";

            CalculaModificador();
        }

        private void nudEnganoso_ValueChanged(object sender, EventArgs e)
        {
            lblEnganoso.Text = (nudEnganoso.Value / 2).ToString();
            CalculaModificador();
        }

        private void nudFinta_ValueChanged(object sender, EventArgs e)
        {
            lblFinta.Text = (nudFinta.Value * -1).ToString();
            CalculaModificador();
        }

        private void ckAmbidestria_CheckedChanged(object sender, EventArgs e)
        {
            lblMaoInabil.Text = "-2";
            ckMaoInabil.ForeColor = Color.Black;

            if (ckAmbidestria.Checked == true)
            {
                lblMaoInabil.Text = "0";
                ckMaoInabil.ForeColor = Color.Green;
            }

            CalculaModificador();
        }

        private void nudVezAparar_ValueChanged(object sender, EventArgs e)
        {
            int valor = (int)nudVezAparar.Value;
            if (ckMestreArmas.Checked == true)
            {
                lblVezAparar.Text = (-(valor - 1) * 2).ToString();
            }
            else
            {
                lblVezAparar.Text = (-(valor - 1) * 4).ToString();
            }

            CalculaModificador();
        }

        private void ckMestreArmas_CheckedChanged(object sender, EventArgs e)
        {
            label12.ForeColor = Color.Black;
            label13.ForeColor = Color.Black;

            if (ckMestreArmas.Checked == true)
            {
                label12.ForeColor = Color.Green;
                label13.ForeColor = Color.Green;
            }

            nudVezAparar_ValueChanged(null, null);
            CalculaModificador();
        }

        private void nudBD_ValueChanged(object sender, EventArgs e)
        {
            lblBD.Text = "+" + nudBD.Value;
            if (ckArmaFogo.Checked == false) ultimoValorBD = nudBD.Value;

            CalculaModificador();
        }

        private void nudAtribulacao_ValueChanged(object sender, EventArgs e)
        {
            lblAtribulacao.Text = nudAtribulacao.Value.ToString();
            CalculaModificador();
        }

        private void nudCarga_ValueChanged(object sender, EventArgs e)
        {
            lblCarga.Text = (nudCarga.Value * -1).ToString();
            tbxObs.Text = "";
            ckJudoBoxeCarate.ForeColor = Color.Black;

            if (lblCarga.Text != "0")
            {
                ckJudoBoxeCarate.Checked = true;
                ckJudoBoxeCarate.ForeColor = Color.Green;
                tbxObs.Text = "Atenção! Apenas para Esquiva ou Aparar, usando Armas de Esgrima, Judô ou Caratê!";

                if (cbxDefesaAtiva.SelectedIndex == 2)
                    cbxDefesaAtiva.SelectedIndex = 1;

            }
            else
            {
                ckJudoBoxeCarate.Checked = false;
            }

            CalculaModificador();
        }

        private void ckJudoBoxeCarate_CheckedChanged(object sender, EventArgs e)
        {
            lblApararRetirada.Text = "+1";
            ckApararRetirada.ForeColor = Color.Navy;
            lblDescTipoEsquiva.ForeColor = Color.Black;
            lblDescCarga.ForeColor = Color.Black;

            if (ckJudoBoxeCarate.Checked == true)
            {
                lblDescTipoEsquiva.ForeColor = Color.Green;
                ckApararRetirada.ForeColor = Color.Green;
                lblDescCarga.ForeColor = Color.Green;
                lblApararRetirada.Text = "+3";
                lblCarga.Text = "0";
                cbxTipoEsquiva.Items.RemoveAt(4);
                cbxTipoEsquiva.Items.Add("Defensor usou Esquiva com Retirada (+3)");
                tbxObs.Text = "Atenção! Para Aparar com arma de esgrima, Judô ou Caratê, adicione a penalidade de carga!";

                if (gbxEsquiva.Visible == true)
                {
                    cbxTipoEsquiva.DroppedDown = true;
                }
            }
            else
            {
                cbxTipoEsquiva.Items.RemoveAt(4);
                cbxTipoEsquiva.Items.Add("Defensor usou Esquiva com Retirada (+1)");
            }

            CalculaModificador();
        }

        private void nudDistracao_ValueChanged(object sender, EventArgs e)
        {
            lblDistracao.Text = nudDistracao.Value.ToString();
            CalculaModificador();
        }

        private void nudCavalgar_ValueChanged(object sender, EventArgs e)
        {
            int valor = (int)nudCavalgar.Value;
            lblCavalgar.Text = valor > 12 ? "0" : "-" + (12 - valor).ToString();
            CalculaModificador();
        }



        private void CalculaModificador()
        {
            int mod = 0;

            mod = mod + Gurps.PegaModCombobox(cbxEquipamentoAtacante);
            mod = mod + Gurps.PegaModCombobox(cbxEquipamentoDefensor);
            mod = mod + Gurps.PegaModCombobox(cbxPosicaoDefesa);
            mod = mod + Gurps.PegaModCombobox(cbxSituacaoDefensor);
            mod = mod + Gurps.PegaModCombobox(cbxTipoEsquiva);
            mod = mod + Gurps.PegaModCombobox(cbxDefesaTotal);

            mod = mod + Convert.ToInt16(lblAtribulacao.Text);
            mod = mod + Convert.ToInt16(lblCarga.Text);
            mod = mod + Convert.ToInt16(lblDistracao.Text);
            mod = mod + Convert.ToInt16(lblCavalgar.Text);
            mod = mod + Convert.ToInt16(lblEnganoso.Text);
            mod = mod + Convert.ToInt16(lblFinta.Text);
            mod = mod + Convert.ToInt16(lblDefesaAmpliada.Text);
            mod = mod + Convert.ToInt16(lblBD.Text);
            mod = mod + Convert.ToInt16(lblVezAparar.Text);

            if (ckAtordoado.Checked) mod = mod - 4;
            if (ckIncapazVer.Checked) mod = mod - 4;
            if (ckPisoRuim.Checked) mod = mod - 1;
            if (ckDuasArmas.Checked) mod = mod - 2;
            if (ckReflexosCombate.Checked) mod = mod + 1;
            if (ckMiraLaser.Checked) mod = mod + 1;
            if (ckMaoInabil.Checked) mod = mod + (Convert.ToInt16(lblMaoInabil.Text));
            if (ckApararRetirada.Checked) mod = mod + (Convert.ToInt16(lblApararRetirada.Text));
            if (ckTelegrafico.Checked) mod = mod + 2;

            if (rbAtaqueLateral.Checked == true)
                mod = mod + (Convert.ToInt16(lblAtaqueLateral.Text));
            else if (rbAtaqueTras.Checked == true)
                mod = mod - 2;

            if (ckAtaqueTotalUltimoTurno.Checked)
            {
            }
            else
            {
                Gurps.TrataLabel(mod, lblMod);
            }
        }

        private void ckbxAvancarAtacarUltimoTurno_CheckedChanged(object sender, EventArgs e)
        {
            cbxDefesaAtiva.Items.Clear();
            cbxDefesaAtiva.Items.Add("Esquiva");
            cbxDefesaAtiva.Items.Add("Aparar");
            cbxDefesaAtiva.Items.Add("Bloqueio");
            lblDescDefesaAtiva.ForeColor = Color.Black;
            tbxObs.Text = "";

            if (ckAvancarAtacarUltimoTurno.Checked == true)
            {
                cbxDefesaAtiva.Items.RemoveAt(1);
                gbxAparar.Visible = false;
                lblDescDefesaAtiva.ForeColor = Color.Green;
                tbxObs.Text = "Atenção! Pode usar apenas Esquiva e Bloqueio nesse turno!";
            }

            CalculaModificador();
        }

        private void ckbxAtaqueTotalUltimoTurno_CheckedChanged(object sender, EventArgs e)
        {
            CalculaModificador();

            if (ckAtaqueTotalUltimoTurno.Checked == true)
            {
                lblMod.Text = "Não pode se defender nesse turno!";
                lblMod.ForeColor = Color.Red;
            }
        }

        private void ckApararRetirada_CheckedChanged(object sender, EventArgs e)
        {
            tbxObs.Text = "";

            if (ckIncapazVer.Checked == true)
                tbxObs.Text = "Atenção! Bloquear ou Aparar requer também um teste de Audição-2!";

            CalculaModificador();
        }

        private void cbxSituacaoDefensor_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void rbAtaqueLateral_CheckedChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void gbxEsquiva_VisibleChanged(object sender, EventArgs e)
        {
            if (gbxEsquiva.Visible == false)
            {
                cbxTipoEsquiva.SelectedIndex = 0;
                ckMiraLaser.Checked = false;
            }

            CalculaModificador();
        }

        private void gbxBloqueio_VisibleChanged(object sender, EventArgs e)
        {
            if (gbxBloqueio.Visible == false)
            {
                nudBD.Value = 0;
            }

            CalculaModificador();
        }

        private void gbxAparar_VisibleChanged(object sender, EventArgs e)
        {
            if (gbxAparar.Visible == false)
            {
                cbxEquipamentoAtacante.SelectedIndex = 0;
                cbxEquipamentoDefensor.SelectedIndex = 0;
                ckMaoInabil.Checked = false;
                ckApararRetirada.Checked = false;
                nudVezAparar.Value = 1;
            }

            CalculaModificador();
        }

        private void cbxTipoEsquiva_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;

            // Define the format of the text
            string text = cbxTipoEsquiva.Items[e.Index].ToString();
            Brush brush = SystemBrushes.WindowText; // Default text color

            // Check if this is the item to color in green
            if (text == "Defensor usou Esquiva com Retirada (+3)" && ckJudoBoxeCarate.Checked == true)
            {
                brush = Brushes.Green; // Change text color to green
            }

            // Draw the background
            e.DrawBackground();

            // Draw the text
            e.Graphics.DrawString(text, e.Font, brush, e.Bounds, StringFormat.GenericDefault);

            // Draw the focus rectangle if the item has focus
            e.DrawFocusRectangle();
        }

        private void cbxSegundaDefesa_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbxSegundaDefesa.SelectedIndex != -1)
                tbxObs.Text = "Atenção! Anote o modificador da 1a. defesa, zere tudo, e anote o modificador da 2a. defesa.";
        }

        private void ckArmaFogo_CheckedChanged(object sender, EventArgs e)
        {
            lblDescBD.ForeColor = Color.Navy;
            nudBD.Value = ultimoValorBD;

            if (ckArmaFogo.Checked == true)
            {
                nudBD.Value = 0;
                lblDescBD.ForeColor = Color.Red;
            }
        }

        private void ckTelegrafico_CheckedChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }
    }
}
