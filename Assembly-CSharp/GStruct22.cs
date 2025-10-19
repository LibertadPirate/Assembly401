using System;
using System.Collections.Generic;
using BitPacking;
using EFT;

// Token: 0x020001F4 RID: 500
public struct GStruct22
{
	// Token: 0x06000BC0 RID: 3008 RVA: 0x00296954 File Offset: 0x00294B54
	public GStruct22(Dictionary<BotZone, HashSet<WildSpawnType>> data)
	{
		Array values = Enum.GetValues(typeof(WildSpawnType));
		this.wildTypesCount = values.Length;
		this.ZonesCount = data.Count;
		this.Names = new string[this.ZonesCount];
		this.Blocks = new int[this.ZonesCount][];
		for (int i = 0; i < this.ZonesCount; i++)
		{
			this.Blocks[i] = new int[this.wildTypesCount];
			for (int j = 0; j < this.wildTypesCount; j++)
			{
				this.Blocks[i][j] = 60;
			}
		}
		int num = 0;
		foreach (KeyValuePair<BotZone, HashSet<WildSpawnType>> keyValuePair in data)
		{
			this.Names[num] = keyValuePair.Key.ShortName;
			int num2 = 0;
			foreach (WildSpawnType wildSpawnType in keyValuePair.Value)
			{
				this.Blocks[num][num2] = (int)(1 + wildSpawnType);
				num2++;
			}
			num++;
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x0017D764 File Offset: 0x0017B964
	public int Count
	{
		get
		{
			if (this.Names == null)
			{
				return 0;
			}
			return this.Names.Length;
		}
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x00296A9C File Offset: 0x00294C9C
	public static void Serialize(GStruct22 data, GInterface131 stream)
	{
		stream.WriteLimitedInt32(data.ZonesCount, 0, 63, BitPackingTag.DebugZoneInfoStructZonesCount);
		stream.WriteLimitedInt32(data.wildTypesCount, 0, GStruct22.Int_1, BitPackingTag.DebugZoneInfoStructWildTypesCount);
		int num = 0;
		while (num < data.Count && num < data.Names.Length)
		{
			string value = data.Names[num];
			stream.WriteLimitedString(value, ' ', 'z', BitPackingTag.DebugZoneInfoStructZoneName, new uint?(1600U));
			for (int i = 0; i < data.wildTypesCount; i++)
			{
				int value2 = data.Blocks[num][i];
				stream.WriteLimitedInt32(value2, 0, 255, BitPackingTag.DebugZoneInfoBlocksZones);
			}
			num++;
		}
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x00296B44 File Offset: 0x00294D44
	public static GStruct22 Deserialize(IDataReader stream)
	{
		GStruct22 gstruct = default(GStruct22);
		gstruct.ZonesCount = stream.ReadLimitedInt32(0, 63);
		gstruct.wildTypesCount = stream.ReadLimitedInt32(0, GStruct22.Int_1);
		gstruct.Blocks = new int[gstruct.ZonesCount][];
		gstruct.Names = new string[gstruct.ZonesCount];
		try
		{
			for (int i = 0; i < gstruct.ZonesCount; i++)
			{
				gstruct.Names[i] = stream.ReadLimitedString(' ', 'z', new uint?(1600U));
				gstruct.Blocks[i] = new int[gstruct.wildTypesCount];
				for (int j = 0; j < gstruct.wildTypesCount; j++)
				{
					int num = stream.ReadLimitedInt32(0, 255);
					gstruct.Blocks[i][j] = num;
				}
			}
		}
		catch (Exception)
		{
		}
		return gstruct;
	}

	// Token: 0x04000A5A RID: 2650
	public const int OFFSET = 1;

	// Token: 0x04000A5B RID: 2651
	[NonSerialized]
	public static int Int_0 = 127;

	// Token: 0x04000A5C RID: 2652
	public int wildTypesCount;

	// Token: 0x04000A5D RID: 2653
	public int ZonesCount;

	// Token: 0x04000A5E RID: 2654
	public string[] Names;

	// Token: 0x04000A5F RID: 2655
	public int[][] Blocks;

	// Token: 0x04000A60 RID: 2656
	[NonSerialized]
	public static int Int_1 = 123;
}
