using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x020002AA RID: 682
public class BotRun : GClass429
{
	// Token: 0x060012D5 RID: 4821 RVA: 0x002B462C File Offset: 0x002B282C
	public static bool CalcPathToMoveZigZagAndGo(Vector3 targetPoint1, BotOwner bot, EZigZAgType type)
	{
		if (NavMesh.CalculatePath(bot.Transform.position, targetPoint1, -1, BotRun.CachePath) && BotRun.CachePath.status == NavMeshPathStatus.PathComplete)
		{
			BotRun.smethod_0(BotRun.CachePath.corners, bot, type);
			return true;
		}
		float maxDistance = 2.6f;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(targetPoint1, out navMeshHit, maxDistance, -1) && NavMesh.CalculatePath(bot.Transform.position, navMeshHit.position, -1, BotRun.CachePath) && BotRun.CachePath.status == NavMeshPathStatus.PathComplete)
		{
			BotRun.smethod_0(BotRun.CachePath.corners, bot, type);
			return true;
		}
		return false;
	}

	// Token: 0x060012D6 RID: 4822 RVA: 0x002B46C4 File Offset: 0x002B28C4
	public static void smethod_0(Vector3[] corners, BotOwner bot, EZigZAgType type)
	{
		if (bot.Settings.FileSettings.Move.NO_ZIG_ZAG)
		{
			bot.GoToByWay(corners, -1f);
			return;
		}
		List<Vector3> list = null;
		bool flag;
		if (type != EZigZAgType.allSteps && type == EZigZAgType.percentOffset)
		{
			flag = GClass635.ModifyZigZagPercentOffset(corners, 6f, 100f, 3f, 0.05f, out list);
		}
		else
		{
			flag = GClass635.ModifyZigZagAllSteps(corners, 6f, 2.2f, out list);
		}
		if (flag && list != null && list.Count > 0)
		{
			bot.GoToByWay(list.ToArray(), -1f);
			return;
		}
		bot.GoToByWay(corners, -1f);
	}

	// Token: 0x060012D7 RID: 4823 RVA: 0x00182587 File Offset: 0x00180787
	public BotRun(BotOwner owner) : base(owner)
	{
		this.CanRunByManyShoots = (owner.Profile.Info.Settings.Role == WildSpawnType.assault);
	}

	// Token: 0x060012D8 RID: 4824 RVA: 0x001825AE File Offset: 0x001807AE
	public void Run(CoverShootType shootType, ShootPointClass shootPos, float deltaCalcTime, bool notOpeningDoor, bool checkRecalc, bool zigZag)
	{
		this.method_0(shootType, deltaCalcTime, checkRecalc, zigZag);
		this.method_3(notOpeningDoor, -1f);
	}

	// Token: 0x060012D9 RID: 4825 RVA: 0x001825CA File Offset: 0x001807CA
	public bool RunAwayGrenade(float reachDist = -1f)
	{
		return this.method_3(false, reachDist);
	}

	// Token: 0x060012DA RID: 4826 RVA: 0x001825D4 File Offset: 0x001807D4
	public bool Run(Vector3 point, bool notOpeningDoor, float reachDist = -1f)
	{
		if (this.BotOwner_0.BotLay.IsLay)
		{
			this.BotOwner_0.BotLay.GetUp(false);
		}
		if (!this.method_2(point))
		{
			return false;
		}
		this.method_3(notOpeningDoor, reachDist);
		return true;
	}

	// Token: 0x060012DB RID: 4827 RVA: 0x0018260E File Offset: 0x0018080E
	public void EndMove()
	{
		this.Going = false;
	}

	// Token: 0x060012DC RID: 4828 RVA: 0x002B4760 File Offset: 0x002B2960
	public void CheckRunByShoots()
	{
		if (this.CanRunByManyShoots && this.NextTimeHeckRun < Time.time)
		{
			float num = 2f;
			if (this.BotOwner_0.ShootData.IsManySHootsOnAttack() && this.BotOwner_0.Memory.GoalEnemy.Distance > LocalBotSettingsProviderClass.Core.MIN_DIST_TO_RUN_WHILE_ATTACK_MOVING)
			{
				float num2 = float.MaxValue;
				bool flag = false;
				foreach (EnemyInfo enemyInfo in this.BotOwner_0.EnemiesController.EnemyInfos.Values)
				{
					if (enemyInfo != this.BotOwner_0.Memory.GoalEnemy && enemyInfo.Distance < num2)
					{
						num2 = enemyInfo.Distance;
						flag = true;
					}
				}
				if (!flag || num2 < LocalBotSettingsProviderClass.Core.MIN_DIST_TO_RUN_WHILE_ATTACK_MOVING_OTHER_ENEMIS)
				{
					Vector3 direction = this.BotOwner_0.Memory.GoalEnemy.Direction;
					if (Vector3.Dot(this.BotOwner_0.Mover.NormDirCurPoint, direction) < 0f)
					{
						num = 15f;
						this.RunFor(5f);
					}
				}
			}
			this.NextTimeHeckRun = Time.time + num;
		}
	}

	// Token: 0x060012DD RID: 4829 RVA: 0x00182617 File Offset: 0x00180817
	public void RunFor(float sec)
	{
		this.TryRunUntilVal = true;
		this.TryRunUntil = Time.time + sec;
	}

	// Token: 0x060012DE RID: 4830 RVA: 0x0018262D File Offset: 0x0018082D
	public void StopRunAnyway()
	{
		this.TryRunUntilVal = false;
	}

	// Token: 0x060012DF RID: 4831 RVA: 0x002B48AC File Offset: 0x002B2AAC
	public bool ShallRunAnyway()
	{
		if (this.BotOwner_0.Settings.FileSettings.Mind.NO_RUN_AWAY_FOR_SAFE)
		{
			return false;
		}
		if (this.BotOwner_0.Memory.GoalEnemy != null && this.BotOwner_0.Memory.GoalEnemy.Distance < LocalBotSettingsProviderClass.Core.MIN_DIST_TO_STOP_RUN)
		{
			return false;
		}
		if (!this.TryRunUntilVal)
		{
			return false;
		}
		if (this.TryRunUntil > Time.time)
		{
			return true;
		}
		this.TryRunUntilVal = false;
		return false;
	}

	// Token: 0x060012E0 RID: 4832 RVA: 0x00182636 File Offset: 0x00180836
	public bool IsCoverGoodForRun(CustomNavigationPoint point)
	{
		return point != null && point.IsFreeById(this.BotOwner_0.Id) && !point.IsSpotted;
	}

	// Token: 0x060012E1 RID: 4833 RVA: 0x002B4930 File Offset: 0x002B2B30
	public void method_0(CoverShootType shootType, float deltaCalcTime, bool cantChangeCover, bool zigZag)
	{
		BotRun.Class189 @class = new BotRun.Class189();
		@class.botRun_0 = this;
		@class.zigZag = zigZag;
		if ((!this.BotOwner_0.Mover.HasPathAndNoComplete || !this.Going) && this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover)
		{
			this.Going = true;
			if (this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id) && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
			{
				this.method_1(this.BotOwner_0.Memory.CurCustomCoverPoint, @class.zigZag);
				return;
			}
		}
		else if (this.NextRecalcMove < Time.time && this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			this.NextRecalcMove = Time.time + 4f;
			this.Going = true;
			if (this.BotOwner_0.Memory.CurCustomCoverPoint.IsFreeById(this.BotOwner_0.Id) && !this.BotOwner_0.Memory.CurCustomCoverPoint.IsSpotted)
			{
				this.method_1(this.BotOwner_0.Memory.CurCustomCoverPoint, @class.zigZag);
				return;
			}
		}
		if (cantChangeCover && this.BotOwner_0.Memory.BotCurrentCoverInfo.HaveCover && this.IsCoverGoodForRun(this.BotOwner_0.Memory.CurCustomCoverPoint))
		{
			if (this.GoodCoverRechceckTime < Time.time)
			{
				this.GoodCoverRechceckTime = Time.time + 3f;
				this.method_1(this.BotOwner_0.Memory.CurCustomCoverPoint, @class.zigZag);
			}
			return;
		}
		if (this.NextPosibleRunTime < Time.time || this.BotOwner_0.Memory.BotCurrentCoverInfo.CovPoint == null)
		{
			this.NextPosibleRunTime = Time.time + deltaCalcTime;
			CoverSearchType searchType = this.BotOwner_0.Tactic.SubTactic.SearchRunToCover(shootType);
			if (shootType == CoverShootType.hide)
			{
				searchType = CoverSearchType.distToBotAndToCenter;
			}
			bool flag;
			Vector3 centerPos;
			if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.GoalEnemy != null && !this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag))
			{
				centerPos = (this.BotOwner_0.Position + this.BotOwner_0.Memory.GoalEnemy.EnemyLastPosition) / 2f;
			}
			else
			{
				centerPos = this.BotOwner_0.Transform.position;
			}
			ShootPointClass shoot2point = this.BotOwner_0.CurrentEnemyTargetPosition(true);
			float start_DIST_TO_COV = LocalBotSettingsProviderClass.Core.START_DIST_TO_COV;
			this.BotOwner_0.BotAttackManager.TryPointGetting(centerPos, shootType, start_DIST_TO_COV, searchType, shoot2point, new Action<CustomNavigationPoint>(@class.method_0), null, true, false, true, null);
		}
	}

	// Token: 0x060012E2 RID: 4834 RVA: 0x00182659 File Offset: 0x00180859
	public void method_1(CustomNavigationPoint target, bool withZIgZag)
	{
		if (withZIgZag && BotRun.CalcPathToMoveZigZagAndGo(target.Position, this.BotOwner_0, EZigZAgType.allSteps))
		{
			return;
		}
		this.BotOwner_0.GoToPoint(target);
	}

	// Token: 0x060012E3 RID: 4835 RVA: 0x002B4BFC File Offset: 0x002B2DFC
	public bool method_2(Vector3 point)
	{
		return this.NextPosibleRunTime >= Time.time || this.BotOwner_0.GoToPoint(point, true, -1f, false, true, true, false, false) == NavMeshPathStatus.PathComplete;
	}

	// Token: 0x060012E4 RID: 4836 RVA: 0x002B4C34 File Offset: 0x002B2E34
	public bool method_3(bool notOpeningDoor, float reachDist)
	{
		this.BotOwner_0.SetPose(1f);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		if (reachDist < 0f)
		{
			reachDist = this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST_RUN;
		}
		if (this.BotOwner_0.Mover.DistDestination < this.BotOwner_0.Settings.FileSettings.Move.RUN_TO_COVER_MIN)
		{
			this.BotOwner_0.Sprint(false, false);
		}
		if (this.BotOwner_0.DoorOpener.Interacting)
		{
			this.BotOwner_0.AimingManager.CurrentAiming.LoseTarget();
			if (notOpeningDoor)
			{
				this.BotOwner_0.Sprint(false, true);
			}
			else
			{
				this.BotOwner_0.Sprint(true, true);
			}
		}
		else
		{
			this.BotOwner_0.Sprint(true, true);
		}
		this.BotOwner_0.Steering.LookToMovingDirection();
		if (this.BotOwner_0.Mover.IsComeTo(reachDist, true, null))
		{
			this.BotOwner_0.Sprint(false, false);
			this.BotOwner_0.Memory.ComeToPoint();
			return true;
		}
		return false;
	}

	// Token: 0x04000EB3 RID: 3763
	[NonSerialized]
	public static NavMeshPath CachePath = new NavMeshPath();

	// Token: 0x04000EB4 RID: 3764
	[NonSerialized]
	public float GoodCoverRechceckTime;

	// Token: 0x04000EB5 RID: 3765
	[NonSerialized]
	public float NextPosibleRunTime;

	// Token: 0x04000EB6 RID: 3766
	[NonSerialized]
	public float TryRunUntil;

	// Token: 0x04000EB7 RID: 3767
	[NonSerialized]
	public bool TryRunUntilVal;

	// Token: 0x04000EB8 RID: 3768
	[NonSerialized]
	public bool Going;

	// Token: 0x04000EB9 RID: 3769
	[NonSerialized]
	public float NextTimeHeckRun;

	// Token: 0x04000EBA RID: 3770
	[NonSerialized]
	public float NextRecalcMove;

	// Token: 0x04000EBB RID: 3771
	[NonSerialized]
	public bool CanRunByManyShoots;

	// Token: 0x02002275 RID: 8821
	[CompilerGenerated]
	public class Class189
	{
		// Token: 0x06010E50 RID: 69200 RVA: 0x0022FB69 File Offset: 0x0022DD69
		public void method_0(CustomNavigationPoint navigationPoint)
		{
			this.botRun_0.BotOwner_0.Memory.BotCurrentCoverInfo.SetCover(navigationPoint, true);
			this.botRun_0.method_1(navigationPoint, this.zigZag);
		}

		// Token: 0x0400D0D1 RID: 53457
		public BotRun botRun_0;

		// Token: 0x0400D0D2 RID: 53458
		public bool zigZag;
	}
}
