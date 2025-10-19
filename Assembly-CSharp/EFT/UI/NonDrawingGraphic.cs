using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001E62 RID: 7778
	[RequireComponent(typeof(CanvasRenderer))]
	public class NonDrawingGraphic : Graphic
	{
		// Token: 0x0600EFDD RID: 61405 RVA: 0x00218DC5 File Offset: 0x00216FC5
		public override void SetMaterialDirty()
		{
		}

		// Token: 0x0600EFDE RID: 61406 RVA: 0x00218DC7 File Offset: 0x00216FC7
		public override void SetVerticesDirty()
		{
		}

		// Token: 0x0600EFDF RID: 61407 RVA: 0x00218DC9 File Offset: 0x00216FC9
		public override void OnPopulateMesh(VertexHelper vh)
		{
			vh.Clear();
		}
	}
}
