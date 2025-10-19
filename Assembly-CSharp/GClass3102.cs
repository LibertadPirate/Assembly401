using System;

// Token: 0x020018A7 RID: 6311
public class GClass3102
{
	// Token: 0x0600C584 RID: 50564 RVA: 0x001FA73D File Offset: 0x001F893D
	public GClass3102(int length)
	{
		this.Int_0 = length;
		this.Int_1 = new int[length];
	}

	// Token: 0x0600C585 RID: 50565 RVA: 0x0054C8F8 File Offset: 0x0054AAF8
	public float Update(int nextInput)
	{
		this.Int_3 = this.Int_3 - this.Int_1[this.Int_2] + nextInput;
		this.Int_1[this.Int_2] = nextInput;
		this.Int_2 = (this.Int_2 + 1) % this.Int_0;
		return (float)(this.Int_3 / this.Int_0);
	}

	// Token: 0x04009BB1 RID: 39857
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009BB2 RID: 39858
	[NonSerialized]
	public int[] Int_1;

	// Token: 0x04009BB3 RID: 39859
	[NonSerialized]
	public int Int_2;

	// Token: 0x04009BB4 RID: 39860
	[NonSerialized]
	public int Int_3;
}
