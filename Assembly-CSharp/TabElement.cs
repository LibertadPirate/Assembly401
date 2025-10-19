using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using EFT.UI;
using UnityEngine;

// Token: 0x0200081E RID: 2078
public class TabElement : UIElement
{
	// Token: 0x17000A6B RID: 2667
	// (get) Token: 0x060043BE RID: 17342 RVA: 0x001A4B1C File Offset: 0x001A2D1C
	// (set) Token: 0x060043BF RID: 17343 RVA: 0x001A4B24 File Offset: 0x001A2D24
	public float Width { get; set; }

	// Token: 0x17000A6C RID: 2668
	// (get) Token: 0x060043C0 RID: 17344 RVA: 0x0037A2AC File Offset: 0x003784AC
	public BindableEvent OnLayoutUpdatedEvent
	{
		get
		{
			BindableEvent result;
			if ((result = this.bindableEvent_0) == null)
			{
				result = (this.bindableEvent_0 = new BindableEvent());
			}
			return result;
		}
	}

	// Token: 0x060043C1 RID: 17345 RVA: 0x0037A2D4 File Offset: 0x003784D4
	public void SetWidth(float width, float gap)
	{
		Vector3 localPosition = this.rectTransform_1.localPosition;
		this.rectTransform_1.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);
		this.rectTransform_1.localPosition = new Vector3((width + gap) * (float)this.OrderNumber, localPosition.y, localPosition.z);
	}

	// Token: 0x060043C2 RID: 17346 RVA: 0x0037A324 File Offset: 0x00378524
	public float method_0()
	{
		float num = 0f;
		foreach (RectTransform rectTransform in this._sizeDefiners)
		{
			if (rectTransform != null && rectTransform.gameObject.activeInHierarchy)
			{
				num = Math.Max(num, rectTransform.rect.width);
			}
		}
		return num + this._widthAdjustment;
	}

	// Token: 0x060043C3 RID: 17347 RVA: 0x0037A3AC File Offset: 0x003785AC
	public void Update()
	{
		float num = this.method_0();
		if (num != this.Width)
		{
			this.Width = num;
			this.OnLayoutUpdatedEvent.Invoke();
		}
	}

	// Token: 0x060043C4 RID: 17348 RVA: 0x001A4B2D File Offset: 0x001A2D2D
	public void Awake()
	{
		this.rectTransform_1 = base.gameObject.GetComponent<RectTransform>();
	}

	// Token: 0x060043C5 RID: 17349 RVA: 0x001A4B40 File Offset: 0x001A2D40
	public void OnDestroy()
	{
		base.Dispose();
	}

	// Token: 0x040037AD RID: 14253
	[SerializeField]
	private List<RectTransform> _sizeDefiners;

	// Token: 0x040037AE RID: 14254
	[SerializeField]
	private float _widthAdjustment;

	// Token: 0x040037AF RID: 14255
	public int OrderNumber;

	// Token: 0x040037B0 RID: 14256
	[CompilerGenerated]
	private float float_0;

	// Token: 0x040037B1 RID: 14257
	private BindableEvent bindableEvent_0;

	// Token: 0x040037B2 RID: 14258
	private RectTransform rectTransform_1;
}
