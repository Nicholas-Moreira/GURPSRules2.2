using System;
using System.Data;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;
using System.Globalization;

namespace GURPSRules
{
    public partial class FormAtaqueDistancia : Form
    {
        String arquivo = null;
        DataSet ds;
        NumberFormatInfo nfi = new NumberFormatInfo();

        object prec;
        object cdt;
        object mag;
        object rco;
        object tiros;

        public FormAtaqueDistancia()
        {
            InitializeComponent();

            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            arquivo = string.Format("{0}\\config\\base.json", Directory.GetCurrentDirectory());
            string json = (new System.Net.WebClient()).DownloadString(arquivo);
            ds = JsonConvert.DeserializeObject<DataSet>(json);

            cbxParteCorpo.SelectedIndex = 9;
            cbxPosicao.SelectedIndex = 0;
            cbxVisibilidade.SelectedIndex = 0;
            cbxDistracao.SelectedIndex = 0;
            cbxDisparoOportunidade.SelectedIndex = 0;
            cbxVeiculares.SelectedIndex = 0;

            GetData();

            CalculaModificador();

            pnFR.Visible = false;
        }

        private void GetData()
        {
            String db, sql;

            string pattern = "*";
            if (tbProcura.Text != "") pattern = tbProcura.Text;

            if (rbtnArmasMotoras.Checked == true)
            {
                db = "ArmasLAlcance";
                sql = "Nome LIKE '%" + pattern + "%'";
            }
            else
            {
                db = "ArmasFogoFeixe";
                sql = "Nome LIKE '%" + pattern + "%'";
            }

            try
            {
                DataRow[] resultado = ds.Tables[db].Select(sql);

                if (resultado.Length > 0)
                {
                    DataTable dataTableFiltrado = new DataTable();

                    if (db == "ArmasFogoFeixe")
                    {
                        dataTableFiltrado.Columns.Add("Nome", typeof(string));
                        dataTableFiltrado.Columns.Add("Prec", typeof(string));
                        dataTableFiltrado.Columns.Add("Distancia", typeof(string));
                        dataTableFiltrado.Columns.Add("CdT", typeof(string));
                        dataTableFiltrado.Columns.Add("Tiros", typeof(string));
                        dataTableFiltrado.Columns.Add("ST", typeof(string));
                        dataTableFiltrado.Columns.Add("Mag", typeof(string));
                        dataTableFiltrado.Columns.Add("RCO", typeof(string));

                        foreach (DataRow row in resultado)
                        {
                            dataTableFiltrado.Rows.Add(row["Nome"], row["Prec"], row["Alcance"], row["CdT"], row["Tiros"], row["STMin"], row["Mag"], row["RCO"]);
                        }
                    }
                    else
                    {
                        dataTableFiltrado.Columns.Add("Nome", typeof(string));
                        dataTableFiltrado.Columns.Add("Prec", typeof(string));
                        dataTableFiltrado.Columns.Add("Distancia", typeof(string));
                        dataTableFiltrado.Columns.Add("CdT", typeof(string));
                        dataTableFiltrado.Columns.Add("Tiros", typeof(string));
                        dataTableFiltrado.Columns.Add("ST", typeof(string));
                        dataTableFiltrado.Columns.Add("Mag", typeof(string));

                        foreach (DataRow row in resultado)
                        {
                            dataTableFiltrado.Rows.Add(row["Nome"], row["Prec"], row["Alcance"], row["CdT"], row["Tiros"], row["STMin"], row["Mag"]);
                        }
                    }

                    dgv.DataSource = dataTableFiltrado;
                    dgv.Rows[0].Selected = true;
                }

            }
            catch { }
        }

        private void tbProcura_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }

        private void nudST_ValueChanged(object sender, EventArgs e)
        {
            lblSTMin.Text = (nudST.Value * -1).ToString();
        }

        private void nudTamanho_ValueChanged(object sender, EventArgs e)
        {
            decimal modMT = Gurps.RedutorTamanho(nudTamanho.Value, false);

            if (modMT >= 0)
                lblRedutorMT.Text = "+" + modMT;
            else
                lblRedutorMT.Text = modMT.ToString();
        }

        private void nudChoque_ValueChanged(object sender, EventArgs e)
        {
            lblChoque.Text = (nudChoque.Value * -1).ToString();
        }

        private void dgv_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                int rowIndex = dgv.SelectedRows[0].Index;

