using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.HealthSystem;
using EFT.Hideout;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI.Health;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001E09 RID: 7689
	[UsedImplicitly]
	public class HideoutMannequinEquipmentScreen : BaseHideoutAreaTransferItemsScreen<HideoutMannequinEquipmentScreen.GClass3904, HideoutMannequinEquipmentScreen>
	{
		// Token: 0x17002849 RID: 10313
		// (get) Token: 0x0600EBDD RID: 60381 RVA: 0x00215C05 File Offset: 0x00213E05
		public override bool SetAsLastSiblingTabGroup
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600EBDE RID: 60382 RVA: 0x00215C08 File Offset: 0x00213E08
		public override void Show(HideoutMannequinEquipmentScreen.GClass3904 controller)
		{
			this.Show(controller.AreaData, controller.InventoryController, controller.HealthController, controller.Session);
		}

		// Token: 0x0600EBDF RID: 60383 RVA: 0x005BF500 File Offset: 0x005BD700
		public void Show(AreaData areaData, InventoryController inventoryController, IHealthController healthController, ISession session)
		{
			this._backEndSession = session;
			this._mainAreaData = areaData;
			this._inventoryController = inventoryController;
			this._playerStash = this._inventoryController.Inventory.Stash;
			this.ihealthController_0 = healthController;
			this.insuranceCompanyClass = this._backEndSession.InsuranceCompany;
			this._inventoryItemContext = new GClass3458(EItemViewType.Inventory);
			this.itemContextAbstractClass_1 = new GClass3458(EItemViewType.Inventory);
			this._itemUiContext = ItemUiContext.Instance;
			this.UI.Dispose();
			this._areaStash = this._inventoryController.Inventory.HideoutAreaStashes[areaData.Template.Type];
			CompoundItem playerStash = this._playerStash;
			this.method_9(playerStash);
			Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.BackpackOpen);
			base.Show(this.ScreenController.LastShowedEquipment ?? ((CompoundItem)this._areaStash.Slots[0].ContainedItem), this.ScreenController.LastSelectedTabIndex);
			this._equipmentBuildPanel.Show(this._backEndSession.EquipmentBuildsStorage, this.inventoryEquipment_0, this._backEndSession.Profile);
			this.UI.SubscribeEvent(this._equipmentBuildPanel.OnShowEquipmentBuilds, new Action(this.method_12));
			this._inventoryController.RemoveItemEvent += this.method_8;
			this._inventoryController.AddItemEvent += this.method_7;
			this.UI.AddDisposable(new Action(this.method_13));
			this.UI.AddDisposable(new Action(this.method_14));
		}

		// Token: 0x0600EBE0 RID: 60384 RVA: 0x00215C28 File Offset: 0x00213E28
		public void method_7(GEventArgs2 addInfo)
		{
			if (addInfo.Status != CommandStatus.Succeed)
			{
				return;
			}
			if (!HideoutAreaStashController.IsContainerOfItemIsLocalStash(addInfo.To.Container, this._areaStash))
			{
				return;
			}
			this.method_11(this.inventoryEquipment_0);
		}

		// Token: 0x0600EBE1 RID: 60385 RVA: 0x00215C59 File Offset: 0x00213E59
		public void method_8(GEventArgs3 removeInfo)
		{
			if (removeInfo.Status != CommandStatus.Succeed || this._areaStash == null)
			{
				return;
			}
			if (!HideoutAreaStashController.IsContainerOfItemIsLocalStash(removeInfo.From.Container, this._areaStash))
			{
				return;
			}
			this.method_11(this.inventoryEquipment_0);
		}

		// Token: 0x0600EBE2 RID: 60386 RVA: 0x005BF69C File Offset: 0x005BD89C
		public void method_9(CompoundItem originalLootItem)
		{
			HideoutMannequinEquipmentScreen.Class2862 @class = new HideoutMannequinEquipmentScreen.Class2862();
			@class.originalLootItem = originalLootItem;
			@class.hideoutMannequinEquipmentScreen_0 = this;
			CompoundItem originalLootItem2 = @class.originalLootItem;
			GClass3390 gclass = ((originalLootItem2 != null) ? originalLootItem2.Parent : null) as GClass3390;
			if (gclass != null)
			{
				HideoutMannequinEquipmentScreen.Class2863 class2 = new HideoutMannequinEquipmentScreen.Class2863();
				class2.class2862_0 = @class;
				class2.itemOwner = gclass.GetOwner();
				class2.itemOwner.RemoveItemEvent += class2.class2862_0.method_0;
				this.UI.AddDisposable(new Action(class2.method_0));
			}
		}

		// Token: 0x0600EBE3 RID: 60387 RVA: 0x005BF724 File Offset: 0x005BD924
		public override void UpdateTabGroup(int selectedTabIndex)
		{
			GClass3808 tabGroup = this._tabGroup;
			if (tabGroup != null)
			{
				tabGroup.Close();
			}
			Tab[] tabs = this._tabs;
			for (int i = 0; i < tabs.Length; i++)
			{
				tabs[i].gameObject.SetActive(false);
			}
			for (int j = 0; j < this._areaStash.Slots.Length; j++)
			{
				InventoryEquipment inventoryEquipment = (InventoryEquipment)this._areaStash.Slots[j].ContainedItem;
				if (inventoryEquipment != null)
				{
					this._tabs[j].Init(new BaseHideoutAreaTransferItemsScreen<HideoutMannequinEquipmentScreen.GClass3904, HideoutMannequinEquipmentScreen>.TransferScreenSwitcherTabController(this._mainAreaData, inventoryEquipment, this));
					this._tabs[j].LocalizedText.SetFormatValues(new object[]
					{
						j + 1
					});
					this._tabs[j].gameObject.SetActive(true);
				}
			}
			base.UpdateTabGroup(selectedTabIndex);
		}

		// Token: 0x0600EBE4 RID: 60388 RVA: 0x005BF7F0 File Offset: 0x005BD9F0
		public override void UpdateAreaStashView(AreaData areaData, CompoundItem stash)
		{
			this.inventoryEquipment_0 = (InventoryEquipment)stash;
			this.method_10(this.inventoryEquipment_0);
			this._equipmentBuildPanel.SetEquipmentToSave(this.inventoryEquipment_0);
			if (this._tabGroup != null)
			{
				this.int_0 = this._tabGroup.SelectedTabIndex;
			}
		}

		// Token: 0x0600EBE5 RID: 60389 RVA: 0x005BF840 File Offset: 0x005BDA40
		public void method_10(InventoryEquipment inventoryEquipment)
		{
			if (this.itemContextAbstractClass != null)
			{
				this._itemUiContext.UnregisterView(this.itemContextAbstractClass);
			}
			this.itemContextAbstractClass = this.itemContextAbstractClass_1;
			this._itemUiContext.RegisterView(this.itemContextAbstractClass);
			this._equipmentPanel.Close();
			this._containersPanel.Close();
			this._equipmentPanel.Show(this.itemContextAbstractClass, inventoryEquipment, this._inventoryController, this._backEndSession.Profile.Skills, this.insuranceCompanyClass, false);
			this._containersPanel.Show(this.itemContextAbstractClass, inventoryEquipment, this._inventoryController, this._backEndSession.Profile.Skills, this.insuranceCompanyClass, false);
			this.method_11(inventoryEquipment);
			this._itemUiContext.Configure(this._inventoryController, this._backEndSession.Profile, this._backEndSession, this._backEndSession.InsuranceCompany, null, null, new CompoundItem[]
			{
				this._inventoryController.Inventory.Stash
			}, EItemUiContextType.TransferItemsScreen, ECursorResult.ShowCursor, inventoryEquipment, inventoryEquipment, null);
		}

		// Token: 0x0600EBE6 RID: 60390 RVA: 0x00215C92 File Offset: 0x00213E92
		public override InputNode.ETranslateResult TranslateCommand(ECommand command)
		{
			if (command.IsCommand(ECommand.Escape))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			if (command.IsCommand(ECommand.ToggleInventory))
			{
				this.ScreenController.CloseScreen();
				return InputNode.ETranslateResult.BlockAll;
			}
			return InputNode.GetDefaultBlockResult(command);
		}

		// Token: 0x0600EBE7 RID: 60391 RVA: 0x005BF94C File Offset: 0x005BDB4C
		public void method_11(InventoryEquipment equipment)
		{
			float num = this._backEndSession.Profile.Skills.StrengthBuffElite ? equipment.GetEquipmentWeightEliteSkill() : equipment.GetEquipmentWeight();
			if (this._weightPanel == null)
			{
				return;
			}
			float num2 = this._backEndSession.Profile.Skills.CarryingWeightRelativeModifier * this.ihealthController_0.CarryingWeightRelativeModifier;
			float carryingWeightAbsoluteModifier = this.ihealthController_0.CarryingWeightAbsoluteModifier;
			float num3 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.LowerOverweightLimit * num2 + carryingWeightAbsoluteModifier;
			float num4 = Singleton<BackendConfigSettingsClass>.Instance.Stamina.UpperOverweightLimit * num2 + carryingWeightAbsoluteModifier;
			this._weightPanel.SetParameterValue(new ValueStruct
			{
				Current = num,
				Maximum = num4
			}, 0f, 1, false, false);
			this._weightPanel.SetWarningColor(num > num3, num < num4);
		}

		// Token: 0x0600EBE8 RID: 60392 RVA: 0x00215CC8 File Offset: 0x00213EC8
		public override void Close()
		{
			GClass3808 tabGroup = this._tabGroup;
			if (tabGroup != null)
			{
				tabGroup.TryHide().HandleExceptions();
			}
			base.Close();
			this._backEndSession = null;
			this._inventoryController = null;
		}

		// Token: 0x0600EBEA RID: 60394 RVA: 0x00215CFC File Offset: 0x00213EFC
		[CompilerGenerated]
		public void method_12()
		{
			new EquipmentBuildsScreen.GClass3870(this._backEndSession, (GClass3387)this._inventoryController, this.ihealthController_0, this.inventoryEquipment_0).ShowScreen(EScreenState.Queued);
		}

		// Token: 0x0600EBEB RID: 60395 RVA: 0x00215D26 File Offset: 0x00213F26
		[CompilerGenerated]
		public void method_13()
		{
			this._inventoryController.RemoveItemEvent -= this.method_8;
		}

		// Token: 0x0600EBEC RID: 60396 RVA: 0x00215D3F File Offset: 0x00213F3F
		[CompilerGenerated]
		public void method_14()
		{
			this._inventoryController.AddItemEvent -= this.method_7;
		}

		// Token: 0x0400B37D RID: 45949
		[SerializeField]
		private EquipmentTab _equipmentPanel;

		// Token: 0x0400B37E RID: 45950
		[SerializeField]
		private EquipmentBuildPanel _equipmentBuildPanel;

		// Token: 0x0400B37F RID: 45951
		[SerializeField]
		private ContainersPanel _containersPanel;

		// Token: 0x0400B380 RID: 45952
		[SerializeField]
		private HealthParameterPanel _weightPanel;

		// Token: 0x0400B381 RID: 45953
		private IHealthController ihealthController_0;

		// Token: 0x0400B382 RID: 45954
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400B383 RID: 45955
		private InventoryEquipment inventoryEquipment_0;

		// Token: 0x0400B384 RID: 45956
		private ItemContextAbstractClass itemContextAbstractClass;

		// Token: 0x0400B385 RID: 45957
		private ItemContextAbstractClass itemContextAbstractClass_1;

		// Token: 0x0400B386 RID: 45958
		private int int_0;

		// Token: 0x02003490 RID: 13456
		public class GClass3904 : BaseHideoutAreaTransferItemsScreen<HideoutMannequinEquipmentScreen.GClass3904, HideoutMannequinEquipmentScreen>.GClass3901
		{
			// Token: 0x170033F8 RID: 13304
			// (get) Token: 0x06014BFD RID: 84989 RVA: 0x00259326 File Offset: 0x00257526
			// (set) Token: 0x06014BFE RID: 84990 RVA: 0x0025932E File Offset: 0x0025752E
			public int LastSelectedTabIndex { get; set; }

			// Token: 0x170033F9 RID: 13305
			// (get) Token: 0x06014BFF RID: 84991 RVA: 0x00259337 File Offset: 0x00257537
			// (set) Token: 0x06014C00 RID: 84992 RVA: 0x0025933F File Offset: 0x0025753F
			public CompoundItem LastShowedEquipment { get; set; }

			// Token: 0x170033FA RID: 13306
			// (get) Token: 0x06014C01 RID: 84993 RVA: 0x00259348 File Offset: 0x00257548
			public override EEftScreenType ScreenType
			{
				get
				{
					return EEftScreenType.HideoutAreaMannequinEquipment;
				}
			}

			// Token: 0x170033FB RID: 13307
			// (get) Token: 0x06014C02 RID: 84994 RVA: 0x0025934C File Offset: 0x0025754C
			public override EStateSwitcher MenuChatBarVisibility
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170033FC RID: 13308
			// (get) Token: 0x06014C03 RID: 84995 RVA: 0x0025934F File Offset: 0x0025754F
			public override EStateSwitcher TaskBarButtonsAvailability
			{
				get
				{
					return EStateSwitcher.Enabled;
				}
			}

			// Token: 0x170033FD RID: 13309
			// (get) Token: 0x06014C04 RID: 84996 RVA: 0x00259352 File Offset: 0x00257552
			public override bool ShowSortingTable
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06014C05 RID: 84997 RVA: 0x00259355 File Offset: 0x00257555
			public GClass3904(AreaData areaData, ISession session, InventoryController inventoryController, IHealthController healthController) : base(areaData, inventoryController, session)
			{
				this.HealthController = healthController;
			}

			// Token: 0x06014C06 RID: 84998 RVA: 0x006FB404 File Offset: 0x006F9604
			public override Task<bool> CloseScreenInterruption(bool moveForward)
			{
				HideoutMannequinEquipmentScreen.GClass3904.Struct1047 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3904_0 = this;
				@struct.moveForward = moveForward;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<HideoutMannequinEquipmentScreen.GClass3904.Struct1047>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014C07 RID: 84999 RVA: 0x00259368 File Offset: 0x00257568
			public override void CloseAction(bool moveForward)
			{
				base.CloseAction(moveForward);
				if (!moveForward)
				{
					return;
				}
				this.LastShowedEquipment = this.Gparam_0.inventoryEquipment_0;
				this.LastSelectedTabIndex = this.Gparam_0.int_0;
			}

			// Token: 0x06014C08 RID: 85000 RVA: 0x00259397 File Offset: 0x00257597
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_12(bool moveForward)
			{
				return base.CloseScreenInterruption(moveForward);
			}

			// Token: 0x04011703 RID: 71427
			public readonly IHealthController HealthController;

			// Token: 0x04011704 RID: 71428
			[CompilerGenerated]
			[NonSerialized]
			public int Int_0;

			// Token: 0x04011705 RID: 71429
			[CompilerGenerated]
			[NonSerialized]
			public CompoundItem CompoundItem_0;
		}

		// Token: 0x02003491 RID: 13457
		[CompilerGenerated]
		public class Class2862
		{
			// Token: 0x06014C0A RID: 85002 RVA: 0x002593A8 File Offset: 0x002575A8
			public void method_0(GEventArgs3 removeArgs)
			{
				if (removeArgs.Status == CommandStatus.Succeed && removeArgs.Item == this.originalLootItem)
				{
					this.hideoutMannequinEquipmentScreen_0.ScreenController.CloseScreen();
				}
			}

			// Token: 0x04011706 RID: 71430
			public CompoundItem originalLootItem;

			// Token: 0x04011707 RID: 71431
			public HideoutMannequinEquipmentScreen hideoutMannequinEquipmentScreen_0;
		}

		// Token: 0x02003492 RID: 13458
		[CompilerGenerated]
		public class Class2863
		{
			// Token: 0x06014C0C RID: 85004 RVA: 0x002593D9 File Offset: 0x002575D9
			public void method_0()
			{
				this.itemOwner.RemoveItemEvent -= this.class2862_0.method_0;
			}

			// Token: 0x04011708 RID: 71432
			public IItemOwner itemOwner;

			// Token: 0x04011709 RID: 71433
			public HideoutMannequinEquipmentScreen.Class2862 class2862_0;
		}
	}
}
