using System;
using EFT;

// Token: 0x02000189 RID: 393
public class GClass271 : GClass177<GClass26>
{
	// Token: 0x06000984 RID: 2436 RVA: 0x0017BCD6 File Offset: 0x00179ED6
	public GClass271(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000985 RID: 2437 RVA: 0x0017BCDF File Offset: 0x00179EDF
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.SecondWeaponData.ManualUpdate();
	}
}
