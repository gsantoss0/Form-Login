/*
 * Created by SharpDevelop.
 * User: Guilherme
 * Date: 17/06/2026
 * Time: 19:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace PermissaoDirigir
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.CheckBox chkSim;
		private System.Windows.Forms.CheckBox chkNao;
		private System.Windows.Forms.Button btnVerificarDirecao;
		private System.Windows.Forms.Label label3;
		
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
			this.label2 = new System.Windows.Forms.Label();
			this.chkSim = new System.Windows.Forms.CheckBox();
			this.chkNao = new System.Windows.Forms.CheckBox();
			this.btnVerificarDirecao = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Location = new System.Drawing.Point(26, 78);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(58, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(81, 75);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(151, 26);
			this.txtIdade.TabIndex = 1;
			this.txtIdade.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(26, 114);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(234, 23);
			this.label2.TabIndex = 2;
			this.label2.Text = "Possui carteira de motorista?";
			// 
			// chkSim
			// 
			this.chkSim.Location = new System.Drawing.Point(26, 150);
			this.chkSim.Name = "chkSim";
			this.chkSim.Size = new System.Drawing.Size(58, 24);
			this.chkSim.TabIndex = 3;
			this.chkSim.Text = "Sim";
			this.chkSim.UseVisualStyleBackColor = true;
			this.chkSim.CheckedChanged += new System.EventHandler(this.ChkSimCheckedChanged);
			// 
			// chkNao
			// 
			this.chkNao.Location = new System.Drawing.Point(183, 150);
			this.chkNao.Name = "chkNao";
			this.chkNao.Size = new System.Drawing.Size(77, 24);
			this.chkNao.TabIndex = 4;
			this.chkNao.Text = "Não";
			this.chkNao.UseVisualStyleBackColor = true;
			this.chkNao.CheckedChanged += new System.EventHandler(this.ChkNaoCheckedChanged);
			// 
			// btnVerificarDirecao
			// 
			this.btnVerificarDirecao.Location = new System.Drawing.Point(59, 191);
			this.btnVerificarDirecao.Name = "btnVerificarDirecao";
			this.btnVerificarDirecao.Size = new System.Drawing.Size(143, 38);
			this.btnVerificarDirecao.TabIndex = 5;
			this.btnVerificarDirecao.Text = "Verficar direção ";
			this.btnVerificarDirecao.UseVisualStyleBackColor = true;
			this.btnVerificarDirecao.Click += new System.EventHandler(this.BtnVerificarDirecaoClick);
			// 
			// label3
			// 
			this.label3.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(12, 33);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(255, 23);
			this.label3.TabIndex = 6;
			this.label3.Text = "Verificar permissão para dirigir";
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(268, 261);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.btnVerificarDirecao);
			this.Controls.Add(this.chkNao);
			this.Controls.Add(this.chkSim);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Permissão para dirigir";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
