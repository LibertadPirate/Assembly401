using System;
using System.Collections.Generic;
using ChartAndGraph;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000EFA RID: 3834
public class Class1082 : GClass1669
{
	// Token: 0x06007750 RID: 30544 RVA: 0x001C817A File Offset: 0x001C637A
	public Class1082(bool forText)
	{
		this.Bool_1 = forText;
	}

	// Token: 0x06007751 RID: 30545 RVA: 0x001C8195 File Offset: 0x001C6395
	public Class1082(VertexHelper wrapAround)
	{
		this.VertexHelper_0 = wrapAround;
	}

	// Token: 0x06007752 RID: 30546 RVA: 0x0045D560 File Offset: 0x0045B760
	public override BillboardText AddText(AnyChart chart, Text prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData)
	{
		if (this.Bool_1)
		{
			return base.AddText(chart, prefab, parentTransform, fontSize, fontScale, text, x, y, z, angle, userData);
		}
		return null;
	}

	// Token: 0x06007753 RID: 30547 RVA: 0x0045D590 File Offset: 0x0045B790
	public override void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom)
	{
		if (this.List_3 != null)
		{
			this.List_3.Add(vLeftTop);
			this.List_3.Add(vRightTop);
			this.List_3.Add(vRightBottom);
			this.List_3.Add(vLeftBottom);
			return;
		}
		if (this.VertexHelper_0 != null)
		{
			this.Uivertex_0[0] = vLeftTop;
			this.Uivertex_0[1] = vRightTop;
			this.Uivertex_0[2] = vRightBottom;
			this.Uivertex_0[3] = vLeftBottom;
			this.VertexHelper_0.AddUIVertexQuad(this.Uivertex_0);
		}
	}

	// Token: 0x06007754 RID: 30548 RVA: 0x0045D628 File Offset: 0x0045B828
	public override void AddXYRect(Rect rect, int subMeshGroup, float depth)
	{
		Vector2[] array = base.method_0(rect);
		UIVertex vLeftTop = GClass1664.smethod_14(new Vector3(rect.xMin, rect.yMin, depth), array[0]);
		UIVertex vRightTop = GClass1664.smethod_14(new Vector3(rect.xMax, rect.yMin, depth), array[1]);
		UIVertex vLeftBottom = GClass1664.smethod_14(new Vector3(rect.xMin, rect.yMax, depth), array[2]);
		UIVertex vRightBottom = GClass1664.smethod_14(new Vector3(rect.xMax, rect.yMax, depth), array[3]);
		this.AddQuad(vLeftTop, vRightTop, vLeftBottom, vRightBottom);
	}

	// Token: 0x06007755 RID: 30549 RVA: 0x001C81B0 File Offset: 0x001C63B0
	public override void AddXZRect(Rect rect, int subMeshGroup, float yPosition)
	{
	}

	// Token: 0x06007756 RID: 30550 RVA: 0x001C81B2 File Offset: 0x001C63B2
	public override void AddYZRect(Rect rect, int subMeshGroup, float xPosition)
	{
	}

	// Token: 0x0400655A RID: 25946
	[NonSerialized]
	public VertexHelper VertexHelper_0;

	// Token: 0x0400655B RID: 25947
	[NonSerialized]
	public List<UIVertex> List_3;

	// Token: 0x0400655C RID: 25948
	[NonSerialized]
	public UIVertex[] Uivertex_0 = new UIVertex[4];

	// Token: 0x0400655D RID: 25949
	[NonSerialized]
	public bool Bool_1;
}
