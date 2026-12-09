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
        int phrases;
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
            phrases = 1;
            pictureBoxWEAPONWHEEL.Visible = false;
          
        }

        private void button4_Click(object sender, EventArgs e)
        {
         
            Application.Exit();
        }

        #region elejevideo

        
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

        #endregion elejevideo

        #region playererek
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

        #endregion playerek

        #region buttonokszelen
        private void button1MENU_Click(object sender, EventArgs e)
        {
            phrases = 1;
            megjelenites(phrases);
        }

        private void buttonSTATS_Click(object sender, EventArgs e)
        {
            phrases = 2;
            megjelenites(phrases);
            stats(player);

        }

        private void buttonWEAPONS_Click(object sender, EventArgs e)
        {
            phrases = 3;
            megjelenites(phrases);
        }

        private void buttonITEMS_Click(object sender, EventArgs e)
        {
            phrases = 4;
            megjelenites(phrases);
        }

        #endregion


        private void megjelenites(int phrase)
        {
            if (phrase == 1)
            {
                button8.Visible = true;
                button10.Visible = true;
                button5.Visible = true;
                button6.Visible = true;
                button7.Visible = true;
                button9.Visible = true;
                button12.Visible = true;
                button13.Visible = true;

            }
            else
            {
                button8.Visible = false;
                button10.Visible = false;
                button5.Visible = false;
                button6.Visible = false;
                button7.Visible = false;
                button9.Visible = false;
                button12.Visible = false;
                button13.Visible = false;
            }

            if (phrase == 2)
            {
                // Handle STATS phrase
            }
            else
            {
                // Handle other phrases
            }

            if (phrase == 3)
            {
                pictureBoxWEAPONWHEEL.Visible = true;
            }
            else
            {
                pictureBoxWEAPONWHEEL.Visible = false;
            }

            if (phrase == 4)
            {
                // Handle ITEMS phrase
            }
            else
            {
                // Handle other phrases
            }

        }

        private void stats(int player)
        {


        }

    }

}




