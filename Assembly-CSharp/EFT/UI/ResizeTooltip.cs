using System;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E7E RID: 7806
	public class ResizeTooltip : UIElement
	{
		// Token: 0x0600F0D9 RID: 61657 RVA: 0x005D48C8 File Offset: 0x005D2AC8
		public void Show(XYCellSizeStruct oldSize, XYCellSizeStruct newSize, Vector2 tooltipOffset, RectTransform parentTooltip)
		{
			base.ShowGameObject();
			this.vector2_0 = tooltipOffset;
			this.rectTransform_1 = parentTooltip;
			XYCellSizeStruct xycellSizeStruct = newSize - oldSize;
			XYCellSizeStruct xycellSizeStruct2 = ResizeTooltip.smethod_0(xycellSizeStruct);
			this._rightArrow.gameObject.SetActive(xycellSizeStruct.X > 0);
			this._upArrow.gameObject.SetActive(xycellSizeStruct.Y > 0);
			this._rightArrow.anchoredPosition = new Vector2((float)(10 - xycellSizeStruct2.X + 1), 0f);
			this._upArrow.anchoredPosition = new Vector2(0f, (float)(xycellSizeStruct2.Y - 10 - 1));
			XYCellSizeStruct xycellSizeStruct3 = ResizeTooltip.smethod_0(oldSize);
			XYCellSizeStruct xycellSizeStruct4 = ResizeTooltip.smethod_0(newSize);
			this._oldTiles.sizeDelta = xycellSizeStruct3;
			this._oldTiles.anchoredPosition = new Vector2(0f, (float)(xycellSizeStruct4 - xycellSizeStruct3).Y);
			((RectTransform)base.transform).sizeDelta = xycellSizeStruct4;
			this._newTiles.EndColor = ResizeTooltip.color_0;
		}

		// Token: 0x0600F0DA RID: 61658 RVA: 0x002199C8 File Offset: 0x00217BC8
		public static XYCellSizeStruct smethod_0(XYCellSizeStruct cellSize)
		{
			return cellSize * 10 + new XYCellSizeStruct(1, 1);
		}

		// Token: 0x0600F0DB RID: 61659 RVA: 0x005D49D4 File Offset: 0x005D2BD4
		public void Update()
		{
			base.transform.position = this.rectTransform_1.position - new Vector3(((RectTransform)base.transform).sizeDelta.x, 0f) + this.vector2_0;
		}

		// Token: 0x0400B7A5 RID: 47013
		[SerializeField]
		private RectTransform _oldTiles;

		// Token: 0x0400B7A6 RID: 47014
		[SerializeField]
		private ColorBlinker _newTiles;

		// Token: 0x0400B7A7 RID: 47015
		[SerializeField]
		private RectTransform _upArrow;

		// Token: 0x0400B7A8 RID: 47016
		[SerializeField]
		private RectTransform _rightArrow;

		// Token: 0x0400B7A9 RID: 47017
		private const int int_0 = 10;

		// Token: 0x0400B7AA RID: 47018
		private static readonly Color color_0 = new Color32(222, 0, 0, byte.MaxValue);

		// Token: 0x0400B7AB RID: 47019
		private Vector2 vector2_0;

		// Token: 0x0400B7AC RID: 47020
		private RectTransform rectTransform_1;
	}
}
