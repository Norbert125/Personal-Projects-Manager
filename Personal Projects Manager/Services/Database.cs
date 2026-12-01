using System.Diagnostics;
using Personal_Projects_Manager.Models;
using SQLite;
namespace Personal_Projects_Manager.Services;

public class Database : IProjectRepository {

    private SQLiteAsyncConnection? connection;

    private Counter? counter;

    private Task? initTask;


    private async Task InitAsync() {
        string path = Path.Combine(FileSystem.AppDataDirectory, "projects.db3");
        connection = new SQLiteAsyncConnection(path, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        Debug.WriteLine(path);

        await connection.CreateTableAsync<Project>();
        await connection.CreateTableAsync<Counter>();

        counter = await connection.FindAsync<Counter>(1);
        if (counter == null) { counter = new Counter { Id = 1, Next = 1 }; await connection.InsertAsync(counter); }
    }

    public async Task<List<Project>> GetProjectsAsync() {
        initTask ??= InitAsync();
        await initTask;
        List<Project> all = await connection!.Table<Project>().ToListAsync();
        foreach (Project p in all) {
            p.UnpackJson();
        }
        return all;
    }

    public async Task<Project?> GetProjectAsync(string key) {
        initTask ??= InitAsync();
        await initTask;
        Project? p = await connection!.FindAsync<Project>(key);
        if (p != null) { p.UnpackJson(); }
        return p;
    }

    public async Task SaveProjectAsync(Project p) {
        initTask ??= InitAsync();
        await initTask;
        p.PackJson();
        await connection!.RunInTransactionAsync(tx => { tx.InsertOrReplace(p); tx.Update(counter); });
    }

    public async Task DeleteProjectAsync(string key) {
        initTask ??= InitAsync();
        await initTask;
        await connection!.DeleteAsync<Project>(key);
    }

    public string NewProjectKey() {
        if (counter == null) { throw new InvalidOperationException("Database not initialized"); }
        int nxt = counter.Next;
        counter.Next++;
        return "P" + nxt;
    }
    
    public string NewStepKey(Project p) {
        int nxt = p.NextStepNumber;
        p.NextStepNumber++;
        return p.Key + "-S" + nxt;
    }

    public string NewTodoKey(Step s) {
        int nxt = s.NextTodoNumber;
        s.NextTodoNumber++;
        return s.Key + "-T" + nxt;
    }

    public async Task DeleteAllAsync() {
        initTask ??= InitAsync();
        await initTask;
        await connection!.DeleteAllAsync<Project>();
    }

    public async Task ReplaceAllAsync(List<Project> projects) {
        initTask ??= InitAsync();
        await initTask;
        int highest = 0;
        foreach(Project p in projects) {
            p.PackJson();
            string res = p.Key.Substring(1);
            if (int.TryParse(res, out int n) && n > highest ) { highest = n; }
        }
        if (counter!.Next <= highest) { counter!.Next = highest + 1; }
        await connection!.RunInTransactionAsync(tx => { tx.DeleteAll<Project>(); foreach (Project p in projects) { tx.InsertOrReplace(p); } tx.Update(counter); });
    }
}
