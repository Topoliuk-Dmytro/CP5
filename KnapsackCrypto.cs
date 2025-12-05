using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace KnapsackCrypto
{
    /// <summary>
    /// Клас для роботи з рюкзачним алгоритмом Меркле-Хеллмана
    /// </summary>
    public class KnapsackCryptoSystem
    {
        // Закритий ключ
        public List<BigInteger> PrivateKey { get; private set; } // Суперзростаюча послідовність B
        public BigInteger M { get; private set; } // m > Σbi
        public BigInteger T { get; private set; } // t ≡ 1 (mod m)
        public BigInteger TInverse { get; private set; } // t^-1 mod m

        // Відкритий ключ
        public List<BigInteger> PublicKey { get; private set; } // Послідовність A

        /// <summary>
        /// Генерація пари ключів (відкритий-закритий)
        /// </summary>
        /// <param name="n">Розмір послідовності</param>
        /// <param name="seed">Початкове значення для генерації</param>
        public void GenerateKeyPair(int n, int seed = 1)
        {
            // Генерація суперзростаючої послідовності
            PrivateKey = new List<BigInteger>();
            BigInteger sum = 0;
            Random rand = new Random(seed);

            for (int i = 0; i < n; i++)
            {
                // Кожен наступний елемент більший за суму попередніх
                BigInteger nextValue = sum + new BigInteger(rand.Next(1, 100)) + 1;
                PrivateKey.Add(nextValue);
                sum += nextValue;
            }

            // Обчислення m (має бути більше суми всіх елементів)
            M = sum + new BigInteger(rand.Next(100, 1000));

            // Генерація t (має бути взаємно простим з m)
            T = GenerateCoprime(M, rand);

            // Обчислення t^-1 mod m
            TInverse = ModInverse(T, M);

            // Генерація відкритого ключа A
            PublicKey = new List<BigInteger>();
            for (int i = 0; i < n; i++)
            {
                BigInteger ai = (PrivateKey[i] * T) % M;
                PublicKey.Add(ai);
            }
        }

        /// <summary>
        /// Генерація пари ключів з заданими параметрами
        /// </summary>
        public void GenerateKeyPair(List<BigInteger> superIncreasingSequence, BigInteger m, BigInteger t)
        {
            PrivateKey = new List<BigInteger>(superIncreasingSequence);
            M = m;
            T = t;

            // Перевірка, що m > Σbi
            BigInteger sum = BigInteger.Zero;
            foreach (var bi in PrivateKey)
            {
                sum += bi;
            }
            if (M <= sum)
            {
                throw new ArgumentException("m повинно бути більше суми всіх елементів суперзростаючої послідовності");
            }

            // Перевірка, що t взаємно просте з m
            if (BigInteger.GreatestCommonDivisor(T, M) != 1)
            {
                throw new ArgumentException("t повинно бути взаємно простим з m");
            }

            // Обчислення t^-1 mod m
            TInverse = ModInverse(T, M);

            // Генерація відкритого ключа A
            PublicKey = new List<BigInteger>();
            for (int i = 0; i < PrivateKey.Count; i++)
            {
                BigInteger ai = (PrivateKey[i] * T) % M;
                PublicKey.Add(ai);
            }
        }

        /// <summary>
        /// Шифрування повідомлення
        /// </summary>
        public List<BigInteger> Encrypt(string message)
        {
            if (PublicKey == null || PublicKey.Count == 0)
            {
                throw new InvalidOperationException("Відкритий ключ не встановлено");
            }

            int n = PublicKey.Count;
            List<BigInteger> ciphertext = new List<BigInteger>();

            // Конвертація повідомлення в байти, потім в бінарну послідовність
            byte[] bytes = System.Text.Encoding.UTF8.GetBytes(message);
            List<bool> binaryBits = new List<bool>();

            foreach (byte b in bytes)
            {
                for (int i = 7; i >= 0; i--)
                {
                    binaryBits.Add((b & (1 << i)) != 0);
                }
            }

            // Розбиття на блоки по n біт
            for (int i = 0; i < binaryBits.Count; i += n)
            {
                BigInteger blockSum = 0;
                for (int j = 0; j < n && (i + j) < binaryBits.Count; j++)
                {
                    if (binaryBits[i + j])
                    {
                        blockSum += PublicKey[j];
                    }
                }
                ciphertext.Add(blockSum);
            }

            return ciphertext;
        }

        /// <summary>
        /// Розшифрування повідомлення
        /// </summary>
        public string Decrypt(List<BigInteger> ciphertext)
        {
            if (PrivateKey == null || PrivateKey.Count == 0 || TInverse == 0)
            {
                throw new InvalidOperationException("Закритий ключ не встановлено");
            }

            int n = PrivateKey.Count;
            List<bool> binaryBits = new List<bool>();

            // Розшифрування кожного блоку
            foreach (BigInteger Ci in ciphertext)
            {
                // Обчислення Ci* = t^-1 * Ci (mod m)
                BigInteger CiStar = (TInverse * Ci) % M;

                // Розв'язання задачі рюкзака для суперзростаючої послідовності
                bool[] blockBits = SolveSuperIncreasingKnapsack(CiStar);
                binaryBits.AddRange(blockBits);
            }

            // Конвертація бінарної послідовності назад в текст
            return BinaryToText(binaryBits);
        }

        /// <summary>
        /// Розв'язання задачі рюкзака для суперзростаючої послідовності
        /// </summary>
        private bool[] SolveSuperIncreasingKnapsack(BigInteger S)
        {
            int n = PrivateKey.Count;
            bool[] result = new bool[n];

            BigInteger remaining = S;
            for (int i = n - 1; i >= 0; i--)
            {
                if (remaining >= PrivateKey[i])
                {
                    result[i] = true;
                    remaining -= PrivateKey[i];
                }
                else
                {
                    result[i] = false;
                }
            }

            return result;
        }

        /// <summary>
        /// Конвертація бінарної послідовності в текст
        /// </summary>
        private string BinaryToText(List<bool> bits)
        {
            List<byte> bytes = new List<byte>();
            for (int i = 0; i < bits.Count; i += 8)
            {
                byte b = 0;
                for (int j = 0; j < 8 && (i + j) < bits.Count; j++)
                {
                    if (bits[i + j])
                    {
                        b |= (byte)(1 << (7 - j));
                    }
                }
                bytes.Add(b);
            }

            // Видалення нульових байтів в кінці (якщо вони є)
            while (bytes.Count > 0 && bytes[bytes.Count - 1] == 0)
            {
                bytes.RemoveAt(bytes.Count - 1);
            }

            return System.Text.Encoding.UTF8.GetString(bytes.ToArray());
        }

        /// <summary>
        /// Генерація числа, взаємно простого з m
        /// </summary>
        private BigInteger GenerateCoprime(BigInteger m, Random rand)
        {
            BigInteger t;
            do
            {
                t = new BigInteger(rand.Next(2, (int)Math.Min(int.MaxValue, (long)m)));
            } while (BigInteger.GreatestCommonDivisor(t, m) != 1);

            return t;
        }

        /// <summary>
        /// Обчислення модульного оберненого (t^-1 mod m) за допомогою розширеного алгоритму Евкліда
        /// </summary>
        private BigInteger ModInverse(BigInteger a, BigInteger m)
        {
            BigInteger m0 = m;
            BigInteger y = 0, x = 1;

            if (m == 1)
                return 0;

            while (a > 1)
            {
                BigInteger q = a / m;
                BigInteger t = m;

                m = a % m;
                a = t;
                t = y;

                y = x - q * y;
                x = t;
            }

            if (x < 0)
                x += m0;

            return x;
        }
    }
}

