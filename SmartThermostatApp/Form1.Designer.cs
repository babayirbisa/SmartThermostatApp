namespace SmartThermostatApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            lblCurrentState = new Label();
            lblCurrentTemp = new Label();
            lblDesiredTemp = new Label();
            btnIncrease = new Button();
            btnDecrease = new Button();
            btnOnOff = new Button();
            listBoxLog = new ListBox();
            timerFsm = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // lblCurrentState
            // 
            lblCurrentState.AutoSize = true;
            lblCurrentState.Location = new Point(32, 23);
            lblCurrentState.Name = "lblCurrentState";
            lblCurrentState.Size = new Size(57, 20);
            lblCurrentState.TabIndex = 0;
            lblCurrentState.Text = "cur stat";
            // 
            // lblCurrentTemp
            // 
            lblCurrentTemp.AutoSize = true;
            lblCurrentTemp.Location = new Point(255, 23);
            lblCurrentTemp.Name = "lblCurrentTemp";
            lblCurrentTemp.Size = new Size(68, 20);
            lblCurrentTemp.TabIndex = 1;
            lblCurrentTemp.Text = "cur temp";
            // 
            // lblDesiredTemp
            // 
            lblDesiredTemp.AutoSize = true;
            lblDesiredTemp.Location = new Point(255, 52);
            lblDesiredTemp.Name = "lblDesiredTemp";
            lblDesiredTemp.Size = new Size(97, 20);
            lblDesiredTemp.TabIndex = 2;
            lblDesiredTemp.Text = "desired temp";
            // 
            // btnIncrease
            // 
            btnIncrease.Location = new Point(147, 61);
            btnIncrease.Name = "btnIncrease";
            btnIncrease.Size = new Size(94, 29);
            btnIncrease.TabIndex = 4;
            btnIncrease.Text = "↑ t°C";
            btnIncrease.UseVisualStyleBackColor = true;
            btnIncrease.Click += btnIncrease_Click;
            // 
            // btnDecrease
            // 
            btnDecrease.Location = new Point(147, 110);
            btnDecrease.Name = "btnDecrease";
            btnDecrease.Size = new Size(94, 29);
            btnDecrease.TabIndex = 5;
            btnDecrease.Text = "↓ t°C";
            btnDecrease.UseVisualStyleBackColor = true;
            btnDecrease.Click += btnDecrease_Click;
            // 
            // btnOnOff
            // 
            btnOnOff.Location = new Point(23, 86);
            btnOnOff.Name = "btnOnOff";
            btnOnOff.Size = new Size(94, 29);
            btnOnOff.TabIndex = 6;
            btnOnOff.Text = "on off";
            btnOnOff.UseVisualStyleBackColor = true;
            btnOnOff.Click += btnOnOff_Click;
            // 
            // listBoxLog
            // 
            listBoxLog.FormattingEnabled = true;
            listBoxLog.Location = new Point(12, 145);
            listBoxLog.Name = "listBoxLog";
            listBoxLog.Size = new Size(642, 364);
            listBoxLog.TabIndex = 7;
            // 
            // timerFsm
            // 
            timerFsm.Tick += timerFsm_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(666, 522);
            Controls.Add(listBoxLog);
            Controls.Add(btnOnOff);
            Controls.Add(btnDecrease);
            Controls.Add(btnIncrease);
            Controls.Add(lblDesiredTemp);
            Controls.Add(lblCurrentTemp);
            Controls.Add(lblCurrentState);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MaximumSize = new Size(684, 569);
            MinimumSize = new Size(684, 569);
            Name = "Form1";
            Text = "Умный термостат";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCurrentState;
        private Label lblCurrentTemp;
        private Label lblDesiredTemp;
        private Button btnIncrease;
        private Button btnDecrease;
        private Button btnOnOff;
        private ListBox listBoxLog;
        private System.Windows.Forms.Timer timerFsm;
    }
}
