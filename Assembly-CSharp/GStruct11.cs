using System;
using System.Collections.Generic;
using BitPacking;
using EFT;
using UnityEngine;

// Token: 0x020001E5 RID: 485
public struct GStruct11
{
	// Token: 0x06000B2C RID: 2860 RVA: 0x002939B8 File Offset: 0x00291BB8
	public GStruct11(int alive, int profileWait, int delayed, int spawnProcess, int bundlesProcess, int hour, List<GInterface175> delayModels)
	{
		this = default(GStruct11);
		this.Hour = hour;
		this.Alive = alive;
		this.SpawnBundlesWait = bundlesProcess;
		this.ProfileWait = profileWait;
		this.Delayed = delayed;
		this.SpawnProcess = spawnProcess;
		this.DelayedGroups = delayModels.Count;
		this.DelayDebugModels = new GStruct23[this.DelayedGroups];
		for (int i = 0; i < delayModels.Count; i++)
		{
			GInterface175 ginterface = delayModels[i];
			WildSpawnType role;
			BotDifficulty difficulty;
			ginterface.Data._profileData.TryGetRole(out role, out difficulty);
			this.DelayDebugModels[i] = new GStruct23(role, difficulty, ginterface.Data.Count);
		}
	}

	// Token: 0x06000B2D RID: 2861 RVA: 0x00293A68 File Offset: 0x00291C68
	public static void Serialize(GStruct11 data, GInterface131 stream)
	{
		stream.WriteLimitedInt32(data.Alive, 0, 255, BitPackingTag.DebugBotSpawnStructDataAlive);
		stream.WriteLimitedInt32(Mathf.Clamp(data.ProfileWait, 0, 64), 0, 32, BitPackingTag.DebugBotSpawnStructDataProfileWait);
		stream.WriteLimitedInt32(data.Delayed, 0, 128, BitPackingTag.DebugBotSpawnStructDataDelayed);
		stream.WriteLimitedInt32(data.SpawnProcess, 0, 128, BitPackingTag.DebugBotSpawnStructDataSpawnProcess);
		stream.WriteLimitedInt32(data.SpawnBundlesWait, 0, 128, BitPackingTag.DebugBotSpawnStructDataSpawnBundlesWait);
		stream.WriteLimitedInt32(data.Hour, 0, 31, BitPackingTag.DebugBotSpawnStructDataSpawnHour);
		stream.WriteLimitedInt32(data.DelayedGroups, 0, 63, BitPackingTag.DebugBotSpawnStructDataGroupsCount);
		for (int i = 0; i < data.DelayedGroups; i++)
		{
			GStruct23.Serialize(data.DelayDebugModels[i], stream);
		}
	}

	// Token: 0x06000B2E RID: 2862 RVA: 0x00293B24 File Offset: 0x00291D24
	public static GStruct11 Deserialize(IDataReader stream)
	{
		GStruct11 gstruct = default(GStruct11);
		gstruct.Alive = stream.ReadLimitedInt32(0, 255);
		gstruct.ProfileWait = stream.ReadLimitedInt32(0, 32);
		gstruct.Delayed = stream.ReadLimitedInt32(0, 128);
		gstruct.SpawnProcess = stream.ReadLimitedInt32(0, 128);
		gstruct.SpawnBundlesWait = stream.ReadLimitedInt32(0, 128);
		gstruct.Hour = stream.ReadLimitedInt32(0, 31);
		gstruct.DelayedGroups = stream.ReadLimitedInt32(0, 63);
		gstruct.DelayDebugModels = new GStruct23[gstruct.DelayedGroups];
		for (int i = 0; i < gstruct.DelayedGroups; i++)
		{
			gstruct.DelayDebugModels[i] = GStruct23.Deserialize(stream);
		}
		return gstruct;
	}

	// Token: 0x0400098F RID: 2447
	public int Alive;

	// Token: 0x04000990 RID: 2448
	public int ProfileWait;

	// Token: 0x04000991 RID: 2449
	public int SpawnBundlesWait;

	// Token: 0x04000992 RID: 2450
	public int Delayed;

	// Token: 0x04000993 RID: 2451
	public int SpawnProcess;

	// Token: 0x04000994 RID: 2452
	public int Hour;

	// Token: 0x04000995 RID: 2453
	public int DelayedGroups;

	// Token: 0x04000996 RID: 2454
	public GStruct23[] DelayDebugModels;
}
