#if EP2
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
namespace Magius {
public sealed partial class Clues {
    struct FrameLine {
        public readonly double From, Until;
        public readonly string Text;
        public FrameLine(double a,double b,string s){From=a;Until=b;Text=s;}
    }
    // A programme playing on the actual motel television. Never start, seek,
    // modify or replace it. The on-screen picture, not the switch, is the clock.
    static readonly FrameLine[] bulletin={
        new FrameLine(1.50,2.97,"快看，天上！"),
        new FrameLine(3.02,4.98,"是只鸟！　是飞机！"),
        new FrameLine(5.05,7.24,"是超人！"),
        new FrameLine(18.58,22.66,"《机械怪兽》"),
        new FrameLine(47.62,49.38,"他比子弹还快！"),
        new FrameLine(49.90,52.10,"比火车头还有劲！"),
        new FrameLine(52.40,54.85,"轻轻一跃，就能跨过高楼！"),
        new FrameLine(55.00,57.68,"这位来自氪星的奇人，"),
        new FrameLine(57.75,60.42,"有着一副钢铁之躯。"),
        new FrameLine(60.72,62.43,"他就是超人！"),
        new FrameLine(63.32,65.30,"他有一双透视眼，"),
        new FrameLine(65.46,67.57,"还有一身惊人的力气。"),
        new FrameLine(67.65,70.98,"超人为真理与正义奋战不息。"),
        new FrameLine(71.08,73.83,"平日里，他是位温文尔雅的记者"),
        new FrameLine(73.91,76.12,"克拉克·肯特。"),
        new FrameLine(157.42,161.65,"《星球日报》：神秘机械怪兽洗劫银行"),
        new FrameLine(162.25,165.97,"珠宝展今日开幕"),
        new FrameLine(166.05,170.32,"价值五千万美元的稀世珍宝亮相"),
        new FrameLine(170.40,174.55,"会场严加戒备，提防机械怪兽"),
        new FrameLine(205.66,207.68,"露易丝，你怎么在这儿？"),
        new FrameLine(207.76,210.79,"我想从女性的角度写篇报道。"),
        new FrameLine(213.42,215.62,"是机械怪兽！快躲开！"),
        new FrameLine(248.65,251.72,"快走，傻瓜！想被踩扁吗？"),
        new FrameLine(261.82,264.49,"你在这儿等着，我打给报社。"),
        new FrameLine(281.00,283.68,"好的，主编。详情回头再说。"),
        new FrameLine(284.96,286.41,"好了，露易丝，咱们……"),
        new FrameLine(286.72,288.13,"露易丝！"),
        new FrameLine(294.08,296.86,"该轮到超人出马了。"),
        new FrameLine(370.99,373.42,"这下可有大新闻可写了！"),
        new FrameLine(377.07,378.22,"珠宝呢？"),
        new FrameLine(378.36,380.65,"你把珠宝弄哪儿去了？"),
        new FrameLine(380.90,383.04,"明天看报纸就知道了。"),
        new FrameLine(383.39,386.89,"珠宝到底去哪儿了？你说不说？"),
        new FrameLine(435.34,438.05,"怎么，不肯说？"),
        new FrameLine(440.37,443.93,"你很快就会改主意的。"),
        new FrameLine(461.06,462.59,"超人！"),
        new FrameLine(542.89,545.94,"再往前一步，她就没命了！"),
        new FrameLine(580.08,583.66,"《星球日报》：超人摧毁机械怪兽"),
        new FrameLine(583.74,587.32,"发明者入狱，价值数百万的珠宝失而复得"),
        new FrameLine(587.40,590.74,"露易丝·莱恩报道"),
        new FrameLine(591.18,593.19,"露易丝，这篇报道写得太棒了。"),
        new FrameLine(593.28,594.79,"谢谢，克拉克。"),
        new FrameLine(594.86,597.39,"不过，这可全得归功于超人。"),
    };
    static string AtTime(double t) {
        foreach(var line in bulletin){
            if(t<line.From)return null;
            if(t<line.Until)return line.Text;
        }
        return null;
    }
    VideoPlayer programme;
    // The bed camera is ~4.64 m from the screen. Do not extend item or interaction range.
    const float TelevisionReach=5f;
    Renderer television;
    Collider watchedCabinet;
    CanvasRenderer intro,black,black2;
    static CanvasRenderer Curtain(Transform ui,string path){
        var target=ui.Find(path);
        return target ? target.GetComponent<CanvasRenderer>() : null;
    }
    // These panels can remain active at zero alpha. Their active flag alone
    // is not a transition. Check both full-screen layers with the same tag.
    static bool Covers(CanvasRenderer image){
        return image && image.gameObject.activeInHierarchy && image.GetAlpha()>.01f;
    }
    bool Fading(){return Covers(intro) || Covers(black) || Covers(black2);}
    Transform phonePanel,replyPanel;
    TMP_Text narrator;
    Text oldNarrator;
    float watching=-1f;
    bool tvNote;
    int readingScene=-1;
    // The player can read a sign or a shelf label without ever looking at the TV.
    bool HavePanels(){
        return phonePanel && replyPanel && (narrator || oldNarrator);
    }
    bool BindPanels(Scene scene){
        if(!scene.isLoaded)return false;
        if(scene.handle!=readingScene){
            BindRoadHints(null);
            readingScene=scene.handle;
            ClearHall();
            Forget();
            eyes=null; programme=null; television=null;
            intro=black=black2=null;
            phonePanel=replyPanel=null; narrator=null; oldNarrator=null;
        }
        if(HavePanels())return true;
        // May run before the UI exists. Retry on the next regular probe, never every frame.
        foreach(var root in scene.GetRootGameObjects()){
            if(root.name!="UI")continue;
            intro=Curtain(root.transform,"Intro Canvas/Intro Black Panel");
            black=Curtain(root.transform,"Subs/black");
            black2=Curtain(root.transform,"Subs/black2");
            phonePanel=root.transform.Find("Phone EP2");
            replyPanel=root.transform.Find("DialogueUI");
            if(scene.buildIndex==1)BindRoadHints(root.transform);
            var subs=root.transform.Find("Subs/SUB TEXT");
            if(subs){narrator=subs.GetComponent<TMP_Text>();oldNarrator=subs.GetComponent<Text>();}
            break;
        }
        return HavePanels();
    }
    bool Quiet(){
        if(Cursor.visible || (phonePanel && phonePanel.gameObject.activeInHierarchy) ||
            (replyPanel && replyPanel.gameObject.activeInHierarchy))return false;
        if(narrator && narrator.isActiveAndEnabled && !string.IsNullOrWhiteSpace(narrator.text))return false;
        if(oldNarrator && oldNarrator.isActiveAndEnabled && !string.IsNullOrWhiteSpace(oldNarrator.text))return false;
        return true;
    }
    bool Playing(){
        return programme && programme.isActiveAndEnabled && programme.isPlaying &&
            programme.isPrepared && programme.frame>=0 && television && television.enabled;
    }
    bool OnScreen(Transform shell,Ray ray){
        if(!shell || shell.name!="TV_static_mesh" || !shell.parent || shell.parent.name!="interior" ||
           !shell.parent.parent || shell.parent.parent.name!="MAIN ROOM")return false;
        if(!programme || programme.transform.parent!=shell){
            var tube=shell.Find("TV_static_SCreen");
            if(!tube || !tube.gameObject.activeInHierarchy)return false;
            var video=tube.GetComponent<VideoPlayer>();
            if(!video || !video.clip || video.clip.name!="superman fixed" || video.clip.width!=636 ||
                video.clip.height!=480 || video.clip.frameCount!=18244)return false;
            programme=video;
            television=tube.GetComponent<Renderer>();
        }
        if(!Playing() || !Quiet() || !television.bounds.IntersectRay(ray))return false;
        // The cabinet has a single collider. Also check the smaller glass surface
        // and reject oblique views from behind or from the sides.
        var cabinet=shell.GetComponent<Collider>();
        if(!cabinet)return false;
        var normal=television.bounds.center-cabinet.bounds.center;
        normal.y=0;
        return Vector3.Dot(normal.normalized,-ray.direction)>.58f;
    }
    // Intersecting the glass bounds does not imply line of sight. Recheck
    // the first solid hit during focus as well as during gaps in the programme.
    bool StillWatching(){
        if(!eyes || !eyes.isActiveAndEnabled || !watchedCabinet || !Playing())return false;
        var ray=eyes.ViewportPointToRay(new Vector3(.5f,.5f,0));
        RaycastHit first;
        return television.bounds.IntersectRay(ray) &&
            Physics.Raycast(ray,out first,TelevisionReach,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) &&
            first.collider==watchedCabinet;
    }
    string Watch(RaycastHit hit,Ray ray){
        if(hit.distance>TelevisionReach || !OnScreen(hit.collider.transform,ray)){watching=-1f;return null;}
        if(watching<0f || watchedCabinet!=hit.collider){
            watchedCabinet=hit.collider;
            watching=Time.unscaledTime;
        }
        if(Time.unscaledTime-watching<.55f)return null;
        tvNote=true;
        return AtTime(programme.time);
    }
}
}
#endif
