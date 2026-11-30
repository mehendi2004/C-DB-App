using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace app10
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();
        DataSet myDS = new DataSet();
        MySqlDataAdapter myDA;
        int recPOS;
        int recCount;
        public Form1()
        {
            InitializeComponent();
        }
        private void getAllRecoreds()
        {
            String getAllSQL = "SELECT * FROM studenttbl";
            myDA = new MySqlDataAdapter(getAllSQL, connection);
            myDS.Tables.Clear();
            myDA.Fill(myDS, "myTBL");
            recCount = myDS.Tables["myTBL"].Rows.Count;
        }

       

        private void Form1_Load(object sender, EventArgs e)
        {
            

            string connectionString = @"server=localhost;user id=root;password=;database=studentdb";
            connection = new MySqlConnection(connectionString);
            connection.Open();
            MessageBox.Show(connection.State.ToString());
            this.getAllRecoreds();
            

            textBox1.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
            connection.Close();
        }

        private void btnadd_Click(object sender, EventArgs e)
        {
            if(connection.State == ConnectionState.Closed)
            {
                connection.Open();
                string insertSQL = "INSERT INTO studenttbl VALUES(" + textBox1.Text + ",'" + textBox2.Text + "','" + textBox3.Text + "','"
                    + textBox4.Text + "','" + textBox5.Text + "')";

                MySqlCommand sqlcmd = new MySqlCommand(insertSQL, connection);
                sqlcmd.ExecuteNonQuery();
                MessageBox.Show("New Record Added!");
                this.getAllRecords();
                this.CalltoGVD();

                textBox1.Text = "";
                textBox2.Text = "";
                textBox3.Text = "";
                textBox4.Text = "";
                textBox5.Text = "";
            }
            else
            {

            }
        }

        public void recordallFormDB()
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }


        private void btnnext_Click(object sender, EventArgs e)
        {
            recPOS++;
            if(recPOS<=recCount-1)
            {
                this.recordallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the last record.\nDo you want to move to first record?"
                    , "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if(respond==DialogResult.Yes)
                {
                    recPOS = 0;
                    this.recordallFormDB();
                }
                else
                {

                }
            }

        }

        private void btnpre_Click(object sender, EventArgs e)
        {

            recPOS--;
            if (recPOS >= 0)
            {
                this.recordallFormDB();
            }
            else
            {
                DialogResult respond = MessageBox.Show("You are in the First record.\nDo you want to move to Last record?"
                  , "Next", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1);
                if (respond == DialogResult.Yes)
                {
                    recPOS = recCount - 1;
                    this.recordallFormDB();
                }
                else
                {

                }

            }
        }
        private void getAllRecords()
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[recPOS][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[recPOS][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[recPOS][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[recPOS][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[recPOS][4].ToString();
        }
        private void Clear()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }


        private void btnupdate_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to update this selected record", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(DialogResult==DialogResult.Yes)
            {
                if(connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                String updateSQL = "UPDATE studenttbl SET studentname= '" + textBox2.Text.Trim() + "', studentbatch ='" + textBox3.Text.Trim() + "',studentcourse='" + textBox4.Text.Trim() + "',studentaddress='" + textBox5.Text.Trim() + "'WHERE studentid='" + int.Parse(textBox1.Text.Trim()) + "'"; 
                MessageBox.Show(updateSQL);

                MySqlCommand sqlcmd = new MySqlCommand(updateSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Recored updated!  Successfully");
                this.Clear();
                getAllRecoreds();
                this.getAllRecords();
                this.CalltoGVD();

                if(connection.State != ConnectionState.Closed)
                {
                    connection.Close();

                }
            }
        }

        private void btnfirst_Click(object sender, EventArgs e)
        {
            textBox1.Text = myDS.Tables["myTBL"].Rows[0][0].ToString();
            textBox2.Text = myDS.Tables["myTBL"].Rows[0][1].ToString();
            textBox3.Text = myDS.Tables["myTBL"].Rows[0][2].ToString();
            textBox4.Text = myDS.Tables["myTBL"].Rows[0][3].ToString();
            textBox5.Text = myDS.Tables["myTBL"].Rows[0][4].ToString();
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            DialogResult = MessageBox.Show("Do you really want to update this selected record", "Update", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (DialogResult == DialogResult.Yes)
            {
                if (connection.State != ConnectionState.Open)
                {
                    connection.Open();
                }
                String deleteSQL = "DELETE FROM studenttbl WHERE studentid='" + int.Parse(textBox1.Text.Trim()) + "'";
                MessageBox.Show(deleteSQL);

                MySqlCommand sqlcmd = new MySqlCommand(deleteSQL, connection);

                sqlcmd.ExecuteNonQuery();

                MessageBox.Show("Recored Delete Sucssefully!");
                this.Clear();
                this.getAllRecords();
                CalltoGVD();

                if (connection.State != ConnectionState.Closed)
                {
                    connection.Close();

                }
            }
        }
        private void CalltoGVD()
        {
            datadgv.DataSource = myDS.Tables["myTBL"];

            datadgv.Columns[1].HeaderText = "Student ID";
            datadgv.Columns[2].HeaderText = "Full Name";
            datadgv.Columns[3].HeaderText = "Course";
            datadgv.Columns[4].HeaderText = "Batch";
            datadgv.Columns[5].HeaderText = "Address";

            datadgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }


        private void btngrid_Click(object sender, EventArgs e)
        {
            if (connection.State != ConnectionState.Open)
            {
                connection.Open();

            }
            datadgv.Refresh();

            this.CalltoGVD();
            connection.Close();

        }

        private void datadgv_CellBorderStyleChanged(object sender, EventArgs e)
        {

        }

        private void datadgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int rowid = e.RowIndex;
            textBox1.Text = datadgv.Rows[rowid].Cells[1].Value.ToString();
            textBox2.Text = datadgv.Rows[rowid].Cells[2].Value.ToString();
            textBox3.Text = datadgv.Rows[rowid].Cells[3].Value.ToString();
            textBox4.Text = datadgv.Rows[rowid].Cells[4].Value.ToString();
            textBox5.Text = datadgv.Rows[rowid].Cells[5].Value.ToString();
        }

        private void btnrow_Click(object sender, EventArgs e)
        {
            for (int x = 0; x <= datadgv.Rows.Count-1; x++)
            {
                bool val = Convert.ToBoolean(datadgv.Rows[x].Cells[0].Value);
                if(val)
                {
                    MessageBox.Show(datadgv.Rows[x].Cells[1].Value.ToString());
                }
            }

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
