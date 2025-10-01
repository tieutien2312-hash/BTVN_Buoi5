namespace BTBuoi5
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.hệThốngToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuExit = new System.Windows.Forms.ToolStripMenuItem();
            this.MenuDinhDang = new System.Windows.Forms.ToolStripMenuItem();
            this.richText = new System.Windows.Forms.RichTextBox();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tSCmbFont = new System.Windows.Forms.ToolStripComboBox();
            this.tSCmbSize = new System.Windows.Forms.ToolStripComboBox();
            this.tSBtnBold = new System.Windows.Forms.ToolStripButton();
            this.tSBtnNew = new System.Windows.Forms.ToolStripButton();
            this.tSBtnSave = new System.Windows.Forms.ToolStripButton();
            this.tSBtnIta = new System.Windows.Forms.ToolStripButton();
            this.tSBtnU = new System.Windows.Forms.ToolStripButton();
            this.menuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.hệThốngToolStripMenuItem,
            this.MenuDinhDang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // hệThốngToolStripMenuItem
            // 
            this.hệThốngToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNew,
            this.menuOpen,
            this.menuSave,
            this.MenuExit});
            this.hệThốngToolStripMenuItem.Name = "hệThốngToolStripMenuItem";
            this.hệThốngToolStripMenuItem.Size = new System.Drawing.Size(85, 26);
            this.hệThốngToolStripMenuItem.Text = "Hệ thống";
            // 
            // MenuExit
            // 
            this.MenuExit.Name = "MenuExit";
            this.MenuExit.Size = new System.Drawing.Size(224, 26);
            this.MenuExit.Text = "Thoát";
            this.MenuExit.Click += new System.EventHandler(this.MenuExit_Click);
            // 
            // MenuDinhDang
            // 
            this.MenuDinhDang.Name = "MenuDinhDang";
            this.MenuDinhDang.Size = new System.Drawing.Size(94, 26);
            this.MenuDinhDang.Text = "Định Dạng";
            this.MenuDinhDang.Click += new System.EventHandler(this.MenuDinhDang_Click);
            // 
            // richText
            // 
            this.richText.Location = new System.Drawing.Point(0, 59);
            this.richText.Name = "richText";
            this.richText.Size = new System.Drawing.Size(800, 392);
            this.richText.TabIndex = 1;
            this.richText.Text = "";
            this.richText.SelectionChanged += new System.EventHandler(this.richText_SelectionChanged);
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tSBtnNew,
            this.tSBtnSave,
            this.tSCmbFont,
            this.tSCmbSize,
            this.tSBtnBold,
            this.tSBtnIta,
            this.tSBtnU});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(800, 28);
            this.toolStrip1.TabIndex = 2;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // tSCmbFont
            // 
            this.tSCmbFont.BackColor = System.Drawing.SystemColors.MenuBar;
            this.tSCmbFont.Name = "tSCmbFont";
            this.tSCmbFont.Size = new System.Drawing.Size(121, 31);
            this.tSCmbFont.SelectedIndexChanged += new System.EventHandler(this.tSCmbFont_SelectedIndexChanged);
            // 
            // tSCmbSize
            // 
            this.tSCmbSize.BackColor = System.Drawing.SystemColors.MenuBar;
            this.tSCmbSize.Name = "tSCmbSize";
            this.tSCmbSize.Size = new System.Drawing.Size(121, 31);
            this.tSCmbSize.SelectedIndexChanged += new System.EventHandler(this.tSCmbSize_SelectedIndexChanged);
            // 
            // tSBtnBold
            // 
            this.tSBtnBold.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tSBtnBold.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tSBtnBold.Font = new System.Drawing.Font("SFU Clearface", 8.999999F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSBtnBold.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSBtnBold.Margin = new System.Windows.Forms.Padding(2);
            this.tSBtnBold.Name = "tSBtnBold";
            this.tSBtnBold.Size = new System.Drawing.Size(29, 27);
            this.tSBtnBold.Text = "B";
            this.tSBtnBold.Click += new System.EventHandler(this.tSBtnBold_Click);
            // 
            // tSBtnNew
            // 
            this.tSBtnNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSBtnNew.Image = ((System.Drawing.Image)(resources.GetObject("tSBtnNew.Image")));
            this.tSBtnNew.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSBtnNew.Name = "tSBtnNew";
            this.tSBtnNew.Size = new System.Drawing.Size(29, 25);
            this.tSBtnNew.Text = "toolStripButton1";
            this.tSBtnNew.Click += new System.EventHandler(this.tSBtnNew_Click);
            // 
            // tSBtnSave
            // 
            this.tSBtnSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.tSBtnSave.Image = ((System.Drawing.Image)(resources.GetObject("tSBtnSave.Image")));
            this.tSBtnSave.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSBtnSave.Name = "tSBtnSave";
            this.tSBtnSave.Size = new System.Drawing.Size(29, 28);
            this.tSBtnSave.Text = "toolStripButton2";
            this.tSBtnSave.Click += new System.EventHandler(this.tSBtnSave_Click);
            // 
            // tSBtnIta
            // 
            this.tSBtnIta.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tSBtnIta.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tSBtnIta.Font = new System.Drawing.Font("SFU Clearface", 8.999999F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSBtnIta.Image = ((System.Drawing.Image)(resources.GetObject("tSBtnIta.Image")));
            this.tSBtnIta.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSBtnIta.Margin = new System.Windows.Forms.Padding(2);
            this.tSBtnIta.Name = "tSBtnIta";
            this.tSBtnIta.Size = new System.Drawing.Size(29, 27);
            this.tSBtnIta.Text = "I";
            this.tSBtnIta.Click += new System.EventHandler(this.tSBtnIta_Click);
            // 
            // tSBtnU
            // 
            this.tSBtnU.BackColor = System.Drawing.SystemColors.ControlDark;
            this.tSBtnU.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tSBtnU.Font = new System.Drawing.Font("SFU Clearface", 8.999999F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tSBtnU.Image = ((System.Drawing.Image)(resources.GetObject("tSBtnU.Image")));
            this.tSBtnU.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.tSBtnU.Margin = new System.Windows.Forms.Padding(2);
            this.tSBtnU.Name = "tSBtnU";
            this.tSBtnU.Size = new System.Drawing.Size(29, 27);
            this.tSBtnU.Text = "U";
            this.tSBtnU.Click += new System.EventHandler(this.tSBtnU_Click);
            // 
            // menuNew
            // 
            this.menuNew.Image = global::BTBuoi5.Properties.Resources.new_document;
            this.menuNew.Name = "menuNew";
            this.menuNew.Size = new System.Drawing.Size(224, 26);
            this.menuNew.Text = "Tạo Văn bản mới";
            this.menuNew.Click += new System.EventHandler(this.menuNew_Click);
            // 
            // menuOpen
            // 
            this.menuOpen.Image = global::BTBuoi5.Properties.Resources.open_folder;
            this.menuOpen.Name = "menuOpen";
            this.menuOpen.Size = new System.Drawing.Size(224, 26);
            this.menuOpen.Text = "Mở Tập tin";
            this.menuOpen.Click += new System.EventHandler(this.menuOpen_Click);
            // 
            // menuSave
            // 
            this.menuSave.Image = global::BTBuoi5.Properties.Resources.save__1_;
            this.menuSave.Name = "menuSave";
            this.menuSave.Size = new System.Drawing.Size(224, 26);
            this.menuSave.Text = "Lưu nội dung VB";
            this.menuSave.Click += new System.EventHandler(this.menuSave_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.richText);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem hệThốngToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuNew;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuSave;
        private System.Windows.Forms.ToolStripMenuItem MenuExit;
        private System.Windows.Forms.ToolStripMenuItem MenuDinhDang;
        private System.Windows.Forms.RichTextBox richText;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tSBtnNew;
        private System.Windows.Forms.ToolStripButton tSBtnSave;
        private System.Windows.Forms.ToolStripComboBox tSCmbFont;
        private System.Windows.Forms.ToolStripComboBox tSCmbSize;
        private System.Windows.Forms.ToolStripButton tSBtnBold;
        private System.Windows.Forms.ToolStripButton tSBtnIta;
        private System.Windows.Forms.ToolStripButton tSBtnU;
    }
}

