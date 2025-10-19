using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Insurance;
using EFT.UI.Screens;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI.Matchmaker
{
	// Token: 0x02001FEF RID: 8175
	public class MatchmakerInsuranceScreen : MatchmakerEftScreen<MatchmakerInsuranceScreen.GClass3913, MatchmakerInsuranceScreen>
	{
		// Token: 0x0600FCFA RID: 64762 RVA: 0x006002C0 File Offset: 0x005FE4C0
		public void Awake()
		{
			this.dictionary_0 = new Dictionary<MatchmakerInsuranceScreen.EInsuranceTab, Tab>
			{
				{
					MatchmakerInsuranceScreen.EInsuranceTab.Insured,
					this._insuredTab
				},
				{
					MatchmakerInsuranceScreen.EInsuranceTab.ToInsure,
					this._toInsureTab
				}
			};
			this.gclass3808_0 = new GClass3808(this.dictionary_0.Values.ToArray<Tab>(), this._toInsureTab, true);
			this._toInsureTab.Init(new GClass3806(this._itemsToInsureScreen));
			this._insuredTab.Init(new GClass3806(this._insuredItemsScreen));
			this._insureButton.OnClick.AddListener(new UnityAction(this.method_7));
			this._insureButton.SetHeaderText("INSURE", 36);
			this._nextButton.OnClick.AddListener(new UnityAction(this.method_9));
			this._backButton.OnClick.AddListener(new UnityAction(this.method_10));
			this._readyButton.OnClick.AddListener(new UnityAction(this.method_11));
		}

		// Token: 0x0600FCFB RID: 64763 RVA: 0x00222F90 File Offset: 0x00221190
		public override void Show(MatchmakerInsuranceScreen.GClass3913 controller)
		{
			base.Show(controller);
			this.Show(controller.QuestController, controller.HealthController, controller.InventoryController, controller.Session);
		}

		// Token: 0x0600FCFC RID: 64764 RVA: 0x006003C4 File Offset: 0x005FE5C4
		public void Show(AbstractQuestControllerClass questController, IHealthController healthController, InventoryController controller, ISession session)
		{
			this.ShowGameObject(false);
			this.iSession = session;
			this.insuranceCompanyClass = session.InsuranceCompany;
			Profile profile = session.Profile;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.itemUiContext_0.Configure(controller, profile, this.iSession, this.insuranceCompanyClass, null, healthController, null, EItemUiContextType.InsuranceScreen, ECursorResult.ShowCursor, null, null, questController);
			this._itemsToInsureScreen.Show(profile, controller, controller.Inventory.Equipment, this.insuranceCompanyClass, this.itemUiContext_0);
			this._insuredItemsScreen.Show(this.insuranceCompanyClass);
			this._toInsureTab.Deselect().HandleExceptions();
			this._insuredTab.Deselect().HandleExceptions();
			this.gclass3808_0.Show(this._toInsureTab, true);
			this.MatchmakerPlayersController.OnRaidReadyStatusChanged += this.method_5;
			this._itemsToInsureScreen.OnInsuranceAvailableChanged += this.method_6;
			this.UI.AddDisposable(new Action(this.method_12));
		}

		// Token: 0x0600FCFD RID: 64765 RVA: 0x00222FB7 File Offset: 0x002211B7
		public void method_5(GroupPlayerViewModelClass player, bool _)
		{
			if (player.AccountId == this.MatchmakerPlayersController.CurrentProfileAid)
			{
				return;
			}
			if (!this.MatchmakerPlayersController.LeaderRaidReadyStatus)
			{
				this.ScreenController.CloseScreen();
			}
		}

		// Token: 0x0600FCFE RID: 64766 RVA: 0x00222FEA File Offset: 0x002211EA
		public void method_6(bool available)
		{
			this._insureButton.Interactable = available;
		}

		// Token: 0x0600FCFF RID: 64767 RVA: 0x006004D0 File Offset: 0x005FE6D0
		public void method_7()
		{
			MatchmakerInsuranceScreen.Class3316 @class = new MatchmakerInsuranceScreen.Class3316();
			@class.matchmakerInsuranceScreen_0 = this;
			@class.allItemsToInsure = this.insuranceCompanyClass.AllItemsToInsure;
			if (@class.allItemsToInsure.Count <= 0)
			{
				return;
			}
			if (this.insuranceCompanyClass.ItemsPrice(@class.allItemsToInsure) > this.insuranceCompanyClass.SelectedInsurer.Settings.Insurance.MinPayment)
			{
				this.method_8(new Action(@class.method_0), this.insuranceCompanyClass.AllItemsToInsure.Count);
				return;
			}
			NotificationManagerClass.DisplayWarningNotification("Price of all items to insure must be more than minimum payment".Localized(null), ENotificationDurationType.Default);
		}

		// Token: 0x0600FD00 RID: 64768 RVA: 0x0060056C File Offset: 0x005FE76C
		public void method_8(Action acceptAction, int itemsToInsureCount)
		{
			ItemUiContext.Instance.ShowMessageWindow(string.Format("Are you sure you want to insure {0} items?".Localized(null), itemsToInsureCount.ToString()), acceptAction, new Action(MatchmakerInsuranceScreen.Class3315.class3315_0.method_0), null, 0f, false, TextAlignmentOptions.Center);
		}

		// Token: 0x0600FD01 RID: 64769 RVA: 0x00222FF8 File Offset: 0x002211F8
		public override void Close()
		{
			this._itemsToInsureScreen.Close();
			this._insuredItemsScreen.Close();
			base.Close();
		}

		// Token: 0x0600FD02 RID: 64770 RVA: 0x00223016 File Offset: 0x00221216
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600FD04 RID: 64772 RVA: 0x00223049 File Offset: 0x00221249
		[CompilerGenerated]
		public void method_9()
		{
			this.ScreenController.ShowNextScreen();
		}

		// Token: 0x0600FD05 RID: 64773 RVA: 0x00223056 File Offset: 0x00221256
		[CompilerGenerated]
		public void method_10()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600FD06 RID: 64774 RVA: 0x00223063 File Offset: 0x00221263
		[CompilerGenerated]
		public void method_11()
		{
			this.ScreenController.method_11();
		}

		// Token: 0x0600FD07 RID: 64775 RVA: 0x00223070 File Offset: 0x00221270
		[CompilerGenerated]
		public void method_12()
		{
			this.MatchmakerPlayersController.OnRaidReadyStatusChanged -= this.method_5;
			this._itemsToInsureScreen.OnInsuranceAvailableChanged -= this.method_6;
		}

		// Token: 0x0400C22F RID: 49711
		[SerializeField]
		private Tab _insuredTab;

		// Token: 0x0400C230 RID: 49712
		[SerializeField]
		private Tab _toInsureTab;

		// Token: 0x0400C231 RID: 49713
		[SerializeField]
		private ItemsToInsureScreen _itemsToInsureScreen;

		// Token: 0x0400C232 RID: 49714
		[SerializeField]
		private InsuredItemsScreen _insuredItemsScreen;

		// Token: 0x0400C233 RID: 49715
		[SerializeField]
		private DefaultUIButton _readyButton;

		// Token: 0x0400C234 RID: 49716
		[SerializeField]
		private DefaultUIButton _nextButton;

		// Token: 0x0400C235 RID: 49717
		[SerializeField]
		private DefaultUIButton _insureButton;

		// Token: 0x0400C236 RID: 49718
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400C237 RID: 49719
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400C238 RID: 49720
		private Dictionary<MatchmakerInsuranceScreen.EInsuranceTab, Tab> dictionary_0;

		// Token: 0x0400C239 RID: 49721
		private GClass3808 gclass3808_0;

		// Token: 0x0400C23A RID: 49722
		private ISession iSession;

		// Token: 0x0400C23B RID: 49723
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x02003738 RID: 14136
		public enum EInsuranceTab
		{
			// Token: 0x04011FB8 RID: 73656
			Insured,
			// Token: 0x04011FB9 RID: 73657
			ToInsure
		}

		// Token: 0x02003739 RID: 14137
		public class GClass3913 : GClass3912<MatchmakerInsuranceScreen.GClass3913, MatchmakerInsuranceScreen>
		{
			// Token: 0x170034D6 RID: 13526
			// (get) Token: 0x06015408 RID: 87048 RVA: 0x0025EF79 File Offset: 0x0025D179
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.Insurance;
				}
			}

			// Token: 0x170034D7 RID: 13527
			// (get) Token: 0x06015409 RID: 87049 RVA: 0x0025EF7D File Offset: 0x0025D17D
			public override EStateSwitcher ShowEnvironment
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170034D8 RID: 13528
			// (get) Token: 0x0601540A RID: 87050 RVA: 0x0025EF80 File Offset: 0x0025D180
			public override EStateSwitcher ShowEnvironmentCamera
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170034D9 RID: 13529
			// (get) Token: 0x0601540B RID: 87051 RVA: 0x0025EF83 File Offset: 0x0025D183
			public override bool KeyScreen
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0601540C RID: 87052 RVA: 0x0025EF86 File Offset: 0x0025D186
			public GClass3913(AbstractQuestControllerClass questController, IHealthController healthController, InventoryController inventoryController, ISession session, MatchmakerPlayerControllerClass matchmakerPlayersController) : base(matchmakerPlayersController, session.SessionMode)
			{
				this.HealthController = healthController;
				this.InventoryController = inventoryController;
				this.Session = session;
				this.QuestController = questController;
			}

			// Token: 0x0601540D RID: 87053 RVA: 0x0025EFB4 File Offset: 0x0025D1B4
			public override void CloseAction(bool moveForward)
			{
				this.Session.FlushOperationQueue().HandleExceptions();
			}

			// Token: 0x0601540E RID: 87054 RVA: 0x0070F9B4 File Offset: 0x0070DBB4
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				MatchmakerInsuranceScreen.GClass3913.Struct1209 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3913_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<MatchmakerInsuranceScreen.GClass3913.Struct1209>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x0601540F RID: 87055 RVA: 0x0025EFC6 File Offset: 0x0025D1C6
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_13(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011FBA RID: 73658
			public readonly IHealthController HealthController;

			// Token: 0x04011FBB RID: 73659
			public readonly InventoryController InventoryController;

			// Token: 0x04011FBC RID: 73660
			public readonly ISession Session;

			// Token: 0x04011FBD RID: 73661
			public readonly AbstractQuestControllerClass QuestController;
		}

		// Token: 0x0200373A RID: 14138
		[CompilerGenerated]
		[Serializable]
		public class Class3315
		{
			// Token: 0x06015412 RID: 87058 RVA: 0x0025EFE3 File Offset: 0x0025D1E3
			public void method_0()
			{
			}

			// Token: 0x04011FBE RID: 73662
			public static readonly MatchmakerInsuranceScreen.Class3315 class3315_0 = new MatchmakerInsuranceScreen.Class3315();

			// Token: 0x04011FBF RID: 73663
			public static Action action_0;
		}

		// Token: 0x0200373B RID: 14139
		[CompilerGenerated]
		public class Class3316
		{
			// Token: 0x06015414 RID: 87060 RVA: 0x0070FA00 File Offset: 0x0070DC00
			public void method_0()
			{
				InsuranceCompanyClass insuranceCompanyClass = this.matchmakerInsuranceScreen_0.insuranceCompanyClass;
				List<ItemClass> items = this.allItemsToInsure;
				Callback callback;
				if ((callback = this.callback_0) == null)
				{
					callback = (this.callback_0 = new Callback(this.method_1));
				}
				insuranceCompanyClass.InsureItems(items, callback);
			}

			// Token: 0x06015415 RID: 87061 RVA: 0x0025EFED File Offset: 0x0025D1ED
			public void method_1(IResult result)
			{
				if (!result.Succeed)
				{
					return;
				}
				this.matchmakerInsuranceScreen_0.gclass3808_0.TryHide().HandleExceptions();
				this.matchmakerInsuranceScreen_0.gclass3808_0.Show(this.matchmakerInsuranceScreen_0._insuredTab, true);
			}

			// Token: 0x04011FC0 RID: 73664
			public MatchmakerInsuranceScreen matchmakerInsuranceScreen_0;

			// Token: 0x04011FC1 RID: 73665
			public List<ItemClass> allItemsToInsure;

			// Token: 0x04011FC2 RID: 73666
			public Callback callback_0;
		}
	}
}
