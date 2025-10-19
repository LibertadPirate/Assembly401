using System;
using Newtonsoft.Json;

// Token: 0x020014D6 RID: 5334
public class GClass2511 : NotificationAbstractClass
{
	// Token: 0x17001992 RID: 6546
	// (get) Token: 0x0600AA71 RID: 43633 RVA: 0x001E9690 File Offset: 0x001E7890
	public override string Description
	{
		get
		{
			return string.Format("Player {0} declined your invitation".Localized(null), this.Name);
		}
	}

	// Token: 0x04008989 RID: 35209
	[JsonProperty("aid")]
	public string PlayerAid;

	// Token: 0x0400898A RID: 35210
	[JsonProperty("Nickname")]
	public string Name;
}
