using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppCalculEnfant
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Parcourir tous les contrôles du formulaire et attacher les événements aux boutons
            this.Cursor = Cursors.Hand;
            foreach (Control control in this.Controls)
            {
                if (control is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.MouseEnter += new EventHandler(Button_MouseEnter);
                    btn.MouseLeave += new EventHandler(Button_MouseLeave);
                }
            }
            btnRp1.MouseEnter += new EventHandler(Button_MouseEnter);
            btnRp1.MouseLeave += new EventHandler(Button_MouseLeave);
            btnRp2.MouseEnter += new EventHandler(Button_MouseEnter);
            btnRp2.MouseLeave += new EventHandler(Button_MouseLeave);
            btnRp3.MouseEnter += new EventHandler(Button_MouseEnter);
            btnRp3.MouseLeave += new EventHandler(Button_MouseLeave);
            btnItvl9.MouseEnter += new EventHandler(Button_MouseEnter);
            btnItvl9.MouseLeave += new EventHandler(Button_MouseLeave);
            btnItvl19.MouseEnter += new EventHandler(Button_MouseEnter);
            btnItvl19.MouseLeave += new EventHandler(Button_MouseLeave);
            btnItvl49.MouseEnter += new EventHandler(Button_MouseEnter);
            btnItvl49.MouseLeave += new EventHandler(Button_MouseLeave);
            btnItvl99.MouseEnter += new EventHandler(Button_MouseEnter);
            btnItvl99.MouseLeave += new EventHandler(Button_MouseLeave);
            btn1.MouseEnter += new EventHandler(Button_MouseEnter);
            btn1.MouseLeave += new EventHandler(Button_MouseLeave);
            btn2.MouseEnter += new EventHandler(Button_MouseEnter);
            btn2.MouseLeave += new EventHandler(Button_MouseLeave);
            btn3.MouseEnter += new EventHandler(Button_MouseEnter);
            btn3.MouseLeave += new EventHandler(Button_MouseLeave);


        }
        string operation = "0";
        int nb1 = 0;
        int nb2 = 0;
        double mvR1 = 0;
        double mvR2 = 0;
        int ItvlMin = 1;
        int ItvlMax = 0;
        int reponse = 0;
        int position = 0;
        int pourcentage = 0;                // Initialisation des variables
        int nbR = 0;
        int nbR1 = 0;
        int cptBr = 0;
        int cptMr = 0;
        int cptQ = 0;
        int temp = 0;
        int rdmPhrase = 0;
        Random Rdm = new Random();      // Creation d'une classe random 
        string[] encouragements = {
            "Bravo, tu as vraiment bien réfléchi !",
            "Super, tu es un vrai champion des maths !",
            "Excellent travail, je suis fier de toi !",
            "Tu es un vrai génie des chiffres !",
            "Quelle performance ! Continue comme ça !",
            "Magnifique, tu progresses à une vitesse incroyable !",
            "C’est impressionnant, tu es trop fort(e) !",
            "Tu as super bien géré ce calcul, félicitations !",
            "Fantastique, tu as des talents mathématiques incroyables !",
            "Bravo pour ton esprit logique, c’est impressionnant !",
            "Bien joué, tu es allé(e) au bout et tu y es arrivé(e) !",
            "Waouh, tu as tout compris comme un(e) pro !",                           // Liste de phrase en cas de bonne réponse
            "Génial, tu as un vrai talent pour ça !",
            "Chapeau, c’était une excellente démonstration de logique !",
            "Félicitations, c’est du très beau travail !",
            "Tu peux être très fier/fière de toi, c’est parfait !",
            "Trop bien ! Tu es vraiment doué(e) !",
            "Bravo ! Tu n’as rien lâché et ça a payé !",
            "Excellent effort, tu deviens de plus en plus fort(e) !",
            "C’était parfait, tu es un(e) vrai(e) expert(e) des maths !" };

        string[] mauvaiseReponse = {
            "Ne t'inquiète pas, la prochaine fois tu y arriveras !",
            "C'est en essayant qu'on progresse, continue !",
            "Pas grave, tu peux toujours réessayer !",
            "C'est une erreur, mais tu apprends à chaque fois !",
            "Ce n'est pas la bonne réponse, mais ne perds pas courage !",
            "Rappelle-toi : l'erreur est humaine et normale !",
            "Une tentative ratée est une étape vers le succès !",
            "Tu es sur la bonne voie, continue d'essayer !",
            "Ce n'est pas facile, mais je sais que tu peux le faire !",
            "Reprends ton souffle et réessaye, tu vas réussir !",
            "Essayer encore et encore, c'est ça être persévérant !",                // Liste de phrase en cas de mauvaise réponse
            "Cela arrive à tout le monde, l'important est de continuer !",
            "Prends ton temps et réfléchis, tu trouveras la solution !",
            "Une erreur n'est jamais un échec tant que tu apprends !",
            "Bien essayé, tu es en train de progresser !",
            "Chaque erreur te rend plus fort(e) et plus compétent(e) !",
            "Courage, même les grands mathématiciens se trompent !",
            "Ressaye avec calme, tu peux y arriver !",
            "Ce n'était pas la bonne réponse, mais ne te décourage pas !",
            "L'important est de ne pas abandonner, continue !"
        };

        private int position1(int taille)
        {
            return ((833 - taille)/2);              // Calcul afin de pouvoir centrer le texte en fonction de sa largeur
        }

        private void Jouer()
        {
            nb1 = Rdm.Next(ItvlMin, ItvlMax);
            nb2 = Rdm.Next(ItvlMin, ItvlMax);
            rdmPhrase = Rdm.Next(0,19);             // Aléatoire des phrases
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            button1.Visible = false;
            cptQ++;
            label2.Text = "n°" + cptQ;              // Affichage du numéro de la question



            while (operation == "-" && nb1 < nb2)
            {
                temp = nb1;
                nb1 = nb2;                          // Gestion des soustractions afin qu'il y est des resultats négatifs
                nb2 = temp;
            }
            lblNb1.Text = nb1.ToString();           // Transforme nb initialement (int) en (string)
            lblNb2.Text = nb2.ToString();
            lblOperation.Text = operation;          // Rentre l'operation générer dans le texte


            if (operation == "+")
            {
                reponse = nb1 + nb2;                // Calcul de la bonne réponse si addition est selectionné
            }
            else if (operation == "-")
            {
                reponse = nb1 - nb2;                // Calcul de la bonne réponse si soustraction est selectionné
            }
            else if (operation == "*")
            {
                reponse = nb1 * nb2;                // Calcul de la bonne réponse si multiplication est selectionné
            }

            do
            {
                nbR = Rdm.Next(1, 2);
                pourcentage = Rdm.Next(-10, 10);
                if (nbR == 1)
                {
                    mvR1 = reponse + pourcentage;   
                }                                       // Création de la première mauvaise réponse
                else
                {
                    mvR1 = reponse - pourcentage;
                }
            } while (mvR1 < 0 || mvR1 == reponse);

            do
            {
                nbR1 = Rdm.Next(1, 2);
                if (nbR1 == 1)
                {
                    pourcentage = Rdm.Next(-10, 10);
                    mvR2 = reponse + pourcentage;          // Création de la deuxieme mauvaise réponse
                }
                else
                {
                    mvR2 = reponse - pourcentage;
                }
            } while (mvR2 < 0 || mvR2 == reponse || mvR2 == mvR1);

            position = Rdm.Next(1,3);               // Génère aléatoirement la position de la bonne réponse 
            if (position == 1)
            {
                btnRp1.Text = reponse.ToString();
                btnRp2.Text = mvR1.ToString();      // Répartition de l'emplacements des réponses si la bonne réponse est dans le premier bouton
                btnRp3.Text = mvR2.ToString();
            }
            else if(position == 2)
            {
                btnRp2.Text = reponse.ToString();
                btnRp1.Text = mvR1.ToString();      // Répartition de l'emplacements des réponses si la bonne réponse est dans le deuxieme bouton
                btnRp3.Text = mvR2.ToString();
            }
            else if (position == 3)
            {
                btnRp3.Text = reponse.ToString();
                btnRp1.Text = mvR1.ToString();      // Répartition de l'emplacements des réponses si la bonne réponse est dans le troisieme bouton
                btnRp2.Text = mvR2.ToString();
            }
            if ((cptBr + cptMr) == 10)
            {
                pnlNb.Visible = false;
                pnlRp.Visible = false;
                label1. Visible = false;
                label2.Visible = false;                 // Arret de la partie arrivé à 10 question
                button1.Visible = true;                  
                btnRejouer.Visible = true;
                lblPourcentage.Text = "Votre score est : " + cptBr + " / 10";
                lblPourcentage.Visible = true;
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            operation = "+";
            lblOperation.Text = operation;   // définition de l'operation en fonction du choix
            pnlOperation.Visible = false;
            pnlItvl.Visible = true;         // Affichage des intervales
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            operation = "-";
            lblOperation.Text = operation;    // définition de l'operation en fonction du choix
            pnlOperation.Visible = false;
            pnlItvl.Visible = true;           // Affichage des intervales
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            operation = "*";
            lblOperation.Text = operation;      // définition de l'operation en fonction du choix
            pnlOperation.Visible = false;
            pnlItvl.Visible = true;            // Affichage des intervales
        }

        private void btnItvl9_Click(object sender, EventArgs e)
        {
            ItvlMax = 9;                    // Initialise l'intervale à 9
            pnlItvl.Visible=false;
            pnlNb.Visible=true;
            pnlRp.Visible = true;           // Affichage des réponses
            label1.Visible = true;
            label2.Visible = true;
            Jouer();
        }

        private void btnItvl19_Click(object sender, EventArgs e)
        {
            ItvlMax = 19;                   // Initialise l'intervale à 19
            pnlItvl.Visible = false;
            pnlNb.Visible = true;
            pnlRp.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            Jouer();
        }

        private void btnItvl49_Click(object sender, EventArgs e)
        {
            ItvlMax = 49;                    // Initialise l'intervale à 49
            pnlItvl.Visible = false;
            pnlNb.Visible = true;
            pnlRp.Visible = true;            // Affichage des réponses
            label1.Visible = true;
            label2.Visible = true;
            Jouer();
        }

        private void btnItvl99_Click(object sender, EventArgs e)
        {
            ItvlMax = 99;                    // Initialise l'intervale à 99
            pnlItvl.Visible = false;
            pnlNb.Visible = true;
            pnlRp.Visible = true;            // Affichage des réponses
            label1.Visible = true;
            label2.Visible = true;
            Jouer();                         // Appel à la fonction jouer
        }

        private void btnRp1_Click(object sender, EventArgs e)
        {
            if (btnRp1.Text == reponse.ToString())
            {
                cptBr++;                        // Augmente de 1 le compteur de bonne réponse 
                pnlRp.Visible = false;          
                btnSvt.Visible = true;
                pictureBox1.Visible = true;     // Affiche le logo bonne réponse
                lblReponse.Text = "La bonne réponse est " + reponse.ToString();
                lblReponse.Visible = true;
                lblPhrase.Text = encouragements[rdmPhrase];    // Récupère une phrase d'encouragement au hasard dans la liste
                lblPhrase.Visible = true;                      // Affiche la phrase d'encouragement
            }
            else if (btnRp1.Text != reponse.ToString())
            {
                cptMr++;                    // Augmente de 1 le compteur de mauvaise réponse 
                pnlRp.Visible = false;
                btnSvt.Visible = true;
                pictureBox2.Visible = true;      // Affiche le logo mauvaise réponse
                lblReponse.Text = "La bonne réponse est " + reponse.ToString();
                lblReponse.Visible = true;
                lblPhrase.Text = mauvaiseReponse[rdmPhrase];   // Récupère une phrase en cas d'echec au hasard dans la liste
                lblPhrase.Visible = true;               // Affiche la phrase d'echec
            }
            lblPhrase.Location = new Point(position1(lblPhrase.Width), 273);   // Permet de centrer la phrase qui apparait 
        }

        private void btnSvt_Click(object sender, EventArgs e)
        {
            pnlRp.Visible = true;
            btnSvt.Visible= false;
            lblReponse.Visible= false;
            lblPhrase.Visible= false;
            Jouer();
            
        }

        private void btnRp2_Click(object sender, EventArgs e)
        {
            if (btnRp2.Text == reponse.ToString())
            {
                cptBr++;
                pnlRp.Visible = false;
                btnSvt.Visible = true;
                pictureBox1.Visible = true;
                lblReponse.Text = "La bonne réponse est " + reponse.ToString();
                lblReponse.Visible = true;
                lblPhrase.Text = encouragements[rdmPhrase];
                lblPhrase.Visible = true;

            }
            else if (btnRp2.Text != reponse.ToString())                       // Idem
            {
                cptMr++;
                pnlRp.Visible = false;
                btnSvt.Visible = true;
                pictureBox2.Visible = true;
                lblReponse.Text = "La bonne réponse est " + reponse.ToString();
                lblReponse.Visible = true;
                lblPhrase.Text = mauvaiseReponse[rdmPhrase];
                lblPhrase.Visible = true;

            }
            lblPhrase.Location = new Point(position1(lblPhrase.Width), 273);
        }

        private void btnRp3_Click(object sender, EventArgs e)
        {
            if (btnRp3.Text == reponse.ToString())
            {
                cptBr++;
                pnlRp.Visible = false;
                btnSvt.Visible = true;
                pictureBox1.Visible = true;
                lblReponse.Text = "La bonne réponse est " + reponse.ToString();
                lblReponse.Visible = true;
                lblPhrase.Text = encouragements[rdmPhrase];
                lblPhrase.Visible = true;
            }
            else if (btnRp3.Text != reponse.ToString())                         // Idem
            {
                cptMr++;
                pnlRp.Visible = false;
                btnSvt.Visible = true;
                pictureBox2.Visible = true;
                lblReponse.Text = "La bonne réponse est " + reponse.ToString();
                lblReponse.Visible = true;
                lblPhrase.Text = mauvaiseReponse[rdmPhrase];
                lblPhrase.Visible = true;
            }
            lblPhrase.Location = new Point(position1(lblPhrase.Width), 273);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();    // permet la fermeture du jeux
        }

        private void btnRejouer_Click(object sender, EventArgs e)
        {
            Jouer();
            btnRejouer.Visible = false;
            button1.Visible = false;
            label2.Text = "0";
            label1.Visible = false;
            label2.Visible = false;
            lblPourcentage.Visible = false;
            pnlOperation.Visible = true;
            operation = "0";
            nb1 = 0;
            nb2 = 0;
            mvR1 = 0;
            mvR2 = 0;
            ItvlMin = 1;
            ItvlMax = 0;                       //
            reponse = 0;                      //
            position = 0;                    // Renitialise les valeurs a 0 afin de pouvoir recommencer une partie
            pourcentage = 0;                //
            nbR = 0;                       //
            nbR1 = 0;
            cptBr = 0;
            cptMr = 0;
            cptQ = 0;
            temp = 0;
        }



        private void Button_MouseEnter(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 1;                            // Appaisseur des bordurs lors du survolement de la souris
                btn.FlatAppearance.BorderColor = SystemColors.Info;           // Couleur des bordurs
                btn.FlatAppearance.MouseOverBackColor = Color.Transparent;    // transparence des boutons
            }
        }

        private void Button_MouseLeave(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                btn.FlatAppearance.BorderSize = 0;                            // Suprime les bordures quand la souris n'est plus sur le bouton
                btn.FlatAppearance.MouseOverBackColor = Color.Transparent;
            }
        }





    }
}
