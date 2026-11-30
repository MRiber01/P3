public class PythonScript
{
    public string name;
    public string path;
    public string arguments;
    public bool launchOnStart;
    
    public PythonScript(string name, string path, string arguments, bool launchOnStart)
    {
        this.name = name;
        this.path = path;
        this.arguments = arguments;
        this.launchOnStart = launchOnStart;
    }
}
