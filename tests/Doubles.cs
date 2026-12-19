// Minimal stand-ins for offline logic tests. No game or loader binaries required.
using System;
using UnityEngine;
using Unity.Collections;
namespace BepInEx
{
    public class BaseUnityPlugin { protected Log Logger = new(); }
    public class Log { public void LogInfo(string s) { } public void LogWarning(string s) { } }
    public class BepInPlugin : Attribute { public BepInPlugin(string id, string name, string version) { } }
}
namespace HarmonyLib
{
    class HarmonyMethod { public HarmonyMethod(Type t, string name) { } }
    class AccessTools { public static string Method(Type type, string name) => name; }
    class Harmony
    {
        public string Id;
        public static int Count;
        public static Harmony Conflict;
        public string[] Owners => new[] { Id };
        public Harmony(string id) => Id = id;
        public static Harmony GetPatchInfo(string name) => Conflict;
        public void Patch(string method, HarmonyMethod prefix = null, HarmonyMethod postfix = null, HarmonyMethod finalizer = null) => Count++;
        public void UnpatchSelf() => Count = 0;
    }
}
namespace Unity.Collections
{
    class NativeArray<T>(int size)
    {
        T[] data = new T[size];
        public int Length => data.Length;
        public T this[int i] { get => data[i]; set => data[i] = value; }
    }
}
namespace UnityEngine
{
    class Obj
    {
        public static implicit operator bool(Obj o) => o != null;
        public int GetInstanceID() => 1;
        public Transform transform = new();
    }
    class Transform
    {
        public string name;
        public Transform parent;
        public Vector3 position = default;
    }
    record struct Vector3(float x, float y, float z)
    {
        public static Vector3 operator -(Vector3 a, Vector3 b) => new(a.x - b.x, a.y - b.y, a.z - b.z);
    }
    record struct Vector2(float x, float y)
    {
        public static float Distance(Vector2 a, Vector2 b) => MathF.Sqrt((a.x - b.x) * (a.x - b.x) + (a.y - b.y) * (a.y - b.y));
        public static Vector2 zero => default;
    }
    class Texture2D : Obj
    {
        public int width = 65, height = 65;
        NativeArray<uint> data = new(5590);
        public NativeArray<uint> GetRawTextureData<T>() => data;
    }
    static class Mathf
    {
        public static int FloorToInt(float x) => (int)MathF.Floor(x);
        public static int CeilToInt(float x) => (int)MathF.Ceiling(x);
        public static float Pow(float x, float y) => MathF.Pow(x, y);
        public static float Clamp(float x, float a, float b) => Math.Clamp(x, a, b);
    }
    class Debug { public static void LogWarning(string s) => throw new Exception(s); }
}
class DUtils { public static float Lerp(float a, float b, float f) => a + (b - a) * f; }
class Heightmap : Obj { public bool IsDistantLod = false; }
class TerrainModifier : Obj { public enum PaintType { Dirt } }
class Version { public static string Build = "1.0.32"; public static string GetVersionString(bool b) => Build; }
class Player : Obj { public static Player m_localPlayer = new(); }
class ZRpc {}
class ZNet : Obj
{
    public static ZNet instance = new();
    public static object World = new();
    public static bool IsSinglePlayer = true;
    public static bool Server = true;
    public static ZRpc Rpc;
    public ZRpc GetServerRPC() => Rpc;
    public bool IsServer() => Server;
    public static int Peers;
    public int GetPeerConnections() => Peers;
}
