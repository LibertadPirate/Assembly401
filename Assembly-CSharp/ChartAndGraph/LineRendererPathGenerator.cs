using System;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000F02 RID: 3842
	[RequireComponent(typeof(LineRenderer))]
	public class LineRendererPathGenerator : PathGenerator
	{
		// Token: 0x060077B4 RID: 30644 RVA: 0x001C846D File Offset: 0x001C666D
		public void EnsureRenderer()
		{
			this.lineRenderer_0 = base.GetComponent<LineRenderer>();
		}

		// Token: 0x060077B5 RID: 30645 RVA: 0x001C847B File Offset: 0x001C667B
		public override void Clear()
		{
			this.EnsureRenderer();
			if (this.lineRenderer_0 != null)
			{
				this.lineRenderer_0.positionCount = 0;
			}
		}

		// Token: 0x060077B6 RID: 30646 RVA: 0x0045F510 File Offset: 0x0045D710
		public override void Generator(Vector3[] path, float thickness, bool closed)
		{
			this.EnsureRenderer();
			if (this.lineRenderer_0 != null)
			{
				this.lineRenderer_0.startWidth = thickness;
				this.lineRenderer_0.endWidth = thickness;
				this.lineRenderer_0.positionCount = path.Length;
				for (int i = 0; i < path.Length; i++)
				{
					this.lineRenderer_0.SetPosition(i, path[i]);
				}
			}
		}

		// Token: 0x04006586 RID: 25990
		private LineRenderer lineRenderer_0;
	}
}
