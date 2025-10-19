using System;
using Newtonsoft.Json;

// Token: 0x020014DF RID: 5343
public class GClass2520 : NotificationAbstractClass
{
	// Token: 0x170019A1 RID: 6561
	// (get) Token: 0x0600AA8C RID: 43660 RVA: 0x001E980A File Offset: 0x001E7A0A
	public override string Description
	{
		get
		{
			return string.Format("You were kicked from the group {0}".Localized(null), this.GroupName);
		}
	}

	// Token: 0x04008997 RID: 35223
	[JsonProperty("groupId")]
	public string GroupId;

	// Token: 0x04008998 RID: 35224
	[JsonProperty("groupName")]
	public string GroupName;
}
