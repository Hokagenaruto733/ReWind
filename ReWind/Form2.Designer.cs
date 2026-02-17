namespace ReWind
{
    partial class Form2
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
            components = new System.ComponentModel.Container();
            lblNameMessage = new Label();
            btnHome = new Button();
            btnAdd = new Button();
            tbxName = new TextBox();
            lblDoB = new Label();
            lblName = new Label();
            lblTitle = new Label();
            textBox1 = new TextBox();
            nudFanta = new NumericUpDown();
            label1 = new Label();
            label2 = new Label();
            contextMenuStrip1 = new ContextMenuStrip(components);
            contextMenuStrip2 = new ContextMenuStrip(components);
            comboBox1 = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)nudFanta).BeginInit();
            SuspendLayout();
            // 
            // lblNameMessage
            // 
            lblNameMessage.AutoSize = true;
            lblNameMessage.BackColor = SystemColors.ButtonFace;
            lblNameMessage.ForeColor = Color.Crimson;
            lblNameMessage.Location = new Point(-122, 139);
            lblNameMessage.Name = "lblNameMessage";
            lblNameMessage.Size = new Size(0, 25);
            lblNameMessage.TabIndex = 15;
            // 
            // btnHome
            // 
            btnHome.Location = new Point(219, 392);
            btnHome.Margin = new Padding(4);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(296, 45);
            btnHome.TabIndex = 14;
            btnHome.Text = "Home";
            btnHome.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(219, 334);
            btnAdd.Margin = new Padding(4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(296, 40);
            btnAdd.TabIndex = 13;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // tbxName
            // 
            tbxName.Location = new Point(219, 92);
            tbxName.Margin = new Padding(4);
            tbxName.Name = "tbxName";
            tbxName.Size = new Size(296, 31);
            tbxName.TabIndex = 11;
            // 
            // lblDoB
            // 
            lblDoB.AutoSize = true;
            lblDoB.Location = new Point(309, 127);
            lblDoB.Margin = new Padding(4, 0, 4, 0);
            lblDoB.Name = "lblDoB";
            lblDoB.Size = new Size(110, 25);
            lblDoB.TabIndex = 10;
            lblDoB.Text = "Song Name:";
            lblDoB.Click += lblDoB_Click;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(334, 63);
            lblName.Margin = new Padding(4, 0, 4, 0);
            lblName.Name = "lblName";
            lblName.Size = new Size(63, 25);
            lblName.TabIndex = 9;
            lblName.Text = "Name:";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(200, 9);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(315, 54);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "Add New Artist\r\n";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(219, 156);
            textBox1.Margin = new Padding(4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(296, 31);
            textBox1.TabIndex = 16;
            // 
            // nudFanta
            // 
            nudFanta.Location = new Point(219, 284);
            nudFanta.Name = "nudFanta";
            nudFanta.Size = new Size(296, 31);
            nudFanta.TabIndex = 17;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(256, 256);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(224, 25);
            label1.TabIndex = 18;
            label1.Text = "Amount of Times Listened:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(335, 192);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(62, 25);
            label2.TabIndex = 20;
            label2.Text = "Genre:";
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(24, 24);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // contextMenuStrip2
            // 
            contextMenuStrip2.ImageScalingSize = new Size(24, 24);
            contextMenuStrip2.Name = "contextMenuStrip2";
            contextMenuStrip2.Size = new Size(61, 4);
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Pop" });
            comboBox1.Location = new Point(219, 220);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(296, 33);
            comboBox1.TabIndex = 23;
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(nudFanta);
            Controls.Add(textBox1);
            Controls.Add(lblNameMessage);
            Controls.Add(btnHome);
            Controls.Add(btnAdd);
            Controls.Add(tbxName);
            Controls.Add(lblDoB);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            Name = "Form2";
            Text = "Form2";
            ((System.ComponentModel.ISupportInitialize)nudFanta).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNameMessage;
        private Button btnHome;
        private Button btnAdd;
        private TextBox tbxName;
        private Label lblDoB;
        private Label lblName;
        private Label lblTitle;
        private TextBox textBox1;
        private NumericUpDown nudFanta;
        private Label label1;
        private Label label2;
        private ContextMenuStrip contextMenuStrip1;
        private ContextMenuStrip contextMenuStrip2;
        private ComboBox comboBox1;
    }
}