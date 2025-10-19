using System;
using UnityEngine;

namespace EFT.WeaponMounting
{
	// Token: 0x020015DB RID: 5595
	public interface IMountingMovementSettings
	{
		// Token: 0x17001B28 RID: 6952
		// (get) Token: 0x0600B0E4 RID: 45284
		// (set) Token: 0x0600B0E5 RID: 45285
		float MaxVerticalMountAngle { get; set; }

		// Token: 0x17001B29 RID: 6953
		// (get) Token: 0x0600B0E6 RID: 45286
		// (set) Token: 0x0600B0E7 RID: 45287
		Vector2 PitchLimitVertical { get; set; }

		// Token: 0x17001B2A RID: 6954
		// (get) Token: 0x0600B0E8 RID: 45288
		// (set) Token: 0x0600B0E9 RID: 45289
		Vector2 PitchLimitHorizontal { get; set; }

		// Token: 0x17001B2B RID: 6955
		// (get) Token: 0x0600B0EA RID: 45290
		// (set) Token: 0x0600B0EB RID: 45291
		Vector2 PitchLimitHorizontalBipod { get; set; }

		// Token: 0x17001B2C RID: 6956
		// (get) Token: 0x0600B0EC RID: 45292
		// (set) Token: 0x0600B0ED RID: 45293
		float MaxApproachTime { get; set; }

		// Token: 0x17001B2D RID: 6957
		// (get) Token: 0x0600B0EE RID: 45294
		// (set) Token: 0x0600B0EF RID: 45295
		float MinApproachTime { get; set; }

		// Token: 0x17001B2E RID: 6958
		// (get) Token: 0x0600B0F0 RID: 45296
		// (set) Token: 0x0600B0F1 RID: 45297
		float ExitTime { get; set; }

		// Token: 0x17001B2F RID: 6959
		// (get) Token: 0x0600B0F2 RID: 45298
		// (set) Token: 0x0600B0F3 RID: 45299
		float RotationSpeedClamp { get; set; }

		// Token: 0x17001B30 RID: 6960
		// (get) Token: 0x0600B0F4 RID: 45300
		// (set) Token: 0x0600B0F5 RID: 45301
		float SensitivityMultiplier { get; set; }

		// Token: 0x17001B31 RID: 6961
		// (get) Token: 0x0600B0F6 RID: 45302
		float TiltPositionOffset { get; }

		// Token: 0x17001B32 RID: 6962
		// (get) Token: 0x0600B0F7 RID: 45303
		// (set) Token: 0x0600B0F8 RID: 45304
		float ApproachTimeDeltaAngleModifier { get; set; }

		// Token: 0x17001B33 RID: 6963
		// (get) Token: 0x0600B0F9 RID: 45305
		// (set) Token: 0x0600B0FA RID: 45306
		float MaxPitchLimitExcess { get; set; }

		// Token: 0x17001B34 RID: 6964
		// (get) Token: 0x0600B0FB RID: 45307
		// (set) Token: 0x0600B0FC RID: 45308
		float MaxYawLimitExcess { get; set; }

		// Token: 0x17001B35 RID: 6965
		// (get) Token: 0x0600B0FD RID: 45309
		// (set) Token: 0x0600B0FE RID: 45310
		float MountingCameraSpeed { get; set; }

		// Token: 0x17001B36 RID: 6966
		// (get) Token: 0x0600B0FF RID: 45311
		// (set) Token: 0x0600B100 RID: 45312
		float MountingSwayFactorModifier { get; set; }
	}
}
