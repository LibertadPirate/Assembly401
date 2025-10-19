using System;
using EFT;
using UnityEngine;

// Token: 0x02000141 RID: 321
public class GClass187 : GClass178
{
	// Token: 0x17000246 RID: 582
	// (get) Token: 0x0600087D RID: 2173 RVA: 0x0017AF6A File Offset: 0x0017916A
	public override bool _checkIsReady
	{
		get
		{
			return false;
		}
	}

	// Token: 0x0600087E RID: 2174 RVA: 0x0017AF6D File Offset: 0x0017916D
	public GClass187(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600087F RID: 2175 RVA: 0x00287FD8 File Offset: 0x002861D8
	public override Vector3? GetTarget()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		Vector3 partToShoot;
		if (this.BotOwner_0.WeaponManager.UnderbarrelLauncherController.IsActive)
		{
			if (goalEnemy == null)
			{
				return this.BotOwner_0.SuppressShoot.GetPoint();
			}
			partToShoot = goalEnemy.GetPartToShoot();
		}
		else
		{
			if (goalEnemy == null || !goalEnemy.CanShoot)
			{
				return this.BotOwner_0.SuppressShoot.GetPoint();
			}
			partToShoot = goalEnemy.GetPartToShoot();
		}
		return new Vector3?(partToShoot);
	}
}
