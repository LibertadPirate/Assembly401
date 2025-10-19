using System;
using EFT;

// Token: 0x0200113C RID: 4412
public class BlindFireStateClass : IdleStateClass
{
	// Token: 0x060089B6 RID: 35254 RVA: 0x001D3DA4 File Offset: 0x001D1FA4
	public BlindFireStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x060089B7 RID: 35255 RVA: 0x00497458 File Offset: 0x00495658
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_1 = 0f;
		this.Float_2 = (float)((this.AdditionalDirectionInfo == EMovementDirection.Right) ? -1 : 1);
		this.MovementContext.SetTilt(0f, false);
		switch (this.Type)
		{
		case EStateType.None:
		case EStateType.Out:
			this.MovementContext.SetBlindFireFloat(this.Float_2);
			return;
		case EStateType.In:
			this.MovementContext.SetBlindFireFloat(0f);
			return;
		default:
			return;
		}
	}

	// Token: 0x060089B8 RID: 35256 RVA: 0x001D3DAD File Offset: 0x001D1FAD
	public override void ReEnter()
	{
		base.ReEnter();
		this.Float_1 = 0f;
		this.Float_2 = (float)((this.AdditionalDirectionInfo == EMovementDirection.Right) ? -1 : 1);
	}

	// Token: 0x060089B9 RID: 35257 RVA: 0x004974D8 File Offset: 0x004956D8
	public override void Exit(bool toSameState)
	{
		EStateType type = this.Type;
		if (type != EStateType.In)
		{
			if (type == EStateType.Out)
			{
				this.MovementContext.SetBlindFireFloat(this.Float_1);
			}
		}
		else
		{
			this.MovementContext.SetBlindFireFloat(toSameState ? this.Float_2 : this.Float_1);
		}
		base.Exit(toSameState);
	}

	// Token: 0x060089BA RID: 35258 RVA: 0x0049752C File Offset: 0x0049572C
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
		int num = (this.AdditionalDirectionInfo == EMovementDirection.Right) ? -1 : 1;
		float blindFireFloat = this.SmoothLerpAnimCurve.Evaluate(this.NormalizedTime) * (float)num;
		this.MovementContext.SetBlindFireFloat(blindFireFloat);
	}

	// Token: 0x0400728F RID: 29327
	[NonSerialized]
	public float Float_1;

	// Token: 0x04007290 RID: 29328
	[NonSerialized]
	public float Float_2;
}
