using Npgsql;
using Dapper;       
namespace Infrastructure.Repository;
public class CourseRepository: ICourseRepository
{
      public async Task AddCourseAsync(Course course)
    {
        using var connection = Database.Connection();
        await connection.OpenAsync();
        var query = "INSERT INTO courses (name, description) VALUES (@Name, @Description)";
        await connection.ExecuteAsync(query, course);
    }
    public async Task DeleteCourseAsync(int id)
    {
        using var connection = Database.Connection();
        await connection.OpenAsync();
        var query = "DELETE FROM courses WHERE id = @Id";
        await connection.ExecuteAsync(query, new { Id = id });
    }
    public async Task<List<Course>> GetAllCoursesAsync()
    {
        using var connection = Database.Connection();
        await connection.OpenAsync();
        var query = "SELECT * FROM courses";
        return (await connection.QueryAsync<Course>(query)).ToList();
    }
    public async Task UpdateCourseAsync(Course course)
    {
        using var connection = Database.Connection();
        await connection.OpenAsync();
        var query = "UPDATE courses SET name = @Name, description = @Description WHERE id = @Id";
        await connection.ExecuteAsync(query, course);
    }
    public async Task<Course?> GetCourseByIdAsync(int id)
    {
        using var connection = Database.Connection();
        await connection.OpenAsync();
        var query = "SELECT * FROM courses WHERE id = @Id";
        return await connection.QueryFirstOrDefaultAsync<Course>(query, new { Id = id });
    }

}

public interface ICourseRepository
{
}