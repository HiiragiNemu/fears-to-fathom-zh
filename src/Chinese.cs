using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.TextCore.LowLevel;

namespace Magius {
public static partial class Chinese {
    static readonly Dictionary<string,string> data = new Dictionary<string,string>(StringComparer.Ordinal);
    static readonly Dictionary<string,string> cache = new Dictionary<string,string>(StringComparer.Ordinal);

    static Font face;
    static TMP_FontAsset fallback;
    static bool creating;
    static bool failed;
#if EP2
    internal static readonly int LocalEntries;
#endif
    static Chinese() {
        try {
            using(var stream=typeof(Chinese).Assembly.GetManifestResourceStream("zh.tsv"))
            using(var reader=new StreamReader(stream,Encoding.UTF8)){
                string line;
                while((line=reader.ReadLine())!=null) {
                    int tab=line.IndexOf('\t');
                    if(tab==64)data.Add(line.Substring(0,tab),line.Substring(tab+1).Replace("\\r","\r").Replace("\\n","\n"));
                }
            }
#if EP2
            LocalEntries=LocalChinese.Apply(data);
#endif
        } catch(Exception e) { Debug.LogError("[FTF-ZH] dictionary: "+e); }
    }
    static string Lookup(string s) {
        if(string.IsNullOrEmpty(s))return s;
        string v;
        lock(cache){
            if(cache.TryGetValue(s,out v))return v;
            using(var h=new SHA256Managed()){
                var k=BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(s))).Replace("-","").ToLowerInvariant();
                if(!data.TryGetValue(k,out v))v=s;
            }
            if(cache.Count<4096)cache[s]=v;
            return v;
        }
    }
    static bool Han(string s) {
        if(s!=null)foreach(char c in s)if(c>='\u3000' && c<='\u9fff' || c>='\uff01' && c<='\uff60')return true;
        return false;
    }
#if EP2
    // A skip at either of the last two glyphs is left pending by the original
    // typewriter. Do not spend that previous click on a new Chinese NPC line.
    public static bool CarrySkip(bool pending, bool revealing, string line) {
        if(!DisplayLanguage.Enabled || !pending || revealing || string.IsNullOrEmpty(line))return pending;
        const string prefix="<font=dogicapixelbold SDF><mark=#00000090>", suffix="</mark>";
        if(!line.StartsWith(prefix,StringComparison.Ordinal) || !line.EndsWith(suffix,StringComparison.Ordinal))return pending;
        string body=line.Substring(prefix.Length,line.Length-prefix.Length-suffix.Length);
        return !(Han(body) && data.ContainsValue(body));
    }
