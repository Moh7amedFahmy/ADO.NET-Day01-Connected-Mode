using System;
using System.Data;
using System.Linq;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;
using System.Configuration;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        SqlConnection con;
        SqlCommand cmd;
        public Form1()
        {
            con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=ITI;Integrated Security=True;Trust Server Certificate=True");

            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            fillGrid();

            DisplayComboBox();

        }

        void fillGrid()
        {


            // 1-define connection 
            //SqlConnection con = new SqlConnection();
            //con.ConnectionString=ConfigurationManager.ConnectionStrings["ITI"].ConnectionString;

            //SqlConnection con = new SqlConnection("Data Source=MSI\\SQLEXPRESS;Initial Catalog=ITI;Integrated Security=True;Trust Server Certificate=True");

            //con.ConnectionString = "Data Source=MSI\\SQLEXPRESS;Initial Catalog=ITI;Integrated Security=True;Trust Server Certificate=True";

            ///////////////////////////////////////////////////////////////////////////////////////
            //2-define command(query)
            cmd = new SqlCommand("select * from student", con);

            //cmd.CommandText = "select * from student";

            //cmd.CommandType = CommandType.Text;

            //cmd.Connection = con;

            ///////////////////////////////////////////////////////////////////////////////////////
            //3-Open connection 

            con.Open();

            ///////////////////////////////////////////////////////////////////////////////////////
            //4-Exectue Query 
            SqlDataReader dr = cmd.ExecuteReader();//return object from class called student so i should create class student to store it's data getting back from DB

            //dr.Read(); //Return True if contain more than one row 
            // Return False if no 
            List<Student> students = new List<Student>();
            while (dr.Read())
            {
                Student student = new Student(); //Readed object from datareader
                student.St_Id = (int)dr["St_Id"];
                student.Dept_Id = dr["St_Age"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["St_Age"]);

                student.St_Fname = dr["St_Fname"].ToString();
                student.St_Lname = dr["St_Lname"].ToString();
                student.St_FullName = dr["St_Fname"] + " " + dr["St_Lname"];
                student.St_Age = dr["St_Age"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["St_Age"]);
                student.St_Address = dr["St_Address"].ToString();

                student.Dept_Id = dr["Dept_Id"] == DBNull.Value ? (int?)null : Convert.ToInt32(dr["Dept_Id"]);


                students.Add(student);
            }

            //5-display Data 

            dgv_Student.DataSource = students;
            cb_students.DataSource = students;
            cb_students.ValueMember = "St_Id";
            cb_students.DisplayMember = "St_FullName";


            //6-Close connection 

            con.Close();



        }

        void DisplayComboBox()
        {
            cmd = new SqlCommand("select * from department", con);


            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            //5-display Data
            List<dept> departments = new List<dept>();

            while (dr.Read())
            {
                dept department = new dept();
                department.id = (int)dr["Dept_Id"];
                department.name = dr["Dept_Name"].ToString();
                departments.Add(department);
            }

            //any combobox have text and value i will use name as text and id as value
            cb_dept.DataSource = departments;
            cb_dept.ValueMember = "id";
            cb_dept.DisplayMember = "name";


            //6-Close connection
            con.Close();



        }
        private void btn_add_Click(object sender, EventArgs e)
        {
            con.Open();

            cmd = new SqlCommand("insert into student (st_id,st_fname,st_lname,st_age,st_address,dept_id) values(@id,@fname,@lname,@age,@address,@deptid)", con);
            cmd.Parameters.AddWithValue("@id", txt_id.Text);
            cmd.Parameters.AddWithValue("@fname", txt_fname.Text);
            cmd.Parameters.AddWithValue("@lname", txt_lname.Text);
            cmd.Parameters.AddWithValue("@age", txt_age.Text);
            cmd.Parameters.AddWithValue("@address", txt_address.Text);
            cmd.Parameters.AddWithValue("@deptid", cb_dept.SelectedValue);


            int roweffected = cmd.ExecuteNonQuery();
            con.Close();

            if (roweffected > 0)
            {
                txt_id.Text = txt_lname.Text = txt_fname.Text = txt_address.Text = txt_age.Text = "";
                lbl_status.Text = "Added";
                fillGrid();

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure to delete this student?", "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                cmd = new SqlCommand("delete from student where st_id=@id", con);

                cmd.Parameters.AddWithValue("@id", cb_students.SelectedValue);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
                MessageBox.Show("Deleted successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fillGrid();
            }
        }

        private void dgv_Student_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            txt_id.Text = dgv_Student.SelectedRows[0].Cells[0].Value.ToString();
            txt_fname.Text = dgv_Student.SelectedRows[0].Cells[1].Value.ToString();
            txt_lname.Text = dgv_Student.SelectedRows[0].Cells[2].Value.ToString();
            txt_address.Text = dgv_Student.SelectedRows[0].Cells[3].Value.ToString();
            txt_age.Text = dgv_Student.SelectedRows[0].Cells[4].Value.ToString();


            cmd = new SqlCommand("select dept_id from student where st_id=@id", con);
            cmd.Parameters.AddWithValue("@id", txt_id.Text);
            con.Open();
            object o = cmd.ExecuteScalar();
            cb_dept.SelectedValue = o;
            con.Close();
            //cb_dept.SelectedValue= dgv_Student.SelectedRows[0].Cells[5].Value.ToString();

            btn_add.Enabled = false;
            txt_id.Enabled = false;

        }

        private void cb_students_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            cmd= new SqlCommand ("update student set st_fname=@fname,st_lname=@lname,st_age=@age,st_address=@address,dept_id=@deptid where st_id=@id", con);
            cmd.Parameters.AddWithValue("@id", txt_id.Text);
            cmd.Parameters.AddWithValue("@fname", txt_fname.Text);
            cmd.Parameters.AddWithValue("@lname", txt_lname.Text);
            cmd.Parameters.AddWithValue("@age", txt_age.Text);
            cmd.Parameters.AddWithValue("@address", txt_address.Text);
            cmd.Parameters.AddWithValue("@deptid", cb_dept.SelectedValue);
            con.Open();
            int msg=cmd.ExecuteNonQuery ();
            con.Close();
            if (msg > 0)
            {                 MessageBox.Show("Updated successfully", "Update", MessageBoxButtons.OK, MessageBoxIcon.Information);
                fillGrid();
            }
        }
    }
}
