/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 20/06/2026
 * Time: 17:06
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ConfirmacaoCancelamento
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtResposta;
		private System.Windows.Forms.Button btnVerificarCancelamento;
		private System.Windows.Forms.Label lblResultado;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.txtResposta = new System.Windows.Forms.TextBox();
			this.btnVerificarCancelamento = new System.Windows.Forms.Button();
			this.lblResultado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(94, 30);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(291, 34);
			this.label1.TabIndex = 0;
			this.label1.Text = "Confirmação de cancelamento";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(45, 109);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(340, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Você deseja cancelar a operação? (sim/não)";
			// 
			// txtResposta
			// 
			this.txtResposta.Location = new System.Drawing.Point(45, 135);
			this.txtResposta.Name = "txtResposta";
			this.txtResposta.Size = new System.Drawing.Size(381, 26);
			this.txtResposta.TabIndex = 2;
			// 
			// btnVerificarCancelamento
			// 
			this.btnVerificarCancelamento.Location = new System.Drawing.Point(132, 187);
			this.btnVerificarCancelamento.Name = "btnVerificarCancelamento";
			this.btnVerificarCancelamento.Size = new System.Drawing.Size(220, 51);
			this.btnVerificarCancelamento.TabIndex = 3;
			this.btnVerificarCancelamento.Text = "Verificar cancelamento";
			this.btnVerificarCancelamento.UseVisualStyleBackColor = true;
			this.btnVerificarCancelamento.Click += new System.EventHandler(this.BtnVerificarCancelamentoClick);
			// 
			// lblResultado
			// 
			this.lblResultado.Location = new System.Drawing.Point(45, 259);
			this.lblResultado.Name = "lblResultado";
			this.lblResultado.Size = new System.Drawing.Size(381, 23);
			this.lblResultado.TabIndex = 4;
			this.lblResultado.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.lblResultado);
			this.Controls.Add(this.btnVerificarCancelamento);
			this.Controls.Add(this.txtResposta);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Confirmação de cancelamento";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
