using System;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001D72 RID: 7538
	public class TraderDialogScreen : BaseDialogScreen<TraderDialogScreen.BTRDialogClass, TraderDialogScreen>
	{
		// Token: 0x0600E69D RID: 59037 RVA: 0x005AD3D0 File Offset: 0x005AB5D0
		public override void Show(TraderDialogScreen.BTRDialogClass controller)
		{
			this.profile_0 = controller.Profile;
			this.mongoID_0 = controller.TraderId;
			this.nullable_0 = controller.DialogId;
			this.inventoryController_0 = controller.InventoryController;
			this.abstractQuestControllerClass = controller.QuestController;
			this.ginterface462_0 = controller.AnimationController;
			this.dialogController = controller.DialogController;
			this.UI.AddDisposable<TraderDialogWindow>(this._dialogWindow);
			this.UI.AddDisposable<SubtitlesView>(this._subtitlesView);
			this.method_4();
			this.method_5();
			if (MonoBehaviourSingleton<GameUI>.Instantiated)
			{
				ExtractionTimersPanel timerPanel = MonoBehaviourSingleton<GameUI>.Instance.TimerPanel;
				timerPanel.Reveal();
				this.UI.AddDisposable(new Action(timerPanel.Hide));
			}
			this.ShowGameObject(false);
		}

		// Token: 0x0600E69E RID: 59038 RVA: 0x00211856 File Offset: 0x0020FA56
		public void method_4()
		{
			this._subtitlesView.Show(ESubtitlesSource.Common);
		}

		// Token: 0x0600E69F RID: 59039 RVA: 0x005AD49C File Offset: 0x005AB69C
		public void method_5()
		{
			this.dialogController.OnActionFinished += this.method_6;
			this.UI.AddDisposable(new Action(this.method_10));
			Profile.TraderInfo traderInfo = this.profile_0.TradersInfo[this.mongoID_0];
			this._dialogWindow.Show(this.dialogController, traderInfo);
			string a = this.mongoID_0;
			if (!(a == "638f541a29ffd1183d187f57") && !(a == "656f0f98d80a697f855d34b1") && !(a == "54cb50c76803fa8b248b4571") && !(a == "54cb57776803fa99248b456e"))
			{
				throw new Exception("Unable to find trader controller for trader: " + this.mongoID_0);
			}
			this.dialogController.StartDialog(this.mongoID_0, this.nullable_0, this.ginterface462_0);
		}

		// Token: 0x0600E6A0 RID: 59040 RVA: 0x005AD578 File Offset: 0x005AB778
		public void method_6(GClass3629 action)
		{
			GClass3629.EActionType type = action.Type;
			if (type == GClass3629.EActionType.QuitAction)
			{
				this.method_8();
				return;
			}
			if (type != GClass3629.EActionType.PurchaseService)
			{
				return;
			}
			this.method_7(action);
		}

		// Token: 0x0600E6A1 RID: 59041 RVA: 0x005AD5A4 File Offset: 0x005AB7A4
		public void method_7(GClass3629 action)
		{
			GClass3631 gclass = action as GClass3631;
			if (gclass == null)
			{
				Debug.LogError(string.Format("Wrong action type: {0}", action.Type));
				return;
			}
			if (gclass.ServiceType == ETraderServiceType.BtrItemsDelivery)
			{
				new TransferItemsInRaidScreen.GClass3893(this.profile_0, this.inventoryController_0, this.abstractQuestControllerClass, new InsuranceCompanyClass(null, this.profile_0), Singleton<GameWorld>.Instance.BtrController.TransferItemsController).ShowScreen(EScreenState.Queued);
			}
		}

		// Token: 0x0600E6A2 RID: 59042 RVA: 0x00211864 File Offset: 0x0020FA64
		public void method_8()
		{
			TraderDialogScreen.BTRDialogClass screenController = this.ScreenController;
			if (screenController == null)
			{
				return;
			}
			screenController.CloseScreen();
		}

		// Token: 0x0600E6A3 RID: 59043 RVA: 0x00211876 File Offset: 0x0020FA76
		public void method_9()
		{
			this.dialogController.StopDialog();
			this.dialogController.Dispose();
		}

		// Token: 0x0600E6A4 RID: 59044 RVA: 0x0021188E File Offset: 0x0020FA8E
		public override void Close()
		{
			this.dialogController.StopDialog();
			this.dialogController.Dispose();
			base.Close();
		}

		// Token: 0x0600E6A6 RID: 59046 RVA: 0x002118B4 File Offset: 0x0020FAB4
		[CompilerGenerated]
		public void method_10()
		{
			this.dialogController.OnActionFinished -= this.method_6;
		}

		// Token: 0x0400AEA1 RID: 44705
		[SerializeField]
		private SubtitlesView _subtitlesView;

		// Token: 0x0400AEA2 RID: 44706
		[SerializeField]
		private TraderDialogWindow _dialogWindow;

		// Token: 0x0400AEA3 RID: 44707
		private Profile profile_0;

		// Token: 0x0400AEA4 RID: 44708
		private MongoID mongoID_0;

		// Token: 0x0400AEA5 RID: 44709
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400AEA6 RID: 44710
		private InventoryController inventoryController_0;

		// Token: 0x0400AEA7 RID: 44711
		private GInterface462 ginterface462_0;

		// Token: 0x0400AEA8 RID: 44712
		private MongoID? nullable_0;

		// Token: 0x020033BC RID: 13244
		public class BTRDialogClass : CurrentScreenSingletonClass.GClass3861<TraderDialogScreen.BTRDialogClass, TraderDialogScreen>
		{
			// Token: 0x0601493E RID: 84286 RVA: 0x006F32B0 File Offset: 0x006F14B0
			public BTRDialogClass(Profile profile, string traderId, AbstractQuestControllerClass questController, InventoryController inventoryController, GInterface462 animationController, GClass3617 dialogController, MongoID? dialogId = null)
			{
				this.Profile = profile;
				this.TraderId = traderId;
				this.DialogId = dialogId;
				this.QuestController = questController;
				this.InventoryController = inventoryController;
				this.AnimationController = animationController;
				this.DialogController = (GClass3619)dialogController;
			}

			// Token: 0x1700338C RID: 13196
			// (get) Token: 0x0601493F RID: 84287 RVA: 0x002576C0 File Offset: 0x002558C0
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.TraderDialog;
				}
			}

			// Token: 0x1700338D RID: 13197
			// (get) Token: 0x06014940 RID: 84288 RVA: 0x002576C4 File Offset: 0x002558C4
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x1700338E RID: 13198
			// (get) Token: 0x06014941 RID: 84289 RVA: 0x002576C7 File Offset: 0x002558C7
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x1700338F RID: 13199
			// (get) Token: 0x06014942 RID: 84290 RVA: 0x002576CA File Offset: 0x002558CA
			public override EStateSwitcher IgnorePlayerInput
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x040113EA RID: 70634
			public readonly Profile Profile;

			// Token: 0x040113EB RID: 70635
			public readonly string TraderId;

			// Token: 0x040113EC RID: 70636
			public readonly AbstractQuestControllerClass QuestController;

			// Token: 0x040113ED RID: 70637
			public readonly InventoryController InventoryController;

			// Token: 0x040113EE RID: 70638
			public readonly GInterface462 AnimationController;

			// Token: 0x040113EF RID: 70639
			public readonly GClass3619 DialogController;

			// Token: 0x040113F0 RID: 70640
			public readonly MongoID? DialogId;
		}
	}
}
