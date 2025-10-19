using System;

// Token: 0x0200067D RID: 1661
public class GClass799 : GClass798<double>
{
	// Token: 0x06003741 RID: 14145 RVA: 0x0019B837 File Offset: 0x00199A37
	public GClass799(int count) : base(count)
	{
	}

	// Token: 0x06003742 RID: 14146 RVA: 0x0019B840 File Offset: 0x00199A40
	public override double Difference(double minuend, double subtrahend)
	{
		return minuend - subtrahend;
	}

	// Token: 0x06003743 RID: 14147 RVA: 0x0019B845 File Offset: 0x00199A45
	public override double Summation(double summandL, double summandR)
	{
		return summandL + summandR;
	}

	// Token: 0x06003744 RID: 14148 RVA: 0x0019B84A File Offset: 0x00199A4A
	public override double Division(double dividend, int divisor)
	{
		return dividend / (double)divisor;
	}

	// Token: 0x06003745 RID: 14149 RVA: 0x0019B850 File Offset: 0x00199A50
	public override bool IsGreaterOrEqual(double rhs, double lhs)
	{
		return rhs >= lhs;
	}

	// Token: 0x06003746 RID: 14150 RVA: 0x0019B859 File Offset: 0x00199A59
	public override bool IsLessOrEqual(double rhs, double lhs)
	{
		return rhs <= lhs;
	}
}
