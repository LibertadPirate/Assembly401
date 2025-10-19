using System;
using EFT;
using UnityEngine;

// Token: 0x0200062F RID: 1583
public class GClass777
{
	// Token: 0x170008A3 RID: 2211
	// (get) Token: 0x06003559 RID: 13657 RVA: 0x0019A512 File Offset: 0x00198712
	// (set) Token: 0x0600355A RID: 13658 RVA: 0x0019A51A File Offset: 0x0019871A
	public float Single_0
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			if (this.Float_0 == value)
			{
				return;
			}
			this.Float_0 = value;
			this.MovementContext_0.PlayerAnimator.SetSidebackSpeed(this.Float_0);
		}
	}

	// Token: 0x170008A4 RID: 2212
	// (get) Token: 0x0600355B RID: 13659 RVA: 0x0019A543 File Offset: 0x00198743
	public float Single_1
	{
		get
		{
			return this.MovementContext_0.InertiaSettings.TiltStartSideBackSpeed.Evaluate(this.MovementContext_0.Inertia) * (this.Bool_0 ? this.Single_4 : 1f);
		}
	}

	// Token: 0x170008A5 RID: 2213
	// (get) Token: 0x0600355C RID: 13660 RVA: 0x0019A57B File Offset: 0x0019877B
	public float Single_2
	{
		get
		{
			return this.MovementContext_0.InertiaSettings.TiltAcceleration.Evaluate(this.MovementContext_0.Inertia) * (this.Bool_0 ? this.Single_4 : 1f);
		}
	}

	// Token: 0x170008A6 RID: 2214
	// (get) Token: 0x0600355D RID: 13661 RVA: 0x0019A5B3 File Offset: 0x001987B3
	public float Single_3
	{
		get
		{
			return this.MovementContext_0.InertiaSettings.TiltMaxSideBackSpeed.Evaluate(this.MovementContext_0.Inertia);
		}
	}

	// Token: 0x170008A7 RID: 2215
	// (get) Token: 0x0600355E RID: 13662 RVA: 0x0019A5D5 File Offset: 0x001987D5
	public float Single_4
	{
		get
		{
			return this.MovementContext_0.InertiaSettings.InertiaBackwardCoef.Evaluate(this.MovementContext_0.Inertia);
		}
	}

	// Token: 0x0600355F RID: 13663 RVA: 0x0019A5F7 File Offset: 0x001987F7
	public void Init(MovementContext context)
	{
		this.MovementContext_0 = context;
	}

	// Token: 0x06003560 RID: 13664 RVA: 0x0019A600 File Offset: 0x00198800
	public void Enter()
	{
		this.Single_0 = this.Single_1;
	}

	// Token: 0x06003561 RID: 13665 RVA: 0x00342FD8 File Offset: 0x003411D8
	public void ProcessAnimatorStep(float deltaTime, EStateType Type)
	{
		if (Type == EStateType.None)
		{
			this.Single_0 = this.Single_1;
			return;
		}
		this.Bool_0 = false;
		if (Type == EStateType.Out)
		{
			this.Bool_0 = true;
		}
		this.Single_0 = Mathf.Clamp(this.Float_0 + this.Single_2 * deltaTime, this.Single_1, this.Single_3);
	}

	// Token: 0x04002967 RID: 10599
	[NonSerialized]
	public MovementContext MovementContext_0;

	// Token: 0x04002968 RID: 10600
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002969 RID: 10601
	[NonSerialized]
	public bool Bool_0;
}
