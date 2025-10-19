using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.WeaponMounting;
using UnityEngine;

// Token: 0x02001525 RID: 5413
public class GClass2583 : GClass2582
{
	// Token: 0x0600AC29 RID: 44073 RVA: 0x00502318 File Offset: 0x00500518
	public GClass2583(MovementContext context)
	{
		this.MovementContext_0 = context;
		PlayerMountingPointData playerMountingPointData = this.MovementContext_0.PlayerMountingPointData;
		playerMountingPointData.OnEnterMountedState = (Action<float>)Delegate.Combine(playerMountingPointData.OnEnterMountedState, new Action<float>(this.EnterMountedStateHandler));
		PlayerMountingPointData playerMountingPointData2 = this.MovementContext_0.PlayerMountingPointData;
		playerMountingPointData2.OnExitMountedState = (Action<float>)Delegate.Combine(playerMountingPointData2.OnExitMountedState, new Action<float>(this.ExitMountedStateHandler));
		this.MovementContext_0.OnStateChanged += this.StateChangedHandler;
	}

	// Token: 0x14000298 RID: 664
	// (add) Token: 0x0600AC2A RID: 44074 RVA: 0x005023A4 File Offset: 0x005005A4
	// (remove) Token: 0x0600AC2B RID: 44075 RVA: 0x005023DC File Offset: 0x005005DC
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

	// Token: 0x14000299 RID: 665
	// (add) Token: 0x0600AC2C RID: 44076 RVA: 0x00502414 File Offset: 0x00500614
	// (remove) Token: 0x0600AC2D RID: 44077 RVA: 0x0050244C File Offset: 0x0050064C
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

	// Token: 0x1400029A RID: 666
	// (add) Token: 0x0600AC2E RID: 44078 RVA: 0x00502484 File Offset: 0x00500684
	// (remove) Token: 0x0600AC2F RID: 44079 RVA: 0x005024BC File Offset: 0x005006BC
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

	// Token: 0x17001A2A RID: 6698
	// (get) Token: 0x0600AC30 RID: 44080 RVA: 0x001EA6F9 File Offset: 0x001E88F9
	public override EMountSideDirection MountSideDirection
	{
		get
		{
			if (!this.MovementContext_0.IsInMountedState)
			{
				return EMountSideDirection.Forward;
			}
			return this.MovementContext_0.PlayerMountingPointData.MountPointData.MountSideDirection;
		}
	}

	// Token: 0x17001A2B RID: 6699
	// (get) Token: 0x0600AC31 RID: 44081 RVA: 0x001EA71F File Offset: 0x001E891F
	public override Vector3 MountingPoint
	{
		get
		{
			if (!this.MovementContext_0.IsInMountedState)
			{
				return Vector3.zero;
			}
			return this.MovementContext_0.PlayerMountingPointData.MountPointData.MountPoint;
		}
	}

	// Token: 0x0600AC32 RID: 44082 RVA: 0x001EA749 File Offset: 0x001E8949
	public override void StateChangedHandler(EPlayerState previousState, EPlayerState nextState)
	{
		Action<EPlayerState, EPlayerState> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(previousState, nextState);
	}

	// Token: 0x0600AC33 RID: 44083 RVA: 0x001EA75D File Offset: 0x001E895D
	public override void EnterMountedStateHandler(float timeToMount)
	{
		Action<float> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(timeToMount);
	}

	// Token: 0x0600AC34 RID: 44084 RVA: 0x001EA770 File Offset: 0x001E8970
	public override void ExitMountedStateHandler(float timeToUnmount)
	{
		Action<float> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(timeToUnmount);
	}

	// Token: 0x0600AC35 RID: 44085 RVA: 0x005024F4 File Offset: 0x005006F4
	public override void Dispose()
	{
		if (this.MovementContext_0 != null)
		{
			this.MovementContext_0.OnStateChanged -= this.StateChangedHandler;
			if (this.MovementContext_0.PlayerMountingPointData != null)
			{
				PlayerMountingPointData playerMountingPointData = this.MovementContext_0.PlayerMountingPointData;
				playerMountingPointData.OnEnterMountedState = (Action<float>)Delegate.Remove(playerMountingPointData.OnEnterMountedState, new Action<float>(this.EnterMountedStateHandler));
				PlayerMountingPointData playerMountingPointData2 = this.MovementContext_0.PlayerMountingPointData;
				playerMountingPointData2.OnExitMountedState = (Action<float>)Delegate.Remove(playerMountingPointData2.OnExitMountedState, new Action<float>(this.ExitMountedStateHandler));
			}
		}
	}

	// Token: 0x04008A74 RID: 35444
	[NonSerialized]
	public MovementContext MovementContext_0;

	// Token: 0x04008A75 RID: 35445
	[CompilerGenerated]
	private Action<EPlayerState, EPlayerState> action_0;

	// Token: 0x04008A76 RID: 35446
	[CompilerGenerated]
	private Action<float> action_1;

	// Token: 0x04008A77 RID: 35447
	[CompilerGenerated]
	private Action<float> action_2;
}