#endif
    public static string Map(string s) {
#if EP2
        if(!DisplayLanguage.Enabled)return s;
#endif
        if(string.IsNullOrEmpty(s))return s;
        string v=Lookup(s);
        if(v!=s || Han(s))return v;
        string core=s.Trim();
        if(core.Length==0)return s;
        if(core.Length!=s.Length && (v=Lookup(core))!=core)return s.Replace(core,v);
        // Keep the original display markup around dynamic items and speaker labels.
        if(core[0]=='<' && core.IndexOf('>')>0){
            int start=0,end=core.Length;
            while(start<end && core[start]=='<'){
                int p=core.IndexOf('>',start);if(p<0)break;start=p+1;
            }
            while(end>start && core[end-1]=='>'){
                int p=core.LastIndexOf('<',end-1);if(p<start)break;end=p;
            }
            if(end>start){
                string part=core.Substring(start,end-start);
                v=Lookup(part);
                if(v!=part)return s.Substring(0,s.IndexOf(core,StringComparison.Ordinal)+start)+v+s.Substring(s.IndexOf(core,StringComparison.Ordinal)+end);
            }
        }
        return s;
    }
    internal static Font Face() {
        if(!face) {
#if EP2
            face=Resources.Load<Font>("Fonts & Materials/Chinese/NotoSansSC-Regular");
#else
            var packed=Resources.Load<TMP_FontAsset>("Fonts & Materials/LiberationSans SDF - Fallback");
            if(packed)face=packed.sourceFontFile;
#endif
            if(!face || !face.HasCharacter('家'))
                face=Font.CreateDynamicFontFromOSFont(new string[]{"Microsoft YaHei","SimHei","SimSun"},32);

            Debug.Log("[FTF-ZH] uGUI font="+face.name+" glyph="+face.HasCharacter('家')+" entries="+data.Count);
        }
        return face;
    }
    static void FitBubble(Text t,string text){
        RectTransform bubble=t.rectTransform.parent as RectTransform;
        if(!bubble || bubble.name!="Chat" || bubble.anchorMin.x!=bubble.anchorMax.x)return;
        if(!bubble.parent || (bubble.anchorMin.x!=0f && bubble.anchorMin.x!=1f))return;
        if(t.rectTransform.anchorMin.x!=0f || t.rectTransform.anchorMax.x!=1f)return;
        var settings=t.GetGenerationSettings(Vector2.zero);
        settings.resizeTextForBestFit=false;
        var width=t.cachedTextGeneratorForLayout.GetPreferredWidth(text.TrimEnd(),settings)/Math.Max(0.1f,t.pixelsPerUnit);
        float pad=Math.Max(0,-t.rectTransform.sizeDelta.x);
        float w=Mathf.Clamp(Mathf.Ceil(width)+pad+5,48f,Math.Max(70f,((RectTransform)bubble.parent).rect.width*.9f));
#if EP2
        // Keep a wider existing bubble. Never move a right-aligned reply.
        if(text=="Discord" && (bubble.anchorMin.x!=0f || w<=bubble.sizeDelta.x))return;
#endif
        var pos=bubble.anchoredPosition;
        pos.x+=(bubble.pivot.x-bubble.anchorMin.x)*(w-bubble.sizeDelta.x);
        bubble.sizeDelta=new Vector2(w,bubble.sizeDelta.y);
        bubble.anchoredPosition=pos;
    }
    static void FitTitleMenu(Text t) {
        // Both games place the contact line at the base of a 16:9 title canvas.
        // On wide monitors the original width-only scaler pushes it off screen.
        if(!t || t.name!="Text (1)" || t.gameObject.scene.buildIndex!=0)return;
        var panel=t.transform.parent;
        if(!panel || (panel.name!="f2f intro panel" && panel.name!="epInfo Panel"))return;
        FitWidthCanvas(t,"Canvas");
    }
    static void FitWidthCanvas(Component t,string canvasName){
        var scale=t.GetComponentInParent<CanvasScaler>();
        if(!scale || scale.name!=canvasName || scale.uiScaleMode!=CanvasScaler.ScaleMode.ScaleWithScreenSize ||
            scale.screenMatchMode!=CanvasScaler.ScreenMatchMode.MatchWidthOrHeight ||
            scale.referenceResolution!=new Vector2(800,600) || scale.matchWidthOrHeight!=0f)return;
        scale.referenceResolution=new Vector2(800,450);
        scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
    }
    public static string Legacy(Text t,string s) {
#if EP2
        s=MenuInput(t,s);
#endif
        string v=Map(s);
#if EP2
        if(t && Application.isPlaying)Clues.Attach();
        if(!DisplayLanguage.Enabled)return s;
        // Aydan’s incoming message has 46.93 units for a 47-unit word in
        // the two motel scenes. Keep the platform name and existing face.
        if(t && v=="Discord" && (t.gameObject.scene.buildIndex==2 || t.gameObject.scene.buildIndex==3)){
            try{FitBubble(t,v);}
            catch(Exception e){if(!failed)Debug.LogError("[FTF-ZH] chat: "+e);failed=true;}
        }
#endif
        if(Han(v) && t){
            try {
                FitTitleMenu(t);
                Font f=Face();
                if(t.font!=f)t.font=f;
                FitBubble(t,v);
                if(!t.resizeTextForBestFit && t.fontSize>=12 && t.verticalOverflow==VerticalWrapMode.Truncate) {
                    t.resizeTextMaxSize=t.fontSize;
                    t.resizeTextMinSize=Math.Max(10,t.fontSize*3/4);
                    t.resizeTextForBestFit=true;
                }
            }catch(Exception e){if(!failed)Debug.LogError("[FTF-ZH] UI: "+e);failed=true;}
        }
        return v;
    }
    static void AddFallback() {
        if(creating)return;
        creating=true;
        try {
            if(!fallback){
                var font=Face();
                if(!font)return;
                fallback=TMP_FontAsset.CreateFontAsset(font,52,6,GlyphRenderMode.SDFAA,2048,2048,AtlasPopulationMode.Dynamic
#if EP2
                ,true
#endif
                );
                if(!fallback)throw new Exception("TMP font not created");
                fallback.name="MagiusSC SDF";
                fallback.hideFlags=HideFlags.HideAndDontSave;
                fallback.material.hideFlags=HideFlags.HideAndDontSave;
                fallback.atlasTexture.hideFlags=HideFlags.HideAndDontSave;
                Debug.Log("[FTF-ZH] TMP font="+fallback.name+" (dynamic)");
            }
            var list=TMP_Settings.fallbackFontAssets;
            if(list!=null && !list.Contains(fallback))list.Insert(0,fallback);
        }finally{creating=false;}
    }
    static void PrependFallback(TMP_FontAsset source){
        if(!source || !fallback || source==fallback)return;
        var local=source.fallbackFontAssetTable;
        if(local==null)source.fallbackFontAssetTable=local=new List<TMP_FontAsset>();
        if(!local.Contains(fallback))local.Insert(0,fallback);
    }
