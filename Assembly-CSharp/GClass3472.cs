using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x02001AEE RID: 6894
public abstract class GClass3472 : GClass3471
{
	// Token: 0x0600D1F7 RID: 53751 RVA: 0x00202764 File Offset: 0x00200964
	public GClass3472()
	{
	}

	// Token: 0x0400A2A9 RID: 41641
	[JsonProperty("fromOwner", NullValueHandling = NullValueHandling.Ignore)]
	public OwnerInfo FromOwner;
}