                prec = dgv.Rows[rowIndex].Cells["Prec"].Value;
                cdt = dgv.Rows[rowIndex].Cells["CdT"].Value;
                mag = dgv.Rows[rowIndex].Cells["Mag"].Value;
                tiros = dgv.Rows[rowIndex].Cells["Tiros"].Value;
                rco = dgv.Rows[rowIndex].Cells["Rco"].Value;
                string _tiros = tiros.ToString().Split('(')[0].Split('+')[0];

                string magStr = (mag.ToString() ?? "").Trim();
                if (magStr == "-") mag = 0;

                string tirosStr = (tiros.ToString() ?? "").Trim();
                string tirosBase = tirosStr.Split('(')[0].Split('+')[0].Trim();
                string tirosNorm = tirosBase.ToUpperInvariant();
                if (tirosNorm.Contains("A") || tirosNorm == "-" || string.IsNullOrEmpty(tirosNorm))
                    tirosNorm = "1";

                if (rbtnArmasFogoFeixe.Checked == true)
                {
                    rco = dgv.Rows[rowIndex].Cells["RCO"].Value;
                }
                else
                {
                    rco = 0;
                }

                string cdtStrRaw = (cdt.ToString() ?? "").Trim();
                string cdtStr = cdtStrRaw.Replace('×', 'x').Replace('X', 'x');

                int shotsPerTurn = 1;         // disparos por turno (RoF base para regras de fogo rápido)
                int pelletsPerShot = 1;       // projéteis por disparo (escopeta, flechettes, etc.)
                string cdtDisplay = cdtStr;   // o que exibiremos ao usuário

                if (cdtStr.Contains("x"))
                {
                    var parts = cdtStr.Split('x');
                    if (parts.Length == 2 && 
                        int.TryParse(parts[0].Trim(), out int left) &&
                        int.TryParse(parts[1].Trim(), out int right) &&
                        left > 0 && right > 0)
                    {
                        shotsPerTurn = left;     // ex.: “2”
                        pelletsPerShot = right;    // ex.: “9”
                        cdtDisplay = $"{left}×{right}"; // manter apresentação agradável
                    }
                    else
                    {
                        // fallback seguro
                        shotsPerTurn = 1; pelletsPerShot = 1; cdtDisplay = "1";
                    }
                }
                else if (cdtStr == "-")
                {
                    shotsPerTurn = 1; pelletsPerShot = 1; cdtDisplay = "1";
                }
                else if (cdtStr.Contains("!"))
                {
                    // Ex.: “10!” → usar 10 como CdT (shots/turn), ignorar o “!”
                    string baseStr = cdtStr.Split('!')[0].Trim();
                    shotsPerTurn = int.TryParse(baseStr, out int s10) && s10 > 0 ? s10 : 1;
                    pelletsPerShot = 1;
                    cdtDisplay = shotsPerTurn.ToString();
                }
                else
                {
                    shotsPerTurn = int.TryParse(cdtStr, out int s) && s > 0 ? s : 1;
                    pelletsPerShot = 1;
                    cdtDisplay = shotsPerTurn.ToString();
                }

                // nudTiros controla quantos DISPAROS por turno serão tentados (não projéteis).
                nudTiros.Maximum = Math.Max(1, shotsPerTurn);

                // Itens que dependem de RoF para regras (NÃO usar produto shots*pellets):
                rbtnFogoRetencao.Enabled = shotsPerTurn > 4;
                lblFRHexes.Text = (shotsPerTurn < 10) ? "1 ou 2" : "2 ou mais";
                lblFRTiros.Text = cdtDisplay; // exibir “2×9”, “10”, etc.

                // Avançar e Atacar
                if (int.TryParse(mag.ToString(), out int magVal) && magVal < -2)
                    lblAvancarAtacar.Text = magVal.ToString();
                else
                    lblAvancarAtacar.Text = "-2";

                // Bônus por # de tiros (usa _tiros normalizado)
                if (!int.TryParse(tirosNorm, out int tirosInt)) tirosInt = 1;
                int bonus = Gurps.bonusTiros(tirosInt);
                if (bonus > 0) lblTiros.Text = "+" + bonus;
                else if (bonus == 0) lblTiros.Text = "0";
                else lblTiros.Text = bonus.ToString(); // CORREÇÃO: cobre negativos

                // NH máximo para Fogo de Retenção (mantendo sua lógica)
                if (!short.TryParse(lblTiros.Text, out short bonusFC)) bonusFC = 0;
                lblFRNHMaximo.Text = (bonusFC + 6).ToString();
                lblFRNHMaximo2.Text = (bonusFC + 8).ToString();