#if EP2
    static int Vendor(TMP_Text t) {
        var panel=t.transform.parent;
        if(!panel || panel.name!="RIGHT PANEL")return 0;
        var canvas=panel.parent;
        if(!canvas || canvas.name!="Vending Canvas [LOGIC]" || !canvas.parent)return 0;
        var machine=canvas.parent.name;
        return machine=="Vending Machine Coffee UI"?2:machine=="Vending Machine UI"?1:0;
    }
    static string VendorStatus(TMP_Text t,string v){
        const string prefix="<font=Electronic Highway Sign SDF><mark=#00000090>", end="</mark>";
        if(t.name!="PRICE" || !v.StartsWith(prefix,StringComparison.Ordinal))return v;
        int kind=Vendor(t);
        if(kind==0)return v;
        if(v==prefix+"处理中……"+end)
            return prefix+(kind==2?"正在制作……":"正在出货……")+end;
        if(kind==2 && v==prefix+"请取走商品"+end)return prefix+"请取饮品"+end;
        return v;
    }
    // Only the dedicated dialogue overlay. Wide VHS colour tails obscure
    // adjacent Chinese strokes; preserve the effect, the world and other UI.
    static Camera tunedDialogue;
    static void FitDialogueSignal(TMP_Text t){
        if(t.name!="NPC Dialogue Head" && t.name!="Dialogue 1" &&
           t.name!="Dialogue 2" && t.name!="Dialogue 3")return;
        var canvas=t.canvas;
        if(!canvas)return;
        var cam=canvas.rootCanvas.worldCamera;
        if(!cam || cam==tunedDialogue || cam.name!="DialogueCam" ||
           cam.cullingMask!=(1<<5) || t.gameObject.layer!=5)return;
        var panel=cam.transform.parent;
        if(!panel || panel.name!="DialogueUI" || !panel.parent || panel.parent.name!="UI" ||
           !t.transform.IsChildOf(panel))return;
        // The game loads this assembly from its own scripts. Inspect only the
        // optional effect's public controls, without creating a circular reference.
        var effect=cam.GetComponent("postVHSPro") as Behaviour;
        if(!effect || !effect.enabled)return;
        var type=effect.GetType();
        var bleed=type.GetField("bleedAmount");
        var jitter=type.GetField("jitterHAmount");
        if(bleed==null || jitter==null || bleed.FieldType!=typeof(float) || jitter.FieldType!=typeof(float)
           || bleed.IsInitOnly || jitter.IsInitOnly || bleed.IsStatic || jitter.IsStatic)return;
        // Respect non-stock settings. The component is local to this scene.
        if((float)bleed.GetValue(effect)!=2f || (float)jitter.GetValue(effect)!=.5f)return;
        bleed.SetValue(effect,.5f);
        jitter.SetValue(effect,.125f);
        tunedDialogue=cam;
    }

    static void FitCredits(TMP_Text t){
        var group=t.transform.parent;
        if(!group || (group.name!="music on radio" && group.name!="top donations by" &&
            group.name!="special thanks" && group.name!="a game by rayll"))return;
        if(!group.parent || group.parent.name!="Canvas")return;
        var sc=group.parent.GetComponent<CanvasScaler>();
        if(!sc)return;
        // The original physical size scaler can quadruple text on high DPI systems.
        if(sc.uiScaleMode==CanvasScaler.ScaleMode.ConstantPhysicalSize){
            sc.referenceResolution=new Vector2(960f,540f);
            sc.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            sc.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        }
        // Every credit card appears on its own. Preserve all names, lines and timing.
        var box=t.rectTransform;
        if(sc.uiScaleMode==CanvasScaler.ScaleMode.ScaleWithScreenSize &&
           sc.referenceResolution==new Vector2(960f,540f) && box.anchorMin==box.anchorMax &&
           box.anchorMin==new Vector2(.5f,.5f) && box.pivot==new Vector2(.5f,.5f)){
            box.sizeDelta=new Vector2(840f,460f);
        }
    }
