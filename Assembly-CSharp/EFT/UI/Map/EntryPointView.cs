using System;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI.Map
{
	// Token: 0x020020CE RID: 8398
	public class EntryPointView : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x060106B3 RID: 67251 RVA: 0x0022AC3A File Offset: 0x00228E3A
		public void Show(bool allowSelection, EntryPoint entryPoint, bool editPositions, Action<EntryPoint> onSelect, Action<EntryPoint> onDoubleClick)
		{
			this.bool_0 = allowSelection;
			this.entryPoint_0 = entryPoint;
			this.action_0 = onSelect;
			base.ShowGameObject();
			this.method_0(entryPoint);
			((RectTransform)base.transform).anchoredPosition = entryPoint.PositionOnMap;
		}

		// Token: 0x060106B4 RID: 67252 RVA: 0x0062B2F8 File Offset: 0x006294F8
		public void method_0(EntryPoint point)
		{
			if (!point.Locked)
			{
				string text = (point.Index >= 10) ? point.Index.ToString() : ("0" + point.Index.ToString());
				this._nameLabel.text = point.Name.Localized(null);
				this._indexLabel.text = text;
			}
			this._iconImage.gameObject.SetActive(this.bool_0);
			this._allowDiableIcon.gameObject.SetActive(!this.bool_0);
			if (this.bool_0)
			{
				this._textObject.gameObject.SetActive(!point.Locked);
				this._indexLabel.gameObject.SetActive(!point.Locked);
				this._iconImage.sprite = (point.Locked ? this._lockedSprite : this._defaultSprite);
				this._lockedIcon.SetActive(point.Locked);
				this._background.color = this.color32_0;
				this._textObject.color = this._defaultColor;
				return;
			}
			this._allowDiableIcon.color = point.MainColor;
			this._indexLabel.color = point.MainColor;
			this._background.color = point.MainColor;
			this._glow.gameObject.SetActive(false);
		}

		// Token: 0x060106B5 RID: 67253 RVA: 0x0062B478 File Offset: 0x00629678
		public void Select()
		{
			if (!this.bool_0)
			{
				return;
			}
			if (this.entryPoint_0.Locked)
			{
				return;
			}
			this.bool_1 = true;
			this._canvasGroup.alpha = 1f;
			this._background.gameObject.SetActive(this.entryPoint_0.ShowRadius);
			this._glow.gameObject.SetActive(true);
			this._iconImage.sprite = this._selectedSprite;
			this._textObject.color = this._selectedColor;
			this._nameLabel.color = this._selectedTextColor;
			this._outline.effectColor = this._selectedOutlineColor;
		}

		// Token: 0x060106B6 RID: 67254 RVA: 0x0062B524 File Offset: 0x00629724
		public void Deselect()
		{
			if (this.entryPoint_0.Locked)
			{
				return;
			}
			this.bool_1 = false;
			this._canvasGroup.alpha = 0.8f;
			this._background.gameObject.SetActive(false);
			this._glow.gameObject.SetActive(false);
			this._iconImage.sprite = this._defaultSprite;
			this._textObject.color = this._defaultColor;
			this._nameLabel.color = this._defaultTextColor;
			this._outline.effectColor = this._defaultOutlineColor;
		}

		// Token: 0x060106B7 RID: 67255 RVA: 0x0062B5BC File Offset: 0x006297BC
		public void Update()
		{
			base.transform.localScale = new Vector3(1f / base.transform.parent.localScale.x, 1f / base.transform.parent.localScale.y, 1f);
			this._background.transform.localScale = new Vector3(10f * this.entryPoint_0.Radius / base.transform.localScale.x, 10f * this.entryPoint_0.Radius / base.transform.localScale.y, 1f);
		}

		// Token: 0x060106B8 RID: 67256 RVA: 0x0022AC75 File Offset: 0x00228E75
		public void OnPointerClick([CanBeNull] PointerEventData eventData)
		{
			if (eventData == null)
			{
				return;
			}
			if (!this.bool_0)
			{
				return;
			}
			if (!this.entryPoint_0.Locked && eventData.button == PointerEventData.InputButton.Left)
			{
				this.action_0(this.entryPoint_0);
			}
		}

		// Token: 0x060106B9 RID: 67257 RVA: 0x0022ACAA File Offset: 0x00228EAA
		public void OnPointerEnter([CanBeNull] PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				return;
			}
			if (!this.bool_1)
			{
				this._glow.gameObject.SetActive(true);
				this._canvasGroup.alpha = 1f;
			}
		}

		// Token: 0x060106BA RID: 67258 RVA: 0x0022ACDE File Offset: 0x00228EDE
		public void OnPointerExit([CanBeNull] PointerEventData eventData)
		{
			if (!this.bool_0)
			{
				return;
			}
			if (!this.bool_1)
			{
				this._glow.gameObject.SetActive(false);
				this._canvasGroup.alpha = 0.8f;
			}
		}

		// Token: 0x0400CA61 RID: 51809
		[SerializeField]
		private Image _background;

		// Token: 0x0400CA62 RID: 51810
		[SerializeField]
		private Image _glow;

		// Token: 0x0400CA63 RID: 51811
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400CA64 RID: 51812
		[SerializeField]
		private CustomTextMeshProUGUI _nameLabel;

		// Token: 0x0400CA65 RID: 51813
		[SerializeField]
		private CustomTextMeshProUGUI _indexLabel;

		// Token: 0x0400CA66 RID: 51814
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400CA67 RID: 51815
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400CA68 RID: 51816
		[SerializeField]
		private Color _defaultTextColor;

		// Token: 0x0400CA69 RID: 51817
		[SerializeField]
		private Color _selectedTextColor;

		// Token: 0x0400CA6A RID: 51818
		[SerializeField]
		private Outline _outline;

		// Token: 0x0400CA6B RID: 51819
		[SerializeField]
		private Color _defaultOutlineColor;

		// Token: 0x0400CA6C RID: 51820
		[SerializeField]
		private Color _selectedOutlineColor;

		// Token: 0x0400CA6D RID: 51821
		[SerializeField]
		private Image _iconImage;

		// Token: 0x0400CA6E RID: 51822
		[SerializeField]
		private Image _allowDiableIcon;

		// Token: 0x0400CA6F RID: 51823
		[SerializeField]
		private Sprite _defaultSprite;

		// Token: 0x0400CA70 RID: 51824
		[SerializeField]
		private Sprite _selectedSprite;

		// Token: 0x0400CA71 RID: 51825
		[SerializeField]
		private Sprite _lockedSprite;

		// Token: 0x0400CA72 RID: 51826
		[SerializeField]
		private GameObject _lockedIcon;

		// Token: 0x0400CA73 RID: 51827
		[SerializeField]
		private Image _textObject;

		// Token: 0x0400CA74 RID: 51828
		private readonly Color32 color32_0 = new Color32(36, 191, 229, byte.MaxValue);

		// Token: 0x0400CA75 RID: 51829
		private bool bool_0;

		// Token: 0x0400CA76 RID: 51830
		private EntryPoint entryPoint_0;

		// Token: 0x0400CA77 RID: 51831
		private Action<EntryPoint> action_0;

		// Token: 0x0400CA78 RID: 51832
		private bool bool_1;
	}
}
