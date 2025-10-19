using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200030B RID: 779
public class GClass87 : BaseLogicLayerSimpleAbstractClass
{
	// Token: 0x060017DB RID: 6107 RVA: 0x002CC29C File Offset: 0x002CA49C
	public GClass87(BotOwner bot, int priority, float enemyDistanceToStartFight = -1f, float chanceToRun = -1f) : base(bot, priority)
	{
		this.Gclass528_0 = new GClass528(this.BotOwner_0);
		this.Gclass412_0 = this.BotOwner_0.BotsController.Bots.GetConnector();
		if (enemyDistanceToStartFight > 0f)
		{
			this.Float_3 = enemyDistanceToStartFight;
		}
		if (chanceToRun > 0f)
		{
			this.Float_4 = chanceToRun;
		}
		this.Vector3_1 = GClass856.RandomHorizontal(5f, 8f);
	}

	// Token: 0x060017DC RID: 6108 RVA: 0x002CC340 File Offset: 0x002CA540
	public void method_13()
	{
		float killa_AFTER_GRENADE_SUPPRESS_DELAY = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_AFTER_GRENADE_SUPPRESS_DELAY;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (killa_AFTER_GRENADE_SUPPRESS_DELAY > 0f && goalEnemy != null && !goalEnemy.CanShoot)
		{
			this.Nullable_0 = new BotLogicDecision?(BotLogicDecision.holdPosition);
			this.HoldFor(killa_AFTER_GRENADE_SUPPRESS_DELAY);
		}
	}

	// Token: 0x060017DD RID: 6109 RVA: 0x00185EDC File Offset: 0x001840DC
	public override bool ShallUseNow()
	{
		return this.BotOwner_0.CalledData.MayUse;
	}

	// Token: 0x060017DE RID: 6110 RVA: 0x00185EEE File Offset: 0x001840EE
	public override string Name()
	{
		return "Help";
	}

	// Token: 0x060017DF RID: 6111 RVA: 0x002CC3A0 File Offset: 0x002CA5A0
	public override CustomNavigationPoint FindPoint(CoverSearchData data, Func<CoverSearchData, CustomNavigationPoint> p, bool checkCurrent)
	{
		if (this.BotOwner_0.WeaponManager.Reload.Reloading)
		{
			data = this.method_15(data);
			return base.FindPoint(data, p, checkCurrent);
		}
		if (!this.Bool_4)
		{
			if (this.CustomNavigationPoint_0 != null)
			{
				return this.CustomNavigationPoint_0;
			}
		}
		else
		{
			this.Bool_4 = false;
		}
		return base.FindPoint(data, p, checkCurrent);
	}

