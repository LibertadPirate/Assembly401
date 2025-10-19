using System;
using System.Collections.Generic;

// Token: 0x02000231 RID: 561
public abstract class GClass418
{
	// Token: 0x06000D97 RID: 3479 RVA: 0x0017E94D File Offset: 0x0017CB4D
	public void AddReachable(ReachableClass toAdd)
	{
		this._allReachables.Add(toAdd);
	}

	// Token: 0x06000D98 RID: 3480 RVA: 0x0017E95B File Offset: 0x0017CB5B
	public void DebugDraw()
	{
	}

	// Token: 0x06000D99 RID: 3481 RVA: 0x0017E95D File Offset: 0x0017CB5D
	public GClass418()
	{
	}

	// Token: 0x04000BB6 RID: 2998
	public List<ReachableClass> _allReachables = new List<ReachableClass>();
}
