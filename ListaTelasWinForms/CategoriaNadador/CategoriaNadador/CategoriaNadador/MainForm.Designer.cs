/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 17/06/2026
 * Time: 10:42
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace CategoriaNadador
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Button btnClassificar;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblClassificacao;
		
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
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.btnClassificar = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.lblClassificacao = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(37, 100);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(143, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Idade do nadador:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(186, 97);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(90, 26);
			this.txtIdade.TabIndex = 1;
			this.txtIdade.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnClassificar
			// 
			this.btnClassificar.Location = new System.Drawing.Point(80, 129);
			this.btnClassificar.Name = "btnClassificar";
			this.btnClassificar.Size = new System.Drawing.Size(163, 34);
			this.btnClassificar.TabIndex = 2;
			this.btnClassificar.Text = "Classificar";
			this.btnClassificar.UseVisualStyleBackColor = true;
			this.btnClassificar.Click += new System.EventHandler(this.BtnClassificarClick);
			// 
			// label2
			// 
			this.label2.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(61, 25);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(206, 42);
			this.label2.TabIndex = 3;
			this.label2.Text = "Classificação de categoria de nadador";
			this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			// 
			// lblClassificacao
			// 
			this.lblClassificacao.Location = new System.Drawing.Point(96, 178);
			this.lblClassificacao.Name = "lblClassificacao";
			this.lblClassificacao.Size = new System.Drawing.Size(163, 23);
			this.lblClassificacao.TabIndex = 4;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(329, 246);
			this.Controls.Add(this.lblClassificacao);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.btnClassificar);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Categoria de nadador";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
