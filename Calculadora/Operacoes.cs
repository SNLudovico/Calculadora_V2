using System;
using System.Collections.Generic;
using System.Text;

namespace Calculadora
{
    public class Operacoes
    {
        public double Somar(double a, double b)
        {
            return a + b;
        }

        public double Subtrair(double a, double b)
        {
            return a - b;
        }

        public double Multiplicar(double a, double b)
        {
            return a * b;
        }

        public double Dividir(double a, double b)
        {
            if (b == 0)
                return 0; // evita divisão por zero

            return a / b;
        }

    }
}
