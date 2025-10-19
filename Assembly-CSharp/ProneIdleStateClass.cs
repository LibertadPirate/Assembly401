using System;
using EFT;
using UnityEngine;

// Token: 0x02001155 RID: 4437
public class ProneIdleStateClass : IdleStateClass
{
	// Token: 0x06008C45 RID: 35909 RVA: 0x001D5D7A File Offset: 0x001D3F7A
	public ProneIdleStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C46 RID: 35910 RVA: 0x001D5D83 File Offset: 0x001D3F83
	public override void Prone()
	{
		this.MovementContext.IsInPronePose = false;
		this.MovementContext.UpdatePoseAfterProne();
	}

	// Token: 0x06008C47 RID: 35911 RVA: 0x001D5D9C File Offset: 0x001D3F9C
	public override void Jump()
	{
		this.Prone();
	}

	// Token: 0x06008C48 RID: 35912 RVA: 0x001D5DA4 File Offset: 0x001D3FA4
	public override void Vaulting()
	{
	}

	// Token: 0x06008C49 RID: 35913 RVA: 0x001D5DA6 File Offset: 0x001D3FA6
	public override void BlindFire(int b)
	{
		base.BlindFire(0);
	}

	// Token: 0x06008C4A RID: 35914 RVA: 0x001D5DAF File Offset: 0x001D3FAF
	public override void ChangePose(float poseDelta)
	{
		this.Prone();
		if (!this.MovementContext.IsInPronePose)
		{
			this.MovementContext.SetPoseLevel(0f, true);
		}
	}

	// Token: 0x06008C4B RID: 35915 RVA: 0x0049F480 File Offset: 0x0049D680
	public override void Enter(bool isFromSameState)
	{
		this.Bool_2 = true;
		this.Int_1 = 0;
		this.BlindFire(0);
		this.MovementContext.LeftStanceController.DisableLeftStanceAnimFromBodyAction();
		this.MovementContext.SetPitchSmoothly(Player.PlayerMovementConstantsClass.PRONE_POSE_ROTATION_PITCH_RANGE);
		this.MovementContext.SetPOMCollider(PlayerOverlapManager.EExtrusionCollider.Prone);
		this.MovementContext.SetPoseLevel(0f, true);
	}

	// Token: 0x06008C4C RID: 35916 RVA: 0x001D5DD6 File Offset: 0x001D3FD6
	public override void Exit(bool toSameState)
	{
		this.Bool_2 = false;
		if (!this.MovementContext.IsInPronePose)
		{
			this.MovementContext.LeftStanceController.SetAnimatorLeftStanceToCacheFromBodyAction(false);
		}
	}

	// Token: 0x06008C4D RID: 35917 RVA: 0x001D5DFD File Offset: 0x001D3FFD
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		this.ProcessAnimatorMovement(deltaTime);
	}

	// Token: 0x06008C4E RID: 35918 RVA: 0x0049F4E0 File Offset: 0x0049D6E0
	public override void SetStep(int step)
	{
		if (step != 0 && this.MovementContext.CanRoll(step))
		{
			if ((step < 0 && this.MovementContext.Tilt < 0f) || (step > 0 && this.MovementContext.Tilt > 0f))
			{
				this.MovementContext.Step = step;
			}
			else
			{
				this.Int_1 = step;
			}
			this.MovementContext.SetTilt(0f, false);
			return;
		}
		this.MovementContext.Step = 0;
	}

	// Token: 0x06008C4F RID: 35919 RVA: 0x0049F560 File Offset: 0x0049D760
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

	// Token: 0x06008C50 RID: 35920 RVA: 0x0049F5FC File Offset: 0x0049D7FC
	public override void ProcessAnimatorMovement(float deltaTime)
	{
		if (this.MovementContext.IsInMountedState)
		{
			return;
		}
		base.CalculateMotionShortage();
		Vector3 playerAnimatorDeltaPosition = this.MovementContext.PlayerAnimatorDeltaPosition;
		this.ApplyGravity(ref playerAnimatorDeltaPosition, deltaTime);
		this.MovementContext.LimitMotionXZ(ref playerAnimatorDeltaPosition, deltaTime, 0.0009f);
		this.MovementContext.LimitProneMotion(ref playerAnimatorDeltaPosition);
		this.Destination = new Vector3?(this.MovementContext.TransformPosition + playerAnimatorDeltaPosition);
		this.MovementContext.ApplyMotion(playerAnimatorDeltaPosition, deltaTime);
		this.MovementContext.UpdateDeltaAngle();
		if (Mathf.Abs(this.MovementContext.HandsToBodyAngle) > this.MovementContext.TrunkRotationLimit)
		{
			this.ProcessUpperbodyRotation(deltaTime, this.MovementContext.IsAI);
		}
		if (this.Bool_2)
		{
			this.MovementContext.SetYawLimit(new Vector2(this.MovementContext.Rotation.x - this.MovementContext.HandsToBodyAngle - 35f, this.MovementContext.Rotation.x - this.MovementContext.HandsToBodyAngle + 35f));
		}
		this.MovementContext.AlignToSurface(deltaTime, null);
		if (this.Int_1 != 0 && Mathf.Abs(this.MovementContext.SmoothedTilt) < ProneIdleStateClass.Float_1)
		{
			this.MovementContext.Step = this.Int_1;
		}
	}

	// Token: 0x06008C51 RID: 35921 RVA: 0x001D5E06 File Offset: 0x001D4006
	public override void Move(Vector2 direction)
	{
		if (this.MovementContext.CanMoveInProne)
		{
			base.Move(direction);
		}
	}

	// Token: 0x040073E4 RID: 29668
	[NonSerialized]
	public static float Float_1 = 0.1f;

	// Token: 0x040073E5 RID: 29669
	[NonSerialized]
	public float Float_2;

	// Token: 0x040073E6 RID: 29670
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040073E7 RID: 29671
	[NonSerialized]
	public int Int_1;
}
