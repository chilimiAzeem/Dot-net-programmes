namespace Dot_net_programmes
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.edydhf = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // edydhf
            // 
            this.edydhf.AutoSize = true;
            this.edydhf.BackColor = System.Drawing.Color.Cyan;
            this.edydhf.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.edydhf.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.edydhf.Location = new System.Drawing.Point(221, 154);
            this.edydhf.Name = "edydhf";
            this.edydhf.Size = new System.Drawing.Size(46, 18);
            this.edydhf.TabIndex = 0;
            this.edydhf.Text = "label1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.edydhf);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label edydhf;
    }
}