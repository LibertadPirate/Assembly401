using System;
using EFT;

// Token: 0x020001C1 RID: 449
public class GClass306 : GClass305
{
	// Token: 0x06000A36 RID: 2614 RVA: 0x0017C5A5 File Offset: 0x0017A7A5
	public GClass306(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x06000A37 RID: 2615 RVA: 0x00290BA0 File Offset: 0x0028EDA0
	public override void GoToStationary()
	{
		if (this.BotOwner_0.WeaponManager.Stationary.CurLink == null)
		{
			StationaryWeaponLink stationaryWeaponLink = this.BotOwner_0.WeaponManager.Stationary.CheckWantTakeStationary(this.BotOwner_0.Settings.FileSettings.Cover.STATIONARY_WEAPON_MAX_DIST_TO_USE, true, -1f, false);
			if (stationaryWeaponLink != null)
			{
				this.BotOwner_0.WeaponManager.Stationary.SetTargetStationary(stationaryWeaponLink);
			}
			return;
		}
		this.BotOwner_0.WeaponManager.Stationary.Take();
	}
}
