using System;
using EFT;

// Token: 0x0200064A RID: 1610
public abstract class GClass784
{
	// Token: 0x06003663 RID: 13923 RVA: 0x0019AEBF File Offset: 0x001990BF
	public static bool IsProne(this PlayerSpiritBones.PoseType poseType)
	{
		return poseType == PlayerSpiritBones.PoseType.Prone || poseType == PlayerSpiritBones.PoseType.ProneSideStepLeft || poseType == PlayerSpiritBones.PoseType.ProneSideStepRight || poseType == PlayerSpiritBones.PoseType.ProneTiltLeft || poseType == PlayerSpiritBones.PoseType.ProneTiltRight;
	}

	// Token: 0x06003664 RID: 13924 RVA: 0x0019AEDA File Offset: 0x001990DA
	public static bool IsTilt(this PlayerSpiritBones.PoseType poseType)
	{
		return poseType == PlayerSpiritBones.PoseType.TiltLeft || poseType == PlayerSpiritBones.PoseType.TiltRight || poseType == PlayerSpiritBones.PoseType.CrouchTiltLeft || poseType == PlayerSpiritBones.PoseType.CrouchTiltRight || poseType == PlayerSpiritBones.PoseType.ProneTiltLeft || poseType == PlayerSpiritBones.PoseType.ProneTiltRight;
	}

	// Token: 0x06003665 RID: 13925 RVA: 0x0019AEFA File Offset: 0x001990FA
	public static bool IsTiltRight(this PlayerSpiritBones.PoseType poseType)
	{
		return poseType == PlayerSpiritBones.PoseType.TiltRight || poseType == PlayerSpiritBones.PoseType.CrouchTiltRight || poseType == PlayerSpiritBones.PoseType.ProneTiltRight;
	}
}
