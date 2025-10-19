using System;
using EFT;

// Token: 0x02000182 RID: 386
public class GClass264 : GClass177<GClass26>
{
	// Token: 0x06000976 RID: 2422 RVA: 0x0017BC3D File Offset: 0x00179E3D
	public GClass264(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x0017BC46 File Offset: 0x00179E46
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.PlanDropItem.ManualUpdate();
	}
}
