using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200010A RID: 266
[Serializable]
public class NavTriangle
{
	// Token: 0x06000722 RID: 1826 RVA: 0x00283B9C File Offset: 0x00281D9C
	public NavTriangle(Func<int> getId, NavPoint p1, NavPoint p2, NavPoint p3)
	{
		this.Id = getId();
		this.Points.Add(p1);
		this.Points.Add(p2);
		this.Points.Add(p3);
		this.PosIndexes.Add(p1.Id);
		this.PosIndexes.Add(p2.Id);
		this.PosIndexes.Add(p3.Id);
		NavEdge navEdge = new NavEdge(getId(), p1, p2, this);
		NavEdge navEdge2 = new NavEdge(getId(), p2, p3, this);
		NavEdge navEdge3 = new NavEdge(getId(), p3, p1, this);
		this.NavEgdes = new List<NavEdge>();
		this.NavEgdes.Add(navEdge);
		this.NavEgdes.Add(navEdge2);
		this.NavEgdes.Add(navEdge3);
		this.EdgesIds.Add(navEdge.Id);
		this.EdgesIds.Add(navEdge2.Id);
		this.EdgesIds.Add(navEdge3.Id);
		this.method_1();
		this.method_0();
	}

	// Token: 0x06000723 RID: 1827 RVA: 0x00283CD4 File Offset: 0x00281ED4
	public void Restore(Dictionary<int, NavPoint> dc, Dictionary<int, NavEdge> dcEdge)
	{
		this.Points = new List<NavPoint>();
		foreach (int key in this.PosIndexes)
		{
			this.Points.Add(dc[key]);
		}
		this.NavEgdes = new List<NavEdge>();
		foreach (int key2 in this.EdgesIds)
		{
			NavEdge item = dcEdge[key2];
			this.NavEgdes.Add(item);
		}
	}

	// Token: 0x06000724 RID: 1828 RVA: 0x0017A2D1 File Offset: 0x001784D1
	public void AddPoint(NavPoint navPoint)
	{
		this.PosIndexes.Add(navPoint.Id);
		this.Points.Add(navPoint);
		this.method_1();
	}

	// Token: 0x06000725 RID: 1829 RVA: 0x0017A2F6 File Offset: 0x001784F6
	public void AddEdge(NavEdge edge)
	{
		this.EdgesIds.Add(edge.Id);
		this.NavEgdes.Add(edge);
		edge.Triangle = this;
		edge.IdTriangle = this.Id;
		this.method_0();
	}

	// Token: 0x06000726 RID: 1830 RVA: 0x00283D9C File Offset: 0x00281F9C
	public void DebugDraw(float up, Color color, float duration = 10f)
	{
		Vector3 vector = Vector3.up * up;
		foreach (NavEdge navEdge in this.NavEgdes)
		{
			Debug.DrawLine(navEdge.Point1.Pos + vector, vector + navEdge.Point2.Pos, color, duration);
		}
	}

	// Token: 0x06000727 RID: 1831 RVA: 0x00283E20 File Offset: 0x00282020
	public void method_0()
	{
		if (this.NavEgdes.Count != 3)
		{
			this.Size = -1f;
			return;
		}
		float magnitude = this.NavEgdes[0].GetMagnitude();
		float magnitude2 = this.NavEgdes[1].GetMagnitude();
		float magnitude3 = this.NavEgdes[2].GetMagnitude();
		float num = (magnitude + magnitude2 + magnitude3) * 0.5f;
		this.Size = Mathf.Sqrt(num * (num - magnitude) * (num - magnitude2) * (num - magnitude3));
	}

	// Token: 0x06000728 RID: 1832 RVA: 0x00283EA4 File Offset: 0x002820A4
	public void method_1()
	{
		if (this.Points.Count <= 0)
		{
			return;
		}
		Vector3 a = Vector3.zero;
		foreach (NavPoint navPoint in this.Points)
		{
			a += navPoint.Pos;
		}
		this.Position = a / (float)this.Points.Count;
	}

	// Token: 0x04000657 RID: 1623
	[NonSerialized]
	public List<NavEdge> NavEgdes;

	// Token: 0x04000658 RID: 1624
	[NonSerialized]
	public List<NavPoint> Points = new List<NavPoint>();

	// Token: 0x04000659 RID: 1625
	public Vector3 Position;

	// Token: 0x0400065A RID: 1626
	public List<int> PosIndexes = new List<int>();

	// Token: 0x0400065B RID: 1627
	public int Id;

	// Token: 0x0400065C RID: 1628
	public List<int> EdgesIds = new List<int>();

	// Token: 0x0400065D RID: 1629
	public float Size;
}
