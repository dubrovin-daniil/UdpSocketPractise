namespace Client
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
            btnSend = new Button();
            txtMessage = new TextBox();
            label1 = new Label();
            label2 = new Label();
            txtAnswer = new TextBox();
            txtIp = new TextBox();
            label3 = new Label();
            txtPort = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // btnSend
            // 
            btnSend.Location = new Point(12, 106);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(390, 30);
            btnSend.TabIndex = 0;
            btnSend.Text = "Send";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(12, 24);
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(193, 23);
            txtMessage.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 6);
            label1.Name = "label1";
            label1.Size = new Size(53, 15);
            label1.TabIndex = 2;
            label1.Text = "Message";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(209, 54);
            label2.Name = "label2";
            label2.Size = new Size(64, 15);
            label2.TabIndex = 4;
            label2.Text = "Server Port";
            // 
            // txtAnswer
            // 
            txtAnswer.Location = new Point(211, 24);
            txtAnswer.Name = "txtAnswer";
            txtAnswer.ReadOnly = true;
            txtAnswer.Size = new Size(193, 23);
            txtAnswer.TabIndex = 3;
            // 
            // txtIp
            // 
            txtIp.Location = new Point(12, 72);
            txtIp.Name = "txtIp";
            txtIp.Size = new Size(193, 23);
            txtIp.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 54);
            label3.Name = "label3";
            label3.Size = new Size(52, 15);
            label3.TabIndex = 2;
            label3.Text = "Server IP";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(209, 72);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(193, 23);
            txtPort.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(211, 6);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 5;
            label4.Text = "Answer";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(414, 152);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(txtPort);
            Controls.Add(txtAnswer);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(txtIp);
            Controls.Add(txtMessage);
            Controls.Add(btnSend);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnSend;
        private TextBox txtMessage;
        private Label label1;
        private Label label2;
        private TextBox txtAnswer;
        private TextBox txtIp;
        private Label label3;
        private TextBox txtPort;
        private Label label4;
    }
}
