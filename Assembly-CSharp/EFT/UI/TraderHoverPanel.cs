using System;
using System.Collections.Generic;
using Comfort.Common;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001F19 RID: 7961
	public class TraderHoverPanel : UIElement, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
	{
		// Token: 0x0600F51D RID: 62749 RVA: 0x005E70B8 File Offset: 0x005E52B8
		public void Awake()
		{
			foreach (CustomTextMeshProUGUI customTextMeshProUGUI in this._labels)
			{
				this.dictionary_0.Add(customTextMeshProUGUI, customTextMeshProUGUI.color);
			}
		}

		// Token: 0x0600F51E RID: 62750 RVA: 0x0021D013 File Offset: 0x0021B213
		public void Show(Action onClick)
		{
			this.action_0 = onClick;
		}

		// Token: 0x0600F51F RID: 62751 RVA: 0x005E70F0 File Offset: 0x005E52F0
		public void OnPointerEnter([NotNull] PointerEventData eventData)
		{
			this._buttonImage.color = this._selectedColor;
			foreach (KeyValuePair<CustomTextMeshProUGUI, Color> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Key.color = this._defaultTextColor;
			}
		}

		// Token: 0x0600F520 RID: 62752 RVA: 0x005E7160 File Offset: 0x005E5360
		public void OnPointerExit([NotNull] PointerEventData eventData)
		{
			this._buttonImage.color = this._defaultColor;
			foreach (KeyValuePair<CustomTextMeshProUGUI, Color> keyValuePair in this.dictionary_0)
			{
				keyValuePair.Key.color = keyValuePair.Value;
			}
		}

		// Token: 0x0600F521 RID: 62753 RVA: 0x0021D01C File Offset: 0x0021B21C
		public void OnPointerClick([NotNull] PointerEventData eventData)
		{
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuTraderPress);
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0600F522 RID: 62754 RVA: 0x0021D03A File Offset: 0x0021B23A
		public override void Close()
		{
			this.dictionary_0.Clear();
			base.Close();
		}

		// Token: 0x0400BBEF RID: 48111
		[SerializeField]
		private Image _buttonImage;

		// Token: 0x0400BBF0 RID: 48112
		[SerializeField]
		private Color _defaultColor;

		// Token: 0x0400BBF1 RID: 48113
		[SerializeField]
		private Color _selectedColor;

		// Token: 0x0400BBF2 RID: 48114
		[SerializeField]
		private Color _defaultTextColor;

		// Token: 0x0400BBF3 RID: 48115
		[SerializeField]
		private CustomTextMeshProUGUI[] _labels;

		// Token: 0x0400BBF4 RID: 48116
		private readonly Dictionary<CustomTextMeshProUGUI, Color> dictionary_0 = new Dictionary<CustomTextMeshProUGUI, Color>();

		// Token: 0x0400BBF5 RID: 48117
		private Action action_0;
	}
}
