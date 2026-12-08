using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KT_CSA_GTAV
{
    public partial class Form1 : Form
    {
        int player = 0;
        public Form1()
        {
            InitializeComponent();
            string videoPath = Path.GetFullPath(@"..\..\..\Képek\gta_loading.mp4.mp4");

            axWindowsMediaPlayer1.URL = videoPath;
            axWindowsMediaPlayer1.uiMode = "none";
            axWindowsMediaPlayer1.Visible = true;
            axWindowsMediaPlayer1.BringToFront();
            axWindowsMediaPlayer1.Location = new Point(0,0);
            timer1.Start();
            int phrases = 1;
            pictureBox1.Visible = false;
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
         
            Application.Exit();
        }

        int seconds = 0;
        private void timer1_Tick(object sender, EventArgs e)
        {
            

            if (axWindowsMediaPlayer1.playState == WMPLib.WMPPlayState.wmppsPlaying)
            {
                if (axWindowsMediaPlayer1.Ctlcontrols.currentPosition >= 92)
                {
                    axWindowsMediaPlayer1.close();
                    axWindowsMediaPlayer1.Visible = false;
                    timer1.Stop();
                }
            }
        }

        private void axWindowsMediaPlayer1_ClickEvent(object sender, AxWMPLib._WMPOCXEvents_ClickEvent e)
        {
            axWindowsMediaPlayer1.close();
            axWindowsMediaPlayer1.Visible = false;
        }

        private void button8_Click(object sender, EventArgs e)
        { 
            player = 1;
            

        }

        private void button10_Click(object sender, EventArgs e)
        {
            player = 2;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            player = 3;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            player = 4;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            player = 5;
        }

        private void button9_Click(object sender, EventArgs e)
        {
            player = 6;
        }

        private void button12_Click(object sender, EventArgs e)
        {
            player = 7;
        }

        private void button13_Click(object sender, EventArgs e)
        {
            player = 8;
        }
    }
}
