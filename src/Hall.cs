#if EP2
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
namespace Magius {
public sealed partial class Clues {
    // The daylight hallway has a separate, looping audio-only interview.
    // These are positions in that recording, never times after a story event.
    static readonly FrameLine[] interview={
        new FrameLine(1.34,2.18,"（电视）好。"),
        new FrameLine(4.06,7.65,"（电视）当老师有一点特别好。"),
        new FrameLine(7.69,10.06,"（电视）不光能在课堂上教书，"),
        new FrameLine(10.10,13.31,"（电视）课外还有好多事能跟学生一起做。"),
        new FrameLine(13.42,16.59,"（电视）比如我带的“拒绝冷漠协会”，"),
        new FrameLine(16.63,18.51,"（电视）就是个学生公益社团。"),
        new FrameLine(18.56,20.84,"（电视）我们会去卡尔加里参加 WE Day。"),
        new FrameLine(21.00,23.05,"（电视）有一组学生正在画国旗，"),
        new FrameLine(23.09,26.41,"（电视）要把世界各国的国旗都挂到走廊里。"),
        new FrameLine(26.55,28.80,"（电视）还有一组在筹款，"),
        new FrameLine(28.84,31.02,"（电视）想在厄瓜多尔建所学校。"),
        new FrameLine(31.30,33.19,"（电视）我们办的活动可多了，"),
        new FrameLine(33.23,36.14,"（电视）像地球日、妇女权益活动什么的。"),
        new FrameLine(36.88,38.45,"（电视）我还带国际象棋社。"),
        new FrameLine(38.49,40.87,"（电视）午休时，孩子们就来我教室下棋。"),
        new FrameLine(40.91,41.98,"（电视）还有冰壶社……"),
    };
    static string InterviewAt(int sample) {
        if(sample<0)return null;
        double t=sample/48000.0;
        foreach(var line in interview){
            if(t<line.From)return null;
            if(t<line.Until)return line.Text;
        }
        return null;
    }
    const float DoorReach=3.7f;
    const float Earshot=6f;
    int hallScene=-1, lastSample=-1;
    float listeningSince=-1f, movedAt=-1f;
    bool listening;
    Collider hallDoor;
    Renderer hallPanel;
    AudioSource nearby;
    AudioClip recording;
    AudioMixerGroup bus;
    AudioListener listener;
    Transform vending,coffee,modal;
    RectTransform notification;
    CanvasRenderer intro,black,black2;
    Camera walker;
    void StopListening(){
        listening=false;
        listeningSince=movedAt=-1f;
        lastSample=-1;
    }
    void ClearHall(){
        StopListening();
        hallScene=-1;
        hallDoor=null;hallPanel=null;nearby=null;recording=null;bus=null;listener=null;
        vending=coffee=modal=null;
        notification=null;intro=black=black2=null;walker=null;
    }
    static CanvasRenderer Curtain(Transform ui,string path){
        var target=ui.Find(path);
        return target ? target.GetComponent<CanvasRenderer>() : null;
    }
    // Resolve exact scene paths only once, on the first relevant hit.
    // A name match alone is insufficient: several rooms have nearly identical doors.
    void FindHall(Scene scene){
        ClearHall();
        hallScene=scene.handle;
        foreach(var root in scene.GetRootGameObjects()){
            if(root.name=="FirstPersonController"){
                var cameraNode=root.transform.Find("CameraHolder/Main Camera");
                if(cameraNode){
                    walker=cameraNode.GetComponent<Camera>();
                    listener=cameraNode.GetComponent<AudioListener>();
                }
            }else if(root.name=="NON STATIC"){
                var door=root.transform.Find("Door");
                if(door){
                    hallDoor=door.GetComponent<BoxCollider>();
                    hallPanel=door.GetComponent<Renderer>();
                }
            }else if(root.name=="Motel"){
                var sound=root.transform.Find("Motel Line 3/Motel_Suite1_Furnished/TV Sound");
                if(sound)nearby=sound.GetComponent<AudioSource>();
            }
        }
        var ui=phonePanel.parent;
        if(!ui || !nearby || !nearby.clip)return;
        var clip=nearby.clip;
        if(clip.name!="TV Sound" || clip.channels!=2 || clip.frequency!=48000 ||
           !(clip.length>41.99f && clip.length<42.01f))return;
        recording=clip;
        bus=nearby.outputAudioMixerGroup;
        vending=ui.Find("Vending Machine UI");
        coffee=ui.Find("Vending Machine Coffee UI");
        modal=ui.Find("Modal Window");
        notification=ui.Find("Notification/Notification (LeanPulse)/Panel") as RectTransform;
        intro=Curtain(ui,"Intro Canvas/Intro Black Panel");
        black=Curtain(ui,"Subs/black");
        black2=Curtain(ui,"Subs/black2");
    }
    bool NearDoor(RaycastHit hit, Camera view){
        var scene=hit.collider.gameObject.scene;
        if(scene.buildIndex!=2 || scene.handle!=readingScene || hit.distance>DoorReach ||
           hit.collider.name!="Door" || hit.collider.gameObject.layer!=0)return false;
        if(hallScene!=scene.handle)FindHall(scene);
        if(!hallDoor || hit.collider!=hallDoor || !recording)return false;
        return walker && view==walker && listener && listener.isActiveAndEnabled;
    }
    static bool Hidden(Transform t){return t && !t.gameObject.activeInHierarchy;}
    // The game enables the notification and fade canvases even when empty.
    // Watch the sliding panel itself and the alpha used by CrossFadeAlpha.
    static bool Transparent(CanvasRenderer image){
        return image && (!image.gameObject.activeInHierarchy || image.GetAlpha()<=.01f);
    }
    bool Unobstructed(){
        return Hidden(vending) && Hidden(coffee) && Hidden(modal) && notification &&
            (!notification.gameObject.activeInHierarchy || notification.anchoredPosition.y>=149f) &&
            Transparent(intro) && Transparent(black) && Transparent(black2);
    }
    // The door script reduces this source from .688 to .229 without stopping
    // playback. The game's master mixer can separately silence all sound.
    bool CanListen(){
        if(!eyes || !eyes.isActiveAndEnabled || eyes.targetTexture || eyes!=walker || eyes!=Camera.main ||
            (eyes.cullingMask&1)==0 ||
            !listener || !listener.isActiveAndEnabled || listener.gameObject!=eyes.gameObject ||
            eyes.gameObject.scene.handle!=hallScene || !hallDoor || !hallPanel || !hallPanel.enabled ||
            !nearby || !nearby.isActiveAndEnabled || !nearby.isPlaying || !nearby.loop ||
            nearby.mute || nearby.isVirtual || !(nearby.volume>.45f) || !(nearby.pitch>0f) ||
            !recording || nearby.clip!=recording || AudioListener.pause || !(AudioListener.volume>0f) ||
            !bus || nearby.outputAudioMixerGroup!=bus || !bus.audioMixer ||
            !Unobstructed())
            return false;
        var diff=eyes.transform.position-nearby.transform.position;
        if(Vector3.Dot(diff,diff)>Earshot*Earshot)return false;
        float gain;
        if(!bus.audioMixer.GetFloat("Master",out gain) || !(gain>-60f))return false;
        RaycastHit first;
        return Physics.Raycast(eyes.ViewportPointToRay(new Vector3(.5f,.5f,0)),out first,
            DoorReach,Physics.DefaultRaycastLayers,QueryTriggerInteraction.Ignore) && first.collider==hallDoor;
    }
    string Listen(){
        int sample=nearby.timeSamples;
        float now=Time.unscaledTime;
        if(sample<0 || sample>=recording.samples){StopListening();return null;}
        if(listeningSince<0f){
            listeningSince=movedAt=now;
            lastSample=sample;
            return null;
        }
        if(sample!=lastSample){movedAt=now;lastSample=sample;}
        if(now-movedAt>.25f){StopListening();return null;}
        if(now-listeningSince<.65f)return null;
        return InterviewAt(sample);
    }
}
}
#endif
