using System;
using EFT;
using UnityEngine;

// Token: 0x02000140 RID: 320
public class GClass186 : GClass178
{
	// Token: 0x0600087B RID: 2171 RVA: 0x0017AF61 File Offset: 0x00179161
	public GClass186(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x0600087C RID: 2172 RVA: 0x00287F84 File Offset: 0x00286184
	public override Vector3? GetTarget()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.CanShoot)
		{
			Vector3 partToShoot = goalEnemy.GetPartToShoot();
			return new Vector3?(partToShoot);
		}
		return new Vector3?(this.BotOwner_0.SuppressStationary.PointToArtSuppress());
	}
}
