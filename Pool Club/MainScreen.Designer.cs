namespace Pool_Club
{
    partial class MainScreen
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.usersToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountSettingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.logOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.peopleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ctrlPoolTable6 = new Pool_Club.ctrlPoolTable();
            this.ctrlPoolTable5 = new Pool_Club.ctrlPoolTable();
            this.ctrlPoolTable4 = new Pool_Club.ctrlPoolTable();
            this.ctrlPoolTable3 = new Pool_Club.ctrlPoolTable();
            this.ctrlPoolTable2 = new Pool_Club.ctrlPoolTable();
            this.ctrlPoolTable1 = new Pool_Club.ctrlPoolTable();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.AutoSize = false;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.usersToolStripMenuItem,
            this.resToolStripMenuItem,
            this.accountSettingsToolStripMenuItem,
            this.signOutToolStripMenuItem,
            this.peopleToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1525, 76);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // usersToolStripMenuItem
            // 
            this.usersToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.New_Application_64;
            this.usersToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.usersToolStripMenuItem.Name = "usersToolStripMenuItem";
            this.usersToolStripMenuItem.Size = new System.Drawing.Size(170, 72);
            this.usersToolStripMenuItem.Text = "Reservations";
            this.usersToolStripMenuItem.Click += new System.EventHandler(this.usersToolStripMenuItem_Click);
            // 
            // resToolStripMenuItem
            // 
            this.resToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.users_64;
            this.resToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.resToolStripMenuItem.Name = "resToolStripMenuItem";
            this.resToolStripMenuItem.Size = new System.Drawing.Size(122, 72);
            this.resToolStripMenuItem.Text = "Users";
            this.resToolStripMenuItem.Click += new System.EventHandler(this.resToolStripMenuItem_Click);
            // 
            // accountSettingsToolStripMenuItem
            // 
            this.accountSettingsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changePasswordToolStripMenuItem,
            this.logOutToolStripMenuItem});
            this.accountSettingsToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.account_settings_64;
            this.accountSettingsToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.accountSettingsToolStripMenuItem.Name = "accountSettingsToolStripMenuItem";
            this.accountSettingsToolStripMenuItem.Size = new System.Drawing.Size(198, 72);
            this.accountSettingsToolStripMenuItem.Text = "Account Settings";
            // 
            // changePasswordToolStripMenuItem
            // 
            this.changePasswordToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.ChangePassword;
            this.changePasswordToolStripMenuItem.Name = "changePasswordToolStripMenuItem";
            this.changePasswordToolStripMenuItem.Size = new System.Drawing.Size(207, 26);
            this.changePasswordToolStripMenuItem.Text = "Change Password";
            // 
            // logOutToolStripMenuItem
            // 
            this.logOutToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.sign_out_32__2;
            this.logOutToolStripMenuItem.Name = "logOutToolStripMenuItem";
            this.logOutToolStripMenuItem.Size = new System.Drawing.Size(207, 26);
            this.logOutToolStripMenuItem.Text = "Log Out";
            // 
            // signOutToolStripMenuItem
            // 
            this.signOutToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.SignOut_64;
            this.signOutToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.signOutToolStripMenuItem.Name = "signOutToolStripMenuItem";
            this.signOutToolStripMenuItem.Size = new System.Drawing.Size(142, 72);
            this.signOutToolStripMenuItem.Text = "Sign out";
            this.signOutToolStripMenuItem.Click += new System.EventHandler(this.signOutToolStripMenuItem_Click);
            // 
            // peopleToolStripMenuItem
            // 
            this.peopleToolStripMenuItem.Image = global::Pool_Club.Properties.Resources.People_64;
            this.peopleToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.peopleToolStripMenuItem.Name = "peopleToolStripMenuItem";
            this.peopleToolStripMenuItem.Size = new System.Drawing.Size(132, 72);
            this.peopleToolStripMenuItem.Text = "People";
            this.peopleToolStripMenuItem.Click += new System.EventHandler(this.peopleToolStripMenuItem_Click);
            // 
            // ctrlPoolTable6
            // 
            this.ctrlPoolTable6.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ctrlPoolTable6.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlPoolTable6.Location = new System.Drawing.Point(1018, 481);
            this.ctrlPoolTable6.Name = "ctrlPoolTable6";
            this.ctrlPoolTable6.PricePerSecond = 1F;
            this.ctrlPoolTable6.Size = new System.Drawing.Size(497, 376);
            this.ctrlPoolTable6.TabIndex = 5;
            this.ctrlPoolTable6.TableNumber = 6;
            this.ctrlPoolTable6.OnGameEnded += new System.EventHandler<Pool_Club.ctrlPoolTable.GameEndedEventArgs>(this.ctrlPoolTable6_OnGameEnded);
            // 
            // ctrlPoolTable5
            // 
            this.ctrlPoolTable5.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ctrlPoolTable5.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlPoolTable5.Location = new System.Drawing.Point(515, 481);
            this.ctrlPoolTable5.Name = "ctrlPoolTable5";
            this.ctrlPoolTable5.PricePerSecond = 1F;
            this.ctrlPoolTable5.Size = new System.Drawing.Size(497, 376);
            this.ctrlPoolTable5.TabIndex = 4;
            this.ctrlPoolTable5.TableNumber = 5;
            this.ctrlPoolTable5.OnGameEnded += new System.EventHandler<Pool_Club.ctrlPoolTable.GameEndedEventArgs>(this.ctrlPoolTable6_OnGameEnded);
            // 
            // ctrlPoolTable4
            // 
            this.ctrlPoolTable4.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ctrlPoolTable4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlPoolTable4.Location = new System.Drawing.Point(12, 481);
            this.ctrlPoolTable4.Name = "ctrlPoolTable4";
            this.ctrlPoolTable4.PricePerSecond = 1F;
            this.ctrlPoolTable4.Size = new System.Drawing.Size(497, 376);
            this.ctrlPoolTable4.TabIndex = 3;
            this.ctrlPoolTable4.TableNumber = 4;
            this.ctrlPoolTable4.OnGameEnded += new System.EventHandler<Pool_Club.ctrlPoolTable.GameEndedEventArgs>(this.ctrlPoolTable6_OnGameEnded);
            // 
            // ctrlPoolTable3
            // 
            this.ctrlPoolTable3.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ctrlPoolTable3.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlPoolTable3.Location = new System.Drawing.Point(1018, 99);
            this.ctrlPoolTable3.Name = "ctrlPoolTable3";
            this.ctrlPoolTable3.PricePerSecond = 1F;
            this.ctrlPoolTable3.Size = new System.Drawing.Size(497, 376);
            this.ctrlPoolTable3.TabIndex = 2;
            this.ctrlPoolTable3.TableNumber = 3;
            this.ctrlPoolTable3.OnGameEnded += new System.EventHandler<Pool_Club.ctrlPoolTable.GameEndedEventArgs>(this.ctrlPoolTable6_OnGameEnded);
            // 
            // ctrlPoolTable2
            // 
            this.ctrlPoolTable2.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ctrlPoolTable2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlPoolTable2.Location = new System.Drawing.Point(515, 99);
            this.ctrlPoolTable2.Name = "ctrlPoolTable2";
            this.ctrlPoolTable2.PricePerSecond = 1F;
            this.ctrlPoolTable2.Size = new System.Drawing.Size(497, 376);
            this.ctrlPoolTable2.TabIndex = 1;
            this.ctrlPoolTable2.TableNumber = 2;
            this.ctrlPoolTable2.OnGameEnded += new System.EventHandler<Pool_Club.ctrlPoolTable.GameEndedEventArgs>(this.ctrlPoolTable6_OnGameEnded);
            // 
            // ctrlPoolTable1
            // 
            this.ctrlPoolTable1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ctrlPoolTable1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.ctrlPoolTable1.Location = new System.Drawing.Point(12, 99);
            this.ctrlPoolTable1.Name = "ctrlPoolTable1";
            this.ctrlPoolTable1.PricePerSecond = 1F;
            this.ctrlPoolTable1.Size = new System.Drawing.Size(497, 376);
            this.ctrlPoolTable1.TabIndex = 0;
            this.ctrlPoolTable1.TableNumber = 1;
            this.ctrlPoolTable1.OnGameEnded += new System.EventHandler<Pool_Club.ctrlPoolTable.GameEndedEventArgs>(this.ctrlPoolTable6_OnGameEnded);
            this.ctrlPoolTable1.Load += new System.EventHandler(this.ctrlPoolTable1_Load);
            // 
            // MainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.ClientSize = new System.Drawing.Size(1525, 852);
            this.Controls.Add(this.ctrlPoolTable6);
            this.Controls.Add(this.ctrlPoolTable5);
            this.Controls.Add(this.ctrlPoolTable4);
            this.Controls.Add(this.ctrlPoolTable3);
            this.Controls.Add(this.ctrlPoolTable2);
            this.Controls.Add(this.ctrlPoolTable1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "MainScreen";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private ctrlPoolTable ctrlPoolTable1;
        private ctrlPoolTable ctrlPoolTable2;
        private ctrlPoolTable ctrlPoolTable3;
        private ctrlPoolTable ctrlPoolTable4;
        private ctrlPoolTable ctrlPoolTable5;
        private ctrlPoolTable ctrlPoolTable6;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem usersToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem resToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountSettingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem changePasswordToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem logOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem signOutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem peopleToolStripMenuItem;
    }
}

