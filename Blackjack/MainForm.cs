using Blackjack.Models;

namespace Blackjack
{
    public partial class MainForm : Form
    {        
        private Game game;

        // UI Controls
        private System.Media.SoundPlayer? backgroundMusic;
        private Label lblBalance = null!;
        private Label lblBet = null!;
        private Label lblPlayerCards = null!;
        private Label lblPlayerTotal = null!;
        private Label lblDealerCards = null!;
        private Label lblDealerTotal = null!;
        private Button btnDeal = null!;
        private Button btnHit = null!;
        private Button btnStand = null!;
        private TextBox txtBetAmount = null!;
        private Button btnPlaceBet = null!;
        private PictureBox picPokerChip = null!;
        private PictureBox picDeck = null!;
        private PictureBox picJoker = null!;
        private Button btnSettings = null!;
        
        // Settings
        private bool isMusicEnabled = true;
        private int startingHealth = 1000;
        private bool isJokerDialogueEnabled = true;
        private bool isInActiveHand = false;

        public MainForm()
        {
            game = new Game(startingHealth);
            
            InitializeComponent();

            // Set up form properties
            this.Text = "Blackjack Game";
            this.Size = new Size(1200, 800);
            this.MinimumSize = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            
            // Set background image
            this.BackgroundImage = Image.FromFile("background.png");
            this.BackgroundImageLayout = ImageLayout.None;

            backgroundMusic = new System.Media.SoundPlayer("Blackjack_Game_music_1.wav");
            backgroundMusic.PlayLooping();

            // Enable keyboard navigation
            this.KeyPreview = true;
            this.KeyDown += MainForm_KeyDown;
            
            // Set initial focus to Place Bet button
            this.ActiveControl = btnPlaceBet;
        }

