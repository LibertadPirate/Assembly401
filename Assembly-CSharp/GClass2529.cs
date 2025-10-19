using System;
using Newtonsoft.Json;

// Token: 0x020014E8 RID: 5352
public class GClass2529 : NotificationAbstractClass
{
	// Token: 0x170019AD RID: 6573
	// (get) Token: 0x0600AAA1 RID: 43681 RVA: 0x001E98F9 File Offset: 0x001E7AF9
	public override string Description
	{
		get
		{
			return "Group leader has been changed".Localized(null);
		}
	}

	// Token: 0x0400899F RID: 35231
	[JsonProperty("owner")]
	public string OwnerAid;
}
