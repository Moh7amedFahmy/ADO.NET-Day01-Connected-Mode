namespace WinFormsApp1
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
            dgv_Student = new DataGridView();
            txt_id = new TextBox();
            txt_fname = new TextBox();
            txt_lname = new TextBox();
            txt_age = new TextBox();
            txt_address = new TextBox();
            cb_dept = new ComboBox();
            ID = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            btn_add = new Button();
            lbl_status = new Label();
            cb_students = new ComboBox();
            btn_delete = new Button();
            btn_update = new Button();
            ((System.ComponentModel.ISupportInitialize)dgv_Student).BeginInit();
            SuspendLayout();
            // 
            // dgv_Student
            // 
            dgv_Student.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_Student.Location = new Point(-2, 468);
            dgv_Student.Name = "dgv_Student";
            dgv_Student.RowHeadersWidth = 51;
            dgv_Student.Size = new Size(1026, 243);
            dgv_Student.TabIndex = 0;
            dgv_Student.RowHeaderMouseDoubleClick += dgv_Student_RowHeaderMouseDoubleClick;
            // 
            // txt_id
            // 
            txt_id.Location = new Point(868, 49);
            txt_id.Name = "txt_id";
            txt_id.Size = new Size(125, 27);
            txt_id.TabIndex = 1;
            // 
            // txt_fname
            // 
            txt_fname.Location = new Point(868, 104);
            txt_fname.Name = "txt_fname";
            txt_fname.Size = new Size(125, 27);
            txt_fname.TabIndex = 2;
            // 
            // txt_lname
            // 
            txt_lname.Location = new Point(868, 168);
            txt_lname.Name = "txt_lname";
            txt_lname.Size = new Size(125, 27);
            txt_lname.TabIndex = 3;
            // 
            // txt_age
            // 
            txt_age.Location = new Point(868, 222);
            txt_age.Name = "txt_age";
            txt_age.Size = new Size(125, 27);
            txt_age.TabIndex = 4;
            // 
            // txt_address
            // 
            txt_address.Location = new Point(868, 283);
            txt_address.Name = "txt_address";
            txt_address.Size = new Size(125, 27);
            txt_address.TabIndex = 5;
            // 
            // cb_dept
            // 
            cb_dept.FormattingEnabled = true;
            cb_dept.Location = new Point(868, 362);
            cb_dept.Name = "cb_dept";
            cb_dept.Size = new Size(151, 28);
            cb_dept.TabIndex = 6;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(785, 52);
            ID.Name = "ID";
            ID.Size = new Size(24, 20);
            ID.TabIndex = 7;
            ID.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(785, 107);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 8;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(785, 175);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 9;
            label3.Text = "Last Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(785, 229);
            label4.Name = "label4";
            label4.Size = new Size(36, 20);
            label4.TabIndex = 10;
            label4.Text = "Age";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(785, 290);
            label5.Name = "label5";
            label5.Size = new Size(62, 20);
            label5.TabIndex = 11;
            label5.Text = "Address";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(776, 365);
            label6.Name = "label6";
            label6.Size = new Size(89, 20);
            label6.TabIndex = 12;
            label6.Text = "Department";
            // 
            // btn_add
            // 
            btn_add.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_add.Location = new Point(880, 401);
            btn_add.Name = "btn_add";
            btn_add.Size = new Size(133, 61);
            btn_add.TabIndex = 13;
            btn_add.Text = "Add";
            btn_add.UseVisualStyleBackColor = true;
            btn_add.Click += btn_add_Click;
            // 
            // lbl_status
            // 
            lbl_status.AutoSize = true;
            lbl_status.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl_status.ForeColor = Color.SeaGreen;
            lbl_status.Location = new Point(112, 362);
            lbl_status.Name = "lbl_status";
            lbl_status.Size = new Size(0, 38);
            lbl_status.TabIndex = 14;
            // 
            // cb_students
            // 
            cb_students.FormattingEnabled = true;
            cb_students.Location = new Point(95, 98);
            cb_students.Name = "cb_students";
            cb_students.Size = new Size(156, 28);
            cb_students.TabIndex = 15;
            cb_students.SelectedIndexChanged += cb_students_SelectedIndexChanged;
            // 
            // btn_delete
            // 
            btn_delete.Location = new Point(283, 102);
            btn_delete.Name = "btn_delete";
            btn_delete.Size = new Size(94, 29);
            btn_delete.TabIndex = 16;
            btn_delete.Text = "Delete";
            btn_delete.UseVisualStyleBackColor = true;
            btn_delete.Click += button1_Click;
            // 
            // btn_update
            // 
            btn_update.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btn_update.Location = new Point(728, 401);
            btn_update.Name = "btn_update";
            btn_update.Size = new Size(136, 61);
            btn_update.TabIndex = 17;
            btn_update.Text = "Update";
            btn_update.UseVisualStyleBackColor = true;
            btn_update.Click += btn_update_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1025, 707);
            Controls.Add(btn_update);
            Controls.Add(btn_delete);
            Controls.Add(cb_students);
            Controls.Add(lbl_status);
            Controls.Add(btn_add);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(ID);
            Controls.Add(cb_dept);
            Controls.Add(txt_address);
            Controls.Add(txt_age);
            Controls.Add(txt_lname);
            Controls.Add(txt_fname);
            Controls.Add(txt_id);
            Controls.Add(dgv_Student);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgv_Student).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgv_Student;
        private TextBox txt_id;
        private TextBox txt_fname;
        private TextBox txt_lname;
        private TextBox txt_age;
        private TextBox txt_address;
        private ComboBox cb_dept;
        private Label ID;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button btn_add;
        private Label lbl_status;
        private ComboBox cb_students;
        private Button btn_delete;
        private Button btn_update;
    }
}
