using System;
using System.Runtime.CompilerServices;
using EFT.Interactive;

// Token: 0x02001769 RID: 5993
public class GClass2155 : GClass2146
{
	// Token: 0x0600BC80 RID: 48256 RVA: 0x001F4D33 File Offset: 0x001F2F33
	public GClass2155(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC81 RID: 48257 RVA: 0x0052F134 File Offset: 0x0052D334
	public override void OnStateEnter(float normalizedTime)
	{
		base.OnStateEnter(normalizedTime);
		WorldInteractiveObject.GStruct436 interactionParameters = this.Ginterface319_0.InteractionDoor.GetInteractionParameters(this.Ginterface319_0.BodyPosition);
		this.Ginterface319_0.FirearmsAnimator.LockInventory();
		this.Ginterface319_0.FirearmsAnimator.SetInteract(true, interactionParameters.AnimationId);
		this.Ginterface319_0.SetIKInteract(interactionParameters.Grip);
		this.Action_0 = new Action<float>(this.method_0);
	}

	// Token: 0x0600BC82 RID: 48258 RVA: 0x001F4D3C File Offset: 0x001F2F3C
	public override void OnStateMove(float normalizedTime)
	{
		base.OnStateMove(normalizedTime);
		this.Action_0(this.Ginterface319_0.UpdateIKInteract());
	}

	// Token: 0x0600BC83 RID: 48259 RVA: 0x001F4D5B File Offset: 0x001F2F5B
	public void method_0(float progress)
	{
		if (progress <= 0f)
		{
			return;
		}
		this.Ginterface319_0.CreateKeyInHand(this.Ginterface319_0.InteractionDoorKey);
		this.Action_0 = new Action<float>(this.method_1);
	}

	// Token: 0x0600BC84 RID: 48260 RVA: 0x0052F1B0 File Offset: 0x0052D3B0
	public void method_1(float progress)
	{
		if (progress < 0.99f)
		{
			return;
		}
		this.Ginterface319_0.InteractionDoor.LockForInteraction();
		this.Ginterface319_0.InteractionDoor.Interact(new KeyInteractionResultClass(null, null, this.Ginterface319_0.InteractionDoorResult));
		this.Action_0 = new Action<float>(this.method_2);
	}

	// Token: 0x0600BC85 RID: 48261 RVA: 0x001F4D8E File Offset: 0x001F2F8E
	public void method_2(float progress)
	{
		if (progress >= 0f)
		{
			return;
		}
		this.method_3();
	}

	// Token: 0x0600BC86 RID: 48262 RVA: 0x001F4D9F File Offset: 0x001F2F9F
	public override void OnStateExit(float normalizedTime)
	{
		this.Ginterface319_0.FirearmsAnimator.UnlockInventory();
		this.Ginterface319_0.ClearIKInteract();
		this.Ginterface319_0.DestroyKeyInHand();
		base.OnStateExit(normalizedTime);
	}

	// Token: 0x0600BC87 RID: 48263 RVA: 0x001F4DCE File Offset: 0x001F2FCE
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		if (command != EPlayerState.DoorInteraction && command != EPlayerState.Approach)
		{
			this.method_3();
		}
		return model;
	}

	// Token: 0x0600BC88 RID: 48264 RVA: 0x0052F20C File Offset: 0x0052D40C
	public void method_3()
	{
		this.Ginterface319_0.PlayerAnimator.SetInteraction(false, false);
		this.Ginterface319_0.PlayerAnimator.SetApproached(false);
		this.Action_0 = new Action<float>(GClass2155.Class2161.class2161_0.method_0);
	}

	// Token: 0x040096B0 RID: 38576
	[NonSerialized]
	public Action<float> Action_0;

	// Token: 0x02002F4D RID: 12109
	[CompilerGenerated]
	[Serializable]
	public class Class2161
	{
		// Token: 0x060138AC RID: 80044 RVA: 0x0024C3CB File Offset: 0x0024A5CB
		public void method_0(float <p0>)
		{
		}

		// Token: 0x04010502 RID: 66818
		public static readonly GClass2155.Class2161 class2161_0 = new GClass2155.Class2161();

		// Token: 0x04010503 RID: 66819
		public static Action<float> action_0;
	}
}
