using System;
using UnityEngine;
using UnityEngine.SceneManagement;
namespace Magius {
public sealed partial class Clues {
    static AudioSource hallway;
    static BoxCollider number;
    static AudioListener ear;
    static GameObject[] blockers;
    static CanvasRenderer[] screens;
    static RectTransform sms;
    static void DoorHit(float d){
        Physics.next=new RaycastHit {collider=number,distance=d};
    }
    static void Corridor(int scene=2,bool continuing=false){
        DisplayLanguage.Changed("en");
        Init(scene,true,continuing);
        AudioListener.pause=false;
        AudioListener.volume=1;
        var s=SceneManager.Active;
        var motel=Child(null,"Motel");
        var room=Child(Child(motel,"Motel Line 3"),"Motel_Suite1_Furnished");
        hallway=Child(room,"TV Sound").AddComponent<AudioSource>();
        var doors=Child(null,"NON STATIC");
        var front=Child(doors,"Door");
        number=front.AddComponent<BoxCollider>();
        front.AddComponent<Renderer>();
        var ui=s.roots[0];
        blockers=new[]{ Child(ui,"Vending Machine UI"), Child(ui,"Vending Machine Coffee UI"),
            Child(ui,"Modal Window")};
        sms=(RectTransform)Child(Child(Child(ui,"Notification"),"Notification (LeanPulse)"),"Panel").transform;
        sms.anchoredPosition=new Vector2(0,150);
        var subs=ui.transform.Find("Subs").gameObject;
        screens=new[]{Child(Child(ui,"Intro Canvas"),"Intro Black Panel").AddComponent<CanvasRenderer>(),
            Child(subs,"black").AddComponent<CanvasRenderer>(),
            Child(subs,"black2").AddComponent<CanvasRenderer>()};
        foreach(var item in blockers)item.activeInHierarchy=false;
        var player=Child(null,"FirstPersonController");
        Camera.main.gameObject.name="Main Camera";
        Camera.main.transform.SetParent(Child(player,"CameraHolder").transform);
        s.roots=new[]{ui,motel,doors,player};
        Camera.main.transform.position=new Vector3(-2.29f,1.60f,0f);
        ear=Camera.main.gameObject.AddComponent<AudioListener>();
        hallway.transform.position=new Vector3(-1.7308f,1.1236f,-5.348f);
        DoorHit(3.07f);
    }
    static void Air(int ms,string want,float dt=.12f){
        hallway.timeSamples=ms*48;
        Test("audio-"+ms,want,dt,want.StartsWith("（电视）",StringComparison.Ordinal) ? .115f : -1f);
        if(hallway.timeSamples!=ms*48)throw new Exception("caption sought audio");
    }
    const string line2="（电视）当老师有一点特别好。";
    static void TuneIn(){
        Air(4130,"");
        Air(4440,"",.31f);
        Air(4710,"",.27f);
        Air(4810,line2,.10f);
    }
    static void CheckHall(){
        int n=count,bad=fails;
        Corridor();
        TuneIn();
        Air(7649,line2,.012f);
        Air(7650,"",.012f);
        Air(7690,"（电视）不光能在课堂上教书，",.014f);
        Air(40910,"（电视）还有冰壶社……",.04f);
        Air(41980,"",.014f);
        Air(40,"",.016f);
        Air(1340,"（电视）好。",.03f);
        Air(1500,"（电视）好。",.02f);
        hallway.volume/=(float)3;
        Air(1510,"",.01f);
        Air(5180,"",.76f);
        if(Math.Abs(hallway.volume-.688f/3)>.001f || !hallway.isPlaying || !hallway.loop)
            throw new Exception("caption changed source");
        hallway.volume=.688f;
        TuneIn();
        var near=Prop(null,"Door","plain");
        Aim(near,2.1f);
        Air(4825,"",.015f);
        DoorHit(3.07f);
        TuneIn();
        DoorHit(3.71f);
        Air(4820,"",.01f);
        DoorHit(3.07f);
        TuneIn();
        Camera.main.transform.position=new Vector3(-2.29f,1.60f,.9f);
        Air(4822,"",.012f);
        Camera.main.transform.position=new Vector3(-2.29f,1.60f,0f);
        foreach(var ui in blockers){
            TuneIn();
            ui.activeInHierarchy=true;
            Air(4820,"",.01f);
            ui.activeInHierarchy=false;
        }
        foreach(var screen in screens){
            TuneIn();screen.alpha=1;Air(4820,"",.01f);screen.alpha=0;
        }
        TuneIn();sms.anchoredPosition=new Vector2(0,0);Air(4820,"",.01f);
        sms.anchoredPosition=new Vector2(0,150);
        foreach(var ui in new[]{panel,phone}){
            TuneIn();ui.activeInHierarchy=true;Air(4820,"",.01f);ui.activeInHierarchy=false;
        }
        TuneIn();Sub("说话");Air(4820,"",.01f);Sub("");
        TuneIn();Cursor.visible=true;Air(4820,"",.01f);Cursor.visible=false;
        TuneIn();Time.timeScale=0;Air(4820,"",.01f);Time.timeScale=1;
        TuneIn();AudioListener.pause=true;Air(4820,"",.01f);AudioListener.pause=false;
        TuneIn();AudioListener.volume=0;Air(4820,"",.01f);AudioListener.volume=1;
        TuneIn();ear.enabled=false;Air(4820,"",.01f);ear.enabled=true;
        TuneIn();Camera.main.cullingMask=32;Air(4820,"",.01f);Camera.main.cullingMask=1;
        TuneIn();var activeEye=Camera.main;Camera.main=Child(null,"other").AddComponent<Camera>();
        Air(4820,"",.01f);Camera.main=activeEye;
        TuneIn();hallway.mute=true;Air(4820,"",.01f);hallway.mute=false;
        TuneIn();hallway.isPlaying=false;Air(4820,"",.01f);hallway.isPlaying=true;
        TuneIn();hallway.isVirtual=true;Air(4820,"",.01f);hallway.isVirtual=false;
        TuneIn();hallway.pitch=0;Air(4820,"",.01f);hallway.pitch=1;
        TuneIn();hallway.loop=false;Air(4820,"",.01f);hallway.loop=true;
        TuneIn();hallway.enabled=false;Air(4820,"",.01f);hallway.enabled=true;
        var mixer=hallway.outputAudioMixerGroup.audioMixer;
        TuneIn();mixer.gain=-80;Air(4820,"",.01f);mixer.gain=0;
        TuneIn();mixer.readable=false;Air(4820,"",.01f);mixer.readable=true;
        TuneIn();Air(4810,"",.27f);
        TuneIn();DisplayLanguage.Changed("fr");Air(4820,"",.01f);DisplayLanguage.Changed("en");
        TuneIn();var track=hallway.clip;
        hallway.clip=new AudioClip();Air(4820,"",.01f);hallway.clip=track;
        TuneIn();between=delegate {Aim(near,1f);};Air(4920,"");DoorHit(3.07f);
        TuneIn();Hello();Air(4830,"喂……？",.02f);
        Air(6510,"",1.68f);
        if(SceneManager.Active.reads>2)throw new Exception("retried scene lookup");
        Corridor(3,true);Air(4140,"");Air(4870,"",.73f);
        Corridor(0,true);Air(4140,"");Air(4870,"",.73f);
        Corridor(2,true);TuneIn();
        Corridor(2,true);TuneIn();
        for(int i=0;i<5;i++){
            Corridor();
            if(i==0)hallway.clip.channels=1;
            if(i==1)hallway.clip.frequency=44100;
            if(i==2)hallway.clip.length=42.4f;
            if(i==3)hallway.clip.name="other";
            if(i==4)number.gameObject.layer=9;
            Air(4140,"");Air(4870,"",.73f);
        }
        Console.WriteLine("HALL-FRAMES\t"+(count-n)+"\t"+(fails-bad));
    }
}
}
