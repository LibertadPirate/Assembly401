using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x0200040A RID: 1034
public class GClass566 : GClass565
{
	// Token: 0x060021AF RID: 8623 RVA: 0x0018D3AE File Offset: 0x0018B5AE
	public GClass566(BotOwner owner, int index, GClass510 bossPatrolMoveSimple) : base(owner, index)
	{
		this.Gclass510_0 = bossPatrolMoveSimple;
		this.Gclass570_0 = bossPatrolMoveSimple.AllFollowersPatrolInfo;
	}

	// Token: 0x060021B0 RID: 8624 RVA: 0x002FE4F4 File Offset: 0x002FC6F4
	public override void Activate()
	{
		this.Float_8 = this.BotOwner_0.Settings.FileSettings.Boss.DELTA_DIST_DEST_BOSS_START_RUN_FOR_COVER_WITH_STOP;
		float dist_TO_START_RUN_FOR_COVER_WITH_STOP = this.BotOwner_0.Settings.FileSettings.Boss.DIST_TO_START_RUN_FOR_COVER_WITH_STOP;
		this.Float_10 = dist_TO_START_RUN_FOR_COVER_WITH_STOP * dist_TO_START_RUN_FOR_COVER_WITH_STOP;
		float num = dist_TO_START_RUN_FOR_COVER_WITH_STOP * 0.6f;
		this.Float_9 = num * num;
		base.Activate();
	}

	// Token: 0x060021B1 RID: 8625 RVA: 0x002FE55C File Offset: 0x002FC75C
	public override void Update()
	{
		this.method_8();
		this.BotOwner_0.Sprint(this.Bool_7, true);
		if (this.Bool_6)
		{
			this.BotOwner_0.StopMove();
			this.method_7();
			return;
		}
		bool extraTarget;
		GStruct25 gstruct = base.method_1(out extraTarget);
		float num;
		bool flag2;
		bool flag = (flag2 = GClass510.IsCome(this.BotOwner_0, new Vector3?(gstruct.Position), extraTarget, out num)) != this.Bool_5;
		if (this.Float_11 < Time.time)
		{
			this.Float_11 = Time.time + 5f;
			this.method_4(gstruct);
		}
		if (flag && this.BotOwner_0.Settings.FileSettings.Patrol.FOLLOWER_START_MOVE_DELAY > 0f)
		{
			this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Patrol.FOLLOWER_START_MOVE_DELAY;
		}
		this.Bool_5 = flag2;
		if (flag2)
		{
			float pose = gstruct.HasValue ? (gstruct.SitAtEnd ? 0f : 1f) : 1f;
			this.BotOwner_0.SetPose(pose);
			base.method_2(gstruct, true);
			this.BotOwner_0.StopMove();
		}
		else
		{
			if (base.HaveProblems)
			{
				this.BotObserveDataClass.SetVector(this.BotOwner_0.Mover.NormDirCurPoint, 15f);
			}
			if (this.Bool_2)
			{
				base.method_3(gstruct.Position, false);
			}
			else
			{
				PatrolPoint patrolPoint = this.BossPatrolPoint();
				if (patrolPoint != null)
				{
					base.method_3(patrolPoint.Position, false);
				}
			}
			this.BotObserveDataClass.Update();
		}
		if (this.Bool_1)
		{
			base.HaveProblems = false;
			return;
		}
		if (!this.Bool_4)
		{
			base.HaveProblems = false;
			return;
		}
		base.HaveProblems = false;
	}

