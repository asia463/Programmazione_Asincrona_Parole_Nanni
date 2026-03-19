using System;
using System.Windows;
using System.Threading.Tasks;

namespace Prog_Asin_parole
{
    public partial class MainWindow : Window
    {
        // Variabili per far funzionare il programma
        Random generatore = new Random();
        bool continuaAGirare = true;
        char letteraCorrente = 'A';

        public MainWindow()
        {
            InitializeComponent();

            // Avviamo subito il metodo che fa cambiare la lettera nel quadratino
            FaiGirareLeLettere();
        }

        // Questo metodo gira all'infinito finché il programma è aperto
        private async void FaiGirareLeLettere()
        {
            string alfabeto = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

            while (continuaAGirare)
            {
                // Scegliamo una posizione a caso tra 0 e 25
                int posizione = generatore.Next(0, 26);

                // Salviamo la lettera corrispondente
                letteraCorrente = alfabeto[posizione];

                // Scriviamo la lettera nel TextBlock "LettereRotanti"
                LettereRotanti.Text = letteraCorrente.ToString();

                // Aspettiamo un pochino (50 millisecondi) prima di cambiare ancora
                // await serve a non far bloccare la finestra mentre aspettiamo
                await Task.Delay(50);
            }
        }
        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            // Proviamo a leggere il numero scritto nella casella
            int lunghezzaScelta;
            bool numeroValido = int.TryParse(NumeroLun.Text, out lunghezzaScelta);

            if (numeroValido == true && lunghezzaScelta > 0)
            {
                // Disabilitiamo il bottone così l'utente non lo preme 100 volte
                BtnSorteggia.IsEnabled = false;

                string parolaCheStiamoCreando = "";
                LettereEstratte.Text = "Parola estratta: ";

                // Facciamo il giro tante volte quanto il numero scelto
                for (int i = 0; i < lunghezzaScelta; i++)
                {
                    // Aspettiamo mezzo secondo per dare l'effetto del sorteggio
                    await Task.Delay(500);

                    // Prendiamo la lettera che "gira" in questo preciso istante
                    parolaCheStiamoCreando = parolaCheStiamoCreando + letteraCorrente;

                    // Aggiorniamo la scritta a video con la parola parziale
                    LettereEstratte.Text = "Parola estratta: " + parolaCheStiamoCreando;
                }

                // Quando la parola è finita, la mettiamo nella lista in basso
                Lista.Items.Insert(0, parolaCheStiamoCreando);

                // Riattiviamo il bottone per un nuovo sorteggio
                BtnSorteggia.IsEnabled = true;
            }
            else
            {
                // Se l'utente non ha scritto un numero
                MessageBox.Show("Devi scrivere un numero nella casella della lunghezza!");
            }
        }

        // Metodo per svuotare la lista e resettare il testo
        private void BtnCancella_Click(object sender, RoutedEventArgs e)
        {
            // Cancella tutti gli elementi dalla ListBox
            Lista.Items.Clear();

            // Ripristina la scritta della parola estratta
            LettereEstratte.Text = "Parola estratta: ";

            // Riporta il numero all'inizio (vuoto)
            NumeroLun.Text = "";
        }
    }
}