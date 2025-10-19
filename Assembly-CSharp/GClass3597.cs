using System;
using System.Runtime.CompilerServices;

// Token: 0x02001C15 RID: 7189
public class GClass3597
{
	// Token: 0x17002584 RID: 9604
	// (get) Token: 0x0600DA38 RID: 55864 RVA: 0x00208777 File Offset: 0x00206977
	// (set) Token: 0x0600DA39 RID: 55865 RVA: 0x0020877F File Offset: 0x0020697F
	public bool CanPersueAxeman { get; set; }

	// Token: 0x17002585 RID: 9605
	// (get) Token: 0x0600DA3A RID: 55866 RVA: 0x00208788 File Offset: 0x00206988
	// (set) Token: 0x0600DA3B RID: 55867 RVA: 0x00208790 File Offset: 0x00206990
	public bool IsOnline { get; set; }

	// Token: 0x0600DA3C RID: 55868 RVA: 0x00208799 File Offset: 0x00206999
	public GClass3597(bool online)
	{
		this.IsOnline = online;
		this.CanPersueAxeman = online;
	}

	// Token: 0x0400A6FC RID: 42748
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400A6FD RID: 42749
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
