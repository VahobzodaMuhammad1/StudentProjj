namespace Infrastructure.Interfaces;

public interface ICourseRepository
{
    public Task AddCourseAsync(Course course);
    public Task DeleteCourseAsync(int id);
    public Task<List<Course>> GetAllCoursesAsync();
    public Task UpdateCourseAsync(Course course);
    public Task<Course?> GetCourseByIdAsync(int id);
    
}
