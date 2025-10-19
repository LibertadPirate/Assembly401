using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Token: 0x020000FE RID: 254
[Serializable]
public class AIPointsCounter
{
	// Token: 0x060006DA RID: 1754 RVA: 0x0017A035 File Offset: 0x00178235
	public AIPointsCounter(AITriangleData triangle)
	{
		this.Triangle = triangle;
	}

	// Token: 0x060006DB RID: 1755 RVA: 0x0017A04F File Offset: 0x0017824F
	public void Add(NavEdge edge)
	{
		this._edges.Add(edge);
	}

	// Token: 0x060006DC RID: 1756 RVA: 0x00281730 File Offset: 0x0027F930
	public List<GClass377> CalculateSegments()
	{
		List<GClass374> list = new List<GClass374>();
		List<GClass375> list2 = new List<GClass375>();
		for (int i = 0; i < this._edges.Count - 1; i++)
		{
			GClass374 item = new GClass374(this._edges[i], new Func<GClass392, NavEdge, bool>(this.Triangle.AddCut), this.CorePointId);
			list.Add(item);
		}
		GClass374 s = list[list.Count - 1];
		GClass374 s2 = list[0];
		list2.Add(new GClass375(s, s2));
		for (int j = 0; j < list.Count - 1; j++)
		{
			s = list[j];
			s2 = list[j + 1];
			list2.Add(new GClass375(s, s2));
		}
		Dictionary<int, GClass377> dictionary = this.method_0(list2);
		int num = dictionary.Count + 100;
		List<GClass377> list3 = dictionary.Values.ToList<GClass377>();
		foreach (GClass374 gclass in list)
		{
			if (gclass.GroupId <= 0 && gclass.Magnitude > 2f)
			{
				GClass377 gclass2 = new GClass377(num++, this);
				gclass2.TryAdd(gclass, 180f);
				list3.Add(gclass2);
			}
		}
		return list3;
	}

	// Token: 0x060006DD RID: 1757 RVA: 0x00281890 File Offset: 0x0027FA90
	public Dictionary<int, GClass377> method_0(List<GClass375> pairs)
	{
		Dictionary<int, GClass377> dictionary = new Dictionary<int, GClass377>();
		int num = 1;
		pairs.Sort(new Comparison<GClass375>(this.method_1));
		foreach (GClass375 gclass in pairs)
		{
			if (gclass.S1.GroupId <= 0 || gclass.S2.GroupId <= 0)
			{
				if (gclass.S1.GroupId > 0)
				{
					dictionary[gclass.S1.GroupId].TryAdd(gclass.S2, gclass.Ang);
				}
				else if (gclass.S2.GroupId > 0)
				{
					dictionary[gclass.S2.GroupId].TryAdd(gclass.S1, gclass.Ang);
				}
				else
				{
					GClass377 gclass2 = new GClass377(num, this);
					if (gclass2.TryAdd(gclass))
					{
						dictionary.Add(gclass2.Id, gclass2);
					}
					num++;
				}
			}
		}
		return dictionary;
	}

	// Token: 0x060006DE RID: 1758 RVA: 0x0017A05D File Offset: 0x0017825D
	public int method_1(GClass375 x, GClass375 y)
	{
		if (x.Ang < y.Ang)
		{
			return 1;
		}
		if (x.Ang > y.Ang)
		{
			return -1;
		}
		return 0;
	}

	// Token: 0x060006DF RID: 1759 RVA: 0x002819A4 File Offset: 0x0027FBA4
	public void DebugDrawCounter(float duration = 10f)
	{
		Color cyan = Color.cyan;
		Vector3 b = Vector3.up * 0.3f;
		for (int i = 0; i < this._edges.Count; i++)
		{
			NavEdge navEdge = this._edges[i];
			NavPoint point = navEdge.Point1;
			NavPoint point2 = navEdge.Point2;
			Debug.DrawLine(point.Pos + b, point2.Pos + b, cyan, duration);
		}
	}

	// Token: 0x060006E0 RID: 1760 RVA: 0x00281A18 File Offset: 0x0027FC18
	public Vector3 GetCenterPoint()
	{
		Vector3 a = Vector3.zero;
		foreach (NavEdge navEdge in this._edges)
		{
			a += navEdge.GetPos();
		}
		return a / (float)this._edges.Count;
	}

	// Token: 0x060006E1 RID: 1761 RVA: 0x0017A080 File Offset: 0x00178280
	public NavPoint RandomPointFirst()
	{
		return this._edges.First<NavEdge>().Point1;
	}

	// Token: 0x060006E2 RID: 1762 RVA: 0x0017A092 File Offset: 0x00178292
	public void SetCorePoint(AICorePoint holderTestObject)
	{
		this.CorePointId = holderTestObject.Id;
	}

	// Token: 0x0400061D RID: 1565
	public const float POSSIBLE_TOTAL_ANG = 35f;

	// Token: 0x0400061E RID: 1566
	[NonSerialized]
	public const float MIN_SEGMENT_LENGHT_TO_ADD = 2f;

	// Token: 0x0400061F RID: 1567
	[SerializeField]
	public List<NavEdge> _edges = new List<NavEdge>();

	// Token: 0x04000620 RID: 1568
	public bool IsAlwaysGood;

	// Token: 0x04000621 RID: 1569
	[NonSerialized]
	public AITriangleData Triangle;

	// Token: 0x04000622 RID: 1570
	public int CorePointId;
}
