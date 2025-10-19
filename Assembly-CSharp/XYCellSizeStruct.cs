using System;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020005CE RID: 1486
public struct XYCellSizeStruct
{
	// Token: 0x0600308E RID: 12430 RVA: 0x003340B0 File Offset: 0x003322B0
	public static float Distance(XYCellSizeStruct a, XYCellSizeStruct b)
	{
		return (a - b).Length;
	}

	// Token: 0x0600308F RID: 12431 RVA: 0x00196CEA File Offset: 0x00194EEA
	public static XYCellSizeStruct operator +(XYCellSizeStruct a, XYCellSizeStruct b)
	{
		return new XYCellSizeStruct(a.X + b.X, a.Y + b.Y);
	}

	// Token: 0x06003090 RID: 12432 RVA: 0x00196D0B File Offset: 0x00194F0B
	public static XYCellSizeStruct operator -(XYCellSizeStruct a, XYCellSizeStruct b)
	{
		return new XYCellSizeStruct(a.X - b.X, a.Y - b.Y);
	}

	// Token: 0x06003091 RID: 12433 RVA: 0x00196D2C File Offset: 0x00194F2C
	public static XYCellSizeStruct operator -(XYCellSizeStruct a)
	{
		return new XYCellSizeStruct(-a.X, -a.Y);
	}

	// Token: 0x06003092 RID: 12434 RVA: 0x00196D41 File Offset: 0x00194F41
	public static XYCellSizeStruct operator *(XYCellSizeStruct a, float d)
	{
		return new XYCellSizeStruct((int)((float)a.X * d), (int)((float)a.Y * d));
	}

	// Token: 0x06003093 RID: 12435 RVA: 0x00196D5C File Offset: 0x00194F5C
	public static XYCellSizeStruct operator *(XYCellSizeStruct a, int d)
	{
		return new XYCellSizeStruct(a.X * d, a.Y * d);
	}

	// Token: 0x06003094 RID: 12436 RVA: 0x00196D73 File Offset: 0x00194F73
	public static XYCellSizeStruct operator *(float d, XYCellSizeStruct a)
	{
		return a * d;
	}

	// Token: 0x06003095 RID: 12437 RVA: 0x00196D7C File Offset: 0x00194F7C
	public static XYCellSizeStruct operator *(int d, XYCellSizeStruct a)
	{
		return a * d;
	}

	// Token: 0x06003096 RID: 12438 RVA: 0x00196D85 File Offset: 0x00194F85
	public static XYCellSizeStruct operator *(XYCellSizeStruct a, XYCellSizeStruct b)
	{
		return new XYCellSizeStruct(a.X * b.X, a.Y * b.Y);
	}

	// Token: 0x06003097 RID: 12439 RVA: 0x00196DA6 File Offset: 0x00194FA6
	public static XYCellSizeStruct operator /(XYCellSizeStruct a, float d)
	{
		return new XYCellSizeStruct((int)((float)a.X / d), (int)((float)a.Y / d));
	}

	// Token: 0x06003098 RID: 12440 RVA: 0x00196DC1 File Offset: 0x00194FC1
	public static XYCellSizeStruct operator /(XYCellSizeStruct a, int d)
	{
		return new XYCellSizeStruct(a.X / d, a.Y / d);
	}

	// Token: 0x06003099 RID: 12441 RVA: 0x00196DD8 File Offset: 0x00194FD8
	public static bool operator ==(XYCellSizeStruct lhs, XYCellSizeStruct rhs)
	{
		return lhs.X == rhs.X && lhs.Y == rhs.Y;
	}

	// Token: 0x0600309A RID: 12442 RVA: 0x00196DF8 File Offset: 0x00194FF8
	public static bool operator !=(XYCellSizeStruct lhs, XYCellSizeStruct rhs)
	{
		return lhs.X != rhs.X || lhs.Y != rhs.Y;
	}

	// Token: 0x17000820 RID: 2080
	// (get) Token: 0x0600309B RID: 12443 RVA: 0x00196E1B File Offset: 0x0019501B
	public float Length
	{
		get
		{
			return (float)Math.Sqrt((double)(this.X * this.X + this.Y * this.Y));
		}
	}

	// Token: 0x0600309C RID: 12444 RVA: 0x00196E3F File Offset: 0x0019503F
	public XYCellSizeStruct(int x, int y)
	{
		this.X = x;
		this.Y = y;
	}

	// Token: 0x0600309D RID: 12445 RVA: 0x003340CC File Offset: 0x003322CC
	public override bool Equals([CanBeNull] object other)
	{
		if (!(other is XYCellSizeStruct))
		{
			return false;
		}
		XYCellSizeStruct xycellSizeStruct = (XYCellSizeStruct)other;
		return this.X.Equals(xycellSizeStruct.X) && this.Y.Equals(xycellSizeStruct.Y);
	}

	// Token: 0x0600309E RID: 12446 RVA: 0x00196E4F File Offset: 0x0019504F
	public override int GetHashCode()
	{
		return this.X.GetHashCode() ^ this.Y.GetHashCode() << 2;
	}

	// Token: 0x0600309F RID: 12447 RVA: 0x00196E6A File Offset: 0x0019506A
	public override string ToString()
	{
		return string.Format("({0}, {1})", this.X, this.Y);
	}

	// Token: 0x060030A0 RID: 12448 RVA: 0x00196E8C File Offset: 0x0019508C
	public string ToString(string format)
	{
		return string.Format("({0}, {1})", this.X.ToString(format), this.Y.ToString(format));
	}

	// Token: 0x060030A1 RID: 12449 RVA: 0x00196EB0 File Offset: 0x001950B0
	public static implicit operator Vector2(XYCellSizeStruct intVec2)
	{
		return new Vector2((float)intVec2.X, (float)intVec2.Y);
	}

	// Token: 0x04002659 RID: 9817
	public int X;

	// Token: 0x0400265A RID: 9818
	public int Y;
}
