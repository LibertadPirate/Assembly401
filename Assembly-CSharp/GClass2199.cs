using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001190 RID: 4496
[GAttribute29]
public class GClass2199
{
	// Token: 0x04007562 RID: 30050
	[JsonProperty("DamageType")]
	public EDamageType DamageType;

	// Token: 0x04007563 RID: 30051
	[JsonProperty("Side")]
	public EPlayerSide Side;

	// Token: 0x04007564 RID: 30052
	[JsonProperty("Role")]
	public WildSpawnType Role;

	// Token: 0x04007565 RID: 30053
	[JsonProperty("WeaponId")]
	public string WeaponId;
}
