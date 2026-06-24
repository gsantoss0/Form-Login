using System;

namespace EquacaoSegundoGrauPOO
{
    public class Operacao
    {
        private double valorA;
        private double valorB;
        private double valorC;
        
        public double ValorA 
        {
            get{return valorA;}
            set{valorA = value;}
        }
        
        public double ValorB 
        {
            get{return valorB;}
            set{valorB = value;}
        }
        
        public double ValorC 
        {
            get{return valorC;}
            set{valorC = value;}
        }
        
        double delta;

        public double CalcularDelta()
        {
            delta = (ValorB * ValorB) - 4 * ValorA * ValorC;
            return delta;
        }
        
        public string CalcularRaizes(){
            
            if (ValorA == 0)
            {
                return "O valor de 'A' não pode ser zero em uma equação de 2º grau.";
            }

            CalcularDelta();

            if (delta < 0)
            {
                return "Não existem raízes reais (Delta negativo).";
            }

            double x1 = (-ValorB + Math.Sqrt(delta)) / (2 * ValorA);
            double x2 = (-ValorB - Math.Sqrt(delta)) / (2 * ValorA);
            
            return "Solução: (x1 = " + x1 + " , x2 = " + x2 + ")";
        }
    }
}