using Dapper;
using Npgsql;
public class GroupRepository
{
    public async Task AddGroup(Group group)
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = "insert into groups(name, max_students, course_id) values(@name, @maxStudents, @courseId)";
        await connection.ExecuteAsync(query);

    }

    public async Task DeleteGroup(int id)
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = "delete from groups where id = @id";
        await connection.ExecuteAsync(query, new { id });
    }

    public async Task<List<Group>> GetAllGroups()
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = "select * from groups";
        var groups = await connection.QueryAsync<Group>(query);
        return groups.ToList();
    }


    public async Task UpdateGroup(Group group)
    {
        using var connection = Database.Connection();
        connection.Open();
        var query = "update groups set name = @name, max_students = @maxStudents, course_id = @courseId where id = @id";
        await connection.ExecuteAsync(query, new
        {
            name = group.Name,
            maxStudents = group.MaxStudents,
            courseId = group.CourseId,
            id = group.Id
        });
    }
}