#endif
#if EP2
    // The stock G action throws all carried objects together. The item counter
    // is incremented AFTER the label write, so inspect only the two objects
    // already attached to this player's hands, not the counter or the keyboard.
    static string ThrowCaption(TMP_Text label, string value, int level) {
        const string single="[G] 扔出", both="[G] 两件一起扔出";
        if(value!=single && value!=both)return value;
        if(level!=1 && level!=2 && level!=3)return value;
        if(label.name!="Controls Text TMP" && !(level==1 && label.name=="Controls Text TMP (1)"))return value;
        var subs=label.transform.parent;
        if(!subs || subs.name!="Subs" || !subs.parent || subs.parent.name!="UI" || subs.parent.parent)return value;
        if(level==3)return single;
        var cam=Camera.main;
        if(!cam || !cam.isActiveAndEnabled || cam.targetTexture ||
           cam.gameObject.scene.handle!=label.gameObject.scene.handle || cam.name!="Main Camera")return single;
        var holder=cam.transform.parent;
        if(!holder || holder.name!="CameraHolder" || !holder.parent ||
           holder.parent.name!="FirstPersonController" || holder.parent.parent)return single;
        var hand=cam.transform.Find("itemHere");
        if(!hand || hand.name!="itemHere" || hand.childCount!=2)return single;
        for(int i=0;i<2;i++) {
            var obj=hand.GetChild(i);
            if(!obj || !obj.gameObject.activeInHierarchy || obj.gameObject.tag!="BootItem")return single;
            var box=obj.GetComponent<BoxCollider>();
            if(!box || box.enabled)return single;
        }
        return both;
    }
