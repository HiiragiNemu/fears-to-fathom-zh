using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;
using TMPro;
namespace Magius
{
public sealed partial class Clues
{
    static string[] locales = { "de", "pt", "es", "fr", "pt-br" };
    static void Pick(string code)
    {
        DisplayLanguage.Changed(code);
    }
    static void ValidateMenu()
    {
        string[] names = { "English", "German", "Portuguese", "Spanish", "French", "Portuguese (BR)" };
        string[] zh = { "简体中文", "德语", "葡萄牙语", "西班牙语", "法语", "葡萄牙语（巴西）" };
        int hits = 0, mismatches = 0;
        Init(0, true);
        var menu = Child(null, "Language");
        var sel = menu.AddComponent<TMP_Dropdown>();
        for (int i = 0; i < names.Length; i++)
            sel.options.Add(
                new TMP_Dropdown.Item { text = names[i],
                                        image = new Material { name = i == 0 ? "icons8-usa-test" : "flag" + i } });
        var option = Child(menu, "Item Label").AddComponent<TMP_Text>();
        var caption = Child(menu, "Label").AddComponent<TMP_Text>();
        var wrong = Child(Child(null, "Other"), "Label").AddComponent<TMP_Text>();
        foreach (var target in new[] { "en", "de", "pt", "es", "fr", "pt-br", "en" })
        {
            Pick(target);
            bool chinese = target == "en";
            for (int i = 0; i < names.Length; i++)
            {
                sel.value = i; // Caption preview without notifying the locale system.
                foreach (var t in new[] { caption, option })
                {
                    string a = Chinese.Modern(t, names[i]);
                    string e = chinese || i == 0 ? zh[i] : names[i];
                    if (a != e)
                        mismatches++;
                    hits++;
                }
                if (Chinese.Map("No Service") != (chinese ? "无服务" : "No Service"))
                    mismatches++;
                hits++;
                if (i > 0 && (!sel.options[i].image || sel.options[i].image.name != "flag" + i))
                    throw new Exception("flag changed");
            }
            if (sel.options[0].image != null)
                throw new Exception("incorrect flag");
            if (Chinese.Modern(wrong, "English") != (chinese ? "简体中文" : "English"))
                mismatches++;
            hits++;
        }
        Console.WriteLine("MENU\t" + hits + "\t" + mismatches);
        fails += mismatches;
    }
    static void Machines()
    {
        const string prefix = "<font=Electronic Highway Sign SDF><mark=#00000090>", tail = "</mark>";
        int n = 0, problems = 0;
        Init(2, true);
        foreach (bool coffee in new[] { true, false })
        {
            var root = Child(null, coffee ? "Vending Machine Coffee UI" : "Vending Machine UI");
            var panel = Child(Child(root, "Vending Canvas [LOGIC]"), "RIGHT PANEL");
            var price = Child(panel, "PRICE").AddComponent<TMP_Text>();
            var take = Child(panel, "CONSUME").AddComponent<TMP_Text>();
            var product = Child(panel, "NAME").AddComponent<TMP_Text>();
            foreach (var locale in locales)
                foreach (var code in new[] { locale, "en" })
                {
                    Pick(code);
                    bool cn = code == "en";
                    foreach (string line in new[] { "$--", "$0.99", "$2.5", "PROCESSING...", "COLLECT YOUR ITEM",
                                                    "$1.19" })
                    {
                        string expected = line;
                        if (cn && line == "PROCESSING...")
                            expected = coffee ? "正在制作……" : "正在出货……";
                        if (cn && line == "COLLECT YOUR ITEM")
                            expected = coffee ? "请取饮品" : "请取走商品";
                        var actual = Chinese.Modern(price, prefix + Chinese.Map(line) + tail);
                        if (actual != prefix + expected + tail || actual != Chinese.Modern(price, actual))
                            problems++;
                        n++;
                    }
                    if (Chinese.Modern(take, Chinese.Map("[CONSUME]")) !=
                        (cn ? (coffee ? "[喝下]" : "[使用]") : "[CONSUME]"))
                        problems++;
                    if (Chinese.Modern(product, "Cola") != (cn ? "可乐" : "Cola"))
                        problems++;
                    n += 2;
                }
        }
        Console.WriteLine("VENDING\t" + n + "\t" + problems);
        fails += problems;
    }
    static void SwitchClues()
    {
        int oldFailures = fails, oldCount = count;
        foreach (string code in locales)
        {
            Init(2, true);
            var sign = Prop(null, "flyer", "Not approved for occupacy");
            var box = Prop(null, "Pills", "Pills");
            Aim(sign, 1.36f);
            Test(code + "-read", "禁止入住");
            Pick(code);
            Test(code + "-cut-label", "", .01f);
            Aim(box, 1.1f);
            Test(code + "-foreign-bottle", "");
            Hello();
            Test(code + "-no-greeting", "");
            Pick("en");
            Test(code + "-back", "药瓶标签", 1.5f);
            Hello();
            Test(code + "-hello", "喂……？", .025f);
            Pick(code);
            Test(code + "-interrupt-voice", "", .01f);
            Pick("en");
            Test(code + "-no-voice-replay", "药瓶标签", .16f);
            var tv = Prop(Child(Child(null, "MAIN ROOM"), "interior"), "TV_static_mesh", "cabinet");
            var glass = Child(tv, "TV_static_SCreen");
            var film = glass.AddComponent<VideoPlayer>();
            film.time = 1.6;
            glass.AddComponent<Renderer>().bounds.center = new Vector3(0, 0, -1);
            Aim(tv, 4.52f);
            Test(code + "-look-tv", "", 1.6f);
            Test(code + "-tv", "快看", .64f, .115f);
            Pick(code);
            Test(code + "-cut-tv", "", .015f);
            Test(code + "-stay-off", "", .92f);
            Pick("en");
            Test(code + "-return-dwell", "");
            Test(code + "-return-tv", "快看", .64f, .115f);
            Init(1, true);
            var pkg = Bag(2);
            Aim(pkg, 1.43f);
            Test(code + "-start-bag", "");
            Pick(code);
            Test(code + "-foreign-bag", "", .4f);
            Pick("en");
            Test(code + "-reacquire", "", .16f);
            Test(code + "-bag", "PATPAT", .4f);
            Pick(code);
            Pick("en");
            Test(code + "-between-frames", "", .15f);
        }
        Console.WriteLine("SWITCH\t" + (count - oldCount) + "\t" + (fails - oldFailures));
    }
    static void LegacyAndDialog()
    {
        int n = 0, bad = 0;
        Init(2, true);
        var label = Child(null, "Sender").AddComponent<Text>();
        var prompt = Child(null, "Player").AddComponent<TMP_Text>();
        const string source = "<font=dogicapixelbold SDF><mark=#00000090>Okay</mark>";
        const string body = "<font=dogicapixelbold SDF><mark=#00000090>好。</mark>";
        foreach (var mode in locales)
            foreach (var code in new[] { mode, "en" })
            {
                Pick(code);
                bool en = code == "en";
                if (Chinese.Legacy(label, "Aydan") != (en ? "艾丹" : "Aydan"))
                    bad++;
                if (Chinese.Modern(prompt, source) != (en ? body : source))
                    bad++;
                if (Chinese.CarrySkip(true, false, body) == en)
                    bad++;
                if (!Chinese.CarrySkip(true, true, body))
                    bad++;
                if (Chinese.Map("TV") != "TV" || Chinese.Map("OK") != "OK")
                    bad++;
                n += 5;
            }
        Console.WriteLine("TEXT\t" + n + "\t" + bad);
        fails += bad;
    }
    // Inject only an advance measurement, not a Unity font. Check both edges
    // of the chat and repeat layout at a different canvas scale.
    static void CheckWord()
    {
        int n = 0, bad = 0;
        foreach (int scene in new[] { 1, 2, 3 })
        foreach (string code in new[] { "en", "de", "pt", "es", "fr", "pt-br" })
        foreach (bool sender in new[] { true, false })
        foreach (string source in new[] { "discord", "Discord", "OK", "TV" })
        {
            Init(scene, true);
            Pick(code);
            var row = Child(null, sender ? "Sender1Lines (1)" : "Player1Line (5)");
            ((RectTransform)row.transform).rect = new Rect { width = 335.53f, height = 36 };
            var bubble = (RectTransform)Child(row, "Chat").transform;
            bubble.anchorMin = new Vector2(sender ? 0 : 1, 0);
            bubble.anchorMax = new Vector2(bubble.anchorMin.x, 1);
            float start = sender ? 70.9276f : 71.6693f;
            bubble.sizeDelta = new Vector2(start, 0);
            bubble.anchoredPosition = new Vector2(sender ? 35.4688f : -35.8147f, 0);
            float side = bubble.pivot.x - bubble.anchorMin.x;
            float edge = bubble.anchoredPosition.x - side * start;
            var text = Child(bubble.gameObject, "Text").AddComponent<Text>();
            text.rectTransform.anchorMin = Vector2.zero;
            text.rectTransform.anchorMax = new Vector2(1, 1);
            text.rectTransform.sizeDelta = new Vector2(-24, 0);
            var face = text.font = new Font();
            text.fontSize = 13;
            text.cachedTextGeneratorForLayout = new Generator {
                Measure = word => word == "Discord" ? 47 * text.pixelsPerUnit : 0
            };
            bool en = code == "en";
            string expected = en && source == "discord" ? "Discord" : source;
            bool grow = en && expected == "Discord" && sender && scene >= 2;
            foreach (float scale in new[] { 1f, 2f, .75f })
            {
                text.pixelsPerUnit = scale;
                text.text = Chinese.Legacy(text, source);
                float leftOrRight = bubble.anchoredPosition.x - side * bubble.sizeDelta.x;
                if (text.text != expected || text.font != face || text.fontSize != 13 ||
                    Math.Abs(bubble.sizeDelta.x - (grow ? 76f : start)) > .001f ||
                    Math.Abs(leftOrRight - edge) > .001f || bubble.anchoredPosition.y != 0 ||
                    bubble.sizeDelta.y != 0 || text.resizeTextForBestFit)
                    bad++;
                n++;
            }
        }
        Pick("en");
        Console.WriteLine("WORD-FIT\t" + n + "\t" + bad);
        fails += bad;
    }
    static void CheckNotice()
    {
        int n = 0, bad = 0;
        Init(2, true);
        var flyer = Prop(null, "flyer", "Not approved for occupacy");
        Aim(flyer, 1f);
        string text = Read(Physics.next);
        foreach (int w in new[] { 640, 568, 512, 480, 640 })
        {
            Screen.width = w;
            Screen.height = w == 640 ? 480 : 360;
            current.Present(text);
            var front = current.label;
            float plateWidth = current.plate.rectTransform.sizeDelta.x;
            if (front.fontSize != 15 || front.text != text ||
                front.rectTransform.sizeDelta.x < 29 * front.fontSize ||
                plateWidth > w - 2 * front.fontSize || plateWidth < front.rectTransform.sizeDelta.x)
                bad++;
            n++;
        }
        Screen.width = 1600;
        Screen.height = 900;
        Console.WriteLine("NOTICE-FIT\t" + n + "\t" + bad);
        fails += bad;
    }
    public static int RunSuite()
    {
        Console.OutputEncoding = new System.Text.UTF8Encoding(false);
        Store();
        Room(2, true);
        Room(3, false);
        DirectChecks();
        SameText();
        Console.WriteLine("OVERLAY\t" + count + "\t" + fails);
        ValidateMenu();
        Machines();
        SwitchClues();
        LegacyAndDialog();
        CheckWord();
        CheckNotice();
        CheckExistingMenu();
        if (count != 249)
            throw new Exception("Test count changed");
        CheckHall();
        CheckReentry();
        CheckCuts();
        CheckWorldSigns();
        CarryingHints();
        RoadMessageTests();
        Console.WriteLine("TOTAL-FAIL\t" + fails);
        return fails == 0 ? 0 : 1;
    }
}
}
class Run
{
    static int Main()
    {
        return Magius.Clues.RunSuite();
    }
}
