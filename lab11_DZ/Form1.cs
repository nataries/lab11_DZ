using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab11_DZ
{
    public partial class Form1 : Form
    {
        string[] words = { "яблоко", "слива", "груша", "виноград", "малина", "клубника", "банан", "мандарин" };
        Random random = new Random();
        string currentWord;
        int correct = 0;
        int wrong = 0;
        public Form1()
        {
            InitializeComponent();
            NewWord();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Contains("\r"))
            {
                string input = textBox1.Text.Replace("\r", "").Replace("\n", "");
                if (input == currentWord)
                {
                    correct++;
                }
                else
                {
                    wrong++;
                }
                labelCorrect.Text = "Правильных слов: " + correct;
                labelWrong.Text = "Неправильных слов: " + wrong;
                textBox1.Clear();
                NewWord();
            }
        }
        void NewWord()
        {
            currentWord = words[random.Next(words.Length)];
            labelWord.Text = currentWord;
        }
    }
}
