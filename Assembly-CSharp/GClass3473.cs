using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001AEF RID: 6895
public abstract class GClass3473 : GClass3472
{
	// Token: 0x0600D1F8 RID: 53752 RVA: 0x0020276C File Offset: 0x0020096C
	public GClass3473()
	{
	}

	// Token: 0x0400A2AA RID: 41642
	[JsonProperty("toOwner", NullValueHandling = NullValueHandling.Ignore)]
	public OwnerInfo ToOwner;
}
