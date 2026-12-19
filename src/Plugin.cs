using System;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace TerrainFlow;

[BepInPlugin(Id, "TerrainFlow", "0.3.0")]
public sealed class Plugin : BaseUnityPlugin
{
    internal const string Id = "rug243.terrainflow";
    Harmony patches;
    static ZNet session;
    static ZRpc remote;

    // Use the connection object to distinguish a reconnect from the previous world.
    static bool Eligible(ZNet net)
    {
        if (!net || !Player.m_localPlayer || ZNet.World == null) return false;
        if (net.IsServer()) return ZNet.IsSinglePlayer && net.GetPeerConnections() == 0;
        return !ZNet.IsSinglePlayer && net.GetServerRPC() != null;
    }

    internal static bool Active => session && session == ZNet.instance && Eligible(session)
        && (session.IsServer() ? remote == null : session.GetServerRPC() == remote);

    bool blocked, reported;

    void LateUpdate()
    {
        if (blocked) return;
        var net = ZNet.instance;
        if (!Eligible(net))
        {
            if (patches != null) Stop();
            return;
        }
        if (Active)
        {
            if (!reported && Paint.Reused && Smooth.Applied)
            {
                reported = true;
                Logger.LogInfo("TerrainFlow used paint reuse and smoothing in this session");
            }
            return;
        }
        try
        {
            Stop();
            if (global::Version.GetVersionString(false).Split(' ')[0] != "1.0.32")
                throw new InvalidOperationException("This build requires Valheim 1.0.32");
            session = net;
            remote = net.IsServer() ? null : net.GetServerRPC();
            patches = new Harmony(Id);
            Paint.Start(patches);
            Logger.LogInfo(net.IsServer() ? "TerrainFlow active in single-player" : "TerrainFlow active on remote client");
        }
        catch (Exception ex)
        {
            blocked = true;
            Stop();
            Logger.LogWarning("TerrainFlow inactive. " + ex.Message);
        }
    }

    void Stop()
    {
        reported = false;
        Paint.Stop();
        patches?.UnpatchSelf();
        patches = null;
        session = null;
        remote = null;
    }

    void OnDestroy() => Stop();
}
