// Narrow UI test doubles only: no game assemblies, native Unity runtime, graphics or device input.
using System;
using System.Collections.Generic;
namespace UnityEngine
{
public class Object
{
    public HideFlags hideFlags;
    public static implicit operator bool(Object obj)
    {
        return obj != null;
    }
    protected static void DontDestroyOnLoad(Object obj)
    {
    }
    protected static void Destroy(Object obj)
    {
    }
}
public class Component : Object
{
    public Component GetComponent(string t)
    {
        return null;
    }
    public T GetComponentInParent<T>()
        where T : Component
    {
        for (var a = transform; a; a = a.parent)
        {
            var c = a.GetComponent<T>();
            if (c)
                return c;
        }
        return null;
    }
    public GameObject gameObject;
    public string name
    {
        get {
            return gameObject.name;
        }
    }
    public Transform transform
    {
        get {
            return gameObject.transform;
        }
    }
    public T GetComponent<T>()
        where T : Component
    {
        return gameObject.GetComponent<T>();
    }
}
public class Behaviour : Component
{
    public bool enabled = true;
    public bool isActiveAndEnabled
    {
        get {
            return gameObject.activeInHierarchy && enabled;
        }
    }
}
public class MonoBehaviour : Behaviour
{
}
public class Transform : Component
{
    public Vector3 position;
    public Transform parent;
    public bool IsChildOf(Transform parentTr)
    {
        for (Transform tr = this; tr; tr = tr.parent)
            if (tr == parentTr)
                return true;
        return false;
    }
    Dictionary<string, Transform> nodes = new Dictionary<string, Transform>();
    List<Transform> children = new List<Transform>();
    public int childCount { get { return children.Count; } }
    public Transform GetChild(int index){return children[index];}
    public void SetParent(Transform root, bool world = false)
    {
        if(parent){
            parent.children.Remove(this);
            parent.nodes.Remove(name);
        }
        parent = root;
        if(root){
            root.children.Add(this);
            root.nodes[name] = this;
        }
    }
    public Transform Find(string path)
    {
        Transform obj = this;
        foreach (string token in path.Split('/'))
            if (!obj.nodes.TryGetValue(token, out obj))
                return null;
        return obj;
    }
}
public struct Rect
{
    public float width, height;
}
public struct Quaternion
{
    public static Vector3 operator *(Quaternion q, Vector3 v)
    {
        return v;
    }
}
public class RectTransform : Transform
{
    public Vector2 pivot = new Vector2(.5f, .5f);
    public Vector3 localScale = new Vector3(1, 1, 1);
    public Rect rect = new Rect { width = 100, height = 23 };
    public Quaternion localRotation;
    public enum Axis
    {
        Vertical
    }
    public void SetSizeWithCurrentAnchors(Axis axis, float h)
    {
        rect.height = h;
    }
    public Vector2 anchorMin, anchorMax, anchoredPosition, sizeDelta;
}
public class GameObject : Object
{
    public string name;
    public int layer;
    public string tag="Untagged";
    public bool activeInHierarchy = true;
    public SceneManagement.Scene scene = SceneManagement.SceneManager.GetActiveScene();
    public Transform transform;
    Dictionary<Type, Component> nodes = new Dictionary<Type, Component>();
    public GameObject(string n, params Type[] ignored)
    {
        name = n;
        transform = AddComponent<RectTransform>();
    }
    public T GetComponent<T>()
        where T : Component
    {
        Component obj;
        return nodes.TryGetValue(typeof(T), out obj) ? (T)obj : null;
    }
    public T AddComponent<T>()
        where T : Component, new()
    {
        var v = new T();
        v.gameObject = this;
        nodes[typeof(T)] = v;
        return v;
    }
}
public struct Vector2
{
    public float x, y;
    public Vector2(float xx, float yy)
    {
        x = xx;
        y = yy;
    }
    public static Vector2 zero;
    public static Vector2 up = new Vector2(0, 1);
    public static Vector2 operator *(Vector2 v, float f)
    {
        return new Vector2(v.x * f, v.y * f);
    }
    public static Vector2 operator +(Vector2 v, Vector2 t)
    {
        return new Vector2(v.x + t.x, v.y + t.y);
    }
    public static Vector2 operator -(Vector2 v, Vector2 t)
    {
        return new Vector2(v.x - t.x, v.y - t.y);
    }
    public static bool operator ==(Vector2 v, Vector2 t)
    {
        return v.x == t.x && v.y == t.y;
    }
    public static bool operator !=(Vector2 v, Vector2 t)
    {
        return !(v == t);
    }
    public override bool Equals(object t)
    {
        return t is Vector2 && this == (Vector2)t;
    }
    public override int GetHashCode()
    {
        return x.GetHashCode() ^ y.GetHashCode();
    }
}
public struct Vector3
{
    public float x, y, z;
    public Vector3(float X, float Y, float Z)
    {
        x = X;
        y = Y;
        z = Z;
    }
    public static Vector3 operator -(Vector3 a, Vector3 b)
    {
        return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z);
    }
    public static Vector3 operator -(Vector3 v)
    {
        return new Vector3(-v.x, -v.y, -v.z);
    }
    public Vector3 normalized
    {
        get {
            float t = (float)Math.Sqrt(x * x + y * y + z * z);
            return new Vector3(x / t, y / t, z / t);
        }
    }
    public static Vector3 up = new Vector3(0, 1, 0);
    public static Vector3 operator *(Vector3 v, float f)
    {
        return new Vector3(v.x * f, v.y * f, v.z * f);
    }
    public static float Dot(Vector3 a, Vector3 b)
    {
        return a.x * b.x + a.y * b.y + a.z * b.z;
    }
}
public struct Color
{
    public Color(float a, float b, float c, float d)
    {
    }
}
public struct Ray
{
    public Vector3 direction;
}
public class Bounds
{
    public Vector3 center;
    public bool centreHit = true;
    public bool IntersectRay(Ray ignored)
    {
        return centreHit;
    }
}
public class Collider : Component
{
    public Bounds bounds = new Bounds();
}
public class Material : Object
{
    public string name;
}
public class Renderer : Behaviour
{
    public Bounds bounds = new Bounds();
    public Material sharedMaterial;
}
public class Camera : Behaviour
{
    public static Camera main;
    public static Camera[] allCameras
    {
        get {
            return main ? new[] { main } : new Camera[0];
        }
    }
    public Object targetTexture;
    public int cullingMask = 1;
    public Ray ViewportPointToRay(Vector3 centre)
    {
        return new Ray { direction = new Vector3(0, 0, 1) };
    }
}
public enum QueryTriggerInteraction
{
    Ignore
}
public struct RaycastHit
{
    public Collider collider;
    public float distance;
}
public static class Physics
{
    public const int DefaultRaycastLayers = 1;
    public static RaycastHit next;
    public static int rays;
    public static bool Raycast(Ray r, out RaycastHit hit, float limit, int mask, QueryTriggerInteraction trigger)
    {
        rays++;
        hit = next;
        return hit.collider && hit.distance <= limit;
    }
}
public static class Time
{
    public static float unscaledTime, timeScale = 1;
}
public static class Cursor
{
    public static bool visible;
}
public static class Screen
{
    public static int width = 1600, height = 900;
}
public static class Mathf
{
    public static float Clamp(float x, float lo, float hi)
    {
        return Math.Max(lo, Math.Min(hi, x));
    }
    public static int RoundToInt(float x)
    {
        return (int)Math.Round(x);
    }
    public static int Clamp(int x, int a, int b)
    {
        return Math.Max(a, Math.Min(x, b));
    }
    public static float Min(float a, float b)
    {
        return Math.Min(a, b);
    }
    public static int Max(int a, int b)
    {
        return Math.Max(a, b);
    }
    public static float Ceil(float a)
    {
        return (float)Math.Ceiling(a);
    }
}
public enum RenderMode
{
    ScreenSpaceOverlay
}
public enum TextAnchor
{
    MiddleCenter
}
public enum HorizontalWrapMode
{
    Wrap
}
public enum VerticalWrapMode
{
    Overflow,
    Truncate
}
public class Canvas : Behaviour
{
    public Canvas rootCanvas
    {
        get {
            return this;
        }
    }
    public Camera worldCamera;
    public int sortingOrder;
    public RenderMode renderMode;
}
public class Font : Object
{
    public string name = "fixture";
    public bool HasCharacter(char c)
    {
        return true;
    }
    public static Font CreateDynamicFontFromOSFont(string[] list, int n)
    {
        return new Font();
    }
}
public enum HideFlags
{
    HideAndDontSave
}
public static class Resources
{
    public static T Load<T>(string s)
        where T : new()
    {
        return new T();
    }
}
public static class Application
{
    public static bool isPlaying = true;
}
public static class Debug
{
    public static void Log(string s)
    {
    }
    public static void LogError(string s)
    {
        throw new Exception(s);
    }
}
}
namespace UnityEngine.UI
{
public class Image : Behaviour
{
    public Color color;
    public bool raycastTarget;
    public RectTransform rectTransform
    {
        get {
            return (RectTransform)transform;
        }
    }
}
public class CanvasScaler : Behaviour
{
    public enum ScaleMode
    {
        ScaleWithScreenSize,
        ConstantPhysicalSize
    }
    public enum ScreenMatchMode
    {
        MatchWidthOrHeight,
        Expand
    }
    public ScaleMode uiScaleMode;
    public ScreenMatchMode screenMatchMode;
    public Vector2 referenceResolution;
    public float matchWidthOrHeight;
}
public struct Settings
{
    public bool resizeTextForBestFit;
}
public class Generator
{
    public Func<string, float> Measure;
    public float GetPreferredWidth(string t, Settings s)
    {
        if (Measure == null)
            throw new NotSupportedException();
        return Measure(t);
    }
}
public class Text : Image
{
    public Settings GetGenerationSettings(Vector2 s)
    {
        return new Settings();
    }
    public int resizeTextMaxSize, resizeTextMinSize;
    public float pixelsPerUnit = 1;
    public bool resizeTextForBestFit;
    public Generator cachedTextGeneratorForLayout;
    public string text = "";
    public Font font;
    public TextAnchor alignment;
    public int fontSize;
    public HorizontalWrapMode horizontalOverflow;
    public VerticalWrapMode verticalOverflow;
    public float preferredHeight
    {
        get {
            return fontSize;
        }
    }
}
}
namespace UnityEngine.SceneManagement
{
public class Scene
{
    public int handle, buildIndex;
    public bool isLoaded = true;
    public GameObject[] roots;
    public int reads;
    public GameObject[] GetRootGameObjects()
    {
        reads++;
        return roots;
    }
}
public static class SceneManager
{
    public static Scene Active;
    public static Scene GetActiveScene()
    {
        return Active;
    }
}
}
namespace UnityEngine.Video
{
public class VideoPlayer : Behaviour
{
    public double time;
    public bool isPlaying = true, isPrepared = true;
    public long frame = 50;
    public VideoClip clip = new VideoClip();
}
public class VideoClip : Object
{
    public string name = "superman fixed";
    public int width = 636, height = 480;
    public long frameCount = 18244;
}
}