        private void InitializeComponent()
        {
            lblBalance = new Label();
            lblBalance.Text = $"Health: {game.GetHealth()} HP";
            lblBalance.Location = new Point(20, 20);
            lblBalance.Size = new Size(250, 30);
            lblBalance.Font = new Font("Terminal", 14, FontStyle.Bold);
            this.Controls.Add(lblBalance);

            lblBet = new Label();
            lblBet.Text = $"Current Bet: {game.GetCurrentBet()} HP";
            lblBet.Location = new Point(20, 60);
            lblBet.Size = new Size(250, 30);
            lblBet.Font = new Font("Terminal", 14, FontStyle.Bold);
            this.Controls.Add(lblBet);

            btnSettings = new Button();
            btnSettings.Text = "⚙️ Settings";
            btnSettings.Location = new Point(20, 100);
            btnSettings.Size = new Size(150, 35);
            btnSettings.Font = new Font("Terminal", 10, FontStyle.Bold);
            btnSettings.FlatStyle = FlatStyle.Flat;
            btnSettings.FlatAppearance.BorderColor = Color.Black;
            btnSettings.FlatAppearance.BorderSize = 1;
            btnSettings.TabIndex = 5;
            btnSettings.Click += BtnSettings_Click;
            btnSettings.GotFocus += Button_GotFocus;
            btnSettings.LostFocus += Button_LostFocus;
            this.Controls.Add(btnSettings);

            lblDealerCards = new Label();
            lblDealerCards.Text = $"Dealer Inventory: ";
            lblDealerCards.Location = new Point(400, 100);
            lblDealerCards.Size = new Size(750, 40);
            lblDealerCards.Font = new Font("Terminal", 14, FontStyle.Bold);
            this.Controls.Add(lblDealerCards);

            lblDealerTotal = new Label();
            lblDealerTotal.Text = $"Total: {game.GetDealerTotal()}";
            lblDealerTotal.Location = new Point(400, 150);
            lblDealerTotal.Size = new Size(250, 30);
            lblDealerTotal.Font = new Font("Terminal", 14,FontStyle.Bold);
            this.Controls.Add(lblDealerTotal);

            lblPlayerCards = new Label();
            lblPlayerCards.Text = $"Player Inventory: ";
            lblPlayerCards.Location = new Point(400, 650);
            lblPlayerCards.Size = new Size(750, 40);
            lblPlayerCards.Font = new Font("Terminal", 14, FontStyle.Bold);
            this.Controls.Add(lblPlayerCards);

            lblPlayerTotal = new Label();
            lblPlayerTotal.Text = $"Total: {game.GetPlayerTotal()}";
            lblPlayerTotal.Location = new Point(400, 600);
            lblPlayerTotal.Size = new Size(250, 30);
            lblPlayerTotal.Font = new Font("Terminal", 14, FontStyle.Bold);
            this.Controls.Add(lblPlayerTotal);

            btnDeal = new Button();
            btnDeal.Text = "Deal";
            btnDeal.Location = new Point(400, 500);
            btnDeal.Size = new Size(120, 50);
            btnDeal.Font = new Font("Terminal", 12, FontStyle.Bold);
            btnDeal.TabIndex = 1;
            btnDeal.FlatStyle = FlatStyle.Flat;
            btnDeal.FlatAppearance.BorderColor = Color.Black;
            btnDeal.FlatAppearance.BorderSize = 1;
            btnDeal.Enabled = false;
            btnDeal.Click += BtnDeal_Click;
            btnDeal.GotFocus += Button_GotFocus;
            btnDeal.LostFocus += Button_LostFocus;
            this.Controls.Add(btnDeal);

            btnHit = new Button();
            btnHit.Text = "Hit";
            btnHit.Location = new Point(540, 500);
            btnHit.Size = new Size(120, 50);
            btnHit.Font = new Font("Terminal", 12, FontStyle.Bold);
            btnHit.TabIndex = 2;
            btnHit.FlatStyle = FlatStyle.Flat;
            btnHit.FlatAppearance.BorderColor = Color.Black;
            btnHit.FlatAppearance.BorderSize = 1;
            btnHit.Enabled = false;
            btnHit.Click += BtnHit_Click;
            btnHit.GotFocus += Button_GotFocus;
            btnHit.LostFocus += Button_LostFocus;
            this.Controls.Add(btnHit);

            btnStand = new Button();
            btnStand.Text = "Stand";
            btnStand.Location = new Point(680, 500);
            btnStand.Size = new Size(120, 50);
            btnStand.Font = new Font("Terminal", 12, FontStyle.Bold);
            btnStand.TabIndex = 3;
            btnStand.FlatStyle = FlatStyle.Flat;
            btnStand.FlatAppearance.BorderColor = Color.Black;
            btnStand.FlatAppearance.BorderSize = 1;
            btnStand.Enabled = false;
            btnStand.Click += BtnStand_Click;
            btnStand.GotFocus += Button_GotFocus;
            btnStand.LostFocus += Button_LostFocus;
            this.Controls.Add(btnStand);

            txtBetAmount = new TextBox();
            txtBetAmount.Text = "100";
            txtBetAmount.Location = new Point(20, 500);
            txtBetAmount.Size = new Size(150, 30);
            txtBetAmount.Font = new Font("Terminal", 12, FontStyle.Bold);
            this.Controls.Add(txtBetAmount);

            btnPlaceBet = new Button();
            btnPlaceBet.Text = "Place Bet";
            btnPlaceBet.Location = new Point(20, 550);
            btnPlaceBet.Size = new Size(150, 40);
            btnPlaceBet.Font = new Font("Terminal", 12, FontStyle.Bold);
            btnPlaceBet.TabIndex = 0;
            btnPlaceBet.FlatStyle = FlatStyle.Flat;
            btnPlaceBet.FlatAppearance.BorderColor = Color.Black;
            btnPlaceBet.FlatAppearance.BorderSize = 1;
            btnPlaceBet.Click += BtnPlaceBet_Click;
            btnPlaceBet.GotFocus += Button_GotFocus;
            btnPlaceBet.LostFocus += Button_LostFocus;
            this.Controls.Add(btnPlaceBet);

            picPokerChip = new PictureBox();
            picPokerChip.Size = new Size(50, 50);
            picPokerChip.Location = new Point(574, 390);
            picPokerChip.BackColor = Color.Transparent;
            picPokerChip.SizeMode = PictureBoxSizeMode.StretchImage;
            picPokerChip.Visible = false;
            this.Controls.Add(picPokerChip);

            picDeck = new PictureBox();
            picDeck.Image = Image.FromFile("deck_of_cards_sprite.png");
            picDeck.Size = new Size(300, 300);
            picDeck.Location = new Point(850, 150);
            picDeck.BackColor = Color.Transparent;
            picDeck.SizeMode = PictureBoxSizeMode.StretchImage;
            picDeck.Visible = true;
            this.Controls.Add(picDeck);

            picJoker = new PictureBox();
            picJoker.Image = Image.FromFile("joker.png");
            picJoker.Size = new Size(100, 200);
            picJoker.Location = new Point(50, 200);
            picJoker.BackColor = Color.Transparent;
            picJoker.SizeMode = PictureBoxSizeMode.Zoom;
            picJoker.Visible = true;
            picJoker.Cursor = Cursors.Hand;
            picJoker.Click += PicJoker_Click;
            this.Controls.Add(picJoker);

            Label lblEscapeHint = new Label();
            lblEscapeHint.Text = "Press Esc to Exit Game";
            lblEscapeHint.Location = new Point(950, 720);
            lblEscapeHint.Size = new Size(240, 30);
            lblEscapeHint.Font = new Font("Terminal", 14, FontStyle.Bold);
            lblEscapeHint.BackColor = Color.Transparent;
            this.Controls.Add(lblEscapeHint);

            Label lblControlsHint = new Label();
            lblControlsHint.Text = "Use Arrow Keys and Enter to Interact";
            lblControlsHint.Location = new Point(20, 720);
            lblControlsHint.Size = new Size(480, 30);
            lblControlsHint.Font = new Font("Terminal", 14, FontStyle.Bold);
            lblControlsHint.BackColor = Color.Transparent;
            this.Controls.Add(lblControlsHint);
        }

