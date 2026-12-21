
using System;
using System.Windows.Forms;

namespace WordCounter
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int CountWords(string sentence)
        {
            string[] words = sentence.Split(
                new char[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            return words.Length;
        }

        private void btnButton_Click(object sender, EventArgs e)
        {
            int count = CountWords(txtInput.Text);
            lblResult.Text = "Word count: " + count;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }
    }
}
