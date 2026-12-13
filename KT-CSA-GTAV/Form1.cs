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
        readonly Font fonthover;

        bool nincsadat;

        readonly List<string> nevek = new List<string>(8) { "Dave", "Franklin", "Lamar", "Michael", "Simeon", "Tonya", "Trevor", "Wade" };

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

        public class fegyverek
        {
            public List<int> handguns { get; set; }
            public List<int> machineguns { get; set; }
            public List<int> assultrifles { get; set; }
            public List<int> sniperrifles { get; set; }
            public List<int> melee { get; set; }
            public List<int> shotguns { get; set; }
            public List<int> heavy { get; set; }
            public List<int> thrown { get; set; }
            public fegyverek(List<int> handguns, List<int> machineguns, List<int> assultrifles,
                List<int> sniperrifles, List<int> melee, List<int> shotguns, List<int> heavy,
                List<int> thrown)
            {
                this.handguns = handguns;
                this.machineguns = machineguns;
                this.assultrifles = assultrifles;
                this.sniperrifles = sniperrifles;
                this.melee = melee;
                this.shotguns = shotguns;
                this.heavy = heavy;
                this.thrown = thrown;
            }

        }

        public class itemek
        {
            public List<string> names { get; set; }
            public itemek(List<string> names)
            {
                this.names = names;
                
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
            axWindowsMediaPlayer1.Location = new Point(0, 0);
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
            fonthover = new Font(customFonts.Families[1], 25, FontStyle.Regular);

            buttonMENU.Font = font2;
            buttonSTATS.Font = font2;
            buttonWEAPONS.Font = font2;
            buttonITEMS.Font = font2;
            buttonEXIT.Font = font2;

            buttonMENU.BackColor = Color.FromArgb(191, 100, 140);


            labellevel.Font = fontlevel;
            labelkd.Font = font1;
            d1.Font = font1;
            d2.Font = font1;
            d3.Font = font1;
            d4.Font = font1;
            d5.Font = font1;
            d6.Font = font1;
            d7.Font = font1;
            labelstat2.Font = font2;

            labelleftright.Font = font1;
            labelweapon.Font = font1;

            labelhover.Font = fonthover;

            phrases = 1;

            panelweaponwheel.Visible = false;
            panelweaponwheel.Location = new Point(70, 0);
            panelstat.Visible = false;
            panelstat.Location = new Point(303, 35);
            panelstat2.Visible = false;
            panelstat2.Location = new Point(-296, 0);
            panelitems.Visible = false;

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

            if (player > 0 && phrases != 2)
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

            if (player > 0 && phrases != 3)
            {
                phrases = 3;
                megjelenites(phrases);

                weapons(player);
            }

        }

        private void buttonITEMS_Click(object sender, EventArgs e)
        {

            if (nincsadat)
            {
                nincsadat = false;
                feltoltes();
            }

            if (player > 0 && phrases != 4)
            {
                phrases = 4;
                megjelenites(phrases);

                itemhuha(player);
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

                buttonMENU.BackColor = Color.FromArgb(191, 100, 140);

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

                buttonMENU.BackColor = Color.FromArgb(191, 100, 100);
            }

            if (phrase == 2)
            {
                panelstat.Visible = true;
                panelstat2.Visible = true;

                buttonSTATS.BackColor = Color.FromArgb(191, 100, 140);
            }
            else
            {
                panelstat.Visible = false;
                panelstat2.Visible = false;

                buttonSTATS.BackColor = Color.FromArgb(191, 100, 100);
            }

            if (phrase == 3)
            {
                panelweaponwheel.Visible = true;

                buttonWEAPONS.BackColor = Color.FromArgb(191, 100, 140);

            }
            else
            {
                panelweaponwheel.Visible = false;

                buttonWEAPONS.BackColor = Color.FromArgb(191, 100, 100);
            }

            if (phrase == 4)
            {
                panelitems.Visible = true;
                

                buttonITEMS.BackColor = Color.FromArgb(191, 100, 140);
            }
            else
            {
                panelitems.Visible = false;
                panelhover.Visible = false;

                buttonITEMS.BackColor = Color.FromArgb(191, 100, 100);
            }

        }


        List<adatok> epsteinlist = new List<adatok>(8);

        List<fegyverek> mikulaslista = new List<fegyverek>(8);

        List<itemek> mentalista = new List<itemek>(8);

        Random rnd = new Random();
        private void feltoltes()
        {


            for (int i = 0; i < 8; i++)
            {
                //statok
                int lvl = rnd.Next(1, 500);
                epsteinlist.Insert(i, new adatok(lvl, rnd.Next(1, 30), rnd.Next(lvl / 10, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 20, 51), rnd.Next(lvl / 10, 51), rnd.Next(1, 51), nevek[i]));

                //fegyverek
                List<List<int>> _fegyverek = new List<List<int>>();

                int[] maxWeapons = { 20, 13, 13, 6, 19, 10, 9, 10 };

                for (int j = 0; j < 8; j++)
                {
                    List<int> weapons = new List<int>();

                    int amount = rnd.Next(1, maxWeapons[j] + 1);

                    while (weapons.Count < amount)
                    {
                        int akt = rnd.Next(0, maxWeapons[j]);

                        if (!weapons.Contains(akt))
                        {
                            weapons.Add(akt);
                        }
                    }

                    weapons.Sort();
                    _fegyverek.Add(weapons);

                }

                mikulaslista.Insert(i, new fegyverek(_fegyverek[0], _fegyverek[1], _fegyverek[2], _fegyverek[3], _fegyverek[4], _fegyverek[5], _fegyverek[6], _fegyverek[7]));

                //itemek
                int ennyi = rnd.Next(10, 233);
                List<string> _itemek = new List<string>(ennyi);
                List<int> ezek = new List<int>();
                for (int j = 0; j < ennyi; j++)
                {
                    int akt = rnd.Next(0, 232);
                    if (!ezek.Contains(akt))
                    {
                        _itemek.Add(items[akt]);
                        ezek.Add(akt);
                    }
                }
                mentalista.Insert(i, new itemek(_itemek));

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

            pictureBoxstat2.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\characters\gifek\{epsteinlist[player - 1].name}kebab.gif")); //nagyon fontos hogy kebab a neve
            labelstat2.Text = epsteinlist[player - 1].name;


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

        readonly List<string> _handguns = new List<string>(20) { "AP Pistol", "Ceramic Pistol", "Combat Pistol", "Double-Action Revolver", "Flare Gun", "Heavy Pistol", "Heavy Revolver", "Heavy Revolver MK II", "Marksman Pistol", "Navy Revolver", "Perico Pistol", "Pistol .50", "Pistol", "Pistol MK II", "SNS Pistol", "SNS Pistol MK II", "Stun Gun", "Up-n-Atomizer", "Vintage Pistol", "WM 29 Pistol" };
        readonly List<string> _machineguns = new List<string>(13) { "Assault SMG", "Combat MG", "Combat MG MK II", "Combat PDW", "Gusenberg Sweeper", "Machine Pistol", "MG", "Micro SMG", "Mini SMG", "SMG", "SMG MK II", "Tactical SMG", "Unholy Hellbringer" };
        readonly List<string> _assultrifles = new List<string>(13) { "Advanced Rifle", "Assault Rifle", "Assault Rifle MK II", "Bullpup Rifle", "Bullpup Rifle MK II", "Carbine Rifle", "Carbine Rifle MK II", "Compact Rifle", "Heavy Rifle", "Military Rifle", "Service Carbine", "Special Carbine", "Special Carbine MK II" };
        readonly List<string> _sniperrifles = new List<string>(6) { "Heavy Sniper", "Heavy Sniper MK II", "Marksman Rifle", "Marksman Rifle MK II", "Precision Rifle", "Sniper Rifle" };
        readonly List<string> _melee = new List<string>(19) { "Antique Cavalry Dagger", "Baseball Bat", "Battle Axe", "Broken Bottle", "Candy Cane", "Crowbar", "Fist", "Flashlight", "Golf Club", "Hammer", "Hatchet", "Knife", "Knuckledusters", "Machete", "Nightstick", "Pipe Wrench", "Pool Cue", "Stone Hatchet", "Switchblade" };
        readonly List<string> _shotguns = new List<string>(10) { "Assault Shotgun", "Bullpup Shotgun", "Combat Shotgun", "Double Barrel Shotgun", "Heavy Shotgun", "Musket", "Pump Shotgun", "Pump Shotgun MK II", "Sawed-Off Shotgun", "Sweeper Shotgun" };
        readonly List<string> _heavy = new List<string>(9) { "Compact EMP Launcher", "Compact Grenade Launcher", "Firework Launcher", "Grenade Launcher", "Homing Launcher", "Minigun", "Railgun", "RPG", "Widowmaker" };
        readonly List<string> _thrown = new List<string>(10) { "Baseball", "Flare", "Grenade", "Jerry Can", "Molotov Cocktail", "Pipe Bomb", "Proximity Mine", "Snowball", "Sticky Bomb", "Tear Gas" };
        private void weapons(int player)
        {
            pictureBoxhandguns.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Handguns\{_handguns[mikulaslista[player - 1].handguns[0]]}.png"));
            pictureBoxmachineguns.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Machineguns\{_machineguns[mikulaslista[player - 1].machineguns[0]]}.png"));
            pictureBoxassultrifles.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Assultrifles\{_assultrifles[mikulaslista[player - 1].assultrifles[0]]}.png"));
            pictureBoxsniperrifles.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Sniperrifles\{_sniperrifles[mikulaslista[player - 1].sniperrifles[0]]}.png"));
            pictureBoxmelee.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Melee\{_melee[mikulaslista[player - 1].melee[0]]}.png"));
            pictureBoxshotguns.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Shotguns\{_shotguns[mikulaslista[player - 1].shotguns[0]]}.png"));
            pictureBoxheavy.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Heavy\{_heavy[mikulaslista[player - 1].heavy[0]]}.png"));
            pictureBoxthrown.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\Thrown\{_thrown[mikulaslista[player - 1].thrown[0]]}.png"));

            labelweapon.Visible = false;
            labelleftright.Visible = false;
            pictureBoxleft.Visible = false;
            pictureBoxright.Visible = false;
        }

        int aktiv = 1;

        private void pictureBoxhandguns_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel0.png"));
            kepmegszoveg(aktiv, pictureBoxhandguns, _handguns, mikulaslista[player - 1].handguns, "Handguns");
        }

        private void pictureBoxmachineguns_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel1.png"));
            kepmegszoveg(aktiv, pictureBoxmachineguns, _machineguns, mikulaslista[player - 1].machineguns, "Machineguns");
        }

        private void pictureBoxassultrifles_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel2.png"));
            kepmegszoveg(aktiv, pictureBoxassultrifles, _assultrifles, mikulaslista[player - 1].assultrifles, "Assultrifles");
        }

        private void pictureBoxsniperrifles_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel3.png"));
            kepmegszoveg(aktiv, pictureBoxsniperrifles, _sniperrifles, mikulaslista[player - 1].sniperrifles, "Sniperrifles");
        }

        private void pictureBoxmelee_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel4.png"));
            kepmegszoveg(aktiv, pictureBoxmelee, _melee, mikulaslista[player - 1].melee, "Melee");
        }

        private void pictureBoxshotguns_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel5.png"));
            kepmegszoveg(aktiv, pictureBoxshotguns, _shotguns, mikulaslista[player - 1].shotguns, "Shotguns");
        }

        private void pictureBoxheavy_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel6.png"));
            kepmegszoveg(aktiv, pictureBoxheavy, _heavy, mikulaslista[player - 1].heavy, "Heavy");
        }

        private void pictureBoxthrown_Click(object sender, EventArgs e)
        {
            aktiv = 1;
            panelweaponwheel.BackgroundImage = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\wheel7.png"));
            kepmegszoveg(aktiv, pictureBoxthrown, _thrown, mikulaslista[player - 1].thrown, "Thrown");
        }

        private void pictureBoxleft_Click(object sender, EventArgs e)
        {
            if (aktiv > 1)
            {
                aktiv--;
                kepmegszoveg(aktiv, mentsedelkerlek[1], mentsedelkerlek[2], mentsedelkerlek[3], mentsedelkerlek[4]);
            }
        }

        private void pictureBoxright_Click(object sender, EventArgs e)
        {
            if (aktiv < mentsedelkerlek[3].Count)
            {
                aktiv++;
                kepmegszoveg(aktiv, mentsedelkerlek[1], mentsedelkerlek[2], mentsedelkerlek[3], mentsedelkerlek[4]);
            }
        }
        List<dynamic> mentsedelkerlek;
       
        private void kepmegszoveg(int aktiv, PictureBox pic, List <string> weaponlist, List <int> masik, string weapontype)
        {
            mentsedelkerlek = new List<dynamic> { aktiv, pic, weaponlist, masik, weapontype };

            labelweapon.Text = weaponlist[masik[aktiv - 1]];
            labelleftright.Text = aktiv + " / " + masik.Count.ToString();
            pic.Image = Image.FromFile(Path.GetFullPath($@"..\..\..\Képek\weapons\{weapontype}\{weaponlist[masik[aktiv - 1]]}.png"));

            labelweapon.Visible = true;
            labelleftright.Visible = true;
            pictureBoxleft.Visible = true;
            pictureBoxright.Visible = true;
        }

        List<string> items = new List<string> // disznó képfelismerés listája
            {
                "acetone",
                "adrenaline_shot",
                "advancedlockpick",
                "advancedrepairkit",
                "aluminum",
                "aluminumoxide",
                "ammo_box_empty",
                "angle_grinder",
                "apple",
                "armor",
                "backpack",
                "baking_soda",
                "banana",
                "bandage",
                "bank_card",
                "beer",
                "binoculars",
                "blood_bag",
                "body_camera",
                "bread",
                "breathalyzer",
                "burger",

                "burrito",
                "business_card",
                "camera",
                "candy",
                "car_door",
                "car_hood",
                "car_jack",
                "cartridge_case",
                "cash",
                "cash_roll",
                "cash_stack",
                "casinochips",
                "catalytic_converter",
                "chips_bag",
                "chocolate_bar",
                "cigarette_pack",
                "cleaningkit",
                "cloth",
                "cocaineleaf",
                "coconut_water",
                "coffee",
                "coke_brick",

                "coke_small_brick",
                "cokebaggy",
                "contract_paper",
                "cooked_fish",
                "cookies",
                "copper",
                "copper_wire",
                "corn",
                "crack_baggy",
                "crowbar",
                "crypto_ledger",
                "cryptostick",
                "defibrillator",
                "diamond",
                "diamond_ring",
                "diving_gear",
                "donut",
                "drill",
                "driver_license",
                "drone",
                "drum_magazine",
                "duct_tape",

                "duffel_bag",
                "electronickit",
                "empty_bottle",
                "empty_evidence_bag",
                "empty_weed_bag",
                "energy_drink",
                "evidence_marker",
                "extended_magazine",
                "filled_evidence_bag",
                "fingerprint_scanner",
                "firework",
                "firstaid",
                "fishing_license",
                "fishing_rod",
                "flashlight",
                "flashlight_attachment",
                "gaming_console",
                "garage_remote",
                "gatecrack",
                "gauze",
                "glass",
                "gold_coin",

                "gold_earrings",
                "gold_ore",
                "goldbar",
                "goldchain",
                "golden_watch",
                "gps_tracker",
                "grape",
                "grapejuice",
                "grip_attachment",
                "hacking_device",
                "hammer",
                "handcuffs",
                "harness",
                "heavyarmor",
                "holoscope_attachment",
                "hotdog",
                "house_key",
                "hunting_license",
                "ice_cubes",
                "id_card",
                "ifaks",
                "iron",

                "ironoxide",
                "jerry_can",
                "joint",
                "juice_carton",
                "kurkakola",
                "laptop",
                "largescope_attachment",
                "lawyerpass",
                "leather",
                "lighter",
                "lockpick",
                "medical_report",
                "medkit",
                "megaphone",
                "metalscrap",
                "meth",
                "meth_bag",
                "mg_ammo",
                "milk_carton",
                "milkshake",
                "moneybag",
                "morphine",

                "motel_key",
                "muzzle_brake",
                "nitrous",
                "orange",
                "oxy",
                "oxygen_mask",
                "painkillers",
                "passport",
                "pearl_necklace",
                "phone",
                "pickaxe",
                "pinger",
                "pistol_ammo",
                "pistol_magazine",
                "pizza_slice",
                "plastic",
                "pliers",
                "police_badge",
                "police_flashlight",
                "police_stormram",
                "police_tablet",
                "radio",

                "radioscanner",
                "receipt",
                "repairkit",
                "rifle_ammo",
                "rifle_magazine",
                "rolling_paper",
                "rope",
                "rubber",
                "sandwich",
                "screwdriver",
                "screws",
                "security_card_01",
                "security_card_02",
                "shotgun_ammo",
                "shovel",
                "silver_bar",
                "sim_card",
                "smallscope_attachment",
                "smartwatch",
                "smg_ammo",
                "snp_ammo",
                "soda_bottle",

                "spike_strip",
                "splint",
                "sprunk",
                "steak",
                "steel",
                "stethoscope",
                "stickynote",
                "strawberry",
                "suppressor_attachment",
                "syringe",
                "tablet",
                "taco",
                "taser",
                "tea_cup",
                "tenkgoldchain",
                "thermalscope_attachment",
                "tirerepairkit",
                "tomato",
                "toolbox",
                "tosti",
                "tourniquet",
                "trash_bag",

                "trojan_usb",
                "tunerlaptop",
                "umbrella",
                "usb_drive",
                "veh_armor",
                "veh_brakes",
                "veh_engine",
                "veh_exterior",
                "veh_interior",
                "veh_neons",
                "veh_plates",
                "veh_suspension",
                "veh_tint",
                "veh_transmission",
                "veh_turbo",
                "veh_wheels",
                "veh_xenons",
                "vehicle_key",
                "vehicle_oil",
                "vehicle_remote_key",
                "vodka",
                "water_bottle",

                "weapon_barrel",
                "weapon_trigger",
                "weaponlicense",
                "weed_brick",
                "weed_bud",
                "weed_nutrition",
                "weed_seed",
                "whiskey",
                "wine",
                "wood_plank",
                "wrench",
                "xtcbaggy"
            };

        private void itemhuha(int player)
        {
            flowLayoutPanelitems.Controls.Clear();

            foreach (string item in mentalista[player - 1].names)
            {
                PictureBox pic = new PictureBox();

                pic.Width = 50;
                pic.Height = 50;

                pic.SizeMode = PictureBoxSizeMode.Zoom;
                pic.BorderStyle = BorderStyle.None;
                pic.Margin = new Padding(0);
                pic.Cursor = Cursors.Hand;

                string path = Path.GetFullPath(
                    $@"..\..\..\Képek\items\{item}.png"
                );

                if (File.Exists(path))
                {
                    pic.Image = Image.FromFile(path);
                }

                pic.Tag = item;

                pic.MouseEnter += Item_MouseEnter;
                pic.MouseMove += Item_MouseMove;
                pic.MouseLeave += Item_MouseLeave;

                flowLayoutPanelitems.Controls.Add(pic);
            }
        }

        private void Item_MouseEnter(object sender, EventArgs e)
        {
            PictureBox pic = sender as PictureBox;

            labelhover.Text = pic.Tag.ToString().Replace("_", " ").ToUpper();

            panelhover.Visible = true;
            
            panelhover.BringToFront();
            panelhover.BackColor = Color.Transparent;

            UpdateHoverPosition();
            
        }

        private void Item_MouseMove(object sender, MouseEventArgs e)
        {
            UpdateHoverPosition();
        }

        private void Item_MouseLeave(object sender, EventArgs e)
        {
            panelhover.Visible = false;
        }

        private void UpdateHoverPosition()
        {
            Point mouse = this.PointToClient(Cursor.Position);
            panelhover.Location = new Point(
                mouse.X + 15,
                mouse.Y + 15
            );
        }

    }

}




