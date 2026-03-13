using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Collections.Generic;

namespace ProgrammazioneAsincrona
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();
            BtnStamp.IsEnabled = false;
        }

        char[] alfabeto = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'Q', 'W', 'R', 'T', 'Y', 'U', 'O', 'P', 'S', 'J', 'K', 'L', 'Z', 'X', 'C', 'V', 'B', 'N', 'M' };// Array che contiene tutte le lettere da ciclare
        string _parola = null;
        char _lettera;
        int _lunghezzaParola;

        
        Random rnd = new Random();
        
        private async void Button_Click(object sender, RoutedEventArgs e)// Bottone start
        {
            BtnStamp.IsEnabled = true;//Disattivo il bottone pk se lo si clicca pima di start riempe la parola di caratteri vuoti
            int indice = 0;
            while (true) 
            {
                _lettera = alfabeto[indice];
                indice = rnd.Next(0,25);// sorteggia una lettera casuale 
                TxtLettere.Clear();
                TxtLettere.Text = _lettera.ToString();
                await Task.Delay(100);// permette l'esecuzione senza deadlock
            }
            
        }

        private async void Button_Click1(object sender, RoutedEventArgs e)
        {
            
            _parola = _parola + _lettera;
            TxtParola.Clear();
            TxtParola.Text = _parola;
            if (_parola.Length >= _lunghezzaParola)// Aggiunge alla lista la parola appena il la parola raggiunge la lunghezza desiderata  
            {
                LstParole.Items.Add(_parola);
                _parola = null ; 
            }

            

            await Task.Delay(100);
        }

        private void BtnPiu_Click(object sender, RoutedEventArgs e)
        {
            TxtNlettre.Clear();
            _lunghezzaParola++;
            TxtNlettre.Text = _lunghezzaParola.ToString();

        }

        private void BtnMeno_Click(object sender, RoutedEventArgs e)
        {
            if(_lunghezzaParola == 0)
            {
                MessageBox.Show("Il valore non puo essere negativo");// Evita che la lunghezza della parola sia negativa 
            }
            else
            {
                TxtNlettre.Clear();
                _lunghezzaParola--;
                TxtNlettre.Text = _lunghezzaParola.ToString();
            }
            
        }
    }
}