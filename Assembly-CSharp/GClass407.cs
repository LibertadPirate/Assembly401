using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EFT;

// Token: 0x020001E4 RID: 484
public class GClass407
{
	// Token: 0x06000B27 RID: 2855 RVA: 0x002936E4 File Offset: 0x002918E4
	public void SetData(GClass624<WildSpawnType, BotDifficulty, GClass679> listRole)
	{
		List<GClass623<WildSpawnType, BotDifficulty, GClass679>> list = listRole.GetAllVals().ToList<GClass623<WildSpawnType, BotDifficulty, GClass679>>();
		this.Roles = new WildSpawnType[list.Count];
		this.Counts = new int[this.Roles.Length];
		this.Dif = new BotDifficulty[this.Roles.Length];
		int num = 0;
		foreach (GClass623<WildSpawnType, BotDifficulty, GClass679> gclass in list)
		{
			this.Roles[num] = gclass.PrimaryKey;
			this.Counts[num] = gclass.Value.Val;
			this.Dif[num] = gclass.SecondaryKey;
			num++;
		}
		this.TotalCount = list.Count;
	}

	// Token: 0x06000B28 RID: 2856 RVA: 0x002937B0 File Offset: 0x002919B0
	public static GClass407 Deserialize(IDataReader stream)
	{
		GClass407 gclass = new GClass407();
		gclass.TotalCount = stream.ReadInt32();
		gclass.LoadCount = stream.ReadInt32();
		gclass.TotalBackups = stream.ReadInt32();
		gclass.LastSecondsPeriod = stream.ReadInt32();
		gclass.Roles = new WildSpawnType[gclass.TotalCount];
		gclass.Counts = new int[gclass.TotalCount];
		gclass.Dif = new BotDifficulty[gclass.TotalCount];
		for (int i = 0; i < gclass.TotalCount; i++)
		{
			gclass.Roles[i] = (WildSpawnType)stream.ReadInt32();
			gclass.Counts[i] = stream.ReadInt32();
			gclass.Dif[i] = (BotDifficulty)stream.ReadInt32();
		}
		return gclass;
	}

	// Token: 0x06000B29 RID: 2857 RVA: 0x00293864 File Offset: 0x00291A64
	public string MessageInfo()
	{
		if (this.TotalCount <= 0)
		{
			return "totalCount 0";
		}
		if (this.Counts != null && this.Counts.Length != 0)
		{
			StringBuilder stringBuilder = new StringBuilder(string.Format("Load process:{0} Total:{1}  Last:{2}", this.LoadCount, this.TotalBackups, this.LastSecondsPeriod));
			stringBuilder.AppendLine();
			for (int i = 0; i < this.Counts.Length; i++)
			{
				int num = this.Counts[i];
				WildSpawnType wildSpawnType = this.Roles[i];
				BotDifficulty botDifficulty = this.Dif[i];
				stringBuilder.AppendLine(string.Format("role:{0}, {1} ,{2}", wildSpawnType.ToString(), num, botDifficulty.ToString()));
			}
			return stringBuilder.ToString();
		}
		return "no cache";
	}

	// Token: 0x06000B2A RID: 2858 RVA: 0x0029393C File Offset: 0x00291B3C
	public static void Serialize(GClass407 data, GInterface131 stream)
	{
		stream.Write(data.TotalCount);
		stream.Write(data.LoadCount);
		stream.Write(data.TotalBackups);
		stream.Write(data.LastSecondsPeriod);
		for (int i = 0; i < data.Roles.Length; i++)
		{
			stream.Write((int)data.Roles[i]);
			stream.Write(data.Counts[i]);
			stream.Write((int)data.Dif[i]);
		}
	}

	// Token: 0x04000988 RID: 2440
	public BotDifficulty[] Dif;

	// Token: 0x04000989 RID: 2441
	public WildSpawnType[] Roles;

	// Token: 0x0400098A RID: 2442
	public int[] Counts;

	// Token: 0x0400098B RID: 2443
	public int TotalCount;

	// Token: 0x0400098C RID: 2444
	public int LoadCount;

	// Token: 0x0400098D RID: 2445
	public int TotalBackups;

	// Token: 0x0400098E RID: 2446
	public int LastSecondsPeriod;
}
