using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

// Token: 0x02000334 RID: 820
public class Class103 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004BA RID: 1210
	// (get) Token: 0x06001987 RID: 6535 RVA: 0x001871A4 File Offset: 0x001853A4
	// (set) Token: 0x06001988 RID: 6536 RVA: 0x001871AC File Offset: 0x001853AC
	public float Single_0 { get; set; }

	// Token: 0x06001989 RID: 6537 RVA: 0x001871B5 File Offset: 0x001853B5
	public Class103(BotOwner bot, int priority) : base(bot, priority)
	{
	}

	// Token: 0x0600198A RID: 6538 RVA: 0x001871BF File Offset: 0x001853BF
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.Single_0 < 50f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "wait", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.leaveMap, "do leave", null);
	}

	// Token: 0x0600198B RID: 6539 RVA: 0x001871E8 File Offset: 0x001853E8
	public override bool ShallUseNow()
	{
		this.BotOwner_0.LeaveData.UpdateFromLayer();
		return this.BotOwner_0.LeaveData.WannaLeave;
	}

	// Token: 0x0600198C RID: 6540 RVA: 0x0018720A File Offset: 0x0018540A
	public override string Name()
	{
		return "Leave Map";
	}

	// Token: 0x0600198D RID: 6541 RVA: 0x002D3EC4 File Offset: 0x002D20C4
	public override void ManualUpdate()
	{
		base.ManualUpdate();
		if (this.Float_4 > Time.time)
		{
			return;
		}
		float num = float.MaxValue;
		this.Float_4 = Time.time + 3f;
		foreach (KeyValuePair<IPlayer, BotSettingsClass> keyValuePair in this.BotOwner_0.BotsGroup.Neutrals)
		{
			float sqrMagnitude = (keyValuePair.Key.Transform.position - this.BotOwner_0.Position).sqrMagnitude;
			if (sqrMagnitude < num)
			{
				num = sqrMagnitude;
			}
		}
		foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair2 in this.BotOwner_0.EnemiesController.EnemyInfos)
		{
			float sqrMagnitude2 = (keyValuePair2.Key.Transform.position - this.BotOwner_0.Position).sqrMagnitude;
			if (sqrMagnitude2 < num)
			{
				num = sqrMagnitude2;
			}
		}
		this.Single_0 = Mathf.Sqrt(num);
	}

	// Token: 0x0600198E RID: 6542 RVA: 0x00187211 File Offset: 0x00185411
	public override AICoreActionEndStruct EndLeaveMap()
	{
		if (this.Single_0 < 50f)
		{
			return new AICoreActionEndStruct("too close", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600198F RID: 6543 RVA: 0x00187232 File Offset: 0x00185432
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Single_0 > 50f)
		{
			return new AICoreActionEndStruct("playersfar", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x040011D0 RID: 4560
	[NonSerialized]
	public const float Float_3 = 50f;

	// Token: 0x040011D1 RID: 4561
	[NonSerialized]
	public float Float_4;

	// Token: 0x040011D2 RID: 4562
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;
}
