using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Praktic4;

namespace ClassRabota
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Triad _triad;
        public MainWindow()
        {
            InitializeComponent();
            _triad = new Triad(10, 10, 10);
            InitializeTextBoxes();
        }

        private void InitializeTextBoxes()         // Метод инициализации 
        {
            TriadFirst.Text = _triad.Firstnumber.ToString();
            TriadSecond.Text = _triad.Secondnumber.ToString();
            TriadThird.Text = _triad.Thirdnumber.ToString();
        }

        private void btnExit_click(object sender, RoutedEventArgs e)         // Кнопка выхода
        {
            this.Close();
        }

        private void btnInfo_click(object sender, RoutedEventArgs e)        // Кнопка информации
        {
            MessageBox.Show("Выполнил Громов Андрей Васильевич, Вариант - 6" + "\r\nРабота с классами. Перегрузка методов: " +
         "\r\nСоздать класс Triad (тройка положительных чисел). Создать необходимые методы и свойства. Определить метод вычисления суммы чисел. Создать перегруженные методы SetParams, для установки параметров объекта.");
        }

        private bool UpdateTriad()        // Метод обновления триады
        {
            bool isValid = true;

            isValid &= double.TryParse(TriadFirst.Text, out double triadFirst);
            isValid &= double.TryParse(TriadSecond.Text, out double triadSecond);
            isValid &= double.TryParse(TriadThird.Text, out double triadThird);

            if (!isValid)
            {
                Otvet.Clear();
                MessageBox.Show("Введите корректные числа для триады.", "Ошибка ввода");
                return false;
            }

            _triad.SetParams(triadFirst, triadSecond, triadThird);
            return true;
        }

        private void UpdateTextBoxesForTriad()        // Метод обновления TextBoxов триады
        {
            TriadFirst.Text = _triad.Firstnumber.ToString();
            TriadSecond.Text = _triad.Secondnumber.ToString();
            TriadThird.Text = _triad.Thirdnumber.ToString();
        }

        private void btnCalculateSum_click(object sender, RoutedEventArgs e) // Кнопка вычисления суммы
        {
            if (UpdateTriad())
            {
                if (_triad.NegativeNumbers())
                {
                    Otvet.Text = "Ошибка: есть отрицательные числа!";
                }
                else
                {
                    double sum = _triad.CalculateSum();
                    Otvet.Text = sum.ToString();
                }
            }
        }

        private void btnIncreaseByOne_click(object sender, RoutedEventArgs e)// Кнопка увеличения на 1
        {
            if (UpdateTriad())
            {
                _triad.IncreaseAllByOne();
                UpdateTextBoxesForTriad();
            }
        }

        private void btnIncreaseByTen_click(object sender, RoutedEventArgs e)// Кнопка увеличения на 10
        {
            if (UpdateTriad())
            {
                _triad.IncreaseAllByTen();
                UpdateTextBoxesForTriad();
            }
        }

        private void btnSetSameValue_click(object sender, RoutedEventArgs e) // установка одинакового значения
        {
            _triad.SetParams(10);
            UpdateTextBoxesForTriad();
        }

        private void btnClear_click(object sender, RoutedEventArgs e) // кнопка очистить 
        {
            Otvet.Clear();
            TriadFirst.Clear();
            TriadSecond.Clear();
            TriadThird.Clear();
        }
    }
}