namespace persec2026_Windows_dev_interview_thanapon
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblTask = new System.Windows.Forms.Label();
            this.cmbTaskSelector = new System.Windows.Forms.ComboBox();
            this.lblInput1 = new System.Windows.Forms.Label();
            this.txtInput1 = new System.Windows.Forms.TextBox();
            this.lblInput2 = new System.Windows.Forms.Label();
            this.txtInput2 = new System.Windows.Forms.TextBox();
            this.lblInput3 = new System.Windows.Forms.Label();
            this.txtInput3 = new System.Windows.Forms.TextBox();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnRunSamples = new System.Windows.Forms.Button();
            this.lblHelp = new System.Windows.Forms.Label();
            this.txtHelp = new System.Windows.Forms.RichTextBox();
            this.lblResult = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(18, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(403, 25);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Persec 2026 Windows Developer Interview";
            // 
            // lblTask
            // 
            this.lblTask.AutoSize = true;
            this.lblTask.Location = new System.Drawing.Point(20, 64);
            this.lblTask.Name = "lblTask";
            this.lblTask.Size = new System.Drawing.Size(66, 13);
            this.lblTask.TabIndex = 1;
            this.lblTask.Text = "Select a task";
            // 
            // cmbTaskSelector
            // 
            this.cmbTaskSelector.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cmbTaskSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTaskSelector.FormattingEnabled = true;
            this.cmbTaskSelector.Location = new System.Drawing.Point(23, 82);
            this.cmbTaskSelector.Name = "cmbTaskSelector";
            this.cmbTaskSelector.Size = new System.Drawing.Size(934, 21);
            this.cmbTaskSelector.TabIndex = 2;
            this.cmbTaskSelector.SelectedIndexChanged += new System.EventHandler(this.cmbTaskSelector_SelectedIndexChanged);
            // 
            // lblInput1
            // 
            this.lblInput1.AutoSize = true;
            this.lblInput1.Location = new System.Drawing.Point(20, 123);
            this.lblInput1.Name = "lblInput1";
            this.lblInput1.Size = new System.Drawing.Size(39, 13);
            this.lblInput1.TabIndex = 3;
            this.lblInput1.Text = "Input 1";
            // 
            // txtInput1
            // 
            this.txtInput1.AcceptsReturn = true;
            this.txtInput1.AcceptsTab = true;
            this.txtInput1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInput1.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtInput1.Location = new System.Drawing.Point(23, 141);
            this.txtInput1.Multiline = true;
            this.txtInput1.Name = "txtInput1";
            this.txtInput1.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInput1.Size = new System.Drawing.Size(934, 62);
            this.txtInput1.TabIndex = 4;
            // 
            // lblInput2
            // 
            this.lblInput2.AutoSize = true;
            this.lblInput2.Location = new System.Drawing.Point(20, 217);
            this.lblInput2.Name = "lblInput2";
            this.lblInput2.Size = new System.Drawing.Size(39, 13);
            this.lblInput2.TabIndex = 5;
            this.lblInput2.Text = "Input 2";
            // 
            // txtInput2
            // 
            this.txtInput2.AcceptsReturn = true;
            this.txtInput2.AcceptsTab = true;
            this.txtInput2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInput2.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtInput2.Location = new System.Drawing.Point(23, 235);
            this.txtInput2.Multiline = true;
            this.txtInput2.Name = "txtInput2";
            this.txtInput2.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtInput2.Size = new System.Drawing.Size(934, 62);
            this.txtInput2.TabIndex = 6;
            // 
            // lblInput3
            // 
            this.lblInput3.AutoSize = true;
            this.lblInput3.Location = new System.Drawing.Point(20, 311);
            this.lblInput3.Name = "lblInput3";
            this.lblInput3.Size = new System.Drawing.Size(39, 13);
            this.lblInput3.TabIndex = 7;
            this.lblInput3.Text = "Input 3";
            // 
            // txtInput3
            // 
            this.txtInput3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtInput3.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtInput3.Location = new System.Drawing.Point(23, 329);
            this.txtInput3.Name = "txtInput3";
            this.txtInput3.Size = new System.Drawing.Size(934, 23);
            this.txtInput3.TabIndex = 8;
            // 
            // btnRun
            // 
            this.btnRun.Location = new System.Drawing.Point(23, 370);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(142, 36);
            this.btnRun.TabIndex = 9;
            this.btnRun.Text = "Run selected task";
            this.btnRun.UseVisualStyleBackColor = true;
            this.btnRun.Click += new System.EventHandler(this.btnRun_Click);
            // 
            // btnRunSamples
            // 
            this.btnRunSamples.Location = new System.Drawing.Point(180, 370);
            this.btnRunSamples.Name = "btnRunSamples";
            this.btnRunSamples.Size = new System.Drawing.Size(178, 36);
            this.btnRunSamples.TabIndex = 10;
            this.btnRunSamples.Text = "Run PDF sample cases";
            this.btnRunSamples.UseVisualStyleBackColor = true;
            this.btnRunSamples.Click += new System.EventHandler(this.btnRunSamples_Click);
            // 
            // lblHelp
            // 
            this.lblHelp.AutoSize = true;
            this.lblHelp.Location = new System.Drawing.Point(20, 423);
            this.lblHelp.Name = "lblHelp";
            this.lblHelp.Size = new System.Drawing.Size(29, 13);
            this.lblHelp.TabIndex = 11;
            this.lblHelp.Text = "Help";
            // 
            // txtHelp
            // 
            this.txtHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtHelp.BackColor = System.Drawing.SystemColors.Window;
            this.txtHelp.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtHelp.Location = new System.Drawing.Point(23, 441);
            this.txtHelp.Name = "txtHelp";
            this.txtHelp.ReadOnly = true;
            this.txtHelp.Size = new System.Drawing.Size(934, 72);
            this.txtHelp.TabIndex = 12;
            this.txtHelp.Text = "";
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(20, 528);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(37, 13);
            this.lblResult.TabIndex = 13;
            this.lblResult.Text = "Result";
            // 
            // txtResult
            // 
            this.txtResult.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtResult.BackColor = System.Drawing.SystemColors.Window;
            this.txtResult.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtResult.Location = new System.Drawing.Point(23, 546);
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.Size = new System.Drawing.Size(934, 161);
            this.txtResult.TabIndex = 14;
            this.txtResult.Text = "";
            // 
            // Form1
            // 
            this.AcceptButton = this.btnRun;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 726);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.txtHelp);
            this.Controls.Add(this.lblHelp);
            this.Controls.Add(this.btnRunSamples);
            this.Controls.Add(this.btnRun);
            this.Controls.Add(this.txtInput3);
            this.Controls.Add(this.lblInput3);
            this.Controls.Add(this.txtInput2);
            this.Controls.Add(this.lblInput2);
            this.Controls.Add(this.txtInput1);
            this.Controls.Add(this.lblInput1);
            this.Controls.Add(this.cmbTaskSelector);
            this.Controls.Add(this.lblTask);
            this.Controls.Add(this.lblTitle);
            this.MinimumSize = new System.Drawing.Size(900, 700);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Persec 2026 Windows Developer Interview";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblTask;
        private System.Windows.Forms.ComboBox cmbTaskSelector;
        private System.Windows.Forms.Label lblInput1;
        private System.Windows.Forms.TextBox txtInput1;
        private System.Windows.Forms.Label lblInput2;
        private System.Windows.Forms.TextBox txtInput2;
        private System.Windows.Forms.Label lblInput3;
        private System.Windows.Forms.TextBox txtInput3;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnRunSamples;
        private System.Windows.Forms.Label lblHelp;
        private System.Windows.Forms.RichTextBox txtHelp;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.RichTextBox txtResult;
    }
}
