using System;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000195 RID: 405
public class GClass274 : GClass177<GClass26>
{
	// Token: 0x0600099C RID: 2460 RVA: 0x0017BE04 File Offset: 0x0017A004
	public GClass274(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600099D RID: 2461 RVA: 0x0028CF6C File Offset: 0x0028B16C
	public bool UpdateTryThrow()
	{
		BotGrenadeController grenades = this.BotOwner_0.WeaponManager.Grenades;
		if (!grenades.HaveGrenade)
		{
			return false;
		}
		if (!this.BotOwner_0.Settings.FileSettings.Grenade.CAN_THROW_STRAIGHT_CONTACT)
		{
			return false;
		}
		bool flag;
		if ((flag = (this.BotOwner_0.Memory.GoalEnemy != null)) && Time.time - this.BotOwner_0.Memory.EnemySetTime < this.BotOwner_0.Settings.FileSettings.Grenade.STRAIGHT_CONTACT_DELTA_SEC)
		{
			return false;
		}
		if (grenades.ReadyToThrow && grenades.AIGreanageThrowData.IsUpToDate())
		{
			if (this.BotOwner_0.Settings.FileSettings.Grenade.STOP_WHEN_THROW_GRENADE)
			{
				this.BotOwner_0.StopMove();
			}
			this.BotOwner_0.WeaponManager.Grenades.DoThrow();
			return true;
		}
		if (flag)
		{
			if (Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(this.BotOwner_0.Memory.GoalEnemy.Person.ProfileId).IsSprintEnabled)
			{
				return false;
			}
			if (Time.time - this.BotOwner_0.Memory.GoalEnemy.FirstTimeSeen > this.BotOwner_0.Settings.FileSettings.Grenade.FIRST_TIME_SEEN_DELTA_CAN_THROW)
			{
				grenades.CanThrowGrenade(this.BotOwner_0.Memory.GoalEnemy.CurrPosition + Vector3.up);
				return false;
			}
		}
		return false;
	}

	// Token: 0x0600099E RID: 2462 RVA: 0x0017BE0D File Offset: 0x0017A00D
	public override void UpdateNodeByBrain(GClass26 data)
	{
	}
}
