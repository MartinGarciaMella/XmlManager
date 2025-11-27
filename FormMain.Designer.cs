namespace XmlManager
{
    partial class FormMain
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
            txtXmlFileFullPath = new TextBox();
            label2 = new Label();
            label3 = new Label();
            cboProfiles = new ComboBox();
            btProfileNew = new Button();
            statusStrip1 = new StatusStrip();
            stripStatusMain = new ToolStripStatusLabel();
            label4 = new Label();
            txtItem01 = new TextBox();
            txtItem02 = new TextBox();
            label5 = new Label();
            txtItem03 = new TextBox();
            label6 = new Label();
            btProfileSave = new Button();
            btnProfileDelete = new Button();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtXmlFileFullPath
            // 
            txtXmlFileFullPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtXmlFileFullPath.Font = new Font("Courier New", 9F);
            txtXmlFileFullPath.Location = new Point(192, 23);
            txtXmlFileFullPath.Name = "txtXmlFileFullPath";
            txtXmlFileFullPath.ReadOnly = true;
            txtXmlFileFullPath.Size = new Size(596, 21);
            txtXmlFileFullPath.TabIndex = 2;
            txtXmlFileFullPath.Text = "txtXmlFileFullPath";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(81, 26);
            label2.Name = "label2";
            label2.Size = new Size(101, 15);
            label2.TabIndex = 4;
            label2.Text = "Xml File Full Path:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(81, 84);
            label3.Name = "label3";
            label3.Size = new Size(78, 15);
            label3.TabIndex = 5;
            label3.Text = "Select Profile:";
            // 
            // cboProfiles
            // 
            cboProfiles.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            cboProfiles.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProfiles.FormattingEnabled = true;
            cboProfiles.Location = new Point(192, 83);
            cboProfiles.Name = "cboProfiles";
            cboProfiles.Size = new Size(438, 23);
            cboProfiles.Sorted = true;
            cboProfiles.TabIndex = 6;
            cboProfiles.SelectedIndexChanged += cboProfiles_SelectedIndexChanged;
            // 
            // btProfileNew
            // 
            btProfileNew.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btProfileNew.Location = new Point(636, 84);
            btProfileNew.Name = "btProfileNew";
            btProfileNew.Size = new Size(75, 23);
            btProfileNew.TabIndex = 7;
            btProfileNew.Text = "New";
            btProfileNew.UseVisualStyleBackColor = true;
            btProfileNew.Click += btnProfileNew_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { stripStatusMain });
            statusStrip1.Location = new Point(0, 350);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(800, 22);
            statusStrip1.TabIndex = 8;
            statusStrip1.Text = "statusStrip1";
            // 
            // stripStatusMain
            // 
            stripStatusMain.AutoToolTip = true;
            stripStatusMain.Name = "stripStatusMain";
            stripStatusMain.Size = new Size(89, 17);
            stripStatusMain.Text = "stripStatusMain";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(81, 114);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 9;
            label4.Text = "Item 01:";
            // 
            // txtItem01
            // 
            txtItem01.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtItem01.Font = new Font("Courier New", 9F);
            txtItem01.Location = new Point(192, 114);
            txtItem01.Name = "txtItem01";
            txtItem01.Size = new Size(515, 21);
            txtItem01.TabIndex = 10;
            // 
            // txtItem02
            // 
            txtItem02.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtItem02.Font = new Font("Courier New", 9F);
            txtItem02.Location = new Point(192, 141);
            txtItem02.Name = "txtItem02";
            txtItem02.Size = new Size(515, 21);
            txtItem02.TabIndex = 12;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(81, 141);
            label5.Name = "label5";
            label5.Size = new Size(49, 15);
            label5.TabIndex = 11;
            label5.Text = "Item 02:";
            // 
            // txtItem03
            // 
            txtItem03.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtItem03.Font = new Font("Courier New", 9F);
            txtItem03.Location = new Point(192, 168);
            txtItem03.Name = "txtItem03";
            txtItem03.Size = new Size(515, 21);
            txtItem03.TabIndex = 14;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(81, 168);
            label6.Name = "label6";
            label6.Size = new Size(49, 15);
            label6.TabIndex = 13;
            label6.Text = "Item 03:";
            // 
            // btProfileSave
            // 
            btProfileSave.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btProfileSave.Location = new Point(713, 112);
            btProfileSave.Name = "btProfileSave";
            btProfileSave.Size = new Size(75, 23);
            btProfileSave.TabIndex = 15;
            btProfileSave.Text = "Save";
            btProfileSave.UseVisualStyleBackColor = true;
            btProfileSave.Click += btProfileSave_Click;
            // 
            // btnProfileDelete
            // 
            btnProfileDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnProfileDelete.Location = new Point(713, 84);
            btnProfileDelete.Name = "btnProfileDelete";
            btnProfileDelete.Size = new Size(75, 23);
            btnProfileDelete.TabIndex = 16;
            btnProfileDelete.Text = "Delete";
            btnProfileDelete.UseVisualStyleBackColor = true;
            btnProfileDelete.Click += btnProfileDelete_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 372);
            Controls.Add(btnProfileDelete);
            Controls.Add(btProfileSave);
            Controls.Add(txtItem03);
            Controls.Add(label6);
            Controls.Add(txtItem02);
            Controls.Add(label5);
            Controls.Add(txtItem01);
            Controls.Add(label4);
            Controls.Add(statusStrip1);
            Controls.Add(btProfileNew);
            Controls.Add(cboProfiles);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(txtXmlFileFullPath);
            Name = "FormMain";
            Text = "Form1";
            Load += FormMain_Load;
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnWriteXml;
        private TextBox txtXmlDirectory;
        private TextBox txtXmlFileFullPath;
        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox cboProfiles;
        private Button btProfileNew;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel stripStatusMain;
        private Label label4;
        private TextBox txtItem01;
        private TextBox txtItem02;
        private Label label5;
        private TextBox txtItem03;
        private Label label6;
        private Button btProfileSave;
        private Button btnProfileDelete;
    }
}
