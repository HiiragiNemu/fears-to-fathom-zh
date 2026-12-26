using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Magius {
public sealed partial class Clues {
    static void CarryingHints(){
        int n=0, bad=0;
        Action<string,string,string> check=(name,actual,expected)=>{
            n++;if(actual!=expected){bad++;Console.WriteLine("FAIL CARRY "+name+" "+actual+" != "+expected);}
        };
        const string source="[G] to Throw";
        const string single="[G] 扔出";
        const string both="[G] 两件一起扔出";
        foreach(int level in new[]{1,2,3}) {
            Init(level,true);
            Pick("en");
            var controls=Child(Child(Child(null,"UI"),"Subs"),"Controls Text TMP").AddComponent<TMP_Text>();
            var main=Child(Child(Child(null,"FirstPersonController"),"CameraHolder"),"Main Camera");
            var camera=main.AddComponent<Camera>();
            Camera.main=camera;
            var slot=Child(main,"itemHere");
            var a=Child(slot,"suitcase-1");
            a.tag="BootItem";
            var ca=a.AddComponent<BoxCollider>();ca.enabled=false;
            check("one",Chinese.Modern(controls,source),single);
            var b=Child(slot,"briefcase-12");
            b.tag="BootItem";
            var cb=b.AddComponent<BoxCollider>();cb.enabled=false;
            // The briefcase's nested mesh is also tagged BootItem. It is not
            // a third piece, nor a second piece when carried on its own.
            Child(b,"briefcase-12 (1)").tag="BootItem";
            a.transform.SetParent(null);
            check("nested briefcase only",Chinese.Modern(controls,source),single);
            a.transform.SetParent(slot.transform);
            string two=level<=2?both:single;
            check("two",Chinese.Modern(controls,source),two);
            check("already-localized-table-entry",Chinese.Modern(controls,single),two);
            check("reenable",Chinese.Modern(controls,two),two);
            check("empty",Chinese.Modern(controls,""),"");
            check("table-only",Chinese.Map(source),single);
            check("talk",Chinese.Modern(controls,"[LMB] to Talk"),"[鼠标左键] 交谈");
            check("get-up",Chinese.Modern(controls,"[SPACE] to Get Up"),"[SPACE] 起身");
            check("get-out",Chinese.Modern(controls,"[SPACE] to Get Out"),"按 [SPACE] 下车");
            check("unrelated",Chinese.Modern(Child(null,"Controls Text TMP").AddComponent<TMP_Text>(),source),single);
            check("other panel",Chinese.Modern(Child(Child(Child(null,"UI"),"Other"),"Controls Text TMP").AddComponent<TMP_Text>(),source),single);
            check("not a hint",Chinese.Modern(Child(controls.transform.parent.gameObject,"Other").AddComponent<TMP_Text>(),source),single);
            foreach(var code in locales){
                Pick(code);
                check("outside "+code,Chinese.Modern(controls,source),source);
                Pick("en");
                check("return "+code,Chinese.Modern(controls,source),two);
            }
            controls.gameObject.name="Controls Text TMP (1)";
            check("second control",Chinese.Modern(controls,source),level==1?both:single);
            controls.gameObject.name="Controls Text TMP";
            cb.enabled=true;
            check("loose item",Chinese.Modern(controls,source),single);
            cb.enabled=false;
            a.tag="StoreItem";
            check("unconfirmed",Chinese.Modern(controls,source),single);
            a.tag="BootItem";
            a.name="Item Bought";
            check("paid item",Chinese.Modern(controls,source),two);
            b.activeInHierarchy=false;
            check("inactive",Chinese.Modern(controls,source),single);
            b.activeInHierarchy=true;
            camera.enabled=false;
            check("inactive-camera",Chinese.Modern(controls,source),single);
            camera.enabled=true;
            camera.targetTexture=new Material();
            check("offscreen",Chinese.Modern(controls,source),single);
            camera.targetTexture=null;
            var owner=main.scene;
            main.scene=new Scene{handle=owner.handle+1,buildIndex=level};
            check("wrong scene",Chinese.Modern(controls,source),single);
            main.scene=owner;
            Camera.main=null;
            check("no camera",Chinese.Modern(controls,source),single);
            Camera.main=camera;
            slot.name="Different";
            check("renamed mount",Chinese.Modern(controls,source),single);
            slot.name="itemHere";
            if(ca.enabled || cb.enabled || b.transform.parent!=slot.transform ||
               a.transform.parent!=slot.transform || slot.transform.childCount!=2)
                throw new Exception("display changed the carried state");
            var extra=Child(slot,"third");
            check("other layout",Chinese.Modern(controls,source),single);
            extra.transform.SetParent(null);
            b.transform.SetParent(null);
            check("release",Chinese.Modern(controls,source),single);
            check("refresh stale",Chinese.Modern(controls,both),single);
        }
        Console.WriteLine("CARRY\t"+n+"\t"+bad);
        fails+=bad;
    }
}
}
