/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 16/06/2026
 * Time: 10:56
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace SituacaoAluno
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox txtNota1;
		private System.Windows.Forms.TextBox txtNota2;
		private System.Windows.Forms.TextBox txtNota3;
		private System.Windows.Forms.Button btnCalculoMedia;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.Label lblMedia;
		private System.Windows.Forms.Label lblSituacao;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.TextBox txtNome;
		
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
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.txtNota1 = new System.Windows.Forms.TextBox();
			this.txtNota2 = new System.Windows.Forms.TextBox();
			this.txtNota3 = new System.Windows.Forms.TextBox();
			this.btnCalculoMedia = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.label6 = new System.Windows.Forms.Label();
			this.lblMedia = new System.Windows.Forms.Label();
			this.lblSituacao = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.txtNome = new System.Windows.Forms.TextBox();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(98, 32);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(281, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Verificar média e situação do aluno";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(33, 88);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(100, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nota 1:";
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(33, 124);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(100, 23);
			this.label3.TabIndex = 2;
			this.label3.Text = "Nota 2:";
			// 
			// label4
			// 
			this.label4.Location = new System.Drawing.Point(33, 160);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(100, 23);
			this.label4.TabIndex = 3;
			this.label4.Text = "Nota 3:";
			// 
			// txtNota1
			// 
			this.txtNota1.Location = new System.Drawing.Point(88, 85);
			this.txtNota1.Name = "txtNota1";
			this.txtNota1.Size = new System.Drawing.Size(307, 26);
			this.txtNota1.TabIndex = 4;
			// 
			// txtNota2
			// 
			this.txtNota2.Location = new System.Drawing.Point(88, 121);
			this.txtNota2.Name = "txtNota2";
			this.txtNota2.Size = new System.Drawing.Size(307, 26);
			this.txtNota2.TabIndex = 5;
			// 
			// txtNota3
			// 
			this.txtNota3.Location = new System.Drawing.Point(88, 157);
			this.txtNota3.Name = "txtNota3";
			this.txtNota3.Size = new System.Drawing.Size(307, 26);
			this.txtNota3.TabIndex = 6;
			// 
			// btnCalculoMedia
			// 
			this.btnCalculoMedia.Location = new System.Drawing.Point(162, 202);
			this.btnCalculoMedia.Name = "btnCalculoMedia";
			this.btnCalculoMedia.Size = new System.Drawing.Size(150, 37);
			this.btnCalculoMedia.TabIndex = 7;
			this.btnCalculoMedia.Text = "Calcular média";
			this.btnCalculoMedia.UseVisualStyleBackColor = true;
			this.btnCalculoMedia.Click += new System.EventHandler(this.BtnCalculoMediaClick);
			// 
			// label5
			// 
			this.label5.Location = new System.Drawing.Point(33, 242);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(132, 23);
			this.label5.TabIndex = 8;
			this.label5.Text = "Média do aluno:";
			// 
			// label6
			// 
			this.label6.Location = new System.Drawing.Point(33, 265);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(132, 23);
			this.label6.TabIndex = 9;
			this.label6.Text = "Situação:";
			// 
			// lblMedia
			// 
			this.lblMedia.AutoSize = true;
			this.lblMedia.Location = new System.Drawing.Point(214, 242);
			this.lblMedia.Name = "lblMedia";
			this.lblMedia.Size = new System.Drawing.Size(0, 18);
			this.lblMedia.TabIndex = 10;
			// 
			// lblSituacao
			// 
			this.lblSituacao.AutoSize = true;
			this.lblSituacao.Location = new System.Drawing.Point(198, 265);
			this.lblSituacao.Name = "lblSituacao";
			this.lblSituacao.Size = new System.Drawing.Size(0, 18);
			this.lblSituacao.TabIndex = 11;
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Location = new System.Drawing.Point(33, 59);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(54, 18);
			this.label7.TabIndex = 12;
			this.label7.Text = "Nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(88, 53);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(307, 26);
			this.txtNome.TabIndex = 13;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(484, 361);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.lblSituacao);
			this.Controls.Add(this.lblMedia);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnCalculoMedia);
			this.Controls.Add(this.txtNota3);
			this.Controls.Add(this.txtNota2);
			this.Controls.Add(this.txtNota1);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Situação do aluno";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
