using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Hideout;
using Newtonsoft.Json;

// Token: 0x0200144F RID: 5199
public abstract class GClass2455 : Requirement
{
	// Token: 0x170018FD RID: 6397
	// (get) Token: 0x0600A6A7 RID: 42663 RVA: 0x001E6A87 File Offset: 0x001E4C87
	// (set) Token: 0x0600A6A8 RID: 42664 RVA: 0x001E6A8F File Offset: 0x001E4C8F
	[JsonIgnore]
	public Profile.TraderInfo Trader { get; set; }

	// Token: 0x0600A6A9 RID: 42665
	public abstract void Test(IEnumerable<Profile.TraderInfo> tradersList);

	// Token: 0x0600A6AA RID: 42666 RVA: 0x001E6A98 File Offset: 0x001E4C98
	public GClass2455()
	{
	}

	// Token: 0x040086E4 RID: 34532
	[CompilerGenerated]
	[NonSerialized]
	public Profile.TraderInfo TraderInfo_0;
}
