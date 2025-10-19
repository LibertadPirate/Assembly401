using System;
using EFT;
using UnityEngine;

// Token: 0x02001152 RID: 4434
public class PlantStateClass : MovementState
{
	// Token: 0x06008C2E RID: 35886 RVA: 0x001D5CA1 File Offset: 0x001D3EA1
	public PlantStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C2F RID: 35887 RVA: 0x0049F16C File Offset: 0x0049D36C
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		Vector2 yawLimit = new Vector2(this.MovementContext.Rotation.x - 7.5f, this.MovementContext.Rotation.x + 7.5f);
		Vector2 pitchLimit = new Vector2(this.MovementContext.Rotation.y - 10f, this.MovementContext.Rotation.y + 3f);
		this.Float_1 = this.MovementContext.PoseLevel;
		this.MovementContext.SetTilt(0f, false);
		this.MovementContext.SetRotationLimit(yawLimit, pitchLimit);
		if (!this.PlantMultitool)
		{
			this.MovementContext.SetPoseLevel(0f, false);
		}
		this.MovementContext.SetPatrol(true);
		this.Float_0 = Time.realtimeSinceStartup;
	}

	// Token: 0x06008C30 RID: 35888 RVA: 0x0049F248 File Offset: 0x0049D448
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		if (!this.PlantMultitool)
		{
			this.MovementContext.SetPoseLevel(this.Float_1, false);
		}
		this.MovementContext.SetPatrol(false);
	}

	// Token: 0x06008C31 RID: 35889 RVA: 0x0049F298 File Offset: 0x0049D498
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
		if (Time.realtimeSinceStartup - this.Float_0 <= this.PlantTime)
		{
			return;
		}
		if (this.MovementContext.PlantAction != null)
		{
			this.MovementContext.PlantAction(true);
			this.MovementContext.PlantAction = null;
		}
		this.MovementContext.ExitOverridenState();
	}

	// Token: 0x06008C32 RID: 35890 RVA: 0x001D5CAA File Offset: 0x001D3EAA
	public override void ChangePose(float poseDelta)
	{
	}

	// Token: 0x06008C33 RID: 35891 RVA: 0x001D5CAC File Offset: 0x001D3EAC
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06008C34 RID: 35892 RVA: 0x001D5CAE File Offset: 0x001D3EAE
	public override void Pickup(bool enabled, Action action)
	{
	}

	// Token: 0x06008C35 RID: 35893 RVA: 0x001D5CB0 File Offset: 0x001D3EB0
	public override void Examine(bool enabled, Action action)
	{
	}

	// Token: 0x06008C36 RID: 35894 RVA: 0x001D5CB2 File Offset: 0x001D3EB2
	public override void Plant(bool enabled, bool multitool, float plantTime, Action<bool> action)
	{
		this.MovementContext.ExitOverridenState();
	}

	// Token: 0x06008C37 RID: 35895 RVA: 0x001D5CBF File Offset: 0x001D3EBF
	public override void Cancel()
	{
		if (this.MovementContext.PlantAction == null)
		{
			return;
		}
		this.MovementContext.PlantAction(false);
		this.MovementContext.PlantAction = null;
		this.MovementContext.ExitOverridenState();
	}

	// Token: 0x040073DC RID: 29660
	[NonSerialized]
	public float Float_0;

	// Token: 0x040073DD RID: 29661
	[NonSerialized]
	public float Float_1;
}
