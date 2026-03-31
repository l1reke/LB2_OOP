namespace oop2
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
            listBox1 = new ListBox();
            textBox1 = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            btnRemoveFrom = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(94, 73);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(150, 104);
            listBox1.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(94, 40);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(150, 27);
            textBox1.TabIndex = 1;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(94, 219);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(150, 29);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(94, 254);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(150, 29);
            btnRemove.TabIndex = 3;
            btnRemove.Text = "Видалити";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnRemoveFrom
            // 
            btnRemoveFrom.Location = new Point(94, 183);
            btnRemoveFrom.Name = "btnRemoveFrom";
            btnRemoveFrom.Size = new Size(150, 30);
            btnRemoveFrom.TabIndex = 4;
            btnRemoveFrom.Text = "Видалити з елемента";
            btnRemoveFrom.UseVisualStyleBackColor = true;
            btnRemoveFrom.Click += btnRemoveFrom_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(94, 289);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(150, 27);
            btnClear.TabIndex = 5;
            btnClear.Text = "Очистити";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(btnRemoveFrom);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(textBox1);
            Controls.Add(listBox1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private TextBox textBox1;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnRemoveFrom;
        private Button btnClear;
    }
}
