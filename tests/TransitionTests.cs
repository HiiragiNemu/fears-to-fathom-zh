using System;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

namespace Magius {
public sealed partial class Clues {
    // Source-only reproduction. The bed switch fades for one second and
    // waits another half second before deactivating the old camera.
    static GameObject FocusTV(out VideoPlayer video) {
        var cabinet=Prop(Child(Child(null,"MAIN ROOM"),"interior"),"TV_static_mesh","cabinet");
        var glass=Child(cabinet,"TV_static_SCreen");
        video=glass.AddComponent<VideoPlayer>();
        video.time=158.9921674;
        glass.AddComponent<Renderer>().bounds.center=new Vector3(0,0,-1);
        return cabinet;
    }
    static CanvasRenderer[] Fades() {
        var ui=SceneManager.Active.roots[0];
        var under=ui.transform.Find("Subs").gameObject;
        return new[]{
            Child(Child(ui,"Intro Canvas"),"Intro Black Panel").AddComponent<CanvasRenderer>(),
            Child(under,"black").AddComponent<CanvasRenderer>(),
            Child(under,"black2").AddComponent<CanvasRenderer>()
        };
    }
    static void Acquire(GameObject cabinet) {
        Aim(cabinet,4.519361f);
        Test("focus-start","",.13f);
        Test("focus-done","《星球日报》",.63f,.115f);
    }
    static void CheckCuts() {
        int start=count, prior=fails;
        Pick("en");
        foreach(int scene in new[]{2,3}){
            foreach(int layer in new[]{0,1,2}) {
                Init(scene,true);
                var fades=Fades();
                VideoPlayer video;
                var tv=FocusTV(out video);
                Acquire(tv);
                int reads=SceneManager.Active.reads;
                var curtain=fades[layer];
                between=delegate{curtain.alpha=.2f;};
                Test("fade-start","",.1f);
                curtain.alpha=1;
                video.time=160.1;
                Test("full-black","",.9f);
                video.time=160.5;
                Test("hold-black","",.4f);
                curtain.alpha=.4f;
                Test("fade-back","",.1f);
                curtain.alpha=0;
                Test("not-instant","",.13f);
                Test("refocus","《星球日报》",.65f,.115f);
                if(video.time!=160.5 || !video.isPlaying || SceneManager.Active.reads!=reads)
                    throw new Exception("caption disturbed clock or repeated scene enumeration");
                var note=Prop(null,"flyer","Not approved for occupacy");
                Aim(note,1.2f);
                Test("flyer-on","禁止入住");
                curtain.alpha=1;
                Test("flyer-cut","",.01f);
                Test("flyer-still-black","",.3f);
                curtain.gameObject.activeInHierarchy=false; // hidden canvas at nonzero alpha
                Test("flyer-after-cut","禁止入住");
                curtain.alpha=0;
                curtain.gameObject.activeInHierarchy=true;
                Aim(null,6);
                Test("flyer-away","",.015f);
            }
            Init(scene,false);
            Fades();
            VideoPlayer p;
            var shell=FocusTV(out p);
            var barrier=Prop(null,"Door","wood");
            Acquire(shell);
            Aim(barrier,.52f);
            Test("first-hit-changed","",.016f);
            Aim(shell,4.52f);
            Test("blocked-refocus-start","",.12f);
            Test("blocked-refocus-end","《星球日报》",.60f,.115f);
            Aim(shell,5.01f);
            Test("withdraw","",.016f);
            Aim(shell,4.52f);
            Test("withdraw-restart","",.13f);
            Test("withdraw-finish","《星球日报》",.60f);
            Aim(null,6);Test("no-ray","",.016f);
            Aim(shell,4.52f);Test("new-dwell","",.11f);
            Test("part-way","",.41f);
            Aim(barrier,.5f);Test("dwell-occluded","",.012f);
            Aim(shell,4.52f);Test("no-borrowed-time","",.20f);
            Test("reliable-dwell","《星球日报》",.59f);
            p.isPlaying=false;Test("off","",.015f);
            p.isPlaying=true;Test("new-clock","",.12f);
            var other=FocusTV(out p);
            Aim(other,4.52f);Test("other-TV","",.60f);
            Test("other-settled","《星球日报》",.62f);
            Aim(null,8);Test("clear-other","",.12f);
            int rays=Physics.rays;
            for(int i=0;i<120;i++) {
                tick+=.016f;Time.unscaledTime=tick;current.Update();current.LateUpdate();
            }
            if(Physics.rays-rays>22)throw new Exception("new idle physics");
        }
        Init(1,true);
        var masks=Fades();
        var food=Bag(0);
        Aim(food,1.1f);
        Test("shelf-start","");Test("shelf-held","PATPAT",.42f);
        masks[1].alpha=1;Test("shelf-black","",.016f);
        masks[1].alpha=0;
        Test("shelf-reset","",.11f);Test("shelf-back","PATPAT",.38f);
        Console.WriteLine("TRANSITION\t"+(count-start)+"\t"+(fails-prior));
    }
}
}
