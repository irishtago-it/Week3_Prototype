namespace Week3_Prototype
{
    partial class Form1
    {
        private System.ComponentModel.IContainer? components = null;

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
            lblName = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            lblQueue = new Label();
            lstQueue = new ListBox();
            btnRemove = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(20, 20);
            lblName.Name = "lblName";
            lblName.TabIndex = 0;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtName.Location = new Point(20, 44);
            txtName.MaxLength = 50;
            txtName.Name = "txtName";
            txtName.Size = new Size(330, 27);
            txtName.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAdd.Location = new Point(360, 42);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(104, 31);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "&Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // lblQueue
            // 
            lblQueue.AutoSize = true;
            lblQueue.Location = new Point(20, 90);
            lblQueue.Name = "lblQueue";
            lblQueue.TabIndex = 3;
            lblQueue.Text = "Queue:";
            // 
            // lstQueue
            // 
            lstQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstQueue.FormattingEnabled = true;
            lstQueue.ItemHeight = 20;
            lstQueue.Location = new Point(20, 114);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(330, 204);
            lstQueue.TabIndex = 4;
            // 
            // btnRemove
            // 
            btnRemove.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnRemove.Location = new Point(360, 114);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(104, 31);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "&Remove";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblStatus
            // 
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblStatus.AutoSize = false;
            lblStatus.BorderStyle = BorderStyle.FixedSingle;
            lblStatus.Location = new Point(20, 334);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(444, 28);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status: Ready.";
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // Form1
            // 
            AcceptButton = btnAdd;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(484, 381);
            Controls.Add(lblName);
            Controls.Add(txtName);
            Controls.Add(btnAdd);
            Controls.Add(lblQueue);
            Controls.Add(lstQueue);
            Controls.Add(btnRemove);
            Controls.Add(lblStatus);
            MinimumSize = new Size(420, 340);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Week 3 Prototype - Name Queue";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private Button btnAdd;
        private Label lblQueue;
        private ListBox lstQueue;
        private Button btnRemove;
        private Label lblStatus;
    }
}
