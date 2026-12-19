using System;
using System.Collections.Generic;

using HarmonyLib;
using UnityEngine;

namespace TerrainFlow;

static class Smooth
{
    readonly struct Point
    {
        internal readonly int x, z;
        internal readonly float weight;
        internal Point(int x, int z, float weight) { this.x = x; this.z = z; this.weight = weight; }
    }
    static readonly Dictionary<(float, float), Point[]> shapes = new Dictionary<(float, float), Point[]>();
    static Point[] Shape(float radius, float power)
    {
        if (!(radius > 0 && radius <= 16 && power > 0 && power <= 32)) return null;
        if (shapes.TryGetValue((radius, power), out var points)) return points;
        if (shapes.Count >= 128) return null;
        var list = new List<Point>();
        int r = Mathf.CeilToInt(radius);
        for (int z = -r; z <= r; z++) for (int x = -r; x <= r; x++)
        {
            float distance = Vector2.Distance(Vector2.zero, new Vector2(x, z));
            if (distance > radius) continue;
            float f = distance / radius;
            float factor = power == 3f ? (float)((double)f * f * f) : Mathf.Pow(f, power);
            list.Add(new Point(x, z, (float)(1d - factor)));
        }
        return shapes[(radius, power)] = list.ToArray();
    }
    static void Apply(List<float> heights, Point[] shape, int cx, int cz, float target, bool player, float[] level)
    {
        foreach (var p in shape)
        {
            int x = cx + p.x, z = cz + p.z;
            if ((uint)x >= 65 || (uint)z >= 65) continue;
            int i = z * 65 + x;
            float h = DUtils.Lerp(heights[i], target, p.weight);
            if (player) h = Mathf.Clamp(h, (float)((double)level[i] - 1d), (float)((double)level[i] + 1d));
            heights[i] = h;
        }
    }
    internal static void Start(Harmony h) =>
        h.Patch(AccessTools.Method(typeof(Heightmap), "SmoothTerrain2"),
            prefix: new HarmonyMethod(typeof(Smooth), "Before"));
    internal static bool Applied { get; private set; }
    internal static void Stop() { Applied = false; shapes.Clear(); }
    static bool Before(Heightmap __instance, Vector3 __0, float __1, float[] __3, float __4, bool __5,
        int ___m_width, float ___m_scale, List<float> ___m_heights)
    {
        if (!Paint.InDisc) return true;
        if (__instance.IsDistantLod || ___m_width != 64 || ___m_scale != 1 || ___m_heights == null || ___m_heights.Count != 4225 || (__5 && (__3 == null || __3.Length != 4225))) { return true; }
        var shape = Shape(__1, __4);
        if (shape == null) { return true; }
        var pos = __0 - __instance.transform.position;
        int x = Mathf.FloorToInt(pos.x + .5f) + 32, z = Mathf.FloorToInt(pos.z + .5f) + 32;
        Apply(___m_heights, shape, x, z, pos.y, __5, __3);
        Applied = true;
        return false;
    }
}
