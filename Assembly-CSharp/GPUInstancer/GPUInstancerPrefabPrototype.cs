using System;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C4E RID: 3150
	[Serializable]
	public class GPUInstancerPrefabPrototype : GPUInstancerPrototype
	{
		// Token: 0x040056DB RID: 22235
		public bool enableRuntimeModifications;

		// Token: 0x040056DC RID: 22236
		public bool startWithRigidBody;

		// Token: 0x040056DD RID: 22237
		public bool addRemoveInstancesAtRuntime;

		// Token: 0x040056DE RID: 22238
		public int extraBufferSize;

		// Token: 0x040056DF RID: 22239
		public bool addRuntimeHandlerScript;

		// Token: 0x040056E0 RID: 22240
		public bool hasRigidBody;

		// Token: 0x040056E1 RID: 22241
		public GPUInstancerPrefabPrototype.RigidbodyData rigidbodyData;

		// Token: 0x040056E2 RID: 22242
		public bool meshRenderersDisabled;

		// Token: 0x040056E3 RID: 22243
		public bool isTransformsSerialized;

		// Token: 0x040056E4 RID: 22244
		public TextAsset serializedTransformData;

		// Token: 0x040056E5 RID: 22245
		public int serializedTransformDataCount;

		// Token: 0x02002735 RID: 10037
		[Serializable]
		public class RigidbodyData
		{
			// Token: 0x0400E3CB RID: 58315
			public bool useGravity;

			// Token: 0x0400E3CC RID: 58316
			public float angularDrag;

			// Token: 0x0400E3CD RID: 58317
			public float mass;

			// Token: 0x0400E3CE RID: 58318
			public RigidbodyConstraints constraints;

			// Token: 0x0400E3CF RID: 58319
			public float drag;

			// Token: 0x0400E3D0 RID: 58320
			public bool isKinematic;

			// Token: 0x0400E3D1 RID: 58321
			public RigidbodyInterpolation interpolation;
		}
	}
}
