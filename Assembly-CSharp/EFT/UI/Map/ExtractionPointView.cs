using System;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Map
{
	// Token: 0x020020CF RID: 8399
	public class ExtractionPointView : UIElement, IPointerClickHandler, IEventSystemHandler
	{
		// Token: 0x17002B6B RID: 11115
		// (get) Token: 0x060106BC RID: 67260 RVA: 0x0022AD36 File Offset: 0x00228F36
		// (set) Token: 0x060106BD RID: 67261 RVA: 0x0022AD3E File Offset: 0x00228F3E
		public ExtractionPoint ExtractionPoint { get; set; }

		// Token: 0x060106BE RID: 67262 RVA: 0x0062B674 File Offset: 0x00629874
		public void Show(ExtractionPoint point, Action<ExtractionPoint> onDoubleClick)
		{
			this.ExtractionPoint = point;
			this._icon.gameObject.SetActive(!point.NotGuaranteed);
			this._notGuaranteedIcon.gameObject.SetActive(point.NotGuaranteed);
			this._background.gameObject.SetActive(point.ShowRadius);
			string text = point.Name.Localized(null);
			this._nameLeft.text = text;
			this._nameRight.text = text;
			this._textLeft.gameObject.SetActive(point.NotGuaranteed);
			this._textRight.gameObject.SetActive(!point.NotGuaranteed);
			base.ShowGameObject();
			((RectTransform)base.transform).anchoredPosition = point.PositionOnMap;
		}

		// Token: 0x060106BF RID: 67263 RVA: 0x0062B740 File Offset: 0x00629940
		public void Update()
		{
			Transform transform = base.transform;
			transform.localScale = new Vector3(1f / transform.parent.localScale.x, 1f / transform.parent.localScale.y, 1f);
			this._background.transform.localScale = new Vector3(10f * this.ExtractionPoint.Radius / transform.localScale.x, 10f * this.ExtractionPoint.Radius / transform.localScale.y, 1f);
		}

		// Token: 0x060106C0 RID: 67264 RVA: 0x0062B7E4 File Offset: 0x006299E4
		public void SetMainColor(Color32 color)
		{
			if (!this.ExtractionPoint.NotGuaranteed)
			{
				this._icon.gameObject.SetActive(false);
				this._notGuaranteedIcon.gameObject.SetActive(false);
				this._whiteIcon.gameObject.SetActive(true);
				this._whiteIcon.color = color;
			}
			this._textLeft.color = new Color32(color.r, color.g, color.b, 180);
			this._textRight.color = new Color32(color.r, color.g, color.b, 180);
			this._background.color = color;
		}

		// Token: 0x060106C1 RID: 67265 RVA: 0x0022AD47 File Offset: 0x00228F47
		public void OnPointerClick([CanBeNull] PointerEventData eventData)
		{
		}

		// Token: 0x0400CA79 RID: 51833
		[SerializeField]
		private Image _background;

		// Token: 0x0400CA7A RID: 51834
		[SerializeField]
		private Image _whiteIcon;

		// Token: 0x0400CA7B RID: 51835
		[SerializeField]
		private GameObject _icon;

		// Token: 0x0400CA7C RID: 51836
		[SerializeField]
		private GameObject _notGuaranteedIcon;

		// Token: 0x0400CA7D RID: 51837
		[SerializeField]
		private CustomTextMeshProUGUI _nameLeft;

		// Token: 0x0400CA7E RID: 51838
		[SerializeField]
		private CustomTextMeshProUGUI _nameRight;

		// Token: 0x0400CA7F RID: 51839
		[SerializeField]
		private Image _textLeft;

		// Token: 0x0400CA80 RID: 51840
		[SerializeField]
		private Image _textRight;

		// Token: 0x0400CA81 RID: 51841
		[CompilerGenerated]
		private ExtractionPoint extractionPoint_0;
	}
}
