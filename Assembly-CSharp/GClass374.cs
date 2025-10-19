using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x020000FA RID: 250
public class GClass374
{
	// Token: 0x170001C8 RID: 456
	// (get) Token: 0x060006B7 RID: 1719 RVA: 0x00179E39 File Offset: 0x00178039
	// (set) Token: 0x060006B8 RID: 1720 RVA: 0x00179E41 File Offset: 0x00178041
	public GClass374 Left { get; set; }

	// Token: 0x170001C9 RID: 457
	// (get) Token: 0x060006B9 RID: 1721 RVA: 0x00179E4A File Offset: 0x0017804A
	// (set) Token: 0x060006BA RID: 1722 RVA: 0x00179E52 File Offset: 0x00178052
	public GClass374 Right { get; set; }

	// Token: 0x170001CA RID: 458
	// (get) Token: 0x060006BB RID: 1723 RVA: 0x00179E5B File Offset: 0x0017805B
	// (set) Token: 0x060006BC RID: 1724 RVA: 0x00179E63 File Offset: 0x00178063
	public float LeftAng { get; set; }

	// Token: 0x170001CB RID: 459
	// (get) Token: 0x060006BD RID: 1725 RVA: 0x00179E6C File Offset: 0x0017806C
	// (set) Token: 0x060006BE RID: 1726 RVA: 0x00179E74 File Offset: 0x00178074
	public float RightAng { get; set; }

	// Token: 0x170001CC RID: 460
	// (get) Token: 0x060006BF RID: 1727 RVA: 0x00179E7D File Offset: 0x0017807D
	// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00179E85 File Offset: 0x00178085
	public int GroupId { get; set; }

	// Token: 0x170001CD RID: 461
	// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00179E8E File Offset: 0x0017808E
	// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00179E96 File Offset: 0x00178096
	public float Magnitude { get; set; }

	// Token: 0x060006C3 RID: 1731 RVA: 0x00281248 File Offset: 0x0027F448
	public GClass374(NavEdge edge, Func<GClass392, NavEdge, bool> cutEdge, int corePointId)
	{
		this.CorePointId = corePointId;
		this.Func_0 = cutEdge;
		this.P1 = edge.Point1;
		this.P2 = edge.Point2;
		this.NavEdge_0 = edge;
		this.Magnitude = (this.P1.Pos - this.P2.Pos).magnitude;
	}

	// Token: 0x060006C4 RID: 1732 RVA: 0x00179E9F File Offset: 0x0017809F
	public void SetLeft(GClass374 segment, float ang)
	{
		this.Left = segment;
		this.LeftAng = ang;
	}

	// Token: 0x060006C5 RID: 1733 RVA: 0x00179EAF File Offset: 0x001780AF
	public void SetRight(GClass374 segment, float ang)
	{
		this.Right = segment;
		this.LeftAng = ang;
	}

	// Token: 0x060006C6 RID: 1734 RVA: 0x00179EBF File Offset: 0x001780BF
	public NavPoint GetOther(NavPoint prevPoint)
	{
		if (this.P1 == prevPoint)
		{
			return this.P2;
		}
		return this.P1;
	}

	// Token: 0x060006C7 RID: 1735 RVA: 0x00179ED7 File Offset: 0x001780D7
	public Vector3 OrtNoraml()
	{
		return GClass855.Rotate90(GClass855.NormalizeFastSelf(this.P1.Pos - this.P2.Pos), GClass855.SideTurn.left);
	}

	// Token: 0x060006C8 RID: 1736 RVA: 0x00179EFF File Offset: 0x001780FF
	public void DebugDraw(Vector3 offset)
	{
		Debug.DrawLine(this.P1.Pos + offset, this.P2.Pos + offset, Color.cyan, 10f);
	}

	// Token: 0x060006C9 RID: 1737 RVA: 0x00179F32 File Offset: 0x00178132
	public bool CreatedPoint(GClass392 np1)
	{
		return this.Func_0(np1, this.NavEdge_0);
	}

	// Token: 0x04000607 RID: 1543
	public NavPoint P1;

	// Token: 0x04000608 RID: 1544
	public NavPoint P2;

	// Token: 0x04000609 RID: 1545
	[CompilerGenerated]
	[NonSerialized]
	public GClass374 Gclass374_0;

	// Token: 0x0400060A RID: 1546
	[CompilerGenerated]
	[NonSerialized]
	public GClass374 Gclass374_1;

	// Token: 0x0400060B RID: 1547
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400060C RID: 1548
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400060D RID: 1549
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400060E RID: 1550
	[CompilerGenerated]
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400060F RID: 1551
	[NonSerialized]
	public NavEdge NavEdge_0;

	// Token: 0x04000610 RID: 1552
	[NonSerialized]
	public Func<GClass392, NavEdge, bool> Func_0;

	// Token: 0x04000611 RID: 1553
	public int CorePointId;
}
