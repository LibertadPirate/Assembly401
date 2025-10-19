using System;
using UnityEngine;

// Token: 0x0200023B RID: 571
public class FloatContainer : IComparable<FloatContainer>
{
	// Token: 0x17000379 RID: 889
	// (get) Token: 0x06000E05 RID: 3589 RVA: 0x0017EF4A File Offset: 0x0017D14A
	public Vector3 Position
	{
		get
		{
			return this.Owner.Position;
		}
	}

	// Token: 0x06000E06 RID: 3590 RVA: 0x0017EF57 File Offset: 0x0017D157
	public FloatContainer(float val, FloatContainer prevPoint, NavGraphEditorPoint owner)
	{
		this.Val = val;
		this.PrevPoint = prevPoint;
		this.Owner = owner;
	}

	// Token: 0x06000E07 RID: 3591 RVA: 0x0017EF74 File Offset: 0x0017D174
	public int CompareTo(FloatContainer other)
	{
		if (this.Owner.Id == other.Owner.Id)
		{
			return 0;
		}
		if (other.Val < this.Val)
		{
			return 1;
		}
		return -1;
	}

	// Token: 0x04000C02 RID: 3074
	public FloatContainer PrevPoint;

	// Token: 0x04000C03 RID: 3075
	public NavGraphEditorPoint Owner;

	// Token: 0x04000C04 RID: 3076
	public float Val;

	// Token: 0x04000C05 RID: 3077
	public float Dist;
}
