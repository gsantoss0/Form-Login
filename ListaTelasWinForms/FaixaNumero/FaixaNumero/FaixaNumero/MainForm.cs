using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace FaixaNumero
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnValidarNumeroClick(object sender, EventArgs e)
		{
			int inteiro;
			inteiro = int.Parse(txtNumero.Text);
			
			if (inteiro < 0 || inteiro > 10){
				lblResultado.Text = "Número inválido!";
			}else{
				lblResultado.Text = "Número válido!";
			}
		}
	}
}
