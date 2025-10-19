using System;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x020014DA RID: 5338
public class GClass2515 : NotificationAbstractClass
{
	// Token: 0x17001997 RID: 6551
	// (get) Token: 0x0600AA7A RID: 43642 RVA: 0x001E9710 File Offset: 0x001E7910
	public override string Description
	{
		get
		{
			return string.Format("{0} removed you from friends list".Localized(null), this.Profile.LocalizedNickname);
		}
	}

	// Token: 0x04008990 RID: 35216
	[JsonProperty("profile")]
	public UpdatableChatMember Profile;
}