	// Token: 0x060021B2 RID: 8626 RVA: 0x002FE71C File Offset: 0x002FC91C
	public void method_4(GStruct25 finalPos)
	{
		if (Time.time - this.Float_13 < 10f)
		{
			return;
		}
		Vector3 sourcePosition;
		if (this.Gclass570_0 == null)
		{
			GClass855.SideTurn side = GClass856.IsTrue100(50f) ? GClass855.SideTurn.left : GClass855.SideTurn.right;
			Vector3 a = GClass855.Rotate90(this.BotOwner_0.LookDirection, side);
			sourcePosition = this.BotOwner_0.Position - a * 10f;
		}
		else
		{
			float offset = this.Gclass570_0.GetOffset();
			Vector3 a2 = GClass855.RotateOnAngUp(this.BotOwner_0.LookDirection, offset);
			sourcePosition = this.BotOwner_0.Position - a2 * 10f;
		}
		NavMeshHit navMeshHit;
		if (NavMesh.SamplePosition(sourcePosition, out navMeshHit, 5f, -1))
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			NavMesh.CalculatePath(this.BotOwner_0.Position, navMeshHit.position, -1, navMeshPath);
			if (navMeshPath.status != NavMeshPathStatus.PathComplete)
			{
				return;
			}
			NavMeshPath navMeshPath2 = new NavMeshPath();
			float num = navMeshPath.CalculatePathLength();
			float magnitude = (this.BotOwner_0.Position - navMeshHit.position).magnitude;
			if (num > magnitude * 2f)
			{
				return;
			}
			NavMesh.CalculatePath(navMeshPath.corners[navMeshPath.corners.Length - 1], finalPos.Position, -1, navMeshPath2);
			if (navMeshPath2.status == NavMeshPathStatus.PathComplete)
			{
				Vector3[] way = this.method_5(navMeshPath.corners, navMeshPath2.corners);
				this.BotOwner_0.Mover.GoToByWay(way, 0.5f);
				this.Float_13 = Time.time;
			}
		}
	}

	// Token: 0x060021B3 RID: 8627 RVA: 0x002FE8A8 File Offset: 0x002FCAA8
	public Vector3[] method_5(Vector3[] p1, Vector3[] p2)
	{
		Vector3[] array = new Vector3[p1.Length + p2.Length];
		int num = 0;
		for (int i = 0; i < p1.Length; i++)
		{
			array[i] = p1[i];
			num++;
		}
		for (int j = 0; j < p2.Length; j++)
		{
			array[num] = p2[j];
			num++;
		}
		return array;
	}

	// Token: 0x060021B4 RID: 8628 RVA: 0x002FE908 File Offset: 0x002FCB08
	public void method_6()
	{
		float x = GClass856.Random(-1f, 1f);
		float z = GClass856.Random(-1f, 1f);
		Vector3 direction = GClass369.Test4Sides(new Vector3(x, 0f, z), this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
		this.BotObserveDataClass.SetVector(direction, 15f);
	}

	// Token: 0x060021B5 RID: 8629 RVA: 0x0018D3EC File Offset: 0x0018B5EC
	public void method_7()
	{
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060021B6 RID: 8630 RVA: 0x002FE974 File Offset: 0x002FCB74
	public void method_8()
	{
		if (this.Float_12 < Time.time)
		{
			this.Float_12 = Time.time + 2f;
			float distDestination = this.BotOwner_0.Mover.DistDestination;
			if (distDestination < 5f)
			{
				this.Bool_7 = false;
				return;
			}
			if (this.BotOwner_0.BotFollower.HaveBoss)
			{
				float sqrMagnitude = (this.BotOwner_0.BotFollower.BossToFollow.Position - this.BotOwner_0.Position).sqrMagnitude;
				if (this.Bool_7)
				{
					if (sqrMagnitude < this.Float_9)
					{
						this.Bool_7 = false;
						return;
					}
				}
				else if (sqrMagnitude > this.Float_10)
				{
					float distDestination2 = this.BotOwner_0.BotFollower.BossToFollow.Player().AIData.BotOwner.Mover.DistDestination;
					if (distDestination - distDestination2 > this.Float_8)
					{
						this.Bool_7 = true;
						return;
					}
				}
			}
			else
			{
				this.Bool_7 = false;
			}
		}
	}

	// Token: 0x040017DF RID: 6111
	[NonSerialized]
	public const float Float_4 = 50f;

	// Token: 0x040017E0 RID: 6112
	[NonSerialized]
	public const float Float_5 = 5f;

	// Token: 0x040017E1 RID: 6113
	[NonSerialized]
	public const float Float_6 = 33f;

	// Token: 0x040017E2 RID: 6114
	[NonSerialized]
	public const float Float_7 = 3f;

	// Token: 0x040017E3 RID: 6115
	[NonSerialized]
	public float Float_8 = 10f;

	// Token: 0x040017E4 RID: 6116
	[NonSerialized]
	public float Float_9 = 400f;

	// Token: 0x040017E5 RID: 6117
	[NonSerialized]
	public float Float_10 = 900f;

	// Token: 0x040017E6 RID: 6118
	[NonSerialized]
	public float Float_11;

	// Token: 0x040017E7 RID: 6119
	[NonSerialized]
	public float Float_12;

	// Token: 0x040017E8 RID: 6120
	[NonSerialized]
	public bool Bool_6;

	// Token: 0x040017E9 RID: 6121
	[NonSerialized]
	public bool Bool_7;

	// Token: 0x040017EA RID: 6122
	[NonSerialized]
	public GClass510 Gclass510_0;

	// Token: 0x040017EB RID: 6123
	[NonSerialized]
	public GClass570 Gclass570_0;

	// Token: 0x040017EC RID: 6124
	[NonSerialized]
	public float Float_13;
}
