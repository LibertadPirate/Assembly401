using System;
using EFT;
using UnityEngine;

// Token: 0x020001A9 RID: 425
public class GClass291 : GClass177<GClass26>
{
	// Token: 0x060009F4 RID: 2548 RVA: 0x0017C28A File Offset: 0x0017A48A
	public GClass291(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009F5 RID: 2549 RVA: 0x0017C293 File Offset: 0x0017A493
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.StopMove();
		this.ManualUpdate();
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x0017C2A6 File Offset: 0x0017A4A6
	public void ManualUpdate()
	{
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 2f;
			this.BotOwner_0.ItemDropper.RefreshItemToDrop();
			this.BotOwner_0.ItemDropper.TryDoDrop();
		}
	}

	// Token: 0x04000840 RID: 2112
	[NonSerialized]
	public float Float_0;
}
