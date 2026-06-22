using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ValidacaoAcesso
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			
			InitializeComponent();
			
		}
		void BtnValidarAcessoClick(object sender, EventArgs e)
		{
			int idade;
			
			if (!int.TryParse(txtIdade.Text, out idade))
            {
                ExibirMensagemErro(txtIdade);
                return;
            }
			
			String nome = txtNome.Text.Trim();
			
			if(idade >=18 && nome.Length > 3){
				MessageBox.Show("Acesso permitido!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Information);
			}else{
				MessageBox.Show("Acesso negado!", "Validação", MessageBoxButtons.OK, MessageBoxIcon.None);
			}
		
		}
			
			private void ExibirMensagemErro(TextBox campoIncorreto)
        {
            MessageBox.Show("Idade inválida!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
        }
			
		}
	}

