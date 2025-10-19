using System;

// Token: 0x02000699 RID: 1689
public class GClass828
{
	// Token: 0x17000933 RID: 2355
	// (get) Token: 0x06003801 RID: 14337 RVA: 0x0019C1C5 File Offset: 0x0019A3C5
	public int BufferSize
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000934 RID: 2356
	// (get) Token: 0x06003802 RID: 14338 RVA: 0x0019C1CD File Offset: 0x0019A3CD
	public double Average
	{
		get
		{
			return this.Double_2;
		}
	}

	// Token: 0x06003803 RID: 14339 RVA: 0x0019C1D5 File Offset: 0x0019A3D5
	public GClass828(int bufferSize)
	{
		this.Int_0 = bufferSize;
		this.Double_0 = (double)bufferSize;
		this.Double_1 = new double[bufferSize];
	}

	// Token: 0x06003804 RID: 14340 RVA: 0x0034C060 File Offset: 0x0034A260
	public void AddValue(double value)
	{
		this.Int_1++;
		double num = this.Double_1[this.Int_1 % this.Int_0];
		this.Double_1[this.Int_1 % this.Int_0] = value;
		this.Double_2 -= num / this.Double_0;
		this.Double_2 += value / this.Double_0;
	}

	// Token: 0x06003805 RID: 14341 RVA: 0x0034C0D0 File Offset: 0x0034A2D0
	public void SetAll(double value)
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			this.AddValue(value);
		}
	}

	// Token: 0x04002C34 RID: 11316
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002C35 RID: 11317
	[NonSerialized]
	public double Double_0;

	// Token: 0x04002C36 RID: 11318
	[NonSerialized]
	public int Int_1;

	// Token: 0x04002C37 RID: 11319
	[NonSerialized]
	public double[] Double_1;

	// Token: 0x04002C38 RID: 11320
	[NonSerialized]
	public double Double_2;
}
