namespace SMTP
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
            text_from = new TextBox();
            label1 = new Label();
            label2 = new Label();
            text_to = new TextBox();
            label3 = new Label();
            text_theme = new TextBox();
            text_body = new TextBox();
            label4 = new Label();
            button_file = new Button();
            button_send = new Button();
            openFileDialog1 = new OpenFileDialog();
            text_path = new TextBox();
            SuspendLayout();
            // 
            // text_from
            // 
            text_from.Location = new Point(46, 76);
            text_from.Name = "text_from";
            text_from.Size = new Size(349, 27);
            text_from.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(46, 37);
            label1.Name = "label1";
            label1.Size = new Size(65, 20);
            label1.TabIndex = 1;
            label1.Text = "Від кого";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(46, 113);
            label2.Name = "label2";
            label2.Size = new Size(45, 20);
            label2.TabIndex = 3;
            label2.Text = "Кому";
            // 
            // text_to
            // 
            text_to.Location = new Point(46, 152);
            text_to.Name = "text_to";
            text_to.Size = new Size(349, 27);
            text_to.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(46, 196);
            label3.Name = "label3";
            label3.Size = new Size(44, 20);
            label3.TabIndex = 5;
            label3.Text = "Тема";
            // 
            // text_theme
            // 
            text_theme.Location = new Point(46, 235);
            text_theme.Name = "text_theme";
            text_theme.Size = new Size(349, 27);
            text_theme.TabIndex = 4;
            // 
            // text_body
            // 
            text_body.Location = new Point(46, 320);
            text_body.Multiline = true;
            text_body.Name = "text_body";
            text_body.Size = new Size(341, 125);
            text_body.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(46, 281);
            label4.Name = "label4";
            label4.Size = new Size(94, 20);
            label4.TabIndex = 7;
            label4.Text = "Сповіщення";
            // 
            // button_file
            // 
            button_file.Location = new Point(46, 461);
            button_file.Name = "button_file";
            button_file.Size = new Size(341, 29);
            button_file.TabIndex = 8;
            button_file.Text = "Прикріпити файл";
            button_file.UseVisualStyleBackColor = true;
            button_file.Click += button_file_Click;
            // 
            // button_send
            // 
            button_send.Location = new Point(51, 533);
            button_send.Name = "button_send";
            button_send.Size = new Size(336, 29);
            button_send.TabIndex = 9;
            button_send.Text = "Відправити";
            button_send.UseVisualStyleBackColor = true;
            button_send.Click += button_send_Click;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // text_path
            // 
            text_path.Location = new Point(51, 499);
            text_path.Name = "text_path";
            text_path.Size = new Size(336, 27);
            text_path.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(423, 571);
            Controls.Add(text_path);
            Controls.Add(button_send);
            Controls.Add(button_file);
            Controls.Add(label4);
            Controls.Add(text_body);
            Controls.Add(label3);
            Controls.Add(text_theme);
            Controls.Add(label2);
            Controls.Add(text_to);
            Controls.Add(label1);
            Controls.Add(text_from);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox text_from;
        private Label label1;
        private Label label2;
        private TextBox text_to;
        private Label label3;
        private TextBox text_theme;
        private TextBox text_body;
        private Label label4;
        private Button button_file;
        private Button button_send;
        private OpenFileDialog openFileDialog1;
        private TextBox text_path;
    }
}
