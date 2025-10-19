using System;

// Token: 0x0200067F RID: 1663
public class GClass800 : GClass798<float>
{
	// Token: 0x0600374B RID: 14155 RVA: 0x0019B87B File Offset: 0x00199A7B
	public GClass800(int count) : base(count)
	{
	}

	// Token: 0x0600374C RID: 14156 RVA: 0x0019B884 File Offset: 0x00199A84
	public override float Difference(float minuend, float subtrahend)
	{
		return minuend - subtrahend;
	}

	// Token: 0x0600374D RID: 14157 RVA: 0x0019B889 File Offset: 0x00199A89
	public override float Summation(float summandL, float summandR)
	{
		return summandL + summandR;
	}

	// Token: 0x0600374E RID: 14158 RVA: 0x0019B88E File Offset: 0x00199A8E
	public override float Division(float dividend, int divisor)
	{
		return dividend / (float)divisor;
	}

	// Token: 0x0600374F RID: 14159 RVA: 0x0019B894 File Offset: 0x00199A94
	public override bool IsGreaterOrEqual(float rhs, float lhs)
	{
		return rhs >= lhs;
	}

	// Token: 0x06003750 RID: 14160 RVA: 0x0019B89D File Offset: 0x00199A9D
	public override bool IsLessOrEqual(float rhs, float lhs)
	{
		return rhs <= lhs;
	}
}
