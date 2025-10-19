using System;
using EFT;

// Token: 0x02000185 RID: 389
public class GClass267 : GClass177<GClass26>
{
	// Token: 0x0600097C RID: 2428 RVA: 0x0017BC8E File Offset: 0x00179E8E
	public GClass267(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x0017BC97 File Offset: 0x00179E97
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.PeaceHardAim.ManualUpdate();
	}
}
