using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace WindowsFormsApp1
{
    public partial class GameForm : Form
    {
        private char[,] gameField;
        private List<string> usedWords;
        private int currentPlayer;
        private int[] scores;
        private Label[,] cellLabels;
        private bool gameStarted;
        private bool timedMode;
        private Timer turnTimer;
        private int timeLeft; // в секундах

        private bool isSelectingCellForLetter = false;
        private int selectedCellRow = -1;
        private int selectedCellCol = -1;
        private List<string> dictionary;
        private Random random;

        private (int row, int col) lastPlacedLetter = (-1, -1);

        public GameForm(bool timedMode)
        {
            InitializeComponent();
            this.timedMode = timedMode;
            this.random = new Random();

            // Инициализация таймера
            turnTimer = new Timer();
            turnTimer.Interval = 1000; // 1 секунда
            turnTimer.Tick += TurnTimer_Tick;

            surrenderButton.Click += SurrenderButton_Click;
            LoadDictionary();
            InitializeGame();
        }

        private void TurnTimer_Tick(object sender, EventArgs e)
        {
            if (!timedMode || !gameStarted) return;

            timeLeft--;
            UpdateTimerDisplay();

            if (timeLeft <= 0)
            {
                turnTimer.Stop();
                TimeExpired();
            }
        }

        private void UpdateTimerDisplay()
        {
            if (timedMode && gameStarted)
            {
                int minutes = timeLeft / 60;
                int seconds = timeLeft % 60;
                timerLabel.Text = $"Время: {minutes:00}:{seconds:00}";
                timerLabel.Visible = true;
            }
            else
            {
                timerLabel.Visible = false;
                timerLabel.Text = "";
            }
        }

        private void TimeExpired()
        {
            gameStarted = false;
            string currentPlayerName = GetPlayerName(currentPlayer);

            MessageBox.Show($"Время вышло! {currentPlayerName} пропускает ход.",
                            "Время истекло", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            // Переход хода к другому игроку
            currentPlayer = currentPlayer == 1 ? 2 : 1;

            if (gameStarted)
            {
                StartTurnTimer();
                UpdateUI();
                ResetCellSelection();
            }
        }

        private void StartTurnTimer()
        {
            if (timedMode && gameStarted)
            {
                timeLeft = 120; // 2 минуты = 120 секунд
                UpdateTimerDisplay();
                turnTimer.Start();
            }
        }

        private void StopTurnTimer()
        {
            if (timedMode)
            {
                turnTimer.Stop();
            }
        }

        private void SurrenderButton_Click(object sender, EventArgs e)
        {
            if (!gameStarted) return;

            var result = MessageBox.Show("Вы уверены, что хотите сдаться?", "Сдаться",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                EndGameWithSurrender();
            }
        }

        private void EndGameWithSurrender()
        {
            gameStarted = false;
            StopTurnTimer();

            string winnerName;
            string loserName;
            int winnerScore;
            int loserScore;

            if (currentPlayer == 1)
            {
                winnerName = "Игрок 2";
                loserName = "Игрок 1";
                winnerScore = scores[1];
                loserScore = scores[0];
            }
            else
            {
                winnerName = "Игрок 1";
                loserName = "Игрок 2";
                winnerScore = scores[0];
                loserScore = scores[1];
            }

            makeWordButton.Enabled = false;
            confirmLetterButton.Enabled = false;
            letterInput.Enabled = false;
            wordInput.Enabled = false;
            surrenderButton.Enabled = false;

            string message = $"{winnerName} победил!\n\n" +
                           $"Счет:\n" +
                           $"{winnerName}: {winnerScore} очков\n" +
                           $"{loserName}: {loserScore} очков\n\n" +
                           $"{loserName} сдался.";

            MessageBox.Show(message, "Игра окончена!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            statusLabel.Text = $"{winnerName} победил!";
            statusLabel.ForeColor = Color.DarkGreen;
        }

        private void LoadDictionary()
        {
            dictionary = new List<string>();
            try
            {
                string[] lines = File.ReadAllLines("russian_dictionary.txt");
                foreach (string line in lines)
                {
                    string word = line.Trim().ToUpper();
                    if (word.Length >= 2)
                    {
                        dictionary.Add(word);
                    }
                }
                statusLabel.Text = $"Загружено слов: {dictionary.Count}";
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("Файл russian_dictionary.txt не найден!\nСоздайте файл со словами в папке с игрой.", "Ошибка");
                statusLabel.Text = "Файл словаря не найден!";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке словаря: {ex.Message}", "Ошибка");
                statusLabel.Text = "Ошибка загрузки словаря";
            }
        }

        private void InitializeGame()
        {
            gameField = new char[5, 5];
            usedWords = new List<string>();
            currentPlayer = 1;
            scores = new int[2] { 0, 0 };
            cellLabels = new Label[5, 5];
            gameStarted = true;
            isSelectingCellForLetter = false;
            selectedCellRow = -1;
            selectedCellCol = -1;
            lastPlacedLetter = (-1, -1);

            ClearUI();
            InitializeGameBoard();
            PlaceRandomInitialWord();
            SetupCellClickEvents();

            // Запуск таймера только если режим с временем
            if (timedMode)
            {
                StartTurnTimer();
            }

            UpdateUI();
        }

        private void ClearUI()
        {
            usedWordsList.Items.Clear();
            letterInput.Text = "";
            wordInput.Text = "";
            confirmLetterButton.Enabled = false;
            makeWordButton.Enabled = true;
            wordInput.Enabled = true;
            surrenderButton.Enabled = true;
            statusLabel.Text = "Новая игра началась!";
            statusLabel.ForeColor = Color.Black;

            // Разные подсказки для разных режимов
            if (timedMode)
            {
                hintLabel.Text = "На ход дается 2 минуты!";
                timeLeft = 120;
            }
            else
            {
                hintLabel.Text = "Выберите клетку для буквы";
            }

            UpdateTimerDisplay(); // Обновляем отображение таймера
        }

        private void InitializeGameBoard()
        {
            gameBoard.Controls.Clear();

            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    var label = new Label
                    {
                        Text = "",
                        Dock = DockStyle.Fill,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Font = new Font("Arial", 16, FontStyle.Bold),
                        BackColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle,
                        Cursor = Cursors.Hand
                    };

                    label.Click += new EventHandler(CellLabel_Click);
                    gameBoard.Controls.Add(label, col, row);
                    cellLabels[row, col] = label;
                }
            }
        }

        private void PlaceRandomInitialWord()
        {
            var fiveLetterWords = dictionary.Where(word => word.Length == 5).ToList();

            if (fiveLetterWords.Count == 0)
            {
                MessageBox.Show("В словаре нет слов из 5 букв! Используется слово 'БАЛДА'", "Информация");
                PlaceWord("БАЛДА");
            }
            else
            {
                string randomWord = fiveLetterWords[random.Next(fiveLetterWords.Count)];
                PlaceWord(randomWord);

                usedWords.Add(randomWord);
                usedWordsList.Items.Add($"{randomWord} (Начальное слово)");

                statusLabel.Text = $"Начальное слово: {randomWord}";
            }
        }

        private void PlaceWord(string word)
        {
            int startCol = 0;
            for (int i = 0; i < word.Length; i++)
            {
                int row = 2;
                int col = startCol + i;

                gameField[row, col] = word[i];
                cellLabels[row, col].Text = word[i].ToString();
                cellLabels[row, col].BackColor = Color.LightGray;
            }
        }

        private void SetupCellClickEvents()
        {
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    cellLabels[row, col].Click += new EventHandler(CellLabel_Click);
                }
            }
        }

        private void CellLabel_Click(object sender, EventArgs e)
        {
            if (!gameStarted) return;

            var label = (Label)sender;
            var position = FindLabelPosition(label);

            if (position.row == -1) return;

            if (gameField[position.row, position.col] != '\0')
            {
                statusLabel.Text = "Клетка уже занята!";
                return;
            }

            ResetCellSelection();

            selectedCellRow = position.row;
            selectedCellCol = position.col;
            cellLabels[position.row, position.col].BackColor = Color.LightYellow;
            isSelectingCellForLetter = true;
            confirmLetterButton.Enabled = true;

            statusLabel.Text = "Введите букву и подтвердите";
            hintLabel.Text = string.Format("Выбрана клетка: {0},{1}", position.row + 1, position.col + 1);
        }

        private (int row, int col) FindLabelPosition(Label label)
        {
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (cellLabels[row, col] == label)
                    {
                        return (row, col);
                    }
                }
            }
            return (-1, -1);
        }

        private void ResetCellSelection()
        {
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (gameField[row, col] == '\0')
                    {
                        cellLabels[row, col].BackColor = Color.White;
                    }
                }
            }
            selectedCellRow = -1;
            selectedCellCol = -1;
            isSelectingCellForLetter = false;
        }

        private void ConfirmLetterButton_Click(object sender, EventArgs e)
        {
            if (!isSelectingCellForLetter || selectedCellRow == -1)
            {
                MessageBox.Show("Сначала выберите клетку для буквы!");
                return;
            }

            string letter = letterInput.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(letter) || letter.Length != 1)
            {
                MessageBox.Show("Введите одну букву!");
                return;
            }

            if (!IsRussianLetter(letter[0]))
            {
                MessageBox.Show("Введите русскую букву!");
                return;
            }

            gameField[selectedCellRow, selectedCellCol] = letter[0];
            cellLabels[selectedCellRow, selectedCellCol].Text = letter[0].ToString();
            cellLabels[selectedCellRow, selectedCellCol].BackColor = currentPlayer == 1 ?
                Color.LightGreen : Color.LightBlue;

            lastPlacedLetter = (selectedCellRow, selectedCellCol);

            // Проверяем, заполнилось ли поле после постановки буквы
            if (IsGameFieldFull())
            {
                // Показываем сообщение, что нужно составить слово из последней буквы
                statusLabel.Text = "Поле заполнено! Составьте слово из последней буквы.";
                hintLabel.Text = "Это последняя буква на поле";
            }

            ResetCellSelection();
            confirmLetterButton.Enabled = false;
            letterInput.Text = "";

            statusLabel.Text = "Теперь можно составить слово";
            hintLabel.Text = "Введите слово из букв на поле";
        }

        private bool IsRussianLetter(char letter)
        {
            return (letter >= 'А' && letter <= 'Я') || letter == 'Ё';
        }

        private void MakeWordButton_Click(object sender, EventArgs e)
        {
            if (dictionary.Count == 0)
            {
                MessageBox.Show("Словарь не загружен! Проверьте файл russian_dictionary.txt", "Ошибка");
                return;
            }

            string word = wordInput.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(word))
            {
                MessageBox.Show("Введите слово!");
                return;
            }

            if (word.Length < 2)
            {
                MessageBox.Show("Слово должно содержать минимум 2 буквы!");
                return;
            }

            if (usedWords.Contains(word))
            {
                MessageBox.Show("Это слово уже использовано!");
                return;
            }

            if (lastPlacedLetter.row != -1 && !word.Contains(gameField[lastPlacedLetter.row, lastPlacedLetter.col].ToString()))
            {
                MessageBox.Show($"Слово должно содержать букву '{gameField[lastPlacedLetter.row, lastPlacedLetter.col]}', которую вы только что поставили!", "Ошибка");
                return;
            }

            if (!dictionary.Contains(word))
            {
                MessageBox.Show("Слово не найдено в словаре!");

                // Предлагаем выбрать другую букву
                var result = MessageBox.Show("Хотите выбрать другую букву для этой клетки?", "Слово не найдено",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    // Удаляем поставленную букву
                    gameField[lastPlacedLetter.row, lastPlacedLetter.col] = '\0';
                    cellLabels[lastPlacedLetter.row, lastPlacedLetter.col].Text = "";
                    cellLabels[lastPlacedLetter.row, lastPlacedLetter.col].BackColor = Color.White;

                    // Сбрасываем последнюю букву
                    lastPlacedLetter = (-1, -1);

                    // Обновляем UI
                    statusLabel.Text = "Выберите клетку для новой буквы";
                    hintLabel.Text = "Клетка очищена, выберите заново";
                    wordInput.Text = "";

                    // Сбрасываем выделение клетки
                    ResetCellSelection();

                    return;
                }
                else
                {
                    // Просто очищаем поле ввода
                    wordInput.Text = "";
                    wordInput.Focus();
                    return;
                }
            }

            if (!CanFormWord(word))
            {
                MessageBox.Show("Это слово нельзя составить из букв на поле!");
                return;
            }

            usedWords.Add(word);
            usedWordsList.Items.Add(string.Format("{0} ({1})", word, GetPlayerName(currentPlayer)));

            scores[currentPlayer - 1] += word.Length;

            wordInput.Text = "";
            lastPlacedLetter = (-1, -1);

            // ПРОВЕРКА НА ЗАПОЛНЕНИЕ ВСЕХ ПОЛЕЙ
            if (IsGameFieldFull())
            {
                EndGameWithFullField();
                return; // Важно: завершаем выполнение метода здесь
            }

            // Переход хода
            currentPlayer = currentPlayer == 1 ? 2 : 1;

            // Перезапуск таймера для нового игрока
            if (timedMode && gameStarted)
            {
                StartTurnTimer();
            }

            UpdateUI();

            MessageBox.Show(string.Format("Слово \"{0}\" принято! +{1} очков", word, word.Length));
        }

        // Новый метод: проверка заполнения всех полей
        private bool IsGameFieldFull()
        {
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (gameField[row, col] == '\0')
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        // Новый метод: завершение игры при заполнении всех полей
        private void EndGameWithFullField()
        {
            gameStarted = false;
            StopTurnTimer();

            makeWordButton.Enabled = false;
            confirmLetterButton.Enabled = false;
            letterInput.Enabled = false;
            wordInput.Enabled = false;
            surrenderButton.Enabled = false;

            string winnerName;
            string message;

            if (scores[0] > scores[1])
            {
                winnerName = "Игрок 1";
                message = $"{winnerName} победил!\n\n" +
                         $"Счет:\n" +
                         $"Игрок 1: {scores[0]} очков\n" +
                         $"Игрок 2: {scores[1]} очков\n\n" +
                         $"Все клетки поля заполнены!";
                statusLabel.Text = $"{winnerName} победил!";
                statusLabel.ForeColor = Color.DarkGreen;
            }
            else if (scores[1] > scores[0])
            {
                winnerName = "Игрок 2";
                message = $"{winnerName} победил!\n\n" +
                         $"Счет:\n" +
                         $"Игрок 1: {scores[0]} очков\n" +
                         $"Игрок 2: {scores[1]} очков\n\n" +
                         $"Все клетки поля заполнены!";
                statusLabel.Text = $"{winnerName} победил!";
                statusLabel.ForeColor = Color.DarkGreen;
            }
            else
            {
                message = $"Ничья!\n\n" +
                         $"Счет:\n" +
                         $"Игрок 1: {scores[0]} очков\n" +
                         $"Игрок 2: {scores[1]} очков\n\n" +
                         $"Все клетки поля заполнены!";
                statusLabel.Text = "Ничья!";
                statusLabel.ForeColor = Color.Blue;
            }

            MessageBox.Show(message, "Игра окончена!", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private bool CanFormWord(string word)
        {
            var fieldLetters = new List<char>();
            for (int row = 0; row < 5; row++)
            {
                for (int col = 0; col < 5; col++)
                {
                    if (gameField[row, col] != '\0')
                    {
                        fieldLetters.Add(gameField[row, col]);
                    }
                }
            }

            var wordLetters = word.ToList();
            foreach (char letter in wordLetters)
            {
                if (!fieldLetters.Contains(letter))
                    return false;
            }

            return true;
        }

        private void UpdateUI()
        {
            currentPlayerLabel.Text = string.Format("Текущий игрок: {0}", GetPlayerName(currentPlayer));
            scoreLabel.Text = string.Format("Счет: Игрок 1 - {0}, Игрок 2 - {1}", scores[0], scores[1]);

            if (currentPlayer == 1)
            {
                currentPlayerLabel.ForeColor = Color.DarkGreen;
            }
            else
            {
                currentPlayerLabel.ForeColor = Color.DarkRed;
            }

            // Обновляем подсказку в зависимости от режима
            if (timedMode)
            {
                hintLabel.Text = "На ход дается 2 минуты!";
            }
            else
            {
                hintLabel.Text = "Выберите клетку для буквы";
            }
        }

        private string GetPlayerName(int playerNumber)
        {
            return string.Format("Игрок {0}", playerNumber);
        }

        private void NewGameButton_Click(object sender, EventArgs e)
        {
            StopTurnTimer();
            InitializeGame();
        }

        private void MenuButton_Click(object sender, EventArgs e)
        {
            StopTurnTimer();
            this.Close();
        }

        private void LetterInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void WordInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
            }
        }

        private void WordInput_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                MakeWordButton_Click(sender, e);
            }
        }
    }
}