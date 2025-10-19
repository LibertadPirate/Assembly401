using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000285 RID: 645
public class BotDogFight : GClass429
{
	// Token: 0x1700040B RID: 1035
	// (get) Token: 0x0600114E RID: 4430 RVA: 0x00181386 File Offset: 0x0017F586
	// (set) Token: 0x0600114F RID: 4431 RVA: 0x0018138E File Offset: 0x0017F58E
	public BotDogFightStatus DogFightState { get; set; }

	// Token: 0x06001150 RID: 4432 RVA: 0x00181397 File Offset: 0x0017F597
	public BotDogFight([NotNull] BotOwner owner) : base(owner)
	{
		this.DogFightState = BotDogFightStatus.none;
	}

	// Token: 0x06001151 RID: 4433 RVA: 0x001813B2 File Offset: 0x0017F5B2
	public void method_0()
	{
		this.DogFightState = BotDogFightStatus.shootFromPlace;
	}

	// Token: 0x06001152 RID: 4434 RVA: 0x002AD240 File Offset: 0x002AB440
	public bool method_1(out Vector3 trgPos)
	{
		trgPos = Vector3.zero;
		if (this.BotOwner_0.DoorOpener.DogFightHaveNearestDoor())
		{
			return false;
		}
		Vector3 a = -GClass855.NormalizeFastSelf(this.BotOwner_0.Memory.GoalEnemy.Direction);
		float num = 0f;
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(this.BotOwner_0.Position + a * 2f / 2f, out navMeshHit, 1f, -1))
		{
			trgPos = navMeshHit.position;
			Vector3 a2 = trgPos - this.BotOwner_0.Position;
			float magnitude = a2.magnitude;
			if (magnitude != 0f)
			{
				Vector3 a3 = a2 / magnitude;
				num = magnitude;
				if (NavMesh.SamplePosition(this.BotOwner_0.Position + a3 * 2f, out navMeshHit, 1f, -1))
				{
					trgPos = navMeshHit.position;
					num = (trgPos - this.BotOwner_0.Position).magnitude;
				}
			}
		}
		if (num != 0f && num > this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
		{
			this.PathCached.ClearCorners();
			if (NavMesh.CalculatePath(this.BotOwner_0.Position, trgPos, -1, this.PathCached) && this.PathCached.status == NavMeshPathStatus.PathComplete)
			{
				trgPos = this.PathCached.corners[this.PathCached.corners.Length - 1];
				return this.method_2(this.PathCached, num);
			}
		}
		return false;
	}

	// Token: 0x06001153 RID: 4435 RVA: 0x002AD3F8 File Offset: 0x002AB5F8
	public bool ShallStartCauseHavePlace()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		Vector3 vector;
		if (goalEnemy != null && goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Mind.DOG_FIGHT_IN && this.BotOwner_0.DogFight.method_1(out vector))
		{
			this.DogFightState = BotDogFightStatus.dogFight;
			return true;
		}
		return false;
	}

	// Token: 0x06001154 RID: 4436 RVA: 0x002AD464 File Offset: 0x002AB664
	public void ManualUpdate()
	{
		EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			this.DogFightState = BotDogFightStatus.none;
			return;
		}
		if (this.BotOwner_0.Memory.BotCurrentCoverInfo.UseDogFight(this.BotOwner_0.Settings.FileSettings.Cover.DOG_FIGHT_AFTER_LEAVE))
		{
			this.DogFightState = BotDogFightStatus.dogFight;
			return;
		}
		switch (this.DogFightState)
		{
		case BotDogFightStatus.none:
			if (goalEnemy.IsVisible && goalEnemy.Distance < this.BotOwner_0.Settings.FileSettings.Mind.DOG_FIGHT_IN)
			{
				Vector3 vector;
				if (this.method_1(out vector))
				{
					this.DogFightState = BotDogFightStatus.dogFight;
					return;
				}
				this.method_0();
				return;
			}
			break;
		case BotDogFightStatus.dogFight:
			if (goalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Mind.DOG_FIGHT_OUT)
			{
				this.DogFightState = BotDogFightStatus.none;
				return;
			}
			break;
		case BotDogFightStatus.shootFromPlace:
			if (this.PosibleCheckCanGo < Time.time)
			{
				this.PosibleCheckCanGo = Time.time + 1f;
				Vector3 vector;
				if (this.method_1(out vector))
				{
					this.DogFightState = BotDogFightStatus.none;
				}
			}
			if (goalEnemy.Distance > this.BotOwner_0.Settings.FileSettings.Mind.DOG_FIGHT_OUT)
			{
				this.DogFightState = BotDogFightStatus.none;
			}
			break;
		default:
			return;
		}
	}

	// Token: 0x06001155 RID: 4437 RVA: 0x002AD5AC File Offset: 0x002AB7AC
	public void Fight()
	{
		if (this.NextRecalc < Time.time)
		{
			EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
			if (goalEnemy == null)
			{
				this.PursuitInProgress = false;
				return;
			}
			this.NextRecalc = Time.time + 1f;
			Vector3 position;
			if (!this.PursuitInProgress && this.method_1(out position))
			{
				this.BotOwner_0.GoToPoint(position, true, -1f, false, false, true, false, false);
				return;
			}
			if (goalEnemy.CanShoot)
			{
				this.PursuitInProgress = false;
				this.method_0();
				return;
			}
			this.PursuitInProgress = true;
			this.BotOwner_0.MoveToEnemyData.TryMoveToEnemy(goalEnemy.CurrPosition);
		}
	}

	// Token: 0x06001156 RID: 4438 RVA: 0x001813BB File Offset: 0x0017F5BB
	public bool method_2(NavMeshPath path, float straighDist)
	{
		return path.CalculatePathLength() < straighDist * 1.2f;
	}

	// Token: 0x04000DA5 RID: 3493
	[NonSerialized]
	public const float DIST_TO_BACK = 2f;

	// Token: 0x04000DA6 RID: 3494
	[NonSerialized]
	public float NextRecalc;

	// Token: 0x04000DA7 RID: 3495
	[NonSerialized]
	public float PosibleCheckCanGo;

	// Token: 0x04000DA8 RID: 3496
	[NonSerialized]
	public bool PursuitInProgress;

	// Token: 0x04000DA9 RID: 3497
	[NonSerialized]
	public NavMeshPath PathCached = new NavMeshPath();
}
