/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 09:18
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace MaiorNumero
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNumero1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtNumero2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtNumero3;
		private System.Windows.Forms.Button btnVerificarMaior;
		
		private System.Windows.Forms.Label label5;
		
		
		private System.Windows.Forms.Label lblNumeroEncontrado;
		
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
			this.txtNumero1 = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.txtNumero2 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtNumero3 = new System.Windows.Forms.TextBox();
			this.btnVerificarMaior = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.lblNumeroEncontrado = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(12, 89);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(131, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Primeiro número:";
			// 
			// txtNumero1
			// 
			this.txtNumero1.Location = new System.Drawing.Point(12, 115);
			this.txtNumero1.Name = "txtNumero1";
			this.txtNumero1.Size = new System.Drawing.Size(186, 26);
			this.txtNumero1.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(12, 153);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(131, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Segundo número:";
			// 
			// txtNumero2
			// 
			this.txtNumero2.Location = new System.Drawing.Point(12, 179);
			this.txtNumero2.Name = "txtNumero2";
			this.txtNumero2.Size = new System.Drawing.Size(186, 26);
			this.txtNumero2.TabIndex = 3;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(12, 218);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(131, 23);
			this.label3.TabIndex = 4;
			this.label3.Text = "Terceiro número:";
			// 
			// txtNumero3
			// 
			this.txtNumero3.Location = new System.Drawing.Point(12, 244);
			this.txtNumero3.Name = "txtNumero3";
			this.txtNumero3.Size = new System.Drawing.Size(186, 26);
			this.txtNumero3.TabIndex = 5;
			// 
			// btnVerificarMaior
			// 
			this.btnVerificarMaior.Location = new System.Drawing.Point(284, 132);
			this.btnVerificarMaior.Name = "btnVerificarMaior";
			this.btnVerificarMaior.Size = new System.Drawing.Size(136, 61);
			this.btnVerificarMaior.TabIndex = 6;
			this.btnVerificarMaior.Text = "Encontre maior valor";
			this.btnVerificarMaior.UseVisualStyleBackColor = true;
			this.btnVerificarMaior.Click += new System.EventHandler(this.BtnVerificarMaiorClick);
			// 
			// label5
			// 
			this.label5.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(70, 35);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(334, 23);
			this.label5.TabIndex = 8;
			this.label5.Text = "Encontre o maior valor entre três números";
			// 
			// lblNumeroEncontrado
			// 
			this.lblNumeroEncontrado.AutoSize = true;
			this.lblNumeroEncontrado.Location = new System.Drawing.Point(273, 218);
			this.lblNumeroEncontrado.Name = "lblNumeroEncontrado";
			this.lblNumeroEncontrado.Size = new System.Drawing.Size(0, 18);
			this.lblNumeroEncontrado.TabIndex = 9;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.lblNumeroEncontrado);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnVerificarMaior);
			this.Controls.Add(this.txtNumero3);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtNumero2);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtNumero1);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Verificar maior número";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}