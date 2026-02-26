namespace sportsStats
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.navPanel = new System.Windows.Forms.Panel();
            this.scheduleButton = new System.Windows.Forms.Button();
            this.statsButton = new System.Windows.Forms.Button();
            this.playersButton = new System.Windows.Forms.Button();
            this.teamsButton = new System.Windows.Forms.Button();
            this.logoLabel = new System.Windows.Forms.Label();
            this.sportPickerPanel = new System.Windows.Forms.Panel();
            this.soccerButton = new System.Windows.Forms.RadioButton();
            this.hockeyButton = new System.Windows.Forms.RadioButton();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.playersHockeyControl = new sportsStats.PlayersHockeyControl();
            this.teamsHockeyControl = new sportsStats.TeamsHockeyControl();
            this.navPanel.SuspendLayout();
            this.sportPickerPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // navPanel
            // 
            this.navPanel.Controls.Add(this.scheduleButton);
            this.navPanel.Controls.Add(this.statsButton);
            this.navPanel.Controls.Add(this.playersButton);
            this.navPanel.Controls.Add(this.teamsButton);
            this.navPanel.Controls.Add(this.logoLabel);
            this.navPanel.Controls.Add(this.sportPickerPanel);
            this.navPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.navPanel.Location = new System.Drawing.Point(0, 0);
            this.navPanel.Name = "navPanel";
            this.navPanel.Size = new System.Drawing.Size(200, 450);
            this.navPanel.TabIndex = 0;
            // 
            // scheduleButton
            // 
            this.scheduleButton.FlatAppearance.BorderSize = 0;
            this.scheduleButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.scheduleButton.Location = new System.Drawing.Point(0, 232);
            this.scheduleButton.Name = "scheduleButton";
            this.scheduleButton.Size = new System.Drawing.Size(200, 43);
            this.scheduleButton.TabIndex = 1;
            this.scheduleButton.Text = "Schedule";
            this.scheduleButton.UseVisualStyleBackColor = true;
            this.scheduleButton.Click += new System.EventHandler(this.scheduleButton_Click);
            // 
            // statsButton
            // 
            this.statsButton.FlatAppearance.BorderSize = 0;
            this.statsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.statsButton.Location = new System.Drawing.Point(0, 189);
            this.statsButton.Name = "statsButton";
            this.statsButton.Size = new System.Drawing.Size(200, 43);
            this.statsButton.TabIndex = 1;
            this.statsButton.Text = "Stats";
            this.statsButton.UseVisualStyleBackColor = true;
            this.statsButton.Click += new System.EventHandler(this.statsButton_Click);
            // 
            // playersButton
            // 
            this.playersButton.FlatAppearance.BorderSize = 0;
            this.playersButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.playersButton.Location = new System.Drawing.Point(0, 146);
            this.playersButton.Name = "playersButton";
            this.playersButton.Size = new System.Drawing.Size(200, 43);
            this.playersButton.TabIndex = 1;
            this.playersButton.Text = "Players";
            this.playersButton.UseVisualStyleBackColor = true;
            this.playersButton.Click += new System.EventHandler(this.playersButton_Click);
            // 
            // teamsButton
            // 
            this.teamsButton.FlatAppearance.BorderSize = 0;
            this.teamsButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.teamsButton.Location = new System.Drawing.Point(0, 103);
            this.teamsButton.Name = "teamsButton";
            this.teamsButton.Size = new System.Drawing.Size(200, 43);
            this.teamsButton.TabIndex = 1;
            this.teamsButton.Text = "Teams";
            this.teamsButton.UseVisualStyleBackColor = true;
            this.teamsButton.Click += new System.EventHandler(this.teamsButton_Click);
            // 
            // logoLabel
            // 
            this.logoLabel.AutoSize = true;
            this.logoLabel.Location = new System.Drawing.Point(68, 24);
            this.logoLabel.Name = "logoLabel";
            this.logoLabel.Size = new System.Drawing.Size(64, 13);
            this.logoLabel.TabIndex = 0;
            this.logoLabel.Text = "Sports Stats";
            // 
            // sportPickerPanel
            // 
            this.sportPickerPanel.Controls.Add(this.soccerButton);
            this.sportPickerPanel.Controls.Add(this.hockeyButton);
            this.sportPickerPanel.Location = new System.Drawing.Point(0, 53);
            this.sportPickerPanel.Name = "sportPickerPanel";
            this.sportPickerPanel.Size = new System.Drawing.Size(200, 44);
            this.sportPickerPanel.TabIndex = 1;
            // 
            // soccerButton
            // 
            this.soccerButton.Appearance = System.Windows.Forms.Appearance.Button;
            this.soccerButton.FlatAppearance.BorderSize = 0;
            this.soccerButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.soccerButton.Location = new System.Drawing.Point(100, 2);
            this.soccerButton.Name = "soccerButton";
            this.soccerButton.Size = new System.Drawing.Size(88, 40);
            this.soccerButton.TabIndex = 0;
            this.soccerButton.TabStop = true;
            this.soccerButton.Text = "Soccer";
            this.soccerButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.soccerButton.UseVisualStyleBackColor = true;
            // 
            // hockeyButton
            // 
            this.hockeyButton.Appearance = System.Windows.Forms.Appearance.Button;
            this.hockeyButton.FlatAppearance.BorderSize = 0;
            this.hockeyButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hockeyButton.Location = new System.Drawing.Point(12, 2);
            this.hockeyButton.Name = "hockeyButton";
            this.hockeyButton.Size = new System.Drawing.Size(88, 40);
            this.hockeyButton.TabIndex = 0;
            this.hockeyButton.TabStop = true;
            this.hockeyButton.Text = "Hockey";
            this.hockeyButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.hockeyButton.UseVisualStyleBackColor = true;
            // 
            // contentPanel
            // 
            this.contentPanel.Controls.Add(this.playersHockeyControl);
            this.contentPanel.Controls.Add(this.teamsHockeyControl);
            this.contentPanel.Location = new System.Drawing.Point(206, 55);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(582, 395);
            this.contentPanel.TabIndex = 1;
            // 
            // playersHockeyControl
            // 
            this.playersHockeyControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.playersHockeyControl.Location = new System.Drawing.Point(0, 0);
            this.playersHockeyControl.Name = "playersHockeyControl";
            this.playersHockeyControl.Size = new System.Drawing.Size(582, 395);
            this.playersHockeyControl.TabIndex = 1;
            // 
            // teamsHockeyControl
            // 
            this.teamsHockeyControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.teamsHockeyControl.Location = new System.Drawing.Point(0, 0);
            this.teamsHockeyControl.Name = "teamsHockeyControl";
            this.teamsHockeyControl.Size = new System.Drawing.Size(582, 395);
            this.teamsHockeyControl.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.navPanel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sport Stats";
            this.navPanel.ResumeLayout(false);
            this.navPanel.PerformLayout();
            this.sportPickerPanel.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel navPanel;
        private System.Windows.Forms.Panel sportPickerPanel;
        private System.Windows.Forms.Label logoLabel;
        private System.Windows.Forms.RadioButton soccerButton;
        private System.Windows.Forms.RadioButton hockeyButton;
        private System.Windows.Forms.Button scheduleButton;
        private System.Windows.Forms.Button statsButton;
        private System.Windows.Forms.Button playersButton;
        private System.Windows.Forms.Button teamsButton;
        private System.Windows.Forms.Panel contentPanel;
        private TeamsHockeyControl teamsHockeyControl;
        private PlayersHockeyControl playersHockeyControl;
    }
}