	// Token: 0x060017E0 RID: 6112 RVA: 0x002CC400 File Offset: 0x002CA600
	public override AICoreActionResultStruct<BotLogicDecision, GClass26> GetDecision()
	{
		this.Bool_5 = false;
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			if (this.BotOwner_0.CalledData.Target != null)
			{
				if ((this.BotOwner_0.CalledData.Target.Value - this.BotOwner_0.Position).magnitude < 2f)
				{
					this.HoldFor(4f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "close wait", null);
				}
				Vector3 vector;
				if (this.method_17(this.BotOwner_0.CalledData.Target.Value, this.BotOwner_0.CalledData.ShouldComeNeartarget(), out vector))
				{
					Debug.DrawRay(vector, Vector3.up * 100f, Color.green, 3f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "NoEnemy", new GClass30(vector));
				}
			}
			Vector3 vector2;
			int num;
			if (this.BotOwner_0.CalledData.CallerGroupHaveEnemy && this.BotOwner_0.CalledData.TryGetPriorityEnemyPosition(out vector2, out num))
			{
				if ((vector2 - this.BotOwner_0.Position).magnitude < 2f)
				{
					this.HoldFor(4f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "close wait", null);
				}
				Vector3 vector3;
				if (this.method_17(vector2, num > 0, out vector3))
				{
					Debug.DrawRay(vector3, Vector3.up * 100f, Color.green, 3f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "NoEnemy", new GClass30(vector3));
				}
			}
			if (this.BotOwner_0.Memory.IsInCover && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(4f), "hf4", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "rf4", null);
		}
		else
		{
			if (this.Nullable_0 != null)
			{
				BotLogicDecision value = this.Nullable_0.Value;
				this.Nullable_0 = null;
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(value, "NextLogic", null);
			}
			int num2 = 0;
			this.List_0.Clear();
			foreach (KeyValuePair<IPlayer, EnemyInfo> keyValuePair in this.BotOwner_0.EnemiesController.EnemyInfos)
			{
				if (Mathf.Abs(keyValuePair.Value.CurrPosition.y - this.BotOwner_0.Position.y) < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_Y_DELTA_TO_BE_ENEMY_BOSS && keyValuePair.Value.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_DITANCE_TO_BE_ENEMY_BOSS)
				{
					num2++;
					this.List_0.Add(keyValuePair.Value);
				}
			}
			if (!goalEnemy.IsVisible)
			{
				if (this.BotOwner_0.SmokeGrenade.ShallShoot())
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootToSmoke, "ShootSmoke", null);
				}
				if (!this.BotOwner_0.SmokeGrenade.IsInSmoke)
				{
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_16(), "GoToEnemy", null);
				}
				if (this.BotOwner_0.Memory.IsInCover)
				{
					this.HoldFor(1f);
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.holdPosition, "RunToCover", null);
				}
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "RunToCover", null);
			}
			else
			{
				if (goalEnemy.Distance > this.Float_3)
				{
					BotLogicDecision action;
					if (!goalEnemy.IsVisible)
					{
						action = this.method_16();
					}
					else
					{
						action = BotLogicDecision.shootFromPlace;
					}
					return new AICoreActionResultStruct<BotLogicDecision, GClass26>(action, "EnemySoFar", null);
				}
				return this.method_19();
			}
		}
	}

	// Token: 0x060017E1 RID: 6113 RVA: 0x00185EF5 File Offset: 0x001840F5
	public override void OnActivate()
	{
		this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowStart += this.method_13;
		base.OnActivate();
	}

	// Token: 0x060017E2 RID: 6114 RVA: 0x00185F1E File Offset: 0x0018411E
	public override BotLogicDecision HoldFor(float sec)
	{
		this.Bool_5 = this.BotOwner_0.Memory.IsInCover;
		return base.HoldFor(sec);
	}

	// Token: 0x060017E3 RID: 6115 RVA: 0x00185F3D File Offset: 0x0018413D
	public override AICoreActionEndStruct EndGoToEnemy()
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		return base.EndGoToEnemy();
	}

	// Token: 0x060017E4 RID: 6116 RVA: 0x002CC7B4 File Offset: 0x002CA9B4
	public override AICoreActionEndStruct EndGoToPoint()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy != null && (goalEnemy.IsVisible || goalEnemy.CanShoot))
		{
			return new AICoreActionEndStruct("Enemy", true);
		}
		if (this.BotOwner_0.GoToSomePointData.IsCome())
		{
			return new AICoreActionEndStruct("Come", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017E5 RID: 6117 RVA: 0x002CC818 File Offset: 0x002CAA18
	public override AICoreActionEndStruct EndRunToCover()
	{
		if (this.BotOwner_0.Memory.IsInCover)
		{
			this.BotOwner_0.BotRun.EndMove();
			return new AICoreActionEndStruct("IsInCover", true);
		}
		if (base.method_3())
		{
			this.BotOwner_0.BotRun.EndMove();
			return new AICoreActionEndStruct("StartD", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017E6 RID: 6118 RVA: 0x002CC880 File Offset: 0x002CAA80
	public override AICoreActionEndStruct EndRunToEnemy()
	{
		if (this.BotOwner_0.Brain.LastDecision != null && this.BotOwner_0.Brain.LastDecision.Value == BotLogicDecision.runToEnemyZigZag)
		{
			float sqrMagnitude = (this.Vector3_0 - this.BotOwner_0.Position).sqrMagnitude;
			this.Vector3_0 = this.BotOwner_0.Position;
			if (this.Gclass528_0.CheckIsBadVal(sqrMagnitude, 0.0001f))
			{
				return new AICoreActionEndStruct("BadVal", true);
			}
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.CanShoot)
		{
			return new AICoreActionEndStruct("CanShoot", true);
		}
		if (this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, false, null))
		{
			return new AICoreActionEndStruct("isCome", true);
		}
		return base.EndRunToEnemy();
	}

	// Token: 0x060017E7 RID: 6119 RVA: 0x00185F7A File Offset: 0x0018417A
	public override AICoreActionEndStruct EndDogFight()
	{
		return base.EndDogFight();
	}

	// Token: 0x060017E8 RID: 6120 RVA: 0x002CC988 File Offset: 0x002CAB88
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
			return new AICoreActionEndStruct("DogFig", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017E9 RID: 6121 RVA: 0x00185F82 File Offset: 0x00184182
	public override bool CanSearchEnemy()
	{
		return false;
	}

	// Token: 0x060017EA RID: 6122 RVA: 0x002CCA04 File Offset: 0x002CAC04
	public void method_14()
	{
		if (this.Float_5 < Time.time)
		{
			this.Float_5 = 5f + Time.time;
			CoverSearchData data = this.method_15(null);
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		}
	}

	// Token: 0x060017EB RID: 6123 RVA: 0x002CCA54 File Offset: 0x002CAC54
	public override AICoreActionEndStruct EndHoldPosition()
	{
		if (this.BotOwner_0.Memory.GoalEnemy != null)
		{
			return new AICoreActionEndStruct("haveEnemy", true);
		}
		if (this.BotOwner_0.CalledData.Target == null)
		{
			if (this.CustomNavigationPoint_0 != null && !this.CustomNavigationPoint_0.IsFreeById(this.BotOwner_0.Id))
			{
				this.CustomNavigationPoint_0 = null;
			}
			if (this.CustomNavigationPoint_0 != null && this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint.Id != this.CustomNavigationPoint_0.Id)
			{
				this.BotOwner_0.Memory.Spotted(false, null, null);
				this.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(this.CustomNavigationPoint_0, true);
				return new AICoreActionEndStruct("betterCover", true);
			}
			float magnitude;
			if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
			{
				magnitude = (this.BotOwner_0.Memory.CurCustomCoverPoint.Position - this.BotOwner_0.CalledData.CallerPosition).magnitude;
			}
			else
			{
				magnitude = (this.BotOwner_0.Position - this.BotOwner_0.CalledData.CallerPosition).magnitude;
			}
			if (magnitude > this.Float_6)
			{
				this.method_14();
			}
		}
		if (base.method_7())
		{
			return new AICoreActionEndStruct("EndHol", true);
		}
		if (this.Bool_5 && !this.BotOwner_0.Memory.IsInCover)
		{
			return new AICoreActionEndStruct("!IsInCover", true);
		}
		return this.AICoreActionEndStruct_1;
	}

	// Token: 0x060017EC RID: 6124 RVA: 0x002CCC0C File Offset: 0x002CAE0C
	public CoverSearchData method_15(CoverSearchData data = null)
	{
		int num = 75;
		ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		Vector3 centerPos;
		if (this.BotOwner_0.CalledData.Target != null)
		{
			if (this.BotOwner_0.CalledData.ShouldComeNeartarget())
			{
				centerPos = this.BotOwner_0.CalledData.Target.Value + this.Vector3_1;
			}
			else
			{
				centerPos = this.BotOwner_0.CalledData.Target.Value;
			}
		}
		else
		{
			centerPos = this.BotOwner_0.CalledData.CallerPosition;
		}
		int num2 = num * num;
		return new CoverSearchData(centerPos, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, (float)num2, 0f, CoverSearchType.distToToCenter, shoot2point, null, null, (data != null) ? data.CheckShootHide : ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(-1f), PointsArrayType.byShootType, true, null, null, "Default");
	}

	// Token: 0x060017ED RID: 6125 RVA: 0x00185F85 File Offset: 0x00184185
	public BotLogicDecision method_16()
	{
		if (!GClass856.IsTrue100(this.Float_4))
		{
			return BotLogicDecision.goToEnemy;
		}
		return BotLogicDecision.runToEnemy;
	}

	// Token: 0x060017EE RID: 6126 RVA: 0x002CCCFC File Offset: 0x002CAEFC
	public bool method_17(Vector3 testTarget, bool findPlaceNear, out Vector3 vector3)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (findPlaceNear)
		{
			testTarget += GClass856.RandomHorizontal(6f, 8f);
		}
		NavMesh.CalculatePath(this.BotOwner_0.Position, testTarget, -1, navMeshPath);
		NavMeshPathStatus status = navMeshPath.status;
		if (status == NavMeshPathStatus.PathComplete)
		{
			vector3 = testTarget;
			return true;
		}
		if (status != NavMeshPathStatus.PathPartial)
		{
			vector3 = Vector3.zero;
			return false;
		}
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(testTarget, out navMeshHit, 8f, -1))
		{
			NavMesh.CalculatePath(this.BotOwner_0.Position, navMeshHit.position, -1, navMeshPath);
			NavMeshPathStatus status2 = navMeshPath.status;
			vector3 = navMeshPath.corners[navMeshPath.corners.Length - 1];
			return true;
		}
		Vector3 vector4 = navMeshPath.corners[navMeshPath.corners.Length - 1];
		vector3 = vector4;
		return true;
	}

	// Token: 0x060017EF RID: 6127 RVA: 0x002CCDD0 File Offset: 0x002CAFD0
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_18()
	{
		GClass413 closest = this.Gclass412_0.GetClosest(this.BotOwner_0);
		if (closest != null && closest.Dist < 1f)
		{
			IPlayer another = closest.GetAnother(this.BotOwner_0);
			if (another.IsAI && another.AIData.BotOwner.Id > this.BotOwner_0.Id)
			{
				Vector3 a = GClass855.Rotate90(-GClass855.NormalizeFastSelf(this.BotOwner_0.Memory.GoalEnemy.Direction), GClass855.SideTurn.left);
				NavMeshHit navMeshHit;
				if (NavMesh.SamplePosition(this.BotOwner_0.Position + a * 2f, out navMeshHit, 5f, -1))
				{
					Vector3 position = navMeshHit.position;
					NavMeshPath path = new NavMeshPath();
					if (NavMesh.CalculatePath(position, this.BotOwner_0.Position, -1, path))
					{
						return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.goToPoint, "ShootFromPl", new GClass30(position));
					}
				}
			}
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.shootFromPlace, "ShootFromPl", null);
	}

	// Token: 0x060017F0 RID: 6128 RVA: 0x002CCED4 File Offset: 0x002CB0D4
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_19()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		ShootPointClass shootPointClass = this.BotOwner_0.CurrentEnemyTargetPosition(true);
		if (shootPointClass != null)
		{
			shootPointClass.DistCoef = 0.7f;
			CoverSearchData data = new CoverSearchData((this.BotOwner_0.Position + shootPointClass.Point) / 2f, this.BotOwner_0.CoverSearchInfo, CoverShootType.shoot, 625f, 0f, CoverSearchType.distToToCenter, shootPointClass, null, null, ECheckSHootHide.shootAndHide, new CoverSearchDefenceDataClass(this.BotOwner_0.Settings.FileSettings.Cover.MIN_DEFENCE_LEVEL), PointsArrayType.byShootType, true, null, null, "Default");
			this.Bool_4 = true;
			float num = Time.time - goalEnemy.TimeLastSeenReal;
			if (!goalEnemy.IsVisible && num > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_START_SEARCH_SEC)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.search, "AssaultMode", null);
			}
			this.CustomNavigationPoint_0 = this.BotOwner_0.BotsGroup.CoverPointMaster.GetCoverPointMain(data, false);
		}
		if (base.method_3())
		{
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.dogFight, "AssaultMode", null);
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSE_ATTACK_DIST)
		{
			return this.method_20();
		}
		if (goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Boss.KILLA_MIDDLE_ATTACK_DIST)
		{
			return this.method_21();
		}
		return this.method_23();
	}

	// Token: 0x060017F1 RID: 6129 RVA: 0x002CD074 File Offset: 0x002CB274
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_20()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			this.Int_1++;
			return this.method_18();
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.goToEnemy), "CloseDist", null);
	}

	// Token: 0x060017F2 RID: 6130 RVA: 0x002CD0D0 File Offset: 0x002CB2D0
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_21()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_18();
		}
		if (this.BotOwner_0.Memory.IsInCover)
		{
			float num = Time.time - this.BotOwner_0.Memory.ComeToCoverTime;
			float num2 = this.BotOwner_0.Settings.FileSettings.Boss.KILLA_HOLD_DELAY - num;
			if (num2 > 0f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(num2), "MidDist", null);
			}
		}
		if (this.Bool_2)
		{
			return base.method_8(0f, null);
		}
		if (!goalEnemy.IsVisible && this.Int_1 > this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_TIMES)
		{
			this.Int_1 = 0;
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.HoldFor(this.BotOwner_0.Settings.FileSettings.Boss.KILLA_CLOSEATTACK_DELAY), "MidDist", null);
		}
		if (!goalEnemy.CanShoot && base.method_9())
		{
			this.BotOwner_0.WeaponManager.Reload.Reload();
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "MidDist", null);
		}
		return new AICoreActionResultStruct<BotLogicDecision, GClass26>(this.method_22(), "runMid", null);
	}

	// Token: 0x060017F3 RID: 6131 RVA: 0x00185F98 File Offset: 0x00184198
	public BotLogicDecision method_22()
	{
		return BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemyZigZag);
	}

	// Token: 0x060017F4 RID: 6132 RVA: 0x002CD21C File Offset: 0x002CB41C
	public AICoreActionResultStruct<BotLogicDecision, GClass26> method_23()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy.IsVisible && goalEnemy.CanShoot)
		{
			return this.method_18();
		}
		if (this.CustomNavigationPoint_0 == null)
		{
			if (!goalEnemy.IsVisible)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDist", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerAbstractClass.HoldOrCover(this.BotOwner_0), "FarestDist", null);
		}
		else
		{
			if ((this.CustomNavigationPoint_0.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BaseLogicLayerSimpleAbstractClass.TryMoveToEnemy(this.BotOwner_0, BotLogicDecision.runToEnemy), "FarestDist", null);
			}
			return new AICoreActionResultStruct<BotLogicDecision, GClass26>(BotLogicDecision.runToCover, "FarestDist", null);
		}
	}

	// Token: 0x060017F5 RID: 6133 RVA: 0x00185FA7 File Offset: 0x001841A7
	public override void Dispose()
	{
		this.BotOwner_0.WeaponManager.Grenades.OnGrenadeThrowStart -= this.method_13;
		base.Dispose();
	}

	// Token: 0x04001138 RID: 4408
	[NonSerialized]
	public float Float_3 = 20f;

	// Token: 0x04001139 RID: 4409
	[NonSerialized]
	public float Float_4 = 50f;

	// Token: 0x0400113A RID: 4410
	[NonSerialized]
	public int Int_1;

	// Token: 0x0400113B RID: 4411
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x0400113C RID: 4412
	[NonSerialized]
	public List<EnemyInfo> List_0 = new List<EnemyInfo>();

	// Token: 0x0400113D RID: 4413
	[NonSerialized]
	public bool Bool_4;

	// Token: 0x0400113E RID: 4414
	[NonSerialized]
	public GClass528 Gclass528_0;

	// Token: 0x0400113F RID: 4415
	[NonSerialized]
	public GClass412 Gclass412_0;

	// Token: 0x04001140 RID: 4416
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04001141 RID: 4417
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04001142 RID: 4418
	[NonSerialized]
	public bool Bool_5;

	// Token: 0x04001143 RID: 4419
	[NonSerialized]
	public float Float_5;

	// Token: 0x04001144 RID: 4420
	[NonSerialized]
	public float Float_6 = 15f;
}
