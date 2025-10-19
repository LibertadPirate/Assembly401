using System;
using EFT;

// Token: 0x02000143 RID: 323
public class GClass202 : GClass200<GClass26>
{
	// Token: 0x06000885 RID: 2181 RVA: 0x0017AFF1 File Offset: 0x001791F1
	public GClass202(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000886 RID: 2182 RVA: 0x0017AFFA File Offset: 0x001791FA
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.DeadBodyWork.ManualUpdate();
	}
}
