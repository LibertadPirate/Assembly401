using System;
using EFT;

// Token: 0x0200014D RID: 333
public class GClass197 : GClass177<GClass26>
{
	// Token: 0x060008A5 RID: 2213 RVA: 0x0017B1ED File Offset: 0x001793ED
	public GClass197(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008A6 RID: 2214 RVA: 0x00288ACC File Offset: 0x00286CCC
	public override void UpdateNodeByBrain(GClass26 data)
	{
		this.BotOwner_0.SetPose(0f);
		this.BotOwner_0.Sprint(false, true);
		if (this.BotOwner_0.Medecine.Using)
		{
			return;
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			this.BotOwner_0.WeaponManager.Reload.TryStopReload();
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
		bool flag;
		if ((flag = this.BotOwner_0.Medecine.FirstAid.ShallStartUse()) && this.BotOwner_0.Medecine.FirstAid.IsBleeding)
		{
			this.BotOwner_0.Medecine.FirstAid.TryApplyToCurrentPart(null, null);
			return;
		}
		if (this.BotOwner_0.Medecine.SurgicalKit.ShallStartUse())
		{
			this.BotOwner_0.Medecine.SurgicalKit.ApplyToCurrentPart(null);
			return;
		}
		if (flag)
		{
			this.BotOwner_0.Medecine.FirstAid.TryApplyToCurrentPart(null, null);
		}
	}
}
