using System;
using EFT;
using UnityEngine;

// Token: 0x020002E0 RID: 736
public class GClass44 : GClass43
{
	// Token: 0x060015B4 RID: 5556 RVA: 0x0018449D File Offset: 0x0018269D
	public GClass44(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x170004AA RID: 1194
	// (get) Token: 0x060015B5 RID: 5557 RVA: 0x001844A7 File Offset: 0x001826A7
	public override Vector3? TargetPosition
	{
		get
		{
			return this.BotOwner_0.Memory.GoalTarget.Position;
		}
	}

	// Token: 0x170004AB RID: 1195
	// (get) Token: 0x060015B6 RID: 5558 RVA: 0x001844BE File Offset: 0x001826BE
	public override int TargetEnvironmentId
	{
		get
		{
			return this.BotOwner_0.Memory.GoalTarget.EnvironmentId;
		}
	}

	// Token: 0x060015B7 RID: 5559 RVA: 0x002C089C File Offset: 0x002BEA9C
	public override bool ShallUseNow()
	{
		EnemyInfo lastEnemy = this.BotOwner_0.Memory.LastEnemy;
		return (lastEnemy != null && lastEnemy.Person.AIData.EnvironmentId > 0 && Time.time - lastEnemy.GroupInfo.EnemyLastSeenTimeReal < 900f) || (this.BotOwner_0.Memory.HaveGoal && this.BotOwner_0.Memory.GoalTarget.EnvironmentId > 0);
	}

	// Token: 0x060015B8 RID: 5560 RVA: 0x001844D5 File Offset: 0x001826D5
	public override string Name()
	{
		return "Goal Building";
	}

	// Token: 0x04001039 RID: 4153
	public const float PERIOD_WAIT_LASTENEMY_SEC = 900f;
}
