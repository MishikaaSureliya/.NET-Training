using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Collections;
using System.IO;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace RegistrationForm
{
    public partial class Registration : Page
    {
        // Reference Type Class
        class Student
        {
            public int age;
        }

        // Constructor + Destructor Example
        class Person
        {
            public Person()
            {
                // Constructor
            }

            ~Person()
            {
                // Destructor
            }
        }
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CheckNumbers();
                CheckLoops();
                CheckWLoops();
                ShowValueTypeExample();
                ShowReferenceTypeExample();
                ShowConstructor();
                ShowArray();
                ShowDictionary();
                ShowArrayListExample();
                CheckClassObject();
                CheckEncapsulation();
                CheckInheritance();
                CheckPolymorphism();
                LoadGrid();
                try
                {
                    lblResult.Text = "<br/><b>File Handling Example</b><br/>";

                    string path = Server.MapPath("~/testfile.txt");

                    // Writing to file
                    File.WriteAllText(path, "Hello Mishika" + Environment.NewLine);

                    lblResult.Text += "Data written to file successfully<br/>";

                    // Reading from file
                    string data = File.ReadAllText(path);

                    lblResult.Text += "<br/>File Content:<br/>";
                    lblResult.Text += data;
                }
                catch (Exception ex)
                {
                    lblResult.Text += "Error: " + ex.Message;
                }
                finally
                {
                    lblResult.Text += "<br/>Program Finished";
                }
            }
        }

        public void CheckNumbers()
        {
            int a = 20;
            int b = 10;
            lblNumber.Text += "<br/><b>If-Else Example</b><br/>";
            if (a > b)
            {
                lblNumber.Text += "PageLoad Function: a is greater than b<br/>";
            }
            else
            {
                lblNumber.Text += "PageLoad Function: b is greater than a<br/>";
            }
        }

        public void CheckLoops()
        {
            lblLoop.Text = "";
            lblLoop.Text += "<br/><b>For Loop Example</b><br/>";
            for (int i = 0; i <= 5; i++)
            {
                lblLoop.Text += "For Loop " + i + "<br/>";
            }
        }
        public void CheckWLoops()
        {
            lblWLoop.Text = "";
            lblWLoop.Text += "<br/><b>While Loop Example</b><br/>";
            int j = 1;
            while(j<=3)
            {
                lblWLoop.Text += "While Loop " + j + "<br/>";
                j++;
            }

        }
        public void ShowValueTypeExample()
        {
            int a = 10;
            int b = a;

            b = 20;
            lblResult.Text = "<br/><b>Value Type Example</b><br/>";
            lblResult.Text += "a = " + a + "<br/>" +
                             "b = " + b + "<br/>";
        }
        public void ShowReferenceTypeExample()
        {
            Student s1 = new Student();
            s1.age = 20;

            Student s2 = s1;
            s2.age = 30;
            lblRef.Text = "<br/><b>Reference Type Example</b><br/>";
            lblRef.Text += "Age from s1:" + s1.age + "<br/><br/>";
        }
        // CONSTRUCTOR + DESTRUCTOR
        public void ShowConstructor()
        {
            Person p = new Person();

            lblResult.Text += "<br><b>Constructor Example</b><br>";
            lblResult.Text += "Person object created<br>";
        }

        // ARRAY
        public void ShowArray()
        {
            int[] numbers = { 10, 20, 30 };

            lblResult.Text += "<br><b>Array Example</b><br>";

            foreach (int n in numbers)
            {
                lblResult.Text += n + "<br>";
            }
        }

        // LIST
        public void ShowArrayListExample()
        {
            ArrayList list = new ArrayList();

            list.Add(10);        // int
            list.Add("Mishika"); // string
            list.Add(25.5);      // double
            list.Add(true);      // bool

            lblArray.Text = ""; // reset label

            lblArray.Text = "<br/><b>ArrayList Example (Dynamic Datatype)</b><br/>";

            foreach (var item in list)
            {
                lblArray.Text += item + "<br/>";
            }
        }

        // DICTIONARY
        public void ShowDictionary()
        {
            Dictionary<int, string> students = new Dictionary<int, string>();

            students.Add(1, "Mishika");
            students.Add(2, "Rahul");

            lblResult.Text += "<br><b>Dictionary Example</b><br>";

            foreach (var item in students)
            {
                lblResult.Text += item.Key + " : " + item.Value + "<br>";
            }
        }
        //Class and Object Example
        public void CheckClassObject()
        {
            Student1 s = new Student1();   // creating object

            s.name = "Mishika";          // assigning value
            lblResult.Text += "<br/><b>Class and Object</b>";
            lblResult.Text += "<br/>Student Name: " + s.name + "<br/>";
        }

        class Student1
        {
            public string name;
        }

        //Encapsulation Example
        public void CheckEncapsulation()
        {
            Person1 p = new Person1();
            p.SetName("Rahul");

            lblResult.Text += "<br/><b>Encapsulation</b><br/>";
            lblResult.Text += p.GetName();
        }

        class Person1
        {
            private string name;

            public void SetName(string n)
            {
                name = n;
            }

            public string GetName()
            {
                return "Person Name: " + name + "<br/>";
            }
        }

        //Inheritance Example
        public void CheckInheritance()
        {
            Dog d = new Dog();

            lblResult.Text += "<br/><b>Inheritance</b><br/>";
            lblResult.Text += d.Eat() + "<br/>";
            lblResult.Text += d.Bark() + "<br/>";
        }

        class Animal
        {
            public string Eat()
            {
                return "Animal is eating";
            }
        }

        class Dog : Animal
        {
            public string Bark()
            {
                return "Dog is barking";
            }
        }

        //Polymorphism Example
        public void CheckPolymorphism()
        {
            Calculator c = new Calculator();

            lblResult.Text += "<br/><b>Polymorphism</b><br/>";
            lblResult.Text += "Add(5,3) = " + c.Add(5, 3) + "<br/>";
            lblResult.Text += "Add(5,3,2) = " + c.Add(5, 3, 2) + "<br/>";
        }

        class Calculator
        {
            public int Add(int a, int b)
            {
                return a + b;
            }

            public int Add(int a, int b, int c)
            {
                return a + b + c;
            }
        }

        protected void ValidateGender(object source, ServerValidateEventArgs args)
        {
            args.IsValid = rbMale.Checked || rbFemale.Checked;
        }

        protected void chkVaccinated_CheckedChanged(object sender, EventArgs e)
        {
            FileUpload1.Visible = chkVaccinated.Checked;
        }
        void LoadGrid()
        {
            string conn = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conn);

            SqlCommand cmd = new SqlCommand("SELECT * FROM Students", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);

            DataTable dt = new DataTable();

            da.Fill(dt);

            GridView1.DataSource = dt;
            GridView1.DataBind();
        }
        protected void btnSubmit_Click(object sender, EventArgs e)
        {
            lblMessage.Text = "Registration Successfull!";
            try
            {
                string conn = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

                SqlConnection con = new SqlConnection(conn);

                con.Open();

                string gender = "";

                if (rbMale.Checked)
                    gender = "Male";
                else if (rbFemale.Checked)
                    gender = "Female";

                SqlCommand cmd = new SqlCommand("InsertStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@Contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@Email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@DOB", txtDOB.Text);
                cmd.Parameters.AddWithValue("@Gender", gender);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@Vaccinated", chkVaccinated.Checked);

                cmd.ExecuteNonQuery();

                con.Close();

                lblMessage.Text = "Registration Successful!";
            }
            catch (Exception ex)
            {
                lblMessage.Text = ex.Message;
            }
            LoadGrid();
            string name = txtFirstName.Text;

            // Session
            Session["username"] = name;

            // Cookie
            Response.Cookies["username"].Value = name;
            Response.Cookies["username"].Expires = DateTime.Now.AddMinutes(10);

            // Application
            if (Application["TotalUsers"] == null)
                Application["TotalUsers"] = 0;

            Application["TotalUsers"] = (int)Application["TotalUsers"] + 1;

            // Cache
            Cache["username"] = name;

            // Redirect with query string
            Response.Redirect("Welcome.aspx?name=" + name);
        }
        protected void GridView1_RowEditing(object sender, GridViewEditEventArgs e)
        {
            GridView1.EditIndex = e.NewEditIndex;
            LoadGrid();
        }
        protected void GridView1_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            GridView1.EditIndex = -1;
            LoadGrid();
        }
        protected void GridView1_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conn);

            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            GridViewRow row = GridView1.Rows[e.RowIndex];

            string fname = ((TextBox)row.Cells[1].Controls[0]).Text;
            string lname = ((TextBox)row.Cells[2].Controls[0]).Text;
            string contact = ((TextBox)row.Cells[3].Controls[0]).Text;
            string email = ((TextBox)row.Cells[4].Controls[0]).Text;
            DateTime dob = Convert.ToDateTime(((TextBox)row.Cells[5].Controls[0]).Text);
            string gender = ((TextBox)row.Cells[6].Controls[0]).Text;
            string address = ((TextBox)row.Cells[7].Controls[0]).Text;
            bool vaccinated = Convert.ToBoolean(((TextBox)row.Cells[8].Controls[0]).Text);


            SqlCommand cmd = new SqlCommand("UpdateStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@FirstName", fname);
            cmd.Parameters.AddWithValue("@LastName", lname);
            cmd.Parameters.AddWithValue("@Contact", contact);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@DOB", dob);
            cmd.Parameters.AddWithValue("@Gender", gender);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@Vaccinated", vaccinated);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            GridView1.EditIndex = -1;
            LoadGrid();
        }
        protected void GridView1_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            string conn = ConfigurationManager.ConnectionStrings["MyDB"].ConnectionString;

            SqlConnection con = new SqlConnection(conn);

            int id = Convert.ToInt32(GridView1.DataKeys[e.RowIndex].Value);

            SqlCommand cmd = new SqlCommand("DeleteStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Id", id);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            LoadGrid();
        }
    }

}