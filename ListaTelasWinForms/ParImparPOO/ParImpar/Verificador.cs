using System;

namespace ParImpar
{
	public class Verificador
	{
		private int numero;
		
		public int Numero
		{
			get{return numero;}
			set{numero = value;}
		}
		
		public string Verificar(){
			if (Numero % 2 == 0){
				return "NÚMERO PAR";
			}else{
				return "NÚMERO ÍMPAR";
			}
		}
	}
}
