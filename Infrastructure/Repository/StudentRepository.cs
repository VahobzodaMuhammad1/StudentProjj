using Dapper;
using Npgsql;

public class StudentRepository
{
    public async Task AddStudent(Student student)
    {
        using var connection = Database.Connection();
        connection.Open();
        var sqlQuery = $"insert into students(name, age) values('{student.Name}', {student.Age})";
        await connection.ExecuteAsync(sqlQuery);
    }

    public async Task DeleteStudent(int id)
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = $"delete from students where id={id}";
        await connection.ExecuteAsync(query);
    }

    public async Task<List<Student>> GetAllStudents()
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = "select * from students";
        var students = await connection.QueryAsync<Student>(query);
        return students.ToList();
    }

    public async Task<Student> GetStudentById(int id)
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = $"select * from students where id={id}";
        var student = await connection.QueryFirstOrDefaultAsync<Student>(query);
        return student;
    }
}