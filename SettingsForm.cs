using System;
using System.Drawing;
using System.Windows.Forms;

namespace snake_game_068
{
    public enum DifficultyLevel
    {
        Easy,
        Medium,
        Hard
    }
    public partial class SettingsForm : Form
    {
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Button btnFoodColor;
        private Button btnBoardColor;
        private Button btnSnakeColor;
        private Button btnCancel;
        private Button btnOK;
        private CheckBox chkSound;
        private RadioButton rbHard;
        private RadioButton rbMedium;
        private RadioButton rbEasy;
        private Label label1;
        private GroupBox groupBox3;
        public Color SnakeColor { get; private set; }
        public Color BoardColor { get; private set; }
        public Color FoodColor { get; private set; }
        public bool SoundEnabled { get; private set; }
        public DifficultyLevel SelectedLevel { get; private set; }
        public SettingsForm(Color snakeColor, Color boardColor, Color foodColor, bool soundEnabled, DifficultyLevel currentLevel)
        {
            InitializeComponent();
            SnakeColor = snakeColor;
            BoardColor = boardColor;
            FoodColor = foodColor;
            SoundEnabled = soundEnabled;
            SelectedLevel = currentLevel;
            chkSound.Checked = SoundEnabled;
            switch (currentLevel)
            {
                case DifficultyLevel.Easy:
                    rbEasy.Checked = true;
                    break;
                case DifficultyLevel.Medium:
                    rbMedium.Checked = true;
                    break;
                case DifficultyLevel.Hard:
                    rbHard.Checked = true;
                    break;
            }
        }
        private void btnSnakeColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = SnakeColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    SnakeColor = cd.Color;
                    btnSnakeColor.BackColor = SnakeColor;
                }
            }
        }

        private void btnBoardColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = BoardColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    BoardColor = cd.Color;
                    btnBoardColor.BackColor = BoardColor;
                }
            }
        }
        private void btnFoodColor_Click(object sender, EventArgs e)
        {
            using (ColorDialog cd = new ColorDialog())
            {
                cd.Color = FoodColor;
                if (cd.ShowDialog() == DialogResult.OK)
                {
                    FoodColor = cd.Color;
                    btnFoodColor.BackColor = FoodColor;
                }
            }
        }
        private void btnOK_Click(object sender, EventArgs e)
        {
            SoundEnabled = chkSound.Checked;
            if (rbEasy.Checked) SelectedLevel = DifficultyLevel.Easy;
            else if (rbMedium.Checked) SelectedLevel = DifficultyLevel.Medium;
            else if (rbHard.Checked) SelectedLevel = DifficultyLevel.Hard;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnFoodColor = new System.Windows.Forms.Button();
            this.btnBoardColor = new System.Windows.Forms.Button();
            this.btnSnakeColor = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkSound = new System.Windows.Forms.CheckBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.rbHard = new System.Windows.Forms.RadioButton();
            this.rbMedium = new System.Windows.Forms.RadioButton();
            this.rbEasy = new System.Windows.Forms.RadioButton();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnOK = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.btnFoodColor);
            this.groupBox1.Controls.Add(this.btnBoardColor);
            this.groupBox1.Controls.Add(this.btnSnakeColor);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBox1.Location = new System.Drawing.Point(32, 126);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(756, 131);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Change Color:";
            // 
            // btnFoodColor
            // 
            this.btnFoodColor.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnFoodColor.Location = new System.Drawing.Point(509, 61);
            this.btnFoodColor.Name = "btnFoodColor";
            this.btnFoodColor.Size = new System.Drawing.Size(143, 32);
            this.btnFoodColor.TabIndex = 2;
            this.btnFoodColor.Text = "Food Color";
            this.btnFoodColor.UseVisualStyleBackColor = true;
            this.btnFoodColor.Click += new System.EventHandler(this.btnFoodColor_Click);
            // 
            // btnBoardColor
            // 
            this.btnBoardColor.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnBoardColor.Location = new System.Drawing.Point(302, 61);
            this.btnBoardColor.Name = "btnBoardColor";
            this.btnBoardColor.Size = new System.Drawing.Size(134, 32);
            this.btnBoardColor.TabIndex = 1;
            this.btnBoardColor.Text = "Board Color";
            this.btnBoardColor.UseVisualStyleBackColor = true;
            this.btnBoardColor.Click += new System.EventHandler(this.btnBoardColor_Click);
            // 
            // btnSnakeColor
            // 
            this.btnSnakeColor.Location = new System.Drawing.Point(73, 61);
            this.btnSnakeColor.Name = "btnSnakeColor";
            this.btnSnakeColor.Size = new System.Drawing.Size(140, 32);
            this.btnSnakeColor.TabIndex = 0;
            this.btnSnakeColor.Text = "Snake Color";
            this.btnSnakeColor.UseVisualStyleBackColor = true;
            this.btnSnakeColor.Click += new System.EventHandler(this.btnSnakeColor_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.chkSound);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBox2.Location = new System.Drawing.Point(32, 275);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(328, 133);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Additional Features:";
            // 
            // chkSound
            // 
            this.chkSound.AutoSize = true;
            this.chkSound.Location = new System.Drawing.Point(73, 50);
            this.chkSound.Name = "chkSound";
            this.chkSound.Size = new System.Drawing.Size(141, 24);
            this.chkSound.TabIndex = 0;
            this.chkSound.Text = "Enable Sound";
            this.chkSound.UseVisualStyleBackColor = true;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.BackColor = System.Drawing.Color.Transparent;
            this.groupBox3.Controls.Add(this.rbHard);
            this.groupBox3.Controls.Add(this.rbMedium);
            this.groupBox3.Controls.Add(this.rbEasy);
            this.groupBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.ForeColor = System.Drawing.Color.DarkGreen;
            this.groupBox3.Location = new System.Drawing.Point(391, 275);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(397, 133);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Difficulty Level:";
            // 
            // rbHard
            // 
            this.rbHard.AutoSize = true;
            this.rbHard.Location = new System.Drawing.Point(82, 91);
            this.rbHard.Name = "rbHard";
            this.rbHard.Size = new System.Drawing.Size(66, 24);
            this.rbHard.TabIndex = 2;
            this.rbHard.TabStop = true;
            this.rbHard.Text = "Hard";
            this.rbHard.UseVisualStyleBackColor = true;
            // 
            // rbMedium
            // 
            this.rbMedium.AutoSize = true;
            this.rbMedium.Location = new System.Drawing.Point(82, 61);
            this.rbMedium.Name = "rbMedium";
            this.rbMedium.Size = new System.Drawing.Size(89, 24);
            this.rbMedium.TabIndex = 1;
            this.rbMedium.TabStop = true;
            this.rbMedium.Text = "Medium";
            this.rbMedium.UseVisualStyleBackColor = true;
            // 
            // rbEasy
            // 
            this.rbEasy.AutoSize = true;
            this.rbEasy.Location = new System.Drawing.Point(82, 31);
            this.rbEasy.Name = "rbEasy";
            this.rbEasy.Size = new System.Drawing.Size(66, 24);
            this.rbEasy.TabIndex = 0;
            this.rbEasy.TabStop = true;
            this.rbEasy.Text = "Easy";
            this.rbEasy.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            this.btnCancel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCancel.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCancel.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnCancel.Location = new System.Drawing.Point(541, 439);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(90, 33);
            this.btnCancel.TabIndex = 3;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // btnOK
            // 
            this.btnOK.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnOK.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOK.ForeColor = System.Drawing.Color.DarkGreen;
            this.btnOK.Location = new System.Drawing.Point(686, 439);
            this.btnOK.Name = "btnOK";
            this.btnOK.Size = new System.Drawing.Size(102, 33);
            this.btnOK.TabIndex = 4;
            this.btnOK.Text = "OK";
            this.btnOK.UseVisualStyleBackColor = true;
            this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Arial Rounded MT Bold", 20.25F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkGreen;
            this.label1.Location = new System.Drawing.Point(352, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(187, 35);
            this.label1.TabIndex = 5;
            this.label1.Text = "SETTINGS";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // SettingsForm
            // 
            this.BackgroundImage = global::snake_game_068.Properties.Resources.backg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(863, 506);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnOK);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "SettingsForm";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }
    }
}