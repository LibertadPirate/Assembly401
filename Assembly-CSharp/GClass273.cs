using System;
using EFT;

// Token: 0x02000190 RID: 400
public class GClass273 : GClass177<GClass26>
{
	// Token: 0x06000992 RID: 2450 RVA: 0x0017BD72 File Offset: 0x00179F72
	public GClass273(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000993 RID: 2451 RVA: 0x0017BD7B File Offset: 0x00179F7B
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.WeaponManager.Malfunctions.Update();
	}
}
