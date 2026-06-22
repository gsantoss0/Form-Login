using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace MaiorNumero
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        void BtnVerificarMaiorClick(object sender, EventArgs e)
        {
            
            double num1;
            double num2;
            double num3;

            // 1. Valida o primeiro número
            if (!double.TryParse(txtNumero1.Text, out num1))
            {
                ExibirMensagemErro(txtNumero1);
                return;
            }

            // 2. Valida o segundo número
            if (!double.TryParse(txtNumero2.Text, out num2))
            {
                ExibirMensagemErro(txtNumero2);
                return;
            }

            // 3. Valida o terceiro número
            if (!double.TryParse(txtNumero3.Text, out num3))
            {
                ExibirMensagemErro(txtNumero3);
                return;
            }

            
            double maior = Math.Max(num1, Math.Max(num2, num3));
            
            
            lblNumeroEncontrado.Text = "O maior número é: " + maior;
        }

        // Método auxiliar para exibir o erro, limpar e focar no campo correto
        private void ExibirMensagemErro(TextBox campoIncorreto)
        {
            MessageBox.Show("Por favor, preencha todos os campos apenas com números válidos!", "Erro de Digitação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            
        }
    }
}