using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Model;
using System.Data.SqlClient;


namespace DataAccess
{
    

    public class DapperStudentRepository : IStudentRepository
    {
        private readonly string connectionString;

        public DapperStudentRepository(string connection)
        {
            connectionString = connection;
        }

        public void Create(Student student)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Execute("INSERT INTO Students (Name, Speciality, [Group]) VALUES (@Name, @Speciality, @Group)", student);
            }
        }

        public List<Student> ReadAll()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                return conn.Query<Student>("SELECT * FROM Students").ToList();
            }
        }

        public Student ReadById(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                return conn.QuerySingleOrDefault<Student>("SELECT * FROM Students WHERE Id = @Id", new { Id = id });
            }
        }

        public void Delete(int id)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Execute("DELETE FROM Students WHERE Id = @Id", new { Id = id });
            }
        }
    }

}
