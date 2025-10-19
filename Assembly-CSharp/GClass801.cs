using System;

// Token: 0x0200067C RID: 1660
public class GClass801 : GClass797<double>
{
	// Token: 0x0600373D RID: 14141 RVA: 0x0019B81E File Offset: 0x00199A1E
	public GClass801(int count) : base(count)
	{
	}

	// Token: 0x0600373E RID: 14142 RVA: 0x0019B827 File Offset: 0x00199A27
	public override double Difference(double minuend, double subtrahend)
	{
		return minuend - subtrahend;
	}

	// Token: 0x0600373F RID: 14143 RVA: 0x0019B82C File Offset: 0x00199A2C
	public override double Summation(double summandL, double summandR)
	{
		return summandL + summandR;
	}

	// Token: 0x06003740 RID: 14144 RVA: 0x0019B831 File Offset: 0x00199A31
	public override double Division(double dividend, int divisor)
	{
		return dividend / (double)divisor;
	}
}
