using System;
using UnityEngine;

namespace RootMotion
{
	// Token: 0x02000D97 RID: 3479
	[Serializable]
	public class BipedLimbOrientations
	{
		// Token: 0x06006ADC RID: 27356 RVA: 0x001BF3DA File Offset: 0x001BD5DA
		public BipedLimbOrientations(BipedLimbOrientations.LimbOrientation leftArm, BipedLimbOrientations.LimbOrientation rightArm, BipedLimbOrientations.LimbOrientation leftLeg, BipedLimbOrientations.LimbOrientation rightLeg)
		{
			this.leftArm = leftArm;
			this.rightArm = rightArm;
			this.leftLeg = leftLeg;
			this.rightLeg = rightLeg;
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06006ADD RID: 27357 RVA: 0x0042F0BC File Offset: 0x0042D2BC
		public static BipedLimbOrientations UMA
		{
			get
			{
				return new BipedLimbOrientations(new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.forward), new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.back), new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.down), new BipedLimbOrientations.LimbOrientation(Vector3.forward, Vector3.forward, Vector3.down));
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06006ADE RID: 27358 RVA: 0x0042F120 File Offset: 0x0042D320
		public static BipedLimbOrientations MaxBiped
		{
			get
			{
				return new BipedLimbOrientations(new BipedLimbOrientations.LimbOrientation(Vector3.down, Vector3.down, Vector3.down), new BipedLimbOrientations.LimbOrientation(Vector3.down, Vector3.down, Vector3.up), new BipedLimbOrientations.LimbOrientation(Vector3.up, Vector3.up, Vector3.back), new BipedLimbOrientations.LimbOrientation(Vector3.up, Vector3.up, Vector3.back));
			}
		}

		// Token: 0x04005DC4 RID: 24004
		public BipedLimbOrientations.LimbOrientation leftArm;

		// Token: 0x04005DC5 RID: 24005
		public BipedLimbOrientations.LimbOrientation rightArm;

		// Token: 0x04005DC6 RID: 24006
		public BipedLimbOrientations.LimbOrientation leftLeg;

		// Token: 0x04005DC7 RID: 24007
		public BipedLimbOrientations.LimbOrientation rightLeg;

		// Token: 0x02002798 RID: 10136
		[Serializable]
		public class LimbOrientation
		{
			// Token: 0x06011CF9 RID: 72953 RVA: 0x00239711 File Offset: 0x00237911
			public LimbOrientation(Vector3 upperBoneForwardAxis, Vector3 lowerBoneForwardAxis, Vector3 lastBoneLeftAxis)
			{
				this.upperBoneForwardAxis = upperBoneForwardAxis;
				this.lowerBoneForwardAxis = lowerBoneForwardAxis;
				this.lastBoneLeftAxis = lastBoneLeftAxis;
			}

			// Token: 0x0400E5C1 RID: 58817
			public Vector3 upperBoneForwardAxis;

			// Token: 0x0400E5C2 RID: 58818
			public Vector3 lowerBoneForwardAxis;

			// Token: 0x0400E5C3 RID: 58819
			public Vector3 lastBoneLeftAxis;
		}
	}
}
