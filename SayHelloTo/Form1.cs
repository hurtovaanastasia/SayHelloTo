using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SayHelloTo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SayHelloTo(string name)
        {
            labelResult.Text = $"Hello, {name}!";
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void buttonGreet_Click_1(object sender, EventArgs e)
        { 
            string userName = textBoxName.Text.Trim();

            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Пожалуйста, введите имя!", "Предупреждение");
                return;
            }

            SayHelloTo(userName);
        }
    }
}