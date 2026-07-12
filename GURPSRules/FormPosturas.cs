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
    public partial class FormPosturas : Form
    {
        public FormPosturas()
        {
            InitializeComponent();
            cbTipo.SelectedIndex = 0;
        }

        private void cbTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable dt = new DataTable();
            dt.Columns.Add();
            dt.Columns.Add();

            if (cbTipo.SelectedIndex == 0) // De pé
            {
                dt.Rows.Add("Modificador de Ataque", "0");
                dt.Rows.Add("Alvos", "+1 para atingir Pescoço, Face, Olho ou Crânio de um alvo sentado ou ajoelhado, ou para chutar a Perna ou o Pé de um homem de pé.");
                dt.Rows.Add("Ataques Proibidos", "Nenhum");
                dt.Rows.Add("Ataques Modificados", "Ataques de alcance C contra inimigos que estão deitados ocorrem com -2. Elbow Strike and Knee Strike can’t reach those lying down (but Elbow Drop and Knee Drop can). Head Butt can’t reach those lying down either, and has -2 to hit even against kneeling, sitting, or crawling foes. Using Scissors Hold or the grappling techniques in Using Your Legs (MA79) forces the attacker to fall down.");
                dt.Rows.Add("Modificador de Defesa", "0");
                dt.Rows.Add("Modificador para Alvo", "0");
                dt.Rows.Add("Movimentação", "Normal; pode disparar.");
            }
            else if (cbTipo.SelectedIndex == 1) // Ajoelhado
            {
                dt.Rows.Add("Modificador de Ataque", "-2");
                dt.Rows.Add("Alvos", "+1 para atingir Pernas, Pés ou virilha de um alvo de pé; -1 adicional para atingir Pescoço, Rosto, Olho ou Crânio.");
                dt.Rows.Add("Ataques Proibidos", "All kicks, Backbreaker, Knee Drop, Knee Strike, Piledriver, Scissors Hold, and any Sweep using a leg.");
                dt.Rows.Add("Ataques Modificados", "Elbow Drop is at -1 damage and can only target a foe crawling or lying down. Head Butt is at -2 to hit a foe who is crawling or lying down – and against a standing opponent can only target the legs or groin. Techniques from Using Your Legs (MA79) can only target the legs of a standing man.");
                dt.Rows.Add("Modificador de Defesa", "-2");
                dt.Rows.Add("Modificador para Alvo", "-2");
                dt.Rows.Add("Movimentação", "1/3 (+2 por hexágono)");
            }
            else if (cbTipo.SelectedIndex == 2) // Agachado
            {
                dt.Rows.Add("Modificador de Ataque", "-2");
                dt.Rows.Add("Alvos", "+1 para atingir Pernas, Pés ou virilha de um alvo de pé; -1 adicional para atingir Pescoço, Rosto, Olho ou Crânio.");
                dt.Rows.Add("Ataques Proibidos", "All kicks, Backbreaker, Knee Drop, Knee Strike, Piledriver, Scissors Hold, and any Sweep using a leg.");
                dt.Rows.Add("Ataques Modificados", "Elbow Drop is at -1 damage and can only target a foe crawling or lying down. Head Butt is at -2 to hit a foe who is crawling or lying down – and against a standing opponent can only target the legs or groin. Techniques from Using Your Legs (MA79) can only target the legs of a standing man.");
                dt.Rows.Add("Modificador de Defesa", "0");
                dt.Rows.Add("Modificador para Alvo", "-2");
                dt.Rows.Add("Movimentação", "2/3 (+1/2 por hexágono)");
            }
            else if (cbTipo.SelectedIndex == 3) // Rastejando
            {
                dt.Rows.Add("Modificador de Ataque", "-4 (Alcance \"C\")");
                dt.Rows.Add("Alvos", "+2 para atingir os Pés ou Pernas de um alvo de pé; -2 adicionais para atingir Pescoço, Rosto, Olho ou Crânio.");
                dt.Rows.Add("Ataques Proibidos", "Backbreaker, Elbow Drop, Knee Drop, Piledriver, Scissors Hold, Two-Handed Punch, any Sweep using a leg, all kicks except Back Kick, and weapon strikes at reach 1+");
                dt.Rows.Add("Ataques Modificados", "Elbow Strike has an extra -1 to hit, and cannot reach the neck, face, eye, or skull of a standing man. Against a standing foe, Head Butt can only attack the groin, legs, or feet. Knee Strike can only target an opponent who is lying down, the legs or feet of a sitting man, or the feet of a standing man. Techniques from Using Your Legs (MA79) can only target the legs of a standing man.");
                dt.Rows.Add("Modificador de Defesa", "-3");
                dt.Rows.Add("Modificador para Alvo", "-2");
                dt.Rows.Add("Movimentação", "1/3 (+2 por hexágono)");
            }
            else if (cbTipo.SelectedIndex == 4) // Sentado
            {
                dt.Rows.Add("Modificador de Ataque", "-2");
                dt.Rows.Add("Alvos", "+1 para atingir Pernas, Pés ou virilha de um alvo de pé; -1 adicional para atingir Pescoço, Rosto, Olho ou Crânio.");
                dt.Rows.Add("Ataques Proibidos", "Aerial kicks (Drop Kick, Flying Jump Kick, Jump Kick, Pole-Vault Kick, etc.), Back Kick, Backbreaker, Knee Drop, Piledriver, and any kind of slam.");
                dt.Rows.Add("Ataques Modificados", "Os mesmos que quando ajoelhado. In addition, Elbow Strike cannot hit the neck, face, eye, or skull of a standing man. Knee Strike, any Sweep using a leg, and all permitted kicks have an extra -1 to attack and damage. Downward kicks (Axe Kick, Stamp Kick, etc.) can only hit opponents who are crawling or lying down, or the feet of a standing foe, and do -1 damage.");
                dt.Rows.Add("Modificador de Defesa", "-2");
                dt.Rows.Add("Modificador para Alvo", "-2");
                dt.Rows.Add("Movimentação", "Nenhuma");
            }
            else if (cbTipo.SelectedIndex == 5) // Deitado de frente
            {
                dt.Rows.Add("Modificador de Ataque", "-4");
                dt.Rows.Add("Alvos", "+2 para atingir os Pés ou Pernas de um alvo de pé; -2 adicionais para atingir Pescoço, Rosto, Olho ou Crânio.");
                dt.Rows.Add("Ataques Proibidos", "Aerial kicks (as for Sitting), Back Kick, Backbreaker, Elbow Drop, Knee Drop, and Piledriver.");
                dt.Rows.Add("Ataques Modificados", "Elbow Strike and Head Butt cannot reach any part of a standing man but his feet or legs, and cannot attack the neck, face, eye, or skull of anyone who isn’t crawling or lying down. Stability removes -2 from the penalty for permitted kicks and Sweeps with legs, but lack of leverage gives -1 damage. Knee Strike, punches, and close-combat weapon attacks (reach C) cannot reach above the groin of a standing man.");
                dt.Rows.Add("Modificador de Defesa", "-3");
                dt.Rows.Add("Modificador para Alvo", "-2");
                dt.Rows.Add("Movimentação", "1m/seg");
            }
            else if (cbTipo.SelectedIndex == 6) // Deitado de bruços
            {
                dt.Rows.Add("Modificador de Ataque", "-4");
                dt.Rows.Add("Alvos", "+2 para atingir os Pés ou Pernas de um alvo de pé; -2 adicionais para atingir Pescoço, Rosto, Olho ou Crânio.");
                dt.Rows.Add("Ataques Proibidos", "Backbreaker, Elbow Drop, Knee Drop, Piledriver, and all kicks except Back Kick.");
                dt.Rows.Add("Ataques Modificados", "Elbow Strike, Head Butt, and Knee Strike cannot reach any part of a standing man but his feet, and cannot attack the neck, face, eye, or skull of any one who isn’t crawling or lying down. Punches and close-combat weapons cannot target anything above the groin on a standing man. Techniques from Using Your Legs (MA79) can only target the legs of a standing man.");
                dt.Rows.Add("Modificador de Defesa", "-3");
                dt.Rows.Add("Modificador para Alvo", "-2");
                dt.Rows.Add("Movimentação", "1m/seg");
            }

            dgv.DataSource = dt;
            dgv.Columns[0].Width = 150;
            dgv.Columns[1].Width = 400;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgv.Columns[0].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.Columns[1].DefaultCellStyle.WrapMode = DataGridViewTriState.True;

            int dgv_width = dgv.Columns.GetColumnsWidth(DataGridViewElementStates.Visible);
            int dgv_height = dgv.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
            this.Width = dgv_width + 10;
            this.Height = dgv_height + 200;
            dgv.ClearSelection();
        }

        private void FormPosturas_Shown(object sender, EventArgs e)
        {
            dgv.ClearSelection();
        }

        private void dgv_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            if (Convert.ToInt16(e.RowIndex) % 2 == 0)
            {
                dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            }
        }
    }
}
