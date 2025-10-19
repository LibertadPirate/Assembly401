using System;
using Newtonsoft.Json;

// Token: 0x020014E5 RID: 5349
public class GClass2526 : NotificationAbstractClass
{
	// Token: 0x170019A8 RID: 6568
	// (get) Token: 0x0600AA99 RID: 43673 RVA: 0x001E98C0 File Offset: 0x001E7AC0
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170019A9 RID: 6569
	// (get) Token: 0x0600AA9A RID: 43674 RVA: 0x001E98C3 File Offset: 0x001E7AC3
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0400899D RID: 35229
	[JsonProperty("extendedProfile")]
	public GroupPlayerDataClass GroupPlayer;
}
