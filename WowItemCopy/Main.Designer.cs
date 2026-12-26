namespace WowItemCopy
{
    partial class Main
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
            this.tboxName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSingleCopy = new System.Windows.Forms.Button();
            this.btnAllCopy = new System.Windows.Forms.Button();
            this.rbPVE = new System.Windows.Forms.RadioButton();
            this.rbPVP = new System.Windows.Forms.RadioButton();
            this.tboxInfo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnTalentInfo = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.cboxClass = new System.Windows.Forms.ComboBox();
            this.cboxTalent = new System.Windows.Forms.ComboBox();
            this.btnLoadCharInfo = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // tboxName
            // 
            this.tboxName.Location = new System.Drawing.Point(58, 14);
            this.tboxName.Name = "tboxName";
            this.tboxName.Size = new System.Drawing.Size(100, 21);
            this.tboxName.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 12);
            this.label1.TabIndex = 10;
            this.label1.Text = "角色名";
            // 
            // btnSingleCopy
            // 
            this.btnSingleCopy.Location = new System.Drawing.Point(81, 130);
            this.btnSingleCopy.Name = "btnSingleCopy";
            this.btnSingleCopy.Size = new System.Drawing.Size(75, 23);
            this.btnSingleCopy.TabIndex = 31;
            this.btnSingleCopy.Text = "单个复制";
            this.btnSingleCopy.UseVisualStyleBackColor = true;
            this.btnSingleCopy.Click += new System.EventHandler(this.btnPVE_Click);
            // 
            // btnAllCopy
            // 
            this.btnAllCopy.Location = new System.Drawing.Point(164, 130);
            this.btnAllCopy.Name = "btnAllCopy";
            this.btnAllCopy.Size = new System.Drawing.Size(75, 23);
            this.btnAllCopy.TabIndex = 32;
            this.btnAllCopy.Text = "全部复制";
            this.btnAllCopy.UseVisualStyleBackColor = true;
            this.btnAllCopy.Click += new System.EventHandler(this.btnAllCopy_Click);
            // 
            // rbPVE
            // 
            this.rbPVE.AutoSize = true;
            this.rbPVE.Checked = true;
            this.rbPVE.Location = new System.Drawing.Point(13, 41);
            this.rbPVE.Name = "rbPVE";
            this.rbPVE.Size = new System.Drawing.Size(41, 16);
            this.rbPVE.TabIndex = 14;
            this.rbPVE.TabStop = true;
            this.rbPVE.Text = "PVE";
            this.rbPVE.UseVisualStyleBackColor = true;
            // 
            // rbPVP
            // 
            this.rbPVP.AutoSize = true;
            this.rbPVP.Location = new System.Drawing.Point(60, 41);
            this.rbPVP.Name = "rbPVP";
            this.rbPVP.Size = new System.Drawing.Size(41, 16);
            this.rbPVP.TabIndex = 16;
            this.rbPVP.Text = "PVP";
            this.rbPVP.UseVisualStyleBackColor = true;
            // 
            // tboxInfo
            // 
            this.tboxInfo.Location = new System.Drawing.Point(14, 166);
            this.tboxInfo.Multiline = true;
            this.tboxInfo.Name = "tboxInfo";
            this.tboxInfo.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.tboxInfo.Size = new System.Drawing.Size(297, 222);
            this.tboxInfo.TabIndex = 99;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(13, 388);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(0, 12);
            this.label6.TabIndex = 25;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 395);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 12);
            this.label7.TabIndex = 26;
            this.label7.Text = "版本号:1.10";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Enabled = false;
            this.label8.Location = new System.Drawing.Point(98, 43);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 12);
            this.label8.TabIndex = 10;
            // 
            // btnTalentInfo
            // 
            this.btnTalentInfo.Location = new System.Drawing.Point(212, 71);
            this.btnTalentInfo.Name = "btnTalentInfo";
            this.btnTalentInfo.Size = new System.Drawing.Size(64, 23);
            this.btnTalentInfo.TabIndex = 30;
            this.btnTalentInfo.Text = "天赋说明";
            this.btnTalentInfo.UseVisualStyleBackColor = true;
            this.btnTalentInfo.Click += new System.EventHandler(this.btnTalentInfo_Click);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(11, 76);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(29, 12);
            this.label9.TabIndex = 28;
            this.label9.Text = "天赋";
            // 
            // cboxClass
            // 
            this.cboxClass.FormattingEnabled = true;
            this.cboxClass.Location = new System.Drawing.Point(46, 73);
            this.cboxClass.Name = "cboxClass";
            this.cboxClass.Size = new System.Drawing.Size(77, 20);
            this.cboxClass.TabIndex = 20;
            // 
            // cboxTalent
            // 
            this.cboxTalent.FormattingEnabled = true;
            this.cboxTalent.Location = new System.Drawing.Point(129, 73);
            this.cboxTalent.Name = "cboxTalent";
            this.cboxTalent.Size = new System.Drawing.Size(77, 20);
            this.cboxTalent.TabIndex = 22;
            // 
            // btnLoadCharInfo
            // 
            this.btnLoadCharInfo.Location = new System.Drawing.Point(164, 12);
            this.btnLoadCharInfo.Name = "btnLoadCharInfo";
            this.btnLoadCharInfo.Size = new System.Drawing.Size(64, 23);
            this.btnLoadCharInfo.TabIndex = 13;
            this.btnLoadCharInfo.Text = "加载";
            this.btnLoadCharInfo.UseVisualStyleBackColor = true;
            this.btnLoadCharInfo.Click += new System.EventHandler(this.tboxLoadChar_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.ClientSize = new System.Drawing.Size(327, 413);
            this.Controls.Add(this.btnLoadCharInfo);
            this.Controls.Add(this.cboxTalent);
            this.Controls.Add(this.cboxClass);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.btnTalentInfo);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.tboxInfo);
            this.Controls.Add(this.rbPVP);
            this.Controls.Add(this.rbPVE);
            this.Controls.Add(this.btnAllCopy);
            this.Controls.Add(this.tboxName);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSingleCopy);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "WowItemCopy";
            this.Load += new System.EventHandler(this.Main_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox tboxName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSingleCopy;
        private System.Windows.Forms.Button btnAllCopy;
        private System.Windows.Forms.RadioButton rbPVE;
        private System.Windows.Forms.RadioButton rbPVP;
        private System.Windows.Forms.TextBox tboxInfo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button btnTalentInfo;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cboxClass;
        private System.Windows.Forms.ComboBox cboxTalent;
        private System.Windows.Forms.Button btnLoadCharInfo;
    }
}