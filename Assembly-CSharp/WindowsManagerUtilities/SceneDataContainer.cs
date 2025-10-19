using System;
using System.Collections.Generic;
using UnityEngine;

namespace WindowsManagerUtilities
{
	// Token: 0x0200097E RID: 2430
	[CreateAssetMenu(menuName = "Windows Manager/Scene Data Container")]
	public class SceneDataContainer : ScriptableObject
	{
		// Token: 0x0400462F RID: 17967
		[SerializeField]
		public List<int> _verticesInstances = new List<int>();

		// Token: 0x04004630 RID: 17968
		[SerializeField]
		public List<int> _verticesLocalOffsets = new List<int>();

		// Token: 0x04004631 RID: 17969
		[SerializeField]
		public List<MeshOffsets> _meshesOffsetsList = new List<MeshOffsets>();

		// Token: 0x04004632 RID: 17970
		[SerializeField]
		public List<int> _meshesVerticesCount = new List<int>();

		// Token: 0x04004633 RID: 17971
		[SerializeField]
		public List<int> _instanceIdToStartVertexId = new List<int>();
	}
}
