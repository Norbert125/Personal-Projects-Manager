using Personal_Projects_Manager.Models;

namespace Personal_Projects_Manager.Services;

public interface IProjectRepository {
    Task DeleteProjectAsync(string key);
    Task DeleteAllAsync();
    Task ReplaceAllAsync(List<Project> projects);
    Task<Project?> GetProjectAsync(string key);
    Task<List<Project>> GetProjectsAsync();
    string NewProjectKey();
    string NewStepKey(Project p);
    string NewTodoKey(Step s);
    Task SaveProjectAsync(Project p);
}