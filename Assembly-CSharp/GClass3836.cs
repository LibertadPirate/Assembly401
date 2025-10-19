using System;
using System.Runtime.CompilerServices;

// Token: 0x02001F6B RID: 8043
public class GClass3836 : GClass3834
{
	// Token: 0x17002988 RID: 10632
	// (get) Token: 0x0600F804 RID: 63492 RVA: 0x0021F532 File Offset: 0x0021D732
	// (set) Token: 0x0600F805 RID: 63493 RVA: 0x0021F53A File Offset: 0x0021D73A
	public string AccountId { get; set; }

	// Token: 0x0600F806 RID: 63494 RVA: 0x0021F543 File Offset: 0x0021D743
	public void Init(string accountId)
	{
		this.AccountId = accountId;
	}

	// Token: 0x0400BE10 RID: 48656
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;
}
