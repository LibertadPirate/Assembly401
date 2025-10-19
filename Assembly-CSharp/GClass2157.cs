using System;
using EFT;
using UnityEngine;

// Token: 0x02001766 RID: 5990
public class GClass2157 : GClass2156
{
	// Token: 0x0600BC71 RID: 48241 RVA: 0x001F4C59 File Offset: 0x001F2E59
	public GClass2157(GInterface319 context) : base(context)
	{
	}

	// Token: 0x0600BC72 RID: 48242 RVA: 0x0052EF88 File Offset: 0x0052D188
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.Float_2 = 0f;
		this.Float_3 = (float)((this.AdditionalDirectionInfo == EMovementDirection.Right) ? -1 : 1);
		this.Ginterface319_0.PlayerAnimator.SetTilt(0f);
		switch (this.Type)
		{
		case EStateType.None:
		case EStateType.Out:
			this.Ginterface319_0.PlayerAnimator.SetBlindFireFloat(this.Float_3);
			return;
		case EStateType.In:
			this.Ginterface319_0.PlayerAnimator.SetBlindFireFloat(0f);
			return;
		default:
			return;
		}
	}

	// Token: 0x0600BC73 RID: 48243 RVA: 0x001F4C6D File Offset: 0x001F2E6D
	public override void OnStateEnter(float stateInfoNormalizedTime)
	{
		base.OnStateEnter(stateInfoNormalizedTime);
		this.Float_4 = stateInfoNormalizedTime;
	}

	// Token: 0x0600BC74 RID: 48244 RVA: 0x001F4C7D File Offset: 0x001F2E7D
	public override void ReEnter()
	{
		base.ReEnter();
		this.Float_2 = 0f;
		this.Float_3 = (float)((this.AdditionalDirectionInfo == EMovementDirection.Right) ? -1 : 1);
	}

	// Token: 0x0600BC75 RID: 48245 RVA: 0x0052F018 File Offset: 0x0052D218
	public override void Exit(bool toSameState)
	{
		EStateType type = this.Type;
		if (type != EStateType.In)
		{
			if (type == EStateType.Out)
			{
				this.Ginterface319_0.PlayerAnimator.SetBlindFireFloat(this.Float_2);
			}
		}
		else
		{
			this.Ginterface319_0.PlayerAnimator.SetBlindFireFloat(toSameState ? this.Float_3 : this.Float_2);
		}
		base.Exit(toSameState);
	}

	// Token: 0x0600BC76 RID: 48246 RVA: 0x0052F078 File Offset: 0x0052D278
	public override GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		int num = (this.AdditionalDirectionInfo == EMovementDirection.Right) ? -1 : 1;
		float blindFireFloat = this.SmoothLerpAnimCurve.Evaluate(this.Float_4) * (float)num;
		model.SetBlindFireFloat(blindFireFloat);
		return base.ProcessCommand(model, command);
	}

	// Token: 0x040096AB RID: 38571
	[NonSerialized]
	public float Float_2;

	// Token: 0x040096AC RID: 38572
	[NonSerialized]
	public float Float_3;

	// Token: 0x040096AD RID: 38573
	[NonSerialized]
	public float Float_4 = Time.deltaTime;
}
