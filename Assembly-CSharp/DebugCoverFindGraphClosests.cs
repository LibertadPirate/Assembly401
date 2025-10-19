using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000105 RID: 261
public class DebugCoverFindGraphClosests : Interface0
{
	// Token: 0x170001D3 RID: 467
	// (get) Token: 0x06000703 RID: 1795 RVA: 0x0017A188 File Offset: 0x00178388
	public List<GroupPointSearchData> Checked
	{
		get
		{
			return this.SearchedPoints;
		}
	}

	// Token: 0x170001D4 RID: 468
	// (get) Token: 0x06000704 RID: 1796 RVA: 0x0017A190 File Offset: 0x00178390
	public Vector3 PositionStart
	{
		get
		{
			return this.StartPos;
		}
	}

	// Token: 0x06000705 RID: 1797 RVA: 0x0028324C File Offset: 0x0028144C
	public void UpdateList(GClass368<GroupPointSearchData> list, Vector3 startPos, CustomNavigationPoint taken)
	{
		this.TimeSetted = Time.time;
		this.StartPos = startPos;
		if (GClass396.Instance.IsTraceEnable())
		{
			this.SearchedPoints.Clear();
			foreach (GroupPointSearchData item in list.AllData())
			{
				this.SearchedPoints.Add(item);
			}
			if (this.SearchedPoints.Count == 0)
			{
				this.SearchedPoints.Add(new GroupPointSearchData(taken.GroupPoint, 1f));
			}
		}
	}

	// Token: 0x06000706 RID: 1798 RVA: 0x002832F8 File Offset: 0x002814F8
	public void GizmosDrawBySteps(int debugLastCoverDrawSteps)
	{
		Vector3 vector = this.StartPos + Vector3.up;
		Gizmos.color = Color.yellow;
		Gizmos.DrawSphere(vector, 0.3f);
		Gizmos.DrawRay(vector, Vector3.up * 100f);
		Gizmos.color = Color.red;
		new Vector3(0.1f, 5f, 0.1f);
		int num = 0;
		while (num < this.SearchedPoints.Count && num < debugLastCoverDrawSteps)
		{
			GroupPointSearchData groupPointSearchData = this.SearchedPoints[num];
			Vector3 center = groupPointSearchData.Point.Position + Vector3.up;
			Gizmos.color = Color.cyan;
			Gizmos.DrawSphere(center, 0.2f);
			Gizmos.color = DebugCoverFindGraphSearchData.GetColorByCause(groupPointSearchData.Cause);
			Gizmos.DrawWireSphere(center, 0.3f);
			num++;
		}
	}

	// Token: 0x0400063D RID: 1597
	[NonSerialized]
	public List<GroupPointSearchData> SearchedPoints = new List<GroupPointSearchData>();

	// Token: 0x0400063E RID: 1598
	[NonSerialized]
	public Vector3 StartPos;

	// Token: 0x0400063F RID: 1599
	public float TimeSetted;
}
