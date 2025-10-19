using System;
using EFT;
using UnityEngine;

// Token: 0x02000446 RID: 1094
public class BotSubTactic : GClass429
{
	// Token: 0x14000046 RID: 70
	// (add) Token: 0x06002387 RID: 9095 RVA: 0x00305AFC File Offset: 0x00303CFC
	// (remove) Token: 0x06002388 RID: 9096 RVA: 0x00305B34 File Offset: 0x00303D34
	public event Action<BotsGroup.BotCurrentTactic> OnTacticChange;

	// Token: 0x170005C2 RID: 1474
	// (get) Token: 0x06002389 RID: 9097 RVA: 0x0018E8E9 File Offset: 0x0018CAE9
	// (set) Token: 0x0600238A RID: 9098 RVA: 0x0018E8F1 File Offset: 0x0018CAF1
	public BotsGroup.BotCurrentTactic Tactic { get; set; }

	// Token: 0x0600238B RID: 9099 RVA: 0x0018E8FA File Offset: 0x0018CAFA
	public BotSubTactic(BotOwner owner) : base(owner)
	{
	}

	// Token: 0x0600238C RID: 9100 RVA: 0x00305B6C File Offset: 0x00303D6C
	public virtual float SetTactic(BotsGroup.BotCurrentTactic tactic, bool shallAutoReturnToAttack = false, float delta = -1f)
	{
		float result = 0f;
		if (shallAutoReturnToAttack)
		{
			if (delta <= 0f)
			{
				delta = GClass856.Random(this.BotOwner_0.Settings.FileSettings.Cover.RETURN_TO_ATTACK_AFTER_AMBUSH_MIN, this.BotOwner_0.Settings.FileSettings.Cover.RETURN_TO_ATTACK_AFTER_AMBUSH_MAX);
			}
			result = Time.time + delta;
		}
		if (this.Tactic == tactic)
		{
			return 0f;
		}
		if (this.BotOwner_0.Profile.Info != null && this.BotOwner_0.Profile.Info.Settings != null && this.BotOwner_0.Profile.Info.Settings.Role == WildSpawnType.marksman)
		{
			tactic = BotsGroup.BotCurrentTactic.Attack;
		}
		this.LastTactic = this.Tactic;
		this.Tactic = tactic;
		if (this.OnTacticChange != null)
		{
			this.OnTacticChange(tactic);
		}
		return result;
	}

	// Token: 0x0600238D RID: 9101 RVA: 0x0018E903 File Offset: 0x0018CB03
	public void SetLastTactic()
	{
		this.SetTactic(this.LastTactic, false, -1f);
	}

	// Token: 0x0600238E RID: 9102 RVA: 0x0018E918 File Offset: 0x0018CB18
	public virtual CoverSearchType SearchTypeGoToCover(CoverShootType shootType)
	{
		return CoverSearchType.distToBotAndToCenter;
	}

	// Token: 0x0600238F RID: 9103 RVA: 0x0018E91B File Offset: 0x0018CB1B
	public virtual CoverSearchType SearchTypeAttackMoving(CoverShootType shootType)
	{
		return CoverSearchType.distToBotAndToCenter;
	}

	// Token: 0x06002390 RID: 9104 RVA: 0x0018E91E File Offset: 0x0018CB1E
	public virtual CoverSearchType SearchTypeAttack(CoverShootType shootType)
	{
		if (shootType == CoverShootType.hide)
		{
			return CoverSearchType.distToBotAndToCenter;
		}
		return CoverSearchType.shoot_toCover_toBot_Distances;
	}

	// Token: 0x06002391 RID: 9105 RVA: 0x0018E927 File Offset: 0x0018CB27
	public virtual CoverSearchType SearchRunToCover(CoverShootType shootType)
	{
		if (shootType == CoverShootType.hide)
		{
			return CoverSearchType.distToBotAndToCenter;
		}
		return CoverSearchType.shoot_toCover_toBot_Distances;
	}

	// Token: 0x06002392 RID: 9106 RVA: 0x0018E930 File Offset: 0x0018CB30
	public virtual CoverSearchType SearchTypeForCover(CoverShootType shootType)
	{
		return CoverSearchType.distToBotAndToCenter;
	}

	// Token: 0x06002393 RID: 9107 RVA: 0x0018E933 File Offset: 0x0018CB33
	public void Dispose()
	{
		this.OnTacticChange = null;
	}

	// Token: 0x04001933 RID: 6451
	[NonSerialized]
	public BotsGroup.BotCurrentTactic LastTactic;
}
