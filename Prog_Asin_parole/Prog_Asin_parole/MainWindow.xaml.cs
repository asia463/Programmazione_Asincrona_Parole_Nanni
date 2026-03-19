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

 
    }
}