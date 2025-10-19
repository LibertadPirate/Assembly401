using System;
using System.Runtime.CompilerServices;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x0200040F RID: 1039
public abstract class GClass563
{
	// Token: 0x1700058E RID: 1422
	// (get) Token: 0x060021CC RID: 8652 RVA: 0x0018D517 File Offset: 0x0018B717
	// (set) Token: 0x060021CD RID: 8653 RVA: 0x0018D51F File Offset: 0x0018B71F
	public bool HaveProblems { get; set; }

	// Token: 0x060021CE RID: 8654 RVA: 0x0018D528 File Offset: 0x0018B728
	public GClass563(BotOwner owner, int index)
	{
		this.BotOwner_0 = owner;
		this.Int_0 = index;
		this.BotObserveDataClass = this.BotOwner_0.Memory.botObserveData;
	}

	// Token: 0x060021CF RID: 8655 RVA: 0x0018D554 File Offset: 0x0018B754
	public virtual void Activate()
	{
	}

	// Token: 0x060021D0 RID: 8656
	public abstract bool SetTarget(GStruct25 trg, Vector3? lookSide);

	// Token: 0x060021D1 RID: 8657
	public abstract void Update();

	// Token: 0x060021D2 RID: 8658 RVA: 0x0018D556 File Offset: 0x0018B756
	public void SetIndex(int index)
	{
		this.Int_0 = index;
	}

	// Token: 0x060021D3 RID: 8659 RVA: 0x0018D55F File Offset: 0x0018B75F
	public void SomeBodyhaveProblems(bool someBodyhaveProblems)
	{
		this.Bool_2 = someBodyhaveProblems;
	}

	// Token: 0x060021D4 RID: 8660 RVA: 0x0018D568 File Offset: 0x0018B768
	public void SetFolloweType(bool front)
	{
		this.Bool_0 = front;
	}

	// Token: 0x060021D5 RID: 8661 RVA: 0x0018D571 File Offset: 0x0018B771
	public void SetClseToTarget(bool closeToPoint)
	{
		this.Bool_1 = closeToPoint;
	}

	// Token: 0x060021D6 RID: 8662 RVA: 0x0018D57A File Offset: 0x0018B77A
	public virtual void OnDrawSelectedGizmos()
	{
	}

	// Token: 0x060021D7 RID: 8663 RVA: 0x002FF198 File Offset: 0x002FD398
	public bool method_0()
	{
		PatrolPoint patrolPoint = this.BossPatrolPoint();
		if (patrolPoint != null)
		{
			if ((patrolPoint.Position - this.BotOwner_0.Position).sqrMagnitude < 1f)
			{
				this.BotOwner_0.StopMove();
				return true;
			}
			if (this.Float_1 < Time.time)
			{
				this.Float_1 = Time.time + 1f;
				this.BotOwner_0.GoToPoint(patrolPoint.Position, true, -1f, false, true, true, false, false);
			}
		}
		return false;
	}

	// Token: 0x060021D8 RID: 8664 RVA: 0x002FF224 File Offset: 0x002FD424
	public GStruct25 method_1(out bool extraTarget)
	{
		extraTarget = false;
		if (!this.Bool_1 && this.Gstruct25_0.HasValue)
		{
			if (GClass855.IsOnNavMesh(this.Gstruct25_0.Position, 0.2f))
			{
				return new GStruct25(this.Gstruct25_0.Position);
			}
			extraTarget = true;
			return new GStruct25(this.BotOwner_0.BotFollower.BossToFollow.Position);
		}
		else
		{
			PatrolPoint patrolPoint = this.BossPatrolPoint();
			if (patrolPoint != null)
			{
				return new GStruct25(patrolPoint.Position, patrolPoint.ShallSit, patrolPoint.PointWithLookSides);
			}
			return new GStruct25(this.BotOwner_0.PatrollingData.CurTargetPoint);
		}
	}

	// Token: 0x060021D9 RID: 8665 RVA: 0x002FF2CC File Offset: 0x002FD4CC
	[CanBeNull]
	public virtual PatrolPoint BossPatrolPoint()
	{
		if (this.BotOwner_0.BotFollower != null && this.BotOwner_0.BotFollower.BossToFollow != null)
		{
			PatrollingData patrollingData = this.BotOwner_0.BotFollower.BossToFollow.PatrollingData;
			PatrolPointContainer patrolPointContainer = (patrollingData != null) ? patrollingData.CurPatrolPoint : null;
			if (patrolPointContainer != null)
			{
				this.PatrolPoint_0 = patrolPointContainer.TargetPoint.GetSubPoint(this.Int_0);
				return this.PatrolPoint_0;
			}
		}
		PatrolPointContainer curPatrolPoint = this.BotOwner_0.PatrollingData.CurPatrolPoint;
		if (curPatrolPoint == null)
		{
			return null;
		}
		return curPatrolPoint.TargetPoint;
	}

	// Token: 0x060021DA RID: 8666 RVA: 0x0018D57C File Offset: 0x0018B77C
	public virtual void Dispose()
	{
	}

	// Token: 0x04001805 RID: 6149
	[NonSerialized]
	public int Int_0;

	// Token: 0x04001806 RID: 6150
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04001807 RID: 6151
	[NonSerialized]
	public float Float_0;

	// Token: 0x04001808 RID: 6152
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04001809 RID: 6153
	[NonSerialized]
	public BotObserveDataClass BotObserveDataClass;

	// Token: 0x0400180A RID: 6154
	[NonSerialized]
	public BotOwner BotOwner_0;

	// Token: 0x0400180B RID: 6155
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x0400180C RID: 6156
	[NonSerialized]
	public GStruct25 Gstruct25_0;

	// Token: 0x0400180D RID: 6157
	[NonSerialized]
	public Vector3? Nullable_0;

	// Token: 0x0400180E RID: 6158
	[NonSerialized]
	public PatrolPoint PatrolPoint_0;

	// Token: 0x0400180F RID: 6159
	[NonSerialized]
	public float Float_1;

	// Token: 0x04001810 RID: 6160
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;
}
