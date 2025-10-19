using System;

// Token: 0x02000126 RID: 294
[Serializable]
public struct NavGraphFindDebugPointInfo
{
	// Token: 0x060007CA RID: 1994 RVA: 0x0017A7AF File Offset: 0x001789AF
	public string GetInfo()
	{
		return string.Format(" {0} {1}", this.Id, this.Cause.ToString());
	}

	// Token: 0x040006F6 RID: 1782
	public ENavGraphFindRemoveCause Cause;

	// Token: 0x040006F7 RID: 1783
	public int Id;
}
