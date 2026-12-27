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
    static Dictionary<string,string> originals;
    static string[] files;
    static string Get(string path){using(var h=SHA256.Create())using(var f=File.OpenRead(path))return BitConverter.ToString(h.ComputeHash(f)).Replace("-","");}
    static void Check(bool ok,string error){if(!ok)throw new InvalidOperationException(error);}
    static string Live(string f){return Path.Combine(f==A?Path.GetDirectoryName(managed):managed,f);}
    static string Save(string f){return Path.Combine(backup,f);}
#if EP1
    static readonly int ep=1;
    const string Game="Fears To Fathom", OtherGame="Fears To Fathom - Norwood Hitchhike";
    const string Title="溯源之惧 · 第一集 独自在家  |  Home Alone";
#elif EP2
    static readonly int ep=2;
    const string Game="Fears To Fathom - Norwood Hitchhike", OtherGame="Fears To Fathom";
    const string Title="溯源之惧 · 第二集 诺伍德搭车惊魂  |  Norwood Hitchhike";
#else
#error Build the installer for one episode.
#endif
#if MANUAL
    const string DefaultOp="manual";
#elif UNINSTALL
    const string DefaultOp="restore";
#elif CHECKFILES
    const string DefaultOp="verify";
#else
    const string DefaultOp="install";
