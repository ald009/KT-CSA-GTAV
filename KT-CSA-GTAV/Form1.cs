using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KT_CSA_GTAV
{
    public partial class Form1 : Form
    {
        int player = 0;
        int phrases;

        readonly PrivateFontCollection customFonts = new PrivateFontCollection();

        readonly Font font1;
        readonly Font font2;
        readonly Font fontlevel;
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

            string fontPath1 = Path.GetFullPath(@"..\..\..\Fonts\ChaletLondonNineteenSixty.ttf");
            string fontPath2 = Path.GetFullPath(@"..\..\..\Fonts\Pricedown Bl.otf");
            string fontPath3 = Path.GetFullPath(@"..\..\..\Fonts\ChaletComprime-CologneSixty.ttf");

            customFonts.AddFontFile(fontPath1);
            customFonts.AddFontFile(fontPath2);
            customFonts.AddFontFile(fontPath3);
           
            font1 = new Font(customFonts.Families[0], 20, FontStyle.Regular);
            font2 = new Font(customFonts.Families[2], 20, FontStyle.Regular);
            fontlevel = new Font(customFonts.Families[1], 70, FontStyle.Regular);

            buttonMENU.Font = font2;
            buttonSTATS.Font = font2;
            buttonWEAPONS.Font = font2;
            buttonITEMS.Font = font2;
            buttonEXIT.Font = font2;

            labellevel.Font = fontlevel;
            labelkd.Font = font1;

            d1.Font = font1;
            d2.Font = font1;
            d3.Font = font1;
            d4.Font = font1;
            d5.Font = font1;
            d6.Font = font1;
            d7.Font = font1;

            phrases = 1;

            pictureBoxWEAPONWHEEL.Visible = false;
            panelstat.Visible = false;

        }

        private void buttonEXIT_Click(object sender, EventArgs e)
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
            playervalaszt(1);

        }

        private void button10_Click(object sender, EventArgs e)
        {
            playervalaszt(2);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            playervalaszt(3);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            playervalaszt(4);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            playervalaszt(5);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            playervalaszt(6);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            playervalaszt(7);
        }

        private void button13_Click(object sender, EventArgs e)
        {
            playervalaszt(8);
        }

        
        private void playervalaszt(int act)
        {
            player = act;

            Button[] buttons = panel2.Controls.OfType<Button>().Reverse().ToList().ToArray();

            for (int i = 1; i <= 8; i++)
            {
                if (i == act)
                {
                    buttons[i - 1].BackColor = Color.FromArgb(255, 144, 126);
                    buttons[i - 1].FlatAppearance.BorderSize = 1;
                    
                }
                else
                {
                    buttons[i - 1].BackColor = Color.Transparent;
                    buttons[i - 1].FlatAppearance.BorderSize = 0;
                }
            }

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
                panelstat.Visible = true;
                
                
            }
            else
            {
                panelstat.Visible = false;
                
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




