using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000CE5 RID: 3301
public class GClass1340 : GInterface124, IValueListener, IDisposable
{
	// Token: 0x17000E57 RID: 3671
	// (get) Token: 0x0600662A RID: 26154 RVA: 0x001BC5EF File Offset: 0x001BA7EF
	// (set) Token: 0x0600662B RID: 26155 RVA: 0x001BC5F7 File Offset: 0x001BA7F7
	public bool IsImportantParameterChanged { get; set; }

	// Token: 0x0600662C RID: 26156 RVA: 0x001BC600 File Offset: 0x001BA800
	public GClass1340(GInterface123 playableAnimator)
	{
		this.Ginterface123_0 = playableAnimator;
		this.method_1();
	}

	// Token: 0x0600662D RID: 26157 RVA: 0x0042295C File Offset: 0x00420B5C
	public bool ProcessAnimator(bool isVisible)
	{
		if (this.Bool_0 != isVisible && !this.Ginterface123_0.ManualUpdateMode)
		{
			if (isVisible)
			{
				this.Ginterface123_0.Play();
			}
			else
			{
				this.Ginterface123_0.Stop();
			}
		}
		this.Bool_0 = isVisible;
		if (!isVisible && this.method_0())
		{
			this.IsImportantParameterChanged = true;
			return true;
		}
		return isVisible || this.IsImportantParameterChanged;
	}

	// Token: 0x0600662E RID: 26158 RVA: 0x001BC61C File Offset: 0x001BA81C
	public void OnParameterValueChanged()
	{
		this.IsImportantParameterChanged = true;
	}

	// Token: 0x0600662F RID: 26159 RVA: 0x004229C0 File Offset: 0x00420BC0
	public bool method_0()
	{
		FastAnimatorProcessorClass fastAnimatorProcessorClass = this.Ginterface123_0.FastAnimator as FastAnimatorProcessorClass;
		GClass1344 stateInfo = fastAnimatorProcessorClass.FastControllerInfo.GetStateInfo(0);
		GClass1331 behavior = stateInfo.CurrentState.GetBehavior<GClass1331>();
		if (behavior.Name != EPlayerState.Prone2Stand)
		{
			if (behavior.Name != EPlayerState.Transit2Prone)
			{
				if (!fastAnimatorProcessorClass.IsInTransition(0))
				{
					return false;
				}
				behavior = stateInfo.DestinationState.GetBehavior<GClass1331>();
				return behavior.Name == EPlayerState.Prone2Stand || behavior.Name == EPlayerState.Transit2Prone;
			}
		}
		return true;
	}

	// Token: 0x06006630 RID: 26160 RVA: 0x00422A3C File Offset: 0x00420C3C
	public void method_1()
	{
		FastAnimatorControllerClass fastAnimatorController = (this.Ginterface123_0.FastAnimator as FastAnimatorProcessorClass).FastAnimatorController;
		fastAnimatorController.FindParameter(GClass1340.Int_1).AddValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_2).AddValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_3).AddValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_4).AddValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_5).AddValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_6).AddValueListener(this);
	}

	// Token: 0x06006631 RID: 26161 RVA: 0x00422AC4 File Offset: 0x00420CC4
	public void method_2()
	{
		FastAnimatorControllerClass fastAnimatorController = (this.Ginterface123_0.FastAnimator as FastAnimatorProcessorClass).FastAnimatorController;
		fastAnimatorController.FindParameter(GClass1340.Int_1).RemoveValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_2).RemoveValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_3).RemoveValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_4).RemoveValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_5).RemoveValueListener(this);
		fastAnimatorController.FindParameter(GClass1340.Int_6).RemoveValueListener(this);
	}

	// Token: 0x06006632 RID: 26162 RVA: 0x001BC625 File Offset: 0x001BA825
	public void Dispose()
	{
		this.method_2();
	}

	// Token: 0x040059C8 RID: 22984
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x040059C9 RID: 22985
	[NonSerialized]
	public static int Int_1 = Animator.StringToHash("IsJumping");

	// Token: 0x040059CA RID: 22986
	[NonSerialized]
	public static int Int_2 = Animator.StringToHash("Tilt");

	// Token: 0x040059CB RID: 22987
	[NonSerialized]
	public static int Int_3 = Animator.StringToHash("Level");

	// Token: 0x040059CC RID: 22988
	[NonSerialized]
	public static int Int_4 = Animator.StringToHash("Prone");

	// Token: 0x040059CD RID: 22989
	[NonSerialized]
	public static int Int_5 = Animator.StringToHash("Sprint");

	// Token: 0x040059CE RID: 22990
	[NonSerialized]
	public static int Int_6 = Animator.StringToHash("DeltaRotation");

	// Token: 0x040059CF RID: 22991
	[NonSerialized]
	public GInterface123 Ginterface123_0;

	// Token: 0x040059D0 RID: 22992
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x040059D1 RID: 22993
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;
}
