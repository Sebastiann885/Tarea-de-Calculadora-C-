using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace WeBcalculadora
{
    public class ClsDropdonwlist
    {
        private float num1;
        private float num2;

        //constructor
        public ClsDropdonwlist(float n1, float n2)
        {
            num1 = n1;
            num2 = n2;
        }

        // Metodos public (4 operaciones basicas)
        public float sumar()
        {
            return num1 + num2;
        }

        public float restar()
        {
            return num1 - num2;
        }

        public float multiplicar()
        {
            return num1 * num2;
        }

        public float dividir()
        {
            if (num2 == 0)
                throw new DivideByZeroException("No se puede dividir entre cero.");
            return num1 / num2;
        }
    }
}