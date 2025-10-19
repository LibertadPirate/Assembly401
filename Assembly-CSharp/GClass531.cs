using System;
using EFT;
using UnityEngine;

// Token: 0x020004D6 RID: 1238
public class GClass531 : GClass429
{
	// Token: 0x06002967 RID: 10599 RVA: 0x001921B7 File Offset: 0x001903B7
	public GClass531(BotOwner botOwner) : base(botOwner)
	{
		this.Bool_0 = GClass398.Instance.IsTraceEnable();
	}

	// Token: 0x06002968 RID: 10600 RVA: 0x0031C634 File Offset: 0x0031A834
	public void DoCalcCover()
	{
		if (!this.Bool_0)
		{
			return;
		}
		float time = Time.time;
		if (time - this.Float_2 < 1f)
		{
			this.Int_1++;
			return;
		}
		this.Int_1 = 0;
		this.Float_2 = time;
	}

	// Token: 0x040020DD RID: 8413
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x040020DE RID: 8414
	[NonSerialized]
	public const int Int_0 = 5;

	// Token: 0x040020DF RID: 8415
	[NonSerialized]
	public float Float_1;

	// Token: 0x040020E0 RID: 8416
	[NonSerialized]
	public float Float_2;

	// Token: 0x040020E1 RID: 8417
	[NonSerialized]
	public int Int_1;

	// Token: 0x040020E2 RID: 8418
	[NonSerialized]
	public bool Bool_0;
}
