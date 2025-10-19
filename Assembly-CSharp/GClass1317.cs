using System;

// Token: 0x02000CD5 RID: 3285
public class GClass1317 : GClass1315
{
	// Token: 0x060065B4 RID: 26036 RVA: 0x001BC19E File Offset: 0x001BA39E
	public GClass1317(string name, int hash, int defaultStateHash) : base(name, hash, defaultStateHash)
	{
	}

	// Token: 0x17000E39 RID: 3641
	// (get) Token: 0x060065B5 RID: 26037 RVA: 0x001BC1A9 File Offset: 0x001BA3A9
	public override GClass1313 ParentStateMachine
	{
		get
		{
			return this.Gclass1315_0;
		}
	}

	// Token: 0x060065B6 RID: 26038 RVA: 0x001BC1B1 File Offset: 0x001BA3B1
	public override void Dispose(bool disposing)
	{
		if (disposing)
		{
			this.Gclass1315_0 = null;
		}
		base.Dispose(disposing);
	}

	// Token: 0x04005984 RID: 22916
	[NonSerialized]
	public GClass1315 Gclass1315_0;
}
