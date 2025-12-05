using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Windows.Forms;

namespace KnapsackCrypto
{
    public partial class MainForm : Form
    {
        private KnapsackCryptoSystem cryptoSystem;
        private Button btnGenerateKeys;
        private Button btnEncrypt;
        private Button btnDecrypt;
        private TextBox txtPlainText;
        private TextBox txtCipherText;
        private TextBox txtDecryptedText;
        private Label lblPublicKey;
        private Label lblPrivateKey;
        private Button btnTest;

        public MainForm()
        {
            InitializeComponent();
            cryptoSystem = null;
        }

        private void InitializeComponent()
        {
            this.Text = "Система шифрування на основі задачі рюкзака";
            this.Size = new Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;

            int yPos = 20;

            // Кнопка генерації ключів
            btnGenerateKeys = new Button
            {
                Text = "Генерація ключів",
                Location = new Point(20, yPos),
                Size = new Size(150, 30)
            };
            btnGenerateKeys.Click += BtnGenerateKeys_Click;
            this.Controls.Add(btnGenerateKeys);

            yPos += 50;

            // Відкритий ключ
            Label lblPubKeyTitle = new Label
            {
                Text = "Відкритий ключ (A):",
                Location = new Point(20, yPos),
                Size = new Size(150, 20)
            };
            this.Controls.Add(lblPubKeyTitle);

            lblPublicKey = new Label
            {
                Text = "Не встановлено",
                Location = new Point(180, yPos),
                Size = new Size(580, 20),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblPublicKey);

            yPos += 30;

            // Закритий ключ
            Label lblPrivKeyTitle = new Label
            {
                Text = "Закритий ключ (B, m, t):",
                Location = new Point(20, yPos),
                Size = new Size(150, 20)
            };
            this.Controls.Add(lblPrivKeyTitle);

            lblPrivateKey = new Label
            {
                Text = "Не встановлено",
                Location = new Point(180, yPos),
                Size = new Size(580, 40),
                ForeColor = Color.Gray
            };
            this.Controls.Add(lblPrivateKey);

            yPos += 60;

            // Роздільник
            Label separator = new Label
            {
                Text = "─────────────────────────────────────────────────────────",
                Location = new Point(20, yPos),
                Size = new Size(740, 20)
            };
            this.Controls.Add(separator);

            yPos += 30;

            // Вхідний текст
            Label lblPlain = new Label
            {
                Text = "Вхідне повідомлення:",
                Location = new Point(20, yPos),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblPlain);

            yPos += 25;

            txtPlainText = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(740, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Text = "Hello, World!"
            };
            this.Controls.Add(txtPlainText);

            yPos += 100;

            // Кнопка шифрування
            btnEncrypt = new Button
            {
                Text = "Зашифрувати",
                Location = new Point(20, yPos),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnEncrypt.Click += BtnEncrypt_Click;
            this.Controls.Add(btnEncrypt);

            yPos += 50;

            // Шифротекст
            Label lblCipher = new Label
            {
                Text = "Шифротекст:",
                Location = new Point(20, yPos),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblCipher);

            yPos += 25;

            txtCipherText = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(740, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };
            this.Controls.Add(txtCipherText);

            yPos += 100;

            // Кнопка розшифрування
            btnDecrypt = new Button
            {
                Text = "Розшифрувати",
                Location = new Point(20, yPos),
                Size = new Size(150, 30),
                Enabled = false
            };
            btnDecrypt.Click += BtnDecrypt_Click;
            this.Controls.Add(btnDecrypt);

            yPos += 50;

            // Розшифрований текст
            Label lblDecrypted = new Label
            {
                Text = "Розшифроване повідомлення:",
                Location = new Point(20, yPos),
                Size = new Size(200, 20)
            };
            this.Controls.Add(lblDecrypted);

            yPos += 25;

            txtDecryptedText = new TextBox
            {
                Location = new Point(20, yPos),
                Size = new Size(740, 80),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true
            };
            this.Controls.Add(txtDecryptedText);

            yPos += 100;

            // Кнопка тестування
            btnTest = new Button
            {
                Text = "Тестовий приклад",
                Location = new Point(200, yPos),
                Size = new Size(150, 30)
            };
            btnTest.Click += BtnTest_Click;
            this.Controls.Add(btnTest);
        }

        private void BtnGenerateKeys_Click(object sender, EventArgs e)
        {
            KeyGenerationDialog dialog = new KeyGenerationDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                cryptoSystem = dialog.CryptoSystem;
                UpdateKeyLabels();
                btnEncrypt.Enabled = true;
                btnDecrypt.Enabled = true;
                MessageBox.Show("Ключі успішно згенеровано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void UpdateKeyLabels()
        {
            if (cryptoSystem != null)
            {
                lblPublicKey.Text = string.Join(", ", cryptoSystem.PublicKey);
                lblPublicKey.ForeColor = Color.Black;

                string privateKeyInfo = $"B: [{string.Join(", ", cryptoSystem.PrivateKey)}]\nm: {cryptoSystem.M}, t: {cryptoSystem.T}, t^-1: {cryptoSystem.TInverse}";
                lblPrivateKey.Text = privateKeyInfo;
                lblPrivateKey.ForeColor = Color.Black;
            }
        }

        private void BtnEncrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (cryptoSystem == null)
                {
                    MessageBox.Show("Спочатку згенеруйте ключі!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string plainText = txtPlainText.Text;
                if (string.IsNullOrEmpty(plainText))
                {
                    MessageBox.Show("Введіть текст для шифрування!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                List<BigInteger> ciphertext = cryptoSystem.Encrypt(plainText);
                txtCipherText.Text = string.Join("; ", ciphertext);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка шифрування: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDecrypt_Click(object sender, EventArgs e)
        {
            try
            {
                if (cryptoSystem == null)
                {
                    MessageBox.Show("Спочатку згенеруйте ключі!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string cipherTextStr = txtCipherText.Text;
                if (string.IsNullOrEmpty(cipherTextStr))
                {
                    MessageBox.Show("Введіть шифротекст для розшифрування!", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Парсинг шифротексту
                string[] parts = cipherTextStr.Split(new[] { ';', ',' }, StringSplitOptions.RemoveEmptyEntries);
                List<BigInteger> ciphertext = new List<BigInteger>();
                foreach (string part in parts)
                {
                    ciphertext.Add(BigInteger.Parse(part.Trim()));
                }

                string decrypted = cryptoSystem.Decrypt(ciphertext);
                txtDecryptedText.Text = decrypted;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка розшифрування: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnTest_Click(object sender, EventArgs e)
        {
            // Тестовий приклад з документації
            try
            {
                // Приклад: суперзростаюча послідовність {1, 3, 6, 13, 27, 52}
                List<BigInteger> testSequence = new List<BigInteger> { 1, 3, 6, 13, 27, 52, 105, 210 };
                BigInteger testM = new BigInteger(500);
                BigInteger testT = new BigInteger(31);

                cryptoSystem = new KnapsackCryptoSystem();
                cryptoSystem.GenerateKeyPair(testSequence, testM, testT);

                UpdateKeyLabels();
                btnEncrypt.Enabled = true;
                btnDecrypt.Enabled = true;

                // Тестове повідомлення
                string testMessage = "Test";
                txtPlainText.Text = testMessage;

                // Шифрування
                List<BigInteger> ciphertext = cryptoSystem.Encrypt(testMessage);
                txtCipherText.Text = string.Join("; ", ciphertext);

                // Розшифрування
                string decrypted = cryptoSystem.Decrypt(ciphertext);
                txtDecryptedText.Text = decrypted;

                // Перевірка
                if (decrypted == testMessage)
                {
                    MessageBox.Show("Тест пройдено успішно! Повідомлення правильно зашифровано та розшифровано.", 
                        "Тест", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Тест не пройдено!\nОригінал: {testMessage}\nРозшифровано: {decrypted}", 
                        "Помилка тесту", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка тесту: {ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

