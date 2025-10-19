using System;
using EFT;
using UnityEngine;

// Token: 0x02000277 RID: 631
public class BotAssaultBuildingData : GClass429
{
	// Token: 0x060010C3 RID: 4291 RVA: 0x00180D23 File Offset: 0x0017EF23
	public BotAssaultBuildingData(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x170003E9 RID: 1001
	// (get) Token: 0x060010C4 RID: 4292 RVA: 0x00180D33 File Offset: 0x0017EF33
	public bool IsActive
	{
		get
		{
			return this.IsActive_1;
		}
	}

	// Token: 0x060010C5 RID: 4293 RVA: 0x002AACD0 File Offset: 0x002A8ED0
	public void StartFor(float period)
	{
		if (this.IsActive_1 && this.TaskId > 0)
		{
			this.BotOwner_0.AITaskManager.CancelDelayedTask(this.TaskId);
		}
		this.IsActive_1 = true;
		this.TaskId = this.BotOwner_0.AITaskManager.RegisterDelayedTask(this.BotOwner_0, period, new Action(this.method_1));
	}

	// Token: 0x060010C6 RID: 4294 RVA: 0x002AAD34 File Offset: 0x002A8F34
	public void PeriodCheckStart()
	{
		if (this.IsActive_1)
		{
			return;
		}
		if (this.WantAssault > Time.time)
		{
			return;
		}
		this.WantAssault = Time.time + 3f;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return;
		}
		if (Time.time - goalEnemy.GroupInfo.EnemyLastSeenTimeReal > 3f)
		{
			return;
		}
		int num = 0;
		float num2 = float.MinValue;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner.Memory.IsInCover)
			{
				num++;
			}
			for (int j = i; j < this.BotOwner_0.BotsGroup.MembersCount; j++)
			{
				float sqrMagnitude = (this.BotOwner_0.BotsGroup.Member(j).Position - botOwner.Position).sqrMagnitude;
				if (sqrMagnitude > num2)
				{
					num2 = sqrMagnitude;
				}
			}
		}
		if (num < this.BotOwner_0.BotsGroup.MembersCount - 1)
		{
			return;
		}
		if (num2 < 625f)
		{
			this.method_0();
		}
	}

	// Token: 0x060010C7 RID: 4295 RVA: 0x002AAE64 File Offset: 0x002A9064
	public void method_0()
	{
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			this.BotOwner_0.BotsGroup.Member(i).AssaultBuildingData.StartFor(60f);
		}
	}

	// Token: 0x060010C8 RID: 4296 RVA: 0x00180D3B File Offset: 0x0017EF3B
	public void Stop()
	{
		this.BotOwner_0.AITaskManager.CancelDelayedTask(this.TaskId);
		this.IsActive_1 = false;
	}

	// Token: 0x060010C9 RID: 4297 RVA: 0x00180D5A File Offset: 0x0017EF5A
	public void method_1()
	{
		this.IsActive_1 = false;
	}

	// Token: 0x060010CA RID: 4298 RVA: 0x00180D63 File Offset: 0x0017EF63
	public void Dispose()
	{
	}

	// Token: 0x04000D5F RID: 3423
	[NonSerialized]
	public bool IsActive_1;

	// Token: 0x04000D60 RID: 3424
	[NonSerialized]
	public GClass641.IBotTimer Timer;

	// Token: 0x04000D61 RID: 3425
	[NonSerialized]
	public int TaskId = -1;

	// Token: 0x04000D62 RID: 3426
	[NonSerialized]
	public float WantAssault;

	// Token: 0x04000D63 RID: 3427
	[NonSerialized]
	public const float ATTACK_PERIOD = 60f;

	// Token: 0x04000D64 RID: 3428
	[NonSerialized]
	public const float SDIST_TO_START_ATTACK = 625f;
}
