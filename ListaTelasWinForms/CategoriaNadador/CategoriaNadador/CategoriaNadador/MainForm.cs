using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace CategoriaNadador
{

	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnClassificarClick(object sender, EventArgs e)
		{
			double idade;

            if (!double.TryParse(txtIdade.Text, out idade)){
                ExibirMensagemErro(txtIdade);
                return;
			}
			
			idade = double.Parse(txtIdade.Text);
			if(idade >= 5 && idade <= 7){
				lblClassificacao.Text = "Categoria: Infantil A";
			}
			if (idade >= 8 && idade <= 10){
				lblClassificacao.Text = "Categoria: Infantil B";
			}
			if (idade >= 11 && idade <= 13){
				lblClassificacao.Text = "Categoria: Juvenil A";
			}
			if (idade >= 14 && idade <= 17){
				lblClassificacao.Text = "Categoria: Juvenil B";
			}
			if (idade > 18){
				lblClassificacao.Text = "Categoria: Sênior";
			}
			
		}
		
		
			private void ExibirMensagemErro(TextBox campoIncorreto)
        	{
            MessageBox.Show("Por favor, preencha o campo apenas com números!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        	}
		}
            
	}
