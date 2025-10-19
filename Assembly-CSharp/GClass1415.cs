using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02000D51 RID: 3409
public class GClass1415<T> where T : IRaidSettings<T>
{
	// Token: 0x04005C73 RID: 23667
	[JsonProperty("squad")]
	public GroupPlayerDataClass[] Players;

	// Token: 0x04005C74 RID: 23668
	[JsonProperty("raidSettings")]
	public T RaidSettings;
}
