using System;
using System.Collections;
using Comfort.Common;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F86 RID: 8070
	[UsedImplicitly]
	public class TraderDialogWindowOptionRow : UIElement, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		// Token: 0x17002999 RID: 10649
		// (get) Token: 0x0600F8C0 RID: 63680 RVA: 0x005F16D8 File Offset: 0x005EF8D8
		public CanvasGroup CanvasGroup_0
		{
			get
			{
				if (!(this.canvasGroup_0 != null))
				{
					return this.canvasGroup_0 = base.gameObject.GetOrAddComponent<CanvasGroup>();
				}
				return this.canvasGroup_0;
			}
		}

		// Token: 0x0600F8C1 RID: 63681 RVA: 0x005F1710 File Offset: 0x005EF910
		public void Show(GClass3625 line)
		{
			this._text.color = Color.white;
			this.gclass3625_0 = line;
			if (this._icon)
			{
				this._icon.sprite = line.Icon;
			}
			this._text.gameObject.SetActive(true);
			this._text.text = this.gclass3625_0.LineTextConstructor.GetDialogLine();
			this.CanvasGroup_0.SetUnlockStatus(this.gclass3625_0.IsActiveAndInteractive, true);
			base.ShowGameObject();
			this.method_1(false);
			if (base.gameObject.activeInHierarchy)
			{
				base.StartCoroutine(this.method_0());
			}
		}

		// Token: 0x0600F8C2 RID: 63682 RVA: 0x0021FE8A File Offset: 0x0021E08A
		public IEnumerator method_0()
		{
			TraderDialogWindowOptionRow.Class3177 @class = new TraderDialogWindowOptionRow.Class3177(0);
			@class.traderDialogWindowOptionRow_0 = this;
			return @class;
		}

		// Token: 0x0600F8C3 RID: 63683 RVA: 0x0021FE99 File Offset: 0x0021E099
		public void method_1(bool selected)
		{
			this._background.enabled = selected;
			this._text.color = (selected ? this._selectedTextColor : this._defaultTextColor);
			this._text.overrideColorTags = selected;
		}

		// Token: 0x0600F8C4 RID: 63684 RVA: 0x0021FECF File Offset: 0x0021E0CF
		public void method_2()
		{
			this.method_1(false);
		}

		// Token: 0x0600F8C5 RID: 63685 RVA: 0x0021FED8 File Offset: 0x0021E0D8
		public void OnPointerClick(PointerEventData eventData)
		{
			if (this.gclass3625_0.IsActiveAndInteractive)
			{
				this.gclass3625_0.Execute();
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.DialogButtonClick);
			}
		}

		// Token: 0x0600F8C6 RID: 63686 RVA: 0x0021FEFE File Offset: 0x0021E0FE
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.gclass3625_0.IsActiveAndInteractive)
			{
				this.method_1(true);
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.DialogButtonHover);
			}
		}

		// Token: 0x0600F8C7 RID: 63687 RVA: 0x0021FF20 File Offset: 0x0021E120
		public void OnPointerExit(PointerEventData eventData)
		{
			this.method_1(false);
		}

		// Token: 0x0400BE9D RID: 48797
		[SerializeField]
		private TextMeshProUGUI _text;

		// Token: 0x0400BE9E RID: 48798
		[SerializeField]
		private Image _icon;

		// Token: 0x0400BE9F RID: 48799
		[SerializeField]
		private Image _background;

		// Token: 0x0400BEA0 RID: 48800
		[SerializeField]
		private Color _defaultTextColor = new Color32(byte.MaxValue, 244, 210, 1);

		// Token: 0x0400BEA1 RID: 48801
		[SerializeField]
		private Color _selectedTextColor = Color.black;

		// Token: 0x0400BEA2 RID: 48802
		private GClass3625 gclass3625_0;

		// Token: 0x0400BEA3 RID: 48803
		private CanvasGroup canvasGroup_0;
	}
}
