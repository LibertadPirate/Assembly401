using System;
using UnityEngine;

// Token: 0x02000680 RID: 1664
public class GClass803 : GClass797<Vector3>
{
	// Token: 0x06003751 RID: 14161 RVA: 0x0019B8A6 File Offset: 0x00199AA6
	public GClass803(int count) : base(count)
	{
	}

	// Token: 0x06003752 RID: 14162 RVA: 0x0019B8AF File Offset: 0x00199AAF
	public override Vector3 Difference(Vector3 minuend, Vector3 subtrahend)
	{
		return minuend - subtrahend;
	}

	// Token: 0x06003753 RID: 14163 RVA: 0x0019B8B8 File Offset: 0x00199AB8
	public override Vector3 Summation(Vector3 summandL, Vector3 summandR)
	{
		return summandL + summandR;
	}

	// Token: 0x06003754 RID: 14164 RVA: 0x0019B8C1 File Offset: 0x00199AC1
	public override Vector3 Division(Vector3 dividend, int divisor)
	{
		return dividend / (float)divisor;
	}
}
