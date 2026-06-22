/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 09:14
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace QualificacaoVaga
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lblDiploma;
		private System.Windows.Forms.RadioButton rbtnSim;
		private System.Windows.Forms.RadioButton rbtnNao;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.TextBox txtIdade;
		private System.Windows.Forms.Button btnVerificar;
		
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
			this.lblDiploma = new System.Windows.Forms.Label();
			this.rbtnSim = new System.Windows.Forms.RadioButton();
			this.rbtnNao = new System.Windows.Forms.RadioButton();
			this.label2 = new System.Windows.Forms.Label();
			this.txtIdade = new System.Windows.Forms.TextBox();
			this.btnVerificar = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(96, 9);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(188, 24);
			this.label1.TabIndex = 0;
			this.label1.Text = "Qualificação para vaga";
			// 
			// lblDiploma
			// 
			this.lblDiploma.Location = new System.Drawing.Point(50, 56);
			this.lblDiploma.Name = "lblDiploma";
			this.lblDiploma.Size = new System.Drawing.Size(273, 23);
			this.lblDiploma.TabIndex = 1;
			this.lblDiploma.Text = "Possui diploma de Ensino Superior?";
			// 
			// rbtnSim
			// 
			this.rbtnSim.Location = new System.Drawing.Point(50, 91);
			this.rbtnSim.Name = "rbtnSim";
			this.rbtnSim.Size = new System.Drawing.Size(95, 24);
			this.rbtnSim.TabIndex = 2;
			this.rbtnSim.TabStop = true;
			this.rbtnSim.Text = "Sim";
			this.rbtnSim.UseVisualStyleBackColor = true;
			// 
			// rbtnNao
			// 
			this.rbtnNao.Location = new System.Drawing.Point(255, 91);
			this.rbtnNao.Name = "rbtnNao";
			this.rbtnNao.Size = new System.Drawing.Size(57, 24);
			this.rbtnNao.TabIndex = 3;
			this.rbtnNao.TabStop = true;
			this.rbtnNao.Text = "Não";
			this.rbtnNao.UseVisualStyleBackColor = true;
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(50, 133);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(52, 23);
			this.label2.TabIndex = 4;
			this.label2.Text = "Idade:";
			// 
			// txtIdade
			// 
			this.txtIdade.Location = new System.Drawing.Point(108, 130);
			this.txtIdade.Name = "txtIdade";
			this.txtIdade.Size = new System.Drawing.Size(204, 26);
			this.txtIdade.TabIndex = 5;
			this.txtIdade.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			// 
			// btnVerificar
			// 
			this.btnVerificar.Location = new System.Drawing.Point(108, 172);
			this.btnVerificar.Name = "btnVerificar";
			this.btnVerificar.Size = new System.Drawing.Size(204, 32);
			this.btnVerificar.TabIndex = 6;
			this.btnVerificar.Text = "Verificar qualificação";
			this.btnVerificar.UseVisualStyleBackColor = true;
			this.btnVerificar.Click += new System.EventHandler(this.BtnVerificarClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(384, 261);
			this.Controls.Add(this.btnVerificar);
			this.Controls.Add(this.txtIdade);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.rbtnNao);
			this.Controls.Add(this.rbtnSim);
			this.Controls.Add(this.lblDiploma);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Qualificação para vaga";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
