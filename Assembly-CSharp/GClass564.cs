using System;
using EFT;
using UnityEngine;
using UnityEngine.AI;

// Token: 0x02000408 RID: 1032
public class GClass564 : GClass563
{
	// Token: 0x060021A3 RID: 8611 RVA: 0x0018D332 File Offset: 0x0018B532
	public GClass564(BotOwner owner, int index) : base(owner, index)
	{
	}

	// Token: 0x060021A4 RID: 8612 RVA: 0x0018D33C File Offset: 0x0018B53C
	public override void Activate()
	{
		this.BotOwner_0.BotFollower.BossToFollow.PatrollingData.OnStatusChanged += this.method_2;
	}

	// Token: 0x060021A5 RID: 8613 RVA: 0x002FDE7C File Offset: 0x002FC07C
	public override bool SetTarget(GStruct25 trg, Vector3? lookSide)
	{
		NavMeshPath navMeshPath = new NavMeshPath();
		if (NavMesh.CalculatePath(this.BotOwner_0.Position, trg.Position, -1, navMeshPath) && navMeshPath.status == NavMeshPathStatus.PathComplete && (navMeshPath.corners[navMeshPath.corners.Length - 1] - trg.Position).sqrMagnitude < this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST * this.BotOwner_0.Settings.FileSettings.Move.REACH_DIST)
		{
			this.Gstruct25_0 = trg;
			return true;
		}
		return false;
	}

	// Token: 0x060021A6 RID: 8614 RVA: 0x002FDF1C File Offset: 0x002FC11C
	public override void Update()
	{
		GStruct25 gstruct;
		if (base.HaveProblems)
		{
			gstruct = this.Gstruct25_0;
		}
		else if (this.BotOwner_0.BotFollower.BossToFollow.PatrollingData.Status != PatrolStatus.pause)
		{
			gstruct = new GStruct25(this.BossPatrolPoint().Position);
		}
		else
		{
			gstruct = default(GStruct25);
		}
		if (gstruct.HasValue)
		{
			float num;
			if (GClass510.IsCome(this.BotOwner_0, new Vector3?(gstruct.Position), false, out num))
			{
				if (this.Float_2 < Time.time)
				{
					float num2 = 1.5f;
					if (this.Bool_1)
					{
						Vector3 direction = GClass369.Test4Sides(this.BotOwner_0.Position - this.BotOwner_0.BotFollower.BossToFollow.Position, this.BotOwner_0.GetPlayer.PlayerBones.Head.position);
						this.BotObserveDataClass.SetVector(direction, 15f);
						num2 *= 2f;
					}
					else
					{
						this.BotObserveDataClass.SetVector(this.BotOwner_0.Mover.NormDirCurPoint, 15f);
					}
					this.Float_2 = Time.time + num2;
				}
				if (base.HaveProblems)
				{
					base.HaveProblems = false;
				}
				this.BotOwner_0.StopMove();
			}
			else if (base.HaveProblems || !this.Bool_2)
			{
				this.BotObserveDataClass.SetVector(this.BotOwner_0.Mover.NormDirCurPoint, 15f);
				if (this.Float_0 < Time.time)
				{
					this.Float_0 = Time.time + 1.5f;
					this.method_3(gstruct.Position);
				}
			}
		}
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060021A7 RID: 8615 RVA: 0x002FE0CC File Offset: 0x002FC2CC
	public void method_2(PatrolStatus obj)
	{
		if (obj == PatrolStatus.go)
		{
			if (this.Bool_0)
			{
				PatrolPoint patrolPoint = this.BossPatrolPoint();
				this.method_3(patrolPoint.Position);
				this.Float_0 = Time.time + 1.5f;
				return;
			}
			this.Float_0 = Time.time + 0.5f;
		}
	}

	// Token: 0x060021A8 RID: 8616 RVA: 0x002FE11C File Offset: 0x002FC31C
	public void method_3(Vector3 v)
	{
		this.BotOwner_0.GoToPoint(v, true, -1f, false, true, true, false, false);
	}

	// Token: 0x060021A9 RID: 8617 RVA: 0x0018D364 File Offset: 0x0018B564
	public override void Dispose()
	{
		this.BotOwner_0.BotFollower.BossToFollow.PatrollingData.OnStatusChanged -= this.method_2;
	}

	// Token: 0x040017DA RID: 6106
	[NonSerialized]
	public float Float_2;
}
