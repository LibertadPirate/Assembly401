using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003BC RID: 956
public class GClass479 : BotEnemyChooser
{
	// Token: 0x06001EDF RID: 7903 RVA: 0x0018B775 File Offset: 0x00189975
	public GClass479([NotNull] BotOwner owner) : base(owner)
	{
		this.BotOwner_0.OnBotStateChange += this.method_0;
	}

	// Token: 0x06001EE0 RID: 7904 RVA: 0x0018B795 File Offset: 0x00189995
	public override EnemyInfo FindDangerEnemy()
	{
		this.EnemyInfo_0 = base.FindDangerEnemy();
		return this.EnemyInfo_0;
	}

	// Token: 0x06001EE1 RID: 7905 RVA: 0x002F13C8 File Offset: 0x002EF5C8
	public override float CalcWeight(float dist, EnemyInfo enemyInfo)
	{
		float num = dist;
		if (!enemyInfo.IsVisible)
		{
			num += 1000000f;
		}
		if (enemyInfo == this.EnemyInfo_0)
		{
			num += 1000000f;
		}
		return num;
	}

	// Token: 0x06001EE2 RID: 7906 RVA: 0x002F13FC File Offset: 0x002EF5FC
	public void method_0(EBotState obj)
	{
		if (obj == EBotState.Active)
		{
			GClass466 gclass = this.BotOwner_0.WeaponManager.Selector as GClass466;
			if (gclass != null)
			{
				this.Bool_0 = true;
				this.Gclass466_0 = gclass;
				this.BotOwner_0.ShootData.OnTriggerPressed += this.method_1;
			}
		}
	}

	// Token: 0x06001EE3 RID: 7907 RVA: 0x0018B7A9 File Offset: 0x001899A9
	public void method_1()
	{
		this.method_2();
	}

	// Token: 0x06001EE4 RID: 7908 RVA: 0x002F1450 File Offset: 0x002EF650
	public void method_2()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (this.Float_0 > Time.time)
		{
			return;
		}
		this.Float_0 = Time.time + 0.5f;
		if (this.Gclass466_0.IsGrenadeLauncher)
		{
			this.BotOwner_0.CalcGoal();
		}
	}

	// Token: 0x06001EE5 RID: 7909 RVA: 0x0018B7B1 File Offset: 0x001899B1
	public override void Dispose()
	{
		this.Bool_0 = false;
		this.Gclass466_0 = null;
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_1;
	}

	// Token: 0x04001646 RID: 5702
	[NonSerialized]
	public EnemyInfo EnemyInfo_0;

	// Token: 0x04001647 RID: 5703
	[NonSerialized]
	public GClass466 Gclass466_0;

	// Token: 0x04001648 RID: 5704
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001649 RID: 5705
	[NonSerialized]
	public float Float_0;
}
