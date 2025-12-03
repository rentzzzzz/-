namespace WindowsFormsApp1
{
    partial class GameForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.gameBoard = new System.Windows.Forms.TableLayoutPanel();
            this.currentPlayerLabel = new System.Windows.Forms.Label();
            this.scoreLabel = new System.Windows.Forms.Label();
            this.hintLabel = new System.Windows.Forms.Label();
            this.letterInput = new System.Windows.Forms.TextBox();
            this.confirmLetterButton = new System.Windows.Forms.Button();
            this.wordInput = new System.Windows.Forms.TextBox();
            this.makeWordButton = new System.Windows.Forms.Button();
            this.usedWordsList = new System.Windows.Forms.ListBox();
            this.newGameButton = new System.Windows.Forms.Button();
            this.menuButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.surrenderButton = new System.Windows.Forms.Button();
            this.timerLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // gameBoard
            // 
            this.gameBoard.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.gameBoard.ColumnCount = 5;
            this.gameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.gameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 99F));
            this.gameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 97F));
            this.gameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 98F));
            this.gameBoard.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 117F));
            this.gameBoard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gameBoard.Location = new System.Drawing.Point(50, 50);
            this.gameBoard.Name = "gameBoard";
            this.gameBoard.RowCount = 5;
            this.gameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 102F));
            this.gameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.gameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.gameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 95F));
            this.gameBoard.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 52F));
            this.gameBoard.Size = new System.Drawing.Size(500, 500);
            this.gameBoard.TabIndex = 0;
            // 
            // currentPlayerLabel
            // 
            this.currentPlayerLabel.AutoSize = true;
            this.currentPlayerLabel.Location = new System.Drawing.Point(50, 20);
            this.currentPlayerLabel.Name = "currentPlayerLabel";
            this.currentPlayerLabel.Size = new System.Drawing.Size(130, 13);
            this.currentPlayerLabel.TabIndex = 1;
            this.currentPlayerLabel.Text = "Текущий игрок: Игрок 1";
            // 
            // scoreLabel
            // 
            this.scoreLabel.AutoSize = true;
            this.scoreLabel.Location = new System.Drawing.Point(397, 20);
            this.scoreLabel.Name = "scoreLabel";
            this.scoreLabel.Size = new System.Drawing.Size(152, 13);
            this.scoreLabel.TabIndex = 2;
            this.scoreLabel.Text = "Счет: Игрок 1 - 0, Игрок 2 - 0";
            // 
            // hintLabel
            // 
            this.hintLabel.AutoSize = true;
            this.hintLabel.Location = new System.Drawing.Point(47, 570);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(149, 13);
            this.hintLabel.TabIndex = 3;
            this.hintLabel.Text = "Выберите клетку для буквы";
            // 
            // letterInput
            // 
            this.letterInput.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.letterInput.Location = new System.Drawing.Point(50, 600);
            this.letterInput.MaxLength = 1;
            this.letterInput.Name = "letterInput";
            this.letterInput.Size = new System.Drawing.Size(100, 20);
            this.letterInput.TabIndex = 0;
            this.letterInput.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.letterInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.LetterInput_KeyPress);
            // 
            // confirmLetterButton
            // 
            this.confirmLetterButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.confirmLetterButton.Enabled = false;
            this.confirmLetterButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.confirmLetterButton.Location = new System.Drawing.Point(159, 600);
            this.confirmLetterButton.Name = "confirmLetterButton";
            this.confirmLetterButton.Size = new System.Drawing.Size(134, 23);
            this.confirmLetterButton.TabIndex = 1;
            this.confirmLetterButton.Text = "Подтвердить букву";
            this.confirmLetterButton.UseVisualStyleBackColor = true;
            this.confirmLetterButton.Click += new System.EventHandler(this.ConfirmLetterButton_Click);
            // 
            // wordInput
            // 
            this.wordInput.ForeColor = System.Drawing.Color.Black;
            this.wordInput.Location = new System.Drawing.Point(50, 643);
            this.wordInput.Name = "wordInput";
            this.wordInput.Size = new System.Drawing.Size(103, 20);
            this.wordInput.TabIndex = 2;
            this.wordInput.KeyDown += new System.Windows.Forms.KeyEventHandler(this.WordInput_KeyDown);
            this.wordInput.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.WordInput_KeyPress);
            // 
            // makeWordButton
            // 
            this.makeWordButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.makeWordButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.makeWordButton.Location = new System.Drawing.Point(159, 640);
            this.makeWordButton.Name = "makeWordButton";
            this.makeWordButton.Size = new System.Drawing.Size(134, 23);
            this.makeWordButton.TabIndex = 3;
            this.makeWordButton.Text = "Составить слово";
            this.makeWordButton.UseVisualStyleBackColor = true;
            this.makeWordButton.Click += new System.EventHandler(this.MakeWordButton_Click);
            // 
            // usedWordsList
            // 
            this.usedWordsList.FormattingEnabled = true;
            this.usedWordsList.Location = new System.Drawing.Point(50, 683);
            this.usedWordsList.Name = "usedWordsList";
            this.usedWordsList.Size = new System.Drawing.Size(243, 160);
            this.usedWordsList.TabIndex = 8;
            // 
            // newGameButton
            // 
            this.newGameButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.newGameButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.newGameButton.Location = new System.Drawing.Point(415, 600);
            this.newGameButton.Name = "newGameButton";
            this.newGameButton.Size = new System.Drawing.Size(119, 39);
            this.newGameButton.TabIndex = 4;
            this.newGameButton.Text = "Новая игра";
            this.newGameButton.UseVisualStyleBackColor = true;
            this.newGameButton.Click += new System.EventHandler(this.NewGameButton_Click);
            // 
            // menuButton
            // 
            this.menuButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.menuButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.menuButton.Location = new System.Drawing.Point(415, 655);
            this.menuButton.Name = "menuButton";
            this.menuButton.Size = new System.Drawing.Size(119, 41);
            this.menuButton.TabIndex = 5;
            this.menuButton.Text = "В главное меню";
            this.menuButton.UseVisualStyleBackColor = true;
            this.menuButton.Click += new System.EventHandler(this.MenuButton_Click);
            // 
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Location = new System.Drawing.Point(400, 570);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(134, 13);
            this.statusLabel.TabIndex = 11;
            this.statusLabel.Text = "Статус: Выберите клетку";
            // 
            // surrenderButton
            // 
            this.surrenderButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.surrenderButton.Location = new System.Drawing.Point(415, 712);
            this.surrenderButton.Name = "surrenderButton";
            this.surrenderButton.Size = new System.Drawing.Size(119, 40);
            this.surrenderButton.TabIndex = 12;
            this.surrenderButton.Text = "Сдаться";
            this.surrenderButton.UseVisualStyleBackColor = true;
            this.surrenderButton.Click += new System.EventHandler(this.SurrenderButton_Click);
            // 
            // timerLabel
            // 
            this.timerLabel.AutoSize = true;
            this.timerLabel.ForeColor = System.Drawing.Color.Red;
            this.timerLabel.Location = new System.Drawing.Point(255, 20);
            this.timerLabel.Name = "timerLabel";
            this.timerLabel.Size = new System.Drawing.Size(73, 13);
            this.timerLabel.TabIndex = 13;
            this.timerLabel.Text = "Время: 02:00";
            // 
            // GameForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::WindowsFormsApp1.Properties.Resources.aeffa9e09bb12e79e0be3c8ea284cac6;
            this.ClientSize = new System.Drawing.Size(607, 845);
            this.Controls.Add(this.timerLabel);
            this.Controls.Add(this.surrenderButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.menuButton);
            this.Controls.Add(this.newGameButton);
            this.Controls.Add(this.usedWordsList);
            this.Controls.Add(this.makeWordButton);
            this.Controls.Add(this.wordInput);
            this.Controls.Add(this.confirmLetterButton);
            this.Controls.Add(this.letterInput);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.scoreLabel);
            this.Controls.Add(this.currentPlayerLabel);
            this.Controls.Add(this.gameBoard);
            this.MaximizeBox = false;
            this.Name = "GameForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Балда - Игра";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel gameBoard;
        private System.Windows.Forms.Label currentPlayerLabel;
        private System.Windows.Forms.Label scoreLabel;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.TextBox letterInput;
        private System.Windows.Forms.Button confirmLetterButton;
        private System.Windows.Forms.TextBox wordInput;
        private System.Windows.Forms.Button makeWordButton;
        private System.Windows.Forms.ListBox usedWordsList;
        private System.Windows.Forms.Button newGameButton;
        private System.Windows.Forms.Button menuButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.Button surrenderButton;
        private System.Windows.Forms.Label timerLabel;
    }
}