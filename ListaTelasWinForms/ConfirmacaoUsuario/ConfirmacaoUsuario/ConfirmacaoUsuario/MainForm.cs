using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ConfirmacaoUsuario
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarUsuarioClick(object sender, EventArgs e)
		{
			string resposta;
			resposta = txtNome.Text;
			
			if (resposta == "Wilson" || resposta == "Gloria"){
				lblResultado.Text = "Olá, bem vindo(a) de volta!";
			}else{
				lblResultado.Text = "Resposta inválida!";
			}
		}
		
	}
}
