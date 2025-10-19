using System;
using BitPacking;
using EFT;

// Token: 0x020001FB RID: 507
public struct GStruct23
{
	// Token: 0x06000BD7 RID: 3031 RVA: 0x0017D83D File Offset: 0x0017BA3D
	public GStruct23(WildSpawnType role, BotDifficulty difficulty, int count)
	{
		this.Role = role;
		this.Difficulty = difficulty;
		this.Count = count;
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x0017D854 File Offset: 0x0017BA54
	public static void Serialize(GStruct23 data, GInterface131 stream)
	{
		stream.WriteLimitedInt32((int)data.Role, 0, 127, BitPackingTag.SpawnDelayDebugModelRole);
		stream.WriteLimitedInt32((int)data.Difficulty, 0, 5, BitPackingTag.SpawnDelayDebugModelDifficulty);
		stream.WriteLimitedInt32(data.Count, 0, 127, BitPackingTag.SpawnDelayDebugModelCount);
	}

	// Token: 0x06000BD9 RID: 3033 RVA: 0x00296D0C File Offset: 0x00294F0C
	public static GStruct23 Deserialize(IDataReader stream)
	{
		return new GStruct23
		{
			Role = (WildSpawnType)stream.ReadLimitedInt32(0, 127),
			Difficulty = (BotDifficulty)stream.ReadLimitedInt32(0, 5),
			Count = stream.ReadLimitedInt32(0, 127)
		};
	}

	// Token: 0x06000BDA RID: 3034 RVA: 0x00296D54 File Offset: 0x00294F54
	public override string ToString()
	{
		return string.Format("[DelayGroup] {0}: {1} {2}: {3} {4}:{5}", new object[]
		{
			"Role",
			this.Role,
			"Difficulty",
			this.Difficulty,
			"Count",
			this.Count.ToString()
		});
	}

	// Token: 0x04000A82 RID: 2690
	public WildSpawnType Role;

	// Token: 0x04000A83 RID: 2691
	public BotDifficulty Difficulty;

	// Token: 0x04000A84 RID: 2692
	public int Count;
}
