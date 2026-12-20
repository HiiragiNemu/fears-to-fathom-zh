#if EP2
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Magius {
public sealed class Clues : MonoBehaviour {
    static Clues current;
    static float helloUntil;
    float nextProbe;
    string note;
    GUIStyle style;
    Camera eyes;
    public static void Attach(){
        if(current)return;
        var go=new GameObject("Magius · 线索字幕");
        current=go.AddComponent<Clues>(); DontDestroyOnLoad(go);
    }
    // Called after the game actually plays a voice clip. Never predict a story event.
    public static void Hello(){
        Attach();
        helloUntil=Time.unscaledTime+1.35f;
    }
    static string Read(RaycastHit hit){
        var tr=hit.collider.transform;
        var n=tr.name;
        if(!n.StartsWith("flyer") && n!="Pills" && n!="LP")return null;
        var renderer=tr.GetComponent<Renderer>();
        if(!renderer || !renderer.enabled || !renderer.sharedMaterial)return null;
        string mat=renderer.sharedMaterial.name;
        if(mat.StartsWith("Not approved for occupacy")){
            if(n.StartsWith("flyer ripped")) return "禁止入住\n……须取得使用许可证……严禁揭除……违者依法追究。";
            return "禁止入住\n本建筑及其任何部分，未经诺伍德市公共工程局核发使用许可证，任何个人或单位均不得使用。严禁揭除此告示，违者依法追究。";
        }
        if(mat.StartsWith("Pills") && hit.distance<1.1f)return "药瓶标签　氢可酮／对乙酰氨基酚";
        return null;
    }
    void Update(){
        if(Time.unscaledTime<nextProbe)return;
        nextProbe=Time.unscaledTime+.09f;
        note=null;
        int scene=SceneManager.GetActiveScene().buildIndex;
        if((scene!=2 && scene!=3)||Time.timeScale<=0 || Cursor.visible)return;
        if(!eyes || !eyes.isActiveAndEnabled) {
            eyes=Camera.main;
            if(!eyes)foreach(var c in Camera.allCameras)if(!c.targetTexture && (c.cullingMask&1)!=0){eyes=c;break;}
        }
        if(!eyes)return;
        RaycastHit hit;
        var ray=eyes.ViewportPointToRay(new Vector3(.5f,.5f,0));
        if(Physics.Raycast(ray,out hit,1.8f,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore))note=Read(hit);
    }
    void OnGUI(){
        if(Event.current.type!=EventType.Repaint || Time.timeScale<=0)return;
        string text=Time.unscaledTime<helloUntil?"喂……？":note;
        if(string.IsNullOrEmpty(text))return;
        if(style==null)style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,wordWrap=true};
        style.font=Chinese.Face();
        style.fontSize=Mathf.Clamp(Mathf.RoundToInt(Screen.height/42f),15,52);
        float w=Mathf.Min(Screen.width*.65f,style.fontSize*(text.Length>20?30:Mathf.Max(6,text.Length+2)));
        float h=style.CalcHeight(new GUIContent(text),w)+14;
        Rect r=new Rect((Screen.width-w)/2,Screen.height*.79f-h/2,w,h);
        Color old=GUI.color;
        GUI.color=new Color(0,0,0,.78f);
        GUI.DrawTexture(new Rect(r.x-12,r.y,r.width+24,r.height),Texture2D.whiteTexture);
        GUI.color=Color.white;
        style.normal.textColor=new Color(1f,.91f,.58f);
        GUI.Label(r,text,style);
        GUI.color=old;
    }
}
}
#endif
