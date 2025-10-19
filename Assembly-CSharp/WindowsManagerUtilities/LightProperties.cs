using System;
using UnityEngine;

namespace WindowsManagerUtilities
{
	// Token: 0x02000985 RID: 2437
	[Serializable]
	public struct LightProperties
	{
		// Token: 0x040046A7 RID: 18087
		public Vector4 pos;

		// Token: 0x040046A8 RID: 18088
		public Vector3 dir;

		// Token: 0x040046A9 RID: 18089
		public Vector3 color;

		// Token: 0x040046AA RID: 18090
		public Matrix4x4 worldToLight;
	}
}
