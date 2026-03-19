using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Labka8
{
    public partial class Form1 : Form
    {
        int speed = 5;
        int dx = 5;
        int dy = 5;
        Random rand = new Random(); 

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
          
            // рух кнопки
            button1.Left += dx;
            button1.Top += dy;

            // відбивання від країв
            if (button1.Left <= 0 || button1.Right >= this.ClientSize.Width)
                dx = -dx;

            if (button1.Top <= 0 || button1.Bottom >= this.ClientSize.Height)
                dy = -dy;
        }

        private void button1_MouseMove(object sender, MouseEventArgs e)
        {
            speed += 1;
            dx = rand.Next(-speed, speed);
            dy = rand.Next(-speed, speed);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Ти мене зловив 😎");
        }
    }
    }

