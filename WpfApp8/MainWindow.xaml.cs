using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        public Function? cur { get; set; }

        public MainWindow()
        {
            InitializeComponent();
           
        }

        private void TbX_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!(char.IsDigit(c) || c == '-' || c == '.' || c == ','))
                {
                    e.Handled = true;
                    return;
                }
            }
        }

        private void TbX_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
                e.Handled = true;
        }

        private bool GetX(out double x)
        {
            x = 0;
            string s = TbX.Text.Replace(',', '.');
            if (!double.TryParse(s, NumberStyles.Float,
                                 CultureInfo.InvariantCulture, out x))
            {
                TbResult.Text = "Ошибка: введите число";
                return false;
            }
            return true;
        }

            private Function Make(double x)
        {
            return RbArcsin.IsChecked == true ? new Arcsin(x) : new Arccos(x);
        }

        private void Show(Function f)
        {
            cur = f;
            TbResult.Text = f.Name() + "(" + f.X + ") = " + f.Value();
        }

        private void BtnCalc_Click(object sender, RoutedEventArgs e)
        {
            double x;
            if (GetX(out x)) Show(Make(x));
        }

        private void BtnDer_Click(object sender, RoutedEventArgs e)
        {
            double x;
            if (!GetX(out x)) return;
            if (cur == null)
            {
                TbResult.Text = "Сначала выберите функцию";
                return;
            }
            Show(cur.Derivative());
        }
    }
}