using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x020017B0 RID: 6064
public class GClass2980
{
	// Token: 0x17001E6B RID: 7787
	// (get) Token: 0x0600BF96 RID: 49046 RVA: 0x001F7028 File Offset: 0x001F5228
	// (set) Token: 0x0600BF97 RID: 49047 RVA: 0x001F7030 File Offset: 0x001F5230
	public GStruct342 Model { get; set; }

	// Token: 0x17001E6C RID: 7788
	// (get) Token: 0x0600BF98 RID: 49048 RVA: 0x001F7039 File Offset: 0x001F5239
	public GClass2981 ObservedPlayerStateContext { get; }

	// Token: 0x17001E6D RID: 7789
	// (get) Token: 0x0600BF99 RID: 49049 RVA: 0x001F7041 File Offset: 0x001F5241
	public ObservedVaultingParametersClass ObservedVaultingParameters { get; }

	// Token: 0x0600BF9A RID: 49050 RVA: 0x001F7049 File Offset: 0x001F5249
	public GClass2980(IPlayerStateContainerBehaviour[] playerStates, GClass2981 context, GStruct342 model)
	{
		this.Model = model;
		this.ObservedVaultingParameters = new ObservedVaultingParametersClass();
		this.ObservedPlayerStateContext = context;
		this.ObservedPlayerStateContext.InitStates(playerStates);
	}

	// Token: 0x0600BF9B RID: 49051 RVA: 0x0053A2B4 File Offset: 0x005384B4
	public void Apply(GStruct342 nextModel)
	{
		this.ObservedPlayerStateContext.SetBodyPosition(nextModel.BodyPosition);
		this.ObservedPlayerStateContext.SetMovementDirection(nextModel.MovementDirection);
		this.ObservedPlayerStateContext.SetTilt(nextModel.Tilt);
		this.ObservedPlayerStateContext.SetStep(nextModel.Step);
		this.ObservedPlayerStateContext.SetBlindFire(nextModel.BlindFire);
		this.ObservedPlayerStateContext.SetRotations(nextModel.AimRotation, nextModel.FootRotation, nextModel.HeadRotation);
		this.ObservedPlayerStateContext.SetMovementSpeed(nextModel.MovementSpeed);
		this.ObservedPlayerStateContext.SetSprintSpeed(nextModel.SprintSpeed);
		this.ObservedPlayerStateContext.SetVelocity(nextModel.Velocity);
		this.ObservedPlayerStateContext.SetGrounded(nextModel.IsGrounded, nextModel.FallHeight, nextModel.JumpHeight, nextModel.FallTime);
		this.ObservedPlayerStateContext.SetPose(nextModel.Pose, nextModel.PoseLevel);
		this.ObservedPlayerStateContext.PlayerAnimationBones.LeftStanceController.SetLeftStanceInAnimatorFromPacket(nextModel.LeftStance);
		this.Model = nextModel;
	}

	// Token: 0x0600BF9C RID: 49052 RVA: 0x0053A3C4 File Offset: 0x005385C4
	public void Execute(ICommandMessage command)
	{
		CommandMessageType type = command.Type;
		if (type == CommandMessageType.PhysicalParameters)
		{
			this.method_0(command as GClass2825);
			return;
		}
		if (type == CommandMessageType.DoorUnlockInteraction)
		{
			this.method_1(command as GClass2808);
			return;
		}
		if (type != CommandMessageType.DoorBreachInteraction)
		{
			return;
		}
		this.method_2(command as GClass2807);
	}

	// Token: 0x0600BF9D RID: 49053 RVA: 0x001F7076 File Offset: 0x001F5276
	public void method_0(GClass2825 physicalParametersCommandMessage)
	{
		this.ObservedPlayerStateContext.SetTransitionSpeed(physicalParametersCommandMessage.TransitionSpeed);
	}

	// Token: 0x0600BF9E RID: 49054 RVA: 0x0053A410 File Offset: 0x00538610
	public void method_1(GClass2808 doorInteractionMessage)
	{
		this.ObservedPlayerStateContext.InteractionDoor = Singleton<GameWorld>.Instance.FindDoor(doorInteractionMessage.InteractionDoor);
		this.ObservedPlayerStateContext.InteractionDoorResult = doorInteractionMessage.InteractionDoorResult;
		this.ObservedPlayerStateContext.InteractionDoorKey = Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), doorInteractionMessage.InteractionDoorKey, null);
		this.ObservedPlayerStateContext.EnableDoorInteraction(true);
	}

	// Token: 0x0600BF9F RID: 49055 RVA: 0x0053A47C File Offset: 0x0053867C
	public void method_2(GClass2807 doorBreachInteractionMessage)
	{
		this.ObservedPlayerStateContext.InteractionDoor = Singleton<GameWorld>.Instance.FindDoor(doorBreachInteractionMessage.InteractionDoor);
		this.ObservedPlayerStateContext.InteractionDoorResult = doorBreachInteractionMessage.InteractionDoorResult;
		this.ObservedPlayerStateContext.EnableDoorBreachInteraction(this.ObservedPlayerStateContext.InteractionDoorResult);
	}

	// Token: 0x0600BFA0 RID: 49056 RVA: 0x001F7089 File Offset: 0x001F5289
	public void ManualUpdate()
	{
		this.ObservedPlayerStateContext.SetPoseLevel();
		this.ObservedPlayerStateContext.SetDiscreteDirection();
		this.ObservedPlayerStateContext.CalculateHandToBodyRotationForSound();
	}

	// Token: 0x04009869 RID: 39017
	[CompilerGenerated]
	[NonSerialized]
	public GStruct342 Gstruct342_0;

	// Token: 0x0400986A RID: 39018
	[CompilerGenerated]
	[NonSerialized]
	public GClass2981 Gclass2981_0;

	// Token: 0x0400986B RID: 39019
	[CompilerGenerated]
	[NonSerialized]
	public ObservedVaultingParametersClass ObservedVaultingParametersClass;
}
