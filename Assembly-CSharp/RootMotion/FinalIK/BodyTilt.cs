using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF1 RID: 3569
	public class BodyTilt : OffsetModifier
	{
		// Token: 0x06006EAF RID: 28335 RVA: 0x001C1CCE File Offset: 0x001BFECE
		public override void Start()
		{
			base.Start();
			this.vector3_0 = base.transform.forward;
		}

		// Token: 0x06006EB0 RID: 28336 RVA: 0x00444170 File Offset: 0x00442370
		public override void OnModifyOffset()
		{
			Quaternion quaternion = Quaternion.FromToRotation(this.vector3_0, base.transform.forward);
			float num = 0f;
			Vector3 zero = Vector3.zero;
			quaternion.ToAngleAxis(out num, out zero);
			if (zero.y > 0f)
			{
				num = -num;
			}
			num *= this.tiltSensitivity * 0.01f;
			num /= base.deltaTime;
			num = Mathf.Clamp(num, -1f, 1f);
			this.float_1 = Mathf.Lerp(this.float_1, num, base.deltaTime * this.tiltSpeed);
			float weight = Mathf.Abs(this.float_1) / 1f;
			if (this.float_1 < 0f)
			{
				this.poseRight.Apply(this.ik.solver, weight);
			}
			else
			{
				this.poseLeft.Apply(this.ik.solver, weight);
			}
			this.vector3_0 = base.transform.forward;
		}

		// Token: 0x040060A5 RID: 24741
		[Tooltip("Speed of tilting")]
		public float tiltSpeed = 6f;

		// Token: 0x040060A6 RID: 24742
		[Tooltip("Sensitivity of tilting")]
		public float tiltSensitivity = 0.07f;

		// Token: 0x040060A7 RID: 24743
		[Tooltip("The OffsetPose components")]
		public OffsetPose poseLeft;

		// Token: 0x040060A8 RID: 24744
		[Tooltip("The OffsetPose components")]
		public OffsetPose poseRight;

		// Token: 0x040060A9 RID: 24745
		private float float_1;

		// Token: 0x040060AA RID: 24746
		private Vector3 vector3_0;
	}
}
