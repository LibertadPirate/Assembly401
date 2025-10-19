using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

// Token: 0x020004DB RID: 1243
public class GClass634
{
	// Token: 0x17000711 RID: 1809
	// (get) Token: 0x0600296F RID: 10607 RVA: 0x001921FE File Offset: 0x001903FE
	// (set) Token: 0x06002970 RID: 10608 RVA: 0x00192206 File Offset: 0x00190406
	public int TotalShots { get; set; }

	// Token: 0x17000712 RID: 1810
	// (get) Token: 0x06002971 RID: 10609 RVA: 0x0019220F File Offset: 0x0019040F
	// (set) Token: 0x06002972 RID: 10610 RVA: 0x00192217 File Offset: 0x00190417
	public int TotalHit { get; set; }

	// Token: 0x06002973 RID: 10611 RVA: 0x0031C7B4 File Offset: 0x0031A9B4
	public GClass634()
	{
		int num = 0;
		foreach (float distance in BotPersonalStats.DISTANCES)
		{
			GClass633 gclass = new GClass633();
			this.BotDistanceStat.Add(num, gclass);
			gclass.distance = distance;
			num++;
		}
	}

	// Token: 0x06002974 RID: 10612 RVA: 0x0031C814 File Offset: 0x0031AA14
	public void AddDistShot(float d)
	{
		int index = BotPersonalStats.GetIndex(d);
		this.BotDistanceStat[index].shoots++;
		int totalShots = this.TotalShots;
		this.TotalShots = totalShots + 1;
	}

	// Token: 0x06002975 RID: 10613 RVA: 0x0031C854 File Offset: 0x0031AA54
	public int AddDistHit(float d, string bone, float damage, int fireIndex, EBodyPart bodyType, float armorDamage)
	{
		int index = BotPersonalStats.GetIndex(d);
		GClass633 gclass = this.BotDistanceStat[index];
		int result = 0;
		gclass.damage += damage;
		gclass.armorDamage += armorDamage;
		if (fireIndex > this.Int_0)
		{
			gclass.hits++;
			result = gclass.hits;
		}
		gclass.BoneHit(bone, bodyType);
		this.Int_0 = fireIndex;
		int totalHit = this.TotalHit;
		this.TotalHit = totalHit + 1;
		return result;
	}

	// Token: 0x040020F4 RID: 8436
	public Dictionary<int, GClass633> BotDistanceStat = new Dictionary<int, GClass633>();

	// Token: 0x040020F5 RID: 8437
	[NonSerialized]
	public int Int_0 = -1;

	// Token: 0x040020F6 RID: 8438
	[CompilerGenerated]
	[NonSerialized]
	public int Int_1;

	// Token: 0x040020F7 RID: 8439
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;
}
