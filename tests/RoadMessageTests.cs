using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
namespace Magius {
public sealed partial class Clues {
    static void RoadMessageTests() {
        int total=0, errors=0;
        Action<string,bool> check=(key,pass)=>{
            total++;
            if(!pass){ errors++;Console.WriteLine("FAIL ROAD-MESSAGE "+key); }
        };
        foreach(int height in new[]{600,450,343,300,259,225}){
            Init(1,true);
            Pick("en");
            var holder=(RectTransform)tmp.transform.parent;
            holder.rect=new Rect{width=800,height=height};
            var esc=Child(holder.gameObject,"Esc info").AddComponent<Text>();
            var ctrl=Child(holder.gameObject,"Controls Text TMP").AddComponent<TMP_Text>();
            var drive=Child(holder.gameObject,"Controls Text TMP (1)").AddComponent<TMP_Text>();
            var e=esc.rectTransform;
            var c=ctrl.rectTransform;
            var pos=new Vector2(0,83.8500061f);
            foreach(var box in new[]{e,c,drive.rectTransform}){
                box.anchoredPosition=pos;
                box.anchorMin=box.anchorMax=new Vector2(.5f,0);
                box.rect=new Rect{width=box==e?251.55f:230.84f,height=43.87f};
            }
            const string exit="按 [SPACE] 下车", sms="[ESC] 查看短信";
            esc.text=Chinese.Legacy(esc,"[ESC] to read messages");
            ctrl.text=Chinese.Modern(ctrl,"[SPACE] to Get Out");
            drive.text=Chinese.Modern(drive,"[WASD] to Drive");
            drive.enabled=false;
            esc.gameObject.activeInHierarchy=false;
            current.Update();
            current.LateUpdate();
            int reads=SceneManager.Active.reads;
            check("pre-trigger",e.anchoredPosition==pos && c.anchoredPosition==pos);
            ctrl.text="";
            esc.gameObject.activeInHierarchy=true;
            current.LateUpdate();
            check("sms only",e.anchoredPosition==pos && esc.text==sms);
            ctrl.text=Chinese.Modern(ctrl,"[SPACE] to Get Out");
            current.LateUpdate();
            float top=pos.y+43.87f+4;
            if(Math.Abs(top-height*.5f)<29.935f)top=height*.5f+29.935f;
            var raised=new Vector2(pos.x,top);
            var actual=e.anchoredPosition;
            check("separate",actual.y-e.rect.height*.5f>=pos.y+c.rect.height*.5f+3.9f && actual.x==pos.x);
            check("bounds",actual.y+e.rect.height*.5f<=height && Math.Abs(actual.y-height*.5f)>=e.rect.height*.5f+7.9f);
            check("content",esc.text==sms && ctrl.text==exit && c.anchoredPosition==pos &&
                drive.rectTransform.anchoredPosition==pos && !drive.enabled && ctrl.enabled && esc.enabled);
            for(int i=0;i<180;i++)current.LateUpdate();
            check("stable",e.anchoredPosition==raised && SceneManager.Active.reads==reads);
            ctrl.text="";
            current.LateUpdate();
            check("exit clears",e.anchoredPosition==pos);
            ctrl.text=exit;
            current.LateUpdate();
            check("repeated",e.anchoredPosition==raised);
            esc.gameObject.activeInHierarchy=false;
            current.LateUpdate();
            check("sms clears",e.anchoredPosition==pos);
            esc.gameObject.activeInHierarchy=true;
            current.LateUpdate();
            ctrl.enabled=false;
            current.LateUpdate();
            check("disabled",e.anchoredPosition==pos);
            ctrl.enabled=true;
            ctrl.text="[G] 扔出";
            current.LateUpdate();
            check("unrelated",e.anchoredPosition==pos);
            ctrl.text=exit;
            esc.text="其他内容";
            current.LateUpdate();
            check("replaced",e.anchoredPosition==pos);
            esc.text=sms;
            foreach(var code in locales){
                Pick(code);
                current.LateUpdate();
                check("away "+code,e.anchoredPosition==pos);
                Pick("en");current.LateUpdate();
                check("back "+code,e.anchoredPosition==raised && esc.text==sms);
            }
            esc.enabled=false;
            current.LateUpdate();
            check("disable visible sms",e.anchoredPosition==pos);
            esc.enabled=true;
            ctrl.gameObject.activeInHierarchy=false;
            current.LateUpdate();
            check("hidden exit",e.anchoredPosition==pos);
            ctrl.gameObject.activeInHierarchy=true;
            current.LateUpdate();
            var custom=new Vector2(-15,125);
            e.anchoredPosition=custom;
            current.LateUpdate();
            esc.enabled=false;
            current.LateUpdate();
            check("external position",e.anchoredPosition==custom);
            esc.enabled=true;
            e.anchoredPosition=pos;
            c.anchorMin=new Vector2(.5f,.5f);
            current.LateUpdate();
            check("different anchors",e.anchoredPosition==pos);
            c.anchorMin=e.anchorMin;
            holder.rect=new Rect{width=800,height=125};
            current.LateUpdate();
            check("no space",e.anchoredPosition==pos);
            holder.rect=new Rect{width=800,height=height};
            current.LateUpdate();
            check("resize",e.anchoredPosition==raised);
            Init(2,true,true);
            current.LateUpdate();
            check("scene change",e.anchoredPosition==pos && c.anchoredPosition==pos);
        }
        // Reconstruct the projected overlap window at the game's default
        // 20 ms step. This drives text states only, not the original game.
        Init(1,true);
        Pick("en");
        var road=(RectTransform)tmp.transform.parent;
        road.rect=new Rect{width=800,height=450};
        var smsBox=Child(road.gameObject,"Esc info").AddComponent<Text>();
        var action=Child(road.gameObject,"Controls Text TMP").AddComponent<TMP_Text>();
        foreach(var r in new[]{smsBox.rectTransform,action.rectTransform}){
            r.anchorMin=r.anchorMax=new Vector2(.5f,0);
            r.anchoredPosition=new Vector2(0,83.85f);
            r.rect=new Rect{width=230.84f,height=43.87f};
        }
        current.Update();
        smsBox.text=Chinese.Legacy(smsBox,"[ESC] to read messages");
        var exitText=Chinese.Modern(action,"[SPACE] to Get Out");
        int crossed=0,overlap=0,solo=0,movedSolo=0;
        for(int ms=13000;ms<=20000;ms+=20){
            action.text=ms>=14420?exitText:"";
            smsBox.gameObject.activeInHierarchy=ms>=14040 && ms<18840;
            current.LateUpdate();
            float delta=smsBox.rectTransform.anchoredPosition.y-action.rectTransform.anchoredPosition.y;
            if(smsBox.isActiveAndEnabled && action.text==exitText){
                crossed++;
                if(delta<43.87f)overlap++;
            }else{
                solo++;
                if(delta!=0)movedSolo++;
            }
        }
        Console.WriteLine("ROAD-TIMELINE\t"+crossed+"\t"+overlap+"\t"+solo+"\t"+movedSolo);
        check("active interval",crossed==221 && overlap==0);
        check("all other frames",solo==130 && movedSolo==0);
        smsBox.gameObject.activeInHierarchy=true;
        current.LateUpdate();
        current.OnDestroy();
        check("destroy restores",smsBox.rectTransform.anchoredPosition==action.rectTransform.anchoredPosition);
        Console.WriteLine("ROAD-MESSAGE\t"+total+"\t"+errors);
        fails+=errors;
    }
}
}
