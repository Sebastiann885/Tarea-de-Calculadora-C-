using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WeBcalculadora
{
    public class ClsList
    {
        public static float sumar(float a, float b)
        {
            return a + b;
        }

        public static float restar(float a, float b)
        {
            return a - b;
        }

        public static float multiplicar(float a, float b)
        {
            return a * b;
        }

        public static float dividir(float a, float b)
        {
            if (b == 0)
                throw new DivideByZeroException("No se puede dividir entre cero.");
            return a / b;
        }
    }
}