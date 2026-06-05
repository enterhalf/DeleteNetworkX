using Microsoft.Win32;
using System.Text.RegularExpressions;

public class Reg {
    public string path;
    public string deletePattern;
    public string[] deleteList = Array.Empty<string>();

    public Reg(string path, string deletePattern) {
        this.path = path;
        this.deletePattern = deletePattern;
    }

    public void GenList() {
        using RegistryKey rk = Registry.LocalMachine.OpenSubKey(path)
            ?? throw new InvalidOperationException($"无法打开注册表路径: {path}");
        deleteList = rk.GetSubKeyNames();
    }

    public void DeleteList() {
        foreach (string key in deleteList) {
            string keyname = $@"HKEY_LOCAL_MACHINE\{path}\{key}";
            var res = Registry.GetValue(keyname, "Description", null);

            if (res is string desc && Regex.IsMatch(desc, deletePattern)) {
                using RegistryKey rk = Registry.LocalMachine.OpenSubKey(path, true)
                    ?? throw new InvalidOperationException($"无法打开注册表路径: {path}");
                rk.DeleteSubKey(key);
                Console.WriteLine($"{key} 已删除");
            }
        }
    }

    public void Delete() {
        GenList();
        DeleteList();
    }
}