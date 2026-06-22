/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 08:46
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Divisibilidade10e5e2
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Button btnVerificarDivisores;
		private System.Windows.Forms.Label lblVerficacao10;
		private System.Windows.Forms.Label lblVerificacao5;
		private System.Windows.Forms.Label lblVerificacao2;
		private System.Windows.Forms.Label label2;
		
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
			this.txtNumero = new System.Windows.Forms.TextBox();
			this.btnVerificarDivisores = new System.Windows.Forms.Button();
			this.lblVerficacao10 = new System.Windows.Forms.Label();
			this.lblVerificacao5 = new System.Windows.Forms.Label();
			this.lblVerificacao2 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(47, 103);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(142, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Digite um número:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(183, 100);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(215, 26);
			this.txtNumero.TabIndex = 1;
			// 
			// btnVerificarDivisores
			// 
			this.btnVerificarDivisores.Location = new System.Drawing.Point(183, 141);
			this.btnVerificarDivisores.Name = "btnVerificarDivisores";
			this.btnVerificarDivisores.Size = new System.Drawing.Size(215, 32);
			this.btnVerificarDivisores.TabIndex = 2;
			this.btnVerificarDivisores.Text = "Verificar divisores";
			this.btnVerificarDivisores.UseVisualStyleBackColor = true;
			this.btnVerificarDivisores.Click += new System.EventHandler(this.BtnVerificarDivisoresClick);
			// 
			// lblVerficacao10
			// 
			this.lblVerficacao10.AutoSize = true;
			this.lblVerficacao10.Location = new System.Drawing.Point(118, 193);
			this.lblVerficacao10.Name = "lblVerficacao10";
			this.lblVerficacao10.Size = new System.Drawing.Size(0, 18);
			this.lblVerficacao10.TabIndex = 3;
			this.lblVerficacao10.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// lblVerificacao5
			// 
			this.lblVerificacao5.AutoSize = true;
			this.lblVerificacao5.Location = new System.Drawing.Point(118, 225);
			this.lblVerificacao5.Name = "lblVerificacao5";
			this.lblVerificacao5.Size = new System.Drawing.Size(0, 18);
			this.lblVerificacao5.TabIndex = 4;
			this.lblVerificacao5.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// lblVerificacao2
			// 
			this.lblVerificacao2.AutoSize = true;
			this.lblVerificacao2.Location = new System.Drawing.Point(118, 254);
			this.lblVerificacao2.Name = "lblVerificacao2";
			this.lblVerificacao2.Size = new System.Drawing.Size(0, 18);
			this.lblVerificacao2.TabIndex = 5;
			this.lblVerificacao2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(107, 34);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(246, 46);
			this.label2.TabIndex = 6;
			this.label2.Text = "Verifique se um número é divisível por 10, por 5, ou por 2";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 309);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lblVerificacao2);
			this.Controls.Add(this.lblVerificacao5);
			this.Controls.Add(this.lblVerficacao10);
			this.Controls.Add(this.btnVerificarDivisores);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Divisibilidade por 10, 5 e 2";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
