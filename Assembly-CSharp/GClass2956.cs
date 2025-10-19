using System;
using Comfort.Common;
using EFT;
using EFT.NextObservedPlayer;

// Token: 0x0200178D RID: 6029
public class GClass2956
{
	// Token: 0x0600BDFD RID: 48637 RVA: 0x001F60E1 File Offset: 0x001F42E1
	public GClass2956(ObservedPlayerView player, GStruct331 model)
	{
		this.ObservedPlayerView_0 = player;
		this.Gstruct331_0 = model;
	}

	// Token: 0x0600BDFE RID: 48638 RVA: 0x001F60F7 File Offset: 0x001F42F7
	public void Apply(GStruct331 nextModel, GStruct342 movementModel)
	{
		if (this.ObservedPlayerView_0.UsedSimplifiedSkeleton)
		{
			return;
		}
		nextModel.Apply(this.ObservedPlayerView_0.PlayerAnimator);
		this.Gstruct331_0 = nextModel;
	}

	// Token: 0x0600BDFF RID: 48639 RVA: 0x00534018 File Offset: 0x00532218
	public void Execute(ICommandMessage command)
	{
		CommandMessageType type = command.Type;
		if (type <= CommandMessageType.SetHands)
		{
			if (type == CommandMessageType.SetAnimationLayerWeight)
			{
				this.method_0(command as GClass2829);
				return;
			}
			if (type != CommandMessageType.SetHands)
			{
				return;
			}
			this.method_3(command as GClass2830);
			return;
		}
		else
		{
			if (type == CommandMessageType.BtrGoInInteraction)
			{
				this.method_1(command as GClass2801);
				return;
			}
			if (type != CommandMessageType.BtrGoOutInteraction)
			{
				return;
			}
			this.method_2(command as GClass2802);
			return;
		}
	}

	// Token: 0x0600BE00 RID: 48640 RVA: 0x001F6120 File Offset: 0x001F4320
	public void method_0(GClass2829 setAnimatorLayerWeightCommand)
	{
		this.ObservedPlayerView_0.PlayerAnimator.SetLayerWeight(setAnimatorLayerWeightCommand.LayerIndex, setAnimatorLayerWeightCommand.Weight);
	}

	// Token: 0x0600BE01 RID: 48641 RVA: 0x001F613E File Offset: 0x001F433E
	public void method_1(GClass2801 btrGoInInteractionMessage)
	{
		Singleton<GameWorld>.Instance.BtrController.BtrView.Interaction(this.ObservedPlayerView_0, btrGoInInteractionMessage);
	}

	// Token: 0x0600BE02 RID: 48642 RVA: 0x001F615B File Offset: 0x001F435B
	public void method_2(GClass2802 btrGoOutInteractionMessage)
	{
		Singleton<GameWorld>.Instance.BtrController.BtrView.Interaction(this.ObservedPlayerView_0, btrGoOutInteractionMessage);
	}

	// Token: 0x0600BE03 RID: 48643 RVA: 0x0053407C File Offset: 0x0053227C
	public void method_3(GClass2830 handsCommandMessage)
	{
		EHandsControllerType handControllerType = handsCommandMessage.HandControllerType;
		if (handControllerType == EHandsControllerType.Empty)
		{
			this.ObservedPlayerView_0.PlayerAnimator.SetItemUse(false);
			return;
		}
		if (handControllerType != EHandsControllerType.Meds)
		{
			return;
		}
		this.ObservedPlayerView_0.PlayerAnimator.SetItemUse(true);
	}

	// Token: 0x0400978B RID: 38795
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x0400978C RID: 38796
	[NonSerialized]
	public GStruct331 Gstruct331_0;
}
