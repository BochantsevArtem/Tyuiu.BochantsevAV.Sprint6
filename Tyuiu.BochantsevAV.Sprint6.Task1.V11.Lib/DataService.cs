using System;
using tyuiu.cources.programming.interfaces;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.BochantsevAV.Sprint6.Task1.V11.Lib
{
    public class DataService : ISprint6Task1V11
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            double[] result = new double[stopValue - startValue + 1];

            for (int i = 0; i < result.Length; i++)
            {
                int x = startValue + i;

                double denominator = Math.Sin(x) + 3;

                if (denominator == 0)
                {
                    result[i] = 0;
                }
                else
                {
                    result[i] = Math.Round(
                        (5 * x + 2.5) / denominator + 2 * x + Math.Cos(x), 2);
                }
            }

            return result;
        }
    }
}
