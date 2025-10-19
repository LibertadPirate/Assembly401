using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200040C RID: 1036
public class GClass568 : GClass563
{
	// Token: 0x060021BD RID: 8637 RVA: 0x0018D431 File Offset: 0x0018B631
	public GClass568(BotOwner owner, int index) : base(owner, index)
	{
	}

	// Token: 0x060021BE RID: 8638 RVA: 0x0018D43B File Offset: 0x0018B63B
	public override bool SetTarget(GStruct25 trg, Vector3? lookSide)
	{
		return true;
	}

	// Token: 0x060021BF RID: 8639 RVA: 0x002FECF8 File Offset: 0x002FCEF8
	public override void Update()
	{
		if (this.PatrolPoint_0 == null)
		{
			this.PatrolPoint_0 = this.BossPatrolPoint();
		}
		this.BotOwner_0.Mover.SetTargetMoveSpeed(0.7f);
		Vector3? vector = null;
		switch (this.BotOwner_0.BotFollower.BossToFollow.PatrollingData.Status)
		{
		case PatrolStatus.go:
			base.HaveProblems = !base.method_0();
			if (this.PatrolPoint_0.HaveLookSide)
			{
				vector = new Vector3?(this.PatrolPoint_0.LookDir(0));
			}
			break;
		case PatrolStatus.pause:
			base.HaveProblems = !base.method_0();
			break;
		case PatrolStatus.stay:
			base.method_0();
			if (this.PatrolPoint_0.HaveLookSide)
			{
				vector = new Vector3?(this.PatrolPoint_0.LookDir(0));
			}
			base.HaveProblems = false;
			break;
		}
		if (this.Float_2 < Time.time)
		{
			if (vector != null)
			{
				this.Float_2 = Time.time + 1f;
				this.BotObserveDataClass.SetVectorToLook(vector.Value);
			}
			else
			{
				this.BotObserveDataClass.SetVector(false);
			}
		}
		this.BotObserveDataClass.Update();
	}

	// Token: 0x060021C0 RID: 8640 RVA: 0x002FEE30 File Offset: 0x002FD030
	[CanBeNull]
	public override PatrolPoint BossPatrolPoint()
	{
		if (this.BotOwner_0.BotFollower != null && this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			PatrolPointContainer curPatrolPoint = this.BotOwner_0.BotFollower.BossToFollow.PatrollingData.CurPatrolPoint;
			if (curPatrolPoint != null)
			{
				int index = Mathf.Clamp(curPatrolPoint.TargetPoint.SubPointsCount - this.Int_0, 1, 99);
				this.PatrolPoint_0 = curPatrolPoint.TargetPoint.GetSubPoint(index);
				return this.PatrolPoint_0;
			}
		}
		return this.BotOwner_0.PatrollingData.CurPatrolPoint.TargetPoint;
	}

	// Token: 0x040017F8 RID: 6136
	[NonSerialized]
	public float Float_2;
}
