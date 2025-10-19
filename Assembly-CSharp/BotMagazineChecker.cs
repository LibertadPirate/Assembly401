using System;
using EFT;
using UnityEngine;

// Token: 0x020002A1 RID: 673
public class BotMagazineChecker : GClass429
{
	// Token: 0x06001270 RID: 4720 RVA: 0x001820F9 File Offset: 0x001802F9
	public BotMagazineChecker(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06001271 RID: 4721 RVA: 0x002B2648 File Offset: 0x002B0848
	public void ManualUpdate()
	{
		if (this.BotOwner_0.Settings.FileSettings.Patrol.CAN_CHECK_MAGAZINE && this.NextPosibleCheckMagazine < Time.time)
		{
			this.NextPosibleCheckMagazine = Time.time + GClass856.GreateRandom(this.BotOwner_0.Settings.FileSettings.Patrol.CHECK_MAGAZIN_PERIOD);
			this.BotOwner_0.WeaponManager.ShootController.CheckAmmo();
		}
	}

	// Token: 0x04000E6F RID: 3695
	[NonSerialized]
	public float NextPosibleCheckMagazine;
}
