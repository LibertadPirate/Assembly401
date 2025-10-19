using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200034B RID: 843
public class GClass142 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004BF RID: 1215
	// (get) Token: 0x06001AB2 RID: 6834 RVA: 0x0018859E File Offset: 0x0018679E
	// (set) Token: 0x06001AB3 RID: 6835 RVA: 0x001885A6 File Offset: 0x001867A6
	public bool HaveCoverToShoot { get; set; }

	// Token: 0x170004C0 RID: 1216
	// (get) Token: 0x06001AB4 RID: 6836 RVA: 0x001885AF File Offset: 0x001867AF
	// (set) Token: 0x06001AB5 RID: 6837 RVA: 0x001885B7 File Offset: 0x001867B7
	public CustomNavigationPoint PointToShoot { get; set; }

	// Token: 0x06001AB6 RID: 6838 RVA: 0x001885C0 File Offset: 0x001867C0
	public GClass142(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotFollower_0 = bot.BotFollower;
	}

	// Token: 0x06001AB7 RID: 6839 RVA: 0x001885F3 File Offset: 0x001867F3
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && (this.BotOwner_0.BotFollower.HaveBoss || this.BotOwner_0.Boss.IamBoss);
	}

	// Token: 0x06001AB8 RID: 6840 RVA: 0x002DA010 File Offset: 0x002D8210
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		AICoreActionResultStruct<BotLogicDecision, GClass26>? aicoreActionResultStruct = base.InFightLogic();
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "kg954", null);
		}
		if (aicoreActionResultStruct != null)
		{
			if (this.Bool_6 && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f)
			{
				if (this.BotOwner_0.Memory.IsInCover)
				{
					this.BotOwner_0.Memory.Spotted(false, null, null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMovingFlank, "kay3", null);
			}
			return aicoreActionResultStruct.Value;
		}
		else
		{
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
									result = this.method_18();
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
							result = this.method_18();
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
	}

	// Token: 0x06001AB9 RID: 6841 RVA: 0x002DA49C File Offset: 0x002D869C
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

	// Token: 0x06001ABA RID: 6842 RVA: 0x0018862D File Offset: 0x0018682D
	public override string Name()
	{
		return "Pmc";
	}

	// Token: 0x06001ABB RID: 6843 RVA: 0x002DA564 File Offset: 0x002D8764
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

	// Token: 0x06001ABC RID: 6844 RVA: 0x00188634 File Offset: 0x00186834
	public override AICoreActionEndStruct EndShootFromCover()
	{
		if (this.Bool_6 && Time.time - this.BotOwner_0.Memory.ComeToCoverTime > 5f)
		{
			return new AICoreActionEndStruct("ghyFlank", true);
		}
		return base.EndShootFromCover();
	}

	// Token: 0x06001ABD RID: 6845 RVA: 0x0018866F File Offset: 0x0018686F
	public override AICoreActionEndStruct EndAttackMovingFlank()
	{
		if (base.method_3())
		{
			return new AICoreActionEndStruct("96jk", true);
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("jh7", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x06001ABE RID: 6846 RVA: 0x002DA658 File Offset: 0x002D8858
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

	// Token: 0x06001ABF RID: 6847 RVA: 0x002DA7E0 File Offset: 0x002D89E0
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

	// Token: 0x06001AC0 RID: 6848 RVA: 0x002DA8A4 File Offset: 0x002D8AA4
	public bool method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && goalEnemy.CanShoot && goalEnemy.IsVisible;
	}

	// Token: 0x06001AC1 RID: 6849 RVA: 0x001886A9 File Offset: 0x001868A9
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_4())
		{
			return new AICoreActionEndStruct("ShootImmediately", true);
		}
		this.method_14();
		return base.EndRunToCover();
	}

	// Token: 0x06001AC2 RID: 6850 RVA: 0x001886CB File Offset: 0x001868CB
	public virtual bool ProtectWantKill()
	{
		return Time.time - this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal < this.BotOwner_0.Settings.FileSettings.Mind.ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN;
	}

	// Token: 0x06001AC3 RID: 6851 RVA: 0x002DA8D8 File Offset: 0x002D8AD8
	public virtual bool ProtectCareKill()
	{
		bool flag;
		return (flag = (Time.time - this.method_19() < this.BotOwner_0.Settings.FileSettings.Mind.HOLD_IF_PROTECT_DELTA_LAST_TIME_SEEN)) && flag;
	}

	// Token: 0x06001AC4 RID: 6852 RVA: 0x002DA914 File Offset: 0x002D8B14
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

	// Token: 0x06001AC5 RID: 6853 RVA: 0x001886FF File Offset: 0x001868FF
	public override AICoreActionEndStruct EndAttackMoving()
	{
		this.method_14();
		if (this.HaveCoverToShoot && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("pmcFindCove", true);
		}
		return base.EndAttackMoving();
	}

	// Token: 0x06001AC6 RID: 6854 RVA: 0x00188733 File Offset: 0x00186933
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		this.method_14();
		if (!this.Bool_4 && !this.HaveCoverToShoot)
		{
			return new AICoreActionEndStruct("!CoverNearB", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001AC7 RID: 6855 RVA: 0x0018875D File Offset: 0x0018695D
	public override AICoreActionEndStruct EndGoToPoint()
	{
		AICoreActionEndStruct aicoreActionEndStruct = this.method_16();
		if (aicoreActionEndStruct.Value)
		{
			this.Float_9 = Time.time;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x06001AC8 RID: 6856 RVA: 0x002DA954 File Offset: 0x002D8B54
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

	// Token: 0x06001AC9 RID: 6857 RVA: 0x002DA9E0 File Offset: 0x002D8BE0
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

	// Token: 0x06001ACA RID: 6858 RVA: 0x00188778 File Offset: 0x00186978
	public Vector3 method_17()
	{
		if (this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			return this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		return this.BotOwner_0.Position;
	}

	// Token: 0x06001ACB RID: 6859 RVA: 0x002DAA54 File Offset: 0x002D8C54
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_18()
	{
		Vector3 a = this.method_17();
		this.method_13();
		if (this.Bool_4)
		{
			this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
			if (this.BotOwner_0.CanSprintPlayer)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "hyt3", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.attackMoving, "ph4", null);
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
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "lkgr3", null);
			}
			NavMeshHit navMeshHit;
			if (Time.time - this.Float_9 > 10f && NavMesh.SamplePosition(vector, out navMeshHit, this.Float_6, -1))
			{
				this.Vector3_0 = navMeshHit.position;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "lj6", new GClass30(this.Vector3_0));
			}
			if (this.BotOwner_0.Memory.IsInCover)
			{
				this.HoldFor(4f);
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "oyh3", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "ljfe2", null);
		}
	}

	// Token: 0x06001ACC RID: 6860 RVA: 0x001887AD File Offset: 0x001869AD
	public float method_19()
	{
		if (this.BotOwner_0.Settings.FileSettings.Mind.PROTECT_TIME_REAL)
		{
			return this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal;
		}
		return this.BotOwner_0.BotsGroup.EnemyLastSeenTimeSence;
	}

	// Token: 0x04001254 RID: 4692
	[NonSerialized]
	public const float Float_3 = 1f;

	// Token: 0x04001255 RID: 4693
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x04001256 RID: 4694
	[NonSerialized]
	public float Float_5 = 100f;

	// Token: 0x04001257 RID: 4695
	[NonSerialized]
	public float Float_6 = 5f;

	// Token: 0x04001258 RID: 4696
	[NonSerialized]
	public float Float_7;

	// Token: 0x04001259 RID: 4697
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400125A RID: 4698
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400125B RID: 4699
	[NonSerialized]
	public bool Bool_6 = true;

	// Token: 0x0400125C RID: 4700
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400125D RID: 4701
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400125E RID: 4702
	[NonSerialized]
	public BotFollower BotFollower_0;

	// Token: 0x0400125F RID: 4703
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001260 RID: 4704
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001261 RID: 4705
	[NonSerialized]
	public const float Float_10 = 5f;

	// Token: 0x04001262 RID: 4706
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x04001263 RID: 4707
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;
}
