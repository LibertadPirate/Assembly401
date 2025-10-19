using System;
using UnityEngine;

namespace PlayerIcons
{
	// Token: 0x020009E3 RID: 2531
	[Serializable]
	public class MeshMaterialSetting
	{
		// Token: 0x04004926 RID: 18726
		public MeshType meshType;

		// Token: 0x04004927 RID: 18727
		public bool isChanged;

		// Token: 0x04004928 RID: 18728
		[Range(0.01f, 10f)]
		public float specularityMesh;

		// Token: 0x04004929 RID: 18729
		[Range(0.01f, 10f)]
		public float glossnessMesh;
	}
}
