using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DEE RID: 3566
	[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Spline")]
	public class RotationLimitSpline : RotationLimit
	{
		// Token: 0x06006EA2 RID: 28322 RVA: 0x001C1C36 File Offset: 0x001BFE36
		[ContextMenu("User Manual")]
		public void method_0()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page12.html");
		}

		// Token: 0x06006EA3 RID: 28323 RVA: 0x001C1C42 File Offset: 0x001BFE42
		[ContextMenu("Scrpt Reference")]
		public void method_1()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_spline.html");
		}

		// Token: 0x06006EA4 RID: 28324 RVA: 0x001C1C4E File Offset: 0x001BFE4E
		[ContextMenu("Support Group")]
		public void method_2()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006EA5 RID: 28325 RVA: 0x001C1C5A File Offset: 0x001BFE5A
		[ContextMenu("Asset Store Thread")]
		public void method_3()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006EA6 RID: 28326 RVA: 0x001C1C66 File Offset: 0x001BFE66
		public void SetSpline(Keyframe[] keyframes)
		{
			this.spline.keys = keyframes;
		}

		// Token: 0x06006EA7 RID: 28327 RVA: 0x001C1C74 File Offset: 0x001BFE74
		public override Quaternion LimitRotation(Quaternion rotation)
		{
			return RotationLimit.LimitTwist(this.LimitSwing(rotation), this.axis, base.secondaryAxis, this.twistLimit);
		}

		// Token: 0x06006EA8 RID: 28328 RVA: 0x00443FB4 File Offset: 0x004421B4
		public Quaternion LimitSwing(Quaternion rotation)
		{
			if (this.axis == Vector3.zero)
			{
				return rotation;
			}
			if (rotation == Quaternion.identity)
			{
				return rotation;
			}
			Vector3 vector = rotation * this.axis;
			float num = RotationLimit.GetOrthogonalAngle(vector, base.secondaryAxis, this.axis);
			if (Vector3.Dot(vector, base.crossAxis) < 0f)
			{
				num = 180f + (180f - num);
			}
			float maxDegreesDelta = this.spline.Evaluate(num);
			Quaternion to = Quaternion.FromToRotation(this.axis, vector);
			Quaternion rotation2 = Quaternion.RotateTowards(Quaternion.identity, to, maxDegreesDelta);
			return Quaternion.FromToRotation(vector, rotation2 * this.axis) * rotation;
		}

		// Token: 0x040060A0 RID: 24736
		[Range(0f, 180f)]
		public float twistLimit = 180f;

		// Token: 0x040060A1 RID: 24737
		[SerializeField]
		[HideInInspector]
		public AnimationCurve spline;
	}
}
