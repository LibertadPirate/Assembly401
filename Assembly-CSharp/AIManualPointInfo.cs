using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000200 RID: 512
public class AIManualPointInfo : MonoBehaviour
{
	// Token: 0x06000BE3 RID: 3043 RVA: 0x0017D8E3 File Offset: 0x0017BAE3
	public void Init()
	{
		this.SetCllidersToTrigers();
	}

	// Token: 0x06000BE4 RID: 3044 RVA: 0x0017D8EB File Offset: 0x0017BAEB
	public void Add(GroupPoint c)
	{
		c.Id = this.Points.Count;
		this.Points.Add(c);
	}

	// Token: 0x06000BE5 RID: 3045 RVA: 0x00296F48 File Offset: 0x00295148
	public void SetCllidersToTrigers()
	{
		BoxCollider[] excludableColliders = this.ExcludableColliders;
		for (int i = 0; i < excludableColliders.Length; i++)
		{
			excludableColliders[i].enabled = false;
		}
	}

	// Token: 0x06000BE6 RID: 3046 RVA: 0x0017D90A File Offset: 0x0017BB0A
	public void SetAlwaysDraw(bool alwaysDraw)
	{
		this._alwaysDraw = alwaysDraw;
	}

	// Token: 0x06000BE7 RID: 3047 RVA: 0x00296F74 File Offset: 0x00295174
	public void RemoveByExcutableColiders<T>(List<T> coreList, BoxCollider[] colliders) where T : IPositionPoint
	{
		List<T> list = new List<T>();
		for (int i = 0; i < coreList.Count; i++)
		{
			T item = coreList[i];
			bool flag = false;
			foreach (BoxCollider box in colliders)
			{
				if (GClass369.PointInOABB(item.Position, box))
				{
					flag = true;
				}
			}
			if (flag)
			{
				list.Remove(item);
				i--;
			}
		}
	}

	// Token: 0x06000BE8 RID: 3048 RVA: 0x0017D913 File Offset: 0x0017BB13
	public void OnDrawGizmosSelected()
	{
		if (!this._alwaysDraw)
		{
			this.method_0();
		}
	}

	// Token: 0x06000BE9 RID: 3049 RVA: 0x0017D923 File Offset: 0x0017BB23
	public void OnDrawGizmos()
	{
		if (this._alwaysDraw)
		{
			this.method_0();
		}
	}

	// Token: 0x06000BEA RID: 3050 RVA: 0x00296FE8 File Offset: 0x002951E8
	public void method_0()
	{
		foreach (GroupPoint groupPoint in this.Points)
		{
			if (this.MinDefenceLevelToDraw > 0f)
			{
				Gizmos.color = new Color(0.9f, 0.2f, 0.2f, 0.5f);
			}
			groupPoint.DrawGizmos(this.DrawWithEdges, this.DrawWithCore, -1f);
		}
	}

	// Token: 0x06000BEB RID: 3051 RVA: 0x0017D933 File Offset: 0x0017BB33
	public void method_1()
	{
	}

	// Token: 0x06000BEC RID: 3052 RVA: 0x00297078 File Offset: 0x00295278
	public void method_2(List<GroupPoint> coreList, List<GroupPoint> mergedList)
	{
		List<GroupPoint> list = new List<GroupPoint>();
		foreach (GroupPoint groupPoint in coreList)
		{
			foreach (GroupPoint groupPoint2 in mergedList)
			{
				if ((groupPoint.Position - groupPoint2.Position).sqrMagnitude < 0.3f)
				{
					list.Add(groupPoint2);
				}
			}
		}
		if (list.Count > 0)
		{
			Debug.LogError("Optimized merged" + list.Count.ToString() + "  points");
			foreach (GroupPoint item in list.ToArray())
			{
				mergedList.Remove(item);
			}
			return;
		}
		Debug.Log("All fine. NOthing to optimize");
	}

	// Token: 0x06000BED RID: 3053 RVA: 0x0029718C File Offset: 0x0029538C
	public void method_3()
	{
		List<GroupPoint> list = new List<GroupPoint>();
		for (int i = 0; i < this.Points.Count; i++)
		{
			GroupPoint groupPoint = this.Points[i];
			for (int j = i + 1; j < this.Points.Count; j++)
			{
				GroupPoint groupPoint2 = this.Points[j];
				if ((groupPoint2.Position - groupPoint.Position).sqrMagnitude < 0.3f)
				{
					list.Add(groupPoint2);
				}
			}
		}
		if (list.Count > 0)
		{
			Debug.LogError("Optimized self " + list.Count.ToString() + "  points");
			foreach (GroupPoint item in list.ToArray())
			{
				this.Points.Remove(item);
			}
			return;
		}
		Debug.Log("All fine. NOthing to optimize");
	}

	// Token: 0x04000A91 RID: 2705
	public const int MANUAL_ZONE_START_ID = 100000;

	// Token: 0x04000A92 RID: 2706
	public bool _alwaysDraw;

	// Token: 0x04000A93 RID: 2707
	public bool DrawWithEdges;

	// Token: 0x04000A94 RID: 2708
	public bool DrawWithCore;

	// Token: 0x04000A95 RID: 2709
	public float MinDefenceLevelToDraw;

	// Token: 0x04000A96 RID: 2710
	public BoxCollider[] ExcludableColliders;

	// Token: 0x04000A97 RID: 2711
	public List<GroupPoint> Points = new List<GroupPoint>(100);
}
