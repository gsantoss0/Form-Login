/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 10:17
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace ValidacaoAcesso
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Button btnValidarAcesso;
		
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
			this.txtNome = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.btnValidarAcesso = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(105, 19);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(170, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Validação de acesso";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(30, 69);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(56, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nome:";
			// 
			// txtNome
			// 
			this.txtNome.Location = new System.Drawing.Point(81, 66);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(265, 26);
			this.txtNome.TabIndex = 2;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(105, 114);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(56, 23);
			this.label3.TabIndex = 3;
			this.label3.Text = "Idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(156, 111);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(107, 26);
			this.txtIdade.TabIndex = 4;
			this.txtIdade.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnValidarAcesso
			// 
			this.btnValidarAcesso.Location = new System.Drawing.Point(105, 165);
			this.btnValidarAcesso.Name = "btnValidarAcesso";
			this.btnValidarAcesso.Size = new System.Drawing.Size(158, 39);
			this.btnValidarAcesso.TabIndex = 5;
			this.btnValidarAcesso.Text = "Validar acesso";
			this.btnValidarAcesso.UseVisualStyleBackColor = true;
			this.btnValidarAcesso.Click += new System.EventHandler(this.BtnValidarAcessoClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(384, 261);
			this.Controls.Add(this.btnValidarAcesso);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.txtNome);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Validação de acesso";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
