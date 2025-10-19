using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using EFT.UI.Health;
using EFT.UI.Screens;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.UI
{
	// Token: 0x02001EAA RID: 7850
	[UsedImplicitly]
	public class ItemsPanel : UIElement
	{
		// Token: 0x140003F2 RID: 1010
		// (add) Token: 0x0600F200 RID: 61952 RVA: 0x005D92A4 File Offset: 0x005D74A4
		// (remove) Token: 0x0600F201 RID: 61953 RVA: 0x005D92DC File Offset: 0x005D74DC
		public event Action OnBackButtonClick
		{
			[CompilerGenerated]
			add
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this.action_0;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x0600F202 RID: 61954 RVA: 0x005D9314 File Offset: 0x005D7514
		public Task Show(ItemContextAbstractClass sourceContext, CompoundItem lootItem, ISession session, InventoryController inventoryController, IHealthController health, Profile profile, InsuranceCompanyClass insurance, EquipmentBuildsStorageClass buildsStorage, ItemsPanel.EItemsTab currentTab, bool inRaid, SortingTableItemClass sortingTable, SimpleStashPanel.EStashSearchAvailability searchAvailability, bool isInventoryBlocked, [CanBeNull] InventoryEquipment equipment = null)
		{
			ItemsPanel.Struct1116 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemsPanel_0 = this;
			@struct.sourceContext = sourceContext;
			@struct.lootItem = lootItem;
			@struct.session = session;
			@struct.inventoryController = inventoryController;
			@struct.health = health;
			@struct.profile = profile;
			@struct.insurance = insurance;
			@struct.buildsStorage = buildsStorage;
			@struct.currentTab = currentTab;
			@struct.inRaid = inRaid;
			@struct.sortingTable = sortingTable;
			@struct.searchAvailability = searchAvailability;
			@struct.isInventoryBlocked = isInventoryBlocked;
			@struct.equipment = equipment;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemsPanel.Struct1116>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F203 RID: 61955 RVA: 0x005D93D4 File Offset: 0x005D75D4
		public Task method_0(InventoryEquipment inventoryEquipment, ItemContextAbstractClass sourceContext, bool inRaid, bool splitInFrames)
		{
			ItemsPanel.Struct1117 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemsPanel_0 = this;
			@struct.inventoryEquipment = inventoryEquipment;
			@struct.sourceContext = sourceContext;
			@struct.inRaid = inRaid;
			@struct.splitInFrames = splitInFrames;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemsPanel.Struct1117>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600F205 RID: 61957 RVA: 0x0021A986 File Offset: 0x00218B86
		[CompilerGenerated]
		public void method_1()
		{
			this.bool_0 = true;
		}

		// Token: 0x0600F206 RID: 61958 RVA: 0x0021A98F File Offset: 0x00218B8F
		[CompilerGenerated]
		public void method_2()
		{
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400B892 RID: 47250
		[SerializeField]
		private SimpleStashPanel _simpleStashPanel;

		// Token: 0x0400B893 RID: 47251
		[SerializeField]
		private ComplexStashPanel _complexStashPanel;

		// Token: 0x0400B894 RID: 47252
		[SerializeField]
		private HealthParametersPanel _healthParametersPanel;

		// Token: 0x0400B895 RID: 47253
		[SerializeField]
		private EquipmentBuildPanel _equipmentBuildPanel;

		// Token: 0x0400B896 RID: 47254
		[SerializeField]
		private EquipmentTab _equipmentPanel;

		// Token: 0x0400B897 RID: 47255
		[SerializeField]
		private InventoryScreenHealthPanel _healthPanel;

		// Token: 0x0400B898 RID: 47256
		[SerializeField]
		private ContainersPanel _containers;

		// Token: 0x0400B899 RID: 47257
		[SerializeField]
		private InventoryScreenQuickAccessPanel _quickUse;

		// Token: 0x0400B89A RID: 47258
		[SerializeField]
		private GameObject _equipmentPartBlocker;

		// Token: 0x0400B89B RID: 47259
		[SerializeField]
		private DefaultUIButton _backButton;

		// Token: 0x0400B89C RID: 47260
		[CompilerGenerated]
		private Action action_0;

		// Token: 0x0400B89D RID: 47261
		public bool SplitInFrames = true;

		// Token: 0x0400B89E RID: 47262
		private ItemsPanel.EItemsTab eitemsTab_0;

		// Token: 0x0400B89F RID: 47263
		private ISession iSession;

		// Token: 0x0400B8A0 RID: 47264
		private InventoryController inventoryController_0;

		// Token: 0x0400B8A1 RID: 47265
		private ItemUiContext itemUiContext_0;

		// Token: 0x0400B8A2 RID: 47266
		private SkillManager skillManager_0;

		// Token: 0x0400B8A3 RID: 47267
		private Inventory inventory_0;

		// Token: 0x0400B8A4 RID: 47268
		private InsuranceCompanyClass insuranceCompanyClass;

		// Token: 0x0400B8A5 RID: 47269
		private IHealthController ihealthController_0;

		// Token: 0x0400B8A6 RID: 47270
		private Profile profile_0;

		// Token: 0x0400B8A7 RID: 47271
		private bool bool_0;

		// Token: 0x02003597 RID: 13719
		public enum EItemsTab
		{
			// Token: 0x04011A62 RID: 72290
			Gear,
			// Token: 0x04011A63 RID: 72291
			Health
		}

		// Token: 0x02003598 RID: 13720
		public class GClass3802 : GClass3800<ItemsPanel>
		{
			// Token: 0x06014F1B RID: 85787 RVA: 0x007030B0 File Offset: 0x007012B0
			public GClass3802(ItemsPanel itemsTab, ItemContextAbstractClass sourceContext, CompoundItem lootItem, ISession session, InventoryController inventoryController, IHealthController health, Profile profile, InsuranceCompanyClass insurance, EquipmentBuildsStorageClass buildsStorage, ItemsPanel.EItemsTab currentTab, bool inRaid, SortingTableItemClass sortingTable, SimpleStashPanel.EStashSearchAvailability searchAvailability, bool inventoryBlocked) : base(itemsTab)
			{
				this.ItemContextAbstractClass = sourceContext;
				this.ISession = session;
				this.CompoundItem_0 = lootItem;
				this.InventoryController_0 = inventoryController;
				this.IhealthController_0 = health;
				this.Profile_0 = profile;
				this.InsuranceCompanyClass = insurance;
				this.EquipmentBuildsStorageClass = buildsStorage;
				this.EitemsTab_0 = currentTab;
				this.Bool_0 = inRaid;
				this.SortingTableItemClass = sortingTable;
				this.Bool_1 = inventoryBlocked;
				this.EstashSearchAvailability_0 = searchAvailability;
			}

			// Token: 0x06014F1C RID: 85788 RVA: 0x0070312C File Offset: 0x0070132C
			public override void Show()
			{
				this.Gparam_0.Show(this.ItemContextAbstractClass, this.CompoundItem_0, this.ISession, this.InventoryController_0, this.IhealthController_0, this.Profile_0, this.InsuranceCompanyClass, this.EquipmentBuildsStorageClass, this.EitemsTab_0, this.Bool_0, this.SortingTableItemClass, this.EstashSearchAvailability_0, this.Bool_1, null).HandleExceptions();
			}

			// Token: 0x06014F1D RID: 85789 RVA: 0x00703198 File Offset: 0x00701398
			public override Task<bool> TryHide()
			{
				ItemsPanel.GClass3802.Struct1115 @struct;
				@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
				@struct.gclass3802_0 = this;
				@struct.int_0 = -1;
				@struct.asyncTaskMethodBuilder_0.Start<ItemsPanel.GClass3802.Struct1115>(ref @struct);
				return @struct.asyncTaskMethodBuilder_0.Task;
			}

			// Token: 0x06014F1E RID: 85790 RVA: 0x0025B628 File Offset: 0x00259828
			[CompilerGenerated]
			[DebuggerHidden]
			public Task<bool> method_0()
			{
				return base.TryHide();
			}

			// Token: 0x04011A64 RID: 72292
			[NonSerialized]
			public InventoryController InventoryController_0;

			// Token: 0x04011A65 RID: 72293
			[NonSerialized]
			public ISession ISession;

			// Token: 0x04011A66 RID: 72294
			[NonSerialized]
			public CompoundItem CompoundItem_0;

			// Token: 0x04011A67 RID: 72295
			[NonSerialized]
			public ItemContextAbstractClass ItemContextAbstractClass;

			// Token: 0x04011A68 RID: 72296
			[NonSerialized]
			public IHealthController IhealthController_0;

			// Token: 0x04011A69 RID: 72297
			[NonSerialized]
			public InsuranceCompanyClass InsuranceCompanyClass;

			// Token: 0x04011A6A RID: 72298
			[NonSerialized]
			public ItemsPanel.EItemsTab EitemsTab_0;

			// Token: 0x04011A6B RID: 72299
			[NonSerialized]
			public EquipmentBuildsStorageClass EquipmentBuildsStorageClass;

			// Token: 0x04011A6C RID: 72300
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x04011A6D RID: 72301
			[NonSerialized]
			public SortingTableItemClass SortingTableItemClass;

			// Token: 0x04011A6E RID: 72302
			[NonSerialized]
			public bool Bool_1;

			// Token: 0x04011A6F RID: 72303
			[NonSerialized]
			public Profile Profile_0;

			// Token: 0x04011A70 RID: 72304
			[NonSerialized]
			public SimpleStashPanel.EStashSearchAvailability EstashSearchAvailability_0;
		}

		// Token: 0x02003599 RID: 13721
		[CompilerGenerated]
		public class Class3024
		{
			// Token: 0x06014F20 RID: 85792 RVA: 0x0025B638 File Offset: 0x00259838
			public void method_0()
			{
				new EquipmentBuildsScreen.GClass3870(this.itemsPanel_0.iSession, this.backendController, this.itemsPanel_0.ihealthController_0, this.backendController.Inventory.Equipment).ShowScreen(EScreenState.Queued);
			}

			// Token: 0x04011A71 RID: 72305
			public GClass3387 backendController;

			// Token: 0x04011A72 RID: 72306
			public ItemsPanel itemsPanel_0;
		}

		// Token: 0x0200359A RID: 13722
		[CompilerGenerated]
		public class Class3025
		{
			// Token: 0x06014F22 RID: 85794 RVA: 0x0025B679 File Offset: 0x00259879
			public void method_0()
			{
				this.itemsPanel_0.itemUiContext_0.UnregisterView(this.equipmentContext);
			}

			// Token: 0x04011A73 RID: 72307
			public ItemsPanel itemsPanel_0;

			// Token: 0x04011A74 RID: 72308
			public ItemContextAbstractClass equipmentContext;
		}
	}
}
