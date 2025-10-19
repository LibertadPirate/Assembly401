using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using EFT.Communications;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UI
{
	// Token: 0x02001F22 RID: 7970
	[UsedImplicitly]
	public class TransferItemsInRaidScreen : EftScreen<TransferItemsInRaidScreen.GClass3893, TransferItemsInRaidScreen>
	{
		// Token: 0x0600F584 RID: 62852 RVA: 0x0021D55D File Offset: 0x0021B75D
		public override void Show(TransferItemsInRaidScreen.GClass3893 controller)
		{
			this.Show(controller.InventoryController, controller.QuestController, controller.Profile, controller.Insurance, controller.TransferController);
		}

		// Token: 0x0600F585 RID: 62853 RVA: 0x005E8A30 File Offset: 0x005E6C30
		public void Show(InventoryController inventoryController, AbstractQuestControllerClass questController, Profile profile, InsuranceCompanyClass insurance, TransferItemsControllerAbstractClass transferController)
		{
			this.UI.Dispose();
			this.inventoryController_0 = inventoryController;
			this.transferItemsControllerAbstractClass = transferController;
			Player.PlayerInventoryController playerInventoryController = this.inventoryController_0 as Player.PlayerInventoryController;
			if (playerInventoryController != null)
			{
				playerInventoryController.SetNextProcessLocked(true);
			}
			this.abstractQuestControllerClass = questController;
			this.inventory_0 = this.inventoryController_0.Inventory;
			this.itemUiContext_0 = ItemUiContext.Instance;
			this.profile_0 = profile;
			this.skillManager_0 = this.profile_0.Skills;
			this.insuranceCompanyClass = insurance;
			this.bool_1 = false;
			this.inventoryController_0.StopProcesses();
			this.itemUiContext_0.CloseAllWindows();
			this.ShowGameObject(false);
			CameraClass.Instance.Blur(true, 0.5f);
			GClass3451<InventoryEquipment> gclass = new GClass3451<InventoryEquipment>(this.inventory_0.Equipment, EItemViewType.InventoryWithoutDiscard);
			this.UI.AddDisposable<EquipmentTab>(this._equipmentPanel);
			this._equipmentPanel.Show(gclass, this.inventory_0.Equipment, this.inventoryController_0, this.skillManager_0, this.insuranceCompanyClass, true);
			this.UI.AddDisposable<ContainersPanel>(this._containersPanel);
			this._containersPanel.Close();
			this._containersPanel.Show(gclass, this.inventory_0.Equipment, this.inventoryController_0, this.skillManager_0, this.insuranceCompanyClass, true);
			this.stashItemClass = this.transferItemsControllerAbstractClass.GetOrAddTransferContainer(profile.ProfileId);
			this.UI.AddDisposable<TransferItemsPanel>(this._transferItemsPanel);
			this.UI.SubscribeEvent(this._transferItemsPanel.OnApplyTransfer, new Action(this.method_4));
			this._transferItemsPanel.Show(this.stashItemClass, gclass, this.inventoryController_0, transferController);
			ItemUiContext.Instance.Configure(inventoryController, profile, null, new InsuranceCompanyClass(null, this.profile_0), null, null, new CompoundItem[]
			{
				this.stashItemClass
			}, EItemUiContextType.InventoryScreen, ECursorResult.Ignore, null, inventoryController.Inventory.Equipment, null);
			TransferItemsControllerAbstractClass transferItemsControllerAbstractClass = this.transferItemsControllerAbstractClass;
			transferItemsControllerAbstractClass.OnCautionState = (Action)Delegate.Combine(transferItemsControllerAbstractClass.OnCautionState, new Action(this.method_3));
			this.UI.AddDisposable(new Action(this.method_6));
			this.UI.SubscribeEvent(this._closeScreenButton.OnClick, new UnityAction(this.method_5));
		}

		// Token: 0x0600F586 RID: 62854 RVA: 0x0021D583 File Offset: 0x0021B783
		public void method_3()
		{
			NotificationManagerClass.DisplayWarningNotification("TransferScreen/BtrCaution".Localized(null), ENotificationDurationType.Long);
		}

		// Token: 0x0600F587 RID: 62855 RVA: 0x005E8C78 File Offset: 0x005E6E78
		public void method_4()
		{
			TransferItemsInRaidScreen.Struct1148 @struct;
			@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
			@struct.transferItemsInRaidScreen_0 = this;
			@struct.int_0 = -1;
			@struct.asyncVoidMethodBuilder_0.Start<TransferItemsInRaidScreen.Struct1148>(ref @struct);
		}

		// Token: 0x0600F588 RID: 62856 RVA: 0x0021D596 File Offset: 0x0021B796
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.ToggleInventory))
			{
				return InputNode.ETranslateResult.Block;
			}
			if (command.IsCommand(ECommand.Escape))
			{
				this.method_5();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600F589 RID: 62857 RVA: 0x0021D5BC File Offset: 0x0021B7BC
		public void method_5()
		{
			this.ScreenController.CloseScreen();
		}

		// Token: 0x0600F58A RID: 62858 RVA: 0x005E8CB0 File Offset: 0x005E6EB0
		public override void Close()
		{
			base.Close();
			Player.PlayerInventoryController playerInventoryController = this.inventoryController_0 as Player.PlayerInventoryController;
			if (playerInventoryController != null)
			{
				playerInventoryController.SetNextProcessLocked(true);
			}
			InventoryController inventoryController = this.inventoryController_0;
			if (inventoryController != null)
			{
				inventoryController.StopProcesses();
			}
			CameraClass.Instance.Blur(false, 0.5f);
		}

		// Token: 0x0600F58C RID: 62860 RVA: 0x0021D5D1 File Offset: 0x0021B7D1
		[CompilerGenerated]
		public void method_6()
		{
			TransferItemsControllerAbstractClass transferItemsControllerAbstractClass = this.transferItemsControllerAbstractClass;
			transferItemsControllerAbstractClass.OnCautionState = (Action)Delegate.Remove(transferItemsControllerAbstractClass.OnCautionState, new Action(this.method_3));
		}

		// Token: 0x0400BC66 RID: 48230
		private const string string_0 = "TransferScreen/TransferSuccess";

		// Token: 0x0400BC67 RID: 48231
		private const string string_1 = "TransferScreen/TransferFailed";

		// Token: 0x0400BC68 RID: 48232
		private const string string_2 = "TransferScreen/BtrCaution";

		// Token: 0x0400BC69 RID: 48233
		[SerializeField]
		private EquipmentTab _equipmentPanel;

		// Token: 0x0400BC6A RID: 48234
		[SerializeField]
		private ContainersPanel _containersPanel;

		// Token: 0x0400BC6B RID: 48235
		[SerializeField]
		private TransferItemsPanel _transferItemsPanel;

		// Token: 0x0400BC6C RID: 48236
		[SerializeField]
		private DefaultUIButton _closeScreenButton;

		// Token: 0x0400BC6D RID: 48237
		private InventoryController inventoryController_0;

		// Token: 0x0400BC6E RID: 48238
		private Profile profile_0;

		// Token: 0x0400BC6F RID: 48239
		private SkillManager skillManager_0;

		// Token: 0x0400BC70 RID: 48240
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400BC71 RID: 48241
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400BC72 RID: 48242
		private Inventory inventory_0;

		// Token: 0x0400BC73 RID: 48243
		private bool bool_1;

		// Token: 0x0400BC74 RID: 48244
		private AbstractQuestControllerClass abstractQuestControllerClass;

		// Token: 0x0400BC75 RID: 48245
		private StashItemClass stashItemClass;

		// Token: 0x0400BC76 RID: 48246
		private TransferItemsControllerAbstractClass transferItemsControllerAbstractClass;

		// Token: 0x0200362E RID: 13870
		public class GClass3893 : CurrentScreenSingletonClass.GClass3861<TransferItemsInRaidScreen.GClass3893, TransferItemsInRaidScreen>
		{
			// Token: 0x1700346E RID: 13422
			// (get) Token: 0x06015099 RID: 86169 RVA: 0x0025CA8D File Offset: 0x0025AC8D
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.TransferItemsInRaid;
				}
			}

			// Token: 0x1700346F RID: 13423
			// (get) Token: 0x0601509A RID: 86170 RVA: 0x0025CA91 File Offset: 0x0025AC91
			public override EStateSwitcher UnrestrictedFrameRate
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x17003470 RID: 13424
			// (get) Token: 0x0601509B RID: 86171 RVA: 0x0025CA94 File Offset: 0x0025AC94
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003471 RID: 13425
			// (get) Token: 0x0601509C RID: 86172 RVA: 0x0025CA97 File Offset: 0x0025AC97
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003472 RID: 13426
			// (get) Token: 0x0601509D RID: 86173 RVA: 0x0025CA9A File Offset: 0x0025AC9A
			public override EStateSwitcher EnvironmentOverlay
			{
				get
				{
					return EStateSwitcher.Disabled;
				}
			}

			// Token: 0x17003473 RID: 13427
			// (get) Token: 0x0601509E RID: 86174 RVA: 0x0025CA9D File Offset: 0x0025AC9D
			public InsuranceCompanyClass Insurance { get; }

			// Token: 0x17003474 RID: 13428
			// (get) Token: 0x0601509F RID: 86175 RVA: 0x0025CAA5 File Offset: 0x0025ACA5
			public Profile Profile { get; }

			// Token: 0x17003475 RID: 13429
			// (get) Token: 0x060150A0 RID: 86176 RVA: 0x0025CAAD File Offset: 0x0025ACAD
			public InventoryController InventoryController { get; }

			// Token: 0x17003476 RID: 13430
			// (get) Token: 0x060150A1 RID: 86177 RVA: 0x0025CAB5 File Offset: 0x0025ACB5
			public AbstractQuestControllerClass QuestController { get; }

			// Token: 0x17003477 RID: 13431
			// (get) Token: 0x060150A2 RID: 86178 RVA: 0x0025CABD File Offset: 0x0025ACBD
			public TransferItemsControllerAbstractClass TransferController { get; }

			// Token: 0x060150A3 RID: 86179 RVA: 0x0025CAC5 File Offset: 0x0025ACC5
			public GClass3893(Profile profile, InventoryController inventoryController, AbstractQuestControllerClass questController, InsuranceCompanyClass insurance, TransferItemsControllerAbstractClass transferController)
			{
				this.Profile = profile;
				this.InventoryController = inventoryController;
				this.QuestController = questController;
				this.Insurance = insurance;
				this.TransferController = transferController;
			}

			// Token: 0x060150A4 RID: 86180 RVA: 0x007082B4 File Offset: 0x007064B4
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				TransferItemsInRaidScreen.GClass3893.Struct1146 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3893_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TransferItemsInRaidScreen.GClass3893.Struct1146>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060150A5 RID: 86181 RVA: 0x00708300 File Offset: 0x00706500
			public Task CloseForcedAndReturnToRoot()
			{
				TransferItemsInRaidScreen.GClass3893.Struct1145 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
				@struct.gclass3893_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TransferItemsInRaidScreen.GClass3893.Struct1145>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060150A6 RID: 86182 RVA: 0x00708344 File Offset: 0x00706544
			public Task<bool> method_11(bool forced)
			{
				TransferItemsInRaidScreen.GClass3893.Struct1147 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3893_0 = this;
				@struct.forced = forced;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<TransferItemsInRaidScreen.GClass3893.Struct1147>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x060150A7 RID: 86183 RVA: 0x0025CAF2 File Offset: 0x0025ACF2
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_12(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011C6A RID: 72810
			[CompilerGenerated]
			[NonSerialized]
			public InsuranceCompanyClass InsuranceCompanyClass;

			// Token: 0x04011C6B RID: 72811
			[CompilerGenerated]
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x04011C6C RID: 72812
			[CompilerGenerated]
			[NonSerialized]
			public InventoryController InventoryController_0;

			// Token: 0x04011C6D RID: 72813
			[CompilerGenerated]
			[NonSerialized]
			public AbstractQuestControllerClass AbstractQuestControllerClass;

			// Token: 0x04011C6E RID: 72814
			[CompilerGenerated]
			[NonSerialized]
			public TransferItemsControllerAbstractClass TransferItemsControllerAbstractClass;
		}
	}
}
