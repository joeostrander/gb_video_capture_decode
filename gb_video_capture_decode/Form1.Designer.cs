
namespace gb_video_capture_decode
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
            this.components = new System.ComponentModel.Container();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.copyToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.copyScaledToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveImagesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveGIFToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.saveVideoToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.button_play = new System.Windows.Forms.Button();
            this.timer1ms = new System.Windows.Forms.Timer(this.components);
            this.button_next = new System.Windows.Forms.Button();
            this.button_load = new System.Windows.Forms.Button();
            this.checkBox_frameblending = new System.Windows.Forms.CheckBox();
            this.textBox_filepath = new System.Windows.Forms.TextBox();
            this.label_frame = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.button_browse = new System.Windows.Forms.Button();
            this.numericUpDownMaxFrames = new System.Windows.Forms.NumericUpDown();
            this.label_max_frames = new System.Windows.Forms.Label();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.folderBrowserDialog1 = new System.Windows.Forms.FolderBrowserDialog();
            this.numericUpDownFrameDelay = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.numericUpDownTimestamp = new System.Windows.Forms.NumericUpDown();
            this.labelTimestamp = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDownVSync = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.numericUpDownHSync = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.numericUpDownClock = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.numericUpDownData1 = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.numericUpDownData0 = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonPrevious = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.numericUpDownLastFrameDelay = new System.Windows.Forms.NumericUpDown();
            this.checkBoxSmooth = new System.Windows.Forms.CheckBox();
            this.labelMaxFrames = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxFrames)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFrameDelay)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimestamp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownVSync)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHSync)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownClock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownData1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownData0)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLastFrameDelay)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.ControlDark;
            this.pictureBox1.ContextMenuStrip = this.contextMenuStrip1;
            this.pictureBox1.Location = new System.Drawing.Point(14, 179);
            this.pictureBox1.MinimumSize = new System.Drawing.Size(160, 144);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(160, 144);
            this.pictureBox1.TabIndex = 1;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.PictureBox1_Paint);
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.copyToolStripMenuItem,
            this.copyScaledToolStripMenuItem,
            this.saveToolStripMenuItem,
            this.saveImagesToolStripMenuItem,
            this.saveGIFToolStripMenuItem,
            this.saveVideoToolStripMenuItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.ShowImageMargin = false;
            this.contextMenuStrip1.Size = new System.Drawing.Size(115, 136);
            // 
            // copyToolStripMenuItem
            // 
            this.copyToolStripMenuItem.Name = "copyToolStripMenuItem";
            this.copyToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.copyToolStripMenuItem.Text = "&Copy";
            this.copyToolStripMenuItem.Click += new System.EventHandler(this.copyToolStripMenuItem_Click);
            // 
            // copyScaledToolStripMenuItem
            // 
            this.copyScaledToolStripMenuItem.Name = "copyScaledToolStripMenuItem";
            this.copyScaledToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.copyScaledToolStripMenuItem.Text = "C&opy Scaled";
            this.copyScaledToolStripMenuItem.Click += new System.EventHandler(this.copyScaledToolStripMenuItem_Click);
            // 
            // saveToolStripMenuItem
            // 
            this.saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            this.saveToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveToolStripMenuItem.Text = "&Save";
            this.saveToolStripMenuItem.Click += new System.EventHandler(this.saveToolStripMenuItem_Click);
            // 
            // saveImagesToolStripMenuItem
            // 
            this.saveImagesToolStripMenuItem.Name = "saveImagesToolStripMenuItem";
            this.saveImagesToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveImagesToolStripMenuItem.Text = "Save &Images";
            this.saveImagesToolStripMenuItem.Click += new System.EventHandler(this.saveAllToolStripMenuItem_Click);
            // 
            // saveGIFToolStripMenuItem
            // 
            this.saveGIFToolStripMenuItem.Name = "saveGIFToolStripMenuItem";
            this.saveGIFToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveGIFToolStripMenuItem.Text = "Save &GIF";
            this.saveGIFToolStripMenuItem.Click += new System.EventHandler(this.saveGIFToolStripMenuItem_Click);
            // 
            // saveVideoToolStripMenuItem
            // 
            this.saveVideoToolStripMenuItem.Name = "saveVideoToolStripMenuItem";
            this.saveVideoToolStripMenuItem.Size = new System.Drawing.Size(114, 22);
            this.saveVideoToolStripMenuItem.Text = "Save &Video";
            this.saveVideoToolStripMenuItem.Click += new System.EventHandler(this.saveVideoToolStripMenuItem_Click);
            // 
            // button_play
            // 
            this.button_play.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_play.Location = new System.Drawing.Point(14, 350);
            this.button_play.Name = "button_play";
            this.button_play.Size = new System.Drawing.Size(75, 23);
            this.button_play.TabIndex = 9;
            this.button_play.Text = "&Play";
            this.button_play.UseVisualStyleBackColor = true;
            this.button_play.Click += new System.EventHandler(this.button_play_Click);
            // 
            // timer1ms
            // 
            this.timer1ms.Enabled = true;
            this.timer1ms.Interval = 1;
            this.timer1ms.Tick += new System.EventHandler(this.timer1ms_Tick);
            // 
            // button_next
            // 
            this.button_next.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button_next.Location = new System.Drawing.Point(180, 350);
            this.button_next.Name = "button_next";
            this.button_next.Size = new System.Drawing.Size(75, 23);
            this.button_next.TabIndex = 11;
            this.button_next.Text = "&Next";
            this.button_next.UseVisualStyleBackColor = true;
            this.button_next.Click += new System.EventHandler(this.button_next_Click);
            // 
            // button_load
            // 
            this.button_load.Location = new System.Drawing.Point(394, 21);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(75, 23);
            this.button_load.TabIndex = 3;
            this.button_load.Text = "&Load";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // checkBox_frameblending
            // 
            this.checkBox_frameblending.AutoSize = true;
            this.checkBox_frameblending.Location = new System.Drawing.Point(15, 144);
            this.checkBox_frameblending.Name = "checkBox_frameblending";
            this.checkBox_frameblending.Size = new System.Drawing.Size(98, 17);
            this.checkBox_frameblending.TabIndex = 5;
            this.checkBox_frameblending.Text = "Fra&me blending";
            this.checkBox_frameblending.UseVisualStyleBackColor = true;
            // 
            // textBox_filepath
            // 
            this.textBox_filepath.Location = new System.Drawing.Point(12, 23);
            this.textBox_filepath.Name = "textBox_filepath";
            this.textBox_filepath.Size = new System.Drawing.Size(286, 20);
            this.textBox_filepath.TabIndex = 1;
            // 
            // label_frame
            // 
            this.label_frame.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label_frame.AutoSize = true;
            this.label_frame.Location = new System.Drawing.Point(270, 355);
            this.label_frame.Name = "label_frame";
            this.label_frame.Size = new System.Drawing.Size(39, 13);
            this.label_frame.TabIndex = 12;
            this.label_frame.Text = "Frame:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 13);
            this.label2.TabIndex = 0;
            this.label2.Text = "CSV &File Path";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // button_browse
            // 
            this.button_browse.Location = new System.Drawing.Point(304, 21);
            this.button_browse.Name = "button_browse";
            this.button_browse.Size = new System.Drawing.Size(75, 23);
            this.button_browse.TabIndex = 2;
            this.button_browse.Text = "&Browse";
            this.button_browse.UseVisualStyleBackColor = true;
            this.button_browse.Click += new System.EventHandler(this.button_browse_Click);
            // 
            // numericUpDownMaxFrames
            // 
            this.numericUpDownMaxFrames.Location = new System.Drawing.Point(215, 143);
            this.numericUpDownMaxFrames.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownMaxFrames.Name = "numericUpDownMaxFrames";
            this.numericUpDownMaxFrames.Size = new System.Drawing.Size(65, 20);
            this.numericUpDownMaxFrames.TabIndex = 7;
            this.numericUpDownMaxFrames.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownMaxFrames.Value = new decimal(new int[] {
            200,
            0,
            0,
            0});
            // 
            // label_max_frames
            // 
            this.label_max_frames.Location = new System.Drawing.Point(0, 0);
            this.label_max_frames.Name = "label_max_frames";
            this.label_max_frames.Size = new System.Drawing.Size(100, 23);
            this.label_max_frames.TabIndex = 17;
            // 
            // numericUpDownFrameDelay
            // 
            this.numericUpDownFrameDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numericUpDownFrameDelay.Location = new System.Drawing.Point(107, 386);
            this.numericUpDownFrameDelay.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownFrameDelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownFrameDelay.Name = "numericUpDownFrameDelay";
            this.numericUpDownFrameDelay.Size = new System.Drawing.Size(65, 20);
            this.numericUpDownFrameDelay.TabIndex = 14;
            this.numericUpDownFrameDelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownFrameDelay.Value = new decimal(new int[] {
            17,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 388);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 13);
            this.label3.TabIndex = 13;
            this.label3.Text = "Frame delay (ms):";
            // 
            // numericUpDownTimestamp
            // 
            this.numericUpDownTimestamp.Location = new System.Drawing.Point(9, 33);
            this.numericUpDownTimestamp.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownTimestamp.Name = "numericUpDownTimestamp";
            this.numericUpDownTimestamp.Size = new System.Drawing.Size(36, 20);
            this.numericUpDownTimestamp.TabIndex = 1;
            // 
            // labelTimestamp
            // 
            this.labelTimestamp.AutoSize = true;
            this.labelTimestamp.Location = new System.Drawing.Point(6, 17);
            this.labelTimestamp.Name = "labelTimestamp";
            this.labelTimestamp.Size = new System.Drawing.Size(58, 13);
            this.labelTimestamp.TabIndex = 0;
            this.labelTimestamp.Text = "Timestamp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(73, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(43, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "VSYNC";
            // 
            // numericUpDownVSync
            // 
            this.numericUpDownVSync.Location = new System.Drawing.Point(76, 33);
            this.numericUpDownVSync.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownVSync.Name = "numericUpDownVSync";
            this.numericUpDownVSync.Size = new System.Drawing.Size(36, 20);
            this.numericUpDownVSync.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(136, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "HSYNC";
            // 
            // numericUpDownHSync
            // 
            this.numericUpDownHSync.Location = new System.Drawing.Point(139, 33);
            this.numericUpDownHSync.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownHSync.Name = "numericUpDownHSync";
            this.numericUpDownHSync.Size = new System.Drawing.Size(36, 20);
            this.numericUpDownHSync.TabIndex = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(201, 17);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 13);
            this.label5.TabIndex = 6;
            this.label5.Text = "CLOCK";
            // 
            // numericUpDownClock
            // 
            this.numericUpDownClock.Location = new System.Drawing.Point(204, 33);
            this.numericUpDownClock.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownClock.Name = "numericUpDownClock";
            this.numericUpDownClock.Size = new System.Drawing.Size(36, 20);
            this.numericUpDownClock.TabIndex = 7;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(262, 17);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 13);
            this.label6.TabIndex = 8;
            this.label6.Text = "DATA 1";
            // 
            // numericUpDownData1
            // 
            this.numericUpDownData1.Location = new System.Drawing.Point(265, 33);
            this.numericUpDownData1.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownData1.Name = "numericUpDownData1";
            this.numericUpDownData1.Size = new System.Drawing.Size(36, 20);
            this.numericUpDownData1.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(327, 17);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(45, 13);
            this.label7.TabIndex = 10;
            this.label7.Text = "DATA 0";
            // 
            // numericUpDownData0
            // 
            this.numericUpDownData0.Location = new System.Drawing.Point(330, 33);
            this.numericUpDownData0.Maximum = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numericUpDownData0.Name = "numericUpDownData0";
            this.numericUpDownData0.Size = new System.Drawing.Size(36, 20);
            this.numericUpDownData0.TabIndex = 11;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.labelTimestamp);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.numericUpDownTimestamp);
            this.groupBox1.Controls.Add(this.numericUpDownData0);
            this.groupBox1.Controls.Add(this.numericUpDownVSync);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.numericUpDownData1);
            this.groupBox1.Controls.Add(this.numericUpDownHSync);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.numericUpDownClock);
            this.groupBox1.Location = new System.Drawing.Point(12, 61);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(398, 63);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Column Order";
            // 
            // buttonPrevious
            // 
            this.buttonPrevious.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.buttonPrevious.Location = new System.Drawing.Point(99, 350);
            this.buttonPrevious.Name = "buttonPrevious";
            this.buttonPrevious.Size = new System.Drawing.Size(75, 23);
            this.buttonPrevious.TabIndex = 10;
            this.buttonPrevious.Text = "Pre&vious";
            this.buttonPrevious.UseVisualStyleBackColor = true;
            this.buttonPrevious.Click += new System.EventHandler(this.buttonPrevious_Click);
            // 
            // label8
            // 
            this.label8.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(194, 388);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(92, 13);
            this.label8.TabIndex = 15;
            this.label8.Text = "Last Frame Delay:";
            // 
            // numericUpDownLastFrameDelay
            // 
            this.numericUpDownLastFrameDelay.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numericUpDownLastFrameDelay.Location = new System.Drawing.Point(292, 386);
            this.numericUpDownLastFrameDelay.Maximum = new decimal(new int[] {
            30000,
            0,
            0,
            0});
            this.numericUpDownLastFrameDelay.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownLastFrameDelay.Name = "numericUpDownLastFrameDelay";
            this.numericUpDownLastFrameDelay.Size = new System.Drawing.Size(65, 20);
            this.numericUpDownLastFrameDelay.TabIndex = 16;
            this.numericUpDownLastFrameDelay.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numericUpDownLastFrameDelay.Value = new decimal(new int[] {
            3000,
            0,
            0,
            0});
            // 
            // checkBoxSmooth
            // 
            this.checkBoxSmooth.AutoSize = true;
            this.checkBoxSmooth.Location = new System.Drawing.Point(310, 144);
            this.checkBoxSmooth.Name = "checkBoxSmooth";
            this.checkBoxSmooth.Size = new System.Drawing.Size(100, 17);
            this.checkBoxSmooth.TabIndex = 8;
            this.checkBoxSmooth.Text = "Sm&ooth Scaling";
            this.checkBoxSmooth.UseVisualStyleBackColor = true;
            this.checkBoxSmooth.CheckedChanged += new System.EventHandler(this.checkBoxSmooth_CheckedChanged);
            // 
            // labelMaxFrames
            // 
            this.labelMaxFrames.AutoSize = true;
            this.labelMaxFrames.Location = new System.Drawing.Point(139, 145);
            this.labelMaxFrames.Name = "labelMaxFrames";
            this.labelMaxFrames.Size = new System.Drawing.Size(70, 13);
            this.labelMaxFrames.TabIndex = 18;
            this.labelMaxFrames.Text = "Max. &Frames:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(491, 424);
            this.Controls.Add(this.labelMaxFrames);
            this.Controls.Add(this.checkBoxSmooth);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.numericUpDownLastFrameDelay);
            this.Controls.Add(this.buttonPrevious);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.numericUpDownFrameDelay);
            this.Controls.Add(this.label_max_frames);
            this.Controls.Add(this.numericUpDownMaxFrames);
            this.Controls.Add(this.button_browse);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label_frame);
            this.Controls.Add(this.textBox_filepath);
            this.Controls.Add(this.checkBox_frameblending);
            this.Controls.Add(this.button_load);
            this.Controls.Add(this.button_next);
            this.Controls.Add(this.button_play);
            this.Controls.Add(this.pictureBox1);
            this.MinimumSize = new System.Drawing.Size(507, 463);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Resize += new System.EventHandler(this.Form1_Resize);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownMaxFrames)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFrameDelay)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTimestamp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownVSync)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownHSync)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownClock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownData1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownData0)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLastFrameDelay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button_play;
        private System.Windows.Forms.Timer timer1ms;
        private System.Windows.Forms.Button button_next;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.CheckBox checkBox_frameblending;
        private System.Windows.Forms.TextBox textBox_filepath;
        private System.Windows.Forms.Label label_frame;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.Button button_browse;
        private System.Windows.Forms.NumericUpDown numericUpDownMaxFrames;
        private System.Windows.Forms.Label label_max_frames;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FolderBrowserDialog folderBrowserDialog1;
        private System.Windows.Forms.NumericUpDown numericUpDownFrameDelay;
        private System.Windows.Forms.ToolStripMenuItem saveVideoToolStripMenuItem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown numericUpDownTimestamp;
        private System.Windows.Forms.Label labelTimestamp;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownVSync;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown numericUpDownHSync;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown numericUpDownClock;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown numericUpDownData1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown numericUpDownData0;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button buttonPrevious;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.NumericUpDown numericUpDownLastFrameDelay;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem copyToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveImagesToolStripMenuItem;
        private System.Windows.Forms.CheckBox checkBoxSmooth;
        private System.Windows.Forms.ToolStripMenuItem copyScaledToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem saveGIFToolStripMenuItem;
        private System.Windows.Forms.Label labelMaxFrames;
    }
}

