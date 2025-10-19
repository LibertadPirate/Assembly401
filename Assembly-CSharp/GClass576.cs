using System;
using UnityEngine;

// Token: 0x02000466 RID: 1126
public class GClass576
{
	// Token: 0x060024DA RID: 9434 RVA: 0x0030AF98 File Offset: 0x00309198
	public GClass576(float ang)
	{
		float num = ang * 0.017453292f;
		this.Cos = Mathf.Cos(num);
		this.Sin = Mathf.Sin(num);
		this.Sin2 = Mathf.Sin(2f * num);
		this.Tan = Mathf.Tan(num);
		this.Ang = ang;
	}

	// Token: 0x04001A17 RID: 6679
	public float Cos;

	// Token: 0x04001A18 RID: 6680
	public float Sin;

	// Token: 0x04001A19 RID: 6681
	public float Sin2;

	// Token: 0x04001A1A RID: 6682
	public float Tan;

	// Token: 0x04001A1B RID: 6683
	public float Ang;
}
