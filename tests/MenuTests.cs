using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Magius
{
public sealed partial class Clues
{
    static TMP_Dropdown LanguageMenu(GameObject panel)
    {
        var menu = Child(panel, "Language");
        var sel = menu.AddComponent<TMP_Dropdown>();
        foreach (var name in new[] { "English", "German", "Portuguese", "Spanish", "French", "Portuguese (BR)" })
            sel.options.Add(new TMP_Dropdown.Item { text = name });
        sel.captionText = Child(menu, "Label").AddComponent<TMP_Text>();
        sel.RefreshShownValue();
        return sel;
    }
    static void CheckExistingMenu()
    {
        int n = 0, bad = 0;
        Action<bool> check = ok => { n++; if (!ok) bad++; };
        for (int i = 1; i <= locales.Length; i++)
        {
            Init(0, true);
            Pick("en");
            var root = Child(null, "Canvas");
            var main = Child(root, "main menu buttons panel");
            var sel = LanguageMenu(main);
            var heading = Child(main, "Localization by").AddComponent<TMP_Text>();
            heading.text = Chinese.Modern(heading, "Localization By:");
            var options = Child(root, "Options Panel");
            var quality = Child(Child(options, "Quality Slider"), "Quality Text").AddComponent<Text>();
            var texture = Child(Child(options, "texture"), "text").AddComponent<Text>();
            var aa = Child(Child(options, "AA"), "text").AddComponent<Text>();
            var window = Child(Child(options, "Windowed"), "Label").AddComponent<Text>();
            var native = Child(main, "Credits").AddComponent<Text>();
            var unrelated = Child(Child(root, "Another Panel"), "Quality Text").AddComponent<Text>();
            quality.text = Chinese.Legacy(quality, "Ultra");
            aa.text = Chinese.Legacy(aa, "AA: Off");
            texture.text = Chinese.Legacy(texture, "Texture Full Res");
            window.text = Chinese.Legacy(window, "Windowed");
            unrelated.text = Chinese.Legacy(unrelated, "Ultra");
            check(quality.text == "极高" && heading.text == "本地化：" && window.text == "窗口模式");
            sel.value = i;
            sel.RefreshShownValue(); // Title setter precedes the locale notification.
            current.LateUpdate();
            check(sel.captionText.text == Chinese.Map(sel.options[i].text) && sel.refreshes == 2);
            Pick(locales[i - 1]);
            native.text = Chinese.Legacy(native, "Credits");
            current.LateUpdate();
            check(sel.captionText.text == sel.options[i].text && sel.value == i);
            check(quality.text == "Ultra" && aa.text == "AA: Off" && texture.text == "Texture Full Res");
            check(heading.text == "Localization By:" && window.text == "Windowed");
            check(unrelated.text == "极高");
            quality.text = Chinese.Legacy(quality, "Very Low");
            aa.text = Chinese.Legacy(aa, "4x Multi Sampling");
            texture.text = Chinese.Legacy(texture, "Texture Half Res");
            check(aa.text == "4x Multi Sampling" && quality.text == "Very Low");
            sel.value = 0;
            sel.RefreshShownValue();
            Pick("en");
            current.LateUpdate();
            check(quality.text == "极低" && aa.text == "4x MSAA" && texture.text == "纹理：1/2 分辨率");
            check(native.text == "Credits"); // Owned by the native locale event, not by us.
            check(heading.text == "本地化：" && sel.captionText.text == "简体中文" && sel.value == 0);
            texture.text = Chinese.Legacy(texture, "Texture Quarter Res"); // late coroutine write
            check(texture.text == "纹理：1/4 分辨率");
            aa.text = Chinese.Legacy(aa, aa.text); // on re-enable, recover original, not "4x MSAA"
            window.text = "other writer";
            Pick("de");
            current.LateUpdate();
            check(aa.text == "4x Multi Sampling" && texture.text == "Texture Quarter Res");
            check(window.text == "other writer");
            int before = sel.refreshes;
            current.LateUpdate();
            Pick("fr");
            current.LateUpdate();
            check(sel.refreshes == before);
            Init(1, true, true);
            Pick("en");
            current.LateUpdate();
            check(quality.text == "Very Low" && sel.refreshes == before);
        }
        Console.WriteLine("EXISTING-MENU\t" + n + "\t" + bad);
        fails += bad;
    }
}
}
