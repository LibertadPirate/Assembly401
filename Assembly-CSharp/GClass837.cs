using System;

// Token: 0x020006A2 RID: 1698
public class GClass837
{
	// Token: 0x06003827 RID: 14375 RVA: 0x0019C3C7 File Offset: 0x0019A5C7
	public GClass837(int count)
	{
		if (count < 1)
		{
			count = 1;
		}
		this.Double_0 = new double[count];
		this.Int_0 = count;
	}

	// Token: 0x1700093D RID: 2365
	// (get) Token: 0x06003828 RID: 14376 RVA: 0x0034C484 File Offset: 0x0034A684
	public double RangeDiff
	{
		get
		{
			int num = (this.Int_3 - this.Int_1 + this.Int_0) % this.Int_0;
			int num2 = (this.Int_2 - this.Int_1 + this.Int_0) % this.Int_0;
			if (num < num2)
			{
				return this.Double_0[this.Int_2] - this.Double_0[this.Int_3];
			}
			return this.Double_0[this.Int_3] - this.Double_0[this.Int_2];
		}
	}

	// Token: 0x06003829 RID: 14377 RVA: 0x0034C504 File Offset: 0x0034A704
	public void AddValue(double val)
	{
		if (this.Int_1 < 0)
		{
			this.Int_1 = 0;
			this.method_1();
			this.method_0();
		}
		this.Double_0[this.Int_1] = val;
		if (val < this.Double_0[this.Int_3])
		{
			this.Int_3 = this.Int_1;
		}
		else if (val > this.Double_0[this.Int_2])
		{
			this.Int_2 = this.Int_1;
		}
		else
		{
			if (this.Int_1 == this.Int_3)
			{
				this.method_1();
			}
			if (this.Int_1 == this.Int_2)
			{
				this.method_0();
			}
		}
		this.Int_1 = (this.Int_1 + 1) % this.Int_0;
	}

	// Token: 0x0600382A RID: 14378 RVA: 0x0034C5B4 File Offset: 0x0034A7B4
	public void method_0()
	{
		double num = double.MinValue;
		for (int i = 0; i < this.Double_0.Length; i++)
		{
			double num2 = this.Double_0[i];
			if (num2 > num)
			{
				num = num2;
				this.Int_2 = i;
			}
		}
	}

	// Token: 0x0600382B RID: 14379 RVA: 0x0034C5F4 File Offset: 0x0034A7F4
	public void method_1()
	{
		double num = double.MaxValue;
		for (int i = 0; i < this.Double_0.Length; i++)
		{
			double num2 = this.Double_0[i];
			if (num2 < num)
			{
				num = num2;
				this.Int_3 = i;
			}
		}
	}

	// Token: 0x04002C4F RID: 11343
	[NonSerialized]
	public double[] Double_0;

	// Token: 0x04002C50 RID: 11344
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002C51 RID: 11345
	[NonSerialized]
	public int Int_1 = -1;

	// Token: 0x04002C52 RID: 11346
	[NonSerialized]
	public int Int_2 = -1;

	// Token: 0x04002C53 RID: 11347
	[NonSerialized]
	public int Int_3 = -1;
}
