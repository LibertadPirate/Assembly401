using System;

// Token: 0x020018A8 RID: 6312
public class GClass3103
{
	// Token: 0x0600C586 RID: 50566 RVA: 0x001FA758 File Offset: 0x001F8958
	public GClass3103(int length)
	{
		this.Int_0 = length;
		this.Float_0 = new float[length];
	}

	// Token: 0x0600C587 RID: 50567 RVA: 0x0054C954 File Offset: 0x0054AB54
	public float Update(float nextInput)
	{
		this.Float_1 = this.Float_1 - this.Float_0[this.Int_1] + nextInput;
		this.Float_0[this.Int_1] = nextInput;
		this.Int_1 = (this.Int_1 + 1) % this.Int_0;
		return this.Float_1 / (float)this.Int_0;
	}

	// Token: 0x04009BB5 RID: 39861
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009BB6 RID: 39862
	[NonSerialized]
	public float[] Float_0;

	// Token: 0x04009BB7 RID: 39863
	[NonSerialized]
	public int Int_1;

	// Token: 0x04009BB8 RID: 39864
	[NonSerialized]
	public float Float_1;
}
