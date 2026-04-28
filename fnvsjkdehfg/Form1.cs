using Npgsql;
using System.Data;

namespace fnvsjkdehfg
{
    public partial class Form1 : Form
    {
        static string connectionString = 
            "Host=46.191.235.28; Port=5432; " +
            "Username=postgres;Password=1111;" +
            "database = P_511_Students";

        NpgsqlConnection conn = new NpgsqlConnection(connectionString);
        static DataTable myTable = new DataTable();

        public Form1()
        {
            myTable = null;
            conn.Open(); 
            InitializeComponent();
            getTable();
            setTable();

        }

        public void getTable()
        {
            DataTable table = new DataTable();
            string SelectSQL = "Select * FROM \"ahmetov_prepod\".\"UserTasks\";";
            using (conn)
            {
                using (var command = new NpgsqlCommand(SelectSQL, conn))
                {
                    using (var reader = command.ExecuteReader())
                    { 
                            table.Load(reader);
                            myTable = table;
                            MessageBox.Show("Данные считаны");
                    }
                }
            }
        }
        public void setTable()
        {
            if (myTable != null)
            {
                MessageBox.Show("Данные имеются , выгружаю их в DGV");
                dataGridView1.DataSource = myTable;
            }
            else
            {
                MessageBox.Show("Данных нет , выгрузка невозможна");
            }
        }

    }
}
