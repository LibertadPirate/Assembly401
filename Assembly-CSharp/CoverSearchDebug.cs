using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000706 RID: 1798
public class CoverSearchDebug : MonoBehaviour
{
	// Token: 0x1700096B RID: 2411
	// (get) Token: 0x06003B58 RID: 15192 RVA: 0x0019ED33 File Offset: 0x0019CF33
	public List<CoverSearchDebugIteration> CoverSearchIterations
	{
		get
		{
			return this._coverSearchIterations;
		}
	}

	// Token: 0x06003B59 RID: 15193 RVA: 0x0019ED3B File Offset: 0x0019CF3B
	public void Awake()
	{
		CoverSearchDebug.Instance = this;
	}

	// Token: 0x06003B5A RID: 15194 RVA: 0x0035E160 File Offset: 0x0035C360
	public void SetCoverPointsDataCollector(GClass388 collector, Vector3 centerPoint, float radius, float deltaRadius)
	{
		if (this.gclass388_0 != collector)
		{
			this.gclass388_0 = collector;
		}
		if (this._coverSearchIterations.Count == 0 || this._coverSearchIterations[this._coverSearchIterations.Count - 1].CenterPoint.SqrDistance(centerPoint) > 0.25f)
		{
			CoverSearchDebugIteration coverSearchDebugIteration = new CoverSearchDebugIteration("Default");
			coverSearchDebugIteration.CoverPointGroups.Radius = 0.5f;
			this._coverSearchIterations.Add(coverSearchDebugIteration);
			coverSearchDebugIteration.CenterPoint = centerPoint;
		}
	}

	// Token: 0x06003B5B RID: 15195 RVA: 0x0035E1E4 File Offset: 0x0035C3E4
	public void ProcessAddNearGroups(HashSet<CustomNavigationPoint> nearGroups, int level, Vector3 centerPos, float sqrRadius, string searchLabel)
	{
		CoverSearchDebugIteration coverSearchDebugIteration;
		if (level == 0)
		{
			coverSearchDebugIteration = new CoverSearchDebugIteration("Default");
			this._coverSearchIterations.Add(coverSearchDebugIteration);
			coverSearchDebugIteration.CenterPoint = centerPos;
			coverSearchDebugIteration.CoverPointGroups.Radius = 0.5f;
			coverSearchDebugIteration.searchLabel = searchLabel;
		}
		else
		{
			coverSearchDebugIteration = this._coverSearchIterations[this._coverSearchIterations.Count - 1];
		}
		foreach (CustomNavigationPoint customNavigationPoint in nearGroups)
		{
			coverSearchDebugIteration.AddPointToIteration(customNavigationPoint.Position, level, sqrRadius);
		}
	}

	// Token: 0x06003B5C RID: 15196 RVA: 0x0019ED43 File Offset: 0x0019CF43
	public void SetResultCover(CustomNavigationPoint point)
	{
		if (point != null)
		{
			this._coverSearchIterations[this._coverSearchIterations.Count - 1].ResultCover = new Vector3?(point.Position);
		}
	}

	// Token: 0x06003B5D RID: 15197 RVA: 0x0035E290 File Offset: 0x0035C490
	public void OnDrawGizmos()
	{
		foreach (CoverSearchDebugIteration coverSearchDebugIteration in this._coverSearchIterations)
		{
			coverSearchDebugIteration.Draw();
		}
	}

	// Token: 0x040030CF RID: 12495
	public static CoverSearchDebug Instance;

	// Token: 0x040030D0 RID: 12496
	[SerializeField]
	private List<CoverSearchDebugIteration> _coverSearchIterations = new List<CoverSearchDebugIteration>();

	// Token: 0x040030D1 RID: 12497
	private GClass388 gclass388_0;
}
