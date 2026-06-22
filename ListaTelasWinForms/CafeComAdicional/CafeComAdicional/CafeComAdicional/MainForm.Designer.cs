/*
 * Created by SharpDevelop.
 * User: aluno_iot
 * Date: 18/06/2026
 * Time: 10:51
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace CafeComAdicional
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.RadioButton rbtnNaoAcucar;
		private System.Windows.Forms.RadioButton rbtnSimAcucar;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.GroupBox groupBox2;
		private System.Windows.Forms.RadioButton rbtnNaoLeite;
		private System.Windows.Forms.RadioButton rbtnSimLeite;
		private System.Windows.Forms.Button btnPrepararCafe;
		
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
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.rbtnNaoAcucar = new System.Windows.Forms.RadioButton();
			this.rbtnSimAcucar = new System.Windows.Forms.RadioButton();
			this.label3 = new System.Windows.Forms.Label();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.rbtnNaoLeite = new System.Windows.Forms.RadioButton();
			this.rbtnSimLeite = new System.Windows.Forms.RadioButton();
			this.btnPrepararCafe = new System.Windows.Forms.Button();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(124, 25);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(133, 23);
			this.label1.TabIndex = 0;
			this.label1.Text = "Café + adicional";
			// 
			// label2
			// 
			this.label2.Location = new System.Drawing.Point(21, 69);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(200, 23);
			this.label2.TabIndex = 1;
			this.label2.Text = "Deseja adicionar açúcar?";
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.rbtnNaoAcucar);
			this.groupBox1.Controls.Add(this.rbtnSimAcucar);
			this.groupBox1.Location = new System.Drawing.Point(85, 95);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(200, 47);
			this.groupBox1.TabIndex = 2;
			this.groupBox1.TabStop = false;
			// 
			// rbtnNaoAcucar
			// 
			this.rbtnNaoAcucar.Location = new System.Drawing.Point(138, 17);
			this.rbtnNaoAcucar.Name = "rbtnNaoAcucar";
			this.rbtnNaoAcucar.Size = new System.Drawing.Size(56, 25);
			this.rbtnNaoAcucar.TabIndex = 3;
			this.rbtnNaoAcucar.TabStop = true;
			this.rbtnNaoAcucar.Text = "Não";
			this.rbtnNaoAcucar.UseVisualStyleBackColor = true;
			// 
			// rbtnSimAcucar
			// 
			this.rbtnSimAcucar.Location = new System.Drawing.Point(6, 17);
			this.rbtnSimAcucar.Name = "rbtnSimAcucar";
			this.rbtnSimAcucar.Size = new System.Drawing.Size(56, 24);
			this.rbtnSimAcucar.TabIndex = 3;
			this.rbtnSimAcucar.TabStop = true;
			this.rbtnSimAcucar.Text = "Sim";
			this.rbtnSimAcucar.UseVisualStyleBackColor = true;
			// 
			// label3
			// 
			this.label3.Location = new System.Drawing.Point(21, 163);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(179, 23);
			this.label3.TabIndex = 3;
			this.label3.Text = "Deseja adicionar leite?";
			// 
			// groupBox2
			// 
			this.groupBox2.Controls.Add(this.rbtnNaoLeite);
			this.groupBox2.Controls.Add(this.rbtnSimLeite);
			this.groupBox2.Location = new System.Drawing.Point(85, 189);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(200, 47);
			this.groupBox2.TabIndex = 4;
			this.groupBox2.TabStop = false;
			// 
			// rbtnNaoLeite
			// 
			this.rbtnNaoLeite.Location = new System.Drawing.Point(138, 17);
			this.rbtnNaoLeite.Name = "rbtnNaoLeite";
			this.rbtnNaoLeite.Size = new System.Drawing.Size(56, 24);
			this.rbtnNaoLeite.TabIndex = 5;
			this.rbtnNaoLeite.TabStop = true;
			this.rbtnNaoLeite.Text = "Não";
			this.rbtnNaoLeite.UseVisualStyleBackColor = true;
			// 
			// rbtnSimLeite
			// 
			this.rbtnSimLeite.Location = new System.Drawing.Point(6, 17);
			this.rbtnSimLeite.Name = "rbtnSimLeite";
			this.rbtnSimLeite.Size = new System.Drawing.Size(56, 24);
			this.rbtnSimLeite.TabIndex = 5;
			this.rbtnSimLeite.TabStop = true;
			this.rbtnSimLeite.Text = "Sim";
			this.rbtnSimLeite.UseVisualStyleBackColor = true;
			// 
			// btnPrepararCafe
			// 
			this.btnPrepararCafe.Location = new System.Drawing.Point(85, 252);
			this.btnPrepararCafe.Name = "btnPrepararCafe";
			this.btnPrepararCafe.Size = new System.Drawing.Size(200, 33);
			this.btnPrepararCafe.TabIndex = 5;
			this.btnPrepararCafe.Text = "Preparar café";
			this.btnPrepararCafe.UseVisualStyleBackColor = true;
			this.btnPrepararCafe.Click += new System.EventHandler(this.BtnPrepararCafeClick);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(384, 311);
			this.Controls.Add(this.btnPrepararCafe);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.label1);
			this.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
			this.Margin = new System.Windows.Forms.Padding(4);
			this.MaximizeBox = false;
			this.MinimizeBox = false;
			this.Name = "MainForm";
			this.ShowIcon = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Preparar café com adicional";
			this.groupBox1.ResumeLayout(false);
			this.groupBox2.ResumeLayout(false);
			this.ResumeLayout(false);

		}
	}
}