#endif
    public static string Modern(TMP_Text t,string s) {
#if EP2
        s=MenuInput(t,s);
#endif
        string v=Map(s);
#if EP2
        if(!DisplayLanguage.Enabled){
            // Preserve a way back into Chinese even from another language.
            // No other label, dialogue, price or fallback is translated here.
            if(s!="English" || !t || (t.name!="Item Label" && t.name!="Label") ||
               t.gameObject.scene.buildIndex!=0)return s;
            var menu=t.GetComponentInParent<TMP_Dropdown>();
            if(!menu || menu.name!="Language" || menu.options.Count==0 ||
               menu.options[0].text!="English")return s;
            v=Lookup(s);
        }
#endif
        if(Han(v) && t) {
            try {
                // The intro, motel arrival and conclusion position groups from the bottom.
                // Keep the entire sequence in one safe area, retaining all original pauses.
                int scene=t.gameObject.scene.buildIndex;
                if(scene>=1 && scene<=3 && t.transform.parent && t.transform.parent.name=="Intro Canvas")
                    FitWidthCanvas(t,"Intro Canvas");
#if EP2
                // Keep the locale slot and the original selection behaviour. Only
                // the former English option is no longer represented by its flag.
                if(scene==0 && (t.name=="Label" || t.name=="Item Label")){
                    var lang=t.GetComponentInParent<TMP_Dropdown>();
                    if(lang && lang.name=="Language" && lang.options.Count>0 && lang.options[0].text=="English"){
                        var first=lang.options[0];
                        if(first.image && first.image.name.StartsWith("icons8-usa-",StringComparison.Ordinal))first.image=null;
                        if(t.name=="Item Label"){
                            var rt=t.rectTransform;
                            float min=Mathf.Ceil(t.fontSize*1.65f);
                            if(rt.rect.height<min)rt.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,min);
                            t.alignment=TextAlignmentOptions.MidlineLeft;
                        }
                    }
                }
                if(scene==4)FitCredits(t);
                v=ThrowCaption(t,v,scene);
                if((scene==2 || scene==3) && v=="[使用]" && t.name=="CONSUME" && Vendor(t)==2)v="[喝下]";
                if(scene>=1 && scene<=3)v=VendorStatus(t,v);
#endif
                AddFallback();
                PrependFallback(t.font);
                if(v.IndexOf("<font=",StringComparison.OrdinalIgnoreCase)>=0){
#if EP2
                    PrependFallback(Resources.Load<TMP_FontAsset>("Fonts & Materials/dogicapixelbold SDF"));
                    // The speaker label is flipped relative to its layout parent.
                    // Preserve the actual lower edge, not the parent's positive Y.
                    if(t.name=="NPC Dialogue Head" && t.alignment==TextAlignmentOptions.BottomLeft){
                        RectTransform r=t.rectTransform;
                        float oldHeight=r.rect.height;
                        float target=Mathf.Ceil(t.fontSize*5.25f);
                        if(oldHeight>0 && oldHeight<target && r.anchorMin.y==r.anchorMax.y){
                            var shift=r.localRotation*(Vector3.up*(r.localScale.y*(target-oldHeight)*r.pivot.y));
                            r.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,target);
                            r.anchoredPosition+=new Vector2(shift.x,shift.y);
                        }
                    }
                    if(t.name=="PRICE" && v.StartsWith("<font=Electronic Highway Sign SDF>",StringComparison.Ordinal)){
                        // Grow down, not around the centre: this top-aligned label
                        // switches from prices to Chinese status and back to prices.
                        PrependFallback(Resources.Load<TMP_FontAsset>("Fonts & Materials/Electronic Highway Sign SDF"));
                        var r=t.rectTransform;
                        float oldHeight=r.rect.height;
                        if(oldHeight>0 && oldHeight<32f){
                            bool top=Vendor(t)!=0 && t.alignment==TextAlignmentOptions.TopLeft && r.anchorMin.y==r.anchorMax.y;
                            r.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,32f);
                            if(top)r.anchoredPosition-=Vector2.up*((1f-r.pivot.y)*(32f-oldHeight)*r.localScale.y);
                        }
                    }
                    PrependFallback(Resources.Load<TMP_FontAsset>("Fonts & Materials/Inter-Medium SDF"));
#else
                    PrependFallback(Resources.Load<TMP_FontAsset>("Fonts/Inter-Medium SDF"));
#endif
                }
                // The intro walks transform children as subtitle links. A TMP fallback submesh
                // would be mistaken for another line. Use a single atlas for the entire cue.
                if(fallback && t.font!=fallback && v.IndexOf("<font=",StringComparison.OrdinalIgnoreCase)<0){
                    t.font=fallback;
                    t.fontSharedMaterial=fallback.material;
                }
                if(t.rectTransform.rect.width>900 && t.rectTransform.rect.height>=49 && t.rectTransform.rect.height<55 && t.fontSize>=30){
                    t.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,60f);
                }
#if EP2
                // The network status has a 16.9-unit English box. Centre a complete
                // CJK line on the original baseline area, without moving any icons.
                if(v=="无服务" && t.name=="Text (TMP)" && t.transform.parent && t.transform.parent.name=="No Service"){
                    var box=t.rectTransform;
                    float lineHeight=Mathf.Ceil(t.fontSize*1.6f);
                    if(box.rect.height>0f && box.rect.height<lineHeight && box.anchorMin.y==box.anchorMax.y)
                        box.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical,lineHeight);
                }
#endif
                if(t.name=="Label" && v=="简体中文"){
                    var rect=t.rectTransform;
                    if(rect.sizeDelta.y<3f)rect.sizeDelta=new Vector2(rect.sizeDelta.x,3f);
                    t.alignment=TextAlignmentOptions.MidlineLeft;
                }
                if(t.overflowMode==TextOverflowModes.Truncate && !t.enableAutoSizing && t.fontSize>=12) {
                    t.fontSizeMax=t.fontSize;
                    t.fontSizeMin=Math.Max(10f,t.fontSize*0.75f);
                    t.enableAutoSizing=true;
                }
#if EP2
                if(scene>=1 && scene<=3)FitDialogueSignal(t);
#endif
            } catch(Exception e){if(!failed)Debug.LogError("[FTF-ZH] TMP: "+e);failed=true;}
        }
        return v;
    }
}
}
