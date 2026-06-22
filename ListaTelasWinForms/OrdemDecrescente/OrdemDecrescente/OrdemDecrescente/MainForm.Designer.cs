/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 10:12
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace OrdemDecrescente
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
		private System.Windows.Forms.Button btnOrdenar;
		private System.Windows.Forms.Label lblOrdem;
		private System.Windows.Forms.Label label4;
		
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
			this.btnOrdenar = new System.Windows.Forms.Button();
			this.lblOrdem = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(32, 89);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(100, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Número 1:";
			// 
			// txtNumero1
			// 
			this.txtNumero1.Location = new System.Drawing.Point(32, 115);
			this.txtNumero1.Name = "txtNumero1";
			this.txtNumero1.Size = new System.Drawing.Size(192, 26);
			this.txtNumero1.TabIndex = 1;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(32, 155);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Número 2:";
			// 
			// txtNumero2
			// 
			this.txtNumero2.Location = new System.Drawing.Point(32, 181);
			this.txtNumero2.Name = "txtNumero2";
			this.txtNumero2.Size = new System.Drawing.Size(192, 26);
			this.txtNumero2.TabIndex = 3;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(32, 222);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 4;
			this.label3.Text = "Número 3:";
			// 
			// txtNumero3
			// 
			this.txtNumero3.Location = new System.Drawing.Point(32, 248);
			this.txtNumero3.Name = "txtNumero3";
			this.txtNumero3.Size = new System.Drawing.Size(192, 26);
			this.txtNumero3.TabIndex = 5;
			// 
			// btnOrdenar
			// 
			this.btnOrdenar.Location = new System.Drawing.Point(281, 115);
			this.btnOrdenar.Name = "btnOrdenar";
			this.btnOrdenar.Size = new System.Drawing.Size(165, 26);
			this.btnOrdenar.TabIndex = 6;
			this.btnOrdenar.Text = "Ordenar";
			this.btnOrdenar.UseVisualStyleBackColor = true;
			this.btnOrdenar.Click += new System.EventHandler(this.BtnOrdenarClick);
			// 
			// lblOrdem
			// 
			this.lblOrdem.Location = new System.Drawing.Point(281, 167);
			this.lblOrdem.Name = "lblOrdem";
			this.lblOrdem.Size = new System.Drawing.Size(165, 171);
			this.lblOrdem.TabIndex = 7;
			// 
			// label4
			// 
			this.label4.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(44, 37);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(392, 23);
			this.label4.TabIndex = 8;
			this.label4.Text = "Encontre a ordem decrescente entre três números";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.lblOrdem);
			this.Controls.Add(this.btnOrdenar);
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
			this.Text = "Ordem decrescente";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
