using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace laba12
{
    public class MathForm
    {
        
        public int[,] SwapOfMin(int[,] array)
        {
            int count_of_min = 999999;
            int count = 0;
            int min_row = 0;

            for (int i = 0; i < array.GetLength(0); i++)
            {
                for (int y = 0; y < array.GetLength(1); y++)
                {
                    count += array[i, y];
                }
                if (count < count_of_min)
                {
                    count_of_min = count;
                    min_row = i;
                }
            }

            int row = min_row;
            int col = min_row;
            RowOfSwap = min_row;


            int size = array.GetLength(0); // предполагаем квадратный массив

            for (int i = 0; i < size; i++)
            {
                // Обмен array[row, i] ↔ array[i, col]
                int temp = array[row, i];
                array[row, i] = array[i, col];
                array[i, col] = temp;
            }
            
            return array;
        }

        private int RowOfSwap = 0;

        public string ReturnOfSwap()
        {
            return $"Строка под номером {RowOfSwap} поменялась с колонкой под номером {RowOfSwap}";
        }
    }
}
