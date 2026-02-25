namespace Pool_Club
{
    partial class frmName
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
            this.rtbName = new System.Windows.Forms.RichTextBox();
            this.btnSetName = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // rtbName
            // 
            this.rtbName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbName.Location = new System.Drawing.Point(151, 105);
            this.rtbName.Name = "rtbName";
            this.rtbName.Size = new System.Drawing.Size(248, 47);
            this.rtbName.TabIndex = 0;
            this.rtbName.Text = "";
            this.rtbName.Validating += new System.ComponentModel.CancelEventHandler(this.richTextBox1_Validating);
            // 
            // btnSetName
            // 
            this.btnSetName.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnSetName.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSetName.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSetName.Location = new System.Drawing.Point(174, 191);
            this.btnSetName.Name = "btnSetName";
            this.btnSetName.Size = new System.Drawing.Size(197, 56);
            this.btnSetName.TabIndex = 1;
            this.btnSetName.Text = "Set";
            this.btnSetName.UseVisualStyleBackColor = false;
            this.btnSetName.Click += new System.EventHandler(this.btnSetName_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(146, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(268, 29);
            this.label1.TabIndex = 2;
            this.label1.Text = "Set Customer Name : ";
            // 
            // frmName
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackgroundImage = global::Pool_Club.Properties.Resources._360_F_376384664_jgfRRL7D6knUH4QxR4gFBjs3SHt7928j;
            this.ClientSize = new System.Drawing.Size(543, 357);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSetName);
            this.Controls.Add(this.rtbName);
            this.Name = "frmName";
            this.Text = "frmName";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RichTextBox rtbName;
        private System.Windows.Forms.Button btnSetName;
        private System.Windows.Forms.Label label1;
    }
}