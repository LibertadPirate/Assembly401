using System;
using EFT;
using UnityEngine;

// Token: 0x02001154 RID: 4436
public class ProneMoveStateClass : RunStateClass
{
	// Token: 0x06008C38 RID: 35896 RVA: 0x001D5CF7 File Offset: 0x001D3EF7
	public ProneMoveStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x1700155E RID: 5470
	// (get) Token: 0x06008C39 RID: 35897 RVA: 0x001D5D00 File Offset: 0x001D3F00
	public override float velocityThreshold
	{
		get
		{
			return 0.05f;
		}
	}

	// Token: 0x06008C3A RID: 35898 RVA: 0x001D5D07 File Offset: 0x001D3F07
	public override void Prone()
	{
		this.MovementContext.IsInPronePose = false;
		this.MovementContext.UpdatePoseAfterProne();
	}

	// Token: 0x06008C3B RID: 35899 RVA: 0x001D5D20 File Offset: 0x001D3F20
	public override void Jump()
	{
		this.Prone();
	}

	// Token: 0x06008C3C RID: 35900 RVA: 0x001D5D28 File Offset: 0x001D3F28
	public override void ChangePose(float poseDelta)
	{
		this.Prone();
	}

	// Token: 0x06008C3D RID: 35901 RVA: 0x001D5D30 File Offset: 0x001D3F30
	public override void BlindFire(int b)
	{
		base.BlindFire(0);
	}

	// Token: 0x06008C3E RID: 35902 RVA: 0x001D5D39 File Offset: 0x001D3F39
	public override void SetTilt(float tilt)
	{
		base.SetTilt(0f);
	}

	// Token: 0x06008C3F RID: 35903 RVA: 0x0049F2F8 File Offset: 0x0049D4F8
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.SetYawLimit(new Vector2(-360f, 360f));
		this.MovementContext.CanUseProp.Value = false;
		this.MovementContext.SetPoseLevel(0f, true);
		this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Prone);
	}

	// Token: 0x06008C40 RID: 35904 RVA: 0x001D5D46 File Offset: 0x001D3F46
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Default);
	}

	// Token: 0x06008C41 RID: 35905 RVA: 0x0049F358 File Offset: 0x0049D558
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
		if (!ignoreClamp)
		{
			deltaRotation = base.ClampRotation(deltaRotation);
		}
		Quaternion predictionRotation = Quaternion.Euler(0f, 2f * deltaRotation.x, 0f);
		ECantRotate cantRotate;
		if (!this.MovementContext.IsAbleToRotateProne(Vector3.zero, deltaRotation.x, predictionRotation, this.MovementContext.PlayerTransform.Original, out cantRotate))
		{
			this.MovementContext.RotateFail(cantRotate);
			deltaRotation.x = 0f;
		}
		this.MovementContext.Rotation += deltaRotation;
	}

	// Token: 0x06008C42 RID: 35906 RVA: 0x001D5D5B File Offset: 0x001D3F5B
	public override void LimitMotion(ref Vector3 motion, float deltaTime)
	{
		base.LimitMotion(ref motion, deltaTime);
		this.MovementContext.LimitProneMotion(ref motion);
	}

	// Token: 0x06008C43 RID: 35907 RVA: 0x001D5D71 File Offset: 0x001D3F71
	public override void EnableSprint(bool enabled, bool isToggle = false)
	{
		this.Bool_5 = enabled;
	}

	// Token: 0x06008C44 RID: 35908 RVA: 0x0049F3F4 File Offset: 0x0049D5F4
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
		this.MovementContext.AlignToSurface(deltaTime, null);
		if (!this.MovementContext.CanMoveInProne)
		{
			this.MovementContext.PlayerAnimatorEnableInert(false);
			return;
		}
		if (this.Bool_5)
		{
			this.ChangeSpeed(EFTHardSettings.Instance.DELTA_SPEED);
			float num = Math.Min(this.MovementContext.MaxSpeed, this.MovementContext.StateSpeedLimit);
			if (this.MovementContext.CharacterMovementSpeed >= num)
			{
				this.Bool_5 = false;
			}
		}
	}

	// Token: 0x040073E2 RID: 29666
	[NonSerialized]
	public float Float_18;

	// Token: 0x040073E3 RID: 29667
	[NonSerialized]
	public bool Bool_5;
}
