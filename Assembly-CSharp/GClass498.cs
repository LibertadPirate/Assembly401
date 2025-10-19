using System;
using EFT;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020003EA RID: 1002
public class GClass498 : BotSteering
{
	// Token: 0x060020AD RID: 8365 RVA: 0x0018CA5C File Offset: 0x0018AC5C
	public GClass498([NotNull] BotOwner owner) : base(owner)
	{
	}

	// Token: 0x060020AE RID: 8366 RVA: 0x002F8190 File Offset: 0x002F6390
	public override void SetXAngle(float degPerSec)
	{
		if (this.BlockSteering)
		{
			return;
		}
		if (this.BotOwner_0.HasPathAndNotComplete)
		{
			Vector3.Angle(this.BotOwner_0.Mover.DirCurPoint, this.LookDirection_1);
		}
		float target;
		if (this.BotOwner_0.LookedTransform != null)
		{
			Vector3 normalized = (this.BotOwner_0.LookedTransform.position - this.BotOwner_0.WeaponRoot.position).normalized;
			target = 57.29578f * Mathf.Atan2(normalized.x, normalized.z);
		}
		else
		{
			target = 57.29578f * Mathf.Atan2(this.LookDirection_1.x, this.LookDirection_1.z);
		}
		float num = Mathf.DeltaAngle(this.Player.Rotation.x, target);
		if (this.BotOwner_0.BotLay.IsLay && num > this.BotOwner_0.Settings.FileSettings.Look.ANGLE_FOR_GETUP)
		{
			this.BotOwner_0.BotLay.GetUp(true);
		}
		float num2 = 180f;
		float num3;
		if (num > 0f)
		{
			num3 = Mathf.Clamp(num, 0f, num2);
		}
		else
		{
			num3 = Mathf.Clamp(num, -num2, 0f);
		}
		this.BotOwner_0.AimingManager.CurrentAiming.RotateX(num3);
		this.Player.Rotate(new Vector2(num3, 0f), true);
	}

	// Token: 0x060020AF RID: 8367 RVA: 0x0018CA65 File Offset: 0x0018AC65
	public override bool CanSteerToMovingDirection()
	{
		return true;
	}
}
