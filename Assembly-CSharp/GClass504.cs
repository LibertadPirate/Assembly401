using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using JetBrains.Annotations;

// Token: 0x020003FB RID: 1019
public class GClass504 : GClass429
{
	// Token: 0x14000040 RID: 64
	// (add) Token: 0x06002140 RID: 8512 RVA: 0x002FBD90 File Offset: 0x002F9F90
	// (remove) Token: 0x06002141 RID: 8513 RVA: 0x002FBDC8 File Offset: 0x002F9FC8
	public event Action<PatrolPointContainer> OnTargetPatrolPointSetted
	{
		[CompilerGenerated]
		add
		{
			Action<PatrolPointContainer> action = this.action_2;
			Action<PatrolPointContainer> action2;
			do
			{
				action2 = action;
				Action<PatrolPointContainer> value2 = (Action<PatrolPointContainer>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PatrolPointContainer>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PatrolPointContainer> action = this.action_2;
			Action<PatrolPointContainer> action2;
			do
			{
				action2 = action;
				Action<PatrolPointContainer> value2 = (Action<PatrolPointContainer>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PatrolPointContainer>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000585 RID: 1413
	// (get) Token: 0x06002142 RID: 8514 RVA: 0x0018CFF1 File Offset: 0x0018B1F1
	// (set) Token: 0x06002143 RID: 8515 RVA: 0x0018CFF9 File Offset: 0x0018B1F9
	public PatrolPointContainer PatrolPoint { get; set; }

	// Token: 0x06002144 RID: 8516 RVA: 0x0018D002 File Offset: 0x0018B202
	public GClass504([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x06002145 RID: 8517 RVA: 0x0018D00B File Offset: 0x0018B20B
	public void SetPointSetter(Action<PatrolPointContainer, int> pointSetted)
	{
		this.Action_1 = pointSetted;
	}

	// Token: 0x06002146 RID: 8518 RVA: 0x0018D014 File Offset: 0x0018B214
	public void SetWayChanged(Action wayChanged)
	{
		this.Action_0 = wayChanged;
	}

	// Token: 0x06002147 RID: 8519 RVA: 0x0018D01D File Offset: 0x0018B21D
	public PatrolPointContainer GetPreferableNext()
	{
		if (this._reservedPatrolPoint != null && this._reservedPatrolPoint.TargetPoint.IsFreeFor(this.BotOwner_0))
		{
			PatrolPointContainer reservedPatrolPoint = this._reservedPatrolPoint;
			this._reservedPatrolPoint = null;
			return reservedPatrolPoint;
		}
		return null;
	}

	// Token: 0x06002148 RID: 8520 RVA: 0x002FBE00 File Offset: 0x002FA000
	public void SetWay(PatrolWay way, GDelegate5 findPointAction, Action<BotOwner, PatrolWay> findPointForFollower = null)
	{
		if (way == null)
		{
			return;
		}
		if (this.Way != null)
		{
			this.Way.RemoveMe(this.BotOwner_0);
		}
		this.Way = way;
		this.Way.AddUser(this.BotOwner_0);
		this.SetTarget(findPointAction(true, true, -1, false, null), -1);
		this.Action_0();
	}

	// Token: 0x06002149 RID: 8521 RVA: 0x002FBE6C File Offset: 0x002FA06C
	public void SetTarget(PatrolPointContainer point, int index = -1)
	{
		if (this.PatrolPoint != null && point != null && this.PatrolPoint.TargetPoint != point.TargetPoint)
		{
			this.method_1(null);
		}
		if (point != null)
		{
			this.method_0(point, index);
			this.Action_1(this.PatrolPoint, index);
		}
	}

	// Token: 0x0600214A RID: 8522 RVA: 0x002FBEC0 File Offset: 0x002FA0C0
	public void SetReservedPatrolPoint(PatrolPointContainer p, int index = -1)
	{
		if (index >= 0)
		{
			PatrolPoint subPoint = p.TargetPoint.GetSubPoint(index);
			this._reservedPatrolPoint = new PatrolPointContainer(subPoint);
			return;
		}
		this._reservedPatrolPoint = p;
	}

	// Token: 0x0600214B RID: 8523 RVA: 0x002FBEF4 File Offset: 0x002FA0F4
	public void method_0(PatrolPointContainer p, int index = -1)
	{
		this.PatrolPoint = p;
		if (this.PatrolPoint == null)
		{
			return;
		}
		if (index >= 0)
		{
			this.PatrolPoint = new PatrolPointContainer(p.TargetPoint.GetSubPoint(index));
			this.method_1(this.PatrolPoint.TargetPoint);
			return;
		}
		this.method_1(this.PatrolPoint.TargetPoint);
	}

	// Token: 0x0600214C RID: 8524 RVA: 0x002FBF50 File Offset: 0x002FA150
	public void method_1(PatrolPoint point)
	{
		if (this.PatrolPoint_0 != null)
		{
			this.PatrolPoint_0.SetOwner(null);
		}
		if (point != null)
		{
			point.SetOwner(this.BotOwner_0);
		}
		this.PatrolPoint_0 = point;
		Action<PatrolPointContainer> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(this.PatrolPoint);
	}

	// Token: 0x0600214D RID: 8525 RVA: 0x002FBFAC File Offset: 0x002FA1AC
	public void method_2()
	{
		int ownerId = this.PatrolPoint.TargetPoint.GetOwnerId();
		if (ownerId > 0)
		{
			int id = this.BotOwner_0.Id;
		}
	}

	// Token: 0x0600214E RID: 8526 RVA: 0x0018D04E File Offset: 0x0018B24E
	public void Dispose()
	{
		this.method_1(null);
	}

	// Token: 0x040017B2 RID: 6066
	public PatrolWay Way;

	// Token: 0x040017B3 RID: 6067
	public PatrolPointContainer _reservedPatrolPoint;

	// Token: 0x040017B4 RID: 6068
	[NonSerialized]
	public Action Action_0;

	// Token: 0x040017B5 RID: 6069
	[NonSerialized]
	public Action<PatrolPointContainer, int> Action_1;

	// Token: 0x040017B6 RID: 6070
	[NonSerialized]
	public PatrolPoint PatrolPoint_0;

	// Token: 0x040017B7 RID: 6071
	[CompilerGenerated]
	private Action<PatrolPointContainer> action_2;

	// Token: 0x040017B8 RID: 6072
	[CompilerGenerated]
	[NonSerialized]
	public PatrolPointContainer PatrolPointContainer_0;
}
