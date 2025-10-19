using System;
using EFT;
using UnityEngine;

// Token: 0x02000310 RID: 784
public class GClass144 : GClass142
{
	// Token: 0x06001827 RID: 6183 RVA: 0x001861F7 File Offset: 0x001843F7
	public GClass144(BotOwner bot, int priority) : base(bot, priority)
	{
		this.Gclass453_0 = new GClass453<GClass435>(bot);
	}

	// Token: 0x06001828 RID: 6184 RVA: 0x0018620D File Offset: 0x0018440D
	public override string Name()
	{
		return "SecurityGluhar";
	}

	// Token: 0x06001829 RID: 6185 RVA: 0x00186214 File Offset: 0x00184414
	public override void OnActivate()
	{
		this.Gclass453_0.FindBoss(null);
		base.OnActivate();
	}

	// Token: 0x0600182A RID: 6186 RVA: 0x002CDF78 File Offset: 0x002CC178
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		if (this.Gclass453_0 == null || this.Gclass453_0.BossLogic.BossShallAttack)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "BossAt", null);
		}
		if (this.Gclass453_0.BossLogic.SecurityWannaAttack)
		{
			return base.GetDecision();
		}
		if (this.Gclass453_0.BossLogic.FightAtZone)
		{
			return this.method_20();
		}
		return base.GetDecision();
	}

	// Token: 0x0600182B RID: 6187 RVA: 0x00186228 File Offset: 0x00184428
	public bool FightAtHome()
	{
		return this.Gclass453_0.BossLogic.SecurityFightAtHomeEnought && this.CustomNavigationPoint_2 != null;
	}

	// Token: 0x0600182C RID: 6188 RVA: 0x002CDFE4 File Offset: 0x002CC1E4
	public void CalcInnerCover()
	{
		if (this.Float_11 < Time.time)
		{
			if (this.Gclass453_0 == null)
			{
				return;
			}
			ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
			Vector3 position = this.BotOwner_0.Position;
			int num = 900;
			int value = (this.Gclass453_0.BossLogic.CorePlace != null) ? this.Gclass453_0.BossLogic.CorePlace.AreaId : -1;
			CoverSearchData data = new CoverSearchData(position, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, (float)num, 0f, CoverSearchType.distToToCenter, shoot2point, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, false, new int?(value), null, "Default");
			this.Float_11 = Time.time + 3f;
			CustomNavigationPoint coverPointMain = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
			if (coverPointMain != this.CustomNavigationPoint_2)
			{
				if (coverPointMain != null && coverPointMain.CanIShootToEnemy)
				{
					this.CustomNavigationPoint_2 = coverPointMain;
					this.CustomNavigationPoint_2.SetOwner(this.BotOwner_0);
				}
				else
				{
					if (this.CustomNavigationPoint_2 != null)
					{
						this.CustomNavigationPoint_2.SetFree();
					}
					this.CustomNavigationPoint_2 = null;
				}
				this.Gclass453_0.BossLogic.SetHaveCover(this.BotOwner_0.Id, this.CustomNavigationPoint_2 != null);
			}
		}
	}

	// Token: 0x0600182D RID: 6189 RVA: 0x00186247 File Offset: 0x00184447
	public override bool ProtectWantKill()
	{
		this.Gclass453_0.FindBoss(null);
		return this.Gclass453_0.BossLogic.SecurityWannaAttack;
	}

	// Token: 0x0600182E RID: 6190 RVA: 0x00186265 File Offset: 0x00184465
	public override bool ProtectCareKill()
	{
		return this.ProtectWantKill();
	}

	// Token: 0x0600182F RID: 6191 RVA: 0x0018626D File Offset: 0x0018446D
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.Gclass453_0 != null && this.Gclass453_0.BossLogic.FightAtZone && this.FightAtHome())
		{
			return new AICoreActionEndStruct("FightAtHome", true);
		}
		return base.EndHoldPosition();
	}

	// Token: 0x06001830 RID: 6192 RVA: 0x002CE144 File Offset: 0x002CC344
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("null", true);
		}
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("IsVisible", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001831 RID: 6193 RVA: 0x002CE1B4 File Offset: 0x002CC3B4
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_20()
	{
		if (this.BotOwner_0.Memory.GoalEnemy == null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "enemynull", null);
		}
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (!this.FightAtHome())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "FightAtZone", null);
		}
		if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.CurCustomCoverPoint == this.CustomNavigationPoint_2)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "FightAtHome", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "FightAtHome", null);
	}

	// Token: 0x06001832 RID: 6194 RVA: 0x001862A3 File Offset: 0x001844A3
	public override void Dispose()
	{
		this.Gclass453_0.Dispose();
		base.Dispose();
	}

	// Token: 0x0400114D RID: 4429
	[NonSerialized]
	public GClass453<GClass435> Gclass453_0;

	// Token: 0x0400114E RID: 4430
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_2;

	// Token: 0x0400114F RID: 4431
	[NonSerialized]
	public float Float_11;
}
