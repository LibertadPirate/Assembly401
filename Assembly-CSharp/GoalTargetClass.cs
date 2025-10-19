using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000293 RID: 659
public class GoalTargetClass : GClass429
{
	// Token: 0x1400002C RID: 44
	// (add) Token: 0x060011C5 RID: 4549 RVA: 0x002AF858 File Offset: 0x002ADA58
	// (remove) Token: 0x060011C6 RID: 4550 RVA: 0x002AF890 File Offset: 0x002ADA90
	public event Action<PlaceForCheck, PlaceForCheck> OnGoalTargetChange
	{
		[CompilerGenerated]
		add
		{
			Action<PlaceForCheck, PlaceForCheck> action = this.action_0;
			Action<PlaceForCheck, PlaceForCheck> action2;
			do
			{
				action2 = action;
				Action<PlaceForCheck, PlaceForCheck> value2 = (Action<PlaceForCheck, PlaceForCheck>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<PlaceForCheck, PlaceForCheck>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<PlaceForCheck, PlaceForCheck> action = this.action_0;
			Action<PlaceForCheck, PlaceForCheck> action2;
			do
			{
				action2 = action;
				Action<PlaceForCheck, PlaceForCheck> value2 = (Action<PlaceForCheck, PlaceForCheck>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<PlaceForCheck, PlaceForCheck>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400002D RID: 45
	// (add) Token: 0x060011C7 RID: 4551 RVA: 0x002AF8C8 File Offset: 0x002ADAC8
	// (remove) Token: 0x060011C8 RID: 4552 RVA: 0x002AF900 File Offset: 0x002ADB00
	public event Action OnZeroGoalSetted
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000420 RID: 1056
	// (get) Token: 0x060011C9 RID: 4553 RVA: 0x00181839 File Offset: 0x0017FA39
	// (set) Token: 0x060011CA RID: 4554 RVA: 0x002AF938 File Offset: 0x002ADB38
	public PlaceForCheck GoalTarget
	{
		get
		{
			return this.PlaceForCheck_0;
		}
		set
		{
			if (this.PlaceForCheck_0 != null)
			{
				if (this.PlaceForCheck_0 != value)
				{
					this.PlaceForCheck_0.IsCome = false;
					if (value != null)
					{
						value.IsCome = false;
					}
				}
				this.PlaceForCheck_0.CheckingPlayer = null;
			}
			PlaceForCheck placeForCheck_ = this.PlaceForCheck_0;
			this.PlaceForCheck_0 = value;
			if (this.PlaceForCheck_0 != null)
			{
				this.PlaceForCheck_0.CheckingPlayer = this.BotOwner_0;
			}
			this.BotOwner_0.Memory.CheckIsInCover2();
			if (this.PlaceForCheck_0 != placeForCheck_)
			{
				Action<PlaceForCheck, PlaceForCheck> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(placeForCheck_, value);
			}
		}
	}

	// Token: 0x17000421 RID: 1057
	// (get) Token: 0x060011CB RID: 4555 RVA: 0x00181841 File Offset: 0x0017FA41
	public double CreatedTime
	{
		get
		{
			return (double)this.PlaceForCheck_0.CreatedTime;
		}
	}

	// Token: 0x17000422 RID: 1058
	// (get) Token: 0x060011CC RID: 4556 RVA: 0x0018184F File Offset: 0x0017FA4F
	public bool IsDanger
	{
		get
		{
			return this.PlaceForCheck_0.IsDanger;
		}
	}

	// Token: 0x17000423 RID: 1059
	// (get) Token: 0x060011CD RID: 4557 RVA: 0x0018185C File Offset: 0x0017FA5C
	public PlaceForCheckType Type
	{
		get
		{
			return this.PlaceForCheck_0.Type;
		}
	}

	// Token: 0x17000424 RID: 1060
	// (get) Token: 0x060011CE RID: 4558 RVA: 0x00181869 File Offset: 0x0017FA69
	public int EnvironmentId
	{
		get
		{
			if (this.PlaceForCheck_0 != null)
			{
				return this.PlaceForCheck_0.EnvironmentId;
			}
			return 0;
		}
	}

	// Token: 0x17000425 RID: 1061
	// (get) Token: 0x060011CF RID: 4559 RVA: 0x002AF9CC File Offset: 0x002ADBCC
	public Vector3? Position
	{
		get
		{
			if (this.PlaceForCheck_0 != null)
			{
				return new Vector3?(this.PlaceForCheck_0.Position);
			}
			return null;
		}
	}

	// Token: 0x060011D0 RID: 4560 RVA: 0x00181880 File Offset: 0x0017FA80
	public GoalTargetClass([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060011D1 RID: 4561 RVA: 0x00181889 File Offset: 0x0017FA89
	public bool HavePlaceTarget()
	{
		return this.PlaceForCheck_0 != null;
	}

	// Token: 0x060011D2 RID: 4562 RVA: 0x00181894 File Offset: 0x0017FA94
	public bool HaveZeroTarget()
	{
		return this.ZeroGoalTarget_0 != null;
	}

	// Token: 0x060011D3 RID: 4563 RVA: 0x0018189F File Offset: 0x0017FA9F
	public void SetZeroGoal()
	{
		if (this.ZeroGoalTarget_0 == null)
		{
			this.ZeroGoalTarget_0 = new ZeroGoalTarget();
			Action action = this.action_1;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x060011D4 RID: 4564 RVA: 0x002AF9FC File Offset: 0x002ADBFC
	public void SetTarget(PlaceForCheck place)
	{
		this.GoalTarget = place;
		for (int i = 0; i < this.BotOwner_0.BotsGroup.MembersCount; i++)
		{
			BotOwner botOwner = this.BotOwner_0.BotsGroup.Member(i);
			if (botOwner.Id != this.BotOwner_0.Id && !botOwner.Memory.GoalTarget.HavePlaceTarget())
			{
				botOwner.Memory.GoalTarget.SetZeroGoal();
			}
		}
	}

	// Token: 0x060011D5 RID: 4565 RVA: 0x001818C4 File Offset: 0x0017FAC4
	public void Clear()
	{
		this.method_0();
	}

	// Token: 0x060011D6 RID: 4566 RVA: 0x001818CC File Offset: 0x0017FACC
	public bool CanCheckBody()
	{
		if (this.HavePlaceTarget())
		{
			if (this.BotOwner_0.DeadBodyData.TargetDeadBody == null)
			{
				return false;
			}
			if (Time.time - this.PlaceForCheck_0.CreatedTime > 30f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x060011D7 RID: 4567 RVA: 0x00181905 File Offset: 0x0017FB05
	public void PointLookComplete(int lookingIndex)
	{
		this.PlaceForCheck_0.PointLookComplete(lookingIndex);
	}

	// Token: 0x060011D8 RID: 4568 RVA: 0x00181913 File Offset: 0x0017FB13
	public bool HaveMainTarget()
	{
		return this.HavePlaceTarget() || this.HaveZeroTarget();
	}

	// Token: 0x060011D9 RID: 4569 RVA: 0x00181925 File Offset: 0x0017FB25
	public void method_0()
	{
		this.GoalTarget = null;
		this.ZeroGoalTarget_0 = null;
	}

	// Token: 0x04000E14 RID: 3604
	[NonSerialized]
	public ZeroGoalTarget ZeroGoalTarget_0;

	// Token: 0x04000E15 RID: 3605
	[NonSerialized]
	public PlaceForCheck PlaceForCheck_0;

	// Token: 0x04000E16 RID: 3606
	[CompilerGenerated]
	private Action<PlaceForCheck, PlaceForCheck> action_0;

	// Token: 0x04000E17 RID: 3607
	[CompilerGenerated]
	private Action action_1;
}
