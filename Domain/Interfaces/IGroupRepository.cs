namespace Infrastructure.Interfaces;

public interface IGroupRepository
{
    public Task AddGroupAsync(Group group);
    public Task DeleteGroupAsync(int id);
    public Task<List<Group>> GetAllGroupsAsync();
    public Task UpdateGroupAsync(Group group);
}
