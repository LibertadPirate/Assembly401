using System;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x020014DE RID: 5342
public class GClass2519 : NotificationAbstractClass
{
	// Token: 0x170019A0 RID: 6560
	// (get) Token: 0x0600AA8A RID: 43658 RVA: 0x001E97E5 File Offset: 0x001E79E5
	public override string Description
	{
		get
		{
			return string.Format("{0} has accepted your friends request".Localized(null), this.Profile.LocalizedNickname);
		}
	}

	// Token: 0x04008996 RID: 35222
	[JsonProperty("profile")]
	public UpdatableChatMember Profile;
}
