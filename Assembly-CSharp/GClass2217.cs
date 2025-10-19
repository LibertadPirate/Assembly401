using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x020011A0 RID: 4512
[GAttribute29]
public class GClass2217
{
	// Token: 0x06008E26 RID: 36390 RVA: 0x001D75D0 File Offset: 0x001D57D0
	public GClass2217()
	{
	}

	// Token: 0x06008E27 RID: 36391 RVA: 0x004A4098 File Offset: 0x004A2298
	public GClass2217(GClass2200 damageStats)
	{
		this.Amount = damageStats.Amount;
		this.Type = damageStats.Type;
		this.SourceId = damageStats.SourceId;
		this.OverDamageFrom = damageStats.OverDamageFrom;
		this.Blunt = damageStats.Blunt;
		this.ImpactsCount = damageStats.ImpactsCount;
	}

	// Token: 0x040075D8 RID: 30168
	[JsonProperty("Amount")]
	public float Amount;

	// Token: 0x040075D9 RID: 30169
	[JsonProperty("Type")]
	public EDamageType Type;

	// Token: 0x040075DA RID: 30170
	[JsonProperty("SourceId")]
	public string SourceId;

	// Token: 0x040075DB RID: 30171
	[JsonProperty("OverDamageFrom")]
	public EBodyPart? OverDamageFrom;

	// Token: 0x040075DC RID: 30172
	[JsonProperty("Blunt")]
	public bool Blunt;

	// Token: 0x040075DD RID: 30173
	[JsonProperty("ImpactsCount")]
	public float ImpactsCount;
}
