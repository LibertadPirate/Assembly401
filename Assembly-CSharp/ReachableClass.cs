using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000232 RID: 562
public class ReachableClass
{
	// Token: 0x17000366 RID: 870
	// (get) Token: 0x06000D9A RID: 3482 RVA: 0x0017E970 File Offset: 0x0017CB70
	public int Count
	{
		get
		{
			return this.Points.Count;
		}
	}

	// Token: 0x17000367 RID: 871
	// (get) Token: 0x06000D9B RID: 3483 RVA: 0x0017E97D File Offset: 0x0017CB7D
	// (set) Token: 0x06000D9C RID: 3484 RVA: 0x0017E985 File Offset: 0x0017CB85
	public bool Deprecate { get; set; }

	// Token: 0x06000D9D RID: 3485 RVA: 0x0017E98E File Offset: 0x0017CB8E
	public ReachableClass(int id, GClass418 baseReachablEditor)
	{
		this.Id = id;
		baseReachablEditor.AddReachable(this);
		Debug.Log(string.Format("Create group :{0}", this.Id));
	}

	// Token: 0x06000D9E RID: 3486 RVA: 0x0017E9C9 File Offset: 0x0017CBC9
	public void Add(NavGraphEditorPoint p)
	{
		this.Points.Add(p);
		p.Reachable = this;
		Debug.Log(string.Format("Group :{0}   Add:{1}", this.Id, p.Id));
	}

	// Token: 0x06000D9F RID: 3487 RVA: 0x0017EA04 File Offset: 0x0017CC04
	public void SetDeprecated()
	{
		this.Deprecate = true;
		Debug.Log(string.Format("Set deprecated  {0}", this.Id));
	}

	// Token: 0x06000DA0 RID: 3488 RVA: 0x0017EA27 File Offset: 0x0017CC27
	public bool IsReach(NavGraphEditorPoint finalPoint)
	{
		return finalPoint.Reachable.Id == this.Id;
	}

	// Token: 0x04000BB7 RID: 2999
	public HashSet<NavGraphEditorPoint> Points = new HashSet<NavGraphEditorPoint>();

	// Token: 0x04000BB8 RID: 3000
	public int Id;

	// Token: 0x04000BB9 RID: 3001
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;
}
