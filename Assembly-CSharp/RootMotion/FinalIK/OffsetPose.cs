using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DF5 RID: 3573
	public class OffsetPose : MonoBehaviour
	{
		// Token: 0x06006EC1 RID: 28353 RVA: 0x00444594 File Offset: 0x00442794
		public void Apply(IKSolverFullBodyBiped solver, float weight)
		{
			for (int i = 0; i < this.effectorLinks.Length; i++)
			{
				this.effectorLinks[i].Apply(solver, weight, solver.GetRoot().rotation);
			}
		}

		// Token: 0x06006EC2 RID: 28354 RVA: 0x004445D0 File Offset: 0x004427D0
		public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
		{
			for (int i = 0; i < this.effectorLinks.Length; i++)
			{
				this.effectorLinks[i].Apply(solver, weight, rotation);
			}
		}

		// Token: 0x040060B5 RID: 24757
		public OffsetPose.EffectorLink[] effectorLinks = new OffsetPose.EffectorLink[0];

		// Token: 0x020027CE RID: 10190
		[Serializable]
		public class EffectorLink
		{
			// Token: 0x06011DD9 RID: 73177 RVA: 0x006763B4 File Offset: 0x006745B4
			public void Apply(IKSolverFullBodyBiped solver, float weight, Quaternion rotation)
			{
				solver.GetEffector(this.effector).positionOffset += rotation * this.offset * weight;
				Vector3 vector = solver.GetRoot().position + rotation * this.pin - solver.GetEffector(this.effector).bone.position;
				Vector3 vector2 = this.pinWeight * Mathf.Abs(weight);
				solver.GetEffector(this.effector).positionOffset = new Vector3(Mathf.Lerp(solver.GetEffector(this.effector).positionOffset.x, vector.x, vector2.x), Mathf.Lerp(solver.GetEffector(this.effector).positionOffset.y, vector.y, vector2.y), Mathf.Lerp(solver.GetEffector(this.effector).positionOffset.z, vector.z, vector2.z));
			}

			// Token: 0x0400E6C7 RID: 59079
			public FullBodyBipedEffector effector;

			// Token: 0x0400E6C8 RID: 59080
			public Vector3 offset;

			// Token: 0x0400E6C9 RID: 59081
			public Vector3 pin;

			// Token: 0x0400E6CA RID: 59082
			public Vector3 pinWeight;
		}
	}
}
