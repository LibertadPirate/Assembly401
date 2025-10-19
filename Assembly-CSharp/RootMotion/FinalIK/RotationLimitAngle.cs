using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DEB RID: 3563
	[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Angle")]
	public class RotationLimitAngle : RotationLimit
	{
		// Token: 0x06006E84 RID: 28292 RVA: 0x001C1A7B File Offset: 0x001BFC7B
		[ContextMenu("User Manual")]
		public void method_0()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page12.html");
		}

		// Token: 0x06006E85 RID: 28293 RVA: 0x001C1A87 File Offset: 0x001BFC87
		[ContextMenu("Scrpt Reference")]
		public void method_1()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_angle.html");
		}

		// Token: 0x06006E86 RID: 28294 RVA: 0x001C1A93 File Offset: 0x001BFC93
		[ContextMenu("Support Group")]
		public void method_2()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006E87 RID: 28295 RVA: 0x001C1A9F File Offset: 0x001BFC9F
		[ContextMenu("Asset Store Thread")]
		public void method_3()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006E88 RID: 28296 RVA: 0x001C1AAB File Offset: 0x001BFCAB
		public override Quaternion LimitRotation(Quaternion rotation)
		{
			return RotationLimit.LimitTwist(this.method_4(rotation), this.axis, base.secondaryAxis, this.twistLimit);
		}

		// Token: 0x06006E89 RID: 28297 RVA: 0x004437BC File Offset: 0x004419BC
		public Quaternion method_4(Quaternion rotation)
		{
			if (this.axis == Vector3.zero)
			{
				return rotation;
			}
			if (rotation == Quaternion.identity)
			{
				return rotation;
			}
			if (this.limit >= 180f)
			{
				return rotation;
			}
			Vector3 vector = rotation * this.axis;
			Quaternion to = Quaternion.FromToRotation(this.axis, vector);
			Quaternion rotation2 = Quaternion.RotateTowards(Quaternion.identity, to, this.limit);
			return Quaternion.FromToRotation(vector, rotation2 * this.axis) * rotation;
		}

		// Token: 0x04006093 RID: 24723
		[Range(0f, 180f)]
		public float limit = 45f;

		// Token: 0x04006094 RID: 24724
		[Range(0f, 180f)]
		public float twistLimit = 180f;
	}
}
