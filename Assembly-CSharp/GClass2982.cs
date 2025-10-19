using System;
using System.Runtime.CompilerServices;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x020017B3 RID: 6067
public class GClass2982
{
	// Token: 0x17001E94 RID: 7828
	// (get) Token: 0x0600C008 RID: 49160 RVA: 0x001F75A1 File Offset: 0x001F57A1
	public float Single_0
	{
		get
		{
			if (this.CurrentMovementState != EPlayerState.Sprint)
			{
				return this.Float_2;
			}
			return this.Float_3;
		}
	}

	// Token: 0x17001E95 RID: 7829
	// (get) Token: 0x0600C009 RID: 49161 RVA: 0x001F75B9 File Offset: 0x001F57B9
	// (set) Token: 0x0600C00A RID: 49162 RVA: 0x001F75C1 File Offset: 0x001F57C1
	public EPlayerState CurrentMovementState { get; set; }

	// Token: 0x17001E96 RID: 7830
	// (get) Token: 0x0600C00B RID: 49163 RVA: 0x001F75CA File Offset: 0x001F57CA
	// (set) Token: 0x0600C00C RID: 49164 RVA: 0x001F75D2 File Offset: 0x001F57D2
	public EPlayerState PrevMovementState { get; set; }

	// Token: 0x17001E97 RID: 7831
	// (get) Token: 0x0600C00D RID: 49165 RVA: 0x001F75DB File Offset: 0x001F57DB
	// (set) Token: 0x0600C00E RID: 49166 RVA: 0x001F75E3 File Offset: 0x001F57E3
	public float FootStepSign { get; set; }

	// Token: 0x17001E98 RID: 7832
	// (get) Token: 0x0600C00F RID: 49167 RVA: 0x001F75EC File Offset: 0x001F57EC
	public GClass2981 GClass2981_0
	{
		get
		{
			return this.ObservedPlayerView_0.ObservedPlayerController.StateContext;
		}
	}

	// Token: 0x17001E99 RID: 7833
	// (get) Token: 0x0600C010 RID: 49168 RVA: 0x001F75FE File Offset: 0x001F57FE
	public float Single_1
	{
		get
		{
			return Mathf.Max(this.GClass2981_0.CharacterMovementSpeed, 0.05f);
		}
	}

	// Token: 0x17001E9A RID: 7834
	// (get) Token: 0x0600C011 RID: 49169 RVA: 0x001F7615 File Offset: 0x001F5815
	public AnimationCurve AnimationCurve_0
	{
		get
		{
			return this.method_1();
		}
	}

	// Token: 0x17001E9B RID: 7835
	// (get) Token: 0x0600C012 RID: 49170 RVA: 0x001F761D File Offset: 0x001F581D
	// (set) Token: 0x0600C013 RID: 49171 RVA: 0x001F7625 File Offset: 0x001F5825
	public float Single_2
	{
		get
		{
			return this.Float_1;
		}
		set
		{
			this.Float_1 = value;
			if (this.Float_1 > 1f)
			{
				this.Float_1 %= 1f;
			}
		}
	}

	// Token: 0x0600C014 RID: 49172 RVA: 0x0053AE6C File Offset: 0x0053906C
	public GClass2982(ObservedPlayerView player)
	{
		this.ObservedPlayerView_0 = player;
		EFTHardSettings instance = EFTHardSettings.Instance;
		this.AnimationCurve_0_1 = instance.ObservedPlayerStepsImitatorCurve;
		this.AnimationCurve_1 = instance.ObservedPlayerSprintImitatorCurve;
		this.AnimationCurve_2 = instance.WalkSpeedImitatorCurve;
		this.AnimationCurve_3 = instance.SprintSpeedImitatorCurve;
		this.method_4();
	}

	// Token: 0x0600C015 RID: 49173 RVA: 0x001F764D File Offset: 0x001F584D
	public void ApplyMovementModel(GStruct342 nextModel)
	{
		this.Float_2 = nextModel.MaxSpeed;
		this.Float_3 = nextModel.SprintSpeed;
		this.CurrentMovementState = nextModel.State;
	}

	// Token: 0x0600C016 RID: 49174 RVA: 0x001F7673 File Offset: 0x001F5873
	public void ResetImitation(float animatorFootstepSign)
	{
		this.Float_4 = this.Single_1;
		this.Float_1 = this.method_0(animatorFootstepSign);
		this.FootStepSign = animatorFootstepSign;
	}

