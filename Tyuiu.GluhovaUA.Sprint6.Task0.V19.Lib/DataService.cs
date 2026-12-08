using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.GluhovaUA.Sprint6.Task0.V19.Lib
{
    public class DataService : ISprint6Task0V19
    {
        public double Calculate(int x)
        {
            double res = (-1.0/ 4.0) * (Math.Pow((double)x,3)-3* Math.Pow((double)x, 2)+4.0);
            return Math.Round(res,3);
        }
    }
}

