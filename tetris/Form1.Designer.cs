namespace tetris
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.PictureBox picBoard;
        private System.Windows.Forms.PictureBox picNext;
        private System.Windows.Forms.Label lblScoreLabel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.Label lblLevelLabel;
        private System.Windows.Forms.Label lblLevel;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnRestart;
        private System.Windows.Forms.Timer gameTimer;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            picBoard = new PictureBox();
            picNext = new PictureBox();
            lblScoreLabel = new Label();
            lblScore = new Label();
            btnExit = new Button();
            btnRestart = new Button();
            gameTimer = new System.Windows.Forms.Timer(components);
            lblLevelLabel = new Label();
            lblLevel = new Label();
            ((System.ComponentModel.ISupportInitialize)picBoard).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picNext).BeginInit();
            SuspendLayout();
            // 
            // picBoard
            // 
            picBoard.BackColor = SystemColors.AppWorkspace;
            picBoard.BorderStyle = BorderStyle.FixedSingle;
            picBoard.Location = new Point(12, 12);
            picBoard.Name = "picBoard";
            picBoard.Size = new Size(300, 600);
            picBoard.TabIndex = 0;
            picBoard.TabStop = false;
            picBoard.Paint += picBoard_Paint;
            // 
            // picNext
            // 
            picNext.BorderStyle = BorderStyle.FixedSingle;
            picNext.Location = new Point(330, 62);
            picNext.Name = "picNext";
            picNext.Size = new Size(120, 120);
            picNext.TabIndex = 1;
            picNext.TabStop = false;
            picNext.Paint += picNext_Paint;
            // 
            // lblScoreLabel
            // 
            lblScoreLabel.AutoSize = true;
            lblScoreLabel.ForeColor = SystemColors.ActiveCaptionText;
            lblScoreLabel.Location = new Point(330, 12);
            lblScoreLabel.Name = "lblScoreLabel";
            lblScoreLabel.Size = new Size(39, 15);
            lblScoreLabel.TabIndex = 2;
            lblScoreLabel.Text = "Score:";
            // 
            // lblScore
            // 
            lblScore.AutoSize = true;
            lblScore.ForeColor = SystemColors.ActiveCaptionText;
            lblScore.Location = new Point(380, 12);
            lblScore.Name = "lblScore";
            lblScore.Size = new Size(13, 15);
            lblScore.TabIndex = 3;
            lblScore.Text = "0";
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.White;
            btnExit.ForeColor = SystemColors.ActiveCaptionText;
            btnExit.Location = new Point(332, 252);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(120, 30);
            btnExit.TabIndex = 4;
            btnExit.Text = "Выход";
            btnExit.UseVisualStyleBackColor = false;
            btnExit.Click += btnExit_Click;
            // 
            // btnRestart
            // 
            btnRestart.BackColor = SystemColors.Control;
            btnRestart.ForeColor = SystemColors.ActiveCaptionText;
            btnRestart.Location = new Point(330, 216);
            btnRestart.Name = "btnRestart";
            btnRestart.Size = new Size(120, 30);
            btnRestart.TabIndex = 5;
            btnRestart.Text = "Заново";
            btnRestart.UseVisualStyleBackColor = false;
            btnRestart.Click += btnRestart_Click;
            // 
            // gameTimer
            // 
            gameTimer.Interval = 500;
            gameTimer.Tick += gameTimer_Tick;
            // 
            // lblLevelLabel
            // 
            lblLevelLabel.AutoSize = true;
            lblLevelLabel.ForeColor = SystemColors.ActiveCaptionText;
            lblLevelLabel.Location = new Point(332, 32);
            lblLevelLabel.Name = "lblLevelLabel";
            lblLevelLabel.Size = new Size(37, 15);
            lblLevelLabel.TabIndex = 7;
            lblLevelLabel.Text = "Level:";
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.ForeColor = SystemColors.ActiveCaptionText;
            lblLevel.Location = new Point(380, 32);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(13, 15);
            lblLevel.TabIndex = 6;
            lblLevel.Text = "0";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(470, 630);
            Controls.Add(lblLevel);
            Controls.Add(lblLevelLabel);
            Controls.Add(btnExit);
            Controls.Add(btnRestart);
            Controls.Add(lblScore);
            Controls.Add(lblScoreLabel);
            Controls.Add(picNext);
            Controls.Add(picBoard);
            ForeColor = SystemColors.ActiveBorder;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Tetris";
            KeyUp += Form1_KeyUp;
            ((System.ComponentModel.ISupportInitialize)picBoard).EndInit();
            ((System.ComponentModel.ISupportInitialize)picNext).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

    }
}
