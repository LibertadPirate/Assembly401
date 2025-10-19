using System;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x020014E1 RID: 5345
public class GClass2522 : NotificationAbstractClass
{
	// Token: 0x170019A3 RID: 6563
	// (get) Token: 0x0600AA90 RID: 43664 RVA: 0x001E984F File Offset: 0x001E7A4F
	public override string Description
	{
		get
		{
			return string.Format("{0} removed you from the ignore list".Localized(null), this.Profile.LocalizedNickname);
		}
	}

	// Token: 0x0400899A RID: 35226
	[JsonProperty("profile")]
	public UpdatableChatMember Profile;
}
