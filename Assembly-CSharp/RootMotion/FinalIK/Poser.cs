using System;
using UnityEngine;

namespace RootMotion.FinalIK
{
	// Token: 0x02000DE8 RID: 3560
	public abstract class Poser : MonoBehaviour
	{
		// Token: 0x06006E60 RID: 28256
		public abstract void AutoMapping();

		// Token: 0x06006E61 RID: 28257
		public abstract void StoreDefaultState();

		// Token: 0x06006E62 RID: 28258
		public abstract void FixTransforms();

		// Token: 0x06006E63 RID: 28259 RVA: 0x001C1847 File Offset: 0x001BFA47
		public Poser()
		{
		}

		// Token: 0x0400607A RID: 24698
		public Transform poseRoot;

		// Token: 0x0400607B RID: 24699
		[Range(0f, 1f)]
		public float weight = 1f;

		// Token: 0x0400607C RID: 24700
		[Range(0f, 1f)]
		public float localRotationWeight = 1f;

		// Token: 0x0400607D RID: 24701
		[Range(0f, 1f)]
		public float localPositionWeight;

		// Token: 0x0400607E RID: 24702
		public bool fixTransforms = true;
	}
}
