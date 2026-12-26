#if EP2
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Magius {
public static partial class Chinese {
    // These controls have no LocalizeStringEvent. The panels move instead
    // of re-enabling, so their previous text can survive a locale change.
    sealed class MenuString {
        internal readonly string Source, ChineseText;
        internal MenuString(string raw,string zh) {Source=raw;ChineseText=zh;}
    }
    static readonly Dictionary<Component,MenuString> menuLabels=new Dictionary<Component,MenuString>();
    static TMP_Dropdown languageMenu;
    static int menuScene=-1, menuRevision;
    static bool redrawing, pendingReturn;
    static readonly string[] optionNames={"English","German","Portuguese","Spanish","French","Portuguese (BR)"};
    static readonly string[] optionCodes={"en","de","pt","es","fr","pt-br"};
    static string MenuPath(Component label){
        var path=label.name;
        for(var tr=label.transform.parent;tr;tr=tr.parent)path=tr.name+"/"+path;
        return path;
    }
    static bool FixedLabel(string path){
        switch(path){
            case "Canvas/Options Panel/AA/text":
            case "Canvas/Options Panel/Quality Slider/Quality Text":
            case "Canvas/Options Panel/texture/text":
            case "Canvas/Options Panel/Windowed/Label":
            case "Canvas/Options Panel/Vsync/Label":
            case "Canvas/episodes panel/episodes":
            case "Canvas/episodes panel/NorwoodHitchike":
            case "Canvas/episodes panel/NorwoodHitchike/episodes (17)":
            case "Canvas/episodes panel/exit":
            case "Canvas/episodes panel/Ironbark Lookout":
            case "Canvas/episodes panel/Ironbark Lookout/episodes (18)":
            case "Canvas/main menu buttons panel/Localization by":
            case "Canvas/Loading Text":
            case "Canvas/epInfo Panel/itch dono text":
                return true;
        }
        return path.StartsWith("Canvas/Credits Panel/Scroll View/Viewport/Content/episodes",StringComparison.Ordinal);
    }
    internal static void ClearMenu(){
        menuLabels.Clear();
        languageMenu=null;
        pendingReturn=false;
        menuScene=-1;
    }
    static string MenuInput(Component label,string raw){
        if(redrawing || !label || !Application.isPlaying)return raw;
        var scene=label.gameObject.scene;
        if(scene.buildIndex!=0)return raw;
        try{
            if(menuScene!=scene.handle){
                ClearMenu();
                menuScene=scene.handle;
                menuRevision=DisplayLanguage.Revision;
            }
            var path=MenuPath(label);
            if(path=="Canvas/main menu buttons panel/Language/Label"){
                var menu=label.GetComponentInParent<TMP_Dropdown>();
                if(menu && menu!=languageMenu && menu.captionText==label &&
                   menu.options.Count==6 && menu.options[0].text=="English"){
                    languageMenu=menu;
                    pendingReturn=!DisplayLanguage.Enabled && menu.value==0;
                }
                return raw;
            }
            if(!FixedLabel(path))return raw;
            MenuString value;
            if(menuLabels.TryGetValue(label,out value)){
                // OnEnable receives the displayed text, including Latin-only
                // translations such as "4x MSAA". Never store it as the source.
                if(raw==value.ChineseText || raw==value.Source)return value.Source;
                menuLabels.Remove(label);
            }
            // Capture the most recent setting even while translation is off.
            string zh=Lookup(raw);
            if(zh!=raw)menuLabels.Add(label,new MenuString(raw,zh));
        }catch(Exception e){if(!failed)Debug.LogError("[FTF-ZH] menu input: "+e);failed=true;}
        return raw;
    }
    // A death may replace scene 0 with a fresh dropdown at zero even though
    // the locale survived the scene load. Selecting zero again would then do
    // nothing. Align only the new, untouched, closed control, once.
    static void AlignReturnedMenu(){
        if(!pendingReturn)return;
        var menu=languageMenu;
        if(!menu || menu.gameObject.scene.handle!=menuScene || DisplayLanguage.Enabled ||
           menu.value!=0 || menu.IsExpanded){
            pendingReturn=false;
            return;
        }
        if(!menu.isActiveAndEnabled)return;
        pendingReturn=false;
        if(menu.options.Count!=optionNames.Length || !menu.captionText ||
           MenuPath(menu.captionText)!="Canvas/main menu buttons panel/Language/Label")return;
        int slot=-1;
        for(int i=0;i<optionNames.Length;i++){
            if(menu.options[i]==null || menu.options[i].text!=optionNames[i])return;
            if(string.Equals(optionCodes[i],DisplayLanguage.Committed,StringComparison.OrdinalIgnoreCase))slot=i;
        }
        if(slot>0)menu.SetValueWithoutNotify(slot);
    }
    internal static void RefreshMenu(){
        if(menuScene==-1 || redrawing)return;
        var scene=SceneManager.GetActiveScene();
        if(scene.handle!=menuScene || scene.buildIndex!=0){ClearMenu();return;}
        int revision=DisplayLanguage.Revision;
        if(!scene.isLoaded || (revision==menuRevision && !pendingReturn))return;
        redrawing=true;
        try{
            AlignReturnedMenu();
            if(revision==menuRevision)return;
            menuRevision=revision;
            foreach(var pair in menuLabels){
                var item=pair.Key;
                if(!item || item.gameObject.scene.handle!=menuScene || !FixedLabel(MenuPath(item)))continue;
                Text plain=item as Text;
                TMP_Text rich=item as TMP_Text;
                if(!plain && !rich)continue;
                string now=plain?plain.text:rich.text;
                var row=pair.Value;
                if(now!=row.Source && now!=row.ChineseText)continue;
                string next=DisplayLanguage.Enabled?row.ChineseText:row.Source;
                if(now==next)continue;
                if(plain)plain.text=next;
                else rich.text=next;
            }
            // SetValue writes the caption *before* the language commit.
            // An ordinary switch needs a repaint, not another selection.
            if(languageMenu && languageMenu.gameObject.scene.handle==menuScene &&
               languageMenu.options.Count==6 && languageMenu.options[0].text=="English")
                languageMenu.RefreshShownValue();
        }catch(Exception e){if(!failed)Debug.LogError("[FTF-ZH] menu refresh: "+e);failed=true;}
        finally{redrawing=false;}
    }
}
}
#endif
