using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200030F RID: 783
public class GClass67 : GClass65
{
	// Token: 0x170004B1 RID: 1201
	// (get) Token: 0x06001814 RID: 6164 RVA: 0x002CD9E8 File Offset: 0x002CBBE8
	public bool Boolean_0
	{
		get
		{
			if (base.GClass435_0 != null && base.GClass435_0.FightAtZone)
			{
				EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
				if (goalEnemy != null && goalEnemy.Person.AIData.PlaceInfo == base.GClass435_0.CorePlace)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x06001815 RID: 6165 RVA: 0x00186108 File Offset: 0x00184308
	public GClass67([NotNull] BotOwner owner, int priority) : base(owner, priority)
	{
	}

	// Token: 0x06001816 RID: 6166 RVA: 0x00186112 File Offset: 0x00184312
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (base.GClass435_0.FightAtZone)
		{
			return this.method_33();
		}
		return this.method_34();
	}

	// Token: 0x06001817 RID: 6167 RVA: 0x0018612E File Offset: 0x0018432E
	public override void OnActivate()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed += this.method_32;
		base.OnActivate();
	}

	// Token: 0x06001818 RID: 6168 RVA: 0x00186152 File Offset: 0x00184352
	public override string Name()
	{
		return "GluhAssKilla";
	}

	// Token: 0x06001819 RID: 6169 RVA: 0x002CDA44 File Offset: 0x002CBC44
	public bool ShallGoNearBoss()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy == null || (goalEnemy.HaveSeen && Time.time - goalEnemy.PersonalLastSeenTime > 10f);
	}

	// Token: 0x0600181A RID: 6170 RVA: 0x00186159 File Offset: 0x00184359
	public override bool ShallUseNow()
	{
		return base.ShallUseNow() && base.GClass435_0 != null && base.GClass435_0.FightAtZone;
	}

	// Token: 0x0600181B RID: 6171 RVA: 0x00186178 File Offset: 0x00184378
	public override void ManualUpdate()
	{
		this.method_37();
	}

