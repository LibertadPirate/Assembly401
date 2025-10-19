using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

// Token: 0x02000108 RID: 264
[Serializable]
public class NavEdge
{
	// Token: 0x170001D9 RID: 473
	// (get) Token: 0x06000711 RID: 1809 RVA: 0x0017A1C0 File Offset: 0x001783C0
	// (set) Token: 0x06000712 RID: 1810 RVA: 0x0017A1C8 File Offset: 0x001783C8
	public bool Deleted { get; set; }

	// Token: 0x170001DA RID: 474
	// (get) Token: 0x06000713 RID: 1811 RVA: 0x0017A1D1 File Offset: 0x001783D1
	public bool HavePair
	{
		get
		{
			return this.Pair != null;
		}
	}

	// Token: 0x06000714 RID: 1812 RVA: 0x0017A1DC File Offset: 0x001783DC
	public NavEdge(int id, NavPoint p1, NavPoint p2, NavTriangle triangle)
	{
		this.Id = id;
		this.method_0(p1, p2);
		if (triangle != null)
		{
			this.Triangle = triangle;
			this.IdTriangle = this.Triangle.Id;
		}
	}

	// Token: 0x06000715 RID: 1813 RVA: 0x00283924 File Offset: 0x00281B24
	public void CalcCompareString(int halfSize)
	{
		int value;
		int value2;
		if (this.Idpoint1 < this.Idpoint2)
		{
			value = this.Idpoint1;
			value2 = this.Idpoint2;
		}
		else
		{
			value2 = this.Idpoint1;
			value = this.Idpoint2;
		}
		int length = value2.ToString().Length;
		int num = halfSize - length;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(value);
		for (int i = 0; i < num; i++)
		{
			stringBuilder.Append(0);
		}
		stringBuilder.Append(value2);
		string s = stringBuilder.ToString();
		this.IdToCompare = int.Parse(s);
	}

	// Token: 0x06000716 RID: 1814 RVA: 0x0017A210 File Offset: 0x00178410
	public void Restore(Dictionary<int, NavPoint> dc, Dictionary<int, NavTriangle> dcTriang)
	{
		this.Point1 = dc[this.Idpoint1];
		this.Point2 = dc[this.Idpoint2];
		this.Triangle = dcTriang[this.IdTriangle];
	}

	// Token: 0x06000717 RID: 1815 RVA: 0x002839B8 File Offset: 0x00281BB8
	public float GetMagnitude()
	{
		this.Magnitude = (this.Point1.Pos - this.Point2.Pos).magnitude;
		return this.Magnitude;
	}

	// Token: 0x06000718 RID: 1816 RVA: 0x0017A248 File Offset: 0x00178448
	public NavPoint GetOther(NavPoint key)
	{
		if (key.Id == this.Point1.Id)
		{
			return this.Point2;
		}
		return this.Point1;
	}

	// Token: 0x06000719 RID: 1817 RVA: 0x0017A26A File Offset: 0x0017846A
	public void MarkDeleted()
	{
		this.Deleted = true;
	}

	// Token: 0x0600071A RID: 1818 RVA: 0x002839F4 File Offset: 0x00281BF4
	public void DebugDraw(float up, Color? color = null)
	{
		if (color == null)
		{
			color = new Color?(Color.blue);
		}
		Debug.DrawLine(this.Point1.Pos + Vector3.up * up, this.Point2.Pos + Vector3.up * up, color.Value, 5f);
	}

	// Token: 0x0600071B RID: 1819 RVA: 0x00283A60 File Offset: 0x00281C60
	public override string ToString()
	{
		if (this.Deleted)
		{
			return string.Format("Edge DELETED id:{0}", this.Id);
		}
		return string.Format("Edge {0} ({1}_{2}) Pair:{3}", new object[]
		{
			this.Id,
			this.Idpoint1,
			this.Idpoint2,
			this.HavePair
		});
	}

	// Token: 0x0600071C RID: 1820 RVA: 0x0017A273 File Offset: 0x00178473
	public Vector3 GetPos()
	{
		return (this.Point1.Pos + this.Point2.Pos) * 0.5f;
	}

	// Token: 0x0600071D RID: 1821 RVA: 0x00283AD4 File Offset: 0x00281CD4
	public float CalcDist()
	{
		return (this.Point1.Pos - this.Point2.Pos).magnitude;
	}

	// Token: 0x0600071E RID: 1822 RVA: 0x00283B04 File Offset: 0x00281D04
	public void ChangePoints(NavPoint toRemove, NavPoint connectTo)
	{
		NavPoint p;
		NavPoint p2;
		if (this.Point1.Id == toRemove.Id)
		{
			p = connectTo;
			p2 = this.Point2;
		}
		else
		{
			p2 = connectTo;
			p = this.Point1;
		}
		this.method_0(p, p2);
	}

	// Token: 0x0600071F RID: 1823 RVA: 0x00283B40 File Offset: 0x00281D40
	public void method_0(NavPoint p1, NavPoint p2)
	{
		if (p1.Id < p2.Id)
		{
			this.Point1 = p1;
			this.Point2 = p2;
		}
		else
		{
			this.Point1 = p2;
			this.Point2 = p1;
		}
		this.Idpoint1 = this.Point1.Id;
		this.Idpoint2 = this.Point2.Id;
	}

	// Token: 0x04000647 RID: 1607
	[NonSerialized]
	public NavPoint Point1;

	// Token: 0x04000648 RID: 1608
	[NonSerialized]
	public NavPoint Point2;

	// Token: 0x04000649 RID: 1609
	[NonSerialized]
	public NavTriangle Triangle;

	// Token: 0x0400064A RID: 1610
	[NonSerialized]
	public NavEdge Pair;

	// Token: 0x0400064B RID: 1611
	[NonSerialized]
	public int IdToCompare;

	// Token: 0x0400064C RID: 1612
	[NonSerialized]
	public float Magnitude;

	// Token: 0x0400064D RID: 1613
	public int Idpoint1;

	// Token: 0x0400064E RID: 1614
	public int Idpoint2;

	// Token: 0x0400064F RID: 1615
	public int IdTriangle;

	// Token: 0x04000650 RID: 1616
	public int Id;
}
