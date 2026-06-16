using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SituacaoAlunoRecuperacao
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnVerificarClick(object sender, EventArgs e)
		{
			Double nota1;
			Double nota2;
			Double nota3;
			Double resultado;
			
			
			nota1 = double.Parse(txtNota1.Text);
			nota2 = double.Parse(txtNota2.Text);
			nota3 = double.Parse(txtNota3.Text);
			resultado = (nota1 + nota2 + nota3) / 3;
			
			lblMedia.Text = resultado.ToString("F2");
			
			if (resultado >= 7){
				lblSituacao.Text = "APROVADO";
			}else if (resultado > 5 && resultado < 7){
				lblSituacao.Text = "RECUPERAÇÃO";
			}else if(resultado < 5){
				lblSituacao.Text = "REPROVADO";
			}
		}
	}
}
