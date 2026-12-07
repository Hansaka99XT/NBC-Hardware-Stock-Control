using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

namespace Hansaka_017_GUI_CW_2026
{
    internal class Connection
    {
        internal DataSet dset = new DataSet();
        public SqlDataAdapter sqlda = new SqlDataAdapter();
        public SqlCommand cmd = new SqlCommand();
        public SqlConnection conn = new SqlConnection();

        private string Sqlds = @"Data Source=.\SQLEXPRESS;Initial Catalog=NGC_HARDWARE;Integrated Security=True;Trust Server Certificate=True";

        public Connection()
        {
            conn.ConnectionString = Sqlds;
            cmd.Connection = conn;
        }
    }
}
