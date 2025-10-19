using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001F33 RID: 7987
	[UsedImplicitly]
	public class DropDownBoxNewStyle : BaseDropDownBox
	{
		// Token: 0x0600F638 RID: 63032 RVA: 0x0021DE7A File Offset: 0x0021C07A
		public override void Show(IEnumerable<string> values, Func<int, bool> validator = null)
		{
			base.Show(values, validator);
			this.UI.SubscribeEvent(this._mainButton.OnClick, new Action(this.method_4));
		}

		// Token: 0x0600F639 RID: 63033 RVA: 0x005EA88C File Offset: 0x005E8A8C
		public override void SetPanelState(bool open)
		{
			this._upArrows.SetActive(open);
			this._downArrows.SetActive(!open);
			base.OpenPanel.gameObject.SetActive(open);
			base.OpenPanel.SetParent(open ? this._listContainer : base.transform, false);
			base.OpenPanel.anchorMin = Vector2.zero;
			base.OpenPanel.anchorMax = Vector2.one;
			base.OpenPanel.offsetMin = Vector2.zero;
			base.OpenPanel.offsetMin = Vector2.zero;
		}

		// Token: 0x0600F63A RID: 63034 RVA: 0x005EA924 File Offset: 0x005E8B24
		public override void SetTextInternal(string text)
		{
			foreach (TMP_Text tmp_Text in this._labels)
			{
				tmp_Text.text = text;
			}
		}

		// Token: 0x0600F63C RID: 63036 RVA: 0x0021DEAE File Offset: 0x0021C0AE
		[CompilerGenerated]
		public void method_4()
		{
			base.SetState(!base.CurrentState);
		}

		// Token: 0x0400BCE3 RID: 48355
		[SerializeField]
		private List<TMP_Text> _labels;

		// Token: 0x0400BCE4 RID: 48356
		[SerializeField]
		private RectTransform _listContainer;

		// Token: 0x0400BCE5 RID: 48357
		[SerializeField]
		private DefaultUiButtonNewStyle _mainButton;

		// Token: 0x0400BCE6 RID: 48358
		[SerializeField]
		private GameObject _upArrows;

		// Token: 0x0400BCE7 RID: 48359
		[SerializeField]
		private GameObject _downArrows;
	}
}
