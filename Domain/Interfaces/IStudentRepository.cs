namespace Infrastructure.Interfaces;

public interface IStudentRepository
{
    public Task AddStudentAsync(Student student);
    public Task DeleteStudentAsync(int id);
    public Task<List<Student>> GetAllStudentsAsync();
    public Task UpdateStudentAsync(Student student);
}
