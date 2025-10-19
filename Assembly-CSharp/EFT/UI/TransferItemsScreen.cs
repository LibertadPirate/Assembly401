using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT.HealthSystem;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Screens;
using JetBrains.Annotations;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F24 RID: 7972
	[UsedImplicitly]
	public class TransferItemsScreen : EftScreen<TransferItemsScreen.GClass3894, TransferItemsScreen>
	{
		// Token: 0x0600F59E RID: 62878 RVA: 0x0021D699 File Offset: 0x0021B899
		[UsedImplicitly]
		public void Awake()
		{
			this._acceptButton.OnClick.AddListener(new UnityAction(this.method_8));
			this._receiveAllButton.OnClick.AddListener(new UnityAction(this.method_6));
		}

		// Token: 0x0600F59F RID: 62879 RVA: 0x005E907C File Offset: 0x005E727C
		[UsedImplicitly]
		public void Update()
		{
			if (this.nullable_0 == null)
			{
				this._expirationTimePanel.gameObject.SetActive(false);
				return;
			}
			TimeSpan timeSpan = this.nullable_0.Value - EFTDateTimeClass.UtcNow;
			bool flag = timeSpan.TotalHours < (double)Singleton<BackendConfigSettingsClass>.Instance.MailItemsExpirationTimeLimitWarning;
			this._expirationTimePanel.gameObject.SetActive(flag);
			if (!flag)
			{
				return;
			}
			if (timeSpan.TotalSeconds < 1.0)
			{
				this.ScreenController.CloseScreenForced();
				this.itemUiContext_0.ShowMessageWindow("UI/TransferScreen/PackageHasExpired".Localized(null), null, null, "Incoming package".Localized(null), 0f, false, TextAlignmentOptions.Center);
				return;
			}
			this._expirationLabel.SetMonospaceText(timeSpan.RagfairDateFormatLong(), true);
		}

		// Token: 0x0600F5A0 RID: 62880 RVA: 0x0021D6D3 File Offset: 0x0021B8D3
		public override void Show(TransferItemsScreen.GClass3894 controller)
		{
			this.Show(controller.Messages, controller.HealthController, controller.InventoryController, controller.PlayerStash, controller.Session, controller.ExpirationTime);
		}

		// Token: 0x0600F5A1 RID: 62881 RVA: 0x005E9148 File Offset: 0x005E7348
		public void Show(IEnumerable<ChatMessageClass> messages, IHealthController healthController, InventoryController controller, StashItemClass playerStash, ISession session, DateTime? expirationTime)
		{
			Profile profile = session.Profile;
			this.ienumerable_0 = messages;
			this.inventoryController_0 = controller;
			this.compoundItem_0 = playerStash;
			this.nullable_0 = expirationTime;
			this.itemUiContext_0 = ItemUiContext.Instance;
			AddNoteOperationClass addNoteOperationClass = new AddNoteOperationClass(this.ienumerable_0.SelectMany(new Func<ChatMessageClass, IEnumerable<Item>>(TransferItemsScreen.Class3127.class3127_0.method_0)).Where(new Func<Item, bool>(TransferItemsScreen.Class3127.class3127_0.method_1)).ToArray<Item>(), 10, 25, true);
			this.UI.AddDisposable<AddNoteOperationClass>(addNoteOperationClass);
			this.stashGridClass = addNoteOperationClass.Grid;
			this.itemUiContext_0.Configure(controller, profile, session, session.InsuranceCompany, null, healthController, new CompoundItem[]
			{
				this.compoundItem_0
			}, EItemUiContextType.TransferItemsScreen, ECursorResult.ShowCursor, null, controller.Inventory.Equipment, null);
			this.action_0 = this.gclass1643_0.Bind(new Action<bool>(this.method_4));
			this.ShowGameObject(false);
			this._closeButton.gameObject.SetActive(false);
			this._stashPanel.Show(playerStash, this.inventoryController_0, new GClass3453(playerStash, EItemViewType.TransferPlayer), false, this.inventoryController_0.Inventory.SortingTable, SimpleStashPanel.EStashSearchAvailability.StashOnly, null, ItemsPanel.EItemsTab.Gear);
			this.method_3();
			this.itemContextAbstractClass = new GClass3464(this.dictionary_0, this.stashGridClass.ParentItem, EItemViewType.TransferTrader);
			this._itemsToTransferGridView.Show(this.stashGridClass, this.itemContextAbstractClass, this.inventoryController_0, this.itemUiContext_0, null, false);
		}

		// Token: 0x0600F5A2 RID: 62882 RVA: 0x005E92E0 File Offset: 0x005E74E0
		public void method_3()
		{
			this.dictionary_0.Clear();
			foreach (ChatMessageClass chatMessageClass in this.ienumerable_0)
			{
				if (chatMessageClass.HasRewards && chatMessageClass.MaxStorageTime > 0L)
				{
					TimeSpan value = chatMessageClass.ExpirationTime - EFTDateTimeClass.UtcNow;
					if (value.TotalHours <= (double)Singleton<BackendConfigSettingsClass>.Instance.MailItemsExpirationTimeLimitWarning)
					{
						foreach (Item key in chatMessageClass.Items.Stash.GetFirstLevelItems())
						{
							this.dictionary_0.Add(key, value);
						}
					}
				}
			}
		}

		// Token: 0x0600F5A3 RID: 62883 RVA: 0x0021D6FF File Offset: 0x0021B8FF
		public void method_4(bool isReceiving)
		{
			this._acceptButton.Interactable = !isReceiving;
			this._receiveAllButton.Interactable = !isReceiving;
		}

		// Token: 0x0600F5A4 RID: 62884 RVA: 0x005E93C8 File Offset: 0x005E75C8
		public Task<bool> method_5()
		{
			TransferItemsScreen.Struct1153 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.transferItemsScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TransferItemsScreen.Struct1153>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F5A5 RID: 62885 RVA: 0x005E940C File Offset: 0x005E760C
		public void method_6()
		{
			TransferItemsScreen.Struct1151 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.transferItemsScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TransferItemsScreen.Struct1151>(ref @struct);
		}

		// Token: 0x0600F5A6 RID: 62886 RVA: 0x005E9444 File Offset: 0x005E7644
		public Task method_7()
		{
			TransferItemsScreen.Struct1152 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.transferItemsScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<TransferItemsScreen.Struct1152>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F5A7 RID: 62887 RVA: 0x0021D71F File Offset: 0x0021B91F
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command == ECommand.Escape)
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.Block;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F5A8 RID: 62888 RVA: 0x005E9488 File Offset: 0x005E7688
		public override void Close()
		{
			if (this.ienumerable_0 != null)
			{
				foreach (ChatMessageClass chatMessageClass in this.ienumerable_0)
				{
					BindableEvent updateRewardStatus = chatMessageClass.UpdateRewardStatus;
					if (updateRewardStatus != null)
					{
						updateRewardStatus.Invoke();
					}
				}
			}
			this._stashPanel.Close();
			this._itemsToTransferGridView.Close();
			Action action = this.action_0;
			if (action != null)
			{
				action();
			}
			base.Close();
		}

		// Token: 0x0600F5AA RID: 62890 RVA: 0x0021D759 File Offset: 0x0021B959
		[CompilerGenerated]
		public void method_8()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0400BC8C RID: 48268
		private const string string_0 = "UI/TransferScreen/PackageHasExpired";

		// Token: 0x0400BC8D RID: 48269
		private const string string_1 = "You still have untransfered items. Are you sure you want to end the transfer? You will be able to return to this process later.";

		// Token: 0x0400BC8E RID: 48270
		[SerializeField]
		private SimpleStashPanel _stashPanel;

		// Token: 0x0400BC8F RID: 48271
		[SerializeField]
		private GridView _itemsToTransferGridView;

		// Token: 0x0400BC90 RID: 48272
		[SerializeField]
		private DefaultUIButton _closeButton;

		// Token: 0x0400BC91 RID: 48273
		[SerializeField]
		private DefaultUIButton _acceptButton;

		// Token: 0x0400BC92 RID: 48274
		[SerializeField]
		private DefaultUIButton _receiveAllButton;

		// Token: 0x0400BC93 RID: 48275
		[SerializeField]
		private GameObject _expirationTimePanel;

		// Token: 0x0400BC94 RID: 48276
		[SerializeField]
		private TextMeshProUGUI _expirationLabel;

		// Token: 0x0400BC95 RID: 48277
		private BindableStateClass<bool> gclass1643_0 = new BindableStateClass<bool>(false, null);

		// Token: 0x0400BC96 RID: 48278
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BC97 RID: 48279
		private IEnumerable<ChatMessageClass> ienumerable_0;

		// Token: 0x0400BC98 RID: 48280
		private InventoryController inventoryController_0;

		// Token: 0x0400BC99 RID: 48281
		private CompoundItem compoundItem_0;

		// Token: 0x0400BC9A RID: 48282
		private DateTime? nullable_0;

		// Token: 0x0400BC9B RID: 48283
		private StashGridClass stashGridClass;

		// Token: 0x0400BC9C RID: 48284
		private Action action_0;

		// Token: 0x0400BC9D RID: 48285
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400BC9E RID: 48286
		private Dictionary<Item, TimeSpan> dictionary_0 = new Dictionary<Item, TimeSpan>();

		// Token: 0x02003632 RID: 13874
		public class GClass3894 : CurrentScreenSingletonClass.GClass3861<TransferItemsScreen.GClass3894, TransferItemsScreen>
		{
			// Token: 0x17003478 RID: 13432
			// (get) Token: 0x060150AE RID: 86190 RVA: 0x0025CB1F File Offset: 0x0025AD1F
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.TransferItems;
				}
			}

			// Token: 0x17003479 RID: 13433
			// (get) Token: 0x060150AF RID: 86191 RVA: 0x0025CB23 File Offset: 0x0025AD23
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x060150B0 RID: 86192 RVA: 0x0025CB26 File Offset: 0x0025AD26
			public GClass3894(IEnumerable<ChatMessageClass> messages, IHealthController healthController, InventoryController inventoryController, StashItemClass playerStash, ISession session, DateTime? expirationTime = null)
			{
				this.Messages = messages;
				this.HealthController = healthController;
				this.InventoryController = inventoryController;
				this.PlayerStash = playerStash;
				this.Session = session;
				this.ExpirationTime = expirationTime;
			}

			// Token: 0x060150B1 RID: 86193 RVA: 0x00708764 File Offset: 0x00706964
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				TransferItemsScreen.GClass3894.Struct1150 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3894_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TransferItemsScreen.GClass3894.Struct1150>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060150B2 RID: 86194 RVA: 0x0025CB5B File Offset: 0x0025AD5B
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_11(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011C7B RID: 72827
			public readonly IEnumerable<ChatMessageClass> Messages;

			// Token: 0x04011C7C RID: 72828
			public readonly IHealthController HealthController;

			// Token: 0x04011C7D RID: 72829
			public readonly InventoryController InventoryController;

			// Token: 0x04011C7E RID: 72830
			public readonly StashItemClass PlayerStash;

			// Token: 0x04011C7F RID: 72831
			public readonly ISession Session;

			// Token: 0x04011C80 RID: 72832
			public readonly DateTime? ExpirationTime;
		}

		// Token: 0x02003633 RID: 13875
		[CompilerGenerated]
		[Serializable]
		public class Class3127
		{
			// Token: 0x060150B5 RID: 86197 RVA: 0x0025CB78 File Offset: 0x0025AD78
			public IEnumerable<Item> method_0(ChatMessageClass message)
			{
				if (message == null)
				{
					return null;
				}
				GClass1065 items = message.Items;
				if (items == null)
				{
					return null;
				}
				StashItemClass stash = items.Stash;
				if (stash == null)
				{
					return null;
				}
				return stash.Grid.Items;
			}

			// Token: 0x060150B6 RID: 86198 RVA: 0x0025CBA0 File Offset: 0x0025ADA0
			public bool method_1(Item item)
			{
				return !item.QuestItem;
			}

			// Token: 0x04011C81 RID: 72833
			public static readonly TransferItemsScreen.Class3127 class3127_0 = new TransferItemsScreen.Class3127();

			// Token: 0x04011C82 RID: 72834
			public static Func<ChatMessageClass, IEnumerable<Item>> func_0;

			// Token: 0x04011C83 RID: 72835
			public static Func<Item, bool> func_1;
		}

		// Token: 0x02003634 RID: 13876
		[CompilerGenerated]
		public class Class3128
		{
			// Token: 0x060150B8 RID: 86200 RVA: 0x0025CBB3 File Offset: 0x0025ADB3
			public void method_0()
			{
				this.taskSource.SetResult(true);
			}

			// Token: 0x060150B9 RID: 86201 RVA: 0x0025CBC1 File Offset: 0x0025ADC1
			public void method_1()
			{
				this.taskSource.SetResult(false);
			}

			// Token: 0x04011C84 RID: 72836
			public TaskCompletionSource<bool> taskSource;
		}
	}
}
