using System;

// Token: 0x0200130B RID: 4875
public readonly struct GStruct290
{
	// Token: 0x06009CB2 RID: 40114 RVA: 0x001DFEDE File Offset: 0x001DE0DE
	public GStruct290(float l1R, float l1G, float l1B, float l1A)
	{
		this.L1R = l1R;
		this.L1G = l1G;
		this.L1B = l1B;
		this.L1A = l1A;
		this.IsValid = true;
	}

	// Token: 0x04007F3C RID: 32572
	public readonly bool IsValid;

	// Token: 0x04007F3D RID: 32573
	public readonly float L1R;

	// Token: 0x04007F3E RID: 32574
	public readonly float L1G;

	// Token: 0x04007F3F RID: 32575
	public readonly float L1B;

	// Token: 0x04007F40 RID: 32576
	public readonly float L1A;
}
