using System;
using System.Runtime.CompilerServices;
using EFT.Communications;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Chat
{
	// Token: 0x02002055 RID: 8277
	public class ProfileEventView : UIElement
	{
		// Token: 0x06010185 RID: 65925 RVA: 0x006133B4 File Offset: 0x006115B4
		public void Show(ProfileChangeEvent profileEvent)
		{
			this.UI.Dispose();
			base.ShowGameObject();
			this.profileChangeEvent_0 = profileEvent;
			this.profileChangeEvent_0.OnUpdate += this.method_0;
			this.UI.AddDisposable(new Action(this.method_2));
			this.UI.SubscribeEvent(this._applyButton.OnClick, new UnityAction(this.method_1));
			this.method_0();
		}

		// Token: 0x06010186 RID: 65926 RVA: 0x00613430 File Offset: 0x00611630
		public void method_0()
		{
			this._applyButton.Interactable = !this.profileChangeEvent_0.Redeemed;
			this._canvasGroup.alpha = (this.profileChangeEvent_0.Redeemed ? 0.5f : 1f);
			this._description.text = this.profileChangeEvent_0.Description;
		}

		// Token: 0x06010187 RID: 65927 RVA: 0x00226D14 File Offset: 0x00224F14
		public void method_1()
		{
			OnEventClass<ProfileChangeEvent> onRedeem = this.OnRedeem;
			if (onRedeem == null)
			{
				return;
			}
			onRedeem.Invoke(this.profileChangeEvent_0);
		}

		// Token: 0x06010189 RID: 65929 RVA: 0x00226D3F File Offset: 0x00224F3F
		[CompilerGenerated]
		public void method_2()
		{
			this.profileChangeEvent_0.OnUpdate -= this.method_0;
		}

		// Token: 0x0400C5B1 RID: 50609
		[SerializeField]
		private TextMeshProUGUI _description;

		// Token: 0x0400C5B2 RID: 50610
		[SerializeField]
		private DefaultUIButton _applyButton;

		// Token: 0x0400C5B3 RID: 50611
		[SerializeField]
		private CanvasGroup _canvasGroup;

		// Token: 0x0400C5B4 RID: 50612
		[NonSerialized]
		public OnEventClass<ProfileChangeEvent> OnRedeem = new OnEventClass<ProfileChangeEvent>();

		// Token: 0x0400C5B5 RID: 50613
		private ProfileChangeEvent profileChangeEvent_0;
	}
}
