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
    public partial class FormDeslocamentoQuantico : Form
    {
        public FormDeslocamentoQuantico()
        {
            InitializeComponent();

            cbxDivergencia.SelectedIndex = 0;
            nudRetardo_ValueChanged(null, null);
            nudQuantum_ValueChanged(null, null);
        }

        private void cbxDivergencia_SelectedIndexChanged(object sender, EventArgs e)
        {
            int mod = 0;

            int result = Convert.ToInt16(nudDeslocamento.Value);

            lblAncora.Visible = false;
            if (nudDeslocamento.Value == 3)
                lblAncora.Visible = true;

            if (cbxDivergencia.SelectedIndex == 0)
            {
                lblEvento.Text = "Uma mudança pequena, do tipo encontrado na maioria dos paralelos próximos (IW, pag. 88).";
                mod = 1;
            }
            else if (cbxDivergencia.SelectedIndex == 1)
            {
                lblEvento.Text = "Uma mudança de líderes em uma potência menor; a carreira de uma importante figura artística; a fundação ou falência de uma grande empresa;\numa teoria científica influente.";
                mod = 2;
            }
            else if (cbxDivergencia.SelectedIndex == 2)
            {
                lblEvento.Text = "Uma mudança de líderes em uma grande potência; uma batalha em uma grande guerra; uma nova filosofia política; uma descoberta científica\nou invenção.";
                mod = 3;
            }
            else if (cbxDivergencia.SelectedIndex == 3)
            {
                lblEvento.Text = "Uma revolução ou guerra civil em uma grande potência; uma batalha decisiva; um novo paradigma científico em um determinado campo; um novo\ntipo de indústria";
                mod = 4;
            }
            else if (cbxDivergencia.SelectedIndex == 4)
            {
                lblEvento.Text = "A derrota de uma grande potência em uma grande guerra; uma mudança de NT; a destruição ou nascimento em massa de uma civilização\nou religião; o surgimento ou a interrupção de uma futura grande potência";
                mod = 5;
            }

            if (ckOrquestrador.Checked == true) mod = mod + 2;

            if (ckPlano.Checked == true) mod = mod + 3;

            lblResultado.ForeColor = Color.Black;
            if (result + mod <= 9)
            {
                lblResultado.Text = "Resultado " + (result + mod) + ": Não houve deslocamento, mas adicione +1 a qualquer outro teste feito em uma semana.";
                gbxRetardo.Enabled = false;
                gbxTempo.Enabled = false;
            }
            else if (result + mod <= 11)
            {
                lblResultado.Text = "Resultado " + (result + mod) + ": Não houve deslocamento, mas adicione +2 a qualquer outro teste feito em uma semana.";
                gbxRetardo.Enabled = false;
                gbxTempo.Enabled = false;
            }
            else if (result + mod <= 13)
            {
                lblResultado.ForeColor = Color.Blue;
                lblResultado.Text = "Resultado " + (result + mod) + ": Nenhum resultado imediato — mas se a mudança não for revertida, role novamente em 1dx10 horas, com +2.\nEste modificador é cumulativo, se jogado mais de uma vez.";
                gbxRetardo.Enabled = false;
                gbxTempo.Enabled = false;
            }
            else if (result + mod <= 15)
            {
                lblResultado.ForeColor = Color.Red;
                lblResultado.Text = "Resultado " + (result + mod) + ": Deslocamento de 1 quantum.";
                gbxRetardo.Enabled = true;
                gbxTempo.Enabled = true;
            }
            else if (result + mod <= 17)
            {
                lblResultado.ForeColor = Color.Red;
                lblResultado.Text = "Resultado " + (result + mod) + ": Deslocamento de 2 quanta.";
                gbxRetardo.Enabled = true;
                gbxTempo.Enabled = true;
            }
            else
            {
                lblResultado.ForeColor = Color.DarkRed;
                lblResultado.Text = "Resultado " + (result + mod) + ": Deslocamento de 1d quanta, mínimo de 3.";
                gbxRetardo.Enabled = true;
                gbxTempo.Enabled = true;
            }
        }

        private void nudRetardo_ValueChanged(object sender, EventArgs e)
        {
            if (nudRetardo.Value <= 6) lblRetardo.Text = "Retardo de 1d dias";
            else if (nudRetardo.Value <= 8) lblRetardo.Text = "Retardo de 2 dias";
            else if (nudRetardo.Value == 9) lblRetardo.Text = "Retardo de 1d semanas";
            else if (nudRetardo.Value == 10) lblRetardo.Text = "Retardo de 2 semanas";
            else if (nudRetardo.Value == 11) lblRetardo.Text = "Retardo de 3 semanas";
            else if (nudRetardo.Value == 12) lblRetardo.Text = "Retardo de 3dx2 semanas";
            else if (nudRetardo.Value == 13) lblRetardo.Text = "Retardo de 2d meses";
            else if (nudRetardo.Value <= 16) lblRetardo.Text = "Retardo de 2dx3 meses";
            else lblRetardo.Text = "2 anos, mais duas rolagens adicionais nesta tabela!";
        }

        private void nudQuantum_ValueChanged(object sender, EventArgs e)
        {
            int mod = 0;

            int result = Convert.ToInt16(nudTempo.Value);

            // homeline está em Q5, Centrum está em Q8, Reich 5 está em Q3
            //    R   B     C
            //1 2 3 4 5 6 7 8 9
            // A linha base detecta entre 3 e 7. fora disso, nada
            // Centrum, só em 7 a 9

            nudTempo.Enabled = true;

            if (rbInfinity.Checked == true)
            {
                if (nudQuantum.Value == 5) { mod = 0; lblModTempo.Text = "[0]"; }
                else if (nudQuantum.Value == 4 || nudQuantum.Value == 6) { mod = 1; lblModTempo.Text = "[+1]"; }
                else if (nudQuantum.Value == 3 || nudQuantum.Value == 7) { mod = 3; lblModTempo.Text = "[+3]"; }
                else
                {
                    nudTempo.Enabled = false;
                    lblTempo.Text = "Linha-Base (Secundus) não é capaz de detectar\num eco abaixo de Q3 ou acima de Q7!";
                }
            }
            else
            {
                if (nudQuantum.Value == 7 || nudQuantum.Value == 9) { mod = -1; lblModTempo.Text = "[-1]"; }
                else if (nudQuantum.Value == 8) { mod = -3; lblModTempo.Text = "[-3]"; }
                else
                {
                    nudTempo.Enabled = false;
                    lblTempo.Text = "Centrum não é capaz de detectar um eco abaixo\nde Q7 ou acima de Q9!";
                }
            }

            if (nudTempo.Enabled == true)
            {
                if ((mod + result) <= 6) lblTempo.Text = "Resultado " + (mod + result) + ": 1d dias";
                else if ((mod + result) <= 8) lblTempo.Text = "Resultado " + (mod + result) + ": 2 dias";
                else if ((mod + result) == 9) lblTempo.Text = "Resultado " + (mod + result) + ": 1d semanas";
                else if ((mod + result) == 10) lblTempo.Text = "Resultado " + (mod + result) + ": 2 semanas";
                else if ((mod + result) == 11) lblTempo.Text = "Resultado " + (mod + result) + ": 3 semanas";
                else if ((mod + result) == 12) lblTempo.Text = "Resultado " + (mod + result) + ": 3dx2 semanas";
                else if ((mod + result) == 13) lblTempo.Text = "Resultado " + (mod + result) + ": 2d meses";
                else if ((mod + result) <= 16) lblTempo.Text = "Resultado " + (mod + result) + ": 2dx3 meses";
                else lblTempo.Text = "Resultado " + (mod + result) + ": 2 anos, mais duas rolagens nesta tabela!";
            }

        }

        private void nudJanela_ValueChanged(object sender, EventArgs e)
        {
            if (nudJanela.Value < 3)
            {
                gbDeslocamento.Enabled = true;
                lblJanela.Text = "Instável";
                lblJanela.ForeColor = Color.Red;
            }
            else
            {
                gbDeslocamento.Enabled = false;
                lblJanela.Text = "Estável";
                lblJanela.ForeColor = Color.Black;
            }
        }
    }
}
