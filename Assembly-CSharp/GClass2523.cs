using System;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x020014E2 RID: 5346
public class GClass2523 : NotificationAbstractClass
{
	// Token: 0x170019A4 RID: 6564
	// (get) Token: 0x0600AA92 RID: 43666 RVA: 0x001E9874 File Offset: 0x001E7A74
	public override string Description
	{
		get
		{
			return string.Format("{0} has declined your friends request".Localized(null), this.Profile.LocalizedNickname);
		}
	}

	// Token: 0x0400899B RID: 35227
	[JsonProperty("profile")]
	public UpdatableChatMember Profile;
}
