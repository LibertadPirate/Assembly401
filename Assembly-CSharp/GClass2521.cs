using System;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x020014E0 RID: 5344
public class GClass2521 : NotificationAbstractClass
{
	// Token: 0x170019A2 RID: 6562
	// (get) Token: 0x0600AA8E RID: 43662 RVA: 0x001E982A File Offset: 0x001E7A2A
	public override string Description
	{
		get
		{
			return string.Format("{0} added you to the ignore list".Localized(null), this.Profile.LocalizedNickname);
		}
	}

	// Token: 0x04008999 RID: 35225
	[JsonProperty("profile")]
	public UpdatableChatMember Profile;
}
