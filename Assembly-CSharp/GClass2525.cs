using System;
using EFT;
using Newtonsoft.Json;

// Token: 0x020014E4 RID: 5348
public class GClass2525 : NotificationAbstractClass
{
	// Token: 0x170019A6 RID: 6566
	// (get) Token: 0x0600AA96 RID: 43670 RVA: 0x001E98AE File Offset: 0x001E7AAE
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170019A7 RID: 6567
	// (get) Token: 0x0600AA97 RID: 43671 RVA: 0x001E98B1 File Offset: 0x001E7AB1
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0400899C RID: 35228
	[JsonProperty("raidSettings")]
	public RaidSettings RaidSettings;
}
