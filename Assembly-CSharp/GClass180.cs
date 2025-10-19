using System;
using EFT;
using UnityEngine;

// Token: 0x02000139 RID: 313
public class GClass180 : GClass178
{
	// Token: 0x0600086A RID: 2154 RVA: 0x0017AEB9 File Offset: 0x001790B9
	public GClass180(BotOwner bot) : base(bot)
	{
		this.AnimationCurve_0 = BotCurvSettings.Instance.AgsAimUp;
	}

	// Token: 0x0600086B RID: 2155 RVA: 0x00287C88 File Offset: 0x00285E88
	public override Vector3? GetTarget()
	{
		Vector3? result = null;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return null;
		}
		if (goalEnemy.CanShoot && goalEnemy.IsVisible)
		{
			Vector3 value;
			if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Aiming.DIST_TO_SHOOT_TO_CENTER)
			{
				value = goalEnemy.GetBodyPartPosition();
			}
			else
			{
				value = goalEnemy.GetPartToShoot();
			}
			return new Vector3?(value);
		}
		if (this.BotOwner_0.Memory.LastEnemy != null)
		{
			result = new Vector3?(this.BotOwner_0.Memory.LastEnemy.CurrPosition + Vector3.up * this.BotOwner_0.Settings.FileSettings.Aiming.DANGER_UP_POINT);
		}
		return result;
	}

	// Token: 0x04000775 RID: 1909
	[NonSerialized]
	public AnimationCurve AnimationCurve_0;
}
