using System;
using EFT;

// Token: 0x0200014B RID: 331
public class GClass195 : GClass177<GClass26>
{
	// Token: 0x060008A1 RID: 2209 RVA: 0x0017B1B1 File Offset: 0x001793B1
	public GClass195(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008A2 RID: 2210 RVA: 0x0017B1BA File Offset: 0x001793BA
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.WeaponManager.Grenades.DoThrow();
	}
}
