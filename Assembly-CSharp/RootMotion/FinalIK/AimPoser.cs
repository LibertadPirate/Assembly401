using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DEF RID: 3567
	public class AimPoser : MonoBehaviour
	{
		// Token: 0x06006EAA RID: 28330 RVA: 0x00444068 File Offset: 0x00442268
		public AimPoser.Pose GetPose(Vector3 localDirection)
		{
			if (this.poses.Length == 0)
			{
				return null;
			}
			for (int i = 0; i < this.poses.Length - 1; i++)
			{
				if (this.poses[i].IsInDirection(localDirection))
				{
					return this.poses[i];
				}
			}
			return this.poses[this.poses.Length - 1];
		}

		// Token: 0x06006EAB RID: 28331 RVA: 0x004440C0 File Offset: 0x004422C0
		public void SetPoseActive(AimPoser.Pose pose)
		{
			for (int i = 0; i < this.poses.Length; i++)
			{
				this.poses[i].SetAngleBuffer((this.poses[i] == pose) ? this.angleBuffer : 0f);
			}
		}

		// Token: 0x040060A2 RID: 24738
		public float angleBuffer = 5f;

		// Token: 0x040060A3 RID: 24739
		public AimPoser.Pose[] poses = new AimPoser.Pose[0];

		// Token: 0x020027C6 RID: 10182
		[Serializable]
		public class Pose
		{
			// Token: 0x06011DB0 RID: 73136 RVA: 0x00675AF4 File Offset: 0x00673CF4
			public bool IsInDirection(Vector3 d)
			{
				if (this.direction == Vector3.zero)
				{
					return false;
				}
				if (this.yaw <= 0f || this.pitch <= 0f)
				{
					return false;
				}
				if (this.yaw < 180f)
				{
					Vector3 forward = new Vector3(this.direction.x, 0f, this.direction.z);
					if (forward == Vector3.zero)
					{
						forward = Vector3.forward;
					}
					if (Vector3.Angle(new Vector3(d.x, 0f, d.z), forward) > this.yaw + this.AngleBuffer)
					{
						return false;
					}
				}
				if (this.pitch >= 180f)
				{
					return true;
				}
				float num = Vector3.Angle(Vector3.up, this.direction);
				return Mathf.Abs(Vector3.Angle(Vector3.up, d) - num) < this.pitch + this.AngleBuffer;
			}

			// Token: 0x06011DB1 RID: 73137 RVA: 0x0023A13C File Offset: 0x0023833C
			public void SetAngleBuffer(float value)
			{
				this.AngleBuffer = value;
			}

			// Token: 0x0400E68D RID: 59021
			public bool visualize = true;

			// Token: 0x0400E68E RID: 59022
			public string name;

			// Token: 0x0400E68F RID: 59023
			public Vector3 direction;

			// Token: 0x0400E690 RID: 59024
			public float yaw = 75f;

			// Token: 0x0400E691 RID: 59025
			public float pitch = 45f;

			// Token: 0x0400E692 RID: 59026
			[NonSerialized]
			public float AngleBuffer;
		}
	}
}
