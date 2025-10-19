using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001151 RID: 4433
public class PickupStateClass : MovementState
{
	// Token: 0x06008C25 RID: 35877 RVA: 0x001D5C3C File Offset: 0x001D3E3C
	public PickupStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008C26 RID: 35878 RVA: 0x0049F00C File Offset: 0x0049D20C
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		this.MovementContext.SetTilt(0f, false);
		Vector2 yawLimit = new Vector2(this.MovementContext.Rotation.x - 7.5f, this.MovementContext.Rotation.x + 7.5f);
		Vector2 pitchLimit = new Vector2(this.MovementContext.Rotation.y - 10f, this.MovementContext.Rotation.y + 3f);
		this.MovementContext.SetRotationLimit(yawLimit, pitchLimit);
		this.MovementContext.SetInteractInHands(EInteraction.TakeItem);
		this.Float_1 = this.MovementContext.PoseLevel;
		if (this.MovementContext.Pitch > 60f)
		{
			this.MovementContext.SetPoseLevel(this.MovementContext.PoseLevel / 3f, false);
		}
		this.Float_0 = Time.realtimeSinceStartup;
	}

	// Token: 0x06008C27 RID: 35879 RVA: 0x001D5C50 File Offset: 0x001D3E50
	public override void Exit(bool toSameState)
	{
		base.Exit(toSameState);
		this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		this.MovementContext.SetPoseLevel(this.Float_1, false);
	}

	// Token: 0x06008C28 RID: 35880 RVA: 0x0049F0FC File Offset: 0x0049D2FC
	public override void ManualAnimatorMoveUpdate(float deltaTime)
	{
		base.ManualAnimatorMoveUpdate(deltaTime);
		if (Time.realtimeSinceStartup - this.Float_0 > this._timeForPikupAnimation && this.MovementContext.PickupAction != null)
		{
			Action pickupAction = this.MovementContext.PickupAction;
			this.MovementContext.PickupAction = null;
			pickupAction();
		}
		if (Time.realtimeSinceStartup - this.Float_0 > 5f)
		{
			this.MovementContext.ExitOverridenState();
		}
	}

	// Token: 0x06008C29 RID: 35881 RVA: 0x001D5C81 File Offset: 0x001D3E81
	public override void ChangePose(float poseDelta)
	{
	}

	// Token: 0x06008C2A RID: 35882 RVA: 0x001D5C83 File Offset: 0x001D3E83
	public override void Rotate(Vector2 deltaRotation, bool ignoreClamp = false)
	{
	}

	// Token: 0x06008C2B RID: 35883 RVA: 0x001D5C85 File Offset: 0x001D3E85
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06008C2C RID: 35884 RVA: 0x001D5C87 File Offset: 0x001D3E87
	public override void Pickup(bool enabled, [CanBeNull] Action action)
	{
		this.MovementContext.ExitOverridenState();
	}

	// Token: 0x06008C2D RID: 35885 RVA: 0x001D5C94 File Offset: 0x001D3E94
	public override void Examine(bool enabled, [CanBeNull] Action action)
	{
		this.MovementContext.ExitOverridenState();
	}

	// Token: 0x040073D9 RID: 29657
	[SerializeField]
	public float _timeForPikupAnimation = 0.6f;

	// Token: 0x040073DA RID: 29658
	[NonSerialized]
	public float Float_0;

	// Token: 0x040073DB RID: 29659
	[NonSerialized]
	public float Float_1;
}
