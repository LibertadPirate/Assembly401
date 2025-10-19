using System;

// Token: 0x0200069C RID: 1692
public class GClass831
{
	// Token: 0x17000937 RID: 2359
	// (get) Token: 0x0600380C RID: 14348 RVA: 0x0019C25E File Offset: 0x0019A45E
	public int BufferSize
	{
		get
		{
			return this.Int_0;
		}
	}

	// Token: 0x17000938 RID: 2360
	// (get) Token: 0x0600380D RID: 14349 RVA: 0x0019C266 File Offset: 0x0019A466
	public double Max
	{
		get
		{
			return this.Double_2;
		}
	}

	// Token: 0x0600380E RID: 14350 RVA: 0x0019C26E File Offset: 0x0019A46E
	public GClass831(int bufferSize)
	{
		this.Int_0 = bufferSize;
		this.Double_0 = new double[bufferSize];
	}

	// Token: 0x0600380F RID: 14351 RVA: 0x0034C15C File Offset: 0x0034A35C
	public void AddValue(double value)
	{
		this.Int_1++;
		if (this.Double_0[this.Int_1 % this.Int_0] == this.Double_2)
		{
			this.Double_2 = this.Double_1;
		}
		this.Double_0[this.Int_1 % this.Int_0] = value;
		if (value >= this.Double_2)
		{
			this.Double_1 = this.Double_2;
			this.Double_2 = value;
		}
	}

	// Token: 0x04002C3F RID: 11327
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002C40 RID: 11328
	[NonSerialized]
	public int Int_1;

	// Token: 0x04002C41 RID: 11329
	[NonSerialized]
	public double[] Double_0;

	// Token: 0x04002C42 RID: 11330
	[NonSerialized]
	public double Double_1 = double.MinValue;

	// Token: 0x04002C43 RID: 11331
	[NonSerialized]
	public double Double_2 = double.MinValue;
}
