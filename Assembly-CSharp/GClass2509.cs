using System;
using Newtonsoft.Json;

// Token: 0x020014D4 RID: 5332
public class GClass2509 : NotificationAbstractClass
{
	// Token: 0x17001990 RID: 6544
	// (get) Token: 0x0600AA6D RID: 43629 RVA: 0x001E964B File Offset: 0x001E784B
	public override string Description
	{
		get
		{
			return string.Format("The invitation has expired".Localized(null), this.Nickname);
		}
	}

	// Token: 0x04008982 RID: 35202
	[JsonProperty("aid")]
	public string PlayerAid;

	// Token: 0x04008983 RID: 35203
	[JsonProperty("nickname")]
	public string Nickname;
}
