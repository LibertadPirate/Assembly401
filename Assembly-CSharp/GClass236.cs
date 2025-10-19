using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000177 RID: 375
public abstract class GClass236 : GClass200<GClass26>
{
	// Token: 0x1700025D RID: 605
	// (get) Token: 0x06000938 RID: 2360 RVA: 0x0017B9C3 File Offset: 0x00179BC3
	public virtual float SDIST_TOO_CLOSE_TO_FINAL
	{
		get
		{
			return 64f;
		}
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x06000939 RID: 2361 RVA: 0x0017B9CA File Offset: 0x00179BCA
	public virtual float NEXT_COVER_LONG
	{
		get
		{
			return 10f;
		}
	}

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x0600093A RID: 2362 RVA: 0x0017B9D1 File Offset: 0x00179BD1
	public virtual float NEXT_COVER_SHORT
	{
		get
		{
			return 4f;
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x0600093B RID: 2363 RVA: 0x0017B9D8 File Offset: 0x00179BD8
	public virtual float STAY_AT_COVER_WITH_ENEMY
	{
		get
		{
			return 4f;
		}
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x0600093C RID: 2364 RVA: 0x0017B9DF File Offset: 0x00179BDF
	public virtual float ENEMY_VISIBLE_RECENTLY
	{
		get
		{
			return 6f;
		}
	}

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x0600093D RID: 2365 RVA: 0x0017B9E6 File Offset: 0x00179BE6
	public virtual float STAY_AT_COVER
	{
		get
		{
			return 9f;
		}
	}

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x0600093E RID: 2366 RVA: 0x0017B9ED File Offset: 0x00179BED
	public virtual float CHANCE_TO_SPRINT
	{
		get
		{
			return 50f;
		}
	}

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x0600093F RID: 2367 RVA: 0x0017B9F4 File Offset: 0x00179BF4
	public virtual float DIST_TO_SPRINT
	{
		get
		{
			return 3f;
		}
	}

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x06000940 RID: 2368 RVA: 0x0017B9FB File Offset: 0x00179BFB
	public virtual float DIST_TO_COVER_SPRINT_MIN
	{
		get
		{
			return 3f;
		}
	}

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x06000941 RID: 2369 RVA: 0x0017BA02 File Offset: 0x00179C02
	public virtual float DIST_TO_COVER_SPRINT_MAX_OR_HIGHER
	{
		get
		{
			return 7f;
		}
	}

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x06000942 RID: 2370 RVA: 0x0017BA09 File Offset: 0x00179C09
	public virtual float CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x06000943 RID: 2371 RVA: 0x0017BA10 File Offset: 0x00179C10
	public virtual float CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return 60f;
		}
	}

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x06000944 RID: 2372 RVA: 0x0017BA17 File Offset: 0x00179C17
	public virtual float DIST_TO_SPRINT_SQR_MIN
	{
		get
		{
			return 9f;
		}
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x06000945 RID: 2373 RVA: 0x0017BA1E File Offset: 0x00179C1E
	public virtual float DIST_TO_SPRINT_SQR_MAX_OR_HIGHER
	{
		get
		{
			return 100f;
		}
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x06000946 RID: 2374 RVA: 0x0017BA25 File Offset: 0x00179C25
	public virtual float CHANCE_TO_SPRINT_SQR_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x06000947 RID: 2375 RVA: 0x0017BA2C File Offset: 0x00179C2C
	public virtual float CHANCE_TO_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return 100f;
		}
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x06000948 RID: 2376 RVA: 0x0017BA33 File Offset: 0x00179C33
	public virtual float CHANCE_TO_STOP_SPRINT_SQR_ON_MIN_DIST_OR_LOWER
	{
		get
		{
			return 20f;
		}
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06000949 RID: 2377 RVA: 0x0017BA3A File Offset: 0x00179C3A
	public virtual float CHANCE_TO_STOP_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER
	{
		get
		{
			return 0f;
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x0600094A RID: 2378 RVA: 0x0017BA41 File Offset: 0x00179C41
	public virtual Vector3 MainTargetPosition
	{
		get
		{
			return this.BotOwner_0.Memory.CurCustomCoverPoint.Position;
		}
	}

	// Token: 0x0600094B RID: 2379 RVA: 0x0028B65C File Offset: 0x0028985C
	public GClass236(BotOwner bot, float chanceToShortStay, float chanceToNextStopShort) : base(bot)
	{
		this.BifacialTransform_0 = bot.Transform;
		this.Float_12 = chanceToShortStay;
		this.Float_13 = chanceToNextStopShort;
		BotMover mover = bot.Mover;
		mover.onPathCornerChanged = (Action<int, Vector3[]>)Delegate.Combine(mover.onPathCornerChanged, new Action<int, Vector3[]>(this.method_5));
	}

	// Token: 0x0600094C RID: 2380 RVA: 0x0028B710 File Offset: 0x00289910
	public void method_5(int pathCornerIndex, Vector3[] path)
	{
		float lengthSqr = 0f;
		if (pathCornerIndex < path.Length - 1)
		{
			lengthSqr = path[pathCornerIndex].SqrDistance(path[pathCornerIndex + 1]);
		}
		if (this.BotOwner_0.Mover.Sprinting)
		{
			if (GClass856.IsTrue100(this.method_12(lengthSqr)))
			{
				this.BotOwner_0.Sprint(false, true);
			}
			return;
		}
		float v = this.method_11(lengthSqr);
		this.BotOwner_0.Sprint(GClass856.IsTrue100(v), true);
	}

	// Token: 0x0600094D RID: 2381 RVA: 0x0028B78C File Offset: 0x0028998C
	public virtual void MoverToMainTarget(CustomNavigationPoint navigationPoint)
	{
		if (this.BotOwner_0.Memory.HaveEnemy)
		{
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnFight, true);
		}
		else
		{
			this.BotOwner_0.BotTalk.TrySay(EPhraseTrigger.OnMutter);
		}
		this.BotOwner_0.Memory.SetCoverPoints(navigationPoint, "");
		if (navigationPoint == null || !this.method_6(navigationPoint.Position))
		{
			this.BotOwner_0.GoToPoint(navigationPoint);
		}
		this.BotOwner_0.Sprint(false, true);
	}

	// Token: 0x0600094E RID: 2382 RVA: 0x0028B818 File Offset: 0x00289A18
	public bool method_6(Vector3 navigationPoint)
	{
		bool result = false;
		if (this.Vector3_0 != null)
		{
			Vector3 vector = this.Vector3_0[0];
			Vector3 a = this.Vector3_0[this.Vector3_0.Length - 1];
			float num = (vector - this.BotOwner_0.Position).sqrMagnitude;
			float sqrMagnitude = (a - navigationPoint).sqrMagnitude;
			if (num > 0.25f && NavMesh.CalculatePath(this.BotOwner_0.Position, vector, -1, this.NavMeshPath_2) && this.NavMeshPath_2.status == NavMeshPathStatus.PathComplete)
			{
				this.Vector3_0 = BotPathFinderClass.LinkWays(new List<Vector3[]>
				{
					this.NavMeshPath_2.corners,
					this.Vector3_0
				});
				vector = this.Vector3_0[0];
				a = this.Vector3_0[this.Vector3_0.Length - 1];
				num = (vector - this.BotOwner_0.Position).sqrMagnitude;
				sqrMagnitude = (a - navigationPoint).sqrMagnitude;
			}
			if (num < 3f && sqrMagnitude < 3f)
			{
				result = true;
				num = (vector - this.BotOwner_0.Position).magnitude;
				this.BotOwner_0.GoToByWay(this.Vector3_0, -1f);
			}
			this.Vector3_0 = null;
		}
		return result;
	}

	// Token: 0x0600094F RID: 2383 RVA: 0x0028B984 File Offset: 0x00289B84
	public override void UpdateNodeByBrain(GClass26 data)
	{
		base.method_0(true);
		this.BotOwner_0.SetTargetMoveSpeed(1f);
		this.BotOwner_0.Mover.SetPose(1f);
		this.BotOwner_0.WeaponManager.TryReloadWeaponOrUnderbarrelLauncher();
		switch (this.EtacticalMove_0)
		{
		case ETacticalMove.moveToTarget:
			if (this.Float_1 < Time.time)
			{
				this.Float_1 = Time.time + 2f;
				this.method_17();
			}
			this.MoveToMainTarget();
			this.method_9();
			this.LookSimple();
			this.method_7();
			return;
		case ETacticalMove.moveToSub:
			this.method_15();
			this.LookSimple();
			this.method_7();
			if (Time.time - this.Float_3 > 30f && this.Float_3 > -1f)
			{
				this.method_14(ETacticalMove.stayAtSub);
				return;
			}
			break;
		case ETacticalMove.stayAtSub:
			this.method_16();
			this.LookStaingAtSub();
			break;
		default:
			return;
		}
	}

	// Token: 0x06000950 RID: 2384 RVA: 0x0017BA58 File Offset: 0x00179C58
	public void method_7()
	{
		if (this.BotOwner_0.Mover.DistDestination < 2f)
		{
			this.BotOwner_0.Mover.Sprint(false, true);
		}
	}

	// Token: 0x06000951 RID: 2385
	public abstract void LookSimple();

	// Token: 0x06000952 RID: 2386 RVA: 0x0017BA83 File Offset: 0x00179C83
	public virtual void LookStaingAtSub()
	{
		if (this.Bool_0)
		{
			this.UpdateLookFromCover();
			return;
		}
		this.method_8();
	}

	// Token: 0x06000953 RID: 2387 RVA: 0x0017BA9A File Offset: 0x00179C9A
	public void method_8()
	{
		if (this.GroupPoint_0 != null && this.CustomNavigationPoint_0 != null)
		{
			this.BotOwner_0.LookData.SetLookPointByHearing(this.CustomNavigationPoint_0);
			return;
		}
		this.BotOwner_0.LookData.SetLookPointByHearing(null);
	}

	// Token: 0x06000954 RID: 2388 RVA: 0x0028BA6C File Offset: 0x00289C6C
	public virtual void UpdateLookFromCover()
	{
		GroupPoint groupPoint_ = this.GroupPoint_0;
		if (groupPoint_ == null)
		{
			return;
		}
		if (GClass855.SqrDistHorizontal(groupPoint_.FirePosition, groupPoint_.Position) > 0.1f)
		{
			Vector3 wallDirection = groupPoint_.WallDirection;
			this.BotOwner_0.Tilt.Set(groupPoint_.TiltType);
			this.BotOwner_0.Steering.LookToDirection(wallDirection);
		}
		else
		{
			this.method_8();
		}
		CoverLevel coverLevel = groupPoint_.CoverLevel;
		if (coverLevel == CoverLevel.Stay)
		{
			this.BotOwner_0.SetPose(1f);
			return;
		}
		if (coverLevel - CoverLevel.Sit > 1)
		{
			return;
		}
		this.BotOwner_0.SetPose(0.1f);
	}

	// Token: 0x06000955 RID: 2389 RVA: 0x0028BB08 File Offset: 0x00289D08
	public virtual void MoveToMainTarget()
	{
		bool flag = this.BotOwner_0.Mover.IsComeTo(this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST, true, null);
		this.BotOwner_0.SetPose(1f);
		if (flag && !this.BotOwner_0.Memory.ComeToPoint())
		{
			this.BotOwner_0.BotAttackManager.UpdateNextTick();
		}
		if (!this.BotOwner_0.HasPathAndNotComplete && this.BotOwner_0.Memory.CurCustomCoverPoint != null && this.BotOwner_0.Memory.CurCustomCoverPoint.Owner == this.BotOwner_0.Id)
		{
			if ((this.BotOwner_0.Position - this.BotOwner_0.Memory.CurCustomCoverPoint.Position).sqrMagnitude > 1f)
			{
				if (this.BotOwner_0.Memory.CurCustomCoverPoint == null || !this.method_6(this.BotOwner_0.Memory.CurCustomCoverPoint.Position))
				{
					this.BotOwner_0.GoToPoint(this.BotOwner_0.Memory.CurCustomCoverPoint);
					return;
				}
			}
			else if (!this.BotOwner_0.Memory.ComeToPoint())
			{
				this.BotOwner_0.BotAttackManager.UpdateNextTick();
			}
		}
	}

	// Token: 0x06000956 RID: 2390 RVA: 0x0028BC64 File Offset: 0x00289E64
	public void method_9()
	{
		if (this.Float_5 > Time.time)
		{
			return;
		}
		this.Float_5 = Time.time + 2f;
		if (Time.time - this.Float_4 < this.Float_9)
		{
			return;
		}
		if (Time.time - this.BotOwner_0.Mover.LastPathSetTime < this.Float_9)
		{
			return;
		}
		int index;
		Vector3? vector = this.BotOwner_0.Mover.FindPointFarThan(15f, out index);
		if (vector == null)
		{
			return;
		}
		if ((vector.Value - this.BotOwner_0.Position).sqrMagnitude < this.SDIST_TOO_CLOSE_TO_FINAL)
		{
			return;
		}
		NavGraphVoxelSimple curVoxel = this.BotOwner_0.VoxelesPersonalData.CurVoxel;
		List<GroupPoint> points = curVoxel.Points;
		if (this.Ushort_0 == curVoxel.Id)
		{
			return;
		}
		int num = 0;
		int num2 = 0;
		foreach (GroupPoint groupPoint in points)
		{
			if (!this.HashSet_0.Contains(groupPoint.Id))
			{
				if (NavMesh.CalculatePath(this.BotOwner_0.Position, groupPoint.Position, -1, this.NavMeshPath_0) && this.NavMeshPath_0.status == NavMeshPathStatus.PathComplete)
				{
					if (groupPoint.IsFreeById(this.BotOwner_0.Id))
					{
						if (NavMesh.CalculatePath(groupPoint.Position, vector.Value, -1, this.NavMeshPath_1) && this.NavMeshPath_1.status == NavMeshPathStatus.PathComplete)
						{
							float num3 = this.NavMeshPath_1.CalculatePathLength();
							if (num3 > 20f)
							{
								num2++;
							}
							else
							{
								EnemyInfo goalEnemy = this.BotOwner_0.Memory.GoalEnemy;
								Vector3 mainTargetPosition = this.MainTargetPosition;
								if (this.BotOwner_0.Position.SqrDistance(mainTargetPosition) <= groupPoint.Position.SqrDistance(mainTargetPosition))
								{
									float num4 = this.method_13(this.BotOwner_0.Position, mainTargetPosition);
									if (this.method_13(groupPoint.Position, mainTargetPosition) <= num4 + 100f)
									{
										if (this.HashSet_0.Count > 15)
										{
											this.HashSet_0.Clear();
										}
										float v = this.method_10(num3);
										if ((goalEnemy == null || !goalEnemy.IsVisible) && num3 > this.DIST_TO_COVER_SPRINT_MIN)
										{
											bool val = GClass856.IsTrue100(v);
											this.BotOwner_0.Sprint(val, true);
										}
										Vector3[] corners = this.NavMeshPath_1.corners;
										List<Vector3> cornersFromIndex = this.BotOwner_0.Mover.GetCornersFromIndex(index);
										this.Vector3_0 = BotPathFinderClass.LinkWays(new List<Vector3[]>
										{
											corners,
											cornersFromIndex.ToArray()
										});
										this.Ushort_0 = curVoxel.Id;
										this.CustomNavigationPoint_0 = groupPoint.GetById(this.BotOwner_0.Id);
										this.HashSet_0.Add(groupPoint.Id);
										this.BotOwner_0.GoToByWay(this.NavMeshPath_0.corners, -1f);
										this.GroupPoint_0 = groupPoint;
										this.method_14(ETacticalMove.moveToSub);
										break;
									}
								}
							}
						}
						else
						{
							num2++;
						}
					}
				}
				else
				{
					num++;
				}
			}
		}
	}

	// Token: 0x06000957 RID: 2391 RVA: 0x0028BFB0 File Offset: 0x0028A1B0
	public float method_10(float length)
	{
		float num = Mathf.Clamp(length, this.DIST_TO_COVER_SPRINT_MIN, this.DIST_TO_COVER_SPRINT_MAX_OR_HIGHER);
		float t = 1f;
		if (Mathf.Abs(this.DIST_TO_COVER_SPRINT_MAX_OR_HIGHER - this.DIST_TO_COVER_SPRINT_MIN) > 0.001f)
		{
			t = (num - this.DIST_TO_COVER_SPRINT_MIN) / (this.DIST_TO_COVER_SPRINT_MAX_OR_HIGHER - this.DIST_TO_COVER_SPRINT_MIN);
		}
		return Mathf.Lerp(this.CHANCE_TO_COVER_SPRINT_ON_MIN_DIST_OR_LOWER, this.CHANCE_TO_COVER_SPRINT_ON_MAX_DIST_OR_HIGHER, t);
	}

	// Token: 0x06000958 RID: 2392 RVA: 0x0028C018 File Offset: 0x0028A218
	public float method_11(float lengthSqr)
	{
		float num = Mathf.Clamp(lengthSqr, this.DIST_TO_SPRINT_SQR_MIN, this.DIST_TO_SPRINT_SQR_MAX_OR_HIGHER);
		float t = 1f;
		if (Mathf.Abs(this.DIST_TO_SPRINT_SQR_MIN - this.DIST_TO_SPRINT_SQR_MAX_OR_HIGHER) > 0.001f)
		{
			t = (num - this.DIST_TO_SPRINT_SQR_MIN) / (this.DIST_TO_SPRINT_SQR_MAX_OR_HIGHER - this.DIST_TO_SPRINT_SQR_MIN);
		}
		return Mathf.Lerp(this.CHANCE_TO_SPRINT_SQR_ON_MIN_DIST_OR_LOWER, this.CHANCE_TO_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER, t);
	}

	// Token: 0x06000959 RID: 2393 RVA: 0x0028C080 File Offset: 0x0028A280
	public float method_12(float lengthSqr)
	{
		float num = Mathf.Clamp(lengthSqr, this.DIST_TO_SPRINT_SQR_MIN, this.DIST_TO_SPRINT_SQR_MAX_OR_HIGHER);
		float t = 1f;
		if (Mathf.Abs(this.DIST_TO_SPRINT_SQR_MIN - this.DIST_TO_SPRINT_SQR_MAX_OR_HIGHER) > 0.001f)
		{
			t = (num - this.DIST_TO_SPRINT_SQR_MIN) / (this.DIST_TO_SPRINT_SQR_MAX_OR_HIGHER - this.DIST_TO_SPRINT_SQR_MIN);
		}
		return Mathf.Lerp(this.CHANCE_TO_STOP_SPRINT_SQR_ON_MIN_DIST_OR_LOWER, this.CHANCE_TO_STOP_SPRINT_SQR_ON_MAX_DIST_OR_HIGHER, t);
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x0017BAD4 File Offset: 0x00179CD4
	public float method_13(Vector3 from, Vector3 to)
	{
		if (!NavMesh.CalculatePath(from, to, -1, this.NavMeshPath_3))
		{
			return float.MaxValue;
		}
		if (this.NavMeshPath_3.status != NavMeshPathStatus.PathComplete)
		{
			return 999999f;
		}
		return this.NavMeshPath_3.CalculatePathLength();
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0028C0E8 File Offset: 0x0028A2E8
	public void method_14(ETacticalMove st)
	{
		if (this.EtacticalMove_0 == st)
		{
			return;
		}
		if (this.EtacticalMove_0 == ETacticalMove.stayAtSub)
		{
			this.Float_4 = Time.time;
		}
		if (this.EtacticalMove_0 == ETacticalMove.moveToSub)
		{
			this.Float_3 = Time.time;
		}
		this.EtacticalMove_0 = st;
		this.BotOwner_0.LookData.ResetUpdateTime();
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x0028C140 File Offset: 0x0028A340
	public void method_15()
	{
		this.BotOwner_0.SetPose(1f);
		if (!this.BotOwner_0.HasPathAndNotComplete)
		{
			this.Float_2 = Time.time;
			if (!GClass856.IsTrue100(this.Float_12) && (!this.BotOwner_0.Memory.HaveEnemy || Time.time - this.BotOwner_0.Memory.GoalEnemy.TimeLastSeenReal >= this.ENEMY_VISIBLE_RECENTLY))
			{
				this.Float_7 = GClass856.GreateRandom(this.STAY_AT_COVER);
			}
			else
			{
				this.Float_7 = GClass856.GreateRandom(this.STAY_AT_COVER_WITH_ENEMY);
			}
			if (GClass856.IsTrue100(this.Float_13))
			{
				this.Float_9 = GClass856.GreateRandom(this.NEXT_COVER_SHORT);
			}
			else
			{
				this.Float_9 = GClass856.GreateRandom(this.NEXT_COVER_LONG);
			}
			this.Float_8 = Time.time;
			this.BotOwner_0.StopMove();
			this.Bool_2 = true;
			this.Bool_1 = true;
			if (this.GroupPoint_0 != null)
			{
				float num = GClass855.SqrDistHorizontal(this.GroupPoint_0.FirePosition, this.GroupPoint_0.Position);
				this.Bool_0 = (num > 0.1f);
			}
			else
			{
				this.Bool_0 = false;
			}
			this.BotObserveDataClass.SetVectorToLook(-this.GroupPoint_0.WallDirection);
			this.method_14(ETacticalMove.stayAtSub);
		}
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x0028C290 File Offset: 0x0028A490
	public void method_16()
	{
		GroupPoint groupPoint_ = this.GroupPoint_0;
		if (this.Bool_2)
		{
			this.BotOwner_0.StopMove();
			this.Bool_2 = false;
		}
		if (groupPoint_ != null && GClass855.SqrDistHorizontal(groupPoint_.FirePosition, groupPoint_.Position) > 0.1f)
		{
			this.BotOwner_0.SetPose(1f);
			Vector3 vector = Vector3.Lerp(groupPoint_.FirePosition, groupPoint_.Position, 0.3f);
			vector.y = groupPoint_.Position.y;
			float num = GClass855.SqrDistHorizontal(this.BotOwner_0.Position, vector);
			if (num > 0.010100001f && this.Float_6 < Time.time)
			{
				this.BotOwner_0.Sprint(false, true);
				this.Bool_1 = false;
				this.Float_6 = Time.time + 5f;
				bool flag = this.BotOwner_0.GoToPoint(vector, true, -1f, false, true, true, false, false) != NavMeshPathStatus.PathComplete;
				this.BotOwner_0.Mover.SetReachDist(0.1f);
				if (!flag)
				{
					this.Bool_2 = false;
				}
				else
				{
					this.Bool_2 = true;
				}
			}
			if (num < 0.1f)
			{
				this.Bool_2 = true;
			}
		}
		if (Time.time - this.Float_8 > this.Float_7)
		{
			this.method_14(ETacticalMove.moveToTarget);
			this.BotOwner_0.Tilt.Stop();
			this.method_17();
		}
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x0028C3E4 File Offset: 0x0028A5E4
	public void method_17()
	{
		bool flag;
		Vector3 centerPos;
		if (this.BotOwner_0.Memory.IsInCover && this.BotOwner_0.Memory.GoalEnemy != null && !this.BotOwner_0.LookSensor.EnoughDistToShoot(out flag))
		{
			centerPos = (this.BifacialTransform_0.position + this.BotOwner_0.Memory.GoalEnemy.EnemyLastPosition) / 2f;
		}
		else
		{
			centerPos = this.BotOwner_0.Transform.position;
		}
		if (this.BotOwner_0.Memory.CurCustomCoverPoint != null)
		{
			this.MoverToMainTarget(this.BotOwner_0.Memory.CurCustomCoverPoint);
			return;
		}
		this.BotOwner_0.BotAttackManager.TryPointGetting(centerPos, CoverShootType.shoot, LocalBotSettingsProviderClass.Core.START_DIST_TO_COV, CoverSearchType.distToBot, this.BotOwner_0.CurrentEnemyTargetPosition(true), new Action<CustomNavigationPoint>(this.MoverToMainTarget), new Action(GClass236.Class118.class118_0.method_0), true, false, true, null);
	}

	// Token: 0x040007DE RID: 2014
	[NonSerialized]
	public const float Float_0 = 100f;

	// Token: 0x040007DF RID: 2015
	[NonSerialized]
	public float Float_1;

	// Token: 0x040007E0 RID: 2016
	[NonSerialized]
	public ETacticalMove EtacticalMove_0;

	// Token: 0x040007E1 RID: 2017
	[NonSerialized]
	public float Float_2;

	// Token: 0x040007E2 RID: 2018
	[NonSerialized]
	public float Float_3 = -1f;

	// Token: 0x040007E3 RID: 2019
	[NonSerialized]
	public float Float_4;

	// Token: 0x040007E4 RID: 2020
	[NonSerialized]
	public float Float_5;

	// Token: 0x040007E5 RID: 2021
	[NonSerialized]
	public NavMeshPath NavMeshPath_0 = new NavMeshPath();

	// Token: 0x040007E6 RID: 2022
	[NonSerialized]
	public NavMeshPath NavMeshPath_1 = new NavMeshPath();

	// Token: 0x040007E7 RID: 2023
	[NonSerialized]
	public NavMeshPath NavMeshPath_2 = new NavMeshPath();

	// Token: 0x040007E8 RID: 2024
	[NonSerialized]
	public float Float_6;

	// Token: 0x040007E9 RID: 2025
	[NonSerialized]
	public float Float_7;

	// Token: 0x040007EA RID: 2026
	[NonSerialized]
	public float Float_8;

	// Token: 0x040007EB RID: 2027
	[NonSerialized]
	public float Float_9;

	// Token: 0x040007EC RID: 2028
	[NonSerialized]
	public ushort Ushort_0;

	// Token: 0x040007ED RID: 2029
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040007EE RID: 2030
	[NonSerialized]
	public GroupPoint GroupPoint_0;

	// Token: 0x040007EF RID: 2031
	[NonSerialized]
	public CustomNavigationPoint CustomNavigationPoint_0;

	// Token: 0x040007F0 RID: 2032
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040007F1 RID: 2033
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040007F2 RID: 2034
	[NonSerialized]
	public HashSet<int> HashSet_0 = new HashSet<int>();

	// Token: 0x040007F3 RID: 2035
	[NonSerialized]
	public BifacialTransform BifacialTransform_0;

	// Token: 0x040007F4 RID: 2036
	[NonSerialized]
	public const float Float_10 = 0.1f;

	// Token: 0x040007F5 RID: 2037
	[NonSerialized]
	public const float Float_11 = 0.010000001f;

	// Token: 0x040007F6 RID: 2038
	[NonSerialized]
	public NavMeshPath NavMeshPath_3 = new NavMeshPath();

	// Token: 0x040007F7 RID: 2039
	[NonSerialized]
	public float Float_12 = 80f;

	// Token: 0x040007F8 RID: 2040
	[NonSerialized]
	public float Float_13 = 60f;

	// Token: 0x040007F9 RID: 2041
	[NonSerialized]
	public Vector3[] Vector3_0;

	// Token: 0x02002221 RID: 8737
	[CompilerGenerated]
	[Serializable]
	public class Class118
	{
		// Token: 0x06010D88 RID: 69000 RVA: 0x0022F22D File Offset: 0x0022D42D
		public void method_0()
		{
		}

		// Token: 0x0400D006 RID: 53254
		public static readonly GClass236.Class118 class118_0 = new GClass236.Class118();

		// Token: 0x0400D007 RID: 53255
		public static Action action_0;
	}
}
