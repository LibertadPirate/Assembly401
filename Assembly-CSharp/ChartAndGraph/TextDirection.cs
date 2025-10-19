using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ChartAndGraph
{
	// Token: 0x02000F0B RID: 3851
	[ExecuteInEditMode]
	public class TextDirection : MonoBehaviour
	{
		// Token: 0x060077F4 RID: 30708 RVA: 0x001C8771 File Offset: 0x001C6971
		public void SetTextController(TextController control)
		{
			this.textController_0 = control;
		}

		// Token: 0x060077F5 RID: 30709 RVA: 0x001C877A File Offset: 0x001C697A
		public void SetRelativeTo(Transform from, Transform to)
		{
			this.transform_0 = to;
			this.transform_1 = from;
		}

		// Token: 0x060077F6 RID: 30710 RVA: 0x004601AC File Offset: 0x0045E3AC
		public void LateUpdate()
		{
			if (!(this.transform_1 == null) && !(this.transform_0 == null) && !(this.textController_0 == null) && !(this.textController_0.Camera == null))
			{
				Vector3 vector = (this.transform_0.position - this.transform_1.position).normalized * this.Length;
				vector = Quaternion.Inverse(this.textController_0.Camera.transform.rotation) * vector;
				this.method_0(vector);
				return;
			}
		}

		// Token: 0x060077F7 RID: 30711 RVA: 0x001C878A File Offset: 0x001C698A
		public void SetDirection(float angle)
		{
			this.method_0(GClass1664.smethod_10(angle, this.Length));
		}

		// Token: 0x060077F8 RID: 30712 RVA: 0x00460254 File Offset: 0x0045E454
		public void method_0(Vector3 dir)
		{
			float num = Mathf.Sign(dir.x);
			Vector3 b = new Vector3(1f, 0f, 0f) * num * this.Length;
			Vector3 b2 = new Vector3(1f, 0f, 0f) * num * this.Gap;
			if (this.LineMaterial != null)
			{
				List<CanvasLines.Class1065> lines = new List<CanvasLines.Class1065>
				{
					new CanvasLines.Class1065(new Vector3[]
					{
						Vector3.zero,
						dir,
						dir + b
					})
				};
				this.Lines.Thickness = this.Thickness;
				this.Lines.Tiling = 1f;
				this.Lines.material = this.LineMaterial;
				this.Lines.method_2(lines);
			}
			if (this.PointMaterial != null)
			{
				List<CanvasLines.Class1065> lines2 = new List<CanvasLines.Class1065>
				{
					new CanvasLines.Class1065(new Vector3[]
					{
						Vector3.zero
					})
				};
				this.Point.MakePointRender(this.PointSize);
				this.Point.material = this.PointMaterial;
				this.Point.method_2(lines2);
			}
			Vector2 vector = new Vector2(0.5f, 0.5f);
			Vector2 pivot = new Vector2((num > 0f) ? 0f : 1f, 0.5f);
			this.Text.rectTransform.anchorMin = vector;
			this.Text.rectTransform.anchorMax = vector;
			this.Text.rectTransform.pivot = pivot;
			this.Text.alignment = ((num > 0f) ? TextAnchor.MiddleLeft : TextAnchor.MiddleRight);
			this.Text.rectTransform.anchoredPosition = dir + b + b2;
		}

		// Token: 0x040065A5 RID: 26021
		public Material PointMaterial;

		// Token: 0x040065A6 RID: 26022
		public Material LineMaterial;

		// Token: 0x040065A7 RID: 26023
		public float Length = 20f;

		// Token: 0x040065A8 RID: 26024
		public float Gap = 5f;

		// Token: 0x040065A9 RID: 26025
		public float Thickness = 2f;

		// Token: 0x040065AA RID: 26026
		public float PointSize = 10f;

		// Token: 0x040065AB RID: 26027
		public CanvasLines Lines;

		// Token: 0x040065AC RID: 26028
		public CanvasLines Point;

		// Token: 0x040065AD RID: 26029
		public Text Text;

		// Token: 0x040065AE RID: 26030
		private Transform transform_0;

		// Token: 0x040065AF RID: 26031
		private Transform transform_1;

		// Token: 0x040065B0 RID: 26032
		private TextController textController_0;
	}
}
