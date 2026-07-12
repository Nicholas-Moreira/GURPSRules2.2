using System;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;

namespace GURPSRules
{
    public partial class FormMundos : Form
    {
        string sql = "";
        string ordenador = "Quantum";
        string arquivo;

        DataSet ds;
        DataTable dt;

        public FormMundos()
        {
            InitializeComponent();

            dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            arquivo = string.Format("{0}\\config\\worlds.json", Directory.GetCurrentDirectory());

            if (File.Exists(arquivo))
            {
                string json = (new System.Net.WebClient()).DownloadString(arquivo);
                ds = JsonConvert.DeserializeObject<DataSet>(json);
                ds.Tables[0].Columns["Obs"].SetOrdinal(8); // No deserialize, o campo Obs vai parar na 5a posição
                GetData("");
            }
            else
            {
                MessageBox.Show("ERRO! Não encontrei o arquivo " + arquivo + " no diretório raiz da aplicação!");
            }
        }

        private void GetData(string selectCommand)
        {
            try
            {
                DataRow[] resultado = ds.Tables[0].Select(selectCommand);
                dgv.DataSource = resultado.CopyToDataTable();
                dgv.Columns[0].Visible = false;
                dgv.Sort(dgv.Columns[ordenador], ListSortDirection.Ascending);
                lbl.Text = dgv.Rows.Count + " mundo(s)";

                dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
                dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                dgv.Columns[1].Width = 60;
                dgv.Columns[2].Width = 100;
                dgv.Columns[3].Width = 100;
                dgv.Columns[4].Width = 100;
                dgv.Columns[5].Width = 550;
                dgv.Columns[6].Width = 100;
                dgv.Columns[7].Width = 550;
                dgv.Columns[8].Width = 60;
                dgv.Columns[9].Width = 40;
                dgv.Columns[10].Width = 70;

                float varFontSize = Single.Parse("7");

                dgv.Columns[4].DefaultCellStyle.Font = new Font("MS Sans Serif", varFontSize, FontStyle.Regular);
                dgv.Columns[5].DefaultCellStyle.Font = new Font("MS Sans Serif", varFontSize, FontStyle.Regular);
                dgv.Columns[6].DefaultCellStyle.Font = new Font("MS Sans Serif", varFontSize, FontStyle.Regular);
                dgv.Columns[7].DefaultCellStyle.Font = new Font("MS Sans Serif", varFontSize, FontStyle.Regular);
                dgv.Columns[10].DefaultCellStyle.Font = new Font("MS Sans Serif", varFontSize, FontStyle.Regular);

                dgv.ClearSelection();

            }
            catch (Exception ex)
            {
                MessageBox.Show("Não consigo obter os dados!\n\n" + ex);
            }

        }

        private void rbCentrum_CheckedChanged(object sender, EventArgs e)
        {
            lbl.Text = "Pesquisando... Por favor, aguarde.";
            Application.DoEvents();

            sql = "Quantum = '6' OR Quantum = '7' OR Quantum = '8' OR Quantum = '9' OR Quantum = '10'";

            if (File.Exists(arquivo))
            {
                GetData(sql);
            }
        }

        private void rbTodos_CheckedChanged(object sender, EventArgs e)
        {
            lbl.Text = "Pesquisando... Por favor, aguarde.";
            Application.DoEvents();

            sql = "";

            if (File.Exists(arquivo))
            {
                GetData(sql);
            }
        }

        private void rbLinhaBase_CheckedChanged(object sender, EventArgs e)
        {
            lbl.Text = "Pesquisando... Por favor, aguarde.";
            Application.DoEvents();

            sql = "Quantum = '5' OR Quantum = '4' OR Quantum = '3' OR Quantum = '6' OR Quantum = '7'";

            if (File.Exists(arquivo))
            {
                GetData(sql);
            }
        }

        private void tbProcura_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                lbl.Text = "Pesquisando... Por favor, aguarde.";
                Application.DoEvents();

                rbCentrum.Checked = false;
                rbLinhaBase.Checked = false;
                rbTodos.Checked = false; 

