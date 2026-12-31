namespace Pool_Club_ControlProject
{
    partial class ManageTableTimer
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.gbTableManager = new System.Windows.Forms.GroupBox();
            this.lblTime = new System.Windows.Forms.Label();
            this.btnEnd = new System.Windows.Forms.Button();
            this.btnStart_Stop = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblPlayerName = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gbTableManager.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.gbTableManager.Controls.Add(this.lblTime);
            this.gbTableManager.Controls.Add(this.btnEnd);
            this.gbTableManager.Controls.Add(this.btnStart_Stop);
            this.gbTableManager.Controls.Add(this.pictureBox1);
            this.gbTableManager.Controls.Add(this.lblPlayerName);
            this.gbTableManager.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gbTableManager.Font = new System.Drawing.Font("Stencil", 20.25F, System.Drawing.FontStyle.Bold);
            this.gbTableManager.ForeColor = System.Drawing.Color.White;
            this.gbTableManager.Location = new System.Drawing.Point(0, 0);
            this.gbTableManager.Name = "groupBox1";
            this.gbTableManager.Size = new System.Drawing.Size(753, 481);
            this.gbTableManager.TabIndex = 0;
            this.gbTableManager.TabStop = false;
            this.gbTableManager.Text = "Tabel";
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.Font = new System.Drawing.Font("Stencil", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(222, 401);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(223, 57);
            this.lblTime.TabIndex = 4;
            this.lblTime.Text = "00:00:00";
            // 
            // btnEnd
            // 
            this.btnEnd.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnEnd.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnEnd.FlatAppearance.BorderSize = 5;
            this.btnEnd.Font = new System.Drawing.Font("Stencil", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnEnd.ForeColor = System.Drawing.Color.White;
            this.btnEnd.Location = new System.Drawing.Point(565, 210);
            this.btnEnd.Name = "btnEnd";
            this.btnEnd.Size = new System.Drawing.Size(168, 62);
            this.btnEnd.TabIndex = 3;
            this.btnEnd.Text = "End";
            this.btnEnd.UseVisualStyleBackColor = false;
            this.btnEnd.Click += new System.EventHandler(this.btnEnd_Click);
            // 
            // btnStart_Stop
            // 
            this.btnStart_Stop.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnStart_Stop.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnStart_Stop.FlatAppearance.BorderSize = 5;
            this.btnStart_Stop.Font = new System.Drawing.Font("Stencil", 20.25F, System.Drawing.FontStyle.Bold);
            this.btnStart_Stop.ForeColor = System.Drawing.Color.White;
            this.btnStart_Stop.Location = new System.Drawing.Point(565, 123);
            this.btnStart_Stop.Name = "btnStart_Stop";
            this.btnStart_Stop.Size = new System.Drawing.Size(168, 62);
            this.btnStart_Stop.TabIndex = 2;
            this.btnStart_Stop.Text = "Start";
            this.btnStart_Stop.UseVisualStyleBackColor = false;
            this.btnStart_Stop.Click += new System.EventHandler(this.btnStart_Stop_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Pool_Club_ControlProject.Properties.Resources.vecteezy_billiard_eight_ball_flame_badge_15269970;
            this.pictureBox1.Location = new System.Drawing.Point(54, 105);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(463, 275);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            // 
            // label1
            // 
            this.lblPlayerName.AutoSize = true;
            this.lblPlayerName.Font = new System.Drawing.Font("Stencil", 20.25F, System.Drawing.FontStyle.Bold);
            this.lblPlayerName.Location = new System.Drawing.Point(301, 37);
            this.lblPlayerName.Name = "label1";
            this.lblPlayerName.Size = new System.Drawing.Size(144, 32);
            this.lblPlayerName.TabIndex = 0;
            this.lblPlayerName.Text = "Player 1";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // ManageTableTimer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Controls.Add(this.gbTableManager);
            this.Name = "ManageTableTimer";
            this.Size = new System.Drawing.Size(753, 481);
            this.gbTableManager.ResumeLayout(false);
            this.gbTableManager.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbTableManager;
        private System.Windows.Forms.Label lblPlayerName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnStart_Stop;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Button btnEnd;
        private System.Windows.Forms.Timer timer1;
    }
}
