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
    public partial class FormMagiaSintatica : Form
    {
        public FormMagiaSintatica()
        {
            InitializeComponent();

            ConfigurarDgvCaotica();
            nudMargem_ValueChanged(null, null);
            cbxTempoOperacao.Text = "Tempo de Operação padrão";
        }

        private void nudMargem_ValueChanged(object sender, EventArgs e)
        {
            dgvCaotica.Rows.Clear();

            int margem = Convert.ToInt32(nudMargem.Value);

            string distanciaMax;
            string distanciaTemporalMax;
            string distanciaInformacao;
            string areaMax;
            string duracaoMax;
            string margemDano;
            string margemCura;
            string margemAtributos;
            string multiplosAlvos;
            string constituintes;
            string peso;
            string familiaridade;

            switch (margem)
            {
                case 0:
                    distanciaMax = "Apenas toque";
                    distanciaTemporalMax = "Alguns momentos";
                    areaMax = "2 m";
                    duracaoMax = "Momentâneo";
                    margemDano = "1d-2";
                    margemCura = "1d PV";
                    margemAtributos = "Até 5 pontos em Atributos";
                    multiplosAlvos = "Apenas 1 alvo";
                    constituintes = "Apenas 1 constituinte ou elemento";
                    peso = "Até 5 kg";
                    familiaridade = "Apenas alvo próximo o suficiente para ser tocado ou na linha de visão, ou com nome místico conhecido";
                    distanciaInformacao = "Até 200 metros";
                    break;

                case 1:
                    distanciaMax = "2 m";
                    distanciaTemporalMax = "10 minutos";
                    areaMax = "3 m";
                    duracaoMax = "10 minutos";
                    margemDano = "1d-1";
                    margemCura = "1d+1 PV";
                    margemAtributos = "Até 10 pontos em Atributos";
                    multiplosAlvos = "Apenas 1 alvo";
                    constituintes = "Até 3 constituintes ou elementos";
                    peso = "Até 15 kg";
                    familiaridade = "Membro próximo da família, ente querido, um objeto favorito ou algo com que o mago possua um forte vínculo místico";
                    distanciaInformacao = "Até 750 metros";
                    break;

                case 2:
                    distanciaMax = "5 m";
                    distanciaTemporalMax = "1 hora";
                    areaMax = "5 m";
                    duracaoMax = "1 hora";
                    margemDano = "1d";
                    margemCura = "1d+2 PV";
                    margemAtributos = "Até 20 pontos em Atributos";
                    multiplosAlvos = "Até 2 ou 3 alvos";
                    constituintes = "Até 3 constituintes ou elementos";
                    peso = "Até 50 kg";
                    familiaridade = "Um amigo, uma posse qualquer, algo com um vínculo místico estabelecido";
                    distanciaInformacao = "Até 1,5 Km";
                    break;

                case 3:
                    distanciaMax = "10 m";
                    distanciaTemporalMax = "1 dia";
                    areaMax = "7 m";
                    duracaoMax = "12 horas";
                    margemDano = "2d-2";
                    margemCura = "2d PV";
                    margemAtributos = "Até 30 pontos em Atributos";
                    multiplosAlvos = "Até 2 ou 3 alvos";
                    constituintes = "Até 5 constituintes ou elementos";
                    peso = "Até 150 kg";
                    familiaridade = "Um amigo, uma posse qualquer, algo com um vínculo místico estabelecido";
                    distanciaInformacao = "Até 4,5 Km";
                    break;

                case 4:
                    distanciaMax = "20 m";
                    distanciaTemporalMax = "1 semana";
                    areaMax = "10 m";
                    duracaoMax = "1 dia";
                    margemDano = "2d";
                    margemCura = "2d+1 PV";
                    margemAtributos = "Até 40 pontos em Atributos";
                    multiplosAlvos = "Até 4 ou 5 alvos";
                    constituintes = "Até 10 constituintes ou elementos";
                    peso = "Até 500 kg";
                    familiaridade = "Lugar ou pessoa que o mago possa identificar com um nome único, ou que manuseou e estudou, ou que pode ver numa tevê ou holograma mágico";
                    distanciaInformacao = "Até 15 Km";
                    break;

                case 5:
                    distanciaMax = "50 m";
                    distanciaTemporalMax = "1 mês";
                    areaMax = "15 m";
                    duracaoMax = "1 semana";
                    margemDano = "3d-2";
                    margemCura = "2d+2 PV";
                    margemAtributos = "Até 50 pontos em Atributos";
                    multiplosAlvos = "Até 4 ou 5 alvos";
                    constituintes = "Até 15 constituintes ou elementos";
                    peso = "Até 1,5 ton";
                    familiaridade = "Lugar ou pessoa que o mago possa identificar com um nome único, ou que manuseou e estudou, ou que pode ver numa tevê ou holograma mágico";
                    distanciaInformacao = "Até 45 Km";
                    break;

                case 6:
                    distanciaMax = "100 m";
                    distanciaTemporalMax = "1 ano";
                    areaMax = "20 m";
                    duracaoMax = "2 semanas";
                    margemDano = "3d";
                    margemCura = "3d PV";
                    margemAtributos = "Até 60 pontos em Atributos";
                    multiplosAlvos = "Até 6 ou 7 alvos";
                    constituintes = "Até 20 constituintes ou elementos";
                    peso = "Até 2,5 ton";
                    familiaridade = "Um conhecido, ou algo que o mago segurou por alguns minutos na última semana";
                    distanciaInformacao = "Até 150 Km";
                    break;

                case 7:
                    distanciaMax = "200 m";
                    distanciaTemporalMax = "10 anos";
                    areaMax = "30 m";
                    duracaoMax = "1 mês";
                    margemDano = "4d-2";
                    margemCura = "3d+1 PV";
                    margemAtributos = "Até 70 pontos em Atributos";
                    multiplosAlvos = "Até 6 ou 7 alvos";
                    constituintes = "Até 25 constituintes ou elementos";
                    peso = "Até 7,5 ton";
                    familiaridade = "Um conhecido, ou algo que o mago segurou por alguns minutos na última semana";
                    distanciaInformacao = "Até 450 Km";
                    break;

                case 8:
                    distanciaMax = "500 m";
                    distanciaTemporalMax = "20 anos";
                    areaMax = "50 m";
                    duracaoMax = "3 meses";
                    margemDano = "4d";
                    margemCura = "3d+2 PV";
                    margemAtributos = "Até 80 pontos em Atributos";
                    multiplosAlvos = "Até 8 a 10 alvos";
                    constituintes = "Até 30 constituintes ou elementos";
                    peso = "Até 25 ton";
                    familiaridade = "Um conhecido, ou algo que o mago segurou por alguns minutos na última semana";
                    distanciaInformacao = "Até 1.500 Km";
                    break;

                case 9:
                    distanciaMax = "1 km";
                    distanciaTemporalMax = "100 anos";
                    areaMax = "70 m";
                    duracaoMax = "1 ano";
                    margemDano = "5d-2";
                    margemCura = "4d PV";
                    margemAtributos = "Até 90 pontos em Atributos";
                    multiplosAlvos = "Até 8 a 10 alvos";
                    constituintes = "Até 35 constituintes ou elementos";
                    peso = "Até 75 ton";
                    familiaridade = "Algo que se sabe estar no mesmo mundo que o mago";
                    distanciaInformacao = "Até 4.500 Km";
                    break;

                case 10:
                    distanciaMax = "2 km";
                    distanciaTemporalMax = "1.000 anos";
                    areaMax = "100 m";
                    duracaoMax = "2 anos";
                    margemDano = "5d";
                    margemCura = "4d+1 PV";
                    margemAtributos = "Até 100 pontos em Atributos";
                    multiplosAlvos = "Até 11 a 14 alvos";
                    constituintes = "Até 40 constituintes ou elementos";
                    peso = "Até 230 ton";
                    familiaridade = "Algo vagamente conhecido";
                    distanciaInformacao = "Qualquer lugar no planeta";
                    break;

                default:
                    return;
            }

            dgvCaotica.Rows.Add("Informação", distanciaInformacao, "Apenas para efeitos de Informação");
            dgvCaotica.Rows.Add("Distância máxima", distanciaMax, "Não usar com efeitos de Perto, Míssil e Bloqueio");
            dgvCaotica.Rows.Add("Distância temporal máxima", distanciaTemporalMax, "Efeitos de leitura temporal ou viagem no tempo");
            dgvCaotica.Rows.Add("Área máxima", areaMax, "Não usar em efeitos de alvo único");
            dgvCaotica.Rows.Add("Duração máxima", duracaoMax, "Não usar para efeitos instantâneos ou permanentes");
            dgvCaotica.Rows.Add("Dano", margemDano, "Apenas para efeitos que causem dano");
            dgvCaotica.Rows.Add("Cura", margemCura, "Apenas para efeito de cura");
            dgvCaotica.Rows.Add("Atributos", margemAtributos, "Efeitos que modifiquem atributos, vantagens e desvantagens");
            dgvCaotica.Rows.Add("Múltiplos alvos", multiplosAlvos, "Apenas para múltiplos alvos");
            dgvCaotica.Rows.Add("Constituintes ou elementos", constituintes, "Efeitos mais complexos ou sutis, que criem, transformem, controlem ou detectem matéria ou energia");
            dgvCaotica.Rows.Add("Peso", peso, "Efeitos telecinéticos, teleporte, transmutação de matéria, etc.");
            dgvCaotica.Rows.Add("Familiaridade", familiaridade, "Para efeitos cujo alvo esteja fora da linha de visão");
        }

        private void ConfigurarDgvCaotica()
        {
            dgvCaotica.AutoGenerateColumns = false;
            dgvCaotica.AllowUserToAddRows = false;
            dgvCaotica.AllowUserToDeleteRows = false;
            dgvCaotica.AllowUserToResizeRows = false;
            dgvCaotica.ReadOnly = true;
            dgvCaotica.RowHeadersVisible = false;
            dgvCaotica.MultiSelect = false;
            dgvCaotica.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvCaotica.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvCaotica.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            dgvCaotica.EnableHeadersVisualStyles = false;
            dgvCaotica.ColumnHeadersDefaultCellStyle.BackColor = Color.DarkSlateBlue;
            dgvCaotica.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;

            // Não use Fill para o DataGridView inteiro.
            dgvCaotica.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            var colunaParametro = new DataGridViewTextBoxColumn
            {
                Name = "colParametro",
                HeaderText = "Parâmetro",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 145,
                MinimumWidth = 145,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True
                }
            };

            var colunaValor = new DataGridViewTextBoxColumn
            {
                Name = "colValor",
                HeaderText = "Limite",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 35,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True
                }
            };

            var colunaObs = new DataGridViewTextBoxColumn
            {
                Name = "colObs",
                HeaderText = "Observações",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 65,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True
                }
            };

            dgvCaotica.Columns.Add(colunaParametro);
            dgvCaotica.Columns.Add(colunaValor);
            dgvCaotica.Columns.Add(colunaObs);
        }

        private void nudDistancia_ValueChanged(object sender, EventArgs e)
        {
            if (ckInfo.Checked == false)
            {
                int energia = Convert.ToInt16(Math.Floor(nudDistancia.Value / 2));

                if (nudDistancia.Value > 0)
                {
                    lblRedDistancia.Text = "-" + nudDistancia.Value + " na rolagem";
                    lblEnDistancia.Text = energia + " PF adicional";
                }
                else
                    lblRedDistancia.Text = "Sem modificadores";
            }
            else
            {
                int energia = Convert.ToInt16(Gurps.RedutorLongaDistanciaMagiasInformacao(nudDistancia.Value) * -1);

                if (nudDistancia.Value > 0)
                {
                    lblRedDistancia.Text = Gurps.RedutorLongaDistanciaMagiasInformacao(nudDistancia.Value) + " na rolagem";
                    lblEnDistancia.Text = energia + " PF adicional";
                }
                else
                    lblRedDistancia.Text = "Sem modificadores";
            }
        }

        private void ckInfo_CheckedChanged(object sender, EventArgs e)
        {
            if (ckInfo.Checked == true)
            {
                nudDistancia.Value =0;
                nudDistancia.Increment = 100;
                nudDistancia.Maximum = 1000001;
            }
            else
            {
                nudDistancia.Value = 0;
                nudDistancia.Increment = 1;
                nudDistancia.Maximum = 20;
            }
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rb = sender as RadioButton;
            if (rb == null || !rb.Text.Contains("[") || !rb.Text.Contains("]")) return;
            String mod = rb.Text.Split('[')[1].Replace(' ', ']').Replace('+', ']').Split(']')[0];

            lblRedGuidelines.Text = "-" + mod + " na rolagem";
            lblEnGuidelines.Text = mod + " PF adicional";
        }

        private void nudDias_ValueChanged(object sender, EventArgs e)
        {
            decimal mod = Gurps.RedutorLongaDistanciaMagiasInformacao(nudDias.Value);

            if (mod == 0)
            {
                lblRedTemporal.Text = "Sem modificadores";
                lblEnTemporal.Text = "Consumo padrão";
            }
            else
            {
                lblRedTemporal.Text = Convert.ToInt16(Gurps.RedutorLongaDistanciaMagiasInformacao(nudDias.Value)) + " na rolagem";
                lblEnTemporal.Text = Convert.ToInt16(Gurps.RedutorLongaDistanciaMagiasInformacao(nudDias.Value) * -1) + " PF adicional";
            }
        }

        private void nudDuracao_ValueChanged(object sender, EventArgs e)
        {
            lblRedDuracao.Text = "-" + (nudDuracao.Value / 2) + " na rolagem";
        }

        private void nudArea_ValueChanged(object sender, EventArgs e)
        {
            if (ckGrandeArea.Checked == false)
            {
                lblRedArea.Text = "-" + Math.Floor(nudArea.Value / 2) + " na rolagem";
                lblEnArea.Text = Math.Floor(nudArea.Value) + " PF adicional";
            }
            else
            {
                lblRedArea.Text = "-" + Math.Floor(nudArea.Value / 40) + " na rolagem";
                lblEnArea.Text = Math.Floor(nudArea.Value/20) + " PF adicional";
            }
        }

        private void ckGrandeArea_CheckedChanged(object sender, EventArgs e)
        {
            if (ckGrandeArea.Checked == true)
            {
                nudArea.Value = 0;
                nudArea.Increment = 100;
                nudArea.Maximum = 1000001;
            }
            else
            {
                nudArea.Value = 0;
                nudArea.Increment = 1;
                nudArea.Maximum = 20;
            }
        }

        private void cbxDadosDano_SelectedIndexChanged(object sender, EventArgs e)
        {
            int _redDano = 0;
            decimal _multEnergia = 0;
            String multTipo = "";

            try
            {
                int dados = Convert.ToInt16(cbxDadosDano.Text.Replace("d", ""));
                int redDados = (dados-1) * -3;

                if (cbxTipoDano.SelectedIndex == -1) cbxTipoDano.SelectedIndex = 0;

                multTipo = cbxTipoDano.Text.Split('[')[1].Split(']')[0];
                decimal multTipoDecimal = Convert.ToDecimal(multTipo.Replace("x", ""));

                _redDano = Convert.ToInt16(Math.Ceiling(multTipoDecimal * redDados));
                _multEnergia = multTipoDecimal * dados;
            }
            catch { }

            lblRedDano.Text = _redDano + " na rolagem";
            lblEnDano.Text = "Custo x" + _multEnergia;
        }

        private void cbxDadosCura_SelectedIndexChanged(object sender, EventArgs e)
        {
            int dados = Convert.ToInt16(cbxDadosCura.Text.Replace("d", ""));
            int redDados = (dados - 1) * -3;

            lblRedCura.Text = redDados + " na rolagem";
            lblEnCura.Text = "Custo x" + dados;
        }

        private void nudAtributo_ValueChanged(object sender, EventArgs e)
        {
            int redAtributo = 0;
            String multEnergiaAtributo = "";

            if (nudAtributo.Value > 10)
            {
                redAtributo = Convert.ToInt16(Math.Ceiling((nudAtributo.Value - 10) / 5));

                multEnergiaAtributo = Convert.ToString(nudAtributo.Value / 10);

                lblRedAtributo.Text = "-" + redAtributo + " na rolagem";
                lblEnAtributo.Text = "Consumo padrão " + "x" + multEnergiaAtributo;
            }
            else
            {
                lblRedAtributo.Text = "Sem modificadores";
                lblEnAtributo.Text = "Consumo padrão";
            }
        }

        private void cbxPeso_SelectedIndexChanged(object sender, EventArgs e)
        {
            int mod = cbxPeso.SelectedIndex;

            if (mod == 0)
            {
                lblRedPeso.Text = "Sem modificadores";
                lblEnPeso.Text = "Consumo padrão";
            }
            else
            {
                lblRedPeso.Text = "-" + mod + " na rolagem";
                lblEnPeso.Text = mod + " PF adicional";
            }
        }

        private void cbxAlvosMultiplos_SelectedIndexChanged(object sender, EventArgs e)
        {
            int mod = 0;

            if (cbxAlvosMultiplos.SelectedIndex < 15)
                mod = cbxAlvosMultiplos.SelectedIndex * 2;
            else if (cbxAlvosMultiplos.SelectedIndex == 15)
                mod = 32;
            else if (cbxAlvosMultiplos.SelectedIndex == 16)
                mod = 36;

            if (mod == 0)
            {
                lblRedAlvosMultiplos.Text = "Sem modificadores";
                lblEnAlvosMultiplos.Text = "Consumo padrão";
            }
            else
            {
                lblRedAlvosMultiplos.Text = "-" + mod + " na rolagem";
                lblEnAlvosMultiplos.Text = mod + " PF adicional";
            }
        }

        private void cbxConstituintes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int mod = 0;

            if (cbxConstituintes.SelectedIndex < 2)
                mod = cbxConstituintes.SelectedIndex;
            else
                mod = cbxConstituintes.SelectedIndex + 1;

            if (mod == 0)
            {
                lblRedConstituinte.Text = "Sem modificadores";
                lblEnConstituinte.Text = "Consumo padrão";
            }
            else
            {
                lblRedConstituinte.Text = "-" + mod + " na rolagem";
                lblEnConstituinte.Text = mod + " PF adicional";
            }

        }

        private void cbxTempoOperacao_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 1) Ler tempo base
            decimal tempoBase;
            if (!decimal.TryParse(lblTempo.Text, out tempoBase))
                tempoBase = 1; // fallback

            int mod = 0;
            string enTexto = "";
            string opTexto = "";
            decimal mult = 1m;

            // 2) Definir parâmetros conforme o índice
            int idx = cbxTempoOperacao.SelectedIndex;

            if (idx == 0) // 8x mais lento
            {
                mod = 1;
                enTexto = "-3 PF";
                opTexto = " x 8 = ";
                mult = 8m;
            }
            else if (idx == 1) // 4x
            {
                mod = 1;
                enTexto = "-2 PF";
                opTexto = " x 4 = ";
                mult = 4m;
            }
            else if (idx == 2) // 2x
            {
                mod = 1;
                enTexto = "-1 PF";
                opTexto = " x 2 = ";
                mult = 2m;
            }
            else if (idx == 3) // normal
            {
                mod = 0;
                enTexto = "Consumo normal";
                opTexto = "";
                mult = 1m;
            }
            else if (idx == 4) // 1/2 do tempo
            {
                mod = -3;
                enTexto = "x1,5";
                opTexto = " / 2 = ";
                mult = 0.5m;
            }
            else if (idx == 5) // 1/4 do tempo
            {
                mod = -6;
                enTexto = "x2";
                opTexto = " / 4 = ";
                mult = 0.25m;
            }
            else if (idx == 6) // 1/8 do tempo
            {
                mod = -9;
                enTexto = "x2,5";
                opTexto = " / 8 = ";
                mult = 0.125m;
            }

            // 3) Calcular tempo final
            decimal tempoFinal = Math.Ceiling(tempoBase * mult);

            // 4) Decidir se o "instantâneo" pode ser usado
            bool podeInstantaneo = (tempoFinal == 1);
            ckInstantaneo.Enabled = podeInstantaneo;

            // Se não pode, força desmarcar
            if (!podeInstantaneo && ckInstantaneo.Checked)
                ckInstantaneo.Checked = false;

            // 5) Se for instantâneo mesmo, aplicar o -2
            if (ckInstantaneo.Checked)
            {
                mod -= 2;
            }

            // 6) Atualizar labels
            lblRedTempoOperacao.Text = mod + " em todas as rolagens";
            lblEnTempoOperacao.Text = enTexto;
            lblPFTO.Text = "Gasto de Energia " + enTexto;
            lblRedTO.Text = "Modificador de " + mod + " na rolagem";

            // 7) Mostrar tempo de operação
            if (ckInstantaneo.Checked)
            {
                lblOperacao.Text = "Imediato";
            }
            else
            {
                if (opTexto.Length == 0)
                    lblOperacao.Text = tempoBase + " seg";
                else
                    lblOperacao.Text = tempoBase + opTexto + tempoFinal + " seg";
            }
        }

        private void rbTaumatology_CheckedChanged(object sender, EventArgs e)
        {
            lbxVerbos.ClearSelected();
            lbxNomes.ClearSelected();

            lbxVerbos.Items.Clear();
            lbxNomes.Items.Clear();

            if (rbTaumatology.Checked == false) // Amet-Su
            {
                lbxVerbos.Items.AddRange(new object[] {
                "Comunicar (c1, t0)",
                "Controlar (c1, t1)",
                "Criar (c2, t2)",
                "Curar (c2, t2)",
                "Destruir (c2, t1)",
                "Fortalecer (c3, t2)",
                "Mover (c0, t0)",
                "Perceber (c1, t0)",
                "Proteger (c3, t2)",
                "Transformar (c4, t3)"});

                this.lbxNomes.Items.AddRange(new object[] {
                "Água (c2, t2)",
                "Ar (c2, t2)",
                "Fogo (c2, t2)",
                "Terra (c2, t2)",
                "Alimento (c1, t3)",
                "Animal (c2, t3)",
                "Corpo (c3, t2)",
                "Espírito (c2, t3)",
                "Imagem (c2, t2)",
                "Luz (c2, t2)",
                "Magia (c2, t3)",
                "Mente (c3, t3)",
                "Metal (c2, t2)",
                "Movimento (c1, t1)",
                "Planta (c1, t3)",
                "Som (c1, t1)"
                });
            }
            else // Padrao GURPS
            {
                lbxVerbos.Items.AddRange(new object[] {
                "Comunicar (c1, t0)",
                "Controlar (c2, t1)",
                "Criar (c2, t2)",
                "Curar (c1, t2)",
                "Destruir (c1, t1)",
                "Fortalecer (c1, t1)",
                "Mover (c0, t0)",
                "Perceber (c2, t0)",
                "Proteger (c1, t1)",
                "Transformar (c3, t2)"});

                this.lbxNomes.Items.AddRange(new object[] {
                "Água (c2, t3)",
                "Ar (c3, t1)",
                "Fogo (c4, t1)",
                "Terra (c2, t3)",
                "Alimento (c1, t3)",
                "Animal (c2, t3)",
                "Corpo (c3, t2)",
                "Espírito (c2, t4)",
                "Imagem (c2, t2)",
                "Luz (c2, t1)",
                "Magia (c2, t4)",
                "Mente (c3, t2)",
                "Planta (c1, t5)",
                "Som (c2, t2)"
                });
            }
        }

        private void atualizaValoresNomesControlar(Boolean controlar)
        {
            lbxNomes.SelectedItems.Clear();
            lbxNomes.Items.Clear();

            if (controlar == true) // Valores duplicados
            {
                lbl2x.Visible = true;
                if (rbTaumatology.Checked == true) // Padrao GURPS
                {
                    this.lbxNomes.Items.AddRange(new object[] {
                    "Água (c4, t3)",
                    "Ar (c6, t1)",
                    "Fogo (c8, t1)",
                    "Terra (c4, t3)",
                    "Alimento (c2, t3)",
                    "Animal (c4, t3)",
                    "Corpo (c6, t2)",
                    "Espírito (c4, t4)",
                    "Imagem (c4, t2)",
                    "Luz (c4, t1)",
                    "Magia (c4, t4)",
                    "Mente (c6, t2)",
                    "Planta (c2, t5)",
                    "Som (c4, t2)"});
                }
                else // Amet-Su
                {
                    this.lbxNomes.Items.AddRange(new object[] {
                    "Água (c4, t2)",
                    "Ar (c4, t2)",
                    "Fogo (c4, t2)",
                    "Terra (c4, t2)",
                    "Alimento (c2, t3)",
                    "Animal (c4, t3)",
                    "Corpo (c6, t2)",
                    "Espírito (c4, t3)",
                    "Imagem (c4, t2)",
                    "Luz (c4, t2)",
                    "Magia (c4, t3)",
                    "Mente (c6, t3)",
                    "Metal (c4, t2)",
                    "Movimento (c2, t1)",
                    "Planta (c2, t3)",
                    "Som (c2, t1)"});
                }
            }
            else // Valores normais
            {
                lbl2x.Visible = false;

                if (rbTaumatology.Checked == true) // Padrao GURPS
                {
                    this.lbxNomes.Items.AddRange(new object[] {
                    "Água (c2, t3)",
                    "Ar (c3, t1)",
                    "Fogo (c4, t1)",
                    "Terra (c2, t3)",
                    "Alimento (c1, t3)",
                    "Animal (c2, t3)",
                    "Corpo (c3, t2)",
                    "Espírito (c2, t4)",
                    "Imagem (c2, t2)",
                    "Luz (c2, t1)",
                    "Magia (c2, t4)",
                    "Mente (c3, t2)",
                    "Planta (c1, t5)",
                    "Som (c2, t2)"});
                }
                else // Amet-Su
                {
                    this.lbxNomes.Items.AddRange(new object[] {
                    "Água (c2, t2)",
                    "Ar (c2, t2)",
                    "Fogo (c2, t2)",
                    "Terra (c2, t2)",
                    "Alimento (c1, t3)",
                    "Animal (c2, t3)",
                    "Corpo (c3, t2)",
                    "Espírito (c2, t3)",
                    "Imagem (c2, t2)",
                    "Luz (c2, t2)",
                    "Magia (c2, t3)",
                    "Mente (c3, t3)",
                    "Metal (c2, t2),",
                    "Movimento (c1, t1)",
                    "Planta (c1, t3)",
                    "Som (c1, t1)"});
                }
            }
        }

        private void atualizaSinonimos()
        {
            string sinonimos = "";

            foreach (String s in lbxVerbos.SelectedItems)
            {
                if (s.Contains("Comunicar")) { sinonimos = "Comunicar-se com, conectar-se a"; }
                else if (s.Contains("Comunicar")) { sinonimos = "Comunicar-se com, conectar-se a"; }
                else if (s.Contains("Controlar")) { sinonimos = "Controlar, dominar, manipular"; }
                else if (s.Contains("Criar")) { sinonimos = "Criar, produzir, gerar"; }
                else if (s.Contains("Curar")) { sinonimos = "Curar, vitalizar, sanar, unificar"; }
                else if (s.Contains("Mover")) { sinonimos = "Mover, deslocar, desviar, empurrar"; }
                else if (s.Contains("Proteger")) { sinonimos = "Proteger, evitar, disfarçar, nublar"; }
                else if (s.Contains("Perceber")) { sinonimos = "Sentir, perceber, descobrir, informar"; }
                else if (s.Contains("Fortalecer")) { sinonimos = "Fortalecer, engrossar, endurecer, aumentar"; }
                else if (s.Contains("Transformar")) { sinonimos = "Transformar, converter, alterar, mudar"; }
                else if (s.Contains("Destruir")) { sinonimos = "Destruir, enfraquecer, ferir, danificar, diminuir"; }
                else { sinonimos = "Oxente! Tem erro aqui..."; }

                sinonimos = sinonimos + Environment.NewLine;
            }

            foreach (String s in lbxNomes.SelectedItems)
            {
                if (s.Contains("Ar")) { sinonimos = sinonimos + "Ar, vento, raio, clima, vácuo"; }
                else if (s.Contains("Animal")) { sinonimos = sinonimos + "Vida animal, couro, pêlo, instinto"; }
                else if (s.Contains("Corpo")) { sinonimos = sinonimos + "Corpo, vitalidade, cura, dor, prazer"; }
                else if (s.Contains("Terra")) { sinonimos = sinonimos + "Terra, pedra, lama, barro, cristal, areia"; }
                else if (s.Contains("Fogo")) { sinonimos = sinonimos + "Fogo, incêndio, chama, calor"; }
                else if (s.Contains("Alimento")) { sinonimos = sinonimos + "Alimento, fome, saciedade, fadiga"; }
                else if (s.Contains("Imagem")) { sinonimos = sinonimos + "Imagem, ilusão, alucinação"; }
                else if (s.Contains("Luz")) { sinonimos = sinonimos + "Luz, escuridão, sombra, cegueira"; }
                else if (s.Contains("Magia")) { sinonimos = sinonimos + "Magia, feitiço, encanto, mana"; }
                else if (s.Contains("Mente")) { sinonimos = sinonimos + "Mente, pensamento, sonho"; }
                else if (s.Contains("Planta")) { sinonimos = sinonimos + "Vida vegetal, madeira, musgo, alga"; }
                else if (s.Contains("Som")) { sinonimos = sinonimos + "Som, palavra, música, grito, sussurro"; }
                else if (s.Contains("Espírito")) { sinonimos = sinonimos + "Espírito, demônio, elemental, golem"; }
                else if (s.Contains("Água")) { sinonimos = sinonimos + "Água, gelo, chuva, umidade, vapor"; }
                else if (s.Contains("Metal")) { sinonimos = sinonimos + "Ferro, prata, ouro, magnetismo, ferrugem"; }
                else if (s.Contains("Movimento")) { sinonimos = sinonimos + "Movimento, velocidade, inércia, empuxo"; }
                else { sinonimos = "Oxi! erro"; }

                sinonimos = sinonimos + Environment.NewLine;
            }

            tbxSinonimos.Text = sinonimos;
        }

        private void ckArremesso_CheckedChanged(object sender, EventArgs e)
        {
            if (lblCusto.Text != "0" || lblTempo.Text != "0")
            {
                lbxNomes.SelectedItems.Clear();
                lbxVerbos.SelectedItems.Clear();
            }
        }

        private void lblTempo_TextChanged(object sender, EventArgs e)
        {
            int tempo = Convert.ToInt16(lblTempo.Text);

            cbxTempoOperacao.Items.Clear();

            if (tempo >= 5)
            {
                cbxTempoOperacao.Items.AddRange(new object[] {
            "8x o Tempo de Operação",
            "4x o Tempo de Operação",
            "2x o Tempo de Operação",
            "Tempo de Operação padrão",
            "1/2 do Tempo de Operação (arr. para cima)",
            "1/4 do Tempo de Operação (arr. para cima)",
            "1/8 do Tempo de Operação (arr. para cima)"});
            }
            else if (tempo == 4 || tempo == 3)
            {
                cbxTempoOperacao.Items.AddRange(new object[] {
            "8x o Tempo de Operação",
            "4x o Tempo de Operação",
            "2x o Tempo de Operação",
            "Tempo de Operação padrão",
            "1/2 do Tempo de Operação (arr. para cima)",
            "1/4 do Tempo de Operação (arr. para cima)"});
            }
            else if (tempo == 2 || tempo == 1)
            {
                cbxTempoOperacao.Items.AddRange(new object[] {
            "8x o Tempo de Operação",
            "4x o Tempo de Operação",
            "2x o Tempo de Operação",
            "Tempo de Operação padrão",
            "1/2 do Tempo de Operação (arr. para cima)"});
            }

            if (cbxTempoOperacao.Items.Count > 0)
                cbxTempoOperacao.SelectedIndex = 3;
        }

        private void lbxNomes_SelectedIndexChanged(object sender, EventArgs e)
        {
            int toNome = 0, toVerbo = 0, energiaNome = 0, energiaVerbo = 0;

            if (((ListBox)sender).Name == "lbxVerbos")
            {
                try // Preciso disso, por causa da limpeza dos itens
                {
                    if (lbxVerbos.SelectedItem.ToString().Contains("Controlar")) // Controlar duplica o custo em energia dos substativos
                        atualizaValoresNomesControlar(true);
                    else
                        atualizaValoresNomesControlar(false);
                }
                catch { }
            }

            foreach (String s in lbxVerbos.SelectedItems)
            {
                string custos = s.Split('(', ')')[1];
                int energia = Convert.ToInt16(custos.Split('c', ',')[1]);
                int tempo = Convert.ToInt16(custos.Split('t', ')')[1]);

                energiaVerbo = energiaVerbo + energia;
                toVerbo = toVerbo + tempo;
            }

            foreach (String s in lbxNomes.SelectedItems)
            {
                string custos = s.Split('(', ')')[1];
                int energia = Convert.ToInt16(custos.Split('c', ',')[1]);
                int tempo = Convert.ToInt16(custos.Split('t', ')')[1]);

                energiaNome = energiaNome + energia;
                toNome = toNome + tempo;
            }

            atualizaSinonimos();

            if (lbxVerbos.SelectedItems.Count > 0)
            {
                try
                {
                    if (lbxVerbos.SelectedItem.ToString().Contains("Transformar") && lbxNomes.SelectedItems.Count == 1)
                    {
                        DialogResult dialogResult = MessageBox.Show("Deseja duplicar o Substantivo? (para transformar água em gelo, por exemplo?)", "Transformar", MessageBoxButtons.YesNo);
                        if (dialogResult == DialogResult.Yes)
                        {
                            string custos = lbxNomes.SelectedItem.ToString().Split('(', ')')[1];
                            int energia = Convert.ToInt16(custos.Split('c', ',')[1]);
                            int tempo = Convert.ToInt16(custos.Split('t', ')')[1]);

                            energiaNome = energiaNome + energia;
                            toNome = toNome + tempo;
                        }
                    }
                }
                catch { }
            }

            lblCusto.Text = (energiaNome + energiaVerbo).ToString();
            lblTempo.Text = (toVerbo + toNome).ToString();

            if (cbxTempoOperacao.Items.Count > 0) cbxTempoOperacao.SelectedIndex = 3;
        }

        // Todos os labels de rolagem
        private void lblRedCura_TextChanged(object sender, EventArgs e)
        {
            int mod = 0;
            int ennum = 0;
            String en = "";

            foreach (Control a in tabControl1.Controls)
            {
                foreach (Control b in a.Controls)
                {
                    foreach (Control c in b.Controls)
                    {
                        if (c is Label)
                        {
                            Label lbl = (Label)c;
                            if (lbl.Name.Contains("lblRed") && lbl.Text != "Sem modificadores")
                            {
                                //lbxNomes.Items.Add(lbl.Name + " = " + lbl.Text);
                                //lbxNomes.Items.Add(mod.ToString());
                                try
                                {
                                    mod = mod + Convert.ToInt16(lbl.Text.Split(' ')[0]);
                                }
                                catch { }

                            }
                            else if (lbl.Name.Contains("lblEn") && lbl.Text != "Consumo padrão")
                            {
                                if (lbl.Text.Contains("PF"))
                                {
                                    ennum = ennum + Convert.ToInt16(lbl.Text.Split(' ')[0]);
                                }
                                else if (lbl.Text.Contains("x"))
                                {
                                    en = en + " " + lbl.Text.Split('x')[1];
                                }
                            }
                        }
                    }
                }
            }

                // Tenta gerar o multiplicador integral, caso exista
            decimal valor = 0;
            if (en.Length > 0)
            {
                foreach (String v in en.Trim().Split(' '))
                {
                    valor = valor + Convert.ToDecimal(v);
                }
            }

            lblRolagem.Text = mod.ToString();

            if (!lblRolagem.Text.Contains("-") && lblRolagem.Text != "0") lblRolagem.Text = "+" + lblRolagem.Text;

            if (valor == 0)
            {
                lblGasto.Text = lblCusto.Text + " + " + ennum + " = " + (Convert.ToDecimal(lblCusto.Text) + ennum) + " PF";

                if (Math.Ceiling(Convert.ToDecimal(lblCusto.Text) + ennum) < Math.Ceiling(Convert.ToDecimal(lblCusto.Text) / 2))
                    lblGasto.Text = lblGasto.Text + " (max. " + Math.Ceiling(Convert.ToDecimal(lblCusto.Text) / 2) + " PF)";
            }
            else
            {
                lblGasto.Text = "(" + lblCusto.Text + " + " + ennum + ") x " + valor + " = " + Math.Ceiling((Convert.ToDecimal(lblCusto.Text) + ennum) * valor) + " PF";

                if (Math.Ceiling((Convert.ToDecimal(lblCusto.Text) + ennum) * valor) < Math.Ceiling(Convert.ToDecimal(lblCusto.Text) / 2))
                    lblGasto.Text = lblGasto.Text + " (mín. " + Math.Ceiling(Convert.ToDecimal(lblCusto.Text) / 2) + " PF)";
            }
        }

    }
}
