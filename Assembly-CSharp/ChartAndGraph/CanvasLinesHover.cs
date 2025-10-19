using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000ED9 RID: 3801
	public class CanvasLinesHover : MaskableGraphic
	{
		// Token: 0x06007570 RID: 30064 RVA: 0x001C69C4 File Offset: 0x001C4BC4
		public void Init(float thickness)
		{
			this.float_0 = thickness * 0.5f;
			this.SetAllDirty();
			this.Rebuild(CanvasUpdate.PreRender);
		}

		// Token: 0x06007571 RID: 30065 RVA: 0x001C69E0 File Offset: 0x001C4BE0
		public IEnumerable<UIVertex> method_0()
		{
			UIVertex uivertex = new UIVertex
			{
				position = new Vector3(-this.float_0, -this.float_0),
				uv0 = new Vector2(0f, 0f)
			};
			yield return uivertex;
			uivertex.position = new Vector3(-this.float_0, this.float_0);
			uivertex.uv0 = new Vector2(0f, 1f);
			yield return uivertex;
			uivertex.position = new Vector3(this.float_0, this.float_0);
			uivertex.uv0 = new Vector2(1f, 1f);
			yield return uivertex;
			uivertex.position = new Vector3(this.float_0, -this.float_0);
			uivertex.uv0 = new Vector2(1f, 0f);
			yield return uivertex;
			yield break;
		}

		// Token: 0x06007572 RID: 30066 RVA: 0x00456A2C File Offset: 0x00454C2C
		public override void OnPopulateMesh(VertexHelper vh)
		{
			base.OnPopulateMesh(vh);
			vh.Clear();
			int num = 0;
			foreach (UIVertex uivertex in this.method_0())
			{
				this.uivertex_0[num++] = uivertex;
				if (num == 4)
				{
					UIVertex uivertex2 = this.uivertex_0[2];
					this.uivertex_0[2] = this.uivertex_0[3];
					this.uivertex_0[3] = uivertex2;
					num = 0;
					vh.AddUIVertexQuad(this.uivertex_0);
				}
			}
		}

		// Token: 0x06007573 RID: 30067 RVA: 0x00456AD8 File Offset: 0x00454CD8
		public override void OnPopulateMesh(Mesh m)
		{
			GClass1670 gclass = new GClass1670(1);
			int num = 0;
			foreach (UIVertex uivertex in this.method_0())
			{
				this.uivertex_0[num++] = uivertex;
				if (num == 4)
				{
					num = 0;
					gclass.AddQuad(this.uivertex_0[0], this.uivertex_0[1], this.uivertex_0[2], this.uivertex_0[3]);
				}
			}
			gclass.ApplyToMesh(m);
		}

		// Token: 0x040064BF RID: 25791
		private float float_0;

		// Token: 0x040064C0 RID: 25792
		private UIVertex[] uivertex_0 = new UIVertex[4];
	}
}