#endif
    static string Payload(string f){return Path.Combine(pkg,"ep"+ep,f);}
    static string Ask(string reason){
        using(var dialog=new FolderBrowserDialog()){
            dialog.Description=Title+"\n"+reason+"请选择含 "+Game+".exe 的游戏根目录。";
            dialog.ShowNewFolderButton=false;
            return dialog.ShowDialog()==DialogResult.OK?dialog.SelectedPath:null;
        }
    }
    static string[] Discover(string steam){
        if(steam!=null)return SteamLocator.FindIn(ep,new[]{steam});
        // Portable installation: extract next to the game or one directory below.
        var here=new DirectoryInfo(pkg);
        for(int i=0;i<2 && here!=null;i++,here=here.Parent){
            if(File.Exists(Path.Combine(here.FullName,Game+".exe")))return new[]{here.FullName};
            Check(!File.Exists(Path.Combine(here.FullName,OtherGame+".exe")),"补丁放在另一集的游戏目录。请使用对应分集的安装包。");
        }
        return SteamLocator.Find(ep);
    }
    static void Regular(string path){
        try{
            Check((File.GetAttributes(path)&FileAttributes.ReparsePoint)==0,"不处理链接或重定向路径："+path);
        }catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
    }
    static void Select(string path){
        path=path.Trim().Trim('"');
        Check(path.Length>=3 && path[1]==':' && (path[2]=='\\'||path[2]=='/'),"请选择本机游戏文件夹。");
        root=Path.GetFullPath(path);
        if(String.Equals(Path.GetFileName(root),Game+".exe",StringComparison.OrdinalIgnoreCase))root=Path.GetDirectoryName(root);
        Check(Directory.Exists(root),"找不到所选文件夹。");
        for(var dir=new DirectoryInfo(root);dir!=null;dir=dir.Parent)Regular(dir.FullName);
        Check(!File.Exists(Path.Combine(root,OtherGame+".exe")),"分集错误：此补丁只适用于 "+Title+"。");
        var exe=Path.Combine(root,Game+".exe");Regular(exe);
        managed=Path.Combine(root,Game+"_Data","Managed");
        backup=Path.Combine(root,"MagiusFTF-Backup");
        Regular(Path.GetDirectoryName(managed));Regular(managed);Regular(backup);Regular(Record);
        Check(File.Exists(exe) && Directory.Exists(managed),"目录错误。请选中含 "+Game+".exe 的文件夹，不要选择 _Data 或补丁目录。");
        Check(!Process.GetProcessesByName(Game).Any(),"请先退出对应游戏。");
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
        Regular(Live(G));Regular(Save("upgrade.sha256"));
        foreach(var f in files){Regular(Live(f));Regular(Save(f));}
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
        return ReadMap(Record);
    }
    static Dictionary<string,string> ReadMap(string path){
        Check(File.Exists(path),"未发现安装记录。");
        var map=File.ReadAllLines(path).Select(s=>s.Split('\t')).ToDictionary(x=>x[0],x=>x[1]);
        Check(map.Count==files.Length,"安装记录与分集不匹配。");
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
    // Check ALL destinations before touching the first one. A sharing
    // violation on the last DLL must not leave a partially installed game.
    static void Preflight(IEnumerable<string> paths){
        foreach(var file in paths){
            Regular(file);
            if(!File.Exists(file))continue;
            try{
                using(var access=new FileStream(file,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){}
            }catch(IOException){
                throw new IOException("文件被占用或无法写入："+Path.GetFileName(file)+"。请关闭游戏及占用该文件的程序后重试。");
            }
        }
    }
    static void Restore(){
        var map=ReadRecord();
        string journal=Save("upgrade.sha256");
        var pending=File.Exists(journal)?ReadMap(journal):null;
        foreach(var f in files){
            if(!File.Exists(Live(f)))continue;
            var hash=Get(Live(f));
            Check(hash==map[f] || (pending!=null && hash==pending[f]) || (originals.ContainsKey(f) && hash==originals[f]),"检测到第三方变更，已停止以免覆盖："+f);
        }
        var dirty=originals.Keys.Where(f=>!File.Exists(Live(f)) || Get(Live(f))!=originals[f]).ToList();
        Preflight(dirty.Select(Live).Concat(new[]{Live(R),Record,journal}));
        foreach(var f in dirty) Replace(Save(f),Live(f));
        foreach(var f in new[]{R})if(File.Exists(Live(f)))File.Delete(Live(f));
        Original();if(pending!=null)File.Delete(journal);File.Delete(Record);
        Console.WriteLine("RESTORE OK · 已逐字节还原，保留原版备份");
    }
    static void Backup(){
        Original();
        Directory.CreateDirectory(backup);Regular(backup);
        foreach(var f in originals.Keys){
            Regular(Save(f));
            if(!File.Exists(Save(f)))Replace(Live(f),Save(f));
            Check(Get(Save(f))==originals[f],"备份校验失败："+f);
        }
    }
    static void ValidateSet(Dictionary<string,string> expected){
        foreach(var f in files)Check(File.Exists(Live(f)) && Get(Live(f))==expected[f],"文件与上次安装记录不一致，已停止以免覆盖："+f);
    }
    static bool Upgradable(Dictionary<string,string> map){
        string id=map[R];
        if(ep==1)return id=="488A7796AD6A004C7FB7EEFA7F649F886819C05841DA271190B565C2B59640DB";
        return id=="5EBB299AD449216085503A4524CEC79D7E685FFABBFCEB2E13A1060D95E3E0C2" ||
               id=="AB35FB9A8E2672A77FD1DBE2C76AA066D2A5CF8310840DEC684B5761E9637FF1";
    }
    static void ValidatePackage(){
        Check(File.Exists(Payload(R)) && Get(Payload(R))==Bundle.Runtime,"汉化组件缺失、错集或已损坏。请完整解压对应分集的 ZIP。");
        if(ep==1)Check(File.Exists(Payload(F)) && Get(Payload(F))==Bundle.Font,"中文字体缺失或已损坏。请重新解压第一集。");
        Check(File.Exists(Path.Combine(pkg,"Mono.Cecil.dll")) && Get(Path.Combine(pkg,"Mono.Cecil.dll"))==Bundle.Cecil,"安装组件不完整，请先完整解压补丁。");
    }
    static string Overlay(string dir,string f){
        var data=Path.Combine(dir,Game+"_Data");
        return Path.Combine(f==A?data:Path.Combine(data,"Managed"),f);
    }
    static string Install(bool export){
        ValidatePackage();Compatible();
        Check(!File.Exists(Save("upgrade.sha256")),"上次升级未完成，请先运行「卸载汉化」恢复原版。");
        Dictionary<string,string> old=null;
        if(File.Exists(Record)){
            old=ReadRecord();
            Check(!export,"生成手动覆盖文件前，请先用「卸载汉化」还原本集。");
            ValidateSet(old);
            if(old[R]==Get(Payload(R))){Verify();return "第十一版已经安装，校验通过。";}
            Check(Upgradable(old),"该版本需要先用原补丁还原，再安装新版。");
        }
        Preflight(files.Select(Live).Concat(new[]{Record}));
        if(old==null)Backup();
        var temp=Save("stage-"+Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(temp);
        var staged=files.ToDictionary(f=>f,f=>Path.Combine(temp,f));
        string manifest=Path.Combine(temp,"manifest");
        try{
            File.Copy(Payload(R),staged[R]);
            foreach(var f in originals.Keys)Build(f,staged[f]);
            var sums=files.ToDictionary(f=>f,f=>Get(staged[f]));
            Check(sums[R]==Bundle.Runtime,"汉化组件校验失败。");
            File.WriteAllLines(manifest,files.Select(f=>f+"\t"+sums[f]).ToArray());
            if(old==null)Original();else ValidateSet(old);
            Check(!Process.GetProcessesByName(Game).Any(),"请先退出游戏。");
            if(export){
                string overlay=Save("手动覆盖-EP"+ep+"-"+Guid.NewGuid().ToString("N").Substring(0,8));
                Check(!Directory.Exists(overlay),"覆盖目录已存在。");
                Directory.CreateDirectory(Path.GetDirectoryName(Overlay(overlay,R)));
                foreach(var f in files){
                    string output=Overlay(overlay,f);
                    File.Copy(staged[f],output);
                    Check(Get(output)==sums[f],"生成文件失败："+f);
                }
                Original();
                File.Move(manifest,Record);
                exported=overlay; Console.WriteLine("OVERLAY="+overlay);
                return "已生成本机专用的覆盖文件，尚未安装。\n\n打开以下文件夹，把里面的 "+Game+"_Data 文件夹复制到游戏根目录，选择合并并替换同名文件，然后运行「校验安装」。\n\n"+overlay+"\n\n仅供本机使用，切勿分享这些游戏文件。";
            }
            // Stage and verify everything before replacing any installed file.
            // Keep the exact old installation until the final Verify succeeds.
            if(old!=null){
                foreach(var f in files)File.Copy(Live(f),Path.Combine(temp,"old-"+f));
                File.Copy(Record,manifest+".old");
                ValidateSet(old);
            }
            string journal=Save("upgrade.sha256");
            Check(!File.Exists(journal),"上次升级未完成，请先运行「卸载汉化」恢复原版。");
            Preflight(files.Select(Live).Concat(new[]{Record}));
            if(old!=null)File.Copy(manifest,journal);
            else File.Move(manifest,Record);
            try{
                foreach(var f in files)Replace(staged[f],Live(f));
                if(old!=null)Replace(manifest,Record);
                Verify();
                if(old!=null)File.Delete(journal);
            }catch{
                if(old==null)Restore();
                else{
                    foreach(var f in files){
                        var hash=Get(Live(f));
                        Check(hash==old[f] || hash==sums[f],"出现其他变更，请保留备份。");
                    }
                    foreach(var f in files)if(Get(Live(f))!=old[f])Replace(Path.Combine(temp,"old-"+f),Live(f));
                    Replace(manifest+".old",Record);ValidateSet(old);File.Delete(journal);
                }
                throw;
            }
            return old==null?"安装并校验成功。":"已从旧版升级，校验通过。";
        }finally{
            foreach(var f in files){
                File.Delete(staged[f]);File.Delete(Path.Combine(temp,"old-"+f));
            }
            File.Delete(manifest);File.Delete(manifest+".old");Directory.Delete(temp);
        }
    }
    static string title=Title+" · 第十一版";
    static string exported;
    static int Run(string[] args,bool gui){
        string op=DefaultOp, path=null,steam=null;
        if(args.Length==1 && Path.IsPathRooted(args[0]))path=args[0];
        else if(args.Length==2 && args[0]=="--root")path=args[1];
        else if(args.Length==2 && args[0]=="--library")steam=args[1];
        else if(args.Length>0){
            op=args[0].ToLowerInvariant();
            if(args.Length==2)path=args[1];
            else Check(args.Length==1 && op=="locate","请直接双击，或把游戏目录拖到程序上。");
        }
        if(path==null){
            string[] found=op=="manual"?new string[0]:Discover(steam);
            if(op=="locate"){
                foreach(string folder in found)Console.WriteLine(folder);
                return found.Length==1?0:2;
            }
            if(found.Length==1)path=found[0];
            else if(gui)path=Ask(op=="manual"?"":(found.Length==0?"未自动找到游戏。":"发现多个副本。"));
            if(path==null)return 2;
        }
        Select(path);
        if(op=="manual"){
            op="install";
            if(gui){
                var answer=MessageBox.Show("安装位置："+root+"\n\n是：直接备份、覆盖并校验（推荐）。\n否：只生成覆盖文件，由你复制到游戏目录。\n取消：不修改游戏。",title,MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
                if(answer==DialogResult.Cancel)return 2;
                if(answer==DialogResult.No)op="export";
            }
        }
        string message;
        using(var locker=new System.Threading.Mutex(false,@"Local\MagiusFTF-Installer-EP"+ep)){
            bool owns;
            try{owns=locker.WaitOne(0);}catch(System.Threading.AbandonedMutexException){owns=true;}
            Check(owns,"本集已有安装程序在运行，请稍后再试。");
            try{
                switch(op){
                    case "install":message=Install(false)+"\n\n请从 Steam 启动游戏。"+(ep==2?"若未显示中文，选择主菜单语言栏第一项「简体中文」。":"");break;
                    case "export":message=Install(true);break;
                    case "verify":ValidatePackage();Verify();message="校验通过。";break;
                    case "restore":Restore();message="汉化已卸载，已还原游戏原文件。";break;
                    case "check":Compatible();Original();Console.WriteLine("BASELINE OK");message="原版文件校验通过。";break;
                    default:throw new ArgumentException("install | verify | restore | export | check | locate");
                }
            }finally{locker.ReleaseMutex();}
        }
        if(gui){
            MessageBox.Show(message+"\n\n游戏目录："+root,title,MessageBoxButtons.OK,MessageBoxIcon.Information);
            if(op=="export" && exported!=null){
                try{Process.Start(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"explorer.exe"),"\""+exported+"\"");}
                catch(System.ComponentModel.Win32Exception){/* The success dialog also gives the folder. */}
            }
        }
        return 0;
    }
    [STAThread] static int Main(string[] args){
        bool gui=args.Length==0 || (args.Length==1 && Path.IsPathRooted(args[0]));
        try{
            if(gui)Application.EnableVisualStyles();
            else {
                Console.SetOut(new StreamWriter(Console.OpenStandardOutput(),new UTF8Encoding(false)){AutoFlush=true});
                Console.SetError(new StreamWriter(Console.OpenStandardError(),new UTF8Encoding(false)){AutoFlush=true});
            }
            return Run(args,gui);
        }catch(Exception e){
            var reason=e is UnauthorizedAccessException?"当前用户没有写入权限。请检查游戏目录权限，或在确认补丁来源后以管理员身份运行。":e.Message;
            if(gui)MessageBox.Show(reason+"\n\n请保留 MagiusFTF-Backup。找不到目录时请运行「手动安装」。",title,MessageBoxButtons.OK,MessageBoxIcon.Warning);
            else Console.Error.WriteLine("ERROR: "+reason);
            return 1;
        }
    }
}
