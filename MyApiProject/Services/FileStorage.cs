namespace MyApiProject.Models;

public class FileStorage<T> where T : class
{
    private readonly string _filePath;
    private readonly List<T> _items;
    private readonly Func<T, int> _getId;
    private readonly Action<T, int> _setId;

    public FileStorage(string fileName, Func<T, int> getId, Action<T, int> setId)
    {
        // 获取当前工作目录下的 data 文件夹
        var dataDir = Path.Combine(Directory.GetCurrentDirectory(), "data");
        Directory.CreateDirectory(dataDir);
        
        _filePath = Path.Combine(dataDir, fileName);
        _getId = getId;
        _setId = setId;
        _items = Load();
    }

    private List<T> Load()
    {
        if (!File.Exists(_filePath))
            return new List<T>();

        var json = File.ReadAllText(_filePath);
        return System.Text.Json.JsonSerializer.Deserialize<List<T>>(json) ?? new List<T>();
    }

    public void Save()
    {
        var json = System.Text.Json.JsonSerializer.Serialize(_items, new System.Text.Json.JsonSerializerOptions 
        { 
            WriteIndented = true 
        });
        File.WriteAllText(_filePath, json);
    }

    public List<T> GetAll() => _items;

    public T? GetById(int id) => _items.FirstOrDefault(x => _getId(x) == id);

    public List<T> Where(Func<T, bool> predicate) => _items.Where(predicate).ToList();

    public void Add(T item)
    {
        int maxId = _items.Any() ? _items.Max(_getId) : 0;
        _setId(item, maxId + 1);
        _items.Add(item);
        Save();
    }

    public bool Update(int id, Action<T> updateAction)
    {
        var item = GetById(id);
        if (item == null) return false;
        
        updateAction(item);
        Save();
        return true;
    }

    public bool Delete(int id)
    {
        var item = GetById(id);
        if (item == null) return false;
        
        _items.Remove(item);
        Save();
        return true;
    }
}
