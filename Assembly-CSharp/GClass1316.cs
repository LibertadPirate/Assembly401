using System;

// Token: 0x02000CD4 RID: 3284
public class GClass1316 : GClass1315
{
	// Token: 0x060065B0 RID: 26032 RVA: 0x001BC150 File Offset: 0x001BA350
	public GClass1316(string name, int hash, int defaultStateHash) : base(name, hash, defaultStateHash)
	{
		this.LayerWeight = 1f;
	}

	// Token: 0x17000E38 RID: 3640
	// (get) Token: 0x060065B1 RID: 26033 RVA: 0x001BC166 File Offset: 0x001BA366
	public override GClass1313 ParentStateMachine
	{
		get
		{
			return this.FastAnimatorControllerClass;
		}
	}

	// Token: 0x060065B2 RID: 26034 RVA: 0x001BC16E File Offset: 0x001BA36E
	public override string ToString()
	{
		return string.Format("{0}, Weight: {1}", base.ToString(), this.LayerWeight);
	}

	// Token: 0x060065B3 RID: 26035 RVA: 0x001BC18B File Offset: 0x001BA38B
	public override void Dispose(bool disposing)
	{
		if (disposing)
		{
			this.FastAnimatorControllerClass = null;
		}
		base.Dispose(disposing);
	}

	// Token: 0x04005982 RID: 22914
	[NonSerialized]
	public FastAnimatorControllerClass FastAnimatorControllerClass;

	// Token: 0x04005983 RID: 22915
	public float LayerWeight;
}
