using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
namespace Magius {
public sealed partial class Clues {
    static TMP_Dropdown FreshMenu(){
        Init(0,true,true);
        return LanguageMenu(Child(Child(null,"Canvas"),"main menu buttons panel"));
    }
    static void LeaveScene(int n){
        Init(n,true,true);
        current.LateUpdate();
    }
    // Model only the documented sequence, including SetValue's same-value early return.
    // No stand-in should change language merely because the caption changed.
    static bool Click(TMP_Dropdown menu,int slot){
        if(menu.value==slot)return false;
        menu.value=slot;
        menu.RefreshShownValue();
        menu.commits++;
        Pick(slot==0 ? "en" : locales[slot-1]);
        return true;
    }
    static void CheckReentry(){
        int n=0, bad=0;
        Action<string,bool> expect=(name,pass)=>{
            n++; if(!pass){bad++;Console.WriteLine("FAIL: "+name);}
        };
        Init(0,true);
        Pick("en");
        for(int i=1;i<=5;i++){
            foreach(int scene in new[]{1,3}){
                Pick("en");
                var first=FreshMenu();
                current.LateUpdate();
                expect("initial", first.value==0 && first.silent==0 && first.captionText.text=="简体中文");
                expect("user choice",Click(first,i));
                current.LateUpdate();
                expect("selected", first.value==i && !DisplayLanguage.Enabled && first.commits==1);
                LeaveScene(scene);
                var again=FreshMenu();
                expect("fresh defaults",again.value==0 && !DisplayLanguage.Enabled);
                current.LateUpdate();
                expect("re-entry highlights committed locale",again.value==i);
                expect("re-entry caption",again.captionText.text==again.options[i].text);
                expect("silent exactly once",again.silent==1 && again.commits==0 && !DisplayLanguage.Enabled);
                int refresh=again.refreshes;
                for(int k=0;k<4;k++)current.LateUpdate();
                expect("no polling",again.refreshes==refresh && again.commits==0);
                bool fired=Click(again,0);
                current.LateUpdate();
                expect("first click works",fired && again.commits==1);
                expect("back to Chinese",DisplayLanguage.Enabled && Chinese.Map("No Service")=="无服务" && again.captionText.text=="简体中文");
            }
            // An options panel move or another OnEnable does not make this a new menu.
            Pick("en");
            var same=FreshMenu();
            current.LateUpdate();
            Click(same,i);
            current.LateUpdate();
            same.value=0;
            same.RefreshShownValue();
            current.LateUpdate();
            expect("preview does not notify or snap",same.value==0 && same.silent==0 && same.commits==1 && !DisplayLanguage.Enabled);
            // A later foreign-to-foreign switch has no Chinese-boundary event.
            int next=i%5+1;
            Click(same,next);
            current.LateUpdate();
            LeaveScene(1);
            var late=FreshMenu();
            SceneManager.Active.isLoaded=false;
            current.LateUpdate();
            expect("not loaded",late.silent==0 && late.value==0);
            SceneManager.Active.isLoaded=true;
            current.LateUpdate();
            expect("latest foreign",late.value==next && late.silent==1 && late.commits==0);
            // A pending real selection takes priority over the last observed language.
            LeaveScene(1);
            var early=FreshMenu();
            early.value=i;early.RefreshShownValue();
            current.LateUpdate();
            expect("selection won",early.silent==0 && early.value==i);
            Pick(locales[i-1]);
            current.LateUpdate();
            expect("late commit",early.value==i && early.commits==0);
            LeaveScene(3);
            var open=FreshMenu();
            open.IsExpanded=true;
            current.LateUpdate();
            open.IsExpanded=false;
            current.LateUpdate();
            expect("open menu left alone",open.silent==0 && open.value==0);
            LeaveScene(3);
            var changed=FreshMenu();
            changed.options[4].text="Different game version";
            current.LateUpdate();
            expect("different options",changed.silent==0 && changed.value==0);
            LeaveScene(1);
            var hidden=FreshMenu();
            hidden.enabled=false;current.LateUpdate();
            expect("hidden menu",hidden.silent==0 && hidden.value==0);
            hidden.enabled=true;current.LateUpdate();
            expect("menu enabled",hidden.silent==1 && hidden.value==i);
            LeaveScene(4);
            Pick("en");
            var ending=FreshMenu();current.LateUpdate();
            expect("reset at ending",ending.silent==0 && ending.value==0 && DisplayLanguage.Enabled);
        }
        Pick("pt-BR");LeaveScene(3);
        var brazil=FreshMenu();current.LateUpdate();
        expect("mixed case",brazil.value==5 && brazil.commits==0);
        Pick("zz");LeaveScene(3);
        var unknown=FreshMenu();current.LateUpdate();
        expect("unrecognised locale",unknown.value==0 && unknown.silent==0 && !DisplayLanguage.Enabled);
        Pick("de");LeaveScene(3);
        var delayed=FreshMenu();
        Pick("en");current.LateUpdate();
        expect("reset before repaint",delayed.value==0 && delayed.silent==0 && DisplayLanguage.Enabled);
        Console.WriteLine("REENTRY\t"+n+"\t"+bad);
        fails+=bad;
    }
}
}
