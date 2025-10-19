using System;
using System.Collections.Generic;
using ChatShared;
using Newtonsoft.Json;

// Token: 0x020014DB RID: 5339
public abstract class GClass2516 : NotificationAbstractClass
{
	// Token: 0x17001998 RID: 6552
	// (get) Token: 0x0600AA7C RID: 43644
	public abstract HashSet<string> RequestsCache { get; }

	// Token: 0x17001999 RID: 6553
	// (get) Token: 0x0600AA7D RID: 43645 RVA: 0x001E9735 File Offset: 0x001E7935
	public override bool ShowNotification
	{
		get
		{
			return this.Bool_1;
		}
	}

	// Token: 0x1700199A RID: 6554
	// (get) Token: 0x0600AA7E RID: 43646 RVA: 0x001E973D File Offset: 0x001E793D
	// (set) Token: 0x0600AA7F RID: 43647 RVA: 0x001E9745 File Offset: 0x001E7945
	[JsonProperty("profile")]
	public UpdatableChatMember Profile
	{
		get
		{
			return this.UpdatableChatMember_0;
		}
		set
		{
			this.UpdatableChatMember_0 = value;
			this.Bool_1 = this.RequestsCache.Add(this.UpdatableChatMember_0.Id);
		}
	}

	// Token: 0x0600AA80 RID: 43648 RVA: 0x001E976A File Offset: 0x001E796A
	public GClass2516()
	{
	}

	// Token: 0x04008991 RID: 35217
	[NonSerialized]
	public UpdatableChatMember UpdatableChatMember_0;

	// Token: 0x04008992 RID: 35218
	[NonSerialized]
	public bool Bool_1;
}
