namespace List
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
            LstList = new ListBox();
            CboItem = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            CboNum = new ComboBox();
            BtnOK = new Button();
            BtnCls = new Button();
            comboBox1 = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // LstList
            // 
            LstList.FormattingEnabled = true;
            LstList.ItemHeight = 15;
            LstList.Location = new Point(175, 8);
            LstList.Margin = new Padding(2);
            LstList.Name = "LstList";
            LstList.Size = new Size(154, 94);
            LstList.TabIndex = 0;
            // 
            // CboItem
            // 
            CboItem.FormattingEnabled = true;
            CboItem.Location = new Point(49, 12);
            CboItem.Margin = new Padding(2);
            CboItem.Name = "CboItem";
            CboItem.Size = new Size(117, 23);
            CboItem.TabIndex = 1;
            CboItem.SelectedIndexChanged += CboItem_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 2;
            label1.Text = "品名";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 68);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(31, 15);
            label2.TabIndex = 4;
            label2.Text = "數量";
            // 
            // CboNum
            // 
            CboNum.FormattingEnabled = true;
            CboNum.Location = new Point(49, 66);
            CboNum.Margin = new Padding(2);
            CboNum.Name = "CboNum";
            CboNum.Size = new Size(117, 23);
            CboNum.TabIndex = 3;
            // 
            // BtnOK
            // 
            BtnOK.Location = new Point(95, 106);
            BtnOK.Margin = new Padding(2);
            BtnOK.Name = "BtnOK";
            BtnOK.Size = new Size(71, 22);
            BtnOK.TabIndex = 5;
            BtnOK.Text = "確定";
            BtnOK.UseVisualStyleBackColor = true;
            BtnOK.Click += BtnOK_Click;
            // 
            // BtnCls
            // 
            BtnCls.Location = new Point(9, 106);
            BtnCls.Margin = new Padding(2);
            BtnCls.Name = "BtnCls";
            BtnCls.Size = new Size(71, 22);
            BtnCls.TabIndex = 6;
            BtnCls.Text = "清空";
            BtnCls.UseVisualStyleBackColor = true;
            BtnCls.Click += BtnCls_Click;
            // 
            // comboBox1
            // 
            comboBox1.DropDownStyle = ComboBoxStyle.Simple;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(49, 39);
            comboBox1.Margin = new Padding(2);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(117, 23);
            comboBox1.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 41);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(31, 15);
            label3.TabIndex = 4;
            label3.Text = "單價";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(95, 155);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(0, 15);
            label4.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(8, 151);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 7;
            button1.Text = "計算總額";
            button1.UseVisualStyleBackColor = true;
            button1.Click += BtnTotal_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 190);
            Controls.Add(button1);
            Controls.Add(BtnCls);
            Controls.Add(BtnOK);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(comboBox1);
            Controls.Add(CboNum);
            Controls.Add(label1);
            Controls.Add(CboItem);
            Controls.Add(LstList);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "43050222陳冠霖";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private ListBox LstList;
        private ComboBox CboItem;
        private Label label1;
        private Label label2;
        private ComboBox CboNum;
        private Button BtnOK;
        private Button BtnCls;
        private ComboBox comboBox1;
        private Label label3;
        private Label label4;
        private Button button1;
    }
}