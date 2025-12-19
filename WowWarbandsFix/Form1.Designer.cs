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
            label1 = new Label();
            txtFilePath = new TextBox();
            btn_SelectFile = new Button();
            label2 = new Label();
            btn_Confirm = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 143);
            label1.Name = "label1";
            label1.Size = new Size(212, 24);
            label1.TabIndex = 0;
            label1.Text = "请选择Wow.exe文件路径";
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
            btn_SelectFile.Location = new Point(740, 108);
            btn_SelectFile.Name = "btn_SelectFile";
            btn_SelectFile.Size = new Size(182, 94);
            btn_SelectFile.TabIndex = 2;
            btn_SelectFile.Text = "点我选择Wow.exe";
            btn_SelectFile.UseVisualStyleBackColor = true;
            btn_SelectFile.Click += button1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(299, 65);
            label2.Name = "label2";
            label2.Size = new Size(448, 24);
            label2.TabIndex = 3;
            label2.Text = "wow.exe的路径应该是这样的：xxxx\\_retail_\\Wow.exe";
            // 
            // btn_Confirm
            // 
            btn_Confirm.Location = new Point(269, 283);
            btn_Confirm.Name = "btn_Confirm";
            btn_Confirm.Size = new Size(439, 208);
            btn_Confirm.TabIndex = 4;
            btn_Confirm.Text = "立即修复";
            btn_Confirm.UseVisualStyleBackColor = true;
            btn_Confirm.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 645);
            Controls.Add(btn_Confirm);
            Controls.Add(label2);
            Controls.Add(btn_SelectFile);
            Controls.Add(txtFilePath);
            Controls.Add(label1);
            Name = "Form1";
            Text = "魔兽战团修复";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtFilePath;
        private Button btn_SelectFile;
        private Label label2;
        private Button btn_Confirm;
    }
}
