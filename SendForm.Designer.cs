namespace EmailSend
{
    partial class SendForm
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
            label1 = new Label();
            label2 = new Label();
            txtSubject = new RichTextBox();
            label3 = new Label();
            txtBody = new RichTextBox();
            txtPath = new RichTextBox();
            label4 = new Label();
            button1 = new Button();
            btnSend = new Button();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.Location = new Point(222, 9);
            label1.Name = "label1";
            label1.Size = new Size(156, 25);
            label1.TabIndex = 0;
            label1.Text = "Відправка листа";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label2.ForeColor = Color.Green;
            label2.Location = new Point(26, 49);
            label2.Name = "label2";
            label2.Size = new Size(88, 21);
            label2.TabIndex = 1;
            label2.Text = "Тема листа";
            // 
            // txtSubject
            // 
            txtSubject.Location = new Point(130, 49);
            txtSubject.Name = "txtSubject";
            txtSubject.Size = new Size(489, 27);
            txtSubject.TabIndex = 2;
            txtSubject.Text = "";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label3.ForeColor = Color.Green;
            label3.Location = new Point(12, 291);
            label3.Name = "label3";
            label3.Size = new Size(112, 21);
            label3.TabIndex = 1;
            label3.Text = "Файл до листа";
            // 
            // txtBody
            // 
            txtBody.Location = new Point(130, 99);
            txtBody.Name = "txtBody";
            txtBody.Size = new Size(489, 161);
            txtBody.TabIndex = 2;
            txtBody.Text = "";
            // 
            // txtPath
            // 
            txtPath.Location = new Point(130, 285);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(489, 27);
            txtPath.TabIndex = 2;
            txtPath.Text = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            label4.ForeColor = Color.Green;
            label4.Location = new Point(26, 99);
            label4.Name = "label4";
            label4.Size = new Size(39, 21);
            label4.TabIndex = 1;
            label4.Text = "Тіло";
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.ForeColor = Color.Green;
            button1.Location = new Point(26, 203);
            button1.Name = "button1";
            button1.Size = new Size(76, 57);
            button1.TabIndex = 3;
            button1.Text = "Обрати файл";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnSelect_Click;
            // 
            // btnSend
            // 
            btnSend.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnSend.ForeColor = Color.Green;
            btnSend.Location = new Point(179, 327);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(95, 67);
            btnSend.TabIndex = 3;
            btnSend.Text = "Надіслати";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            btnCancel.ForeColor = Color.Green;
            btnCancel.Location = new Point(297, 327);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(95, 67);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // SendForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(631, 411);
            Controls.Add(btnCancel);
            Controls.Add(btnSend);
            Controls.Add(button1);
            Controls.Add(txtBody);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtPath);
            Controls.Add(txtSubject);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "SendForm";
            Text = "Надіслати листа";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private RichTextBox txtSubject;
        private Label label3;
        private RichTextBox txtBody;
        private RichTextBox txtPath;
        private Label label4;
        private Button button1;
        private Button btnSend;
        private Button btnCancel;
    }
}
