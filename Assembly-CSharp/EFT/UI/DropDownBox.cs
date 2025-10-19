using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F32 RID: 7986
	[UsedImplicitly]
	public class DropDownBox : BaseDropDownBox, IPointerClickHandler, IEventSystemHandler, IPointerDownHandler
	{
		// Token: 0x0600F62C RID: 63020 RVA: 0x0021DD92 File Offset: 0x0021BF92
		public override void Init()
		{
			this.verticalLayoutGroup_0 = base.OpenPanel.GetComponent<VerticalLayoutGroup>();
			base.Init();
		}

		// Token: 0x0600F62D RID: 63021 RVA: 0x005EA700 File Offset: 0x005E8900
		public override void Show(IEnumerable<string> values, Func<int, bool> validator = null)
		{
			base.Show(values, validator);
			this.UI.SubscribeEvent(this._button.onClick, new UnityAction(this.method_4));
			if (ItemUiContext.Instance != null)
			{
				this.rectTransform_1 = ItemUiContext.Instance.ContextMenuArea;
			}
		}

		// Token: 0x0600F62E RID: 63022 RVA: 0x005EA754 File Offset: 0x005E8954
		public override void Update()
		{
			this._scrollRectLayoutElement.minHeight = Mathf.Min(base.ElementsContainer.sizeDelta.y, this._maxVisibleHeight);
			if (this._scrollBar != null)
			{
				this.verticalLayoutGroup_0.padding.right = (this._scrollBar.gameObject.activeSelf ? (1 + (int)this._scrollBar.rect.width) : 1);
			}
			if (this.vector3_0 != base.transform.position && Vector3.Distance(this.vector3_0, base.transform.position) > 0.01f)
			{
				this.vector3_0 = base.transform.position;
				if (base.CurrentState)
				{
					base.ToggleMenu(false);
				}
			}
			base.Update();
		}

		// Token: 0x0600F62F RID: 63023 RVA: 0x0021DDAB File Offset: 0x0021BFAB
		public override void HoverDropDownEventHandler(bool value)
		{
			base.HoverDropDownEventHandler(value);
			Image background = this._background;
			if (background == null)
			{
				return;
			}
			background.CrossFadeColor(value ? this._highlightedColor : this.color_0, 0f, true, true);
		}

		// Token: 0x0600F630 RID: 63024 RVA: 0x0021DDDC File Offset: 0x0021BFDC
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			if (!this.Interactable)
			{
				return;
			}
			base.ToggleMenu(!base.CurrentState);
		}

		// Token: 0x0600F631 RID: 63025 RVA: 0x0021DDF6 File Offset: 0x0021BFF6
		public void OnPointerDown(PointerEventData eventData)
		{
			this.PointerDownHandler();
		}

		// Token: 0x0600F632 RID: 63026 RVA: 0x0021DDFE File Offset: 0x0021BFFE
		public virtual void PointerDownHandler()
		{
		}

		// Token: 0x0600F633 RID: 63027 RVA: 0x005EA82C File Offset: 0x005E8A2C
		public override void SetPanelState(bool open)
		{
			this._buttonClosed.gameObject.SetActive(!open);
			this._buttonOpen.gameObject.SetActive(open);
			base.OpenPanel.gameObject.SetActive(open);
			base.OpenPanel.SetParent(open ? this.rectTransform_1 : base.transform, true);
		}

		// Token: 0x0600F634 RID: 63028 RVA: 0x0021DE00 File Offset: 0x0021C000
		public override void SetTextInternal(string text)
		{
			this._currentValueText.text = text;
			this._currentValueText.SetAllDirty();
		}

		// Token: 0x0600F635 RID: 63029 RVA: 0x0021DE19 File Offset: 0x0021C019
		public void SetAsSpecific(bool value)
		{
			this.Interactable = !value;
			this._button.gameObject.SetActive(this.Interactable);
			base.CanvasGroup.alpha = 1f;
		}

		// Token: 0x0600F637 RID: 63031 RVA: 0x0021DE69 File Offset: 0x0021C069
		[CompilerGenerated]
		public void method_4()
		{
			base.ToggleMenu(!base.CurrentState);
		}

		// Token: 0x0400BCD6 RID: 48342
		[SerializeField]
		private TextMeshProUGUI _currentValueText;

		// Token: 0x0400BCD7 RID: 48343
		[SerializeField]
		private Button _button;

		// Token: 0x0400BCD8 RID: 48344
		[SerializeField]
		private Image _background;

		// Token: 0x0400BCD9 RID: 48345
		[SerializeField]
		private Color _highlightedColor;

		// Token: 0x0400BCDA RID: 48346
		[SerializeField]
		private LayoutElement _scrollRectLayoutElement;

		// Token: 0x0400BCDB RID: 48347
		[SerializeField]
		private RectTransform _scrollBar;

		// Token: 0x0400BCDC RID: 48348
		[SerializeField]
		private Image _buttonOpen;

		// Token: 0x0400BCDD RID: 48349
		[SerializeField]
		private Image _buttonClosed;

		// Token: 0x0400BCDE RID: 48350
		[SerializeField]
		private float _maxVisibleHeight = 120f;

		// Token: 0x0400BCDF RID: 48351
		private VerticalLayoutGroup verticalLayoutGroup_0;

		// Token: 0x0400BCE0 RID: 48352
		private Vector3 vector3_0;

		// Token: 0x0400BCE1 RID: 48353
		private RectTransform rectTransform_1;

		// Token: 0x0400BCE2 RID: 48354
		private readonly Color color_0 = Color.white;
	}
}
