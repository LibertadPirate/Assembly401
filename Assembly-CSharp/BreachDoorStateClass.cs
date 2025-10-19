using System;
using EFT;
using EFT.Interactive;
using UnityEngine;

// Token: 0x0200113D RID: 4413
public class BreachDoorStateClass : MovementState
{
	// Token: 0x060089BB RID: 35259 RVA: 0x001D3DD4 File Offset: 0x001D1FD4
	public BreachDoorStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x060089BC RID: 35260 RVA: 0x00497570 File Offset: 0x00495770
	public override void Enter(bool isFromSameState)
	{
		this.Bool_0 = false;
		base.Enter(isFromSameState);
		this.Door_0 = (this.MovementContext.InteractionInfo.WorldInteractiveObject as Door);
		this.EdoorState_0 = ((this.Door_0.DoorState == EDoorState.Interacting) ? this.Door_0.FallbackState : this.Door_0.DoorState);
	}

	// Token: 0x060089BD RID: 35261 RVA: 0x004975D4 File Offset: 0x004957D4
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.IgnoreInteractionCollision(null, false);
		this.MovementContext.StopAnyInteractions();
		if (this.EdoorState_0 == EDoorState.Locked && this.Door_0.DoorState != EDoorState.Locked)
		{
			this.MovementContext.LockedDoorOpened(true);
		}
	}

	// Token: 0x060089BE RID: 35262 RVA: 0x00497624 File Offset: 0x00495824
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (this.NormalizedTime > 0.15f)
		{
			this.ProcessAnimatorMovement(deltaTime);
		}
		if (this.NormalizedTime < this.KickTime)
		{
			return;
		}
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		if (this.MovementContext.NextBreachResult)
		{
			this.MovementContext.ExecuteInteraction(this.Door_0, this.MovementContext.InteractionInfo.Result);
		}
		else
		{
			this.Door_0.FailBreach(this.MovementContext.TransformPosition);
		}
		this.MovementContext.OnBreach();
	}

	// Token: 0x060089BF RID: 35263 RVA: 0x004976B8 File Offset: 0x004958B8
	public override void ExecuteDoorInteraction(WorldInteractiveObject interactive, InteractionResult interactionResult, Action callback, Player user)
	{
		Door door = interactive as Door;
		if (door != null)
		{
			if (interactionResult.InteractionType == EInteractionType.Breach)
			{
				door.KickOpen(this.MovementContext.TransformPosition, false);
				return;
			}
			door.LockForInteraction();
			door.SetUser(user);
			door.Interact(interactionResult);
		}
	}

	// Token: 0x04007291 RID: 29329
	[Range(0f, 1f)]
	public float KickTime = 0.45f;

	// Token: 0x04007292 RID: 29330
	[NonSerialized]
	public Door Door_0;

	// Token: 0x04007293 RID: 29331
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04007294 RID: 29332
	[NonSerialized]
	public EDoorState EdoorState_0;
}
