using System;
using EFT;
using UnityEngine;

// Token: 0x02000157 RID: 343
public class GClass206 : GClass205
{
	// Token: 0x060008C8 RID: 2248 RVA: 0x0017B37E File Offset: 0x0017957E
	public GClass206(BotOwner bot) : base(bot)
	{
	}

	// Token: 0x060008C9 RID: 2249 RVA: 0x0017B387 File Offset: 0x00179587
	public override GClass178 GetAiming(BotOwner bot)
	{
		return new GClass181(bot);
	}

	// Token: 0x060008CA RID: 2250 RVA: 0x00289A34 File Offset: 0x00287C34
	public override void AimingAndShoot(GClass26 data)
	{
		if (this.Float_3 < Time.time)
		{
			this.Float_3 = Time.time + GClass856.Random(2f, 4f);
			this.Bool_0 = !this.Bool_0;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (this.Bool_0 || (goalEnemy != null && goalEnemy.CanShoot))
		{
			this.Gclass178_0.UpdateNodeByBrain(data as GClass27);
		}
	}

	// Token: 0x040007B0 RID: 1968
	[NonSerialized]
	public float Float_3;

	// Token: 0x040007B1 RID: 1969
	[NonSerialized]
	public bool Bool_0;
}
