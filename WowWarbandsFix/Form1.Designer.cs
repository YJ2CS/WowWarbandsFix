namespace WowWarbandsFix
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
            txtFilePath = new TextBox();
            btn_SelectFile = new Button();
            label2 = new Label();
            btn_GetWtf = new Button();
            listBox1 = new ListBox();
            btn_Confirm = new Button();
            label3 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // txtFilePath
            // 
            txtFilePath.Enabled = false;
            txtFilePath.Location = new Point(269, 143);
            txtFilePath.Name = "txtFilePath";
            txtFilePath.Size = new Size(439, 30);
            txtFilePath.TabIndex = 1;
            // 
            // btn_SelectFile
            // 
            btn_SelectFile.Location = new Point(37, 101);
            btn_SelectFile.Name = "btn_SelectFile";
            btn_SelectFile.Size = new Size(165, 107);
            btn_SelectFile.TabIndex = 2;
            btn_SelectFile.Text = "1.点我选择Wow.exe";
            btn_SelectFile.UseVisualStyleBackColor = true;
            btn_SelectFile.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(269, 101);
            label2.Name = "label2";
            label2.Size = new Size(448, 24);
            label2.TabIndex = 3;
            label2.Text = "wow.exe的路径应该是这样的：xxxx\\_retail_\\Wow.exe";
            // 
            // btn_GetWtf
            // 
            btn_GetWtf.Location = new Point(37, 259);
            btn_GetWtf.Name = "btn_GetWtf";
            btn_GetWtf.Size = new Size(165, 112);
            btn_GetWtf.TabIndex = 4;
            btn_GetWtf.Text = "2,获取WTF";
            btn_GetWtf.UseVisualStyleBackColor = true;
            btn_GetWtf.Click += button2_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(249, 259);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(507, 364);
            listBox1.TabIndex = 5;
            // 
            // btn_Confirm
            // 
            btn_Confirm.Location = new Point(37, 401);
            btn_Confirm.Name = "btn_Confirm";
            btn_Confirm.Size = new Size(165, 112);
            btn_Confirm.TabIndex = 6;
            btn_Confirm.Text = "3.立即修复";
            btn_Confirm.UseVisualStyleBackColor = true;
            btn_Confirm.Click += button1_Click_1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft YaHei UI", 18F);
            label3.Location = new Point(249, 192);
            label3.Name = "label3";
            label3.Size = new Size(524, 46);
            label3.TabIndex = 7;
            label3.Text = "请选择或者多选你要处理的账号";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft YaHei UI", 18F);
            label1.Location = new Point(281, 42);
            label1.Name = "label1";
            label1.Size = new Size(427, 46);
            label1.TabIndex = 8;
            label1.Text = "请选择Wow.exe文件路径";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 645);
            Controls.Add(label1);
            Controls.Add(label3);
            Controls.Add(btn_Confirm);
            Controls.Add(listBox1);
            Controls.Add(btn_GetWtf);
            Controls.Add(label2);
            Controls.Add(btn_SelectFile);
            Controls.Add(txtFilePath);
            Name = "Form1";
            Text = "魔兽战团修复";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox txtFilePath;
        private Button btn_SelectFile;
        private Label label2;
        private Button btn_GetWtf;
        private ListBox listBox1;
        private Button btn_Confirm;
        private Label label3;
        private Label label1;
    }
}
