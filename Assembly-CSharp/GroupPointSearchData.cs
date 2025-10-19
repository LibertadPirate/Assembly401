using System;
using UnityEngine;

// Token: 0x02000103 RID: 259
public class GroupPointSearchData : IComparable<GroupPointSearchData>
{
	// Token: 0x170001CF RID: 463
	// (get) Token: 0x060006F6 RID: 1782 RVA: 0x0017A0FF File Offset: 0x001782FF
	// (set) Token: 0x060006F7 RID: 1783 RVA: 0x0017A107 File Offset: 0x00178307
	public bool CanIShootToEnemy { get; set; }

	// Token: 0x170001D0 RID: 464
	// (get) Token: 0x060006F8 RID: 1784 RVA: 0x0017A110 File Offset: 0x00178310
	public bool IsSpotted
	{
		get
		{
			return this.Point.IsSpotted;
		}
	}

	// Token: 0x170001D1 RID: 465
	// (get) Token: 0x060006F9 RID: 1785 RVA: 0x0017A11D File Offset: 0x0017831D
	public Vector3 FirePosition
	{
		get
		{
			return this.Point.FirePosition;
		}
	}

	// Token: 0x170001D2 RID: 466
	// (get) Token: 0x060006FA RID: 1786 RVA: 0x0017A12A File Offset: 0x0017832A
	public bool AlwaysGood
	{
		get
		{
			return this.Point.AlwaysGood;
		}
	}

	// Token: 0x060006FB RID: 1787 RVA: 0x0017A137 File Offset: 0x00178337
	public GroupPointSearchData(GroupPoint p, float power)
	{
		this.Point = p;
		this.Power = power;
	}

	// Token: 0x060006FC RID: 1788 RVA: 0x0017A14D File Offset: 0x0017834D
	public int CompareTo(GroupPointSearchData other)
	{
		if (this.Power > other.Power)
		{
			return -1;
		}
		if (this.Power < other.Power)
		{
			return 1;
		}
		return 0;
	}

	// Token: 0x04000638 RID: 1592
	public GroupPoint Point;

	// Token: 0x04000639 RID: 1593
	public float Power;

	// Token: 0x0400063B RID: 1595
	public ECoverCheckCause Cause;
}
