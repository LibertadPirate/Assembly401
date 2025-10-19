using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F03 RID: 3843
	public abstract class PathGenerator : MonoBehaviour
	{
		// Token: 0x060077B8 RID: 30648
		public abstract void Generator(Vector3[] path, float thickness, bool closed);

		// Token: 0x060077B9 RID: 30649
		public abstract void Clear();

		// Token: 0x060077BA RID: 30650 RVA: 0x001C84A5 File Offset: 0x001C66A5
		public PathGenerator()
		{
		}
	}
}
