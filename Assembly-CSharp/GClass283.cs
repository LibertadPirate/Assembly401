using System;
using EFT;

// Token: 0x0200019E RID: 414
public class GClass283 : GClass177<GClass26>
{
	// Token: 0x060009C3 RID: 2499 RVA: 0x0017BF44 File Offset: 0x0017A144
	public GClass283(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060009C4 RID: 2500 RVA: 0x0028E7B8 File Offset: 0x0028C9B8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.Medecine.Using)
		{
			return;
		}
		this.BotOwner_0.Medecine.Stimulators.TryApply(false, null, null);
	}
}