namespace UnityEngine.TextCore.LowLevel
{
public enum GlyphRenderMode
{
    SDFAA
}
}
namespace TMPro
{
using UnityEngine;
public enum TextAlignmentOptions
{
    TopLeft,
    MidlineLeft,
    BottomLeft
}
public enum TextOverflowModes
{
    Overflow,
    Truncate
}
public enum AtlasPopulationMode
{
    Dynamic
}
public class TMP_FontAsset : UnityEngine.Object
{
    public Material material = new Material();
    public string name;
    public UnityEngine.Object atlasTexture = new UnityEngine.Object();
    public List<TMP_FontAsset> fallbackFontAssetTable;
    public static TMP_FontAsset CreateFontAsset(Font f, int aa, int cc, UnityEngine.TextCore.LowLevel.GlyphRenderMode g,
                                                int x, int y, AtlasPopulationMode mode, bool d)
    {
        return new TMP_FontAsset();
    }
}
public static class TMP_Settings
{
    public static List<TMP_FontAsset> fallbackFontAssets = new List<TMP_FontAsset>();
}
public class TMP_Dropdown : Behaviour
{
    public class Item
    {
        public string text;
        public Material image;
    }
    public List<Item> options = new List<Item>();
    public int value, refreshes, commits, silent;
    public bool IsExpanded;
    public void SetValueWithoutNotify(int index)
    {
        if(index==value || options.Count==0)return;
        value=index;
        silent++;
        RefreshShownValue();
    }
    public TMP_Text captionText;
    public void RefreshShownValue()
    {
        refreshes++;
        if (captionText)
            captionText.text = Magius.Chinese.Modern(captionText, options[value].text);
    }
}
public class TMP_Text : Behaviour
{
    public string text = "";
    public float fontSize = 16, fontSizeMax, fontSizeMin;
    public bool enableAutoSizing;
    public TextOverflowModes overflowMode;
    public TextAlignmentOptions alignment;
    public TMP_FontAsset font = new TMP_FontAsset();
    public Material fontSharedMaterial;
    public Canvas canvas;
    public RectTransform rectTransform
    {
        get {
            return (RectTransform)transform;
        }
    }
}
}
namespace UnityEngine.Audio
{
public class AudioMixer : Object
{
    public float gain;
    public bool readable=true;
    public bool GetFloat(string name,out float value)
    {
        value=gain;
        return name=="Master" && readable;
    }
}
public class AudioMixerGroup : Object
{
    public AudioMixer audioMixer=new AudioMixer();
}
}
namespace UnityEngine
{
public class CanvasRenderer : Component
{
    public float alpha;
    public float GetAlpha(){return alpha;}
}
public class BoxCollider : Collider {public bool enabled=true;}
public class AudioClip : Object
{
    public string name="TV Sound";
    public float length=41.99998f;
    public int channels=2, frequency=48000, samples=2015999;
}
public class AudioSource : Behaviour
{
    public AudioClip clip=new AudioClip();
    public Audio.AudioMixerGroup outputAudioMixerGroup=new Audio.AudioMixerGroup();
    public bool mute, isVirtual, loop=true, isPlaying=true;
    public float volume=.688f, pitch=1;
    public int timeSamples;
}
public class AudioListener : Behaviour
{
    public static bool pause;
    public static float volume=1;
}
}
