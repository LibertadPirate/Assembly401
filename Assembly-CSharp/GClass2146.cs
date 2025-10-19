using System;
using EFT;
using UnityEngine;

// Token: 0x02001762 RID: 5986
public abstract class GClass2146 : BaseMovementState
{
	// Token: 0x0600BC40 RID: 48192 RVA: 0x001F4BD6 File Offset: 0x001F2DD6
	public GClass2146(GInterface319 context)
	{
		this.Ginterface319_0 = context;
	}

	// Token: 0x0600BC41 RID: 48193 RVA: 0x0052EE34 File Offset: 0x0052D034
	public override void OnStateEnter(float stateInfoNormalizedTime)
	{
		this.Float_0 = this.Ginterface319_0.BodyRotation.eulerAngles.y;
		this.Ginterface319_0.OnStateEnter(this);
	}

	// Token: 0x0600BC42 RID: 48194 RVA: 0x001F4BE5 File Offset: 0x001F2DE5
	public override void OnStateExit(float stateInfoNormalizedTime)
	{
	}

	// Token: 0x0600BC43 RID: 48195 RVA: 0x001F4BE7 File Offset: 0x001F2DE7
	public override void OnStateMove(float stateInfoNormalizedTime)
	{
		this.DefaultUpdateBodyRotation();
	}

	// Token: 0x0600BC44 RID: 48196 RVA: 0x001F4BEF File Offset: 0x001F2DEF
	public override void AssignAnimatorPose(AnimatorPose firstPersonPose)
	{
	}

	// Token: 0x0600BC45 RID: 48197 RVA: 0x0052EE6C File Offset: 0x0052D06C
	public virtual void DefaultUpdateBodyRotation()
	{
		float f = Quaternion.Angle(this.Ginterface319_0.TargetBodyRotation, this.Ginterface319_0.BodyRotation);
		float num = Mathf.InverseLerp(10f, 45f, Mathf.Abs(f)) + 1f;
		this.Float_0 = Mathf.LerpAngle(this.Float_0, this.Ginterface319_0.TargetBodyRotation.eulerAngles.y, EFTHardSettings.Instance.TRANSFORM_ROTATION_LERP_SPEED * Time.deltaTime * num);
		this.Ginterface319_0.SetRotation(Quaternion.AngleAxis(this.Float_0, Vector3.up) * this.Ginterface319_0.PlayerAnimator.Animator.deltaRotation);
	}

	// Token: 0x0600BC46 RID: 48198 RVA: 0x001F4BF1 File Offset: 0x001F2DF1
	public virtual GStruct331 ProcessCommand(GStruct331 model, EPlayerState command)
	{
		return model;
	}

	// Token: 0x040096A0 RID: 38560
	[NonSerialized]
	public GInterface319 Ginterface319_0;

	// Token: 0x040096A1 RID: 38561
	[NonSerialized]
	public float Float_0;
}
