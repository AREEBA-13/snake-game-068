using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using WMPLib;

namespace snake_game_068
{
    public partial class Form1 : Form
    {
        private enum FoodType
        {
            Bonus, 
            Fast,  
            Slow   
        }
        private List<Point> snake = new List<Point>();
        private Point normalFood;           
        private Point specialFood;          
        private bool isSpecialActive = false;
        private FoodType currentSpecialType; 
        private int gridCols = 20;
        private int gridRows = 20;
        private int tile = 20;
        private int dirX = 1;
        private int dirY = 0;
        private Random rnd = new Random();
        private int score = 0;
        private int highScore = 0;
        private int grow = 0;
        private WindowsMediaPlayer eatSound;
        private WindowsMediaPlayer gameOverSound;
        private bool soundEnabled = true;
        private Color snakeColor = Color.Black;
        private Color boardColor = Color.DarkKhaki;
        private Color foodColor = Color.Red;
        private DifficultyLevel currentLevel = DifficultyLevel.Easy;
        private bool allowInput = true;
        public Form1()
        {
            InitializeComponent();

            typeof(Panel).InvokeMember("DoubleBuffered",
                System.Reflection.BindingFlags.SetProperty |
                System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,
                null, panelGame, new object[] { true });
            InitializeGame();
            eatSound = new WindowsMediaPlayer();
            gameOverSound = new WindowsMediaPlayer();
            string soundsPath = Application.StartupPath;
            eatSound.settings.autoStart = false;
            gameOverSound.settings.autoStart = false;
            eatSound.URL = System.IO.Path.Combine(soundsPath, "foodeatingSound.mp3");
            gameOverSound.URL = System.IO.Path.Combine(soundsPath, "gameoverSound.mp3");
        }
        private void RecalculateGrid()
        {
            if (panelGame.Width == 0 || panelGame.Height == 0) return;
            gridCols = panelGame.Width / tile;
            gridRows = panelGame.Height / tile;
            panelGame.Invalidate(); 
        }
        private void InitializeGame()
        {
            RecalculateGrid();
            snake.Clear();
            int midX = gridCols / 2;
            int midY = gridRows / 2;
            snake.Add(new Point(midX, midY));
            snake.Add(new Point(midX - 1, midY));
            snake.Add(new Point(midX - 2, midY));
            if (currentLevel == DifficultyLevel.Hard) gameTimer.Interval = 60;
            else gameTimer.Interval = 120;
            SpawnNormalFood();
            isSpecialActive = false;
            foodDespawnTimer.Stop();
            score = 0;
            lblScore.Text = "Score: 0";
            lblHighScore.Text = "High Score: " + highScore;
            lblStartScreen.Visible = true;
            lblGameOver.Visible = false;
            btnRestart.Visible = false;

            panelGame.BackColor = boardColor;
            panelGame.Invalidate();
        }
        private void SpawnNormalFood()
        {
            while (true)
            {
                Point candidate = new Point(rnd.Next(0, gridCols), rnd.Next(0, gridRows));
                bool overlapsSpecial = isSpecialActive && (candidate == specialFood);

                if (!snake.Contains(candidate) && !overlapsSpecial)
                {
                    normalFood = candidate;
                    break;
                }
            }
            if (!isSpecialActive)
            {
                int chance = rnd.Next(0, 100);
                if (chance < 30)
                {
                    SpawnSpecialFood();
                }
            }
        }
        private void SpawnSpecialFood()
        {
            while (true)
            {
                Point candidate = new Point(rnd.Next(0, gridCols), rnd.Next(0, gridRows));
                if (!snake.Contains(candidate) && candidate != normalFood)
                {
                    specialFood = candidate;
                    break;
                }
            }
            int typeChance = rnd.Next(0, 100);
            if (typeChance < 40) currentSpecialType = FoodType.Bonus;
            else if (typeChance < 70) currentSpecialType = FoodType.Fast; 
            else currentSpecialType = FoodType.Slow;

            isSpecialActive = true;
            foodDespawnTimer.Stop();
            foodDespawnTimer.Start(); 
        }
        private void foodDespawnTimer_Tick(object sender, EventArgs e)
        {
            isSpecialActive = false;
            foodDespawnTimer.Stop();
            panelGame.Invalidate();
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            allowInput = true;
            MoveSnake();
        }
        private void MoveSnake()
        {
            Point head = snake[0];
            Point newHead = new Point(head.X + dirX, head.Y + dirY);
            if (currentLevel == DifficultyLevel.Easy)
            {
                if (newHead.X < 0) newHead.X = gridCols - 1;
                else if (newHead.X >= gridCols) newHead.X = 0;
                if (newHead.Y < 0) newHead.Y = gridRows - 1;
                else if (newHead.Y >= gridRows) newHead.Y = 0;
            }
            else
            {
                if (newHead.X < 0 || newHead.Y < 0 || newHead.X >= gridCols || newHead.Y >= gridRows)
                {
                    GameOver();
                    return;
                }
            }
            if (snake.Skip(1).Contains(newHead))
            {
                GameOver();
                return;
            }
            snake.Insert(0, newHead);
            if (newHead == normalFood)
            {
                if (soundEnabled) eatSound.controls.play();
                score += 10;
                grow++;
                lblScore.Text = "Score: " + score;

                SpawnNormalFood();
            }
            else if (isSpecialActive && newHead == specialFood)
            {
                if (soundEnabled) eatSound.controls.play();
                grow++;
                switch (currentSpecialType)
                {
                    case FoodType.Bonus:
                        score += 50;
                        break;
                    case FoodType.Fast:
                        score += 10;
                        int newFast = (int)(gameTimer.Interval * 0.8);
                        if (newFast < 40) newFast = 40;
                        gameTimer.Interval = newFast;
                        break;
                    case FoodType.Slow:
                        score += 10;
                        int newSlow = (int)(gameTimer.Interval * 1.2);
                        if (newSlow > 200) newSlow = 200;
                        gameTimer.Interval = newSlow;
                        break;
                }
                lblScore.Text = "Score: " + score;
                isSpecialActive = false;
                foodDespawnTimer.Stop();
            }
            else
            {
                if (grow > 0) grow--;
                else snake.RemoveAt(snake.Count - 1);
            }

            panelGame.Invalidate();
        }
        private void GameOver()
        {
            gameTimer.Stop();
            foodDespawnTimer.Stop();
            lblGameOver.Text = "GAME OVER\nScore: " + score;
            lblGameOver.Visible = true;
            btnRestart.Visible = true;
            if (score > highScore)
            {
                highScore = score;
                lblHighScore.Text = "High Score: " + highScore;
            }
            if (soundEnabled) gameOverSound.controls.play();
        }
        private void panelGame_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            using (Pen gridPen = new Pen(Color.FromArgb(40, Color.White)))
            {
                for (int i = 0; i <= gridCols; i++)
                {
                    g.DrawLine(gridPen, i * tile, 0, i * tile, gridRows * tile);
                }
                for (int i = 0; i <= gridRows; i++)
                {
                    g.DrawLine(gridPen, 0, i * tile, gridCols * tile, i * tile);
                }
            }
            foreach (Point p in snake)
            {
                using (SolidBrush brush = new SolidBrush(snakeColor))
                    g.FillRectangle(brush, p.X * tile, p.Y * tile, tile, tile);
            }
            using (SolidBrush brush = new SolidBrush(foodColor))
                g.FillEllipse(brush, normalFood.X * tile, normalFood.Y * tile, tile, tile);
            if (isSpecialActive)
            {
                Brush specialBrush = Brushes.Gold;
                switch (currentSpecialType)
                {
                    case FoodType.Bonus:
                        specialBrush = Brushes.Gold;
                        g.FillRectangle(specialBrush, specialFood.X * tile, specialFood.Y * tile, tile, tile);
                        break;
                    case FoodType.Fast:
                        specialBrush = Brushes.Blue;
                        g.FillRectangle(specialBrush, specialFood.X * tile, specialFood.Y * tile, tile, tile);
                        break;
                    case FoodType.Slow:
                        specialBrush = Brushes.Purple;
                        g.FillRectangle(specialBrush, specialFood.X * tile, specialFood.Y * tile, tile, tile);
                        break;
                }
            }
        }
        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Space)
            {
                if (lblGameOver.Visible || lblStartScreen.Visible) return;
                if (gameTimer.Enabled)
                {
                    gameTimer.Stop(); 
                }
                else
                {
                    gameTimer.Start();
                }
                e.SuppressKeyPress = true;
                return;
            }
            if (!gameTimer.Enabled) return;
            if (!allowInput) return;

            switch (e.KeyCode)
            {
                case Keys.Left:
                    if (dirX != 1) { dirX = -1; dirY = 0; allowInput = false; }
                    break;
                case Keys.Right:
                    if (dirX != -1) { dirX = 1; dirY = 0; allowInput = false; }
                    break;
                case Keys.Up:
                    if (dirY != 1) { dirX = 0; dirY = -1; allowInput = false; }
                    break;
                case Keys.Down:
                    if (dirY != -1) { dirX = 0; dirY = 1; allowInput = false; }
                    break;
            }
        }
        private void btnStart_Click(object sender, EventArgs e)
        {
            lblStartScreen.Visible = false;
            panelGame.Focus();
            gameTimer.Start();
        }
        private void btnPause_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            foodDespawnTimer.Stop();
        }
        private void btnResume_Click(object sender, EventArgs e)
        {
            panelGame.Focus();
            gameTimer.Start();
            if (isSpecialActive) foodDespawnTimer.Start();
        }
        private void btnRestart_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            InitializeGame();
            dirX = 1; dirY = 0;
            panelGame.Focus();
            gameTimer.Start();
        }
        private void btnSettings_Click(object sender, EventArgs e)
        {
            gameTimer.Stop();
            foodDespawnTimer.Stop();
            SettingsForm sf = new SettingsForm(snakeColor, boardColor, foodColor, soundEnabled, currentLevel);
            if (sf.ShowDialog() == DialogResult.OK)
            {
                snakeColor = sf.SnakeColor;
                boardColor = sf.BoardColor;
                foodColor = sf.FoodColor;
                soundEnabled = sf.SoundEnabled;
                currentLevel = sf.SelectedLevel;
                if (currentLevel == DifficultyLevel.Hard) gameTimer.Interval = 60;
                else gameTimer.Interval = 120;

                panelGame.BackColor = boardColor;
                panelGame.Invalidate();
            }
            panelGame.Focus();
        }
        private void panelGame_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Up:
                case Keys.Down:
                case Keys.Left:
                case Keys.Right:
                    e.IsInputKey = true;
                    break;
            }
        }
        private void Form1_Resize(object sender, EventArgs e)
        {
            RecalculateGrid();
        }
    }
}