using System;
using EFT;
using UnityEngine;

// Token: 0x020001AF RID: 431
public class GClass297 : GClass177<GClass26>
{
	// Token: 0x06000A07 RID: 2567 RVA: 0x0017C3B8 File Offset: 0x0017A5B8
	public GClass297(BotOwner bot) : base(bot)
	{
		this.Gclass178_0 = new GClass183(bot);
		this.Gclass25_0 = new GClass25(2f, new Action(this.method_0), false);
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x0017C3EA File Offset: 0x0017A5EA
	public void method_0()
	{
		this.Bool_0 = !this.Bool_0;
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x0028F644 File Offset: 0x0028D844
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.Gclass25_0.Update();
		this.BotOwner_0.StopMove();
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + GClass856.Random(2f, 4f);
			if (!this.BotOwner_0.BotLay.IsLay)
			{
				this.BotOwner_0.BotLay.TryLay();
			}
			else
			{
				this.BotOwner_0.BotLay.GetUp(false);
				this.BotOwner_0.SetPose(1f);
			}
		}
		if (this.Bool_0)
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
		}
	}

	// Token: 0x04000852 RID: 2130
	[NonSerialized]
	public float Float_0;

	// Token: 0x04000853 RID: 2131
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04000854 RID: 2132
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000855 RID: 2133
	[NonSerialized]
	public GClass178 Gclass178_0;
}
