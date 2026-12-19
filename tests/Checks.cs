using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using TerrainFlow;

static class Checks
{
    static int count;
    static void Check(bool ok, string label)
    {
        if (!ok) throw new Exception(label);
        count++;
    }
    static object Call(Type t, string name, params object[] args) =>
        t.GetMethod(name, BindingFlags.NonPublic | BindingFlags.Static).Invoke(null, args);
    static void Tick(Plugin plugin) => typeof(Plugin).GetMethod("LateUpdate", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(plugin, null);
    static void Main()
    {
        Version.Build = "1.0.33";
        Tick(new Plugin());
        Check(Harmony.Count == 0, "version");
        Version.Build = "1.0.32";
        Harmony.Conflict = new("other");
        Tick(new Plugin());
        Check(Harmony.Count == 0, "conflict");
        Harmony.Conflict = null;
        Plugin plugin = new();
        ZNet.IsSinglePlayer = false;
        Tick(plugin);
        Check(Harmony.Count == 0, "listen host");
        ZNet.IsSinglePlayer = true;
        Tick(plugin);
        Tick(plugin);
        Check(Harmony.Count == 3, "once");
        var mod = new TerrainModifier();
        Call(typeof(Paint), "Enter", mod);
        Check(!Paint.InDisc, "ordinary terrain");
        mod.transform.parent = new Transform { name = "DevGround1(Clone)" };
        Call(typeof(Paint), "Enter", mod);
        Check(Paint.InDisc, "scope");
        var map = new Heightmap();
        var tex = new Texture2D();
        var pixels = tex.GetRawTextureData<uint>();
        var heights = Enumerable.Repeat(0f, 4225).ToList();
        object[] args = { map, new Vector3(0, 0, 0), 2f, TerrainModifier.PaintType.Dirt, false, false, 1f, tex, heights, 64, 1f, null };
        bool Native() => (bool)Call(typeof(Paint), "Before", args);
        const int mid = 32 * 65 + 32;
        Check(Native() && args[11] != null, "miss");
        pixels[mid] = 123;
        Call(typeof(Paint), "After", args[11], tex);
        pixels[mid] = 0;
        Check(!Native() && pixels[mid] == 123, "hit");
        pixels[mid] = 77;
        Check(Native() && pixels[mid] == 77, "edited input");
        pixels[mid] = 42;
        Call(typeof(Paint), "After", args[11], tex);
        pixels[mid] = 77;
        Check(!Native() && pixels[mid] == 42, "second edit");
        args[4] = true;
        Check(Native() && args[11] == null, "height-sensitive paint");
        bool SmoothNative(float r, bool player = false) => (bool)Call(typeof(Smooth), "Before", map, new Vector3(0, 8, 0), r, new float[4225], 3f, player, 64, 1f, heights);
        Check(SmoothNative(17) && SmoothNative(float.NaN), "unsupported radius");
        Check(!SmoothNative(2) && heights[mid] == 8 && heights[mid + 1] == 7, "cubic weights");
        heights[mid + 1] = 4;
        Check(!SmoothNative(2) && heights[mid + 1] == 7.5f, "fresh heights");
        Check(!SmoothNative(2, true) && heights[mid] == 1, "player clamp");
        Check(Paint.Reused && Smooth.Applied, "both paths used");
        Call(typeof(Paint), "Leave");
        Check(SmoothNative(2), "scope exit");
        ZNet.Peers = 1;
        Tick(plugin);
        Check(Harmony.Count == 0, "peer");
        Check(!Paint.Reused && !Smooth.Applied, "activity reset");
        ZNet.Peers = 0;
        Tick(plugin);
        Call(typeof(Paint), "Enter", mod);
        args[4] = false;
        Check(Native(), "session reset");
        ZNet.Server = false;
        ZNet.IsSinglePlayer = false;
        Tick(plugin);
        Check(!Plugin.Active && Harmony.Count == 0, "no connection");
        ZNet.Rpc = new();
        Tick(plugin);
        Call(typeof(Paint), "Enter", mod);
        Check(Plugin.Active && Paint.InDisc && Harmony.Count == 3, "remote client");
        Check(!SmoothNative(2), "remote smoothing");
        pixels[mid] = 77;
        Check(Native(), "remote first paint");
        pixels[mid] = 13;
        Call(typeof(Paint), "After", args[11], tex);
        pixels[mid] = 77;
        Check(!Native() && pixels[mid] == 13, "remote paint hit");
        ZNet.Rpc = new();
        Check(!Paint.InDisc, "connection changed before next tick");
        Tick(plugin);
        Check(Plugin.Active && !Paint.Reused && !Smooth.Applied, "reconnect clears activity");
        Call(typeof(Paint), "Enter", mod);
        pixels[mid] = 77;
        Check(Native(), "reconnect clears paint");
        ZNet.Rpc = null;
        Tick(plugin);
        Check(!Plugin.Active && Harmony.Count == 0, "disconnect");
        ZNet.Server = true;
        Player.m_localPlayer = null;
        Tick(plugin);
        Check(!Plugin.Active && Harmony.Count == 0, "dedicated server");
        Console.WriteLine($"PASS {count} offline checks");
    }
}
