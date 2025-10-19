using System;
using Diz.Binding;
using EFT.Dialogs;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UI
{
	// Token: 0x02001D51 RID: 7505
	[UsedImplicitly]
	public class DialogPlayerLineView : UIElement
	{
		// Token: 0x170027B1 RID: 10161
		// (get) Token: 0x0600E5B5 RID: 58805 RVA: 0x00210C66 File Offset: 0x0020EE66
		public IBindableEvent OnClick
		{
			get
			{
				return this.bindableEvent_0;
			}
		}

		// Token: 0x0600E5B6 RID: 58806 RVA: 0x005AA2C4 File Offset: 0x005A84C4
		public void Show(GClass3666 line)
		{
			this.UI.Dispose();
			this._text.text = line.DescriptionLocalized;
			this._background.color = ((line.DialogSide == EDialogSide.Player) ? DialogTreeView.UserColor : DialogTreeView.TraderColor);
			this.UI.SubscribeEvent(this._button.onClick, new UnityAction(this.bindableEvent_0.Invoke));
			base.ShowGameObject();
		}

		// Token: 0x0400ADE3 RID: 44515
		[SerializeField]
		[UsedImplicitly]
		private Graphic _background;

		// Token: 0x0400ADE4 RID: 44516
		[SerializeField]
		[UsedImplicitly]
		private Button _button;

		// Token: 0x0400ADE5 RID: 44517
		[SerializeField]
		[UsedImplicitly]
		private TMP_Text _text;

		// Token: 0x0400ADE6 RID: 44518
		private readonly BindableEvent bindableEvent_0 = new BindableEvent();
	}
}
