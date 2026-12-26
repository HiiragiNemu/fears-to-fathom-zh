using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using TMPro;
namespace Magius
{
public sealed partial class Clues
{
    static GameObject phone, panel, tube, bag;
    static TMP_Text tmp;
    static Text legacy;
    static int serial, count, fails;
    static float tick;
    static GameObject Child(GameObject parent, string name)
    {
        var go = new GameObject(name);
        if (parent)
            go.transform.SetParent(parent.transform);
        return go;
    }
    static GameObject Prop(GameObject par, string name, string material)
    {
        var obj = Child(par, name);
        obj.AddComponent<Collider>();
        obj.AddComponent<Renderer>().sharedMaterial = new Material { name = material };
        return obj;
    }
    static void Aim(GameObject prop, float metres)
    {
        Physics.next = new RaycastHit { collider = prop ? prop.GetComponent<Collider>() : null, distance = metres };
    }
    static void Init(int scene, bool useTMP, bool sameSession = false)
    {
        if (!sameSession)
        {
            current = null;
            helloUntil = -1;
            tick = 10;
            Cursor.visible = false;
            Time.timeScale = 1;
        }
        var s = new Scene { handle = ++serial, buildIndex = scene };
        SceneManager.Active = s;
        var ui = Child(null, "UI");
        s.roots = new[] { ui };
        panel = Child(ui, "DialogueUI");
        phone = Child(ui, "Phone EP2");
        var subs = Child(Child(ui, "Subs"), "SUB TEXT");
        tmp = null;
        legacy = null;
        if (useTMP)
            tmp = subs.AddComponent<TMP_Text>();
        else
            legacy = subs.AddComponent<Text>();
        panel.activeInHierarchy = phone.activeInHierarchy = false;
        if (Camera.main)
            Camera.main.enabled = false;
        Camera.main = Child(null, "cam").AddComponent<Camera>();
        Aim(null, 9);
        Attach();
    }
    static void Sub(string s)
    {
        if (tmp)
            tmp.text = s;
        else
            legacy.text = s;
    }
    static void Test(string name, string want, float dt = .12f, float anchor = -1f)
    {
        tick += dt;
        Time.unscaledTime = tick;
        current.Update();
        if (between != null)
        {
            between();
            between = null;
        }
        current.LateUpdate();
        var got = (current.overlay && current.overlay.enabled) ? current.label.text : "";
        var y = got != "" ? current.plate.rectTransform.anchorMin.y : -1f;
        bool pass = (want == "" ? got == "" : got.StartsWith(want, StringComparison.Ordinal)) &&
                    (anchor < 0 || Math.Abs(y - anchor) < .001f);
        if (got != "" && (current.plate.raycastTarget || current.label.raycastTarget))
            pass = false;
        if (!pass)
            Console.WriteLine("{0}\t{1}\t{2}\t{3}\t{4}\t{5}", SceneManager.Active.buildIndex, name,
                              pass ? "ok" : "FAIL", want == "" ? "--" : want, got == "" ? "--" : got.Split('\n')[0], y);
        count++;
        if (!pass)
            fails++;
    }
    static void Room(int scene, bool useTMP)
    {
        Init(scene, useTMP);
        var notice = Prop(null, "flyer", "Not approved for occupacy");
        var torn = Prop(null, "flyer ripped test", "Not approved for occupacy");
        var pills = Prop(null, "Pills", "Pills");
        Aim(notice, 1.3f);
        Test("notice", "禁止入住", .15f, .215f);
        phone.activeInHierarchy = true;
        Test("phone-next-frame", "", .015f);
        Test("phone-keep", "");
        phone.activeInHierarchy = false;
        Test("read-back", "禁止入住");
        panel.activeInHierarchy = true;
        Test("dialog-next-frame", "", .015f);
        Test("dialog-keep", "");
        panel.activeInHierarchy = false;
        Test("read-again", "禁止入住");
        Sub("窗边的独白");
        Test("narrate-next-frame", "", .015f);
        Test("narrate-keep", "");
        Sub("  ");
        Test("narrate-ended", "禁止入住");
        Aim(torn, 1.65f);
        Test("torn", "禁止入住");
        Aim(torn, 1.81f);
        Test("reading-too-far", "");
        Aim(pills, 1.36f);
        Test("bottle-too-far", "");
        Aim(pills, 1.22f);
        Test("bottle", "药瓶标签");
        Cursor.visible = true;
        Test("cursor-next-frame", "", .015f);
        Test("cursor-keep", "");
        Cursor.visible = false;
        Test("bottle-back", "药瓶标签");
        Time.timeScale = 0;
        Test("pause", "", .02f);
        Time.timeScale = 1;
        Test("resume", "药瓶标签");
        Sub("别忘了关门。");
        Test("bottle-narration", "");
        Sub("");
        Test("bottle-resume", "药瓶标签");
        Aim(null, 0);
        Test("look-away", "");
        Aim(notice, 1.8f);
        Test("read-edge", "禁止入住");
        var tv = Prop(Child(Child(null, "MAIN ROOM"), "interior"), "TV_static_mesh", "cabinet");
        tube = Child(tv, "TV_static_SCreen");
        var film = tube.AddComponent<VideoPlayer>();
        film.time = 1.6;
        var screen = tube.AddComponent<Renderer>();
        screen.bounds.center = new Vector3(0, 0, -1);
        Aim(tv, 4.52f);
        Test("tele-start", "");
        Test("tele-after-dwell", "快看", .62f, .115f);
        phone.activeInHierarchy = true;
        Test("tele-phone", "", .015f);
        phone.activeInHierarchy = false;
        Test("tele-short", "", .15f);
        Test("tele-resumes", "快看", .62f, .115f);
        Sub("原生旁白");
        Test("tele-narration", "", .015f);
        Sub("");
        Test("tele-sub-away", "");
        Test("tele-after-sub", "快看", .65f, .115f);
        panel.activeInHierarchy = true;
        Test("tele-dialog", "", .015f);
        panel.activeInHierarchy = false;
        Test("tele-dialog-away", "");
        Test("tele-after-dialog", "快看", .64f, .115f);
        screen.bounds.centreHit = false;
        Test("tele-away", "", .015f);
        screen.bounds.centreHit = true;
        Aim(tv, 5.1f);
        Test("tele-far", "");
        Test("tele-far-hold", "", .65f);
        Aim(notice, 1.65f);
        Test("read-restored", "禁止入住", .12f, .215f);
        Hello();
        Test("greeting", "喂……？", .025f, .215f);
        panel.activeInHierarchy = true;
        Cursor.visible = true;
        Test("greeting-dialog", "喂……？", .12f, .78f);
        Test("greeting-over", "", 1.4f);
        panel.activeInHierarchy = false;
        Cursor.visible = false;
        Test("restored-again", "禁止入住", .14f, .215f);
        Hello();
        Test("greet-then-switch", "喂……？", .014f);
        Init(scene == 2 ? 3 : 2, !useTMP, true);
        Test("scene-switch", "", .012f);
        Aim(pills, 1.21f);
        phone.activeInHierarchy = true;
        Test("switch-with-phone", "");
        phone.activeInHierarchy = false;
        Aim(null, 0);
        Test("no-hit", "");
    }
    static void Store()
    {
        Init(1, true);
        var pkg = Prop(Child(null, "MarketMisc"), "DogFood_2ujlf0 (2)", "none");
        bag = Child(pkg, "DogFood_2ujlf0 (3)");
        bag.AddComponent<Renderer>().sharedMaterial = new Material { name = "PetFood_2ujlf0" };
        Aim(pkg, 1.42f);
        Test("sweep", "");
        Test("dwell-short", "", .22f);
        Test("package", "PATPAT", .19f, .215f);
        phone.activeInHierarchy = true;
        Test("bag-phone", "", .011f);
        Test("bag-phone-keep", "");
        phone.activeInHierarchy = false;
        Test("bag-wait-again", "");
        Test("bag-return", "PATPAT", .4f);
        Sub("该给米洛买吃的了。");
        Test("bag-narrate", "");
        Sub("");
        Test("bag-narrate-end", "");
        Test("bag-read", "PATPAT", .42f);
        panel.activeInHierarchy = true;
        Test("bag-dialog", "");
        panel.activeInHierarchy = false;
        Test("dialog-closed", "");
        Test("bag-active", "PATPAT", .4f);
        Aim(pkg, 1.68f);
        Test("bag-far", "");
        Aim(pkg, 1.58f);
        Test("bag-closer", "");
        Test("bag-in-range", "PATPAT", .42f);
        bag.activeInHierarchy = false;
        Test("bag-hidden", "");
        bag.activeInHierarchy = true;
        pkg.layer = 11;
        Test("bag-carried", "");
        Test("bag-still-held", "", .46f);
    }
    static Action between;
    static void DirectChecks()
    {
        Init(2, true);
        var notice = Prop(null, "flyer", "Not approved for occupacy");
        var bottle = Prop(null, "LP", "Pills");
        var wall = Prop(null, "Wall", "Wood");
        var sc = SceneManager.Active;
        var roots = sc.roots;
        sc.roots = new GameObject[0];
        Aim(notice, 1.51f);
        Test("wait-for-ui", "");
        sc.roots = roots;
        Test("ui-appeared", "禁止入住");
        Aim(wall, .51f);
        Test("occluder", "", .014f);
        Aim(notice, 1.37f);
        Test("view-restored", "禁止入住");
        Aim(null, 0);
        Test("turn-away", "", .016f);
        Aim(bottle, 1.21f);
        Test("drawer", "药瓶标签");
        Aim(bottle, 1.35f);
        Test("withdraw", "", .015f);
        Aim(bottle, 1.21f);
        Test("drawer-near", "药瓶标签");
        bottle.GetComponent<Renderer>().enabled = false;
        Test("drawer-closed", "", .016f);
        bottle.GetComponent<Renderer>().enabled = true;
        between = delegate
        {
            Sub("头好痛……");
        };
        Test("sub-between", "");
        Sub("");
        Test("sub-gone", "药瓶标签");
        between = delegate
        {
            Aim(wall, .51f);
        };
        Test("occlusion-between", "");
        Aim(bottle, 1.1f);
        Test("reopen", "药瓶标签");
        between = delegate
        {
            phone.activeInHierarchy = true;
        };
        Test("phone-between", "");
        phone.activeInHierarchy = false;
        Test("phone-gone", "药瓶标签");
        between = delegate
        {
            panel.activeInHierarchy = true;
        };
        Test("dialog-between", "");
        panel.activeInHierarchy = false;
        Test("dialog-gone", "药瓶标签");
        between = delegate
        {
            Camera.main.enabled = false;
        };
        Test("camera-off", "");
        Camera.main.enabled = true;
        Test("camera-on", "药瓶标签");
        Test("paused-before", "药瓶标签");
        Time.timeScale = 0;
        Test("tap-pause", "", .009f);
        Time.timeScale = 1;
        Aim(wall, .55f);
        Test("tap-return", "", .008f);
        Aim(notice, 1.7f);
        Test("after-tap", "禁止入住");
        sc.isLoaded = false;
        Test("unload", "", .016f);
        Init(3, true, true);
        var newBottle = Prop(null, "Pills", "Pills");
        Aim(newBottle, 1.11f);
        Test("new-scene", "药瓶标签");
        phone.activeInHierarchy = true;
        Test("new-phone", "", .018f);
        phone.activeInHierarchy = false;
        Test("new-phone-closed", "药瓶标签");
        Hello();
        panel.activeInHierarchy = true;
        Cursor.visible = true;
        Test("voice-again", "喂……？", .06f, .78f);
        Test("voice-ended", "", 1.4f);
        panel.activeInHierarchy = false;
        Cursor.visible = false;
        Test("voice-to-bottle", "药瓶标签", .16f, .215f);
        var before = Physics.rays;
        int rootsBefore = SceneManager.Active.reads;
        Aim(null, 0);
        for (int i = 0; i < 120; i++)
        {
            Time.unscaledTime = tick += .016f;
            current.Update();
            current.LateUpdate();
        }
        int probes = Physics.rays - before, finds = SceneManager.Active.reads - rootsBefore;
        Console.WriteLine("IDLE\t" + probes + "\t" + finds);
        if (probes > 22 || finds > 1)
        {
            Console.WriteLine("Excess idle work");
            fails++;
        }
    }
    static GameObject Bag(int id)
    {
        var obj = Prop(Child(null, "MarketMisc"), "DogFood_2ujlf0 (" + id + ")", "none");
        var label = Child(obj, "DogFood_2ujlf0 (3)");
        label.AddComponent<Renderer>().sharedMaterial = new Material { name = "PetFood_2ujlf0" };
        return obj;
    }
    static void SameText()
    {
        Init(1, true);
        var a = Bag(1);
        var b = Bag(2);
        var shelf = Prop(null, "Market", "other");
        Aim(a, 1.36f);
        Test("bag1-start", "");
        Test("bag1-wait", "", .27f);
        Aim(b, 1.4f);
        Test("bag2-sweep", "", .105f);
        Test("bag2-ready", "PATPAT", .385f, .215f);
        Aim(a, 1.45f);
        Test("bag2-to-1", "", .017f);
        Test("bag1-return", "");
        Aim(shelf, .44f);
        Test("bag1-obstructed", "", .025f);
        Aim(a, 1.45f);
        Test("bag1-start-again", "", .32f);
        Test("bag1-held", "PATPAT", .411f, .215f);
        Cursor.visible = true;
        Test("tap-cursor", "", .009f);
        Cursor.visible = false;
        Test("cursor-gone", "", .012f);
        Test("bag1-refocus", "");
        Test("bag1-read-again", "PATPAT", .43f);
    }
}
}
