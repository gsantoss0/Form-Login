using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace QualificacaoVaga
{
	
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarClick(object sender, EventArgs e)
		{
			int idade;
			idade = int.Parse(txtIdade.Text);
			
			if(idade > 21 && rbtnSim.Checked){
				MessageBox.Show("Parabéns, você está qualificado para a vaga!","Verificação", MessageBoxButtons.OK, MessageBoxIcon.Information);
			} else{
				MessageBox.Show("Você não atende os requisitos da vaga.", "Verificação", MessageBoxButtons.OK, MessageBoxIcon.None);
			}
		}
	}
}
