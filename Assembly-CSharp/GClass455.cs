using System;
using EFT;
using UnityEngine;

// Token: 0x02000272 RID: 626
public class GClass455 : BotFollower
{
	// Token: 0x0600109B RID: 4251 RVA: 0x00180A43 File Offset: 0x0017EC43
	public GClass455(BotOwner owner) : base(owner)
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged += this.method_5;
	}

	// Token: 0x0600109C RID: 4252 RVA: 0x002AA1A8 File Offset: 0x002A83A8
	public void method_5(BotOwner obj)
	{
		if (!base.HaveBoss)
		{
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && !goalEnemy.IsVisible)
		{
			this.method_6(goalEnemy);
			return;
		}
	}

	// Token: 0x0600109D RID: 4253 RVA: 0x00180A68 File Offset: 0x0017EC68
	public void method_6(EnemyInfo myEnemy)
	{
		if (this.Float_0 > Time.time)
		{
			return;
		}
		this.Float_0 = Time.time + 20f;
		this.Bool_0 = (myEnemy.Distance < 25f);
	}

	// Token: 0x0600109E RID: 4254 RVA: 0x00180A9C File Offset: 0x0017EC9C
	public override bool Dispose()
	{
		this.BotOwner_0.Memory.OnGoalEnemyChanged -= this.method_5;
		return base.Dispose();
	}

	// Token: 0x04000D4D RID: 3405
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04000D4E RID: 3406
	[NonSerialized]
	public float Float_0;
}
