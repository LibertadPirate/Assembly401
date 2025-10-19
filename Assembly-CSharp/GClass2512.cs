using System;
using Newtonsoft.Json;

// Token: 0x020014D7 RID: 5335
public class GClass2512 : NotificationAbstractClass
{
	// Token: 0x17001993 RID: 6547
	// (get) Token: 0x0600AA73 RID: 43635 RVA: 0x001E96B0 File Offset: 0x001E78B0
	public override string Description
	{
		get
		{
			if (!string.IsNullOrEmpty(this.PlayerAid))
			{
				return string.Format("Player {0} has left the group".Localized(null), this.Name);
			}
			return "You were kicked from group".Localized(null);
		}
	}

	// Token: 0x0400898B RID: 35211
	[JsonProperty("aid")]
	public string PlayerAid;

	// Token: 0x0400898C RID: 35212
	[JsonProperty("Nickname")]
	public string Name;
}
