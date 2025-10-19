using System;
using System.Collections.Generic;
using UnityEngine;

namespace WindowsManagerUtilities
{
	// Token: 0x0200097C RID: 2428
	[CreateAssetMenu(menuName = "Windows Manager/Geometry Buffers")]
	public class GeometryBuffers : ScriptableObject
	{
		// Token: 0x06004FC8 RID: 20424 RVA: 0x001AD0A0 File Offset: 0x001AB2A0
		public void Clear()
		{
			this._allVertices.Clear();
			this._allTriangles.Clear();
		}

		// Token: 0x04004628 RID: 17960
		public List<WindowVertex> _allVertices = new List<WindowVertex>();

		// Token: 0x04004629 RID: 17961
		public List<int> _allTriangles = new List<int>();

		// Token: 0x020025FB RID: 9723
		public struct Struct178
		{
			// Token: 0x06011865 RID: 71781 RVA: 0x0023653B File Offset: 0x0023473B
			public Struct178(uint arg0, uint arg1)
			{
				this.u0 = arg0;
				this.u1 = arg1;
			}

			// Token: 0x0400DECE RID: 57038
			public uint u0;

			// Token: 0x0400DECF RID: 57039
			public uint u1;
		}
	}
}