                sql = "Nome LIKE '%" + tbProcura.Text.ToUpper() + "%' OR IC = '" + tbProcura.Text.ToUpper() + "' OR NT LIKE '%" + tbProcura.Text.ToUpper() + "%'";
                GetData(sql);
            }
        }

        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if ((e.ColumnIndex == this.dgv.Columns["CZ"].Index) && e.Value != null)
            {
                DataGridViewCell cell = this.dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (e.Value.ToString().Contains("Orange"))
                {
                    cell.ToolTipText = "Classe Z (Fechado): Mundos que representam um perigo para a Linha-Mãe ou para O Segredo.\nEsta classe inclui a maioria dos 'paralelos infernais' (p. 128), linhas mundiais com NT muito alto, os paralelos do Reich (p. 143)\ne mundos com alienígenas, magia ou psiônicos despertos.\nNenhum mundo da classe Z tem RA acima de 4.";
                }
                else if (e.Value.ToString().Contains("Indigo"))
                {
                    cell.ToolTipText = "Classe R (Pesquisa): Reservada para estudos especiais, mas não imediatamente ameaçadores.\nEstes paralelos geralmente têm leis físicas estranhas ou culturas variantes, dinossauros ou outras ecologias exóticas ou populações\nhumanas anteriores à Idade do Bronze.";
                }
                else if (e.Value.ToString().Contains("Red"))
                {
                    cell.ToolTipText = "Classe R (Pesquisa): Reservada para estudos especiais, mas não imediatamente ameaçadores.\nEstes paralelos geralmente têm leis físicas estranhas ou culturas variantes, dinossauros ou outras ecologias exóticas ou populações\nhumanas anteriores à Idade do Bronze.";
                }
                else if (e.Value.ToString().Contains("Green"))
                {
                    cell.ToolTipText = "Classe R (Pesquisa): Reservada para estudos especiais, mas não imediatamente ameaçadores.\nEstes paralelos geralmente têm leis físicas estranhas ou culturas variantes, dinossauros ou outras ecologias exóticas ou populações\nhumanas anteriores à Idade do Bronze.";
                }
                else if (e.Value.ToString().Contains("Purple"))
                {
                    cell.ToolTipText = "Classe R (Pesquisa): Reservada para estudos especiais, mas não imediatamente ameaçadores.\nEstes paralelos geralmente têm leis físicas estranhas ou culturas variantes, dinossauros ou outras ecologias exóticas ou populações\nhumanas anteriores à Idade do Bronze.";
                }
                else if (e.Value.ToString().Contains(""))
                {
                    cell.ToolTipText = "Classe R (Pesquisa): Reservada para estudos especiais, mas não imediatamente ameaçadores.\nEstes paralelos geralmente têm leis físicas estranhas ou culturas variantes, dinossauros ou outras ecologias exóticas ou populações\nhumanas anteriores à Idade do Bronze.";
                }
            }

            if ((e.ColumnIndex == this.dgv.Columns["IC"].Index) && e.Value != null)
            {
                DataGridViewCell cell = this.dgv.Rows[e.RowIndex].Cells[e.ColumnIndex];
                if (e.Value.ToString().Contains("Z"))
                {
                    cell.ToolTipText = "Classe Z (Fechado): Mundos que representam um perigo para a Linha-Mãe ou para O Segredo.\nEsta classe inclui a maioria dos 'paralelos infernais' (p. 128), linhas mundiais com NT muito alto, os paralelos do Reich (p. 143)\ne mundos com alienígenas, magia ou psiônicos despertos.\nNenhum mundo da classe Z tem RA acima de 4.";
                }
                else if (e.Value.ToString().Contains("R"))
                {
                    cell.ToolTipText = "Classe R (Pesquisa): Reservada para estudos especiais, mas não imediatamente ameaçadores.\nEstes paralelos geralmente têm leis físicas estranhas ou culturas variantes, dinossauros ou outras ecologias exóticas ou populações\nhumanas anteriores à Idade do Bronze.";
                }
                else if (e.Value.ToString().Contains("P"))
                {
                    cell.ToolTipText = "Classe P (Protetorado): Geralmente aplicado a paralelos com populações nativas 'autócronas'\n(pessoas nativas de uma linha do tempo, diferentemente de colonos e seus descendentes).\nMuitos mundos de classe P de baixa tecnologia têm vagas limitadas e licenciadas\npara comércio ou turismo.";
                }
                else if (e.Value.ToString().Contains("O"))
                {
                    cell.ToolTipText = "Classe O (Aberta): Linhas mundiais declaradas seguras de entrar e disponíveis para comércio, colonização ou outra atividade.";
                }

                if (e.Value.ToString().Contains("1"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA1: Acesso apenas pelo pessoal da Infinity, em situações específicas.";
                }
                else if (e.Value.ToString().Contains("2"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA2: Acesso apenas pelo pessoal da Petrulha Infinity.";
                }
                else if (e.Value.ToString().Contains("3"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA3: Acesso apenas pelo pessoal da Infinity.";
                }
                else if (e.Value.ToString().Contains("4"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA4: Acesso apenas a pesquisadores licenciados.";
                }
                else if (e.Value.ToString().Contains("5"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA5: Acesso apenas a equipes de pesquisa de grandes corporações e universidades.";
                }
                else if (e.Value.ToString().Contains("6"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA6: Permitido comércio regulamentado, em poucas unidades.";
                }
                else if (e.Value.ToString().Contains("7"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA7: Permitido comércio regulamentado.";
                }
                else if (e.Value.ToString().Contains("8"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA6: Permitido comércio sem regulamentação e em qualquer quantidade.";
                }
                else if (e.Value.ToString().Contains("9"))
                {
                    cell.ToolTipText = cell.ToolTipText + "\n\nRA9: Permitido turismo guiado.";
                }
            }
        }

        private void rbInfiniteWorlds_CheckedChanged(object sender, EventArgs e)
        {
            lbl.Text = "Pesquisando... Por favor, aguarde.";
            Application.DoEvents();

            sql = "Obs LIKE '%IW%'";

            if (File.Exists(arquivo))
            {
                GetData(sql);
            }
        }

        private void rbPyramid_CheckedChanged(object sender, EventArgs e)
        {
            lbl.Text = "Pesquisando... Por favor, aguarde.";
            Application.DoEvents();

            sql = "Obs LIKE '%PYR%'";

            if (File.Exists(arquivo))
            {
                GetData(sql);
            }
        }
    }
}