        private void BtnPlaceBet_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtBetAmount.Text, out int betAmount))
            {
                MessageBox.Show("Please enter a valid number");
                return;
            }

            if (game.PlaceBet(betAmount))
            {
                lblBet.Text = $"Current Bet: {game.GetCurrentBet()} HP";
                lblBalance.Text = $"Health: {game.GetHealth()} HP";
                picPokerChip.Image = Image.FromFile("poker chip sprites.png");
                picPokerChip.Visible = true;
                btnDeal.Enabled = true;
                btnPlaceBet.Enabled = false;
                isInActiveHand = true;
            }

            else
            {
                MessageBox.Show("Invalid bet amount or insufficient health");
            }
        }

        private void BtnSettings_Click(object? sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm(isMusicEnabled, startingHealth, isJokerDialogueEnabled, isInActiveHand);
            
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                // Apply music setting
                if (settingsForm.IsMusicEnabled && !isMusicEnabled)
                {
                    backgroundMusic?.PlayLooping();
                }
                else if (!settingsForm.IsMusicEnabled && isMusicEnabled)
                {
                    backgroundMusic?.Stop();
                }
                
                isMusicEnabled = settingsForm.IsMusicEnabled;
                isJokerDialogueEnabled = settingsForm.IsJokerDialogueEnabled;
                
                // Apply starting health immediately if not in an active hand
                if (!isInActiveHand && settingsForm.StartingHealth != startingHealth)
                {
                    startingHealth = settingsForm.StartingHealth;
                    game = new Game(startingHealth);
                    lblBalance.Text = $"Health: {game.GetHealth()} HP";
                    MessageBox.Show($"Starting health updated to {startingHealth} HP. Game reset.", "Settings Updated");
                }
                else if (settingsForm.StartingHealth != startingHealth)
                {
                    startingHealth = settingsForm.StartingHealth;
                }
            }
        }

        private void BtnDeal_Click(object? sender, EventArgs e)
        {
            game.DealInitialCards();
            UpdateDisplay();

            if (game.GetDealerUpCard().CardRank == Rank.Ace)
            {
                var insuranceResult = MessageBox.Show($"Dealer shows an Ace! Buy insurance for {game.GetCurrentBet() / 2} HP?", "Insurance", MessageBoxButtons.YesNo);

                if (insuranceResult == DialogResult.Yes)
                {
                    if (game.PlaceInsurance())
                    {
                        UpdateDisplay();

                        if (game.DealerHasBlackjack())
                        {
                            MessageBox.Show($"Dealer has Blackjack! Insurance pays {game.GetCurrentBet()} HP");
                            game.ResolveInsurance();
                            EndRound();
                            return;
                        }

                        else
                        {
                            MessageBox.Show("Dealer does not have Blackjack. Insurance bet lost.");
                            game.ResolveInsurance();
                            UpdateDisplay();
                        } 
                    }

                    else
                    {
                        MessageBox.Show("Insufficient health for insurance");
                    }
                }
            }

            if (game.GetPlayerTotal() == 21)
            {
                MessageBox.Show("Blackjack! Dealer's turn...");
                game.DealerTurn();
                EndRound();
            }

            else
            {
                btnHit.Enabled = true;
                btnStand.Enabled = true;
                btnDeal.Enabled = false;
            }
        }

        public void BtnHit_Click(object? sender, EventArgs e)
        {
            game.PlayerHit();
            UpdateDisplay();

            if (game.IsPlayerBusted())
            {
                MessageBox.Show("Busted! You lose.");
                EndRound();
            }

            else if (game.GetPlayerTotal() == 21)
            {
                MessageBox.Show("Blackjack! Dealers turn...");
                game.DealerTurn();
                EndRound();
            }
        }

        public void BtnStand_Click(object? sender, EventArgs e)
        {
            game.DealerTurn();
            EndRound();
        }

        private void UpdateDisplay()
        {
            lblPlayerCards.Text = $"Player inventory: {game.GetPlayerHand().GetHandDisplay()}";
            AdjustLabelFont(lblPlayerCards, 750);
            
            lblPlayerTotal.Text = $"Total: {game.GetPlayerTotal()}";
            lblDealerCards.Text = $"Dealer inventory: {game.GetDealerUpCard()}";
            AdjustLabelFont(lblDealerCards, 750);
            
            lblDealerTotal.Text = "Total: ?";
            lblBalance.Text = $"Health: {game.GetHealth()} HP";
            lblBet.Text = $"Current Bet: {game.GetCurrentBet()} HP";
        }

        private void EndRound()
        {
            lblDealerCards.Text = $"Dealer inventory: {game.GetDealerHand().GetHandDisplay()}";
            AdjustLabelFont(lblDealerCards, 750);
            
            lblDealerTotal.Text = $"Total: {game.GetDealerTotal()}";

            string result = game.DetermineWinner();
            MessageBox.Show(result);

            // Show joker taunt based on result
            if (isJokerDialogueEnabled)
            {
                if (result.Contains("You win!"))
                {
                    ShowJokerTaunt();
                }
                else if (result.Contains("Dealer wins") || result.Contains("busted"))
                {
                    ShowJokerLaugh();
                }
            }

            game.StartNewRound();
            
            lblPlayerCards.Text = "Player inventory: ";
            lblPlayerCards.Font = new Font("Terminal", 14, FontStyle.Bold);
            lblPlayerTotal.Text = "Total: 0";
            lblDealerCards.Text = "Dealer inventory: ";
            lblDealerCards.Font = new Font("Terminal", 14, FontStyle.Bold);
            lblDealerTotal.Text = "Total: 0";
            lblBalance.Text = $"Health: {game.GetHealth()} HP";
            lblBet.Text = "Current Bet: 0 HP";
            picPokerChip.Visible = false;

            btnHit.Enabled = false;
            btnStand.Enabled = false;
            
            if (game.GetHealth() <= 0)
            {
                MessageBox.Show("Game Over! You're out of health.", "Game Over");
                if (isJokerDialogueEnabled)
                {
                    ShowJokerVictory();
                }
                btnPlaceBet.Enabled = false;
                txtBetAmount.Enabled = false;
                isInActiveHand = false;
            }
            else
            {
                btnPlaceBet.Enabled = true;
                isInActiveHand = false;
            }
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            // Handle Escape key - close the application
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
                return;
            }

            // Get all enabled buttons in order
            List<Button> buttons = new List<Button> { btnSettings, btnPlaceBet, btnDeal, btnHit, btnStand }
                .Where(b => b.Enabled)
                .ToList();

            if (buttons.Count == 0)
                return;

            // Handle Enter key - click the focused button
            if (e.KeyCode == Keys.Enter)
            {
                Control? focused = this.ActiveControl;
                if (focused is Button btn && btn.Enabled)
                {
                    btn.PerformClick();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
                return;
            }

            // Handle arrow key navigation
            if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Right || 
                e.KeyCode == Keys.Up || e.KeyCode == Keys.Down)
            {
                Control? focused = this.ActiveControl;
                int currentIndex = -1;
                
                if (focused is Button currentBtn)
                {
                    currentIndex = buttons.IndexOf(currentBtn);
                }

                // Calculate next button index
                int nextIndex = currentIndex;
                if (e.KeyCode == Keys.Right || e.KeyCode == Keys.Down)
                {
                    nextIndex = currentIndex < 0 ? 0 : (currentIndex + 1) % buttons.Count;
                }
                else if (e.KeyCode == Keys.Left || e.KeyCode == Keys.Up)
                {
                    nextIndex = currentIndex <= 0 ? buttons.Count - 1 : currentIndex - 1;
                }

                // Focus the next button
                if (nextIndex >= 0 && nextIndex < buttons.Count)
                {
                    buttons[nextIndex].Focus();
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void Button_GotFocus(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 3;
            }
        }

        private void Button_LostFocus(object? sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 1;
            }
        }

        private void PictureBox_GotFocus(object? sender, EventArgs e)
        {
            if (sender is PictureBox pic)
            {
                try
                {
                    pic.BorderStyle = BorderStyle.FixedSingle;
                }
                catch
                {
                    // Silently handle any focus issues
                }
            }
        }

        private void PictureBox_LostFocus(object? sender, EventArgs e)
        {
            if (sender is PictureBox pic)
            {
                try
                {
                    pic.BorderStyle = BorderStyle.None;
                }
                catch
                {
                    // Silently handle any focus issues
                }
            }
        }

        private void PicJoker_Click(object? sender, EventArgs e)
        {
            if (!isJokerDialogueEnabled)
            {
                MessageBox.Show("Joker dialogue is disabled in settings.", "Joker");
                return;
            }

            string[] jokerMessages = new string[]
            {
                "You're playing with your life! Be careful!",
                "Every bet brings you closer to the end...",
                "Your health is slipping away with each hand.",
                "I hope you're ready to lose everything.",
                "The house feeds on your suffering.",
                "One wrong move and it's all over for you.",
                "You think you can win? How amusing...",
                "Your demise will be quite entertaining!",
                "Tick tock... your health is running out.",
                "I'll be here when you lose it all."
            };

            Random random = new Random();
            string message = jokerMessages[random.Next(jokerMessages.Length)];
            
            // Create custom dialog positioned next to joker
            Form jokerDialog = new Form();
            jokerDialog.Text = "The Joker Speaks";
            jokerDialog.Size = new Size(300, 130);
            jokerDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            jokerDialog.StartPosition = FormStartPosition.Manual;
            jokerDialog.MaximizeBox = false;
            jokerDialog.MinimizeBox = false;
            
            // Position next to joker (to the right of it)
            Point jokerLocation = picJoker.PointToScreen(Point.Empty);
            jokerDialog.Location = new Point(jokerLocation.X + picJoker.Width + 10, jokerLocation.Y);
            
            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Location = new Point(15, 15);
            lblMessage.Size = new Size(260, 50);
            lblMessage.Font = new Font("Terminal", 9, FontStyle.Bold);
            jokerDialog.Controls.Add(lblMessage);
            
            Button btnOk = new Button();
            btnOk.Text = "Close";
            btnOk.Location = new Point(105, 70);
            btnOk.Size = new Size(80, 25);
            btnOk.DialogResult = DialogResult.OK;
            jokerDialog.Controls.Add(btnOk);
            jokerDialog.AcceptButton = btnOk;
            
            jokerDialog.ShowDialog();
        }

        private void ShowJokerTaunt()
        {
            string[] tauntMessages = new string[]
            {
                "You may have won this one, but the house always wins eventually.",
                "Don't get too comfortable... luck runs out.",
                "Enjoy your victory while it lasts.",
                "One win means nothing. I'll be waiting for your downfall.",
                "How delightful! But can you do it again?",
                "A temporary reprieve from your inevitable doom.",
                "The game isn't over until you're out of health.",
                "Savor this moment... it won't last long."
            };

            Random random = new Random();
            string message = tauntMessages[random.Next(tauntMessages.Length)];
            
            // Create custom dialog positioned next to joker
            Form jokerDialog = new Form();
            jokerDialog.Text = "The Joker Mocks You";
            jokerDialog.Size = new Size(300, 130);
            jokerDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            jokerDialog.StartPosition = FormStartPosition.Manual;
            jokerDialog.MaximizeBox = false;
            jokerDialog.MinimizeBox = false;
            
            // Position next to joker (to the right of it)
            Point jokerLocation = picJoker.PointToScreen(Point.Empty);
            jokerDialog.Location = new Point(jokerLocation.X + picJoker.Width + 10, jokerLocation.Y);
            
            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Location = new Point(15, 15);
            lblMessage.Size = new Size(260, 50);
            lblMessage.Font = new Font("Terminal", 9, FontStyle.Bold);
            jokerDialog.Controls.Add(lblMessage);
            
            Button btnOk = new Button();
            btnOk.Text = "Close";
            btnOk.Location = new Point(105, 70);
            btnOk.Size = new Size(80, 25);
            btnOk.DialogResult = DialogResult.OK;
            jokerDialog.Controls.Add(btnOk);
            jokerDialog.AcceptButton = btnOk;
            
            jokerDialog.ShowDialog();
        }

        private void ShowJokerLaugh()
        {
            string[] laughMessages = new string[]
            {
                "Yes! Your suffering brings me such joy!",
                "Another step closer to your doom!",
                "I told you the house always wins!",
                "How predictable... you're losing everything!",
                "Watch your health drain away... delicious!",
                "You're mine now! There's no escape!",
                "This is too easy! You never stood a chance!",
                "Your desperation is music to my ears!",
                "Keep playing... I want to see you fall!",
                "The end is near for you. Can you feel it?"
            };

            Random random = new Random();
            string message = laughMessages[random.Next(laughMessages.Length)];
            
            // Create custom dialog positioned next to joker
            Form jokerDialog = new Form();
            jokerDialog.Text = "The Joker Laughs";
            jokerDialog.Size = new Size(300, 130);
            jokerDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            jokerDialog.StartPosition = FormStartPosition.Manual;
            jokerDialog.MaximizeBox = false;
            jokerDialog.MinimizeBox = false;
            
            // Position next to joker (to the right of it)
            Point jokerLocation = picJoker.PointToScreen(Point.Empty);
            jokerDialog.Location = new Point(jokerLocation.X + picJoker.Width + 10, jokerLocation.Y);
            
            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Location = new Point(15, 15);
            lblMessage.Size = new Size(260, 50);
            lblMessage.Font = new Font("Terminal", 9, FontStyle.Bold);
            jokerDialog.Controls.Add(lblMessage);
            
            Button btnOk = new Button();
            btnOk.Text = "Close";
            btnOk.Location = new Point(105, 70);
            btnOk.Size = new Size(80, 25);
            btnOk.DialogResult = DialogResult.OK;
            jokerDialog.Controls.Add(btnOk);
            jokerDialog.AcceptButton = btnOk;
            
            jokerDialog.ShowDialog();
        }

        private void ShowJokerVictory()
        {
            string[] victoryMessages = new string[]
            {
                "GAME OVER! I've won! Your life is mine!",
                "Finally! You've lost everything! Delicious!",
                "I told you this would happen. You never listen!",
                "Zero health... Music to my ears!",
                "You gambled with your life and I won!",
                "This is the end for you. I always win!",
                "Your health is gone... and so are you!",
                "I've been waiting for this moment! Victory is mine!",
                "You were doomed from the start. Thank you for playing!",
                "Game over! The house ALWAYS wins in the end!"
            };

            Random random = new Random();
            string message = victoryMessages[random.Next(victoryMessages.Length)];
            
            // Create custom dialog positioned next to joker
            Form jokerDialog = new Form();
            jokerDialog.Text = "THE JOKER WINS!";
            jokerDialog.Size = new Size(300, 130);
            jokerDialog.FormBorderStyle = FormBorderStyle.FixedDialog;
            jokerDialog.StartPosition = FormStartPosition.Manual;
            jokerDialog.MaximizeBox = false;
            jokerDialog.MinimizeBox = false;
            
            // Position next to joker (to the right of it)
            Point jokerLocation = picJoker.PointToScreen(Point.Empty);
            jokerDialog.Location = new Point(jokerLocation.X + picJoker.Width + 10, jokerLocation.Y);
            
            Label lblMessage = new Label();
            lblMessage.Text = message;
            lblMessage.Location = new Point(15, 15);
            lblMessage.Size = new Size(260, 50);
            lblMessage.Font = new Font("Terminal", 9, FontStyle.Bold);
            lblMessage.ForeColor = Color.Red;
            jokerDialog.Controls.Add(lblMessage);
            
            Button btnOk = new Button();
            btnOk.Text = "Close";
            btnOk.Location = new Point(105, 70);
            btnOk.Size = new Size(80, 25);
            btnOk.DialogResult = DialogResult.OK;
            jokerDialog.Controls.Add(btnOk);
            jokerDialog.AcceptButton = btnOk;
            
            jokerDialog.ShowDialog();
        }

        private void AdjustLabelFont(Label label, int maxWidth)
        {
            int fontSize = 14;
            Font testFont = new Font("Terminal", fontSize, FontStyle.Bold);
            
            // Measure the text width
            Size textSize = TextRenderer.MeasureText(label.Text, testFont);
            
            // Reduce font size until text fits
            while (textSize.Width > maxWidth && fontSize > 6)
            {
                fontSize--;
                testFont = new Font("Terminal", fontSize, FontStyle.Bold);
                textSize = TextRenderer.MeasureText(label.Text, testFont);
            }
            
            label.Font = testFont;
        }
    }
   
}