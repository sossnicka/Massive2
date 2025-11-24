using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Massive.Models
{
    public class ArrayHelper
    {
        private double[,] _array;
        private int _rows;
        private int _cols;

        public int Rows => _rows;
        public int Cols => _cols;

        public ArrayHelper(int rows, int cols)
        {
            if (rows <= 0 || cols <= 0 || rows > 10 || cols > 10)
            {
                throw new ArgumentOutOfRangeException("Размеры массива должны быть в пределах от 1 до 10");
            }
            _rows = rows;
            _cols = cols;
            _array = new double[_rows, _cols];
        }

        // Метод для заполнения массива случайными вещественными числами
        public void FillRandomly()
        {
            Random random = new Random();
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    // Генерируем случайные числа в некотором диапазоне, например, от -50.0 до 50.0
                    _array[i, j] = (random.NextDouble() * 100.0) - 50.0;
                }
            }
        }

        // Метод для получения значения элемента по его индексам
        public double GetElement(int rowIndex, int colIndex)
        {
            if (rowIndex < 0 || rowIndex >= _rows || colIndex < 0 || colIndex >= _cols)
            {
                throw new IndexOutOfRangeException("Индекс элемента выходит за пределы массива.");
            }
            return _array[rowIndex, colIndex];
        }

        // Метод для получения всего массива (для отображения, например)
        public double[,] GetArray()
        {
            // Возвращаем копию, чтобы предотвратить прямое изменение внешним кодом
            double[,] copy = new double[_rows, _cols];
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    copy[i, j] = _array[i, j];
                }
            }
            return copy;
        }

        // Метод для установки значения элемента (может быть полезен для отладки или ввода вручную)
        public void SetElement(int rowIndex, int colIndex, double value)
        {
            if (rowIndex < 0 || rowIndex >= _rows || colIndex < 0 || colIndex >= _cols)
            {
                throw new IndexOutOfRangeException("Индекс элемента выходит за пределы массива.");
            }
            _array[rowIndex, colIndex] = value;
        }
    }
}