	// Token: 0x0600181C RID: 6172 RVA: 0x002CDA84 File Offset: 0x002CBC84
	public override AICoreActionEndStruct EndAttackMoving()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		bool flag = false;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (!goalEnemy.IsVisible)
		{
			flag = (Time.time - goalEnemy.TimeLastSeen > 4f);
		}
		if (base.method_3() || this.BotOwner_0.Memory.IsInCover || flag)
		{
			return new AICoreActionEndStruct("DogFightAtt", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x0600181D RID: 6173 RVA: 0x002CDB00 File Offset: 0x002CBD00
	public override AICoreActionEndStruct EndSearch()
	{
		if (base.GClass435_0 != null && !base.GClass435_0.BossShallAttack && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("inCover", true);
		}
		if (this.CanSearchEnemy())
		{
			return this.AICoreActionEndStruct_1;
		}
		return new AICoreActionEndStruct("last", true);
	}

	// Token: 0x0600181E RID: 6174 RVA: 0x00186180 File Offset: 0x00184380
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		if (base.GClass435_0 != null && base.GClass435_0.BossShallAttack)
		{
			return new AICoreActionEndStruct("BossAt", true);
		}
		if (this.Boolean_0)
		{
			return new AICoreActionEndStruct("EndPeaceAtH", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x0600181F RID: 6175 RVA: 0x002CDB5C File Offset: 0x002CBD5C
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (base.GClass435_0 == null)
		{
			return base.EndHoldPosition();
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null || (goalEnemy.IsVisible && goalEnemy.CanShoot))
		{
			this.Bool_2 = false;
			return new AICoreActionEndStruct("VisibleCanS", true);
		}
		if (this.Bool_2)
		{
			if (this.Float_2 < Time.time)
			{
				this.Bool_2 = false;
				return new AICoreActionEndStruct("endHoldEnab", true);
			}
			return this.AICoreActionEndStruct_1;
		}
		else
		{
			if (base.GClass435_0.AssaultFollowersShallAttack && Time.time - goalEnemy.TimeLastSeen < this.BotOwner_0.Settings.FileSettings.Boss.GLUHAR_TIME_TO_ASSAULT)
			{
				return new AICoreActionEndStruct("AssaultFoll", true);
			}
			if (this.Boolean_0)
			{
				return new AICoreActionEndStruct("EndPeaceAtH", true);
			}
			if (!this.BotOwner_0.Memory.IsInCover)
			{
				return new AICoreActionEndStruct("IsInCover", true);
			}
			return this.AICoreActionEndStruct_1;
		}
	}

	// Token: 0x06001820 RID: 6176 RVA: 0x001861BD File Offset: 0x001843BD
	public void method_32()
	{
		if (base.GClass435_0 != null)
		{
			base.GClass435_0.AssaultFollowersShallAttack = true;
		}
	}

	// Token: 0x06001821 RID: 6177 RVA: 0x002CDC60 File Offset: 0x002CBE60
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_33()
	{
		this.method_35();
		if (this.CustomNavigationPoint_2 != null && this.method_36())
		{
			if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.CurCustomCoverPoint.Id == this.CustomNavigationPoint_2.Id)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, "IsEnemyAtMyPlace", null);
			}
			if (this.CustomNavigationPoint_2.CanIShootToEnemy)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "CanIShootEn", null);
			}
		}
		if (base.GClass435_0 != null && (base.GClass435_0.SecurityFightAtHomeEnought || base.GClass435_0.SecurityCount == 0))
		{
			return base.GetDecision();
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && goalEnemy.IsVisible)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootZone", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "FightAtZone", null);
	}

	// Token: 0x06001822 RID: 6178 RVA: 0x002CDD48 File Offset: 0x002CBF48
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_34()
	{
		if (base.GClass435_0 == null || base.GClass435_0.AssaultFollowersShallAttack || this.BotOwner_0.BotFollower.BossToFollow == null)
		{
			return base.GetDecision();
		}
		if (!this.ShallGoNearBoss())
		{
			return base.GetDecision();
		}
		if ((this.BotOwner_0.BotFollower.BossToFollow.Position - this.BotOwner_0.Position).sqrMagnitude > 100f)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToCoverPoint, "sDistBoss>1", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "sDistBoss>1", null);
	}

	// Token: 0x06001823 RID: 6179 RVA: 0x002CDDE0 File Offset: 0x002CBFE0
	public void method_35()
	{
		if (this.Float_8 < Time.time)
		{
			ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
			CoverSearchData data = new CoverSearchData(this.BotOwner_0.Position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 900f, 0f, CoverSearchType.distToToCenter, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, false, new int?(base.GClass435_0.CorePlace.AreaId), null, "Default");
			this.Float_8 = Time.time + 3f;
			CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			if (coverPointMain != this.CustomNavigationPoint_2)
			{
				if (coverPointMain != null && coverPointMain.CanIShootToEnemy)
				{
					this.CustomNavigationPoint_2 = coverPointMain;
					this.CustomNavigationPoint_2.SetOwner(this.BotOwner_0);
					return;
				}
				if (this.CustomNavigationPoint_2 != null)
				{
					this.CustomNavigationPoint_2.SetFree();
				}
				this.CustomNavigationPoint_2 = null;
			}
		}
	}

	// Token: 0x06001824 RID: 6180 RVA: 0x002CDEE8 File Offset: 0x002CC0E8
	public bool method_36()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && goalEnemy.Person.AIData.PlaceInfo != base.GClass435_0.CorePlace;
	}

	// Token: 0x06001825 RID: 6181 RVA: 0x002CDF2C File Offset: 0x002CC12C
	public void method_37()
	{
		if (base.GClass435_0 != null && !base.GClass435_0.AssaultFollowersShallAttack)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy != null && goalEnemy.IsVisible)
			{
				base.GClass435_0.AssaultFollowersShallAttack = true;
			}
		}
	}

	// Token: 0x06001826 RID: 6182 RVA: 0x001861D3 File Offset: 0x001843D3
	public override void Dispose()
	{
		this.BotOwner_0.ShootData.OnTriggerPressed -= this.method_32;
		base.Dispose();
	}

	// Token: 0x0400114B RID: 4427
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_2;

	// Token: 0x0400114C RID: 4428
	[NonSerialized]
	public float Float_8;
}
