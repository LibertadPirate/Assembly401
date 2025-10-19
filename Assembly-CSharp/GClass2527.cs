using System;
using Newtonsoft.Json;

// Token: 0x020014E6 RID: 5350
public class GClass2527 : NotificationAbstractClass
{
	// Token: 0x170019AA RID: 6570
	// (get) Token: 0x0600AA9C RID: 43676 RVA: 0x001E98D2 File Offset: 0x001E7AD2
	public override bool ShowNotification
	{
		get
		{
			return false;
		}
	}

	// Token: 0x170019AB RID: 6571
	// (get) Token: 0x0600AA9D RID: 43677 RVA: 0x001E98D5 File Offset: 0x001E7AD5
	public override string Description
	{
		get
		{
			return string.Empty;
		}
	}

	// Token: 0x0400899E RID: 35230
	[JsonProperty("aid")]
	public string PlayerAid;
}
