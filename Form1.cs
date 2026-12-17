using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gioco_dellavita
{ 
   
    struct eventi
    {
        public int cani ; public int gatti ; public int casa; public int figli;
    }
    struct casella
    {

    }
    struct player
    {
        public int soldi;
    }

    public partial class Form1 : Form
    {
        Point p1 = new Point();
        Random rnd = new Random(DateTime.Now.Millisecond);

        int dado1 = 0;
        int dado2 = 0;
        int somma = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void btn_dado_Click(object sender, EventArgs e)
        {
            dado1 = rnd.Next(1,7);
            dado2 = rnd.Next(1, 7);
            somma = dado1 + dado2;
            switch (dado1)
            {
<<<<<<< Updated upstream
                case 1: pct_dado1.Image = Properties.Resources.dice1; 
                break;


                case 2: pct_dado1.Image = Properties.Resources.dice2; 
                break;


                case 3: pct_dado1.Image = Properties.Resources.dice3; 
                break;


                case 4: pct_dado1.Image = Properties.Resources.dice4;
                break;


                case 5: pct_dado1.Image = Properties.Resources.dice5; 
                break;


                case 6: pct_dado1.Image = Properties.Resources.dice6; 
                break;
=======
                case 1:
                    pct_dado1.Image = Properties.Resources.dice1;
                    pct_dado2.Image = Properties.Resources.dice1;
                    break;
                case 2:
                    pct_dado1.Image = Properties.Resources.dice2;
                    pct_dado2.Image = Properties.Resources.dice2;
                    break;
                case 3:
                    pct_dado1.Image = Properties.Resources.dice3;
                    pct_dado2.Image = Properties.Resources.dice3;
                    break;
                case 4:
                    pct_dado1.Image = Properties.Resources.dice4;
                    pct_dado2.Image = Properties.Resources.dice4;
                    break;
                case 5:
                    pct_dado1.Image = Properties.Resources.dice5;
                    break;
                case 6:
                    pct_dado1.Image = Properties.Resources.dice6;
                    break;
>>>>>>> Stashed changes
            }

            switch (dado2)
            {
                case 1: pct_dado2.Image = Properties.Resources.dice1; 
                break;

                case 2: pct_dado2.Image = Properties.Resources.dice2; 
                break;

                case 3: pct_dado2.Image = Properties.Resources.dice3; 
                break;


                case 4: pct_dado2.Image = Properties.Resources.dice4; 
                break;


                case 5: pct_dado2.Image = Properties.Resources.dice5;
                break;


                case 6: pct_dado2.Image = Properties.Resources.dice6;
                break;
            }
            pct_dado1.Refresh();
            pct_dado2.Refresh();


            lbl_sommadadi.Text = "la somma dei dadi è:" + somma;
        }
    }
}
