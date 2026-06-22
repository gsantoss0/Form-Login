using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ClubeBeneficios
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerficarClubeClick(object sender, EventArgs e)
		{
			string resposta;
			resposta = txtResposta.Text;
			
			if (resposta == "não"){
				lblResultado.Text = "Por favor, atualize sua inscrição para continuar usufruindo dos benefícios do clube.";
			}else if (resposta == "sim"){
				lblResultado.Text = "OK";
			}
		}
	}
}
