using System;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;

namespace EFT.UI.Screens
{
	// Token: 0x02001FBD RID: 8125
	public abstract class MatchmakerEftScreen<TController, TScreen> : EftScreen<TController, TScreen> where TController : GClass3912<TController, TScreen> where TScreen : EftScreen<TController, TScreen>
	{
		// Token: 0x0600FA94 RID: 64148 RVA: 0x005F94B8 File Offset: 0x005F76B8
		public override void Show(TController controller)
		{
			this._subCaption.text = controller.SessionMode.LocalizedEnum(null);
			this.MatchmakerPlayersController = controller.MatchmakerPlayersController;
			this.MatchmakerPlayersController.OnInviteAccepted += this.InviteAcceptedHandler;
			this.MatchmakerPlayersController.OnMatchingTypeUpdate += this.MatchingTypeUpdateHandler;
			this.UI.BindState<bool>(this.MatchmakerPlayersController.IsProcessingReadyButtonPress, new Action<bool>(this.method_3));
			this.UI.AddDisposable(new Action(this.method_4));
		}

		// Token: 0x0600FA95 RID: 64149 RVA: 0x00221412 File Offset: 0x0021F612
		public void method_3(bool isProcessingReady)
		{
			base.CanvasGroup.blocksRaycasts = !isProcessingReady;
		}

		// Token: 0x0600FA96 RID: 64150 RVA: 0x00221423 File Offset: 0x0021F623
		public virtual void InviteAcceptedHandler()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FA97 RID: 64151 RVA: 0x00221435 File Offset: 0x0021F635
		public virtual void MatchingTypeUpdateHandler(EMatchingType matchingType)
		{
			if (matchingType == EMatchingType.GroupPlayer)
			{
				this.ScreenController.CloseScreen();
			}
		}

		// Token: 0x0600FA98 RID: 64152 RVA: 0x0022144B File Offset: 0x0021F64B
		public MatchmakerEftScreen()
		{
		}

		// Token: 0x0600FA99 RID: 64153 RVA: 0x00221453 File Offset: 0x0021F653
		[CompilerGenerated]
		public void method_4()
		{
			this.MatchmakerPlayersController.OnInviteAccepted -= this.InviteAcceptedHandler;
			this.MatchmakerPlayersController.OnMatchingTypeUpdate -= this.MatchingTypeUpdateHandler;
		}

		// Token: 0x0400C099 RID: 49305
		[SerializeField]
		private TextMeshProUGUI _subCaption;

		// Token: 0x0400C09A RID: 49306
		protected MatchmakerPlayerControllerClass MatchmakerPlayersController;
	}
}
