namespace ReWind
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
            label2 = new Label();
            btnExit = new Button();
            rtbMenu = new RichTextBox();
            btnSummary = new Button();
            btnPurchase = new Button();
            btnAddTicketHolder = new Button();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(364, 213);
            label2.Name = "label2";
            label2.Size = new Size(0, 25);
            label2.TabIndex = 1;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(14, 354);
            btnExit.Margin = new Padding(4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(210, 76);
            btnExit.TabIndex = 11;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // rtbMenu
            // 
            rtbMenu.Location = new Point(290, 132);
            rtbMenu.Margin = new Padding(4);
            rtbMenu.Name = "rtbMenu";
            rtbMenu.ReadOnly = true;
            rtbMenu.Size = new Size(496, 298);
            rtbMenu.TabIndex = 10;
            rtbMenu.Text = "Genre:\nPop\nReggae\nHip-Hop\nSoul\nR&B\nRock\nJazz\nMetal";
            rtbMenu.TextChanged += rtbMenu_TextChanged;
            // 
            // btnSummary
            // 
            btnSummary.Location = new Point(14, 243);
            btnSummary.Margin = new Padding(4);
            btnSummary.Name = "btnSummary";
            btnSummary.Size = new Size(210, 75);
            btnSummary.TabIndex = 9;
            btnSummary.Text = "Wrapped Summary\r\n";
            btnSummary.UseVisualStyleBackColor = true;
            // 
            // btnPurchase
            // 
            btnPurchase.Location = new Point(14, 132);
            btnPurchase.Margin = new Padding(4);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(210, 75);
            btnPurchase.TabIndex = 8;
            btnPurchase.Text = "Add Music Wrapped\r\n";
            btnPurchase.UseVisualStyleBackColor = true;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnAddTicketHolder
            // 
            btnAddTicketHolder.Location = new Point(20, 21);
            btnAddTicketHolder.Margin = new Padding(4);
            btnAddTicketHolder.Name = "btnAddTicketHolder";
            btnAddTicketHolder.Size = new Size(204, 76);
            btnAddTicketHolder.TabIndex = 7;
            btnAddTicketHolder.Text = "Add New Artist\r\n";
            btnAddTicketHolder.UseVisualStyleBackColor = true;
            btnAddTicketHolder.Click += btnAddTicketHolder_Click;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.Location = new Point(431, 24);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(137, 54);
            lblTitle.TabIndex = 6;
            lblTitle.Text = "Home";
            lblTitle.Click += lblTitle_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(rtbMenu);
            Controls.Add(btnSummary);
            Controls.Add(btnPurchase);
            Controls.Add(btnAddTicketHolder);
            Controls.Add(lblTitle);
            Controls.Add(label2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label2;
        private Button btnExit;
        private RichTextBox rtbMenu;
        private Button btnSummary;
        private Button btnPurchase;
        private Button btnAddTicketHolder;
        private Label lblTitle;
    }
}
