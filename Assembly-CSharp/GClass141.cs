using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200034A RID: 842
public class GClass141 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004BD RID: 1213
	// (get) Token: 0x06001A99 RID: 6809 RVA: 0x001883CC File Offset: 0x001865CC
	// (set) Token: 0x06001A9A RID: 6810 RVA: 0x001883D4 File Offset: 0x001865D4
	public bool HaveCoverToShoot { get; set; }

	// Token: 0x170004BE RID: 1214
	// (get) Token: 0x06001A9B RID: 6811 RVA: 0x001883DD File Offset: 0x001865DD
	// (set) Token: 0x06001A9C RID: 6812 RVA: 0x001883E5 File Offset: 0x001865E5
	public CustomNavigationPoint PointToShoot { get; set; }

	// Token: 0x06001A9D RID: 6813 RVA: 0x001883EE File Offset: 0x001865EE
	public GClass141(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotFollower_0 = bot.BotFollower;
	}

	// Token: 0x06001A9E RID: 6814 RVA: 0x0018841A File Offset: 0x0018661A
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && (this.BotOwner_0.BotFollower.HaveBoss || this.BotOwner_0.Boss.IamBoss);
	}

	// Token: 0x06001A9F RID: 6815 RVA: 0x002D9508 File Offset: 0x002D7708
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (aicoreActionResultStruct != null)
		{
			return aicoreActionResultStruct.Value;
		}
		if (base.method_4())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "shootNow", null);
		}
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "!haveEnemy", null);
		}
		AICoreActionResultStruct<BotLogicDecision, GClass26> result;
		try
		{
			bool canShoot = goalEnemy.CanShoot;
			bool flag = this.ProtectWantKill();
			bool flag2 = this.ProtectCareKill();
			this.method_14();
			if (!goalEnemy.IsVisible && this.BotOwner_0.SmokeGrenade.ShallShoot())
			{
				result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "SmokeGrenad", null);
			}
			else if (this.HaveCoverToShoot && flag)
			{
				bool flag3 = base.method_5(goalEnemy);
				bool flag4 = this.method_15();
				if (flag3 && !flag4 && Time.time - goalEnemy.PersonalSeenTime < 3f)
				{
					result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "canShootLas", null);
				}
				else if (!flag4 && goalEnemy.Distance > 10f)
				{
					this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.PointToShoot, true);
					if (this.BotOwner_0.CanSprintPlayer)
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "goalEnemy.D", null);
					}
					else
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "goal.D", null);
					}
				}
				else if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.CurCustomCoverPoint.Id == this.PointToShoot.Id)
				{
					result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromCover, ".Memor", null);
				}
				else
				{
					result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, ".Memor", null);
				}
			}
			else
			{
				bool flag5 = false;
				if (canShoot)
				{
					float num;
					BotOwner closestFriend = this.BotOwner_0.Covers.GetClosestFriend(out num);
					flag5 = (num >= LocalBotSettingsProviderClass.Core.MIN_DIST_CLOSE_DEF || !(closestFriend != null) || closestFriend.Id > this.BotOwner_0.Id);
				}
				if (flag5)
				{
					if (goalEnemy.IsVisible)
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "goalEnemy.V", null);
					}
					else if (!base.method_12(this.BotOwner_0.Settings.FileSettings.Boss.IF_I_HITTED_GO_AWAY_SEC_HIT) && !this.BotOwner_0.Memory.IsUnderFire)
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "deltaLastHi", null);
					}
					else
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "deltaLastHi", null);
					}
				}
				else
				{
					if (flag2)
					{
						if (!this.method_15() && Time.time - goalEnemy.PersonalSeenTime < 3f)
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "goalEnemy.P", null);
						}
						if (flag)
						{
							return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToEnemy, "wantKill", null);
						}
					}
					if (this.BotOwner_0.Memory.IsInCover)
					{
						if (this.BotOwner_0.Medecine.FirstAid.Have2Do && (this.BotOwner_0.Memory.LastEnemy == null || Time.time - this.BotOwner_0.Memory.LastEnemyTimeSeen > this.BotOwner_0.Settings.FileSettings.Mind.PROTECT_DELTA_HEAL_SEC))
						{
							result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.heal, "PROTECTDELT", null);
						}
						else
						{
							Vector3 b = this.method_17();
							if ((this.BotOwner_0.Position - b).sqrMagnitude > this.Float_5)
							{
								result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_18(), "sDistCloseB", null);
							}
							else
							{
								result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "distToBoss", null);
							}
						}
					}
					else if (this.HaveCoverToShoot)
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "HaveCoverSh", null);
					}
					else
					{
						result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_18(), "HaveCoverSh", null);
					}
				}
			}
		}
		catch (Exception message)
		{
			if (!this.Bool_5)
			{
				Debug.LogError(message);
				this.Bool_5 = true;
				result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "erorrLoged", null);
			}
			else
			{
				result = new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "erorrLoged2", null);
			}
		}
		return result;
	}

	// Token: 0x06001AA0 RID: 6816 RVA: 0x002D9924 File Offset: 0x002D7B24
	public CustomNavigationPoint FollowerCheckData()
	{
		Vector3 position;
		if (this.BotOwner_0.BotFollower.HaveBoss)
		{
			position = this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		else
		{
			position = this.BotOwner_0.Position;
		}
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		CoverShootType shootType = CoverShootType.shoot;
		if (shootPointClass == null)
		{
			shootType = CoverShootType.hide;
		}
		CoverSearchData data = new CoverSearchData(position, this.BotOwner_0.CoverSearchInfo, shootType, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, 0f, CoverSearchType.closerToSelectedPoint, shootPointClass, null, new Vector3?(position), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
		return this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, true);
	}

	// Token: 0x06001AA1 RID: 6817 RVA: 0x00188454 File Offset: 0x00186654
	public override string Name()
	{
		return "PmcBear";
	}

	// Token: 0x06001AA2 RID: 6818 RVA: 0x002D99EC File Offset: 0x002D7BEC
	public void method_13()
	{
		if (this.Float_7 < Time.time)
		{
			Vector3 vector = this.method_17();
			this.Float_7 = Time.time + 1f;
			CoverSearchData data = new CoverSearchData(vector, this.BotOwner_0.CoverSearchInfo, CoverShootType.hide, this.Float_5, 0f, CoverSearchType.closerToSelectedPoint, null, null, new Vector3?(vector), ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(0f), PointsArrayType.byShootType, true, null, null, "Default");
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, true);
			if (this.CustomNavigationPoint_0 != null)
			{
				if ((vector - this.CustomNavigationPoint_0.Position).sqrMagnitude < this.Float_5 && !this.CustomNavigationPoint_0.IsSpotted)
				{
					this.Bool_4 = true;
					return;
				}
				this.Bool_4 = false;
				return;
			}
			else
			{
				this.Bool_4 = false;
			}
		}
	}

	// Token: 0x06001AA3 RID: 6819 RVA: 0x002D9AE0 File Offset: 0x002D7CE0
	public void method_14()
	{
		if (this.Float_8 < Time.time)
		{
			this.Float_8 = 1f + Time.time;
			Vector3 position;
			if (this.BotFollower_0.HaveBoss)
			{
				position = this.BotFollower_0.BossToFollow.Position;
			}
			else
			{
				position = this.BotOwner_0.Position;
			}
			this.PointToShoot = this.FollowerCheckData();
			if (this.PointToShoot != null && this.PointToShoot.IsFreeById(this.BotOwner_0.Id) && !this.PointToShoot.IsSpotted)
			{
				float sqrMagnitude = (position - this.PointToShoot.Position).sqrMagnitude;
				EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
				if (sqrMagnitude >= this.BotOwner_0.Settings.FileSettings.Boss.MAX_DIST_COVER_BOSS_SQRT)
				{
					this.HaveCoverToShoot = false;
					return;
				}
				if (this.ProtectCareKill())
				{
					bool canIShootToEnemy = this.PointToShoot.CanIShootToEnemy;
					this.HaveCoverToShoot = canIShootToEnemy;
				}
				else
				{
					this.HaveCoverToShoot = true;
				}
				if (this.HaveCoverToShoot && (this.BotOwner_0.Memory.CurCustomCoverPoint == null || this.BotOwner_0.Memory.CurCustomCoverPoint.Id != this.PointToShoot.Id))
				{
					this.BotOwner_0.Memory.BotCurrentCoverInfo.Spotted();
					this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.PointToShoot, true);
					return;
				}
			}
			else
			{
				this.HaveCoverToShoot = false;
			}
		}
	}

	// Token: 0x06001AA4 RID: 6820 RVA: 0x002D9C68 File Offset: 0x002D7E68
	public override AICoreActionEndStruct EndShootFromPlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return new AICoreActionEndStruct("enemynull", true);
		}
		if (this.BotOwner_0.DogFight.ShallStartCauseHavePlace())
		{
			return new AICoreActionEndStruct("StartH", true);
		}
		if (!goalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("!enemy.CanS", true);
		}
		if (base.method_4())
		{
			return this.AICoreActionEndStruct_1;
		}
		if (base.method_3())
		{
			return new AICoreActionEndStruct("StartD", true);
		}
		if (goalEnemy.Distance < 1f)
		{
			return new AICoreActionEndStruct("enemy.Dista", true);
		}
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			return new AICoreActionEndStruct(".Reloa", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001AA5 RID: 6821 RVA: 0x002D9D2C File Offset: 0x002D7F2C
	public bool method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && goalEnemy.CanShoot && goalEnemy.IsVisible;
	}

	// Token: 0x06001AA6 RID: 6822 RVA: 0x0018845B File Offset: 0x0018665B
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_4())
		{
			return new AICoreActionEndStruct("ShootImmediately", true);
		}
		this.method_14();
		return base.EndRunToCover();
	}

	// Token: 0x06001AA7 RID: 6823 RVA: 0x0018847D File Offset: 0x0018667D
	public virtual bool ProtectWantKill()
	{
		return Time.time - this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal < this.BotOwner_0.Settings.FileSettings.Mind.ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN;
	}

	// Token: 0x06001AA8 RID: 6824 RVA: 0x002D9D60 File Offset: 0x002D7F60
	public virtual bool ProtectCareKill()
	{
		bool flag;
		return (flag = (Time.time - this.method_19() < this.BotOwner_0.Settings.FileSettings.Mind.HOLD_IF_PROTECT_DELTA_LAST_TIME_SEEN)) && flag;
	}

	// Token: 0x06001AA9 RID: 6825 RVA: 0x002D9D9C File Offset: 0x002D7F9C
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		this.method_14();
		bool flag = this.ProtectWantKill();
		bool flag2 = this.ProtectCareKill();
		if (flag && flag2 && !this.HaveCoverToShoot)
		{
			return base.EndGoToEnemy();
		}
		return new AICoreActionEndStruct("resEndG1", true);
	}

	// Token: 0x06001AAA RID: 6826 RVA: 0x001884B1 File Offset: 0x001866B1
	public override AICoreActionEndStruct EndAttackMoving()
	{
		this.method_14();
		if (this.HaveCoverToShoot && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("pmcFindCove", true);
		}
		return base.EndAttackMoving();
	}

	// Token: 0x06001AAB RID: 6827 RVA: 0x001884E5 File Offset: 0x001866E5
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		this.method_14();
		if (!this.Bool_4 && !this.HaveCoverToShoot)
		{
			return new AICoreActionEndStruct("!CoverNearB", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001AAC RID: 6828 RVA: 0x0018850F File Offset: 0x0018670F
	public override AICoreActionEndStruct EndGoToPoint()
	{
		AICoreActionEndStruct aicoreActionEndStruct = this.method_16();
		if (aicoreActionEndStruct.Value)
		{
			this.Float_9 = Time.time;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x06001AAD RID: 6829 RVA: 0x002D9DDC File Offset: 0x002D7FDC
	public AICoreActionEndStruct method_16()
	{
		this.method_14();
		if (this.Bool_4)
		{
			return new AICoreActionEndStruct("haveCoverN", true);
		}
		if ((this.BotOwner_0.GoToSomePointData.Point - this.method_17()).sqrMagnitude > this.Float_6 * this.Float_6)
		{
			return new AICoreActionEndStruct(">CloseBoss", true);
		}
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("AtPoint", true);
		}
		return base.EndGoToPoint();
	}

	// Token: 0x06001AAE RID: 6830 RVA: 0x002D9E68 File Offset: 0x002D8068
	public override AICoreActionEndStruct EndHoldPosition()
	{
		this.method_14();
		Vector3 b = this.method_17();
		if ((this.BotOwner_0.Position - b).sqrMagnitude > this.Float_5)
		{
			return new AICoreActionEndStruct(">CloseBoss", true);
		}
		if (this.HaveCoverToShoot && this.ProtectWantKill() && this.ProtectCareKill())
		{
			return new AICoreActionEndStruct("havecoverto", true);
		}
		return base.EndHoldPosition();
	}

	// Token: 0x06001AAF RID: 6831 RVA: 0x0018852A File Offset: 0x0018672A
	public Vector3 method_17()
	{
		if (this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			return this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		return this.BotOwner_0.Position;
	}

	// Token: 0x06001AB0 RID: 6832 RVA: 0x002D9EDC File Offset: 0x002D80DC
	public BotLogicDecision method_18()
	{
		Vector3 a = this.method_17();
		this.method_13();
		if (this.Bool_4)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			if (this.BotOwner_0.CanSprintPlayer)
			{
				return BotLogicDecision.runToCover;
			}
			return BotLogicDecision.attackMoving;
		}
		else
		{
			float a2 = 0.5f;
			float b = 2.5f;
			float x = GClass856.Random(0.5f, b) * (float)GClass856.RandomSing();
			float z = GClass856.Random(a2, b) * (float)GClass856.RandomSing();
			Vector3 vector = a + new Vector3(x, 0f, z);
			CustomNavigationPoint closestPoint = this.BotOwner_0.Covers.GetClosestPoint(vector, null, false, 1000);
			if (closestPoint != null)
			{
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(closestPoint, true);
				return BotLogicDecision.runToCover;
			}
			NavMeshHit navMeshHit;
			if (Time.time - this.Float_9 > 10f && NavMesh.SamplePosition(vector, out navMeshHit, this.Float_6, -1))
			{
				this.Vector3_0 = navMeshHit.position;
				this.BotOwner_0.GoToSomePointData.SetPoint(this.Vector3_0);
				return BotLogicDecision.goToPoint;
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(4f);
				return BotLogicDecision.holdPosition;
			}
			return BotLogicDecision.runToCover;
		}
	}

	// Token: 0x06001AB1 RID: 6833 RVA: 0x0018855F File Offset: 0x0018675F
	public float method_19()
	{
		if (this.BotOwner_0.Settings.FileSettings.Mind.PROTECT_TIME_REAL)
		{
			return this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal;
		}
		return this.BotOwner_0.BotsGroup.EnemyLastSeenTimeSence;
	}

	// Token: 0x04001246 RID: 4678
	[NonSerialized]
	public const float Float_3 = 1f;

	// Token: 0x04001247 RID: 4679
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x04001248 RID: 4680
	[NonSerialized]
	public float Float_5 = 100f;

	// Token: 0x04001249 RID: 4681
	[NonSerialized]
	public float Float_6 = 5f;

	// Token: 0x0400124A RID: 4682
	[NonSerialized]
	public float Float_7;

	// Token: 0x0400124B RID: 4683
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400124C RID: 4684
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400124D RID: 4685
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400124E RID: 4686
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400124F RID: 4687
	[NonSerialized]
	public BotFollower BotFollower_0;

	// Token: 0x04001250 RID: 4688
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001251 RID: 4689
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001252 RID: 4690
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001253 RID: 4691
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;
}
