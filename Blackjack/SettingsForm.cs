using System;
using System.Drawing;
using System.Windows.Forms;

namespace Blackjack
{
    public class SettingsForm : Form
    {
        public bool IsMusicEnabled { get; private set; }
        public int StartingHealth { get; private set; }
        public bool IsJokerDialogueEnabled { get; private set; }

        private CheckBox chkMusic = null!;
        private ComboBox cmbStartingHealth = null!;
        private CheckBox chkJokerDialogue = null!;
        private Button btnSave = null!;
        private Button btnCancel = null!;
        private bool isInActiveHand;

        public SettingsForm(bool musicEnabled, int currentHealth, bool jokerEnabled, bool inActiveHand)
        {
            IsMusicEnabled = musicEnabled;
            StartingHealth = currentHealth;
            IsJokerDialogueEnabled = jokerEnabled;
            isInActiveHand = inActiveHand;

            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Text = "Settings";
            this.Size = new Size(400, 300);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(34, 139, 34); // Dark green

            Label lblTitle = new Label();
            lblTitle.Text = "Game Settings";
            lblTitle.Location = new Point(20, 20);
            lblTitle.Size = new Size(350, 30);
            lblTitle.Font = new Font("Terminal", 16, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            this.Controls.Add(lblTitle);

            // Music Toggle
            chkMusic = new CheckBox();
            chkMusic.Text = "🔊 Enable Background Music";
            chkMusic.Location = new Point(30, 70);
            chkMusic.Size = new Size(300, 25);
            chkMusic.Font = new Font("Terminal", 11, FontStyle.Bold);
            chkMusic.ForeColor = Color.White;
            chkMusic.Checked = IsMusicEnabled;
            this.Controls.Add(chkMusic);

            // Starting Health
            Label lblHealth = new Label();
            lblHealth.Text = "Starting Health Points:";
            lblHealth.Location = new Point(30, 110);
            lblHealth.Size = new Size(250, 25);
            lblHealth.Font = new Font("Terminal", 11, FontStyle.Bold);
            lblHealth.ForeColor = Color.White;
            this.Controls.Add(lblHealth);

            cmbStartingHealth = new ComboBox();
            cmbStartingHealth.Location = new Point(30, 140);
            cmbStartingHealth.Size = new Size(150, 25);
            cmbStartingHealth.Font = new Font("Terminal", 10);
            cmbStartingHealth.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStartingHealth.Items.AddRange(new object[] { 500, 1000, 1500, 2000 });
            cmbStartingHealth.SelectedItem = StartingHealth;
            cmbStartingHealth.Enabled = !isInActiveHand;
            this.Controls.Add(cmbStartingHealth);

            // Add note if disabled
            if (isInActiveHand)
            {
                Label lblNote = new Label();
                lblNote.Text = "(Finish current hand to change)";
                lblNote.Location = new Point(190, 143);
                lblNote.Size = new Size(180, 20);
                lblNote.Font = new Font("Terminal", 7, FontStyle.Italic);
                lblNote.ForeColor = Color.Yellow;
                this.Controls.Add(lblNote);
            }

            // Joker Dialogue Toggle
            chkJokerDialogue = new CheckBox();
            chkJokerDialogue.Text = "😈 Enable Joker Dialogue";
            chkJokerDialogue.Location = new Point(30, 180);
            chkJokerDialogue.Size = new Size(300, 25);
            chkJokerDialogue.Font = new Font("Terminal", 11, FontStyle.Bold);
            chkJokerDialogue.ForeColor = Color.White;
            chkJokerDialogue.Checked = IsJokerDialogueEnabled;
            this.Controls.Add(chkJokerDialogue);

            // Save Button
            btnSave = new Button();
            btnSave.Text = "Save";
            btnSave.Location = new Point(60, 220);
            btnSave.Size = new Size(120, 35);
            btnSave.Font = new Font("Terminal", 11, FontStyle.Bold);
            btnSave.DialogResult = DialogResult.OK;
            btnSave.Click += BtnSave_Click;
            this.Controls.Add(btnSave);

            // Cancel Button
            btnCancel = new Button();
            btnCancel.Text = "Cancel";
            btnCancel.Location = new Point(200, 220);
            btnCancel.Size = new Size(120, 35);
            btnCancel.Font = new Font("Terminal", 11, FontStyle.Bold);
            btnCancel.DialogResult = DialogResult.Cancel;
            this.Controls.Add(btnCancel);

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            IsMusicEnabled = chkMusic.Checked;
            StartingHealth = cmbStartingHealth.SelectedItem != null ? (int)cmbStartingHealth.SelectedItem : 1000;
            IsJokerDialogueEnabled = chkJokerDialogue.Checked;
        }
    }
}
