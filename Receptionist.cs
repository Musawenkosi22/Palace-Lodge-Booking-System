using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Receptionist : System.Windows.Forms.Form
    {
        string welcomeText = "Welcome To ";
        int currentIndex = 0;
        bool typingFinished = false;
        DateTime finishTime;
        public Receptionist()
        {
            InitializeComponent();
        }
        

        private void button1_Click(object sender, EventArgs e)
        {
            var mainForm = this.MdiParent as Form1;
            if (mainForm != null)
            {
                mainForm.OpenForm(new MakeBooking());
            }

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            var mainForm = this.MdiParent as Form1;
            if (mainForm != null)
            {
                mainForm.OpenForm(new ViewBooking());
            }
        }

        private void Receptionist_Load(object sender, EventArgs e)
        {
            well.Text = "";
            timerTyping.Interval = 100;
            timerTyping.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
          
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            var mainForm = this.MdiParent as Form1;
            if (mainForm != null)
            {
                mainForm.OpenForm(new Home());
            }
        }

        private void labelWelcome_Click(object sender, EventArgs e)
        {

        }

        private void timerTyping_Tick(object sender, EventArgs e)
        {
            if (!typingFinished)
            {
                if (currentIndex < welcomeText.Length)
                {
                    well.Text += welcomeText[currentIndex];
                    currentIndex++;
                }
                else
                {
                    typingFinished = true;
                    finishTime = DateTime.Now;
                }
            }
            else
            {
                if ((DateTime.Now - finishTime).TotalSeconds >= 3)
                {
                    well.Visible = false;
                    timerTyping.Stop();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
