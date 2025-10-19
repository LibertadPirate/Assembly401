using System;
using Newtonsoft.Json;
using UnityEngine;

namespace EFT.WeaponMounting
{
	// Token: 0x020015DA RID: 5594
	[Serializable]
	public class MountingMovementSettings : IMountingMovementSettings
	{
		// Token: 0x17001B19 RID: 6937
		// (get) Token: 0x0600B0C6 RID: 45254 RVA: 0x001EDA63 File Offset: 0x001EBC63
		// (set) Token: 0x0600B0C7 RID: 45255 RVA: 0x001EDA6B File Offset: 0x001EBC6B
		[JsonProperty("MaxVerticalMountAngle")]
		public float MaxVerticalMountAngle { get; set; } = 20f;

		// Token: 0x17001B1A RID: 6938
		// (get) Token: 0x0600B0C8 RID: 45256 RVA: 0x001EDA74 File Offset: 0x001EBC74
		// (set) Token: 0x0600B0C9 RID: 45257 RVA: 0x001EDA7C File Offset: 0x001EBC7C
		[JsonProperty("PitchLimitVertical")]
		public Vector2 PitchLimitVertical { get; set; } = new Vector2(-15f, 15f);

		// Token: 0x17001B1B RID: 6939
		// (get) Token: 0x0600B0CA RID: 45258 RVA: 0x001EDA85 File Offset: 0x001EBC85
		// (set) Token: 0x0600B0CB RID: 45259 RVA: 0x001EDA8D File Offset: 0x001EBC8D
		[JsonProperty("PitchLimitHorizontal")]
		public Vector2 PitchLimitHorizontal { get; set; } = new Vector2(-15f, 15f);

		// Token: 0x17001B1C RID: 6940
		// (get) Token: 0x0600B0CC RID: 45260 RVA: 0x001EDA96 File Offset: 0x001EBC96
		// (set) Token: 0x0600B0CD RID: 45261 RVA: 0x001EDA9E File Offset: 0x001EBC9E
		[JsonProperty("PitchLimitHorizontalBipod")]
		public Vector2 PitchLimitHorizontalBipod { get; set; } = new Vector2(-20f, 20f);

		// Token: 0x17001B1D RID: 6941
		// (get) Token: 0x0600B0CE RID: 45262 RVA: 0x001EDAA7 File Offset: 0x001EBCA7
		// (set) Token: 0x0600B0CF RID: 45263 RVA: 0x001EDAAF File Offset: 0x001EBCAF
		[JsonProperty("MaxApproachTime")]
		public float MaxApproachTime { get; set; } = 1f;

		// Token: 0x17001B1E RID: 6942
		// (get) Token: 0x0600B0D0 RID: 45264 RVA: 0x001EDAB8 File Offset: 0x001EBCB8
		// (set) Token: 0x0600B0D1 RID: 45265 RVA: 0x001EDAC0 File Offset: 0x001EBCC0
		[JsonProperty("MinApproachTime")]
		public float MinApproachTime { get; set; } = 0.2f;

		// Token: 0x17001B1F RID: 6943
		// (get) Token: 0x0600B0D2 RID: 45266 RVA: 0x001EDAC9 File Offset: 0x001EBCC9
		// (set) Token: 0x0600B0D3 RID: 45267 RVA: 0x001EDAD1 File Offset: 0x001EBCD1
		[JsonProperty("ExitTime")]
		public float ExitTime { get; set; } = 0.2f;

		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x0600B0D4 RID: 45268 RVA: 0x001EDADA File Offset: 0x001EBCDA
		// (set) Token: 0x0600B0D5 RID: 45269 RVA: 0x001EDAE2 File Offset: 0x001EBCE2
		[JsonProperty("RotationSpeedClamp")]
		public float RotationSpeedClamp { get; set; } = 1f;

		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x0600B0D6 RID: 45270 RVA: 0x001EDAEB File Offset: 0x001EBCEB
		// (set) Token: 0x0600B0D7 RID: 45271 RVA: 0x001EDAF3 File Offset: 0x001EBCF3
		[JsonProperty("SensitivityMultiplier")]
		public float SensitivityMultiplier { get; set; } = 0.75f;

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x0600B0D8 RID: 45272 RVA: 0x001EDAFC File Offset: 0x001EBCFC
		// (set) Token: 0x0600B0D9 RID: 45273 RVA: 0x001EDB04 File Offset: 0x001EBD04
		[JsonProperty("ApproachTimeDeltaAngleModifier")]
		public float ApproachTimeDeltaAngleModifier { get; set; } = 0.01f;

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x0600B0DA RID: 45274 RVA: 0x001EDB0D File Offset: 0x001EBD0D
		// (set) Token: 0x0600B0DB RID: 45275 RVA: 0x001EDB15 File Offset: 0x001EBD15
		[JsonProperty("MaxPitchLimitExcess")]
		public float MaxPitchLimitExcess { get; set; } = 10f;

		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x0600B0DC RID: 45276 RVA: 0x001EDB1E File Offset: 0x001EBD1E
		// (set) Token: 0x0600B0DD RID: 45277 RVA: 0x001EDB26 File Offset: 0x001EBD26
		[JsonProperty("MaxYawLimitExcess")]
		public float MaxYawLimitExcess { get; set; } = 25f;

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x0600B0DE RID: 45278 RVA: 0x001EDB2F File Offset: 0x001EBD2F
		// (set) Token: 0x0600B0DF RID: 45279 RVA: 0x001EDB37 File Offset: 0x001EBD37
		[JsonProperty("MountingCameraSpeed")]
		public float MountingCameraSpeed { get; set; } = 24f;

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x0600B0E0 RID: 45280 RVA: 0x001EDB40 File Offset: 0x001EBD40
		// (set) Token: 0x0600B0E1 RID: 45281 RVA: 0x001EDB48 File Offset: 0x001EBD48
		[JsonProperty("MountingSwayFactorModifier")]
		public float MountingSwayFactorModifier { get; set; } = 0.15f;

		// Token: 0x17001B27 RID: 6951
		// (get) Token: 0x0600B0E2 RID: 45282 RVA: 0x001EDB51 File Offset: 0x001EBD51
		public float TiltPositionOffset
		{
			get
			{
				return 0.25f;
			}
		}

		// Token: 0x04008F3A RID: 36666
		public const float TILT_POSITION_OFFSET = 0.25f;
	}
}
