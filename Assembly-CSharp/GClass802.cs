using System;

// Token: 0x0200067E RID: 1662
public class GClass802 : GClass797<float>
{
	// Token: 0x06003747 RID: 14151 RVA: 0x0019B862 File Offset: 0x00199A62
	public GClass802(int count) : base(count)
	{
	}

	// Token: 0x06003748 RID: 14152 RVA: 0x0019B86B File Offset: 0x00199A6B
	public override float Difference(float minuend, float subtrahend)
	{
		return minuend - subtrahend;
	}

	// Token: 0x06003749 RID: 14153 RVA: 0x0019B870 File Offset: 0x00199A70
	public override float Summation(float summandL, float summandR)
	{
		return summandL + summandR;
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x0019B875 File Offset: 0x00199A75
	public override float Division(float dividend, int divisor)
	{
		return dividend / (float)divisor;
	}
}
