using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000409 RID: 1033
public class GClass565 : GClass563
{
	// Token: 0x060021AA RID: 8618 RVA: 0x0018D38C File Offset: 0x0018B58C
	public GClass565(BotOwner owner, int index) : base(owner, index)
	{
	}

	// Token: 0x060021AB RID: 8619 RVA: 0x0018D39D File Offset: 0x0018B59D
	public override bool SetTarget(GStruct25 trg, Vector3? lookSide)
	{
		this.Gstruct25_0 = trg;
		this.Nullable_0 = lookSide;
		return true;
	}

	// Token: 0x060021AC RID: 8620 RVA: 0x002FE144 File Offset: 0x002FC344
	public override void Update()
	{
		bool extraTarget;
		GStruct25 gstruct = base.method_1(out extraTarget);
		float num;
		bool flag;
		if ((flag = GClass510.IsCome(this.BotOwner_0, new Vector3?(gstruct.Position), extraTarget, out num)) != this.Bool_5 && this.BotOwner_0.Settings.FileSettings.Patrol.FOLLOWER_START_MOVE_DELAY > 0f)
		{
			this.Float_0 = Time.time + this.BotOwner_0.Settings.FileSettings.Patrol.FOLLOWER_START_MOVE_DELAY;
		}
		this.Bool_5 = flag;
		if (flag)
		{
			float pose = gstruct.HasValue ? (gstruct.SitAtEnd ? 0f : 1f) : 1f;
			this.BotOwner_0.SetPose(pose);
			this.method_2(gstruct, true);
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
				this.method_3(gstruct.Position, false);
			}
			else
			{
				PatrolPoint patrolPoint = this.BossPatrolPoint();
				if (patrolPoint != null)
				{
					this.method_3(patrolPoint.Position, false);
				}
			}
			this.BotObserveDataClass.Update();
		}
		if (this.Bool_1)
		{
			base.HaveProblems = false;
			return;
		}
		base.HaveProblems = false;
	}

	// Token: 0x060021AD RID: 8621 RVA: 0x002FE29C File Offset: 0x002FC49C
	public void method_2(GStruct25 patrolTarget, bool isClose)
	{
		if (this.Float_2 < Time.time)
		{
			if (this.PatrolPoint_0 == null)
			{
				this.PatrolPoint_0 = this.BossPatrolPoint();
			}
			float num = 1.5f;
			if (isClose)
			{
				if (patrolTarget.HasLookSides)
				{
					this.BotObserveDataClass.SetVectorToLook(patrolTarget.LookSides.Directions.RandomElement<Vector3>());
				}
				else if (this.PatrolPoint_0.HaveLookSide)
				{
					this.BotObserveDataClass.SetVectorToLook(this.PatrolPoint_0.LookDir(0));
				}
				else
				{
					Vector3 direction = GClass369.Test4Sides(this.BotOwner_0.Position - this.BotOwner_0.BotFollower.BossToFollow.Position, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
					this.BotObserveDataClass.SetVector(direction, 15f);
					num *= 2f;
				}
			}
			else
			{
				this.BotObserveDataClass.SetVector(this.BotOwner_0.Mover.NormDirCurPoint, 15f);
			}
			this.Float_2 = Time.time + num;
		}
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060021AE RID: 8622 RVA: 0x002FE3CC File Offset: 0x002FC5CC
	public void method_3(Vector3 v, bool withSprint)
	{
		if (this.BotOwner_0.Mover.HasPathAndNoComplete && this.BotOwner_0.Mover.TargetPoint != null && (this.BotOwner_0.Mover.TargetPoint.Value - v).sqrMagnitude < 1f)
		{
			return;
		}
		if (!this.Bool_0)
		{
			this.BotOwner_0.Mover.SetTargetMoveSpeed(this.BotOwner_0.BotFollower.BossToFollow.MoveSpeed);
		}
		if (this.Float_0 < Time.time)
		{
			this.Float_0 = Time.time + 1.5f;
			if (GClass855.IsOnNavMesh(v, 0.2f))
			{
				NavMeshPathStatus navMeshPathStatus = this.BotOwner_0.GoToPoint(v, true, -1f, false, true, true, false, false);
				this.Bool_4 = (navMeshPathStatus == NavMeshPathStatus.PathComplete);
				return;
			}
			NavMeshHit navMeshHit;
			if (NavMesh.SamplePosition(v, out navMeshHit, 2f, -1))
			{
				NavMeshPathStatus navMeshPathStatus2 = this.BotOwner_0.GoToPoint(navMeshHit.position, true, -1f, false, true, true, false, false);
				this.Bool_4 = (navMeshPathStatus2 == NavMeshPathStatus.PathComplete);
				return;
			}
			this.Bool_4 = false;
		}
	}

	// Token: 0x040017DB RID: 6107
	[NonSerialized]
	public float Float_2;

	// Token: 0x040017DC RID: 6108
	[NonSerialized]
	public float Float_3;

	// Token: 0x040017DD RID: 6109
	[NonSerialized]
	public bool Bool_4 = true;

	// Token: 0x040017DE RID: 6110
	[NonSerialized]
	public bool Bool_5;
}