	// Token: 0x0600C017 RID: 49175 RVA: 0x0053AEC4 File Offset: 0x005390C4
	public float method_0(float animatorFootstepSign)
	{
		float checkFrequency = (this.AnimationCurve_0.keys.Length > 1) ? Mathf.Abs(this.AnimationCurve_0[0].time - this.AnimationCurve_0[1].time) : 0f;
		return this.AnimationCurve_0.GetTime(animatorFootstepSign, checkFrequency, 0U);
	}

	// Token: 0x0600C018 RID: 49176 RVA: 0x001F7695 File Offset: 0x001F5895
	public void ManualUpdate()
	{
		this.method_4();
	}

	// Token: 0x0600C019 RID: 49177 RVA: 0x0053AF28 File Offset: 0x00539128
	public void UpdateFootstepSign(float dt)
	{
		float num = this.method_2(dt);
		this.Single_2 += dt / num;
		this.FootStepSign = Mathf.Sign(this.AnimationCurve_0.Evaluate(this.Single_2));
	}

	// Token: 0x0600C01A RID: 49178 RVA: 0x0053AF6C File Offset: 0x0053916C
	public AnimationCurve method_1()
	{
		EPlayerState currentMovementState = this.CurrentMovementState;
		if (currentMovementState == EPlayerState.Run)
		{
			return this.AnimationCurve_0_1;
		}
		if (currentMovementState != EPlayerState.Sprint)
		{
			return this.AnimationCurve_0_1;
		}
		return this.AnimationCurve_1;
	}

	// Token: 0x0600C01B RID: 49179 RVA: 0x0053AF9C File Offset: 0x0053919C
	public float method_2(float dt)
	{
		float b = this.method_3();
		this.Float_4 = Mathf.Lerp(this.Float_4, b, 3f * dt);
		return this.method_5(this.Float_4) / this.Float_4;
	}

	// Token: 0x0600C01C RID: 49180 RVA: 0x001F769D File Offset: 0x001F589D
	public float method_3()
	{
		return Mathf.Clamp01(this.Single_1 / this.Single_0);
	}

	// Token: 0x0600C01D RID: 49181 RVA: 0x0053AFDC File Offset: 0x005391DC
	public void method_4()
	{
		if (this.PrevMovementState == this.CurrentMovementState)
		{
			return;
		}
		Action<EPlayerState, EPlayerState> onStateChanged = this.OnStateChanged;
		if (onStateChanged != null)
		{
			onStateChanged(this.PrevMovementState, this.CurrentMovementState);
		}
		this.PrevMovementState = this.CurrentMovementState;
		this.Float_4 = this.Single_1;
	}

	// Token: 0x0600C01E RID: 49182 RVA: 0x001F76B1 File Offset: 0x001F58B1
	public float method_5(float normalizedSpeed)
	{
		return ((this.CurrentMovementState == EPlayerState.Sprint) ? this.AnimationCurve_3 : this.AnimationCurve_2).Evaluate(normalizedSpeed);
	}

	// Token: 0x040098B5 RID: 39093
	[NonSerialized]
	public const float Float_0 = 3f;

	// Token: 0x040098B6 RID: 39094
	[NonSerialized]
	public ObservedPlayerView ObservedPlayerView_0;

	// Token: 0x040098B7 RID: 39095
	[NonSerialized]
	public AnimationCurve AnimationCurve_0_1;

	// Token: 0x040098B8 RID: 39096
	[NonSerialized]
	public AnimationCurve AnimationCurve_1;

	// Token: 0x040098B9 RID: 39097
	[NonSerialized]
	public AnimationCurve AnimationCurve_2;

	// Token: 0x040098BA RID: 39098
	[NonSerialized]
	public AnimationCurve AnimationCurve_3;

	// Token: 0x040098BB RID: 39099
	[NonSerialized]
	public float Float_1;

	// Token: 0x040098BC RID: 39100
	[NonSerialized]
	public float Float_2;

	// Token: 0x040098BD RID: 39101
	[NonSerialized]
	public float Float_3;

	// Token: 0x040098BE RID: 39102
	[NonSerialized]
	public float Float_4;

	// Token: 0x040098BF RID: 39103
	public Action<EPlayerState, EPlayerState> OnStateChanged;

	// Token: 0x040098C0 RID: 39104
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerState EplayerState_0;

	// Token: 0x040098C1 RID: 39105
	[CompilerGenerated]
	[NonSerialized]
	public EPlayerState EplayerState_1;

	// Token: 0x040098C2 RID: 39106
	[CompilerGenerated]
	[NonSerialized]
	public float Float_5;
}
