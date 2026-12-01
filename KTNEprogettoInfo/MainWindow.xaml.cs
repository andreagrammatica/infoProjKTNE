using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace KTNEprogettoInfo
{
    public partial class MainWindow : Window
    {
        private readonly Random rnd = new Random();
        private readonly DispatcherTimer gameTimer = new DispatcherTimer();

        // Colori disponibili per i cavi (0=Rosso, 1=Blu, 2=Verde, 3=Giallo, 4=Nero, 5=Bianco)
        private readonly string[] nomiColori = { "Rosso", "Blu", "Verde", "Giallo", "Nero", "Bianco" };
        private readonly Brush[] pennelliColori =
        {
            Brushes.Red,
            Brushes.Blue,
            new SolidColorBrush(Color.FromRgb(0, 255, 4)),
            Brushes.Yellow,
            Brushes.Black,
            Brushes.White
        };

        // Colori per la spia del pulsante
        private readonly string[] nomiSpia = { "Rosso", "Blu", "Giallo", "Verde" };
        private readonly Brush[] pennelliSpia = { Brushes.Red, Brushes.Blue, Brushes.Yellow, Brushes.Green };

        // Tabella parole (5 lettere per parola)
        private readonly string[,] tabellaParole =
        {
            { "GATTO", "GALLO", "TORRE", "TORTO", "TORTA" },
            { "PIANO", "PIANA", "LIBRO", "LIBRI", "LISTA" },
            { "CARRO", "CAPRA", "FIORE", "FIORI", "FLORA" },
            { "CAMPO", "CAMPI", "VENTO", "VERSO", "CANTO" }
        };

        // Array semplici per collegare i controlli XAML
        private Button[] bottoniCavi;
        private Rectangle[] spezzoniAlto;
        private Rectangle[] spezzoniBasso;
        private TextBlock[] viteText;
        private TextBlock[] textBottoni;
        private Button[] bottoniUp;
        private Button[] bottoniDown;

        // Variabili dei cavi
        private string[] coloriCaviAttivi;
        private int cavoCorretto = 1;

        // Variabili del pulsante
        private bool spiaAccesa = false;
        private string coloreSpiaAttuale = "";

        // Variabili del modulo parole
        private string parolaDaTrovare = "";
        private string[] listeLettereSlot = new string[5];
        private int[] indiceLetteraSlot = new int[5];

        // Stato generale del gioco
        private int vite = 3;
        private int secondiRimasti = 60;
        private bool caviFiniti = false;
        private bool pulsanteFinito = false;
        private bool paroleFinito = false;
        private bool partitaChiusa = false;

        public MainWindow()
        {
            InitializeComponent();

            bottoniCavi = new Button[] { cavo1, cavo2, cavo3, cavo4, cavo5, cavo6 };
            spezzoniAlto = new Rectangle[] { spezzone1_Alto, spezzone2_Alto, spezzone3_Alto, spezzone4_Alto, spezzone5_Alto, spezzone6_Alto };
            spezzoniBasso = new Rectangle[] { spezzone1_Basso, spezzone2_Basso, spezzone3_Basso, spezzone4_Basso, spezzone5_Basso, spezzone6_Basso };
            viteText = new TextBlock[] { life1, life2, life3 };
            textBottoni = new TextBlock[] { textButton1, textButton2, textButton3, textButton4, textButton5 };
            bottoniUp = new Button[] { ButtonUp1, ButtonUp2, ButtonUp3, ButtonUp4, ButtonUp5 };
            bottoniDown = new Button[] { ButtonDown1, ButtonDown2, ButtonDown3, ButtonDown4, ButtonDown5 };

            luceBottone.Fill = Brushes.White;
            ResetVite();
            GeneraCavi();
            GeneraParole();

            ButtonUp1.Click += (s, e) => ScorriSlot(0, -1);
            ButtonUp2.Click += (s, e) => ScorriSlot(1, -1);
            ButtonUp3.Click += (s, e) => ScorriSlot(2, -1);
            ButtonUp4.Click += (s, e) => ScorriSlot(3, -1);
            ButtonUp5.Click += (s, e) => ScorriSlot(4, -1);

            ButtonDown1.Click += (s, e) => ScorriSlot(0, 1);
            ButtonDown2.Click += (s, e) => ScorriSlot(1, 1);
            ButtonDown3.Click += (s, e) => ScorriSlot(2, 1);
            ButtonDown4.Click += (s, e) => ScorriSlot(3, 1);
            ButtonDown5.Click += (s, e) => ScorriSlot(4, 1);

            buttonConferma.Click += buttonConferma_Click;

            AvviaTimer();
        }

        // --- CONVERSIONE COLORE -> BRUSH ---
        private Brush PrendiBrushColore(string nomeColore)
        {
            for (int i = 0; i < nomiColori.Length; i++)
            {
                if (nomiColori[i] == nomeColore)
                    return pennelliColori[i];
            }
            return Brushes.Gray;
        }

        private Brush PrendiBrushSpia(string nomeSpia)
        {
            for (int i = 0; i < nomiSpia.Length; i++)
            {
                if (nomiSpia[i] == nomeSpia)
                    return pennelliSpia[i];
            }
            return Brushes.White;
        }

        // --- TIMER ---
        private void AvviaTimer()
        {
            AggiornaTimerTesto();
            gameTimer.Interval = TimeSpan.FromSeconds(1);
            gameTimer.Tick += Timer_Tick;
            gameTimer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            if (partitaChiusa)
                return;

            secondiRimasti--;
            AggiornaTimerTesto();

            if (secondiRimasti <= 0)
            {
                GameOver();
            }
        }

        private void AggiornaTimerTesto()
        {
            int secValidi = Math.Max(0, secondiRimasti);
            int minuti = secValidi / 60;
            int secondi = secValidi % 60;
            timer.Text = minuti.ToString("00") + ":" + secondi.ToString("00");
        }

        // --- VITE, GAME OVER E VITTORIA ---
        private void ResetVite()
        {
            vite = 3;
            for (int i = 0; i < viteText.Length; i++)
            {
                viteText[i].Text = "X";
                viteText[i].Foreground = Brushes.Black;
            }
        }

        private void Errore()
        {
            if (partitaChiusa)
                return;

            vite--;

            int indiceX = 2 - vite;
            if (indiceX >= 0 && indiceX < viteText.Length)
            {
                viteText[indiceX].Text = "X";
                viteText[indiceX].Foreground = Brushes.Red;
            }

            if (vite <= 0)
            {
                GameOver();
            }
        }

        private void GameOver()
        {
            if (partitaChiusa)
                return;

            partitaChiusa = true;
            gameTimer.Stop();
            BloccaTutto();
            MessageBox.Show("Game Over");
            Application.Current.Shutdown();
        }

        private void ControllaVittoria()
        {
            if (partitaChiusa)
                return;

            if (caviFiniti && pulsanteFinito && paroleFinito)
            {
                partitaChiusa = true;
                gameTimer.Stop();
                BloccaTutto();
                MessageBox.Show("Hai vinto");
                Application.Current.Shutdown();
            }
        }

        private void BloccaTutto()
        {
            ButtonPremi.IsEnabled = false;
            buttonConferma.IsEnabled = false;

            for (int i = 0; i < bottoniCavi.Length; i++)
                bottoniCavi[i].IsEnabled = false;

            for (int i = 0; i < bottoniUp.Length; i++)
            {
                bottoniUp[i].IsEnabled = false;
                bottoniDown[i].IsEnabled = false;
            }
        }

        // --- MODULO CAVI ---
        private void GeneraCavi()
        {
            int numeroCavi = rnd.Next(2, 7); // da 2 a 6

            while (true)
            {
                coloriCaviAttivi = new string[numeroCavi];
                for (int i = 0; i < numeroCavi; i++)
                {
                    coloriCaviAttivi[i] = nomiColori[rnd.Next(nomiColori.Length)];
                }

                if (ContaColoriDistinti(coloriCaviAttivi) >= 2)
                    break;
            }

            cavoCorretto = CalcolaCavoCorretto(coloriCaviAttivi);

            for (int i = 0; i < bottoniCavi.Length; i++)
            {
                spezzoniAlto[i].Visibility = Visibility.Collapsed;
                spezzoniBasso[i].Visibility = Visibility.Collapsed;

                if (i < numeroCavi)
                {
                    bottoniCavi[i].Visibility = Visibility.Visible;
                    bottoniCavi[i].IsEnabled = true;
                    bottoniCavi[i].Background = PrendiBrushColore(coloriCaviAttivi[i]);
                }
                else
                {
                    bottoniCavi[i].Visibility = Visibility.Collapsed;
                    bottoniCavi[i].IsEnabled = false;
                }
            }
        }

        private int ContaColoriDistinti(string[] lista)
        {
            int distinti = 0;
            for (int i = 0; i < lista.Length; i++)
            {
                bool giaVisto = false;
                for (int j = 0; j < i; j++)
                {
                    if (lista[j] == lista[i])
                    {
                        giaVisto = true;
                        break;
                    }
                }
                if (!giaVisto)
                    distinti++;
            }
            return distinti;
        }

        private int ContaColore(string[] lista, string colore)
        {
            int contatore = 0;
            for (int i = 0; i < lista.Length; i++)
            {
                if (lista[i] == colore)
                    contatore++;
            }
            return contatore;
        }

        private int CalcolaCavoCorretto(string[] cavi)
        {
            int n = cavi.Length;
            int rossi = ContaColore(cavi, "Rosso");
            int blu = ContaColore(cavi, "Blu");
            int gialli = ContaColore(cavi, "Giallo");
            int neri = ContaColore(cavi, "Nero");
            int bianchi = ContaColore(cavi, "Bianco");
            string ultimo = cavi[n - 1];

            if (n == 2)
            {
                if (rossi == 2) return 2;
                if (blu >= 1) return 1;
                return 2;
            }
            if (n == 3)
            {
                if (rossi == 0) return 2;
                if (ultimo == "Bianco") return 3;
                if (blu > 1)
                {
                    for (int i = n - 1; i >= 0; i--)
                    {
                        if (cavi[i] == "Blu") return i + 1;
                    }
                }
                return 3;
            }
            if (n == 4)
            {
                if (gialli == 1 && rossi >= 2) return 1;
                if (neri == 0) return 4;
                if (blu == 1) return 1;
                return 4;
            }
            if (n == 5)
            {
                if (ultimo == "Nero") return 4;
                if (rossi == 1 && gialli > 1) return 1;
                if (neri == 0) return 2;
                return 1;
            }
            if (n == 6)
            {
                if (gialli == 0) return 3;
                if (gialli == 1 && bianchi > 1) return 4;
                if (rossi == 0) return 6;
                return 4;
            }

            return 1;
        }

        private void TagliaCavo(int numeroCavo)
        {
            if (partitaChiusa || caviFiniti)
                return;

            int idx = numeroCavo - 1;
            if (!bottoniCavi[idx].IsEnabled)
                return;

            Brush colore = bottoniCavi[idx].Background;
            bottoniCavi[idx].IsEnabled = false;
            bottoniCavi[idx].Visibility = Visibility.Collapsed;

            spezzoniAlto[idx].Fill = colore;
            spezzoniBasso[idx].Fill = colore;
            spezzoniAlto[idx].Visibility = Visibility.Visible;
            spezzoniBasso[idx].Visibility = Visibility.Visible;

            if (numeroCavo == cavoCorretto)
            {
                caviFiniti = true;
                for (int i = 0; i < bottoniCavi.Length; i++)
                    bottoniCavi[i].IsEnabled = false;

                MessageBox.Show("Modulo cavi disinnescato!");
                ControllaVittoria();
            }
            else
            {
                Errore();
            }
        }

        private void cavo1_Click(object sender, RoutedEventArgs e) => TagliaCavo(1);
        private void cavo2_Click(object sender, RoutedEventArgs e) => TagliaCavo(2);
        private void cavo3_Click(object sender, RoutedEventArgs e) => TagliaCavo(3);
        private void cavo4_Click(object sender, RoutedEventArgs e) => TagliaCavo(4);
        private void cavo5_Click(object sender, RoutedEventArgs e) => TagliaCavo(5);
        private void cavo6_Click(object sender, RoutedEventArgs e) => TagliaCavo(6);

        // --- MODULO PULSANTE ---
        private void bottonePremuto(object sender, MouseButtonEventArgs e)
        {
            if (partitaChiusa || pulsanteFinito || !ButtonPremi.IsEnabled)
                return;

            spiaAccesa = true;
            coloreSpiaAttuale = nomiSpia[rnd.Next(nomiSpia.Length)];
            luceBottone.Fill = PrendiBrushSpia(coloreSpiaAttuale);
        }

        private void bottoneRilaciato(object sender, MouseButtonEventArgs e)
        {
            if (!spiaAccesa)
                return;

            spiaAccesa = false;
            string coloreRilasciato = coloreSpiaAttuale;
            coloreSpiaAttuale = "";
            luceBottone.Fill = Brushes.White;

            if (partitaChiusa || pulsanteFinito)
                return;

            int sec = Math.Max(0, secondiRimasti) % 60;
            int ultimaCifra = sec % 10;
            int primaCifra = sec / 10;

            bool corretto = false;
            if (coloreRilasciato == "Blu")
                corretto = (ultimaCifra % 2 == 0);
            else if (coloreRilasciato == "Giallo")
                corretto = (ultimaCifra % 2 != 0);
            else if (coloreRilasciato == "Rosso")
                corretto = (primaCifra == 5 || ultimaCifra == 5);
            else if (coloreRilasciato == "Verde")
                corretto = (ultimaCifra == 0);

            if (corretto)
            {
                pulsanteFinito = true;
                ButtonPremi.IsEnabled = false;
                MessageBox.Show("Modulo pulsante risolto!");
                ControllaVittoria();
            }
            else
            {
                Errore();
            }
        }

        // --- MODULO PAROLE ---
        private void GeneraParole()
        {
            int numRighe = tabellaParole.GetLength(0);
            int numColonne = tabellaParole.GetLength(1);

            int rigaScelta = rnd.Next(numRighe);
            int colScelta = rnd.Next(numColonne);
            parolaDaTrovare = tabellaParole[rigaScelta, colScelta];

            string lettereRiga = "";
            for (int c = 0; c < numColonne; c++)
                lettereRiga += tabellaParole[rigaScelta, c];

            string alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            for (int slot = 0; slot < 5; slot++)
            {
                string lettereSlot = parolaDaTrovare[slot].ToString();
                int extraAggiunte = 0;

                while (extraAggiunte < 4)
                {
                    char cCasuale = alfabeto[rnd.Next(alfabeto.Length)];
                    if (!lettereRiga.Contains(cCasuale.ToString()) && !lettereSlot.Contains(cCasuale.ToString()))
                    {
                        lettereSlot += cCasuale;
                        extraAggiunte++;
                    }
                }

                char[] arr = lettereSlot.ToCharArray();
                for (int i = 0; i < arr.Length; i++)
                {
                    int j = rnd.Next(arr.Length);
                    char temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }

                listeLettereSlot[slot] = new string(arr);
                indiceLetteraSlot[slot] = rnd.Next(listeLettereSlot[slot].Length);
                textBottoni[slot].Text = listeLettereSlot[slot][indiceLetteraSlot[slot]].ToString();
            }
        }

        private void ScorriSlot(int slot, int passo)
        {
            if (partitaChiusa || paroleFinito)
                return;

            string opzioni = listeLettereSlot[slot];
            int nuovoIndice = indiceLetteraSlot[slot] + passo;

            if (nuovoIndice < 0)
                nuovoIndice = opzioni.Length - 1;
            else if (nuovoIndice >= opzioni.Length)
                nuovoIndice = 0;

            indiceLetteraSlot[slot] = nuovoIndice;
            textBottoni[slot].Text = opzioni[nuovoIndice].ToString();
        }

        private void buttonConferma_Click(object sender, RoutedEventArgs e)
        {
            if (partitaChiusa || paroleFinito)
                return;

            string parolaInserita = "";
            for (int i = 0; i < 5; i++)
                parolaInserita += textBottoni[i].Text;

            if (parolaInserita == parolaDaTrovare)
            {
                paroleFinito = true;
                for (int i = 0; i < 5; i++)
                {
                    bottoniUp[i].IsEnabled = false;
                    bottoniDown[i].IsEnabled = false;
                }
                buttonConferma.IsEnabled = false;

                MessageBox.Show("Modulo corretto");
                ControllaVittoria();
            }
            else
            {
                Errore();
            }
        }
    }
}