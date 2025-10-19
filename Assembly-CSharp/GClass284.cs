using System;
using EFT;

// Token: 0x0200019F RID: 415
public class GClass284 : GClass177<GClass26>
{
	// Token: 0x060009C5 RID: 2501 RVA: 0x0017BF4D File Offset: 0x0017A14D
	public GClass284(BotOwner bot) : base(bot)
	{
		this.Gclass186_0 = new GClass186(bot);
	}

	// Token: 0x060009C6 RID: 2502 RVA: 0x0028E7F8 File Offset: 0x0028C9F8
	public override void UpdateNodeByBrain(GClass26 data)
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			return;
		}
		if (!this.BotOwner_0.WeaponManager.Stationary.Taken)
		{
			this.BotOwner_0.WeaponManager.Stationary.Take();
		}
		if (this.BotOwner_0.WeaponManager.Stationary.CheckAmmonProcess())
		{
			this.BotOwner_0.StopMove();
			this.Gclass186_0.UpdateNodeByBrain(data as GClass27);
		}
	}

	// Token: 0x0400082B RID: 2091
	[NonSerialized]
	public GClass186 Gclass186_0;
}
