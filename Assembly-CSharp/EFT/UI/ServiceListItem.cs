using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F10 RID: 7952
	public class ServiceListItem : UIElement
	{
		// Token: 0x1700292B RID: 10539
		// (get) Token: 0x0600F4B7 RID: 62647 RVA: 0x0021CB4A File Offset: 0x0021AD4A
		// (set) Token: 0x0600F4B8 RID: 62648 RVA: 0x0021CB52 File Offset: 0x0021AD52
		public ServicesListView.ServiceInfo ServiceInfo { get; set; }

		// Token: 0x0600F4B9 RID: 62649 RVA: 0x0021CB5B File Offset: 0x0021AD5B
		public void Awake()
		{
			this._serviceButton.onClick.AddListener(new UnityAction(this.method_0));
		}

		// Token: 0x0600F4BA RID: 62650 RVA: 0x005E5338 File Offset: 0x005E3538
		public void Init(Action<ServiceListItem> onSelected, ServicesListView.ServiceInfo serviceInfo)
		{
			this.ServiceInfo = serviceInfo;
			this.action_0 = onSelected;
			this._serviceText.text = serviceInfo.Name.Localized(null);
			this._serviceIcon.sprite = serviceInfo.Icon;
			this._serviceIconBackground.sprite = serviceInfo.IconBackground;
			base.ShowGameObject();
		}

		// Token: 0x0600F4BB RID: 62651 RVA: 0x005E5394 File Offset: 0x005E3594
		public void UpdateView(bool selected)
		{
			Color color = selected ? this._backColors["Selected"] : this._backColors["Default"];
			Color color2 = selected ? this._textColors["Selected"] : this._textColors["Default"];
			this._serviceIconBorder.color = color2;
			this._serviceText.color = color2;
			this._serviceBackgroud.color = color;
			this._selectedArrow.gameObject.SetActive(selected);
		}

		// Token: 0x0600F4BD RID: 62653 RVA: 0x0021CB81 File Offset: 0x0021AD81
		[CompilerGenerated]
		public void method_0()
		{
			this.action_0(this);
		}

		// Token: 0x0400BB85 RID: 48005
		[SerializeField]
		private Image _serviceIcon;

		// Token: 0x0400BB86 RID: 48006
		[SerializeField]
		private Image _serviceIconBackground;

		// Token: 0x0400BB87 RID: 48007
		[SerializeField]
		private Image _serviceIconBorder;

		// Token: 0x0400BB88 RID: 48008
		[SerializeField]
		private Button _serviceButton;

		// Token: 0x0400BB89 RID: 48009
		[SerializeField]
		private Image _serviceBackgroud;

		// Token: 0x0400BB8A RID: 48010
		[SerializeField]
		private Image _selectedArrow;

		// Token: 0x0400BB8B RID: 48011
		[SerializeField]
		private TextMeshProUGUI _serviceText;

		// Token: 0x0400BB8C RID: 48012
		[SerializeField]
		private ColorMap _backColors;

		// Token: 0x0400BB8D RID: 48013
		[SerializeField]
		private ColorMap _textColors;

		// Token: 0x0400BB8E RID: 48014
		private Action<ServiceListItem> action_0;

		// Token: 0x0400BB8F RID: 48015
		[CompilerGenerated]
		private ServicesListView.ServiceInfo serviceInfo_0;
	}
}
