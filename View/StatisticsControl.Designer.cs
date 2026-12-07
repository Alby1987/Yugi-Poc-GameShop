namespace Yugi_Poc_GameShop.View
{
    partial class StatisticsControl
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.BackButton = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.RecordsLabel = new System.Windows.Forms.Label();
            this.YKStreakLabel = new System.Windows.Forms.Label();
            this.TotalWonCardsLabel = new System.Windows.Forms.Label();
            this.JStreakLabel = new System.Windows.Forms.Label();
            this.JLevelsLabel = new System.Windows.Forms.Label();
            this.JOptionsLabel = new System.Windows.Forms.Label();
            this.GameOptionsLabel = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Controls.Add(this.BackButton, 0, 9);
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.RecordsLabel, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.YKStreakLabel, 0, 3);
            this.tableLayoutPanel1.Controls.Add(this.TotalWonCardsLabel, 0, 2);
            this.tableLayoutPanel1.Controls.Add(this.JStreakLabel, 0, 4);
            this.tableLayoutPanel1.Controls.Add(this.JLevelsLabel, 0, 5);
            this.tableLayoutPanel1.Controls.Add(this.JOptionsLabel, 0, 6);
            this.tableLayoutPanel1.Controls.Add(this.GameOptionsLabel, 0, 7);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 10;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 87F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 13F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 600);
            this.tableLayoutPanel1.TabIndex = 0;
            // 
            // BackButton
            // 
            this.BackButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.BackButton.Location = new System.Drawing.Point(3, 566);
            this.BackButton.Name = "BackButton";
            this.BackButton.Size = new System.Drawing.Size(794, 31);
            this.BackButton.TabIndex = 0;
            this.BackButton.Text = "Menu";
            this.BackButton.UseVisualStyleBackColor = true;
            this.BackButton.Click += new System.EventHandler(this.BackButton_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(3, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(794, 40);
            this.label1.TabIndex = 1;
            this.label1.Text = "Statistics";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // RecordsLabel
            // 
            this.RecordsLabel.AutoSize = true;
            this.RecordsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.RecordsLabel.Location = new System.Drawing.Point(3, 40);
            this.RecordsLabel.Name = "RecordsLabel";
            this.RecordsLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.RecordsLabel.Size = new System.Drawing.Size(794, 40);
            this.RecordsLabel.TabIndex = 2;
            this.RecordsLabel.Text = "Records";
            // 
            // YKStreakLabel
            // 
            this.YKStreakLabel.AutoSize = true;
            this.YKStreakLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.YKStreakLabel.Location = new System.Drawing.Point(3, 120);
            this.YKStreakLabel.Name = "YKStreakLabel";
            this.YKStreakLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.YKStreakLabel.Size = new System.Drawing.Size(794, 40);
            this.YKStreakLabel.TabIndex = 3;
            this.YKStreakLabel.Text = "YKStreaks";
            // 
            // TotalWonCardsLabel
            // 
            this.TotalWonCardsLabel.AutoSize = true;
            this.TotalWonCardsLabel.Location = new System.Drawing.Point(3, 80);
            this.TotalWonCardsLabel.Name = "TotalWonCardsLabel";
            this.TotalWonCardsLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.TotalWonCardsLabel.Size = new System.Drawing.Size(111, 13);
            this.TotalWonCardsLabel.TabIndex = 4;
            this.TotalWonCardsLabel.Text = "TotalWonCards";
            // 
            // JStreakLabel
            // 
            this.JStreakLabel.AutoSize = true;
            this.JStreakLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JStreakLabel.Location = new System.Drawing.Point(3, 160);
            this.JStreakLabel.Name = "JStreakLabel";
            this.JStreakLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.JStreakLabel.Size = new System.Drawing.Size(794, 40);
            this.JStreakLabel.TabIndex = 5;
            this.JStreakLabel.Text = "JStreak";
            // 
            // JLevelsLabel
            // 
            this.JLevelsLabel.AutoSize = true;
            this.JLevelsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JLevelsLabel.Location = new System.Drawing.Point(3, 200);
            this.JLevelsLabel.Name = "JLevelsLabel";
            this.JLevelsLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.JLevelsLabel.Size = new System.Drawing.Size(794, 40);
            this.JLevelsLabel.TabIndex = 6;
            this.JLevelsLabel.Text = "JLevels";
            // 
            // JOptionsLabel
            // 
            this.JOptionsLabel.AutoSize = true;
            this.JOptionsLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.JOptionsLabel.Location = new System.Drawing.Point(3, 240);
            this.JOptionsLabel.Name = "JOptionsLabel";
            this.JOptionsLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.JOptionsLabel.Size = new System.Drawing.Size(794, 40);
            this.JOptionsLabel.TabIndex = 7;
            this.JOptionsLabel.Text = "JOptions";
            // 
            // GameOptionsLabel
            // 
            this.GameOptionsLabel.AutoSize = true;
            this.GameOptionsLabel.Location = new System.Drawing.Point(3, 280);
            this.GameOptionsLabel.Name = "GameOptionsLabel";
            this.GameOptionsLabel.Padding = new System.Windows.Forms.Padding(30, 0, 0, 0);
            this.GameOptionsLabel.Size = new System.Drawing.Size(101, 13);
            this.GameOptionsLabel.TabIndex = 8;
            this.GameOptionsLabel.Text = "GameOptions";
            // 
            // StatisticsControl
            // 
            this.Controls.Add(this.tableLayoutPanel1);
            this.Name = "StatisticsControl";
            this.Size = new System.Drawing.Size(800, 600);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Button BackButton;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label RecordsLabel;
        private System.Windows.Forms.Label YKStreakLabel;
        private System.Windows.Forms.Label TotalWonCardsLabel;
        private System.Windows.Forms.Label JStreakLabel;
        private System.Windows.Forms.Label JLevelsLabel;
        private System.Windows.Forms.Label JOptionsLabel;
        private System.Windows.Forms.Label GameOptionsLabel;
    }
}
