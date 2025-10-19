using System;
using EFT;
using UnityEngine;

// Token: 0x02001149 RID: 4425
public class LootingStateClass : MovementState
{
	// Token: 0x06008A08 RID: 35336 RVA: 0x001D4285 File Offset: 0x001D2485
	public LootingStateClass(MovementContext movementContext) : base(movementContext)
	{
	}

	// Token: 0x06008A09 RID: 35337 RVA: 0x0049864C File Offset: 0x0049684C
	public override void Enter(bool isFromSameState)
	{
		base.Enter(isFromSameState);
		if (!isFromSameState)
		{
			Vector2 yawLimit = new Vector2(this.MovementContext.Yaw - 15f, this.MovementContext.Yaw + 15f);
			Vector2 pitchLimit = new Vector2(this.MovementContext.Pitch - 15f, this.MovementContext.Pitch + 3f);
			this.MovementContext.SetRotationLimit(yawLimit, pitchLimit);
		}
		this.MovementContext.SetTilt(0f, false);
	}

	// Token: 0x06008A0A RID: 35338 RVA: 0x001D428E File Offset: 0x001D248E
	public override void Exit(bool toSameState)
	{
		if (!toSameState)
		{
			this.MovementContext.SetRotationLimit(Player.PlayerMovementConstantsClass.FULL_YAW_RANGE, Player.PlayerMovementConstantsClass.STAND_POSE_ROTATION_PITCH_RANGE);
		}
		base.Exit(toSameState);
	}

	// Token: 0x06008A0B RID: 35339 RVA: 0x001D42AF File Offset: 0x001D24AF
	public override void SetTilt(float tilt)
	{
	}

	// Token: 0x06008A0C RID: 35340 RVA: 0x001D42B1 File Offset: 0x001D24B1
	public override void Loot(bool enabled)
	{
		this.MovementContext.PlayerAnimatorEnableLoot(enabled);
	}
}
