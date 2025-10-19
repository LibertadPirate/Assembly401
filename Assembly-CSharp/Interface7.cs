using System;
using System.Collections.Generic;
using ChartAndGraph;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x02000EFC RID: 3836
public interface Interface7
{
	// Token: 0x170010EC RID: 4332
	// (get) Token: 0x0600776E RID: 30574
	List<BillboardText> TextObjects { get; }

	// Token: 0x170010ED RID: 4333
	// (get) Token: 0x0600776F RID: 30575
	// (set) Token: 0x06007770 RID: 30576
	float Tile { get; set; }

	// Token: 0x170010EE RID: 4334
	// (get) Token: 0x06007771 RID: 30577
	// (set) Token: 0x06007772 RID: 30578
	float Offset { get; set; }

	// Token: 0x170010EF RID: 4335
	// (get) Token: 0x06007773 RID: 30579
	// (set) Token: 0x06007774 RID: 30580
	float Length { get; set; }

	// Token: 0x06007775 RID: 30581
	[CanBeNull]
	BillboardText AddText(AnyChart chart, Text prefab, Transform parentTransform, int fontSize, float fontScale, string text, float x, float y, float z, float angle, object userData);

	// Token: 0x06007776 RID: 30582
	void AddYZRect(Rect rect, int subMeshGroup, float xPosition);

	// Token: 0x06007777 RID: 30583
	void AddXZRect(Rect rect, int subMeshGroup, float yPosition);

	// Token: 0x06007778 RID: 30584
	void AddXYRect(Rect rect, int subMeshGroup, float depth);

	// Token: 0x06007779 RID: 30585
	void AddQuad(UIVertex vLeftTop, UIVertex vRightTop, UIVertex vLeftBottom, UIVertex vRightBottom);
}
