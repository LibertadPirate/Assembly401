using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x0200023C RID: 572
public class GClass421
{
	// Token: 0x06000E08 RID: 3592 RVA: 0x002A0194 File Offset: 0x0029E394
	public GClass421(NavGraphEditorPoint from, NavGraphEditorPoint to, NavGraphContainer container, bool calcNow)
	{
		if (!container.IsInited)
		{
			container.RefreshData();
		}
		this.NavGraphContainer_0 = container;
		this.NavGraphEditorPoint_0 = from;
		this.NavGraphEditorPoint_1 = to;
		if (from.ClosestPointsWaysArray == null)
		{
			Debug.LogError("wrong data ways   from.ClosestPointsHash == null");
			return;
		}
		if (calcNow)
		{
			FloatContainer from2 = new FloatContainer(0f, null, this.NavGraphEditorPoint_0);
			this.method_1(from2);
		}
	}

	// Token: 0x06000E09 RID: 3593 RVA: 0x002A0210 File Offset: 0x0029E410
	public float CalcDist()
	{
		if (!this.Bool_0)
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < this.List_0.Count - 1; i++)
		{
			FloatContainer floatContainer = this.List_0[i];
			FloatContainer floatContainer2 = this.List_0[i + 1];
			float num2 = Vector3.Distance(floatContainer.Position, floatContainer2.Position);
			num += num2;
		}
		return num;
	}

	// Token: 0x06000E0A RID: 3594 RVA: 0x002A027C File Offset: 0x0029E47C
	public bool Calc(out List<NavGraphEditorPoint> resWay)
	{
		FloatContainer from = new FloatContainer(0f, null, this.NavGraphEditorPoint_0);
		this.method_1(from);
		resWay = new List<NavGraphEditorPoint>();
		if (this.Bool_0)
		{
			foreach (FloatContainer floatContainer in this.List_0)
			{
				resWay.Add(floatContainer.Owner);
			}
		}
		return this.Bool_0;
	}

	// Token: 0x06000E0B RID: 3595 RVA: 0x002A0304 File Offset: 0x0029E504
	public void OnDrawGizmosSelected()
	{
		if (this.List_0 != null)
		{
			Gizmos.color = Color.green;
			Vector3 center = this.NavGraphEditorPoint_1.Position + Vector3.up;
			Gizmos.DrawSphere(center, 0.2f);
			Gizmos.DrawSphere(center, 0.1f);
			Gizmos.color = Color.yellow;
			Vector3 center2 = this.NavGraphEditorPoint_0.Position + Vector3.up;
			Gizmos.DrawSphere(center2, 0.2f);
			Gizmos.DrawSphere(center2, 0.1f);
			for (int i = 0; i < this.List_0.Count - 1; i++)
			{
				FloatContainer floatContainer = this.List_0[i];
				FloatContainer floatContainer2 = this.List_0[i + 1];
				Gizmos.color = Color.red;
				Gizmos.DrawLine(floatContainer.Owner.Position + Vector3.up, floatContainer2.Owner.Position + Vector3.up);
			}
		}
	}

	// Token: 0x06000E0C RID: 3596 RVA: 0x0017EFA1 File Offset: 0x0017D1A1
	public int CountCorners()
	{
		if (this.List_0 == null)
		{
			return 0;
		}
		return this.List_0.Count;
	}

	// Token: 0x06000E0D RID: 3597 RVA: 0x002A03F0 File Offset: 0x0029E5F0
	public void method_0(bool arg1, FloatContainer lastPoint)
	{
		this.Bool_0 = arg1;
		if (arg1)
		{
			bool flag = false;
			int num = 0;
			FloatContainer floatContainer = lastPoint;
			this.List_0 = new List<FloatContainer>();
			this.List_0.Add(floatContainer);
			while (!flag && num < 1000)
			{
				if (floatContainer.PrevPoint == null)
				{
					flag = true;
				}
				else
				{
					floatContainer = floatContainer.PrevPoint;
					this.List_0.Add(floatContainer);
					num++;
				}
			}
			for (int i = 0; i < this.List_0.Count - 1; i++)
			{
				FloatContainer floatContainer2 = this.List_0[i];
				FloatContainer floatContainer3 = this.List_0[i + 1];
			}
		}
	}

	// Token: 0x06000E0E RID: 3598 RVA: 0x002A048C File Offset: 0x0029E68C
	public void method_1(FloatContainer from)
	{
		if (this.Int_0 > 300)
		{
			this.method_0(false, from);
			return;
		}
		this.Int_0++;
		if (!this.SortedSet_0.Remove(from) && this.Int_0 > 2)
		{
			FloatContainer floatContainer = this.SortedSet_0.First<FloatContainer>();
			Debug.LogError(string.Format("EXTRA EXIT   first:{0}  from:{1}", floatContainer.GetHashCode(), from.GetHashCode()));
			this.method_0(false, from);
			return;
		}
		if (!this.method_2(from))
		{
			if (this.SortedSet_0.Count == 0)
			{
				this.method_0(false, from);
				return;
			}
			FloatContainer from2 = this.SortedSet_0.First<FloatContainer>();
			this.method_1(from2);
		}
	}

	// Token: 0x06000E0F RID: 3599 RVA: 0x002A0540 File Offset: 0x0029E740
	public bool method_2(FloatContainer from)
	{
		foreach (NavGraphEditorPointWay navGraphEditorPointWay in from.Owner.ClosestPointsWaysArray)
		{
			NavGraphEditorPoint targetPoint = navGraphEditorPointWay.TargetPoint;
			NavGraphEditorPath path = navGraphEditorPointWay.Path;
			if (targetPoint == this.NavGraphEditorPoint_1)
			{
				this.method_0(true, new FloatContainer(path.Dist, from, targetPoint));
				return true;
			}
			float sqrMagnitude = (targetPoint.Position - this.NavGraphEditorPoint_1.Position).sqrMagnitude;
			if (!this.HashSet_0.Contains(targetPoint.Id))
			{
				float val = sqrMagnitude + path.Dist * 1f;
				targetPoint.FloatContainer = new FloatContainer(val, from, targetPoint);
				this.SortedSet_0.Add(targetPoint.FloatContainer);
				this.HashSet_0.Add(targetPoint.Id);
			}
		}
		return false;
	}

	// Token: 0x04000C06 RID: 3078
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04000C07 RID: 3079
	[NonSerialized]
	public NavGraphEditorPoint NavGraphEditorPoint_0;

	// Token: 0x04000C08 RID: 3080
	[NonSerialized]
	public NavGraphEditorPoint NavGraphEditorPoint_1;

	// Token: 0x04000C09 RID: 3081
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x04000C0A RID: 3082
	[NonSerialized]
	public SortedSet<FloatContainer> SortedSet_0 = new SortedSet<FloatContainer>();

	// Token: 0x04000C0B RID: 3083
	[NonSerialized]
	public int Int_0;

	// Token: 0x04000C0C RID: 3084
	[NonSerialized]
	public NavGraphContainer NavGraphContainer_0;

	// Token: 0x04000C0D RID: 3085
	[NonSerialized]
	public List<FloatContainer> List_0;

	// Token: 0x04000C0E RID: 3086
	[NonSerialized]
	public bool Bool_0;
}
