namespace FinalProjectJavaToCSharp
{
    partial class Form2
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
            this.components = new System.ComponentModel.Container();
            this.lblHits = new System.Windows.Forms.Label();
            this.lblMisses = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.picTarget = new System.Windows.Forms.PictureBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.picTarget)).BeginInit();
            this.SuspendLayout();
            // 
            // lblHits
            // 
            this.lblHits.AutoSize = true;
            this.lblHits.Location = new System.Drawing.Point(12, 9);
            this.lblHits.Name = "lblHits";
            this.lblHits.Size = new System.Drawing.Size(28, 13);
            this.lblHits.TabIndex = 1;
            this.lblHits.Text = "Hits:";
            // 
            // lblMisses
            // 
            this.lblMisses.AutoSize = true;
            this.lblMisses.Location = new System.Drawing.Point(148, 12);
            this.lblMisses.Name = "lblMisses";
            this.lblMisses.Size = new System.Drawing.Size(42, 13);
            this.lblMisses.TabIndex = 2;
            this.lblMisses.Text = "Misses:";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Location = new System.Drawing.Point(297, 9);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(86, 13);
            this.lblTime.TabIndex = 3;
            this.lblTime.Text = "Time Remaining:";
            // 
            // picTarget
            // 
            this.picTarget.BackColor = System.Drawing.Color.Yellow;
            this.picTarget.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picTarget.Location = new System.Drawing.Point(229, 180);
            this.picTarget.Name = "picTarget";
            this.picTarget.Size = new System.Drawing.Size(96, 84);
            this.picTarget.TabIndex = 0;
            this.picTarget.TabStop = false;
            this.picTarget.MouseClick += new System.Windows.Forms.MouseEventHandler(this.picTarget_MouseClick);
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 789);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblMisses);
            this.Controls.Add(this.lblHits);
            this.Controls.Add(this.picTarget);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Form2_Load);
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.Form2_KeyPress);
            this.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Form2_MouseClick);
            ((System.ComponentModel.ISupportInitialize)(this.picTarget)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picTarget;
        private System.Windows.Forms.Label lblHits;
        private System.Windows.Forms.Label lblMisses;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Timer timer1;
    }
}