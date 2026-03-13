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

        }

        char[] alfabeto = new char[] { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'Q', 'W', 'R', 'T', 'Y', 'U', 'O', 'P', 'S', 'J', 'K', 'L', 'Z', 'X', 'C', 'V', 'B', 'N', 'M' };
        string _parola = null;
        char _lettera;
        int _lunghezzaParola;

        
        Random rnd = new Random();
        
        private async void Button_Click(object sender, RoutedEventArgs e)
        {

            int indice = 0;
            while (true) 
            {
                _lettera = alfabeto[indice];
                indice = rnd.Next(0,25);
                TxtLettere.Clear();
                TxtLettere.Text = _lettera.ToString();
                await Task.Delay(100);
            }
            
        }

        private async void Button_Click1(object sender, RoutedEventArgs e)
        {
            _parola = _parola + _lettera;
            TxtParola.Clear();
            TxtParola.Text = _parola;
            if (_parola.Length == _lunghezzaParola)
            {
                LstParole.Items.Add(_parola);
                _parola = null ; 
            }

            await Task.Delay(100);
        }

        private async void BtnLeggi_Click(object sender, RoutedEventArgs e)
        {
            string Nletere = TxtNumeroLettere.Text;
            _lunghezzaParola = int.Parse(Nletere);

            await Task.Delay(100);
        }

        
    }
}