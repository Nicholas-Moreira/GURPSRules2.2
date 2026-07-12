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
    public partial class FormDobra : Form
    {
        int mod = 0;
        int custo = 100;

        int _distancia = 0;
        int _preparo = 0;
        int _pf = 0;

        int _carga = 0;
        int _confiavel = 0;
        int _limDistancia = 0;

        public FormDobra()
        {
            InitializeComponent();

            cbxDistancia.SelectedIndex = 0;
            cbxPreparo.SelectedIndex = 6;
            cbxPF.SelectedIndex = 0;

            cbxLimiteDistancia.SelectedIndex = 10;
            cbxCarga.SelectedIndex = 0;
            cbxConfiavel.SelectedIndex = 0;
        }

        private void cbxDistancia_SelectedIndexChanged(object sender, EventArgs e)
        {
            mod = mod - _distancia;
            _distancia = Convert.ToInt16(cbxDistancia.Text.Split('[')[1].Replace("]", ""));
            lblDistancia.Text = _distancia.ToString();
            mod = mod + _distancia;

            if (mod > 0)
                lblMod.Text = "+" + mod.ToString();
            else
                lblMod.Text = mod.ToString();
        }

        private void cbxPreparo_SelectedIndexChanged(object sender, EventArgs e)
        {
            mod = mod - _preparo;
            _preparo = Convert.ToInt16(cbxPreparo.Text.Split('[')[1].Replace("]", ""));
            lblPreparo.Text = _preparo.ToString();
            mod = mod + _preparo;

            if (mod > 0)
                lblMod.Text = "+" + mod.ToString();
            else
                lblMod.Text = mod.ToString();
        }

        private void lblMod_TextChanged(object sender, EventArgs e)
        {
        }

        private void cbxPF_SelectedIndexChanged(object sender, EventArgs e)
        {
            mod = mod - _pf;
            _pf = Convert.ToInt16(cbxPF.Text.Split('[')[1].Replace("]", ""));
            lblPF.Text = _pf.ToString();
            mod = mod + _pf;

            if (mod > 0)
                lblMod.Text = "+" + mod.ToString();
            else
                lblMod.Text = mod.ToString();
        }

        private void ckVisao_CheckedChanged(object sender, EventArgs e)
        {
            string textoCk = ((CheckBox)sender).Text;

            if (((CheckBox)sender).Checked == true)
            {
                mod = mod + Convert.ToInt16(textoCk.Split('[')[1].Replace("]", ""));
            }
            else
            {
                mod = mod - Convert.ToInt16(textoCk.Split('[')[1].Replace("]", ""));
            }

            if (((CheckBox)sender).Name == "ckModCego")
            {
                int indice = cbxPF.SelectedIndex;
                cbxPF.Items.Clear();
                if (ckModCego.Checked == true)
                {
                    cbxPF.Items.AddRange(new object[] {
                    "0 [0]",
                    "1 [-2]",
                    "2 [-4]",
                    "3 [-6]",
                    "4 [-8]",
                    "5 [-10]",
                    "6 [-12]",
                    "7 [-14]",
                    "8 [-16]",
                    "9 [-18]",
                    "10 [-20]"});
                }
                else
                {
                    cbxPF.Items.AddRange(new object[] {
                    "0 [0]",
                    "1 [-1]",
                    "2 [-2]",
                    "3 [-3]",
                    "4 [-4]",
                    "5 [-5]",
                    "6 [-6]",
                    "7 [-7]",
                    "8 [-8]",
                    "9 [-9]",
                    "10 [-10]",
                    "11 [-11]",
                    "12 [-12]",
                    "13 [-13]",
                    "14 [-14]",
                    "15 [-15]"});
                }
                mod = mod - _pf;
                _pf = 0;
                lblPF.Text = "0";

                if (indice > 0)
                {
                    if (cbxPF.Items.Count - 1 > indice)
                        cbxPF.SelectedIndex = indice;
                    else
                        cbxPF.SelectedIndex = cbxPF.Items.Count - 1;
                }
            }

            if (mod > 0)
                lblMod.Text = "+" + mod.ToString();
            else
                lblMod.Text = mod.ToString();
        }

        private void cbxCarga_SelectedIndexChanged(object sender, EventArgs e)
        {
            custo = custo - _carga;
            _carga = Convert.ToInt16(cbxCarga.Text.Split('[')[1].Split('%')[0]);
            lblCarga.Text = "+" + _carga + "%" ;
            custo = custo + _carga;

            lblCusto.Text = custo.ToString();
        }

        private void cbxConfiavel_SelectedIndexChanged(object sender, EventArgs e)
        {
            custo = custo - _confiavel;
            _confiavel = Convert.ToInt16(cbxConfiavel.Text.Split('[')[1].Split('%')[0]);
            lblConfiavel.Text = "+" + _confiavel + "%";
            custo = custo + _confiavel;

            lblCusto.Text = custo.ToString();
        }

        private void cbxLimiteDistancia_SelectedIndexChanged(object sender, EventArgs e)
        {
            custo = custo - _limDistancia;
            _limDistancia = Convert.ToInt16(cbxLimiteDistancia.Text.Split('[')[1].Split('%')[0]);
            lblLimDistancia.Text = _limDistancia + "%";
            custo = custo + _limDistancia;

            lblCusto.Text = custo.ToString();
        }

        private void ckCego_CheckedChanged(object sender, EventArgs e)
        {
            string textoCk = ((CheckBox)sender).Text;

            if (((CheckBox)sender).Checked == true)
            {
                custo = custo + Convert.ToInt16(textoCk.Split('[')[1].Split('%')[0]);
            }
            else
            {
                custo = custo - Convert.ToInt16(textoCk.Split('[')[1].Split('%')[0]);
            }

            lblCusto.Text = custo.ToString();
        }
    }
}
