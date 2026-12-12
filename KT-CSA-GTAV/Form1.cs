using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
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

        readonly PrivateFontCollection customFonts = new PrivateFontCollection();

        readonly Font font1;
        readonly Font font2;
        readonly Font fontlevel;

        bool nincsadat;

        List <string> nevek = new List<string>(8) { "Dave", "Franklin", "Lamar", "Michael", "Simeon", "Tonya", "Trevor", "Wade" };

        public class adatok
        {
            public int level { get; set; }
            public int kd { get; set; }
            public int stamina { get; set; }
            public int strength { get; set; }
            public int shooting { get; set; }
            public int stealth { get; set; }
            public int flying { get; set; }
            public int driving { get; set; }
            public int mentalstate { get; set; }

            public string name { get; set; }

            public adatok(int level, int kd, int stamina, int strength,
                int shooting, int stealth, int flying, int driving, int mentalstate, string name)
            {
                this.level = level;
                this.kd = kd;
                this.stamina = stamina;
                this.strength = strength;
                this.shooting = shooting;
                this.stealth = stealth;
                this.flying = flying;
                this.driving = driving;
                this.mentalstate = mentalstate;
                this.name = name;
            }
        }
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

            labelleftright.Font = font1;
            labelweapon.Font = font1;

            phrases = 1;

            panelweaponwheel.Visible = false;
            panelstat.Visible = false;

            nincsadat = true;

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

            if (nincsadat)
            {
                nincsadat = false;
                feltoltes();
            }

            if (player > 0)
            {
                phrases = 2;
                megjelenites(phrases);
                stats(player);
            }

            
        }

        private void buttonWEAPONS_Click(object sender, EventArgs e)
        {

            if (nincsadat)
            {
                nincsadat = false;
                feltoltes();
            }

            if (player > 0)
            {
                phrases = 3;
                megjelenites(phrases);
            }
            
        }

        private void buttonITEMS_Click(object sender, EventArgs e)
        {

            if (nincsadat)
            {
                nincsadat = false;
                feltoltes();
            }

            if (player > 0)
            {
                phrases = 4;
                megjelenites(phrases);
            }
            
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
                panelweaponwheel.Visible = true;
                
            }
            else
            {
                panelweaponwheel.Visible = false;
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


        List<adatok> epsteinlist = new List<adatok>(8);

        Random rnd = new Random();
        private void feltoltes()
        {
            

            for (int i = 1; i <= 8; i++)
            {
                int lvl = rnd.Next(1, 500);
                epsteinlist.Insert(i - 1, new adatok(lvl, rnd.Next(1, 30), rnd.Next(lvl/10, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 10, 51), rnd.Next(1, 51), nevek[i - 1]));
            }
        }

        readonly List<string> f1 = new List<string>(5) { "Lethargic", "Out of Shape", "Healthy", "Athlete", "Tri-Athlete" };
        readonly List<string> f2 = new List<string>(5) { "Untrained", "Spray-and-Pray", "Police Training", "Military Training", "Dead-Eye" };
        readonly List<string> f3 = new List<string>(5) { "Fragile", "Weak", "Average", "Tough", "Bodybuilder" };
        readonly List<string> f4 = new List<string>(5) { "Clumsy", "Loud", "Sneaky", "Hunter", "Ninja" };
        readonly List<string> f5 = new List<string>(5) { "Dangerous", "RC Pilot", "Commercial Pilot", "Fighter Pilot", "Ace" };
        readonly List<string> f6 = new List<string>(5) { "Unlicensed", "Sunday Driver", "Commuter", "Street Racer", "Pro-Racer" };
        readonly List<string> f7 = new List<string>(5) { "Normal", "Unstable", "Deranged", "Maniac", "Psychopath" };
        private void stats(int player)
        {
            labellevel.Text = epsteinlist[player - 1].level.ToString(); 
            labelkd.Text = Convert.ToDouble(epsteinlist[player - 1].kd / 10.0).ToString("0.0").Replace(",", ".");

            s(s1, epsteinlist[player - 1].stamina);
            s(s2, epsteinlist[player - 1].strength);
            s(s3, epsteinlist[player - 1].shooting);
            s(s4, epsteinlist[player - 1].stealth);
            s(s5, epsteinlist[player - 1].flying);
            s(s6, epsteinlist[player - 1].driving);
            s(s7, epsteinlist[player - 1].mentalstate);

            d(d1, epsteinlist[player - 1].stamina, f1);
            d(d2, epsteinlist[player - 1].strength, f2);
            d(d3, epsteinlist[player - 1].shooting, f3);
            d(d4, epsteinlist[player - 1].stealth, f4);
            d(d5, epsteinlist[player - 1].flying, f5);
            d(d6, epsteinlist[player - 1].driving, f6);
            d(d7, epsteinlist[player - 1].mentalstate, f7);

            void s(PictureBox ki, int mennyi)
            {
                string path;
                if (mennyi < 5)
                    path = @"..\..\..\Képek\stats\00.png";
                else if (mennyi < 10)
                    path = @"..\..\..\Képek\stats\05.png";
                else if (mennyi < 15)
                    path = @"..\..\..\Képek\stats\10.png";
                else if (mennyi < 20)
                    path = @"..\..\..\Képek\stats\15.png";
                else if (mennyi < 25)
                    path = @"..\..\..\Képek\stats\20.png";
                else if (mennyi < 30)
                    path = @"..\..\..\Képek\stats\25.png";
                else if (mennyi < 35)
                    path = @"..\..\..\Képek\stats\30.png";
                else if (mennyi < 40)
                    path = @"..\..\..\Képek\stats\35.png";
                else if (mennyi < 45)
                    path = @"..\..\..\Képek\stats\40.png";
                else if (mennyi < 50)
                    path = @"..\..\..\Képek\stats\45.png";
                else
                    path = @"..\..\..\Képek\stats\50.png";

                ki.Image = Image.FromFile(Path.GetFullPath(path));


            }

            void d(Label ki, int mennyi, List<string> f)
            {
                if (mennyi < 10)
                    ki.Text = f[0];
                else if (mennyi < 20)
                    ki.Text = f[1];
                else if (mennyi < 30)
                    ki.Text = f[2];
                else if (mennyi < 40)
                    ki.Text = f[3];
                else
                    ki.Text = f[4];
            }
        }

        

    }

}




