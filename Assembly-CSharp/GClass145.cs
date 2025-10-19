using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200034D RID: 845
public class GClass145 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x170004C1 RID: 1217
	// (get) Token: 0x06001ADA RID: 6874 RVA: 0x001888D5 File Offset: 0x00186AD5
	// (set) Token: 0x06001ADB RID: 6875 RVA: 0x001888DD File Offset: 0x00186ADD
	public bool HaveCoverToShoot { get; set; }

	// Token: 0x170004C2 RID: 1218
	// (get) Token: 0x06001ADC RID: 6876 RVA: 0x001888E6 File Offset: 0x00186AE6
	// (set) Token: 0x06001ADD RID: 6877 RVA: 0x001888EE File Offset: 0x00186AEE
	public CustomNavigationPoint PointToShoot { get; set; }

	// Token: 0x06001ADE RID: 6878 RVA: 0x001888F7 File Offset: 0x00186AF7
	public GClass145(BotOwner bot, int priority) : base(bot, priority)
	{
		this.BotFollower_0 = bot.BotFollower;
	}

	// Token: 0x06001ADF RID: 6879 RVA: 0x00188923 File Offset: 0x00186B23
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.Memory.HaveEnemy && (this.BotOwner_0.BotFollower.HaveBoss || this.BotOwner_0.Boss.IamBoss);
	}

	// Token: 0x06001AE0 RID: 6880 RVA: 0x002DAE38 File Offset: 0x002D9038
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

	// Token: 0x06001AE1 RID: 6881 RVA: 0x002DB254 File Offset: 0x002D9454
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

	// Token: 0x06001AE2 RID: 6882 RVA: 0x0018895D File Offset: 0x00186B5D
	public override string Name()
	{
		return "PmcUsec";
	}

	// Token: 0x06001AE3 RID: 6883 RVA: 0x002DB31C File Offset: 0x002D951C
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

	// Token: 0x06001AE4 RID: 6884 RVA: 0x002DB410 File Offset: 0x002D9610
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

	// Token: 0x06001AE5 RID: 6885 RVA: 0x002DB598 File Offset: 0x002D9798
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

	// Token: 0x06001AE6 RID: 6886 RVA: 0x002DB65C File Offset: 0x002D985C
	public bool method_15()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		return goalEnemy != null && goalEnemy.CanShoot && goalEnemy.IsVisible;
	}

	// Token: 0x06001AE7 RID: 6887 RVA: 0x00188964 File Offset: 0x00186B64
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (base.method_4())
		{
			return new AICoreActionEndStruct("ShootImmediately", true);
		}
		this.method_14();
		return base.EndRunToCover();
	}

	// Token: 0x06001AE8 RID: 6888 RVA: 0x00188986 File Offset: 0x00186B86
	public virtual bool ProtectWantKill()
	{
		return Time.time - this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal < this.BotOwner_0.Settings.FileSettings.Mind.ATTACK_ENEMY_IF_PROTECT_DELTA_LAST_TIME_SEEN;
	}

	// Token: 0x06001AE9 RID: 6889 RVA: 0x002DB690 File Offset: 0x002D9890
	public virtual bool ProtectCareKill()
	{
		bool flag;
		return (flag = (Time.time - this.method_19() < this.BotOwner_0.Settings.FileSettings.Mind.HOLD_IF_PROTECT_DELTA_LAST_TIME_SEEN)) && flag;
	}

	// Token: 0x06001AEA RID: 6890 RVA: 0x002DB6CC File Offset: 0x002D98CC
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

	// Token: 0x06001AEB RID: 6891 RVA: 0x001889BA File Offset: 0x00186BBA
	public override AICoreActionEndStruct EndAttackMoving()
	{
		this.method_14();
		if (this.HaveCoverToShoot && this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("pmcFindCove", true);
		}
		return base.EndAttackMoving();
	}

	// Token: 0x06001AEC RID: 6892 RVA: 0x001889EE File Offset: 0x00186BEE
	public override AICoreActionEndStruct EndGoToCoverPoint()
	{
		this.method_14();
		if (!this.Bool_4 && !this.HaveCoverToShoot)
		{
			return new AICoreActionEndStruct("!CoverNearB", true);
		}
		return base.EndGoToCoverPoint();
	}

	// Token: 0x06001AED RID: 6893 RVA: 0x00188A18 File Offset: 0x00186C18
	public override AICoreActionEndStruct EndGoToPoint()
	{
		AICoreActionEndStruct aicoreActionEndStruct = this.method_16();
		if (aicoreActionEndStruct.Value)
		{
			this.Float_9 = Time.time;
		}
		return aicoreActionEndStruct;
	}

	// Token: 0x06001AEE RID: 6894 RVA: 0x002DB70C File Offset: 0x002D990C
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

	// Token: 0x06001AEF RID: 6895 RVA: 0x002DB798 File Offset: 0x002D9998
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

	// Token: 0x06001AF0 RID: 6896 RVA: 0x00188A33 File Offset: 0x00186C33
	public Vector3 method_17()
	{
		if (this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			return this.BotOwner_0.BotFollower.BossToFollow.Position;
		}
		return this.BotOwner_0.Position;
	}

	// Token: 0x06001AF1 RID: 6897 RVA: 0x002DB80C File Offset: 0x002D9A0C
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

	// Token: 0x06001AF2 RID: 6898 RVA: 0x00188A68 File Offset: 0x00186C68
	public float method_19()
	{
		if (this.BotOwner_0.Settings.FileSettings.Mind.PROTECT_TIME_REAL)
		{
			return this.BotOwner_0.BotsGroup.EnemyLastSeenTimeReal;
		}
		return this.BotOwner_0.BotsGroup.EnemyLastSeenTimeSence;
	}

	// Token: 0x04001267 RID: 4711
	[NonSerialized]
	public const float Float_3 = 1f;

	// Token: 0x04001268 RID: 4712
	[NonSerialized]
	public const float Float_4 = 10f;

	// Token: 0x04001269 RID: 4713
	[NonSerialized]
	public float Float_5 = 100f;

	// Token: 0x0400126A RID: 4714
	[NonSerialized]
	public float Float_6 = 5f;

	// Token: 0x0400126B RID: 4715
	[NonSerialized]
	public float Float_7;

	// Token: 0x0400126C RID: 4716
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400126D RID: 4717
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x0400126E RID: 4718
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x0400126F RID: 4719
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x04001270 RID: 4720
	[NonSerialized]
	public BotFollower BotFollower_0;

	// Token: 0x04001271 RID: 4721
	[NonSerialized]
	public float Float_8;

	// Token: 0x04001272 RID: 4722
	[NonSerialized]
	public float Float_9;

	// Token: 0x04001273 RID: 4723
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x04001274 RID: 4724
	[CompilerGenerated]
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_1;
}
