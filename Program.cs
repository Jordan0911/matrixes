namespace matrixes
{
    internal class Program
    {
        static double[,] matrix_copy(double[,] matrix)
        {
            double[,] matrix_copy = new double[matrix.GetLength(0),matrix.GetLength(1)];

            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    matrix_copy[i, j] = matrix[i, j];
                }
            }
            return matrix_copy;
        }
        static bool Search_number(double[,] matrix, double searched)
        { 
                for (int i = 0; i < matrix.GetLength(0); i++)
                {
                    for (int j = 0; j < matrix.GetLength(1); j++)
                    {
                        if (matrix[i, j] == searched)
                        {
                            return true;
                        }
                    }
                }
               return false;
        }
        static double Max_value(double[,] matrix)
        {
            double max_value = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    if (matrix[i, j] > max_value)
                    {
                        max_value = matrix[i, j];
                    }
                }
            }
            return max_value;
        }
        static double Min_value (double [,] matrix)
        {
            double min_value = 1000000;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                   if(matrix[i, j] < min_value)
                   {
                        min_value = matrix[i, j];
                   }
                }
            }
            return min_value;
        }
        static double Average(double[,] matrix)
        {
            double sum = 0,avrg=0, n_values = 0;
            n_values= matrix.GetLength(0)*matrix.GetLength(1);
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sum += matrix[i, j];
                }
            }
            avrg=sum/n_values;
            return avrg;
        }
        static double Sum(double[,] matrix)
        {
            double sum = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                for (int j = 0; j < matrix.GetLength(1); j++)
                {
                    sum += matrix[i, j];
                }
            }
            return sum; 
        }
        static void Main(string[] args)
        {
            double[,] matrix = { { 1, 2, 3 }, { 1, 2, 3 } };
            double sum = 0,searched=5,average=0;
            sum= Sum(matrix);
            average=Average(matrix);
            Console.WriteLine($"the sum is {sum}");
            Console.WriteLine($"the average is {average}");
            Console.WriteLine($"the smallest number in the matrix is {Min_value(matrix)}");
            Console.WriteLine($"the biggest number in the matrix is {Max_value(matrix)}");
            if (Search_number(matrix, searched) == true)
            {
                Console.WriteLine($"the number {searched} is in the matrix");
            }
            else
            {
                Console.WriteLine($"the number {searched} is not the matrix");
            }

        }
    }
}