                // Prec: avalia expressão (ex.: “+3”, “2+1”, etc.)
                string precStr = (prec.ToString() ?? "0").Trim();
                int precVal = 0;
                try
                {
                    var table = new DataTable();
                    precVal = Convert.ToInt32(table.Compute(precStr, string.Empty));
                }
                catch { precVal = 0; }

                // Sistemas de mira: cap em 2×Prec
                int miraAdd = (int)nudSistemasMira.Value;
                int miraCap = precVal * 2;
                int miraEfetivo = Math.Min(precVal + miraAdd, miraCap);
                lblSistemasMira.Text = "+" + miraEfetivo;

                nudTiros_ValueChanged(null, null);

                CalculaModificador();
            }
        }

        private void rbtnArmasFogoFeixe_CheckedChanged(object sender, EventArgs e)
        {
            pn2Maos.Visible = false;
            if (rbtnArmasFogoFeixe.Checked)
                pn2Maos.Visible = true;
            tbProcura.Clear();
            GetData();
        }

        private void nudSistemasMira_ValueChanged(object sender, EventArgs e)
        {
            lblSistemasMira.Text = "+" + nudSistemasMira.Value;
            dgv_SelectionChanged(null, null);
        }

        private void nudTurnos_ValueChanged(object sender, EventArgs e)
        {
            if (nudTurnos.Value > 0 && rbtnADAvancarAtacar.Checked == true)
                rbtnADAvancarAtacar.Checked = false;

            DataTable table = new DataTable();
            Convert.ToInt32(table.Compute(prec.ToString(), String.Empty));

            if (nudTurnos.Value == 1)
                lblTurnos.Text = lblSistemasMira.Text;
            else if (nudTurnos.Value == 2)
                lblTurnos.Text = "+" + table.Compute(lblSistemasMira.Text + "+1", String.Empty).ToString();
            else if (nudTurnos.Value > 2)
                lblTurnos.Text = "+" + table.Compute(lblSistemasMira.Text + "+2", String.Empty).ToString();
            else
                lblTurnos.Text = "0";
        }

        private void ckInclinarMontaria_CheckedChanged(object sender, EventArgs e)
        {
            if ((sender as CheckBox).Checked && (sender as CheckBox).Name == "ckbxInclinarMontaria")
                MessageBox.Show("Os únicos alvos que um oponente pode mirar nesse caso são um pé, o rosto, os olhos, o crânio e uma mão. Se fracassar por 4 ou menos, atinge a montaria!");

            if ((sender as CheckBox).Checked && (sender as CheckBox).Name == "ckbxAtaqueSubito")
            {
                nudTurnos.Value = 0;
                cbxDisparoOportunidade.SelectedIndex = 0;
            }

            CalculaModificador();
        }
        private void nudVelocidade_ValueChanged(object sender, EventArgs e)
        {
            decimal velDistUser = 0;
            try
            {
                if (btnUnidade.Text == "m/s")
                    velDistUser = nudDistancia.Value + nudVelocidade.Value;
                else // Converter de km/h para m/s
                    velDistUser = nudDistancia.Value + (nudVelocidade.Value / 3.6M);
            }
            catch { }

            lblRedutorVelocDist.Text = Gurps.RedutorVelocidadeDistancia(velDistUser).ToString();
        }

        private void btnUnidade_Click(object sender, EventArgs e)
        {
            if (btnUnidade.Text == "m/s")
            {
                btnUnidade.Text = "km/h";
            }
            else
            {
                btnUnidade.Text = "m/s";
            }

            nudVelocidade_ValueChanged(null, null);
        }
        private void CalculaModificador()
        {
            int mod = 0;

            mod = mod + Convert.ToInt16(lblSTMin.Text);
            mod = mod + Convert.ToInt16(lblTiros.Text);
            if (ckbxArmaFirmada.Checked) mod = mod + 1;

            mod = mod + Gurps.PegaModCombobox(cbxParteCorpo);
            mod = mod + Gurps.PegaModCombobox(cbxPosicao);
            mod = mod + Gurps.PegaModCombobox(cbxVisibilidade);
            mod = mod + Gurps.PegaModCombobox(cbxDistracao);
            mod = mod + Gurps.PegaModCombobox(cbxDisparoOportunidade);
            mod = mod + Gurps.PegaModCombobox(cbxVeiculares);

            if (ckbxAgarrado.Checked) mod = mod - 4;
            if (ckbxPisoRuim.Checked) mod = mod - 2;
            if (ckbxEscudoGrande.Checked) mod = mod - 2;
            mod = mod + Convert.ToInt16(lblTurnos.Text); // lblSistemasMira já incluso aqui, não incluir!
            mod = mod + Convert.ToInt16(lblChoque.Text);
            mod = mod + Convert.ToInt16(lblRedutorVelocDist.Text);
            mod = mod + Convert.ToInt16(lblRedutorMT.Text);
            mod = mod + Convert.ToInt16(lblArmaDanificada.Text);
            mod = mod + Convert.ToInt16(lblAtribulacao.Text);

            if (rbtnADDeterminado.Checked) mod = mod + 1;
            if (rbtnADAvancarAtacar.Checked) mod = mod + Convert.ToInt16(lblAvancarAtacar.Text);
            if (ckbxAtaqueSubito.Checked) mod = mod - 2;

            if (ckAtingirAtravesPessoa.Checked) mod = mod - 4;
            if (ckDisparoCoberturaLeve.Checked) mod = mod - 2;
            if (ckExpostoParcialmente.Checked) mod = mod - 2;
            if (ckVirilha.Checked) mod = mod - 2;
            if (ckPernas.Checked) mod = mod - 2;

            Gurps.TrataLabel(mod, lblMod);
            Gurps.TrataLabel(mod-8, lblModSAMaoInabil);
            Gurps.TrataLabel(mod-4, lblModSAMaoHabil);
            Gurps.TrataLabel(mod-4, lblModCA);

        }

        private void rbtnSemAtaqueOportunidade_CheckedChanged(object sender, EventArgs e)
        {
            pnFR.Visible = rbtnFogoRetencao.Checked;

            if ((sender as RadioButton).Checked && (sender as RadioButton).Name == "rbtnADAvancarAtacar")
            {
                if (nudTurnos.Value > 0) nudTurnos.Value = 0;
            }
            else if ((sender as RadioButton).Checked && (sender as RadioButton).Name == "rbtnFogoRetencao")
            {
                cbxVisibilidade.SelectedIndex = 0;
                cbxParteCorpo.SelectedIndex = 9;
                //MessageBox.Show("Para usar o fogo de retenção, é preciso escolher uma área de dois hexes em algum ponto dentro da distância da arma e executar uma manobra Ataque Total (Fogo de Retenção), e então começar a atirar. Esta manobra leva um segundo completo, e o personagem não pode fazer mais nada no turno. Ele(a) também deve especificar quantos tiros está disparando, até um máximo igual à CdT da arma. Uma arma com CdT 10+ pode proteger mais de dois hexes, contanto que eles sejam adjacentes e que o personagem dispare pelo menos 5 tiros contra cada um. A CdT efetiva em cada zona é o número de tiros disparados contra ela, não o total dos disparos. Uma vez iniciado o fogo de retenção, o personagem deve atacar qualquer alvo — amigo ou inimigo — que entrar na área ou numa margem de um metro para cada lado de uma linha imaginária traçada entre o personagem e o centro da área. Exceto pelas penalidades de visibilidade, todos os modificadores de ataque se aplicam — incluindo o bônus de fogo contínuo devido à CdT efetiva e quaisquer bônus por ter apontado antes da supressão. O NH efetivo final da maioria das armas não pode ser maior que 6 + o bônus de fogo contínuo, ou 8 + o bônus de fogo contínuo no caso de armas montadas sobre veículos ou tripés. Se alguém for atingido, use a tabela de Ponto de Impacto Aleatório (pág. 400), pois não é possível visar um ponto específico com fogo de retenção.");
            }

            CalculaModificador();
        }

        private void cbxVisibilidade_TextChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void lblSistemasMira_TextChanged(object sender, EventArgs e)
        {
            CalculaModificador();
        }

        private void nudArmaDanificada_ValueChanged(object sender, EventArgs e)
        {
            lblArmaDanificada.Text = (nudArmaDanificada.Value * -1).ToString();
        }

        private void nudAtribulacao_ValueChanged(object sender, EventArgs e)
        {
            lblAtribulacao.Text = nudAtribulacao.Value.ToString();
        }

        private void rbtnFogoRetencao_EnabledChanged(object sender, EventArgs e)
        {
            if (rbtnFogoRetencao.Enabled == false)
                rbtnADComum.Checked = true;
        }

        private void tbProcura_TextChanged(object sender, EventArgs e)
        {
            GetData();
        }

        private void nudTiros_ValueChanged(object sender, EventArgs e)
        {
            int tirosDisparados = (int)nudTiros.Value;
            int margem = (int)nudMargem.Value;

            // --- RCL (rco) seguro ---
            int rcl;
            if (!int.TryParse(Convert.ToString(rco), out rcl) || rcl <= 0)
                rcl = 1; // fallback seguro (ideal: garantir rco válido na seleção da arma)

            // --- Parse do CdT global (ex.: "2x9", "2×9", "10!", "-", "3") ---
            int shotsPerTurn, pelletsPerShot;
            ParseCdtFromGlobal(out shotsPerTurn, out pelletsPerShot); // usa a variável global `cdt`

            // --- Cálculo principal ---
            int disparosAcertados;
            int projeteisPorDisparoAtingem;

            if (margem < 0 || tirosDisparados <= 0)
            {
                // Falha no ataque ou nenhum tiro disparado
                disparosAcertados = 0;
                projeteisPorDisparoAtingem = 0;
            }
            else
            {
                int adicionais = margem / rcl;                  // floor(margem / rcl)
                int porAtaque = 1 + Math.Max(0, adicionais);   // 1 + adicionais (sucesso garante 1)

                // Limitar ao número de tiros efetivamente disparados neste ataque
                disparosAcertados = Math.Min(porAtaque, tirosDisparados);

                // Para projéteis por disparo (escopetas/flechettes):
                // mesmo cálculo, mas limitado ao nº de projéteis por disparo
                int pellets = Math.Max(1, pelletsPerShot);
                projeteisPorDisparoAtingem = Math.Min(porAtaque, pellets);
            }

            bool cdtMultiplo = false;
            string cdtStr = Convert.ToString(cdt)?.Trim().Replace('×', 'x').Replace('X', 'x') ?? "";
            if (cdtStr.Contains("x"))
            {
                var parts = cdtStr.Split('x');
                int left, right;
                if (parts.Length == 2 &&
                    int.TryParse(parts[0].Trim(), out left) &&
                    int.TryParse(parts[1].Trim(), out right) &&
                    left > 0 && right > 1)
                {
                    cdtMultiplo = true; // É uma arma do tipo n×m
                }
            }

            // Montagem da mensagem
            string textoBase;
            if (disparosAcertados == 1)
                textoBase = $"Foi acertado {disparosAcertados} tiro no alvo";
            else
                textoBase = $"Foram acertados {disparosAcertados} tiros no alvo";

            string textoProjeteis = "";
            if (cdtMultiplo)
            {
                if (projeteisPorDisparoAtingem == 1)
                    textoProjeteis = $", com {projeteisPorDisparoAtingem} projétil por disparo";
                else
                    textoProjeteis = $", com {projeteisPorDisparoAtingem} projéteis por disparo";
            }

            // Atualiza label final
            lblResultado.Text = textoBase + textoProjeteis + ".";
        }

        /// <summary>
        /// Lê o CdT da variável global 'cdt' e retorna:
        /// shotsPerTurn = disparos por turno (RoF efetivo para regras);
        /// pelletsPerShot = projéteis por disparo (escopeta/flechettes), default = 1.
        /// Aceita: "2x9", "2×9", "10!", "-", "3".
        /// </summary>
        private void ParseCdtFromGlobal(out int shotsPerTurn, out int pelletsPerShot)
        {
            shotsPerTurn = 1;
            pelletsPerShot = 1;

            string cdtStrRaw = Convert.ToString(cdt) ?? "";
            string cdtStr = cdtStrRaw.Trim().Replace('×', 'x').Replace('X', 'x');

            if (string.IsNullOrWhiteSpace(cdtStr) || cdtStr == "-")
            {
                shotsPerTurn = 1;
                pelletsPerShot = 1;
                return;
            }

            if (cdtStr.Contains("x"))
            {
                var parts = cdtStr.Split('x');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0].Trim(), out int left) &&
                    int.TryParse(parts[1].Trim(), out int right) &&
                    left > 0 && right > 0)
                {
                    shotsPerTurn = left;   // ex.: 2 (disparos/turno)
                    pelletsPerShot = right;  // ex.: 9 (projéteis/disparo)
                    return;
                }
            }

            if (cdtStr.Contains("!"))
            {
                string baseStr = cdtStr.Split('!')[0].Trim();
                if (int.TryParse(baseStr, out int s10) && s10 > 0)
                {
                    shotsPerTurn = s10;
                    pelletsPerShot = 1;
                    return;
                }
            }

            if (int.TryParse(cdtStr, out int s) && s > 0)
            {
                shotsPerTurn = s;
                pelletsPerShot = 1;
            }
        }
    }
}
