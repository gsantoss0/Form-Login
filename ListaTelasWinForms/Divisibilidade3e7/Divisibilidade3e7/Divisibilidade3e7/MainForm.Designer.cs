/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 08:28
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace Divisibilidade3e7
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtNumero;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Button btnVerficarDivisibilidad;
		private System.Windows.Forms.Label lblVerificacao;
		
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
			this.label2 = new System.Windows.Forms.Label();
			this.btnVerficarDivisibilidad = new System.Windows.Forms.Button();
			this.lblVerificacao = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(28, 98);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(135, 18);
			this.label1.TabIndex = 0;
			this.label1.Text = "Digite um número:";
			// 
			// txtNumero
			// 
			this.txtNumero.Location = new System.Drawing.Point(159, 95);
			this.txtNumero.Name = "txtNumero";
			this.txtNumero.Size = new System.Drawing.Size(219, 26);
			this.txtNumero.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(101, 31);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(277, 43);
			this.label2.TabIndex = 2;
			this.label2.Text = "Verifique se um número é divisível por 3 e 7 simultaneamente";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// btnVerficarDivisibilidad
			// 
			this.btnVerficarDivisibilidad.Location = new System.Drawing.Point(159, 154);
			this.btnVerficarDivisibilidad.Name = "btnVerficarDivisibilidad";
			this.btnVerficarDivisibilidad.Size = new System.Drawing.Size(122, 47);
			this.btnVerficarDivisibilidad.TabIndex = 3;
			this.btnVerficarDivisibilidad.Text = "Verificar divisibilidade";
			this.btnVerficarDivisibilidad.UseVisualStyleBackColor = true;
			this.btnVerficarDivisibilidad.Click += new System.EventHandler(this.BtnVerficarDivisibilidadClick);
			// 
			// lblVerificacao
			// 
			this.lblVerificacao.AutoSize = true;
			this.lblVerificacao.Location = new System.Drawing.Point(69, 222);
			this.lblVerificacao.Name = "lblVerificacao";
			this.lblVerificacao.Size = new System.Drawing.Size(0, 18);
			this.lblVerificacao.TabIndex = 4;
			this.lblVerificacao.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 301);
			this.Controls.Add(this.lblVerificacao);
			this.Controls.Add(this.btnVerficarDivisibilidad);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtNumero);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Número divisível por 3 e 7";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
