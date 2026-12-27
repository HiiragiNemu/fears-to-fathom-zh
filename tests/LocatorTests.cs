using System;
using System.IO;
using System.Text;
using System.Linq;

internal static class LocatorTests
{
    static string a, b, c;
    static int checks;
    static string Q(string value) { return "\"" + value.Replace("\\","\\\\") + "\""; }
    static string Put(string file, string text)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(file));
        File.WriteAllText(file, text, new UTF8Encoding(false));
        return file;
    }
    static string Install(string root, string name, int ep)
    {
        string stem = ep == 1 ? "Fears To Fathom" : "Fears To Fathom - Norwood Hitchhike";
        string id = ep == 1 ? "1671340" : "1763050";
        string dir = Path.Combine(root, "steamapps", "common", name);
        Put(Path.Combine(dir, stem + ".exe"), "");
        Put(Path.Combine(dir, stem + "_Data", "Managed", "Assembly-CSharp.dll"), "");
        Put(Path.Combine(root,"steamapps","appmanifest_"+id+".acf"),Manifest(id, "4", name));
        return dir;
    }
    static string Manifest(string id, string flags, string name)
    {
        return "\"AppState\"{\n\"appid\" "+Q(id)+" \"StateFlags\" "+Q(flags)+" \"installdir\" "+Q(name)+"}";
    }
    static void Check(string title, int ep, string[] roots, params string[] expected)
    {
        string[] actual = SteamLocator.FindIn(ep, roots);
        if (!actual.SequenceEqual(expected, StringComparer.OrdinalIgnoreCase))
            throw new Exception(title + " expected " + String.Join(",",expected)+" got "+String.Join(",",actual));
        Console.WriteLine("PASS "+title);
        checks++;
    }
    static void Main(string[] args)
    {
        if(args.Length == 1 && args[0] == "--live")
        {
            foreach(int ep in new[]{1,2}) foreach(string game in SteamLocator.Find(ep)) Console.WriteLine(game);
            return;
        }
        if(args.Length != 1 || !System.Text.RegularExpressions.Regex.IsMatch(Path.GetFileName(args[0]),@"^ftf-test-[0-9a-f]{32}$") || !File.Exists(Path.Combine(args[0],"test.sentinel")) || !Directory.Exists(args[0])) throw new Exception();
        a=Path.Combine(args[0],"Steam"); b=Path.Combine(args[0],"第二库 B"); c=Path.Combine(args[0],"third");
        string one=Install(a,"Home",1), two=Install(b,"Norwood",2), extra=Install(c,"Another Home",1);
        string[] roots = { a, a.ToLowerInvariant(), a.Replace('\\','/') + "/", null, "relative", @"\\invalid\share" };
        Check("unknown episode",3,roots);
        Check("empty roots",1,null);
        Check("dedup direct",1,roots,one);
        Check("cross episode",2,roots);
        string vdf=Put(Path.Combine(a,"steamapps","libraryfolders.vdf"),
            "\"libraryfolders\" { // old and new\n \"0\" {\"path\" "+Q(a)+"} \"1\" { \"path\" "+Q(b)+" \"apps\" {\"1763050\" \"0\"}} \"2\" "+Q(c)+" }");
        Check("new format",2,roots,two);
        Check("old format multiple",1,roots,one,extra);
        Put(vdf,"\"LibraryFolders\" {\"1\" "+Q(c));
        Check("truncated vdf preserves direct",1,roots,one);
        Put(Path.Combine(a,"config","libraryfolders.vdf"),"\"LibraryFolders\" {\"1\" "+Q(b)+"}");
        Check("legacy config",2,roots,two);
        string acf=Path.Combine(a,"steamapps","appmanifest_1671340.acf");
        Put(acf,Manifest("1763050","4","Home")); Check("wrong id",1,roots);
        Put(acf,Manifest("1671340","1028","Home")); Check("wrong flags",1,roots);
        Put(acf,"\"AppState\" {\"nested\" {\"appid\" \"1671340\"} \"StateFlags\" \"4\" \"installdir\" \"Home\"}");
        Check("nested id",1,roots);
        Put(acf,Manifest("1671340","4","Home").Replace("}", " \"APPID\" \"1671340\"}"));
        Check("duplicate id",1,roots);
        foreach (var name in new[]{@"..\common\Home","./Home","Home.","Home ",one,@"\\invalid\share","Home:ads","Alias"})
        {
            Put(acf,Manifest("1671340","4",name)); Check("reject "+name,1,roots);
        }
        Put(acf, Manifest("1671340","4","Home"));
        Check("junction root",1,new[] {Path.Combine(args[0],"LinkedSteam")});
        File.Delete(Path.Combine(one,"Fears To Fathom.exe")); Check("missing executable",1,roots);
        File.Delete(Path.Combine(two,"Fears To Fathom - Norwood Hitchhike_Data","Managed","Assembly-CSharp.dll"));
        Check("missing dll",2,roots);
        Console.WriteLine(checks+" passed");
    }
}
