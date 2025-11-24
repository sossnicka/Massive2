using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Massive.Services
{
    public class ColumnAnalyzer
    {
        // Процедура для проверки столбца на положительность
        // Возвращает true, если все элементы столбца положительные, иначе false
        public bool AreAllElementsPositive(double[,] array, int colIndex)
        {
            if (array == null || colIndex < 0 || colIndex >= array.GetLength(1))
            {
                throw new ArgumentException("Некорректные аргументы для анализа столбца.");
            }

            for (int i = 0; i < array.GetLength(0); i++)
            {
                if (array[i, colIndex] <= 0) // Проверяем на <= 0, чтобы исключить нули и отрицательные
                {
                    return false;
                }
            }
            return true;
        }

        // Процедура для поиска столбцов, содержащих только положительные элементы
        // Возвращает список индексов таких столбцов
        public List<int> FindPositiveColumns(double[,] array)
        {
            if (array == null)
            {
                throw new ArgumentNullException(nameof(array), "Массив не может быть null.");
            }

            List<int> positiveColumns = new List<int>();
            int numberOfColumns = array.GetLength(1);

            for (int j = 0; j < numberOfColumns; j++)
            {
                if (AreAllElementsPositive(array, j))
                {
                    positiveColumns.Add(j);
                }
            }
            return positiveColumns;
        }
    }
}
