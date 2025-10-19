using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DEC RID: 3564
	[HelpURL("http://www.root-motion.com/finalikdox/html/page12.html")]
	[AddComponentMenu("Scripts/RootMotion.FinalIK/Rotation Limits/Rotation Limit Hinge")]
	public class RotationLimitHinge : RotationLimit
	{
		// Token: 0x06006E8B RID: 28299 RVA: 0x001C1AE9 File Offset: 0x001BFCE9
		[ContextMenu("User Manual")]
		public void method_0()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/page12.html");
		}

		// Token: 0x06006E8C RID: 28300 RVA: 0x001C1AF5 File Offset: 0x001BFCF5
		[ContextMenu("Scrpt Reference")]
		public void method_1()
		{
			Application.OpenURL("http://www.root-motion.com/finalikdox/html/class_root_motion_1_1_final_i_k_1_1_rotation_limit_hinge.html");
		}

		// Token: 0x06006E8D RID: 28301 RVA: 0x001C1B01 File Offset: 0x001BFD01
		[ContextMenu("Support Group")]
		public void method_2()
		{
			Application.OpenURL("https://groups.google.com/forum/#!forum/final-ik");
		}

		// Token: 0x06006E8E RID: 28302 RVA: 0x001C1B0D File Offset: 0x001BFD0D
		[ContextMenu("Asset Store Thread")]
		public void method_3()
		{
			Application.OpenURL("http://forum.unity3d.com/threads/final-ik-full-body-ik-aim-look-at-fabrik-ccd-ik-1-0-released.222685/");
		}

		// Token: 0x06006E8F RID: 28303 RVA: 0x001C1B19 File Offset: 0x001BFD19
		public override Quaternion LimitRotation(Quaternion rotation)
		{
			this.quaternion_0 = this.method_4(rotation);
			return this.quaternion_0;
		}

		// Token: 0x06006E90 RID: 28304 RVA: 0x00443840 File Offset: 0x00441A40
		public Quaternion method_4(Quaternion rotation)
		{
			if (this.min == 0f && this.max == 0f && this.useLimits)
			{
				return Quaternion.AngleAxis(0f, this.axis);
			}
			Quaternion quaternion = RotationLimit.Limit1DOF(rotation, this.axis);
			if (!this.useLimits)
			{
				return quaternion;
			}
			Quaternion quaternion2 = quaternion * Quaternion.Inverse(this.quaternion_0);
			float num = Quaternion.Angle(Quaternion.identity, quaternion2);
			Vector3 vector = new Vector3(this.axis.z, this.axis.x, this.axis.y);
			Vector3 rhs = Vector3.Cross(vector, this.axis);
			if (Vector3.Dot(quaternion2 * vector, rhs) > 0f)
			{
				num = -num;
			}
			this.float_0 = Mathf.Clamp(this.float_0 + num, this.min, this.max);
			return Quaternion.AngleAxis(this.float_0, this.axis);
		}

		// Token: 0x04006095 RID: 24725
		public bool useLimits = true;

		// Token: 0x04006096 RID: 24726
		public float min = -45f;

		// Token: 0x04006097 RID: 24727
		public float max = 90f;

		// Token: 0x04006098 RID: 24728
		[HideInInspector]
		public float zeroAxisDisplayOffset;

		// Token: 0x04006099 RID: 24729
		private Quaternion quaternion_0 = Quaternion.identity;

		// Token: 0x0400609A RID: 24730
		private float float_0;
	}
}
