using System;
using System.Runtime.CompilerServices;
using ChartAndGraph;
using UnityEngine;
using UnityEngine.UI;

// Token: 0x020000C7 RID: 199
public class BillboardText : MonoBehaviour
{
	// Token: 0x170001A7 RID: 423
	// (get) Token: 0x0600052A RID: 1322 RVA: 0x00178D89 File Offset: 0x00176F89
	// (set) Token: 0x0600052B RID: 1323 RVA: 0x00178D91 File Offset: 0x00176F91
	public Text UIText { get; set; }

	// Token: 0x170001A8 RID: 424
	// (get) Token: 0x0600052C RID: 1324 RVA: 0x00178D9A File Offset: 0x00176F9A
	// (set) Token: 0x0600052D RID: 1325 RVA: 0x00178DA2 File Offset: 0x00176FA2
	public object UserData { get; set; }

	// Token: 0x0600052E RID: 1326 RVA: 0x0027C3D0 File Offset: 0x0027A5D0
	public void SetVisible(bool visible)
	{
		bool cull = !visible;
		RectTransform rect = this.Rect;
		if (rect == null)
		{
			return;
		}
		if (this.canvasRenderer_0 == null)
		{
			this.canvasRenderer_0 = rect.GetComponentsInChildren<CanvasRenderer>();
		}
		for (int i = 0; i < this.canvasRenderer_0.Length; i++)
		{
			this.canvasRenderer_0[i].cull = cull;
		}
	}

	// Token: 0x170001A9 RID: 425
	// (get) Token: 0x0600052F RID: 1327 RVA: 0x0027C428 File Offset: 0x0027A628
	public RectTransform Rect
	{
		get
		{
			if (this.UIText == null)
			{
				return null;
			}
			if (this.RectTransformOverride != null)
			{
				return this.RectTransformOverride;
			}
			if (this.rectTransform_0 == null)
			{
				this.rectTransform_0 = this.UIText.GetComponent<RectTransform>();
			}
			return this.rectTransform_0;
		}
	}

	// Token: 0x04000495 RID: 1173
	private RectTransform rectTransform_0;

	// Token: 0x04000496 RID: 1174
	[CompilerGenerated]
	private Text text_0;

	// Token: 0x04000497 RID: 1175
	internal TextDirection textDirection_0;

	// Token: 0x04000498 RID: 1176
	public RectTransform RectTransformOverride;

	// Token: 0x04000499 RID: 1177
	[CompilerGenerated]
	private object object_0;

	// Token: 0x0400049A RID: 1178
	[NonSerialized]
	public float Scale = 1f;

	// Token: 0x0400049B RID: 1179
	public bool parentSet;

	// Token: 0x0400049C RID: 1180
	public RectTransform parent;

	// Token: 0x0400049D RID: 1181
	public bool Recycled;

	// Token: 0x0400049E RID: 1182
	private CanvasRenderer[] canvasRenderer_0;
}
