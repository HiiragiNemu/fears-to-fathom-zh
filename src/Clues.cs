#if EP2
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
namespace Magius {
public sealed partial class Clues : MonoBehaviour {
    static Clues current;
    static float helloUntil;
    float nextProbe;
    GameObject dialogueRoot;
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
        Attach();
        // The last greeting can still be readable when the player opens the
        // reply menu. Locate its root even while inactive, once per scene.
        var scene=SceneManager.GetActiveScene();
        current.helloScene=scene.handle;
        if(!current.dialogueRoot && scene.isLoaded){
            foreach(var root in scene.GetRootGameObjects()){
                if(root.name!="UI")continue;
                var panel=root.transform.Find("DialogueUI");
                if(panel){current.dialogueRoot=panel.gameObject;break;}
            }
        }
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
    void Update(){
        if(Time.unscaledTime<nextProbe)return;
        nextProbe=Time.unscaledTime+.09f;
        note=null;tvNote=false;
        int scene=SceneManager.GetActiveScene().buildIndex;
        if(scene<1 || scene>3 || Time.timeScale<=0 || Cursor.visible){petFoodSince=-1f;watching=-1f;return;}
        if(!eyes || !eyes.isActiveAndEnabled) {
            eyes=Camera.main;
            if(!eyes)foreach(var c in Camera.allCameras)if(!c.targetTexture && (c.cullingMask&1)!=0){eyes=c;break;}
        }
        note=Look(eyes);
        if(note!=PetFood){petFoodSince=-1f;return;}
        if(petFoodSince<0f)petFoodSince=Time.unscaledTime;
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
        return hit.distance<=1.8f?Read(hit):null;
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
        bool above=text=="喂……？" && dialogueRoot && dialogueRoot.activeInHierarchy;
        bool below=tvNote && text==note;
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
        label.fontSize=size;
        label.rectTransform.sizeDelta=new Vector2(width,size*2);
        label.text=text;
        float height=Mathf.Ceil(label.preferredHeight)+4;
        label.rectTransform.sizeDelta=new Vector2(width,height);
        plate.rectTransform.sizeDelta=new Vector2(width+size,height+size*.6f);
    }
    void LateUpdate(){
        int scene=SceneManager.GetActiveScene().buildIndex;
        if(scene<1 || scene>3 || Time.timeScale<=0 || (scene==1 && Cursor.visible)){Present(null);return;}
        bool voice=Time.unscaledTime<helloUntil && SceneManager.GetActiveScene().handle==helloScene;
        // On a cut or a glance away, don't wait for the next physical probe.
        if(tvNote){
            if(!eyes || !eyes.isActiveAndEnabled || !Quiet() || !Playing() ||
                !television.bounds.IntersectRay(eyes.ViewportPointToRay(new Vector3(.5f,.5f,0)))){
                tvNote=false;note=null;watching=-1f;
            }else note=AtTime(programme.time);
        }
        Present(voice?"喂……？":note);
    }
    void OnDestroy(){
        if(overlay)Destroy(overlay.gameObject);
        if(current==this)current=null;
    }
}
}
#endif
