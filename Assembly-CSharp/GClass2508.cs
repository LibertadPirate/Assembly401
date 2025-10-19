using System;
using Newtonsoft.Json;

// Token: 0x020014D3 RID: 5331
public class GClass2508 : NotificationAbstractClass
{
	// Token: 0x1700198F RID: 6543
	// (get) Token: 0x0600AA6B RID: 43627 RVA: 0x001E962B File Offset: 0x001E782B
	public override string Description
	{
		get
		{
			return string.Format("Invite has been canceled".Localized(null), this.Nickname);
		}
	}

	// Token: 0x04008980 RID: 35200
	[JsonProperty("aid")]
	public string PlayerAid;

	// Token: 0x04008981 RID: 35201
	[JsonProperty("nickname")]
	public string Nickname;
}
