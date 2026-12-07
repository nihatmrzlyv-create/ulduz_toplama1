using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ulduz_toplama1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random x = new Random();
        Random y = new Random();
        int xal = 0;
        int vaxt = 30;

        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.Visible = false;
            timer1.Interval = 1000;
            timer2.Interval = 800;
        }

        private void button1_Click(object sender, EventArgs e)
        {


            timer1.Start();
            label4.Text = timer1.ToString();
            xal = 0;
            vaxt = 30;
            label2.Text = xal.ToString();
            UlduzuYerlesdir();


            label4.Text = vaxt.ToString();


            button1.Enabled = false;
            pictureBox1.Visible = true;


            timer1.Start();
            timer2.Start();

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            vaxt--;
            label4.Text = vaxt.ToString();
            if (vaxt <= 0)
            {
                timer1.Stop();
                timer2.Stop();
                pictureBox1.Visible = false;
                button1.Enabled = true;
                MessageBox.Show("Oyun bitdi! Yekun xal: " + xal);
            }
        }
        private void UlduzuYerlesdir()
        {
            pictureBox1.Location = new Point(x.Next(0, 753), y.Next(100, 403));
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            UlduzuYerlesdir();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            xal++;

            label2.Text = xal.ToString();
            UlduzuYerlesdir();
            timer2.Stop();
            timer2.Start();
        }
    }
}