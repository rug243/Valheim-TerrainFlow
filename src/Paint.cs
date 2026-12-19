using System;

using System.Collections.Generic;
using System.Threading;

using HarmonyLib;
using UnityEngine;
using Unity.Collections;

namespace TerrainFlow;

static class Paint
{
    static bool on;
    internal static bool Reused { get; private set; }
    static void Write(NativeArray<uint> data, Entry e, uint[] values)
    {
        int j = 0;
        for (int y = e.z; y < e.z + e.h; y++)
            for (int x = e.x; x < e.x + e.w; x++) data[y * 65 + x] = values[j++];
    }
    static int main;
    [ThreadStatic] static int modifier;
    static readonly Dictionary<long, Entry> cache = new Dictionary<long, Entry>();
    internal sealed class Entry
    {
        internal int x, z, w, h, type, texture;
        internal bool test, valid;
        internal float radius, strength;
        internal Vector3 position, origin;
        internal uint[] input, expected;
        internal bool[] allowed;
    }
    internal static void Start(Harmony h)
    {
        main = Thread.CurrentThread.ManagedThreadId;
        foreach (var name in new[] { "ApplyModifier", "PaintCleared", "SmoothTerrain2", "WorldToVertex", "SetHeight" })
        {
            var info = Harmony.GetPatchInfo(AccessTools.Method(typeof(Heightmap), name));
            if (info != null) foreach (var owner in info.Owners)
                if (owner != h.Id) throw new InvalidOperationException("Competing patch " + name);
        }
        h.Patch(AccessTools.Method(typeof(Heightmap), "ApplyModifier"), prefix: new HarmonyMethod(typeof(Paint), "Enter"), finalizer: new HarmonyMethod(typeof(Paint), "Leave"));
        h.Patch(AccessTools.Method(typeof(Heightmap), "PaintCleared"), prefix: new HarmonyMethod(typeof(Paint), "Before"), postfix: new HarmonyMethod(typeof(Paint), "After"));
        Smooth.Start(h); on = true;
    }
    internal static bool InDisc => on && modifier != 0 && Plugin.Active;
    static void Enter(TerrainModifier __0)
    {
        modifier = 0;
        if (!on || !__0 || Thread.CurrentThread.ManagedThreadId != main) return;
        var tr = __0.transform.parent;
        if (tr != null && (tr.name == "DevGround1" || tr.name == "DevGround1(Clone)")) modifier = __0.GetInstanceID();
    }
    static void Leave() { modifier = 0; }
    internal static void Stop()
    {
        Reused = false;
        on = false;
        modifier = 0;
        cache.Clear();
        Smooth.Stop();
    }
    static bool Before(Heightmap __instance, Vector3 __0, float __1, TerrainModifier.PaintType __2, bool __3, bool __4, float __5,
       Texture2D ___m_paintMask, List<float> ___m_heights, int ___m_width, float ___m_scale, out Entry __state)
    {
        __state = default;
        if (!InDisc) return true;
        try
        {

            var tex = ___m_paintMask;
            if (!tex || ___m_heights == null || __3 || __4 || float.IsNaN(__1) || float.IsNaN(__5) || __instance.IsDistantLod || ___m_width != 64 || ___m_scale != 1 || tex.width != 65 || tex.height != 65 || ___m_heights.Count != 4225 || __1 <= 0 || __1 > 64) { return true; }
            var data = tex.GetRawTextureData<uint>();
            if (data.Length != 5590) { return true; }
            var origin = __instance.transform.position;
            int x = Mathf.FloorToInt((__0.x - .5f - origin.x) + .5f + 32), z = Mathf.FloorToInt((__0.z - .5f - origin.z) + .5f + 32);
            int r = Mathf.CeilToInt(__1), a = Math.Max(0, x - r), b = Math.Max(0, z - r), w = Math.Min(65, x + r + 1) - a, h = Math.Min(65, z + r + 1) - b;
            if (w <= 0 || h <= 0 || w * h > 1024) { return true; }
            int id = __instance.GetInstanceID(), tid = tex.GetInstanceID();
            long key = ((long)id << 32) | (uint)modifier;
            if (!cache.TryGetValue(key, out var e))
            {
                if (cache.Count >= 6000) { return true; }
                cache.Add(key, e = new Entry());
            }
            bool hit = e.valid && e.texture == tid && e.type == (int)__2 && e.test == __3 && e.radius == __1 && e.strength == __5 && e.position.Equals(__0) && e.origin.Equals(origin) && e.x == a && e.z == b && e.w == w && e.h == h;
            if (e.input == null || e.input.Length != w * h)
            {
                e.input = new uint[w * h]; e.expected = new uint[w * h]; e.allowed = new bool[w * h];
            }
            e.valid = false; e.texture = tid; e.type = (int)__2; e.test = __3; e.radius = __1; e.strength = __5; e.position = __0; e.origin = origin; e.x = a; e.z = b; e.w = w; e.h = h;
            int j = 0;
            for (int row = b; row < b + h; row++) for (int col = a; col < a + w; col++, j++)
            {
                uint color = data[row * 65 + col];
                bool allow = !__3 || ___m_heights[row * 65 + col] <= __0.y - origin.y;
                if (color != e.input[j] || allow != e.allowed[j]) hit = false;
                e.input[j] = color; e.allowed[j] = allow;
            }
            // A miss must run the game method before caching the resulting pixels.
            if (!hit)
            {
                __state = e;
                return true;
            }
            try { Write(data, e, e.expected); }
            catch
            {
                Write(data, e, e.input);
                throw;
            }
            e.valid = true;
            Reused = true;
            return false;
        }
        catch (Exception ex) { Fail(ex); }
        return true;
    }
    static void After(Entry __state, Texture2D ___m_paintMask)
    {
        if (!on || __state == null) return;
        try
        {
            var e = __state;
            var data = ___m_paintMask.GetRawTextureData<uint>();
            if (data.Length != 5590 || ___m_paintMask.GetInstanceID() != e.texture) return;
            int j = 0;
            for (int row = e.z; row < e.z + e.h; row++)
                for (int col = e.x; col < e.x + e.w; col++)
                    e.expected[j++] = data[row * 65 + col];
            e.valid = true;
        }
        catch (Exception ex) { Fail(ex); }
    }
    static void Fail(Exception e)
    {
        Stop();
        Debug.LogWarning("TerrainFlow disabled for this session. " + e.Message);
    }
}
