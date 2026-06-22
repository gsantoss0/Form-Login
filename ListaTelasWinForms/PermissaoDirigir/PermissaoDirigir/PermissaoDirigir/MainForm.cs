using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PermissaoDirigir
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        void BtnVerificarDirecaoClick(object sender, EventArgs e)
        {
            int idade;
            
            if (!int.TryParse(txtIdade.Text, out idade))
            {
                ExibirMensagemErro(txtIdade);
                return;
            }
            
            if (idade >= 18 && chkSim.Checked)
            {
                MessageBox.Show("Você tem permissão para dirigir!", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            } 
            else
            {
                MessageBox.Show("Você não tem permissão para dirigir.", "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void ExibirMensagemErro(TextBox campoIncorreto)
        {
            MessageBox.Show("Idade inválida!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        
        void ChkSimCheckedChanged(object sender, EventArgs e)
        {
            if (chkSim.Checked) 
            {
                chkNao.Checked = false;
            }
        }
        
        
        void ChkNaoCheckedChanged(object sender, EventArgs e)
        {
            if (chkNao.Checked) 
            {
                chkSim.Checked = false;
            }
        }
    } 
} 