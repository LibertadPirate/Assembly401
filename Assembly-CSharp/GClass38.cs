using System;
using EFT;
using UnityEngine;

// Token: 0x020002DD RID: 733
public abstract class GClass38 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004A7 RID: 1191
	// (get) Token: 0x06001592 RID: 5522 RVA: 0x0018438D File Offset: 0x0018258D
	public float Single_0
	{
		get
		{
			return this.BotOwner_0.Settings.FileSettings.Mind.DIST_TO_HIDE_ASSAULT;
		}
	}

	// Token: 0x06001593 RID: 5523 RVA: 0x001843A9 File Offset: 0x001825A9
	public GClass38(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass25_0 = new GClass25(3f, new Action(this.method_13), false);
	}

	// Token: 0x06001594 RID: 5524 RVA: 0x002BFDDC File Offset: 0x002BDFDC
	public void method_13()
	{
		if (Time.time - this.BotOwner_0.Memory.UnderFireTime < this.Float_3 || Time.time - this.BotOwner_0.Memory.LastTimeHit < this.Float_3)
		{
			this.Bool_4 = false;
			return;
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.Distance <= this.Single_0)
		{
			this.Bool_4 = false;
			return;
		}
		this.Bool_4 = true;
	}

	// Token: 0x04001031 RID: 4145
	[NonSerialized]
	public bool Bool_4 = true;

	// Token: 0x04001032 RID: 4146
	[NonSerialized]
	public GClass25 Gclass25_0;

	// Token: 0x04001033 RID: 4147
	[NonSerialized]
	public float Float_3 = 120f;
}
