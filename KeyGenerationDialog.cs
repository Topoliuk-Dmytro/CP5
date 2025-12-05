using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;

namespace KnapsackCrypto
{
    public partial class KeyGenerationDialog : Form
    {
        public KnapsackCryptoSystem CryptoSystem { get; private set; }

        private TextBox txtSequenceSize;
        private TextBox txtSuperIncreasing;
        private TextBox txtM;
        private TextBox txtT;
        private Button btnGenerateAuto;
        private Button btnGenerateManual;
        private Button btnOK;
        private Button btnCancel;
        private Label lblStatus;

        public KeyGenerationDialog()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Генерація ключів";
            this.Size = new Size(600, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            int yPos = 20;

            // Розмір послідовності
            Label lblSize = new Label
            {
                Text = "Розмір послідовності (n):",
                Location = new Point(20, yPos),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblSize);

            txtSequenceSize = new TextBox
            {
                Location = new Point(230, yPos),
                Size = new Size(100, 20),
                Text = "8"
            };
            this.Controls.Add(txtSequenceSize);

            yPos += 40;

            // Автоматична генерація
            btnGenerateAuto = new Button
            {
                Text = "Автоматична генерація",
                Location = new Point(20, yPos),
                Size = new Size(200, 30)
            };
            btnGenerateAuto.Click += BtnGenerateAuto_Click;
            this.Controls.Add(btnGenerateAuto);

            yPos += 50;

            // Суперзростаюча послідовність
            Label lblSuper = new Label
            {
                Text = "Суперзростаюча послідовність B:",
                Location = new Point(20, yPos),
                Size = new Size(250, 20)
            };
            this.Controls.Add(lblSuper);

            yPos += 25;

            txtSuperIncreasing = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(540, 60),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "1, 3, 6, 13, 27, 52, 105, 210"
            };
            this.Controls.Add(txtSuperIncreasing);

            yPos += 80;

            // M
            Label lblM = new Label
            {
                Text = "m (має бути > Σbi):",
                Location = new Point(20, yPos),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblM);

            txtM = new TextBox
            {
                Location = new Point(230, yPos),
                Size = new Size(330, 20),
                Text = "500"
            };
            this.Controls.Add(txtM);

            yPos += 35;

            // T
            Label lblT = new Label
            {
                Text = "t (взаємно просте з m):",
                Location = new Point(20, yPos),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblT);

            txtT = new TextBox
            {
                Location = new Point(230, yPos),
                Size = new Size(330, 20),
                Text = "31"
            };
            this.Controls.Add(txtT);

            yPos += 50;

            // Ручна генерація
            btnGenerateManual = new Button
            {
                Text = "Генерація з параметрів",
                Location = new Point(20, yPos),
                Size = new Size(200, 30)
            };
            btnGenerateManual.Click += BtnGenerateManual_Click;
            this.Controls.Add(btnGenerateManual);

            yPos += 50;

            // Статус
            lblStatus = new Label
            {
                Text = "",
                Location = new Point(20, yPos),
                Size = new Size(540, 40),
                ForeColor = Color.Blue
            };
            this.Controls.Add(lblStatus);

            yPos += 50;

            // Кнопки
            btnOK = new Button
            {
                Text = "OK",
                Location = new Point(350, yPos),
                Size = new Size(100, 30),
                DialogResult = DialogResult.OK
            };
            btnOK.Click += BtnOK_Click;
            this.Controls.Add(btnOK);

            btnCancel = new Button
            {
                Text = "Скасувати",
                Location = new Point(460, yPos),
                Size = new Size(100, 30),
                DialogResult = DialogResult.Cancel
            };
            this.Controls.Add(btnCancel);
        }

        private void BtnGenerateAuto_Click(object sender, EventArgs e)
        {
            try
            {
                int n = int.Parse(txtSequenceSize.Text);
                if (n < 2 || n > 50)
                {
                    MessageBox.Show("Розмір послідовності повинен бути від 2 до 50", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CryptoSystem = new KnapsackCryptoSystem();
                CryptoSystem.GenerateKeyPair(n);

                // Оновлення полів
                txtSuperIncreasing.Text = string.Join(", ", CryptoSystem.PrivateKey);
                txtM.Text = CryptoSystem.M.ToString();
                txtT.Text = CryptoSystem.T.ToString();

                lblStatus.Text = $"Ключі згенеровано успішно!\nВідкритий ключ: {string.Join(", ", CryptoSystem.PublicKey)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка генерації: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGenerateManual_Click(object sender, EventArgs e)
        {
            try
            {
                // Парсинг суперзростаючої послідовності
                string[] parts = txtSuperIncreasing.Text.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                List<BigInteger> superIncreasing = new List<BigInteger>();
                foreach (string part in parts)
                {
                    superIncreasing.Add(BigInteger.Parse(part.Trim()));
                }

                BigInteger m = BigInteger.Parse(txtM.Text);
                BigInteger t = BigInteger.Parse(txtT.Text);

                CryptoSystem = new KnapsackCryptoSystem();
                CryptoSystem.GenerateKeyPair(superIncreasing, m, t);

                lblStatus.Text = $"Ключі згенеровано успішно!\nВідкритий ключ: {string.Join(", ", CryptoSystem.PublicKey)}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка генерації: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            if (CryptoSystem == null)
            {
                MessageBox.Show("Спочатку згенеруйте ключі!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.DialogResult = DialogResult.None;
            }
        }
    }
}

