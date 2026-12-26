#if EP2
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace Magius {
// English is the menu slot used by the patch. The stock initial selector is
// English. Observe committed changes only, never previews or player settings.
public static class DisplayLanguage {
    static volatile bool outside;
    // The menu slot is not the native locale-list index. Remember the last
    // confirmed code even for foreign-to-foreign changes (no Chinese redraw).
    static volatile string committed;
    internal static string Committed { get { return committed; } }
    internal static bool Enabled {get{return !outside;}}
    internal static int Revision {get;private set;}
    public static void Changed(string code){
        if(string.IsNullOrEmpty(code))return;
        committed=code;
        bool next=!string.Equals(code,"en",System.StringComparison.OrdinalIgnoreCase);
        if(next==outside)return;
        outside=next;
        Revision++;
    }
}
public sealed partial class Clues : MonoBehaviour {
    static Clues current;
    static float helloUntil;
    int seenLanguage;
    bool InChinese(){
        if(seenLanguage!=DisplayLanguage.Revision){
            seenLanguage=DisplayLanguage.Revision;
            helloUntil=0f;
            helloScene=-1;
            nextProbe=0f;
            Forget();
        }
        return DisplayLanguage.Enabled;
    }
    float nextProbe;
    Collider readingItem;
    int helloScene=-1;
    bool upper,lower;
    string note;
    const string PetFood="PATPAT 狗粮（20 公斤）";
    float petFoodSince=-1f;
    Canvas overlay;
    Image plate;
    Text label;
    int lastWidth,lastHeight;
    Camera eyes;
    public static void Attach(){
        if(current)return;
        var go=new GameObject("Magius · 线索字幕");
        current=go.AddComponent<Clues>(); DontDestroyOnLoad(go);
    }
    // Called after the game actually plays a voice clip. Never predict a story event.
    public static void Hello(){
        if(!DisplayLanguage.Enabled)return;
        Attach();
        current.InChinese();
        var scene=SceneManager.GetActiveScene();
        current.helloScene=scene.handle;
        current.BindPanels(scene);
        helloUntil=Time.unscaledTime+1.35f;
    }
    static string Read(RaycastHit hit){
        var tr=hit.collider.transform;
        var n=tr.name;
        // Only a shelf package: no held items, inventory objects or purchase hints.
        // Its collider is on the parent, but the live renderer is on a child.
        if(n.StartsWith("DogFood_2ujlf0") && tr.gameObject.scene.buildIndex==1 &&
            tr.parent && tr.parent.name=="MarketMisc" && tr.gameObject.layer==0 && hit.distance<=1.65f){
            var child=tr.Find("DogFood_2ujlf0 (3)");
            var bag=child?child.GetComponent<Renderer>():null;
            return bag && bag.enabled && child.gameObject.activeInHierarchy && bag.sharedMaterial &&
                bag.sharedMaterial.name.StartsWith("PetFood_2ujlf0")?PetFood:null;
        }
        if(!n.StartsWith("flyer") && n!="Pills" && n!="LP")return null;
        var renderer=tr.GetComponent<Renderer>();
        if(!renderer || !renderer.enabled || !renderer.sharedMaterial)return null;
        string mat=renderer.sharedMaterial.name;
        if(mat.StartsWith("Not approved for occupacy")){
            if(n.StartsWith("flyer ripped")) return "禁止入住\n……须取得使用许可证……严禁揭除……违者依法追究。";
            return "禁止入住\n本建筑及其任何部分，未经诺伍德市公共工程局核发使用许可证，任何个人或单位均不得使用。严禁揭除此告示，违者依法追究。";
        }
        // Allow a normal standing view into the drawer; still require a direct first hit.
        if(mat.StartsWith("Pills") && hit.distance<1.35f)return "药瓶标签　氢可酮／对乙酰氨基酚";
        return null;
    }
    void Forget(){
        readingItem=null;
        note=null; tvNote=false;
        petFoodSince=watching=-1f;
        watchedCabinet=null;
        StopListening();
    }
    // Only re-check a current label or a pending shelf dwell. Other frames keep
    // the 90 ms probe. A new occluder or looking at a different bag breaks focus.
    bool StillReading(){
        if(!readingItem || !eyes || !eyes.isActiveAndEnabled)return false;
        RaycastHit hit;
        var ray=eyes.ViewportPointToRay(new Vector3(.5f,.5f,0));
        if(!Physics.Raycast(ray,out hit,1.8f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) ||
           hit.collider!=readingItem)return false;
        return Read(hit)==(petFoodSince>=0f?PetFood:note);
    }
    void Update(){
        if(!InChinese() || Time.unscaledTime<nextProbe)return;
        nextProbe=Time.unscaledTime+.09f;
        var scene=SceneManager.GetActiveScene();
        if(scene.buildIndex<1 || scene.buildIndex>3 || Time.timeScale<=0 ||
            !BindPanels(scene) || !Quiet()){Forget();return;}
        var previous=readingItem;
        readingItem=null; note=null; tvNote=false;
        if(!eyes || !eyes.isActiveAndEnabled) {
            eyes=Camera.main;
            if(!eyes)foreach(var c in Camera.allCameras)if(!c.targetTexture && (c.cullingMask&1)!=0){eyes=c;break;}
        }
        listening=false;
        note=Look(eyes);
        if(!listening)StopListening();
        if(note!=PetFood){petFoodSince=-1f;return;}
        if(petFoodSince<0f || previous!=readingItem)petFoodSince=Time.unscaledTime;
        if(Time.unscaledTime-petFoodSince<.35f)note=null;
    }
    string Look(Camera view){
        if(!view){watching=-1f;return null;}
        RaycastHit hit;
        var ray=view.ViewportPointToRay(new Vector3(.5f,.5f,0));
        if(!Physics.Raycast(ray,out hit,view.gameObject.scene.buildIndex>=2?TelevisionReach:1.8f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore)){
            watching=-1f;return null;
        }
        if(hit.collider.gameObject.scene.buildIndex>=2 && hit.collider.name=="TV_static_mesh")return Watch(hit,ray);
        watching=-1f;
        if(NearDoor(hit,view)){listening=true;return null;}
        var text=hit.distance<=1.8f?Read(hit):null;
        if(text!=null)readingItem=hit.collider;
        return text;
    }
    void CreatePanel(){
        // An independent screen-space canvas keeps the original game UI hierarchy
        // intact. Neither the backing nor the label receives player input.
        overlay=new GameObject("Magius · 阅读",typeof(RectTransform)).AddComponent<Canvas>();
        DontDestroyOnLoad(overlay.gameObject);
        overlay.renderMode=RenderMode.ScreenSpaceOverlay;
        overlay.sortingOrder=210;
        overlay.gameObject.layer=5;
        plate=new GameObject("Backing",typeof(RectTransform)).AddComponent<Image>();
        plate.rectTransform.SetParent(overlay.transform,false);
        plate.rectTransform.anchorMin=plate.rectTransform.anchorMax=new Vector2(.5f,.215f);
        plate.rectTransform.anchoredPosition=Vector2.zero;
        plate.color=new Color(.01f,.009f,.006f,.85f);
        plate.raycastTarget=false;
        plate.gameObject.layer=5;
        label=new GameObject("阅读字幕",typeof(RectTransform)).AddComponent<Text>();
        label.rectTransform.SetParent(plate.transform,false);
        label.rectTransform.anchoredPosition=Vector2.zero;
        label.font=Chinese.Face();
        label.alignment=TextAnchor.MiddleCenter;
        label.horizontalOverflow=HorizontalWrapMode.Wrap;
        label.verticalOverflow=VerticalWrapMode.Overflow;
        label.color=new Color(1f,.92f,.59f,1f);
        label.raycastTarget=false;
        label.gameObject.layer=5;
    }
    void Present(string text){
        if(string.IsNullOrEmpty(text)){
            if(overlay && overlay.enabled)overlay.enabled=false;
            return;
        }
        if(!overlay)CreatePanel();
        if(!overlay.enabled)overlay.enabled=true;
        bool above=text=="喂……？" && replyPanel && replyPanel.gameObject.activeInHierarchy;
        bool below=(tvNote || listening) && text==note;
        if(above!=upper || below!=lower){
            lower=below;
            label.color=below?new Color(.97f,.96f,.9f,1f):new Color(1f,.92f,.59f,1f);
            upper=above;
            var anchor=new Vector2(.5f,above ? .78f : below ? .115f : .215f);
            plate.rectTransform.anchorMin=plate.rectTransform.anchorMax=anchor;
            plate.rectTransform.anchoredPosition=Vector2.zero;
        }
        if(text==label.text && Screen.width==lastWidth && Screen.height==lastHeight)return;
        lastWidth=Screen.width;lastHeight=Screen.height;
        int size=Mathf.Clamp(Mathf.RoundToInt(lastHeight/42f),15,52);
        float width=Mathf.Min(lastWidth*.76f,size*(text.Length>24?29:Mathf.Max(6,text.Length+2)));
        // The notice breaks at a clause after 29 full-width characters.
        // On small windows keep that whole clause if a 1-em margin fits
        // on both sides of the backing. Do not shrink the 15 px minimum.
        if(text.Length>24 && text.IndexOf('\n')>=0 && width<size*29 && lastWidth>=size*32)
            width=size*29;
        label.fontSize=size;
        label.rectTransform.sizeDelta=new Vector2(width,size*2);
        label.text=text;
        float height=Mathf.Ceil(label.preferredHeight)+4;
        label.rectTransform.sizeDelta=new Vector2(width,height);
        plate.rectTransform.sizeDelta=new Vector2(width+size,height+size*.6f);
    }
    // On the first road, the message reminder and the get-out action share
    // the same centre. Keep both, moving only the reminder while they coincide.
    Text roadReminder;
    TMPro.TMP_Text roadExit;
    RectTransform roadPanel;
    Vector2 homeRow, raisedRow;
    bool lifted;
    void RestoreReminder(){
        if(!lifted)return;
        lifted=false;
        if(!roadReminder || !roadPanel)return;
        var r=roadReminder.rectTransform;
        if(r.parent==roadPanel && r.anchoredPosition==raisedRow)r.anchoredPosition=homeRow;
    }
    void BindRoadHints(Transform root){
        RestoreReminder();
        roadPanel=null;roadReminder=null;roadExit=null;
        if(!root)return;
        var area=root.Find("Subs") as RectTransform;
        if(!area)return;
        var reminder=area.Find("Esc info");
        var action=area.Find("Controls Text TMP");
        if(!reminder || !action)return;
        roadPanel=area;
        roadReminder=reminder.GetComponent<Text>();
        roadExit=action.GetComponent<TMPro.TMP_Text>();
    }
    void SpaceRoadHints(){
        if(!roadReminder || !roadReminder.isActiveAndEnabled || !roadExit || !roadExit.isActiveAndEnabled ||
           !roadPanel || !DisplayLanguage.Enabled || roadReminder.text!="[ESC] 查看短信" ||
           roadExit.text!="按 [SPACE] 下车"){
            RestoreReminder();return;
        }
        var scene=SceneManager.GetActiveScene();
        var r=roadReminder.rectTransform;
        var c=roadExit.rectTransform;
        var anchor=new Vector2(.5f,0f);
        var pivot=new Vector2(.5f,.5f);
        if(!scene.isLoaded || scene.handle!=readingScene || scene.buildIndex!=1 ||
           r.parent!=roadPanel || c.parent!=roadPanel || r.anchorMin!=anchor || r.anchorMax!=anchor ||
           c.anchorMin!=anchor || c.anchorMax!=anchor || r.pivot!=pivot || c.pivot!=pivot){
            RestoreReminder();return;
        }
        var pos=r.anchoredPosition;
        if(lifted && pos!=raisedRow){lifted=false;return;} // Another layout owns it now.
        var original=lifted?homeRow:pos;
        float h=r.rect.height, other=c.rect.height, canvas=roadPanel.rect.height;
        if(original!=c.anchoredPosition || h<=0 || other<=0 || canvas<=0){
            RestoreReminder();return;
        }
        float y=original.y+(h+other)*.5f+4f;
        // Stay clear of the reticle on wide displays, using local UI units.
        if(System.Math.Abs(y-canvas*.5f)<h*.5f+8f)y=canvas*.5f+h*.5f+8f;
        if(y+h*.5f>canvas){RestoreReminder();return;}
        homeRow=original;raisedRow=new Vector2(original.x,y);
        lifted=true;
        if(pos!=raisedRow)r.anchoredPosition=raisedRow;
    }
    void LateUpdate(){
        Chinese.RefreshMenu();
        if(roadReminder || lifted)SpaceRoadHints();
        if(!InChinese()){Present(null);return;}
        var scene=SceneManager.GetActiveScene();
        if(scene.buildIndex<1 || scene.buildIndex>3 || Time.timeScale<=0 || (scene.buildIndex==1 && Cursor.visible)){
            Forget(); Present(null); return;
        }
        bool voice=Time.unscaledTime<helloUntil && scene.handle==helloScene;
        // Do not silence the spoken greeting: it moves above the choices.
        if(scene.handle!=readingScene || !scene.isLoaded || !HavePanels() || !Quiet() ||
           (!tvNote && !listening && (note!=null || petFoodSince>=0f) && !StillReading()))Forget();
        // The independent overlay sorts above the native fades. Stop both
        // a visible caption and an unfinished dwell, not the player's video.
        if((note!=null || petFoodSince>=0f || watching>=0f || listening) && Fading())Forget();
        if(watching>=0f){
            if(!StillWatching())Forget();
            else if(tvNote)note=AtTime(programme.time);
        }
        if(listening){
            if(voice || !CanListen())Forget();
            else note=Listen();
        }
        Present(voice?"喂……？":note);
    }
    void OnDestroy(){
        RestoreReminder();
        if(overlay)Destroy(overlay.gameObject);
        if(current==this){Chinese.ClearMenu();current=null;}
    }
}
}
#endif
