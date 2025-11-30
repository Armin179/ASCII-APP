using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Zadatak_za_vezbu
{

    // Kreirati aplikaciju koja će pratiti koji je taster korisnik pritisnuo na tastaturi.
    // Takođe prikazati i ASCII vrednost tog tastera. 

    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            char c = KeyToChar(e.Key);

            // Display in TextBox
            textBoxEvent.Text = $"Taster: {c}\nASCII: {(int)c}";

        }

        private char KeyToChar(Key key)
        {

            // Handle common alphanumeric keys
            if (key >= Key.A && key <= Key.Z)
            {
                // Check if Shift is pressed for uppercase
                bool isShift = Keyboard.IsKeyDown(Key.LeftShift) || Keyboard.IsKeyDown(Key.RightShift);
                char baseChar = (char)('a' + (key - Key.A));
                return isShift ? char.ToUpper(baseChar) : baseChar;
            }
            if (key >= Key.D0 && key <= Key.D9)
            {
                return (char)('0' + (key - Key.D0));
            }
            if (key >= Key.NumPad0 && key <= Key.NumPad9)
            {
                return (char)('0' + (key - Key.NumPad0));
            }

            // Handle space
            if (key == Key.Space)
                return ' ';

            // Handle basic punctuation
            switch (key)
            {
                case Key.OemComma: return ',';
                case Key.OemPeriod: return '.';
                case Key.OemMinus: return '-';
                case Key.OemPlus: return '+';
                case Key.OemQuestion: return '?';
                case Key.OemSemicolon: return ';';
                case Key.OemQuotes: return '\'';
                case Key.OemOpenBrackets: return '[';
                case Key.OemCloseBrackets: return ']';
                case Key.OemPipe: return '\\';
                case Key.OemTilde: return '`';
                default: return '\0'; // Not a displayable character
            }
        }
    }
}
