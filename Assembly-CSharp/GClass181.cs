using System;
using EFT;
using UnityEngine;

// Token: 0x0200013A RID: 314
public class GClass181 : GClass178
{
	// Token: 0x0600086C RID: 2156 RVA: 0x0017AED2 File Offset: 0x001790D2
	public GClass181(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600086D RID: 2157 RVA: 0x00287D5C File Offset: 0x00285F5C
	public override Vector3? GetTarget()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || Time.time - goalEnemy.TimeLastSeen >= 4f)
		{
			Vector3? result = null;
			if (this.BotOwner_0.Memory.LastEnemy != null && Time.time - this.BotOwner_0.Memory.LastEnemy.TimeLastSeen < 4f)
			{
				result = new Vector3?(this.BotOwner_0.Memory.LastEnemy.CurrPosition + Vector3.up * this.BotOwner_0.Settings.FileSettings.Aiming.DANGER_UP_POINT);
			}
			return result;
		}
		if (!goalEnemy.CanShoot || !goalEnemy.IsVisible)
		{
			return new Vector3?(this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive ? goalEnemy.EnemyLastPosition : (goalEnemy.EnemyLastPosition + Vector3.up * this.BotOwner_0.Settings.FileSettings.Aiming.DANGER_UP_POINT));
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Aiming.DIST_TO_SHOOT_TO_CENTER)
		{
			return new Vector3?(goalEnemy.GetBodyPartPosition());
		}
		return new Vector3?(goalEnemy.GetPartToShoot());
	}

	// Token: 0x04000776 RID: 1910
	[NonSerialized]
	public const float Float_1 = 4f;
}
