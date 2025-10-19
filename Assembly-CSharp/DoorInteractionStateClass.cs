using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x0200113F RID: 4415
public class DoorInteractionStateClass : MovementState
{
	// Token: 0x060089C1 RID: 35265 RVA: 0x001D3DF1 File Offset: 0x001D1FF1
	public DoorInteractionStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x060089C2 RID: 35266 RVA: 0x00497708 File Offset: 0x00495908
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.StateLocksInventory = true;
		this.Bool_0 = false;
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.FovCompensationOn(false);
		this.MovementContext.IK.Value = 0f;
		this.Float_0 = Time.realtimeSinceStartup;
		this.Door = this.MovementContext.InteractionInfo.WorldInteractiveObject;
		WorldInteractiveObject.GStruct436 interactionParameters = this.MovementContext.InteractionParameters;
		this.GripPose_0 = interactionParameters.Grip;
		this.Int_0 = interactionParameters.AnimationId;
		this.Bool_1 = (interactionParameters.Snap || this.GripPose_0 != null);
		if (this.GripPose_0 != null)
		{
			this.SmartGrip_0 = this.GripPose_0.GetComponent<SmartGrip>();
		}
		this.EdoorState_0 = ((this.Door.DoorState == EDoorState.Interacting) ? this.Door.FallbackState : this.Door.DoorState);
		this.StartStates();
	}

	// Token: 0x060089C3 RID: 35267 RVA: 0x00497814 File Offset: 0x00495A14
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.StateLocksInventory = false;
		this.MovementContext.IgnoreInteractionCollision(null, false);
		this.MovementContext.FovCompensationOn(true);
		if (this.EdoorState_0 == EDoorState.Locked && this.Door != null && this.Door.DoorState != EDoorState.Locked)
		{
			this.MovementContext.LockedDoorOpened(false);
		}
		this.Door = null;
		this.GripPose_0 = null;
		this.SmartGrip_0 = null;
		this.MovementContext.SetIKInteraction(null);
		this.MovementContext.ResetInventory();
	}

	// Token: 0x060089C4 RID: 35268 RVA: 0x001D3DFA File Offset: 0x001D1FFA
	public void StartInteractionAnimation()
	{
		this.MovementContext.CancelInventoryAnimation();
		this.MovementContext.SetInteractInHands((EInteraction)this.Int_0);
		this.MovementContext.SetIKInteraction(this.GripPose_0);
	}

	// Token: 0x060089C5 RID: 35269 RVA: 0x001D3E2A File Offset: 0x001D202A
	public virtual void ExecuteInteraction()
	{
		this.MovementContext.ExecuteInteraction(this.Door, this.MovementContext.InteractionInfo.Result);
	}

	// Token: 0x060089C6 RID: 35270 RVA: 0x001D3E4D File Offset: 0x001D204D
	public override void ExecuteDoorInteraction(WorldInteractiveObject door, InteractionResult interactionResult, Action callback, Player user)
	{
		door.SetUser(user);
		door.Interact(interactionResult);
	}

	// Token: 0x060089C7 RID: 35271 RVA: 0x004978AC File Offset: 0x00495AAC
	public void StopInteractionAnimation()
	{
		this.MovementContext.SetIKInteraction(null);
		if (this.SmartGrip_0 != null)
		{
			this.SmartGrip_0.Reset();
		}
		if (this.Bool_0)
		{
			this.MovementContext.RemoveKeyFromHand();
		}
		this.MovementContext.SetInteractInHands(EInteraction.None);
		this.MovementContext.StopAnyInteractions();
	}

	// Token: 0x060089C8 RID: 35272 RVA: 0x00497908 File Offset: 0x00495B08
	public void BaseUpdate()
	{
		this.MovementContext.IK.Value = this.MovementContext.GetHandProgress();
		if (!this.Bool_0 && this.MovementContext.InteractionInfo.Result != null && this.MovementContext.InteractionInfo.Result.InteractionType == EInteractionType.Unlock && Time.realtimeSinceStartup - this.Float_0 > 1f)
		{
			KeyComponent key = ((KeyInteractionResultClass)this.MovementContext.InteractionInfo.Result).Key;
			this.MovementContext.SpawnKeyInHands(key.Item, "Base HumanLDigit21");
			this.Bool_0 = true;
		}
	}

	// Token: 0x060089C9 RID: 35273 RVA: 0x004979B0 File Offset: 0x00495BB0
	public void StartStates()
	{
		DoorInteractionStateClass.Class1395 @class = new DoorInteractionStateClass.Class1395();
		@class.DoorInteractionStateClass = this;
		GClass2106 gclass = new GClass2106(this);
		@class.endState = new GClass2107(this);
		gclass.Transition = new Func<GClass2105>(@class.method_0);
		@class.endState.Transition = new Func<GClass2105>(@class.method_1);
		this.Gclass2105_0 = gclass;
		this.Gclass2105_0.OnEnter();
	}

	// Token: 0x060089CA RID: 35274 RVA: 0x00497A18 File Offset: 0x00495C18
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		if (this.Gclass2105_0 == null)
		{
			Debug.LogError("That was rather unexpected. Commence DoorInteractState's termination.");
			this.StopInteractionAnimation();
			return;
		}
		this.BaseUpdate();
		GClass2105 getNextState = this.Gclass2105_0.GetNextState;
		if (getNextState != null)
		{
			this.Gclass2105_0.OnExit();
			getNextState.OnEnter();
			this.Gclass2105_0 = getNextState;
		}
	}

	// Token: 0x04007295 RID: 29333
	[NonSerialized]
	public float Float_0;

	// Token: 0x04007296 RID: 29334
	public WorldInteractiveObject Door;

	// Token: 0x04007297 RID: 29335
	[NonSerialized]
	public GripPose GripPose_0;

	// Token: 0x04007298 RID: 29336
	[NonSerialized]
	public EDoorState EdoorState_0;

	// Token: 0x04007299 RID: 29337
	[NonSerialized]
	public SmartGrip SmartGrip_0;

	// Token: 0x0400729A RID: 29338
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400729B RID: 29339
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400729C RID: 29340
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400729D RID: 29341
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400729E RID: 29342
	[NonSerialized]
	public const float Float_2 = 1f;

	// Token: 0x0400729F RID: 29343
	[NonSerialized]
	public GClass2105 Gclass2105_0;

	// Token: 0x02002A19 RID: 10777
	[CompilerGenerated]
	public class Class1395
	{
		// Token: 0x06012899 RID: 75929 RVA: 0x0068A06C File Offset: 0x0068826C
		public GClass2105 method_0()
		{
			if (this.DoorInteractionStateClass.MovementContext.GetHandProgress() <= 0.99f && Time.realtimeSinceStartup - this.DoorInteractionStateClass.Float_0 <= 1.6f && (!this.DoorInteractionStateClass.MovementContext.UsedSimplifiedSkeleton || this.DoorInteractionStateClass.NormalizedTime <= 0.35f))
			{
				return null;
			}
			return this.endState;
		}

		// Token: 0x0601289A RID: 75930 RVA: 0x0068A0D4 File Offset: 0x006882D4
		public GClass2105 method_1()
		{
			if (this.DoorInteractionStateClass.MovementContext.GetHandProgress() >= 0f && Time.realtimeSinceStartup - this.DoorInteractionStateClass.Float_0 <= 3f && this.DoorInteractionStateClass.Bool_1 && (!this.DoorInteractionStateClass.MovementContext.UsedSimplifiedSkeleton || this.DoorInteractionStateClass.NormalizedTime <= 0.7f))
			{
				return null;
			}
			return new GClass2105(this.DoorInteractionStateClass);
		}

		// Token: 0x0400EF9D RID: 61341
		public DoorInteractionStateClass DoorInteractionStateClass;

		// Token: 0x0400EF9E RID: 61342
		public GClass2107 endState;
	}
}
