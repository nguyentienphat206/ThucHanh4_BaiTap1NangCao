namespace TH4._2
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.toolStripMenuItem1 = new System.Windows.Forms.ToolStripMenuItem();
            this.nhậpHọcViênMớiToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chuyểnSangLớpBToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.chuyểnSangLớpAToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.xóaHọcViênToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kếtThúcToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.LopA = new System.Windows.Forms.ListBox();
            this.LopB = new System.Windows.Forms.ListBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.menuStrip1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripMenuItem1,
            this.kếtThúcToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(522, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            this.toolStripMenuItem1.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.nhậpHọcViênMớiToolStripMenuItem,
            this.chuyểnSangLớpBToolStripMenuItem,
            this.chuyểnSangLớpAToolStripMenuItem,
            this.xóaHọcViênToolStripMenuItem});
            this.toolStripMenuItem1.Name = "toolStripMenuItem1";
            this.toolStripMenuItem1.Size = new System.Drawing.Size(67, 20);
            this.toolStripMenuItem1.Text = "Cập nhật";
            // 
            // nhậpHọcViênMớiToolStripMenuItem
            // 
            this.nhậpHọcViênMớiToolStripMenuItem.Name = "nhậpHọcViênMớiToolStripMenuItem";
            this.nhậpHọcViênMớiToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.nhậpHọcViênMớiToolStripMenuItem.Text = "Nhập học viên mới";
            this.nhậpHọcViênMớiToolStripMenuItem.Click += new System.EventHandler(this.nhậpHọcViênMớiToolStripMenuItem_Click);
            // 
            // chuyểnSangLớpBToolStripMenuItem
            // 
            this.chuyểnSangLớpBToolStripMenuItem.Name = "chuyểnSangLớpBToolStripMenuItem";
            this.chuyểnSangLớpBToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.chuyểnSangLớpBToolStripMenuItem.Text = "Chuyển sang lớp B";
            this.chuyểnSangLớpBToolStripMenuItem.Click += new System.EventHandler(this.chuyểnSangLớpBToolStripMenuItem_Click);
            // 
            // chuyểnSangLớpAToolStripMenuItem
            // 
            this.chuyểnSangLớpAToolStripMenuItem.Name = "chuyểnSangLớpAToolStripMenuItem";
            this.chuyểnSangLớpAToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.chuyểnSangLớpAToolStripMenuItem.Text = "Chuyển sang lớp A";
            this.chuyểnSangLớpAToolStripMenuItem.Click += new System.EventHandler(this.chuyểnSangLớpAToolStripMenuItem_Click);
            // 
            // xóaHọcViênToolStripMenuItem
            // 
            this.xóaHọcViênToolStripMenuItem.Name = "xóaHọcViênToolStripMenuItem";
            this.xóaHọcViênToolStripMenuItem.Size = new System.Drawing.Size(175, 22);
            this.xóaHọcViênToolStripMenuItem.Text = "Xóa học viên";
            this.xóaHọcViênToolStripMenuItem.Click += new System.EventHandler(this.xóaHọcViênToolStripMenuItem_Click);
            // 
            // kếtThúcToolStripMenuItem
            // 
            this.kếtThúcToolStripMenuItem.Name = "kếtThúcToolStripMenuItem";
            this.kếtThúcToolStripMenuItem.Size = new System.Drawing.Size(63, 20);
            this.kếtThúcToolStripMenuItem.Text = "Kết thúc";
            this.kếtThúcToolStripMenuItem.Click += new System.EventHandler(this.kếtThúcToolStripMenuItem_Click);
            // 
            // LopA
            // 
            this.LopA.FormattingEnabled = true;
            this.LopA.Location = new System.Drawing.Point(12, 19);
            this.LopA.Name = "LopA";
            this.LopA.Size = new System.Drawing.Size(215, 251);
            this.LopA.TabIndex = 1;
            // 
            // LopB
            // 
            this.LopB.FormattingEnabled = true;
            this.LopB.Location = new System.Drawing.Point(6, 19);
            this.LopB.Name = "LopB";
            this.LopB.Size = new System.Drawing.Size(215, 251);
            this.LopB.TabIndex = 2;
            this.LopB.SelectedIndexChanged += new System.EventHandler(this.LopB_SelectedIndexChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.LopA);
            this.groupBox1.Location = new System.Drawing.Point(0, 41);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(233, 277);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Lớp A";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.LopB);
            this.groupBox2.Location = new System.Drawing.Point(277, 40);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(233, 277);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Lớp B";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(522, 341);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem toolStripMenuItem1;
        private System.Windows.Forms.ToolStripMenuItem nhậpHọcViênMớiToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chuyểnSangLớpBToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem chuyểnSangLớpAToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem xóaHọcViênToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kếtThúcToolStripMenuItem;
        private System.Windows.Forms.ListBox LopA;
        private System.Windows.Forms.ListBox LopB;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}

