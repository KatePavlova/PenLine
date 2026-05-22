
namespace PenLine
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.openButton = new System.Windows.Forms.ToolStripButton();
            this.saveasButton = new System.Windows.Forms.ToolStripButton();
            this.openlineButton = new System.Windows.Forms.ToolStripButton();
            this.savelineButton = new System.Windows.Forms.ToolStripButton();
            this.addCircleButton = new System.Windows.Forms.ToolStripButton();
            this.editButton = new System.Windows.Forms.ToolStripButton();
            this.NewLine = new System.Windows.Forms.ToolStripButton();
            this.pinButton = new System.Windows.Forms.ToolStripButton();
            this.closeButton = new System.Windows.Forms.ToolStripButton();
            this.distortButton = new System.Windows.Forms.ToolStripButton();
            this.clearButton = new System.Windows.Forms.ToolStripButton();
            this.startButton = new System.Windows.Forms.ToolStripButton();
            this.lableGenerate = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            this.b1Label = new System.Windows.Forms.ToolStripLabel();
            this.toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.updownGeneratedCount = new PenLine.CustomNumericUpDown();
            this.updownTension = new PenLine.CustomNumericUpDown();
            this.updownBevel = new PenLine.CustomNumericUpDown();
            this.updownWidth = new PenLine.CustomNumericUpDown();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.toolStrip1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.updownGeneratedCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updownTension)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updownBevel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.updownWidth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // toolStrip1
            // 
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(35, 35);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.openButton,
            this.saveasButton,
            this.openlineButton,
            this.savelineButton,
            this.addCircleButton,
            this.editButton,
            this.NewLine,
            this.pinButton,
            this.closeButton,
            this.distortButton,
            this.clearButton,
            this.startButton,
            this.lableGenerate,
            this.toolStripLabel1,
            this.b1Label,
            this.toolStripLabel2});
            this.toolStrip1.Location = new System.Drawing.Point(0, 0);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Size = new System.Drawing.Size(953, 42);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";
            // 
            // openButton
            // 
            this.openButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.openButton.Image = ((System.Drawing.Image)(resources.GetObject("openButton.Image")));
            this.openButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openButton.Name = "openButton";
            this.openButton.Size = new System.Drawing.Size(39, 39);
            this.openButton.Text = "Open";
            this.openButton.Click += new System.EventHandler(this.openButton_Click);
            // 
            // saveasButton
            // 
            this.saveasButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.saveasButton.Image = ((System.Drawing.Image)(resources.GetObject("saveasButton.Image")));
            this.saveasButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.saveasButton.Name = "saveasButton";
            this.saveasButton.Size = new System.Drawing.Size(39, 39);
            this.saveasButton.Text = "SaveAs";
            this.saveasButton.Click += new System.EventHandler(this.saveasButton_Click);
            // 
            // openlineButton
            // 
            this.openlineButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.openlineButton.Image = ((System.Drawing.Image)(resources.GetObject("openlineButton.Image")));
            this.openlineButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.openlineButton.Name = "openlineButton";
            this.openlineButton.Size = new System.Drawing.Size(39, 39);
            this.openlineButton.Text = "openlineButton";
            this.openlineButton.ToolTipText = "OpenLine";
            this.openlineButton.Click += new System.EventHandler(this.openlineButton_Click);
            // 
            // savelineButton
            // 
            this.savelineButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.savelineButton.Image = ((System.Drawing.Image)(resources.GetObject("savelineButton.Image")));
            this.savelineButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.savelineButton.Name = "savelineButton";
            this.savelineButton.Size = new System.Drawing.Size(39, 39);
            this.savelineButton.Text = "SaveLine";
            this.savelineButton.Click += new System.EventHandler(this.savelineButton_Click);
            // 
            // addCircleButton
            // 
            this.addCircleButton.CheckOnClick = true;
            this.addCircleButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.addCircleButton.Image = ((System.Drawing.Image)(resources.GetObject("addCircleButton.Image")));
            this.addCircleButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.addCircleButton.Name = "addCircleButton";
            this.addCircleButton.Size = new System.Drawing.Size(39, 39);
            this.addCircleButton.Text = "AddCircle";
            this.addCircleButton.Click += new System.EventHandler(this.addCircleButton_Click);
            // 
            // editButton
            // 
            this.editButton.CheckOnClick = true;
            this.editButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.editButton.Image = ((System.Drawing.Image)(resources.GetObject("editButton.Image")));
            this.editButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.editButton.Name = "editButton";
            this.editButton.Size = new System.Drawing.Size(39, 39);
            this.editButton.Text = "Edit";
            this.editButton.Click += new System.EventHandler(this.editButton_Click);
            // 
            // NewLine
            // 
            this.NewLine.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.NewLine.Image = ((System.Drawing.Image)(resources.GetObject("NewLine.Image")));
            this.NewLine.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.NewLine.Name = "NewLine";
            this.NewLine.Size = new System.Drawing.Size(39, 39);
            this.NewLine.Text = "NewLine";
            this.NewLine.Click += new System.EventHandler(this.NewLine_Click);
            // 
            // pinButton
            // 
            this.pinButton.CheckOnClick = true;
            this.pinButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.pinButton.Image = ((System.Drawing.Image)(resources.GetObject("pinButton.Image")));
            this.pinButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.pinButton.Name = "pinButton";
            this.pinButton.Size = new System.Drawing.Size(39, 39);
            this.pinButton.Text = "Pin";
            this.pinButton.Click += new System.EventHandler(this.pinButton_Click);
            // 
            // closeButton
            // 
            this.closeButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.closeButton.Image = ((System.Drawing.Image)(resources.GetObject("closeButton.Image")));
            this.closeButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.closeButton.Name = "closeButton";
            this.closeButton.Size = new System.Drawing.Size(39, 39);
            this.closeButton.Text = "Closed";
            this.closeButton.Click += new System.EventHandler(this.closeButton_Click);
            // 
            // distortButton
            // 
            this.distortButton.CheckOnClick = true;
            this.distortButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.distortButton.Image = ((System.Drawing.Image)(resources.GetObject("distortButton.Image")));
            this.distortButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.distortButton.Name = "distortButton";
            this.distortButton.Size = new System.Drawing.Size(39, 39);
            this.distortButton.Text = "Distort";
            this.distortButton.Click += new System.EventHandler(this.distortButton_Click);
            // 
            // clearButton
            // 
            this.clearButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.clearButton.Image = ((System.Drawing.Image)(resources.GetObject("clearButton.Image")));
            this.clearButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.clearButton.Name = "clearButton";
            this.clearButton.Size = new System.Drawing.Size(39, 39);
            this.clearButton.Text = "Clear";
            this.clearButton.Click += new System.EventHandler(this.clearButton_Click);
            // 
            // startButton
            // 
            this.startButton.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            this.startButton.Image = ((System.Drawing.Image)(resources.GetObject("startButton.Image")));
            this.startButton.ImageTransparentColor = System.Drawing.Color.Magenta;
            this.startButton.Name = "startButton";
            this.startButton.Size = new System.Drawing.Size(39, 39);
            this.startButton.Text = "toolStripButton1";
            this.startButton.ToolTipText = "Start";
            this.startButton.Click += new System.EventHandler(this.startButton_Click);
            // 
            // lableGenerate
            // 
            this.lableGenerate.Name = "lableGenerate";
            this.lableGenerate.Size = new System.Drawing.Size(50, 39);
            this.lableGenerate.Text = "Создать";
            // 
            // toolStripLabel1
            // 
            this.toolStripLabel1.Name = "toolStripLabel1";
            this.toolStripLabel1.Size = new System.Drawing.Size(52, 39);
            this.toolStripLabel1.Text = "Ширина";
            // 
            // b1Label
            // 
            this.b1Label.Name = "b1Label";
            this.b1Label.Size = new System.Drawing.Size(34, 39);
            this.b1Label.Text = "Скос";
            // 
            // toolStripLabel2
            // 
            this.toolStripLabel2.Name = "toolStripLabel2";
            this.toolStripLabel2.Size = new System.Drawing.Size(68, 39);
            this.toolStripLabel2.Text = "Натяжение";
            // 
            // panel1
            // 
            this.panel1.AutoScroll = true;
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.Controls.Add(this.updownGeneratedCount);
            this.panel1.Controls.Add(this.updownTension);
            this.panel1.Controls.Add(this.updownBevel);
            this.panel1.Controls.Add(this.updownWidth);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.toolStrip1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(953, 450);
            this.panel1.TabIndex = 0;
            // 
            // updownGeneratedCount
            // 
            this.updownGeneratedCount.InterceptArrowKeys = false;
            this.updownGeneratedCount.Location = new System.Drawing.Point(691, 12);
            this.updownGeneratedCount.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.updownGeneratedCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.updownGeneratedCount.Name = "updownGeneratedCount";
            this.updownGeneratedCount.Size = new System.Drawing.Size(58, 20);
            this.updownGeneratedCount.TabIndex = 7;
            this.updownGeneratedCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // updownTension
            // 
            this.updownTension.InterceptArrowKeys = false;
            this.updownTension.Location = new System.Drawing.Point(883, 12);
            this.updownTension.Name = "updownTension";
            this.updownTension.Size = new System.Drawing.Size(58, 20);
            this.updownTension.TabIndex = 6;
            this.updownTension.ValueChanged += new System.EventHandler(this.updownTension_ValueChanged);
            // 
            // updownBevel
            // 
            this.updownBevel.InterceptArrowKeys = false;
            this.updownBevel.Location = new System.Drawing.Point(819, 12);
            this.updownBevel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.updownBevel.Name = "updownBevel";
            this.updownBevel.Size = new System.Drawing.Size(58, 20);
            this.updownBevel.TabIndex = 5;
            this.updownBevel.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.updownBevel.ValueChanged += new System.EventHandler(this.updownBevel_ValueChanged);
            // 
            // updownWidth
            // 
            this.updownWidth.InterceptArrowKeys = false;
            this.updownWidth.Location = new System.Drawing.Point(755, 12);
            this.updownWidth.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.updownWidth.Name = "updownWidth";
            this.updownWidth.Size = new System.Drawing.Size(58, 20);
            this.updownWidth.TabIndex = 4;
            this.updownWidth.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.updownWidth.ValueChanged += new System.EventHandler(this.numericUpDown1_ValueChanged);
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pictureBox1.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 42);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(953, 408);
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(953, 450);
            this.Controls.Add(this.panel1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.updownGeneratedCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updownTension)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updownBevel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.updownWidth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton openButton;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripButton editButton;
        private CustomNumericUpDown updownWidth;
        private System.Windows.Forms.ToolStripLabel b1Label;
        private CustomNumericUpDown updownBevel;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;
        private CustomNumericUpDown updownTension;
        private System.Windows.Forms.ToolStripButton NewLine;
        private System.Windows.Forms.ToolStripButton clearButton;
        private System.Windows.Forms.ToolStripButton pinButton;
        private System.Windows.Forms.ToolStripButton distortButton;
        private System.Windows.Forms.ToolStripButton saveasButton;
        private System.Windows.Forms.ToolStripButton closeButton;
        private System.Windows.Forms.ToolStripButton openlineButton;
        private System.Windows.Forms.ToolStripButton savelineButton;
        private System.Windows.Forms.ToolStripButton addCircleButton;
        private System.Windows.Forms.ToolStripButton startButton;
        private CustomNumericUpDown updownGeneratedCount;
        private System.Windows.Forms.ToolStripLabel lableGenerate;
    }
}

