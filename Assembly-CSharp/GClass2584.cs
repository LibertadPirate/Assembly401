using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x02001526 RID: 5414
public class GClass2584 : GClass2582
{
	// Token: 0x0600AC36 RID: 44086 RVA: 0x00502588 File Offset: 0x00500788
	public GClass2584(GClass2981 context)
	{
		this.Gclass2981_0 = context;
		GClass2981 gclass2981_ = this.Gclass2981_0;
		gclass2981_.OnEnterMountedState = (Action<float>)Delegate.Combine(gclass2981_.OnEnterMountedState, new Action<float>(this.EnterMountedStateHandler));
		GClass2981 gclass2981_2 = this.Gclass2981_0;
		gclass2981_2.OnExitMountedState = (Action<float>)Delegate.Combine(gclass2981_2.OnExitMountedState, new Action<float>(this.ExitMountedStateHandler));
		this.Gclass2981_0.OnStateChanged += this.StateChangedHandler;
	}

	// Token: 0x1400029B RID: 667
	// (add) Token: 0x0600AC37 RID: 44087 RVA: 0x0050260C File Offset: 0x0050080C
	// (remove) Token: 0x0600AC38 RID: 44088 RVA: 0x00502644 File Offset: 0x00500844
	public override event Action<EPlayerState, EPlayerState> StateChanged
	{
		[CompilerGenerated]
		add
		{
			Action<EPlayerState, EPlayerState> action = this.action_0;
			Action<EPlayerState, EPlayerState> action2;
			do
			{
				action2 = action;
				Action<EPlayerState, EPlayerState> value2 = (Action<EPlayerState, EPlayerState>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EPlayerState, EPlayerState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EPlayerState, EPlayerState> action = this.action_0;
			Action<EPlayerState, EPlayerState> action2;
			do
			{
				action2 = action;
				Action<EPlayerState, EPlayerState> value2 = (Action<EPlayerState, EPlayerState>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EPlayerState, EPlayerState>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400029C RID: 668
	// (add) Token: 0x0600AC39 RID: 44089 RVA: 0x0050267C File Offset: 0x0050087C
	// (remove) Token: 0x0600AC3A RID: 44090 RVA: 0x005026B4 File Offset: 0x005008B4
	public override event Action<float> EnterMountedState
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_1;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_1;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400029D RID: 669
	// (add) Token: 0x0600AC3B RID: 44091 RVA: 0x005026EC File Offset: 0x005008EC
	// (remove) Token: 0x0600AC3C RID: 44092 RVA: 0x00502724 File Offset: 0x00500924
	public override event Action<float> ExitMountedState
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_2;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_2;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001A2C RID: 6700
	// (get) Token: 0x0600AC3D RID: 44093 RVA: 0x001EA783 File Offset: 0x001E8983
	public override EMountSideDirection MountSideDirection
	{
		get
		{
			return this.Gclass2981_0.MountingDirection;
		}
	}

	// Token: 0x17001A2D RID: 6701
	// (get) Token: 0x0600AC3E RID: 44094 RVA: 0x001EA790 File Offset: 0x001E8990
	public override Vector3 MountingPoint
	{
		get
		{
			return this.Gclass2981_0.MountingPoint;
		}
	}

	// Token: 0x0600AC3F RID: 44095 RVA: 0x001EA79D File Offset: 0x001E899D
	public override void StateChangedHandler(EPlayerState previousState, EPlayerState nextState)
	{
		Action<EPlayerState, EPlayerState> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(previousState, nextState);
	}

	// Token: 0x0600AC40 RID: 44096 RVA: 0x001EA7B1 File Offset: 0x001E89B1
	public override void EnterMountedStateHandler(float timeToMount)
	{
		Action<float> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(timeToMount);
	}

	// Token: 0x0600AC41 RID: 44097 RVA: 0x001EA7C4 File Offset: 0x001E89C4
	public override void ExitMountedStateHandler(float timeToUnmount)
	{
		Action<float> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(timeToUnmount);
	}

	// Token: 0x0600AC42 RID: 44098 RVA: 0x0050275C File Offset: 0x0050095C
	public override void Dispose()
	{
		if (this.Gclass2981_0 != null)
		{
			GClass2981 gclass2981_ = this.Gclass2981_0;
			gclass2981_.OnEnterMountedState = (Action<float>)Delegate.Remove(gclass2981_.OnEnterMountedState, new Action<float>(this.EnterMountedStateHandler));
			GClass2981 gclass2981_2 = this.Gclass2981_0;
			gclass2981_2.OnExitMountedState = (Action<float>)Delegate.Remove(gclass2981_2.OnExitMountedState, new Action<float>(this.ExitMountedStateHandler));
			this.Gclass2981_0.OnStateChanged -= this.StateChangedHandler;
		}
	}

	// Token: 0x04008A78 RID: 35448
	[NonSerialized]
	public GClass2981 Gclass2981_0;

	// Token: 0x04008A79 RID: 35449
	[CompilerGenerated]
	private Action<EPlayerState, EPlayerState> action_0;

	// Token: 0x04008A7A RID: 35450
	[CompilerGenerated]
	private Action<float> action_1;

	// Token: 0x04008A7B RID: 35451
	[CompilerGenerated]
	private Action<float> action_2;
}
