using System;

// Token: 0x02000E97 RID: 3735
public class GClass1622
{
	// Token: 0x17001023 RID: 4131
	// (get) Token: 0x06007331 RID: 29489 RVA: 0x001C571E File Offset: 0x001C391E
	public int BufferSize
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17001024 RID: 4132
	// (get) Token: 0x06007332 RID: 29490 RVA: 0x001C5726 File Offset: 0x001C3926
	public double Average
	{
		get
		{
			return this.Double_2;
		}
	}

	// Token: 0x06007333 RID: 29491 RVA: 0x001C572E File Offset: 0x001C392E
	public GClass1622(int bufferSize)
	{
		this.Int_0 = bufferSize;
		this.Double_0 = (double)bufferSize;
		this.Double_1 = new double[bufferSize];
	}

	// Token: 0x06007334 RID: 29492 RVA: 0x00450C74 File Offset: 0x0044EE74
	public void AddValue(double value)
	{
		this.Int_1++;
		double num = this.Double_1[this.Int_1 % this.Int_0];
		this.Double_1[this.Int_1 % this.Int_0] = value;
		this.Double_2 -= num / this.Double_0;
		this.Double_2 += value / this.Double_0;
	}

	// Token: 0x06007335 RID: 29493 RVA: 0x00450CE4 File Offset: 0x0044EEE4
	public void SetAll(double value)
	{
		for (int i = 0; i < this.Int_0; i++)
		{
			this.AddValue(value);
		}
	}

	// Token: 0x040063BA RID: 25530
	[NonSerialized]
	public int Int_0;

	// Token: 0x040063BB RID: 25531
	[NonSerialized]
	public double Double_0;

	// Token: 0x040063BC RID: 25532
	[NonSerialized]
	public int Int_1;

	// Token: 0x040063BD RID: 25533
	[NonSerialized]
	public double[] Double_1;

	// Token: 0x040063BE RID: 25534
	[NonSerialized]
	public double Double_2;
}
