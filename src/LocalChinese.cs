#if EP2
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace Magius {
// No Unity calls here: the first lookup may happen while a scene is loading.
// Look only in the current, supported install, never the working directory.
internal static class LocalChinese {
    const string FileName="localization-string-tables-chinese(simplified)(zh-hans)_assets_all.bundle";
    const string Fingerprint="DBC5C4F225BFB2623033C5C5B539119D285639B9D10E0F4E19E0259C395443F5";
    const int Size=14110;
    static int Length(byte[] src,ref int i,int count) {
        if(count==15){
            int part;
            do {
                if(i>=src.Length)throw new InvalidDataException();
                part=src[i++]; count+=part;
            } while(part==255);
        }
        return count;
    }
    // Steam 11738415: one verified UnityFS block, starting at byte 129.
    // Decode only after matching the complete file, into a fixed-size buffer.
    static byte[] Unpack(byte[] src) {
        var dst=new byte[27208];
        int i=129,n=0;
        while(i<src.Length){
            int token=src[i++];
            int count=Length(src,ref i,token>>4);
            if(count>src.Length-i || count>dst.Length-n)throw new InvalidDataException();
            Buffer.BlockCopy(src,i,dst,n,count);
            n+=count;i+=count;
            if(i==src.Length)break;
            if(src.Length-i<2)throw new InvalidDataException();
            int back=src[i]|(src[i+1]<<8);i+=2;
            count=4+Length(src,ref i,token&15);
            if(back<=0 || back>n || count>dst.Length-n)throw new InvalidDataException();
            while(count-- > 0){dst[n]=dst[n-back];n++;}
        }
        if(n!=dst.Length)throw new InvalidDataException();
        return dst;
    }
    // The index holds no game strings. Each entry also pins its English key
    // and the exact post-edit value. The bundled dictionary is a complete fallback.
    internal static int Apply(Dictionary<string,string> words) {
        try{
            var asm=typeof(LocalChinese).Assembly;
            string location=asm.Location;
            if(string.IsNullOrEmpty(location) || !Path.IsPathRooted(location))return 0;
            var managed=new FileInfo(location).Directory;
            if(managed==null || managed.Name!="Managed" || managed.Parent==null ||
               !managed.Parent.Name.EndsWith("_Data",StringComparison.OrdinalIgnoreCase))return 0;
            string path=Path.Combine(managed.Parent.FullName,"StreamingAssets","aa","StandaloneWindows64",FileName);
            if(!File.Exists(path))return 0;
            byte[] src;
            using(var f=new BinaryReader(File.OpenRead(path))){
                if(f.BaseStream.Length!=Size)return 0;
                src=f.ReadBytes(Size);
            }
            if(src.Length!=Size)return 0;
            using(var hash=SHA256.Create()){
                if(BitConverter.ToString(hash.ComputeHash(src)).Replace("-","")!=Fingerprint)return 0;
                var block=Unpack(src);
                var pending=new Dictionary<string,string>(StringComparer.Ordinal);
                var utf8=new UTF8Encoding(false,true);
                using(var resource=asm.GetManifestResourceStream("local.tsv"))
                using(var r=new StreamReader(resource,utf8)){
                    string row;
                    while((row=r.ReadLine())!=null){
                        var col=row.Split('\t');
                        if(col.Length!=4 || !words.ContainsKey(col[0]))return 0;
                        int p;
                        if(!int.TryParse(col[1],out p) || p<0 || p>block.Length-4)return 0;
                        int length=BitConverter.ToInt32(block,p);
                        if(length<1 || length>block.Length-p-4)return 0;
                        var text=utf8.GetString(block,p+4,length);
                        switch(col[2]){
                            case "=":break;
                            case ".":text+="。";break;
                            case "!":text=text.TrimEnd('。')+"！";break;
                            case "tail":text+="……";break;
                            case "q":
                                int comma=text.IndexOf('，');
                                if(comma<0)return 0;
                                text=text.Remove(comma,1).Insert(comma,"？");
                                break;
                            case "br":
                                int at=text.LastIndexOf('，');
                                if(at<0)return 0;
                                text=text.Insert(at+1,"\n");
                                break;
                            case "end":text=text.TrimEnd('，')+"。";break;
                            default:return 0;
                        }
                        if(BitConverter.ToString(hash.ComputeHash(utf8.GetBytes(text))).Replace("-","")!=col[3])return 0;
                        pending.Add(col[0],text);
                    }
                }
                foreach(var kv in pending)words[kv.Key]=kv.Value;
                return pending.Count;
            }
        }catch(IOException){return 0;}
         catch(UnauthorizedAccessException){return 0;}
         catch(ArgumentException){return 0;}
         catch(NotSupportedException){return 0;}
         catch(InvalidDataException){return 0;}
         catch(System.Security.SecurityException){return 0;}
         catch(CryptographicException){return 0;}
    }
}
}
#endif
