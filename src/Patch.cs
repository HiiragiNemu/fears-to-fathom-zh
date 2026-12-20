using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Windows.Forms;
using Mono.Cecil;
using Mono.Cecil.Cil;
using I=Mono.Cecil.Cil.Instruction;

class Patch {
    const string G="Assembly-CSharp.dll";
    const string A="resources.assets";
    const string R="Magius.FTF.dll", F="MagiusSC.ttf", U="UnityEngine.UI.dll", T="Unity.TextMeshPro.dll", L="Unity.Localization.dll";
    static string pkg=AppDomain.CurrentDomain.BaseDirectory, root, managed, backup;
    static int ep;
    static Dictionary<string,string> originals;
    static string[] files;
    static string Get(string path){using(var h=SHA256.Create())using(var f=File.OpenRead(path))return BitConverter.ToString(h.ComputeHash(f)).Replace("-","");}
    static void Check(bool ok,string error){if(!ok)throw new InvalidOperationException(error);}
    static string Live(string f){return Path.Combine(f==A?Path.GetDirectoryName(managed):managed,f);}
    static string Save(string f){return Path.Combine(backup,f);}
    static string Payload(string f){return f==F?Path.Combine(pkg,F):Path.Combine(pkg,"ep"+ep,R);}
    static string Ask(){
        using(var dialog=new FolderBrowserDialog()){
            dialog.Description="请选择 Steam 游戏根目录（含游戏 exe 的文件夹），不要选 _Data。";
            dialog.ShowNewFolderButton=false;
            return dialog.ShowDialog()==DialogResult.OK?dialog.SelectedPath:null;
        }
    }
    static void Select(string path){
        root=Path.GetFullPath(path.Trim().Trim('"'));
        string name="Fears To Fathom";
        ep=File.Exists(Path.Combine(root,name+".exe"))?1:2;
        if(ep==2)name+=" - Norwood Hitchhike";
        managed=Path.Combine(root,name+"_Data","Managed");
        backup=Path.Combine(root,"MagiusFTF-Backup");
        Check(File.Exists(Path.Combine(root,name+".exe")) && Directory.Exists(managed),"这不是支持的游戏目录。");
        Check(!Process.GetProcessesByName(name).Any(),"请先退出游戏。");
        originals = ep==1?new Dictionary<string,string>{
            {A,"8CC75F56F26C090861A47946EC959B60D2D61D09B585E8A34189304996483EAF"},
            {U,"A2C4AA36B7F952129541E40987C1960D6A62D95CA57669608A4FDFC20351B9EF"},
            {T,"C243C14C04A0FD9ADD50A140259B9C501351A680B7E812B734023FB372097502"}
        }:new Dictionary<string,string>{
            {G,"0B4FC3A57F21F7FD10B1B919ADD0E6F5157C4393A2D121F01EAE3DC471A6C275"},
            {U,"A07A596C8109ECB5CE67E2D97E50E6394B1F36C82485602AF9787BB01D8D1F52"},
            {T,"4D7CDC7E2834ED8C0AEB4833298A280C81CA0FD976B5FAED76D74996EEADDE0D"},
            {L,"4739515FCAB095C2FF329C7C372521A75E096D56E3DA32B36246393D2F4EB744"}
        };
        files=new[]{R}.Concat(originals.Keys).ToArray();
        Console.WriteLine("EP{0} · Steam {1} · {2}",ep,ep==1?12639265:11738415,root);
    }
    static void Compatible(){
        string expected=ep==1?"8944D5B1DF942E3EEA82B1EAFC7C660E4E8D79E9A79058736C092312B09E8416":"0B4FC3A57F21F7FD10B1B919ADD0E6F5157C4393A2D121F01EAE3DC471A6C275";
        Check(Get(ep==2 && File.Exists(Record)?Save(G):Live(G))==expected,"游戏版本不匹配。请检查 Steam 更新与其他模组。");
    }
    static void Original(){
        foreach(var f in originals.Keys) Check(Get(Live(f))==originals[f],"原版文件不匹配："+f);
        foreach(var f in new[]{R})Check(!File.Exists(Live(f)),"存在同名文件："+f);
    }
    static MethodDefinition Method(TypeDefinition t,string name){return t.Methods.Single(x=>x.Name==name);}
    static void Prepend(MethodDefinition m,params I[] code){
        var il=m.Body.GetILProcessor();var start=m.Body.Instructions[0];
        foreach(var ins in code)il.InsertBefore(start,ins);
    }
    static void TextHooks(ModuleDefinition m,TypeDefinition lib,bool tmp){
        var t=m.GetType(tmp?"TMPro.TMP_Text":"UnityEngine.UI.Text");
        var field=t.Fields.Single(x=>x.Name==(tmp?"m_text":"m_Text"));
        var apply=m.ImportReference(Method(lib,tmp?"Modern":"Legacy"));
        var classes=tmp?new[]{m.GetType("TMPro.TextMeshProUGUI"),m.GetType("TMPro.TextMeshPro")}:new[]{t};
        foreach(var c in classes){
            Prepend(Method(c,"OnEnable"),I.Create(OpCodes.Ldarg_0),I.Create(OpCodes.Ldarg_0),I.Create(OpCodes.Ldarg_0),
                I.Create(OpCodes.Ldfld,field),I.Create(OpCodes.Call,apply),I.Create(OpCodes.Stfld,field));
        }
        foreach(var s in t.Methods.Where(x=>x.HasBody && (x.Name=="set_text" || (tmp && x.Name=="SetText")) && x.Parameters.Count>0 && x.Parameters[0].ParameterType.FullName=="System.String")){
            Prepend(s,I.Create(OpCodes.Ldarg_0),I.Create(OpCodes.Ldarg_1),I.Create(OpCodes.Call,apply),I.Create(OpCodes.Starg,s.Parameters[0]));
        }
    }
    static int Inspect(string file){
        using(var m=ModuleDefinition.ReadModule(file)){
           int n=m.GetTypes().SelectMany(t=>t.Methods).Where(x=>x.HasBody).SelectMany(x=>x.Body.Instructions).Count(x=>x.OpCode==OpCodes.Call && ((MethodReference)x.Operand).DeclaringType.Namespace=="Magius");
           Check(n>0,"未找到汉化入口："+file);return n;
        }
    }
    // Record a locale change before the tables and text controls refresh.
    // This observes the existing notification, not dropdown label previews.
    static void BindDisplayLanguage(ModuleDefinition m,TypeDefinition gate){
        var settings=m.GetType("UnityEngine.Localization.Settings.LocalizationSettings");
        var notify=Method(settings,"SendLocaleChangedEvents");
        var locale=m.GetType("UnityEngine.Localization.Locale");
        var identifier=m.GetType("UnityEngine.Localization.LocaleIdentifier");
        var read=Method(locale,"get_Identifier");
        var code=Method(identifier,"get_Code");
        Check(!notify.IsStatic && notify.HasBody && notify.Parameters.Count==1 &&
              notify.Parameters[0].ParameterType.FullName==locale.FullName &&
              identifier.IsValueType && read.ReturnType.FullName==identifier.FullName &&
              !read.IsStatic && !code.IsStatic && code.ReturnType.FullName=="System.String",
              "语言通知接口与受支持版本不符。");
        var id=new VariableDefinition(identifier);
        notify.Body.Variables.Add(id);
        var original=notify.Body.Instructions[0];
        Prepend(notify,I.Create(OpCodes.Ldarg_1),I.Create(OpCodes.Brfalse,original),
            I.Create(OpCodes.Ldarg_1),I.Create(OpCodes.Callvirt,read),
            I.Create(OpCodes.Stloc,id),I.Create(OpCodes.Ldloca,id),I.Create(OpCodes.Call,code),
            I.Create(OpCodes.Call,m.ImportReference(Method(gate,"Changed"))));
    }
    static void Build(string f,string dest){
        // EP1: only replace the embedded fallback font payload. Keep every object offset intact.
        // EP2 already includes Noto Sans SC at a loadable resource path.
        if(f==A) {
            var raw=File.ReadAllBytes(Save(A));var font=File.ReadAllBytes(Payload(F));
            const int pos=9196096, capacity=350200;
            Check(ep==1 && BitConverter.ToInt32(raw,pos-4)==capacity && font.Length<=capacity && font.Length>10000,"字体数据版本不匹配。");
            Array.Clear(raw,pos,capacity);
            Buffer.BlockCopy(font,0,raw,pos,font.Length);
            File.WriteAllBytes(dest,raw);
            Console.WriteLine("EP1 · embedded CJK font: "+font.Length);
            return;
        }
        using(var rt=ModuleDefinition.ReadModule(Payload(R)))
        using(var m=ModuleDefinition.ReadModule(Save(f))){
            var lib=rt.GetType("Magius.Chinese");
            if(f==G){
                var cue=Method(m.GetTypes().Single(t=>t.FullName=="FinalHorrorManagerEP2/<PlayHellos>d__68"),"MoveNext");
                var calls=cue.Body.Instructions.Where(x=>x.OpCode==OpCodes.Callvirt && ((MethodReference)x.Operand).Name=="PlayOneShot").ToArray();
                Check(calls.Length==3 && calls[2].Offset==0xdd,"末段语音事件已变更。");
                var notify=m.ImportReference(Method(rt.GetType("Magius.Clues"),"Hello"));
                cue.Body.GetILProcessor().InsertAfter(calls[2],I.Create(OpCodes.Call,notify));
                var writer=m.GetType("dialogueType");
                var starts=writer.Methods.Where(x=>x.Name=="StartTyping" && x.HasBody && x.Parameters.Count>0 &&
                    x.Parameters[0].ParameterType.FullName=="System.String").ToArray();
                Check(starts.Length==2,"对白的逐字显示接口已变更。");
                var skip=writer.Fields.Single(x=>x.Name=="breakTyping" && x.FieldType.FullName=="System.Boolean");
                var active=writer.Fields.Single(x=>x.Name=="isRevealing" && x.FieldType.FullName=="System.Boolean");
                var carry=m.ImportReference(Method(lib,"CarrySkip"));
                foreach(var start in starts) {
                    Prepend(start,I.Create(OpCodes.Ldarg_0),I.Create(OpCodes.Ldarg_0),I.Create(OpCodes.Ldfld,skip),
                          I.Create(OpCodes.Ldarg_0),I.Create(OpCodes.Ldfld,active),I.Create(OpCodes.Ldarg_1),
                          I.Create(OpCodes.Call,carry),I.Create(OpCodes.Stfld,skip));
                }
            }else if(f==L){
                BindDisplayLanguage(m,rt.GetType("Magius.DisplayLanguage"));
                var getter=Method(m.GetType("UnityEngine.Localization.Tables.TableEntryData"),"get_Localized");
                var end=getter.Body.Instructions.Last();
                Check(end.OpCode==OpCodes.Ret,"本地化表格式变化。");
                getter.Body.GetILProcessor().InsertBefore(end,I.Create(OpCodes.Call,m.ImportReference(Method(lib,"Map"))));
            }else TextHooks(m,lib,f==T);
            m.Write(dest);
        }
        Console.WriteLine(f+" · hooks="+Inspect(dest));
    }
    static string Record {get{return Save("installed.sha256");}}
    static Dictionary<string,string> ReadRecord(){
        Check(File.Exists(Record),"未发现安装记录。");
        var map=File.ReadAllLines(Record).Select(s=>s.Split('\t')).ToDictionary(x=>x[0],x=>x[1]);
        foreach(var f in files)Check(map.ContainsKey(f) && map[f].Length==64,"安装记录不完整。");
        foreach(var f in originals.Keys)Check(Get(Save(f))==originals[f],"原版备份校验失败："+f);
        return map;
    }
    static void Verify(){
        Compatible();
        var map=ReadRecord();
        foreach(var f in files){
            var hash=Get(Live(f)); Check(hash==map[f],"校验不通过："+f);
            if(originals.ContainsKey(f)){if(f!=A)Inspect(Live(f));} else Check(hash==Get(Payload(f)),"安装包版本不同，请先用对应版本还原。");
            Console.WriteLine(f+" "+hash);
        }
        Console.WriteLine("VERIFY OK · 文件和入口校验通过");
    }
    static void Replace(string source,string target){
        var stage=target+".ftf-"+Guid.NewGuid().ToString("N");
        try{
            File.Copy(source,stage);
            if(File.Exists(target))File.Replace(stage,target,null);
            else File.Move(stage,target);
        }finally{if(File.Exists(stage))File.Delete(stage);}
    }
    static void Restore(){
        var map=ReadRecord();
        foreach(var f in files){
            if(!File.Exists(Live(f)))continue;
            var hash=Get(Live(f));
            Check(hash==map[f] || (originals.ContainsKey(f) && hash==originals[f]),"检测到第三方变更，已停止以免覆盖："+f);
        }
        foreach(var f in originals.Keys) Replace(Save(f),Live(f));
        foreach(var f in new[]{R})if(File.Exists(Live(f)))File.Delete(Live(f));
        Original();File.Delete(Record);
        Console.WriteLine("RESTORE OK · 已逐字节还原，保留原版备份");
    }
    static void Install(){
        Compatible();
        if(File.Exists(Record)){Verify();return;}
        Original();
        Directory.CreateDirectory(backup);
        Check((File.GetAttributes(backup)&FileAttributes.ReparsePoint)==0,"备份目录不能为链接。");
        foreach(var f in originals.Keys){
            if(!File.Exists(Save(f)))File.Copy(Live(f),Save(f));
            Check(Get(Save(f))==originals[f],"备份校验失败："+f);
        }
        string temp=Save("stage-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        var staged=files.ToDictionary(f=>f,f=>originals.ContainsKey(f)?Path.Combine(temp,f):Payload(f));
        try{
            foreach(var f in originals.Keys)Build(f,staged[f]);
            var sums=files.Select(f=>f+"\t"+Get(staged[f])).ToArray();
            Original();
            File.WriteAllLines(Path.Combine(temp,"manifest"),sums);
            File.Move(Path.Combine(temp,"manifest"),Record);
            try{
                foreach(var f in files) Replace(staged[f],Live(f));
                Verify();
            }catch{Restore();throw;}
        }finally{
            foreach(var f in originals.Keys)if(File.Exists(staged[f]))File.Delete(staged[f]);
            if(File.Exists(Path.Combine(temp,"manifest")))File.Delete(Path.Combine(temp,"manifest"));
            Directory.Delete(temp);
        }
    }
    [STAThread] static int Main(string[] a){
        Console.OutputEncoding=new UTF8Encoding(false);
        try{
            var op=a.Length==0?"install":a[0].ToLowerInvariant();
            string path=a.Length<2?Ask():a[1];if(path==null)return 2;
            Select(path);
            switch(op){
                case "install":Install();break;
                case "verify":Verify();break;
                case "restore":Restore();break;
                case "check":Compatible();Original();Console.WriteLine("BASELINE OK");break;
                default:throw new ArgumentException("install | verify | restore | check");
            }
            return 0;
        }catch(Exception e){Console.Error.WriteLine("ERROR: "+e.Message);return 1;}
    }
}
