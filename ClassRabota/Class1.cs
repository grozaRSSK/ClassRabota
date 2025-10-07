using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Praktic4
{
    //ИНКАПСУЛЯЦИЯ 1.функция данных 2. защита данных 
    //НАСЛЕДОВАНИЕ от прадеда к сыну (папа)|| от папы к сыночку
    //ПОЛИМОРФИЗМ для всех родствеников можно сделать единое действие(объеденить)

    public class Triad
    {
        private double first; // первое число
        private double second; // второе число
        private double third; // третье число

        public double Firstnumber //свойство 1
        {
            get { return first; }
            set { if (value >= 0) { first = value; } else { first = value; MessageBox.Show("Первое число триады должно быть положительным. Изменить!"); } }
        }

        public double Secondnumber //свойство 2
        {
            get { return second; }
            set { if (value >= 0) { second = value; } else { second = value; MessageBox.Show("Второе число триады должно быть положительным. Изменить!"); } }
        }

        public double Thirdnumber // свойство 3
        {
            get { return third; }
            set { if (value >= 0) { third = value; } else { third = value; MessageBox.Show("Третье число триады должно быть положительным. Изменить!"); } }
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="firstnumber">Первое число триады</param>
        /// <param name="secondnumber">Второе число триады</param>
        /// <param name="thirdnumber">Третье число триады</param>
        public Triad(int firstnumber, int secondnumber, int thirdnumber)
        {
            Firstnumber = firstnumber;
            Secondnumber = secondnumber;
            Thirdnumber = thirdnumber;
        }

        /// <summary>
        /// Метод проверки на отрицательные числа
        /// </summary>
        /// <returns>true если есть отрицательные числа</returns>
        public bool NegativeNumbers()
        {
            return first < 0 || second < 0 || third < 0;
        }

        /// <summary>
        /// Метод вычисления суммы чисел триады
        /// </summary>
        /// <returns>Сумма трех чисел</returns>
        public double CalculateSum()
        {
            return first + second + third;
        }

        /// <summary>
        /// Метод увеличения всех полей на 1
        /// </summary>
        public void IncreaseAllByOne()
        {
            first++;
            second++;
            third++;
        }

        /// <summary>
        /// Метод увеличения всех полей на 10
        /// </summary>
        public void IncreaseAllByTen()
        {
            first += 10;
            second += 10;
            third += 10;
        }

        /// <summary>
        /// Установка параметров объекта (перегрузка 1)
        /// </summary>
        /// <param name="firstnumber">Первое число</param>
        /// <param name="secondnumber">Второе число</param>
        /// <param name="thirdnumber">Третье число</param>
        public void SetParams(double firstnumber, double secondnumber, double thirdnumber)
        {
            Firstnumber = firstnumber;
            Secondnumber = secondnumber;
            Thirdnumber = thirdnumber;
        }

        /// <summary>
        /// Установка параметров объекта (перегрузка 2) - с одним параметром
        /// </summary>
        /// <param name="value">Значение для всех трех чисел</param>
        public void SetParams(int value)
        {
            if (value > 0)
            {
                Firstnumber = value;
                Secondnumber = value;
                Thirdnumber = value;
            }
            else
            {
                MessageBox.Show("Число должно быть положительным");
            }
        }
    }
}
