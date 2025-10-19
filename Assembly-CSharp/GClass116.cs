using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

// Token: 0x02000333 RID: 819
public class GClass116 : GClass108
{
	// Token: 0x0600197E RID: 6526 RVA: 0x00187106 File Offset: 0x00185306
	public GClass116(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass441>(bot);
		this.Gclass453_0.FindBoss(null);
	}

	// Token: 0x0600197F RID: 6527 RVA: 0x00187128 File Offset: 0x00185328
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		return base.method_13();
	}

	// Token: 0x06001980 RID: 6528 RVA: 0x00187130 File Offset: 0x00185330
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveGoal;
	}

	// Token: 0x06001981 RID: 6529 RVA: 0x00187142 File Offset: 0x00185342
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		data.PlaceInfo = this.Gclass453_0.BossLogic.AreaId;
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x06001982 RID: 6530 RVA: 0x002D3D88 File Offset: 0x002D1F88
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (!this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (!this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id))
		{
			return new AICoreActionEndStruct("notFree", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001983 RID: 6531 RVA: 0x002D3DFC File Offset: 0x002D1FFC
	public override void ManualUpdate()
	{
		if (this.Float_6 < Time.time)
		{
			this.Float_6 = Time.time + 3f;
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				if (keyValuePair.Value.Distance < 30f)
				{
					this.BotOwner_0.BotsGroup.SetEnemyPos(keyValuePair.Key, keyValuePair.Value.CurrPosition, keyValuePair.Key.WeaponRoot.position, EEnemyPartVisibleType.Sence);
				}
			}
		}
		base.ManualUpdate();
	}

	// Token: 0x06001984 RID: 6532 RVA: 0x00187163 File Offset: 0x00185363
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_14())
		{
			this.Float_4 = Time.time;
			return new AICoreActionEndStruct("CvrNtFnd", true);
		}
		return base.EndRunToCover();
	}

	// Token: 0x06001985 RID: 6533 RVA: 0x0018718A File Offset: 0x0018538A
	public override void Dispose()
	{
		this.Gclass453_0.Dispose();
		base.Dispose();
	}

	// Token: 0x06001986 RID: 6534 RVA: 0x0018719D File Offset: 0x0018539D
	public override string Name()
	{
		return "KlnTrg";
	}

	// Token: 0x040011CE RID: 4558
	[NonSerialized]
	public float Float_6;

	// Token: 0x040011CF RID: 4559
	[NonSerialized]
	public GClass453<GClass441> Gclass453_0;
}
