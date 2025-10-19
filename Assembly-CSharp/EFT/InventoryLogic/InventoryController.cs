using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A44 RID: 6724
	public class InventoryController : GClass3384, GInterface415, IContainer, IItemContainer
	{
		// Token: 0x14000369 RID: 873
		// (add) Token: 0x0600CD5D RID: 52573 RVA: 0x0055D768 File Offset: 0x0055B968
		// (remove) Token: 0x0600CD5E RID: 52574 RVA: 0x0055D7A0 File Offset: 0x0055B9A0
		public event Action CriticalInventoryErrorHappened;

		// Token: 0x1400036A RID: 874
		// (add) Token: 0x0600CD5F RID: 52575 RVA: 0x0055D7D8 File Offset: 0x0055B9D8
		// (remove) Token: 0x0600CD60 RID: 52576 RVA: 0x0055D810 File Offset: 0x0055BA10
		public event Action<int> OnAmmoLoaded;

		// Token: 0x1400036B RID: 875
		// (add) Token: 0x0600CD61 RID: 52577 RVA: 0x0055D848 File Offset: 0x0055BA48
		// (remove) Token: 0x0600CD62 RID: 52578 RVA: 0x0055D880 File Offset: 0x0055BA80
		public event Action<int> OnAmmoUnloaded;

		// Token: 0x1400036C RID: 876
		// (add) Token: 0x0600CD63 RID: 52579 RVA: 0x0055D8B8 File Offset: 0x0055BAB8
		// (remove) Token: 0x0600CD64 RID: 52580 RVA: 0x0055D8F0 File Offset: 0x0055BAF0
		public event Action OnMagazineCheck;

		// Token: 0x1400036D RID: 877
		// (add) Token: 0x0600CD65 RID: 52581 RVA: 0x0055D928 File Offset: 0x0055BB28
		// (remove) Token: 0x0600CD66 RID: 52582 RVA: 0x0055D960 File Offset: 0x0055BB60
		public event Action OnProfileUpdate;

		// Token: 0x1400036E RID: 878
		// (add) Token: 0x0600CD67 RID: 52583 RVA: 0x0055D998 File Offset: 0x0055BB98
		// (remove) Token: 0x0600CD68 RID: 52584 RVA: 0x0055D9D0 File Offset: 0x0055BBD0
		public event Action<Weapon> ExamineMalfunctionEvent;

		// Token: 0x170022F2 RID: 8946
		// (get) Token: 0x0600CD69 RID: 52585 RVA: 0x001FF414 File Offset: 0x001FD614
		public virtual Item ItemInHands
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170022F3 RID: 8947
		// (get) Token: 0x0600CD6A RID: 52586 RVA: 0x001FF417 File Offset: 0x001FD617
		public FastAccess FastAccess
		{
			get
			{
				return this.Inventory.FastAccess;
			}
		}

		// Token: 0x170022F4 RID: 8948
		// (get) Token: 0x0600CD6B RID: 52587 RVA: 0x001FF424 File Offset: 0x001FD624
		// (set) Token: 0x0600CD6C RID: 52588 RVA: 0x001FF42C File Offset: 0x001FD62C
		public Inventory Inventory { get; set; }

		// Token: 0x170022F5 RID: 8949
		// (get) Token: 0x0600CD6D RID: 52589 RVA: 0x001FF435 File Offset: 0x001FD635
		public virtual IInventoryProfileInfo Profile { get; }

		// Token: 0x170022F6 RID: 8950
		// (get) Token: 0x0600CD6E RID: 52590 RVA: 0x001FF43D File Offset: 0x001FD63D
		public override CompoundItem Root
		{
			get
			{
				return this.Inventory.Stash;
			}
		}

		// Token: 0x170022F7 RID: 8951
		// (get) Token: 0x0600CD6F RID: 52591 RVA: 0x001FF44A File Offset: 0x001FD64A
		[CanBeNull]
		public GClass3248 QuestStashItem { get; }

		// Token: 0x170022F8 RID: 8952
		// (get) Token: 0x0600CD70 RID: 52592 RVA: 0x001FF452 File Offset: 0x001FD652
		[CanBeNull]
		public GClass3248 QuestRaidItem { get; }

		// Token: 0x170022F9 RID: 8953
		// (get) Token: 0x0600CD71 RID: 52593 RVA: 0x001FF45A File Offset: 0x001FD65A
		public IEnumerable<CompoundItem> EquipmentItems
		{
			get
			{
				InventoryController.Class2407 @class = new InventoryController.Class2407(-2);
				@class.inventoryController_0 = this;
				return @class;
			}
		}

		// Token: 0x0600CD72 RID: 52594 RVA: 0x0055DA08 File Offset: 0x0055BC08
		public InventoryController(IInventoryProfileInfo profile, bool examined) : base(profile.InventoryInfo.Equipment, profile.Side, profile.ProfileId, profile.Nickname, false, EOwnerType.Profile)
		{
			this.Profile = profile;
			this.Examined = examined;
			this.QuestStashItem = profile.InventoryInfo.QuestStashItems;
			this.QuestRaidItem = profile.InventoryInfo.QuestRaidItems;
			if (this.QuestStashItem != null && this.QuestStashItem.CurrentAddress == null)
			{
				this.QuestStashItem.CurrentAddress = base.CreateItemAddress();
			}
			if (this.QuestRaidItem != null && this.QuestRaidItem.CurrentAddress == null)
			{
				this.QuestRaidItem.CurrentAddress = base.CreateItemAddress();
			}
			BackendConfigSettingsClass.GClass1737[] restrictionsInRaid = Singleton<BackendConfigSettingsClass>.Instance.RestrictionsInRaid;
			Dictionary<string, int> restrictionsInRaid2;
			if (restrictionsInRaid == null)
			{
				restrictionsInRaid2 = new Dictionary<string, int>();
			}
			else
			{
				restrictionsInRaid2 = restrictionsInRaid.ToDictionary(new Func<BackendConfigSettingsClass.GClass1737, string>(InventoryController.Class2401.class2401_0.method_0), new Func<BackendConfigSettingsClass.GClass1737, int>(InventoryController.Class2401.class2401_0.method_1));
			}
			this.RestrictionsInRaid = restrictionsInRaid2;
			this.ReplaceInventory(profile.InventoryInfo);
		}

		// Token: 0x0600CD73 RID: 52595 RVA: 0x0055DB24 File Offset: 0x0055BD24
		public void ReportProfileUpdate()
		{
			try
			{
				Action onProfileUpdate = this.OnProfileUpdate;
				if (onProfileUpdate != null)
				{
					onProfileUpdate();
				}
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
		}

		// Token: 0x0600CD74 RID: 52596 RVA: 0x0055DB5C File Offset: 0x0055BD5C
		public override IContainer FindContainer(GClass1949 container)
		{
			MongoID? parentId = container.ParentId;
			string containerId = container.ContainerId;
			IContainer result = null;
			GClass3248 questRaidItem = this.QuestRaidItem;
			bool flag;
			if (questRaidItem == null)
			{
				flag = false;
			}
			else
			{
				string containerId2 = containerId;
				MongoID? mongoID = parentId;
				flag = questRaidItem.TryFindContainer(containerId2, (mongoID != null) ? mongoID.GetValueOrDefault() : null, out result);
			}
			if (!flag)
			{
				GClass3248 questStashItem = this.QuestStashItem;
				bool flag2;
				if (questStashItem == null)
				{
					flag2 = false;
				}
				else
				{
					string containerId3 = containerId;
					MongoID? mongoID = parentId;
					flag2 = questStashItem.TryFindContainer(containerId3, (mongoID != null) ? mongoID.GetValueOrDefault() : null, out result);
				}
				if (!flag2)
				{
					return base.FindContainer(container);
				}
			}
			return result;
		}

		// Token: 0x0600CD75 RID: 52597 RVA: 0x0055DBE4 File Offset: 0x0055BDE4
		public GStruct156<IEnumerable<DestroyedItemsStruct>> FindDestroyedItems(IEnumerable<GClass1955> itemsData)
		{
			if (itemsData == null)
			{
				return default(GStruct156<IEnumerable<DestroyedItemsStruct>>);
			}
			List<DestroyedItemsStruct> list = null;
			foreach (GClass1955 gclass in itemsData)
			{
				string text;
				int num;
				int num2;
				gclass.Deconstruct(out text, out num, out num2);
				string id = text;
				int numberToDestroy = num;
				int numberToPreserve = num2;
				if (list == null)
				{
					list = new List<DestroyedItemsStruct>();
				}
				GStruct156<Item> gstruct = this.FindItemById(id, true, true);
				if (gstruct.Failed)
				{
					return gstruct.Error;
				}
				list.Add(new DestroyedItemsStruct(gstruct.Value, numberToDestroy, numberToPreserve));
			}
			return list;
		}

		// Token: 0x0600CD76 RID: 52598 RVA: 0x001FF46A File Offset: 0x001FD66A
		public virtual GStruct156<Item> FindItemById(MongoID itemId, bool checkDistance = true, bool checkOwnership = true)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600CD77 RID: 52599 RVA: 0x0055DC9C File Offset: 0x0055BE9C
		public void ReplaceInventory(Inventory newInventory)
		{
			if (this.Inventory != null)
			{
				base.RemoveItemEvent -= new Action<GEventArgs3>(this.Inventory.UpdateTotalWeight);
				base.AddItemEvent -= new Action<GEventArgs2>(this.Inventory.UpdateTotalWeight);
				base.RefreshItemEvent -= new Action<GEventArgs18>(this.Inventory.UpdateTotalWeight);
				this.Inventory = null;
			}
			this.Inventory = newInventory;
			if (this.Profile.Side == EPlayerSide.Savage)
			{
				this.Inventory.Equipment.GetSlot(EquipmentSlot.ArmBand).Deleted = true;
			}
			base.RemoveItemEvent += new Action<GEventArgs3>(this.Inventory.UpdateTotalWeight);
			base.AddItemEvent += new Action<GEventArgs2>(this.Inventory.UpdateTotalWeight);
			base.RefreshItemEvent += new Action<GEventArgs18>(this.Inventory.UpdateTotalWeight);
			if (this.Inventory.Stash != null && this.Inventory.Stash.CurrentAddress == null)
			{
				this.Inventory.Stash.CurrentAddress = base.CreateItemAddress();
			}
		}

		// Token: 0x0600CD78 RID: 52600 RVA: 0x001FF471 File Offset: 0x001FD671
		public override bool TryFindItem(string itemId, out Item item)
		{
			item = null;
			GClass3248 questRaidItem = this.QuestRaidItem;
			if (questRaidItem == null || !questRaidItem.TryFindItem(itemId, out item))
			{
				GClass3248 questStashItem = this.QuestStashItem;
				if (questStashItem == null || !questStashItem.TryFindItem(itemId, out item))
				{
					return base.TryFindItem(itemId, out item);
				}
			}
			return true;
		}

		// Token: 0x0600CD79 RID: 52601 RVA: 0x001FF4AC File Offset: 0x001FD6AC
		public override bool TryFindItem(Func<Item, bool> predicate, out Item result)
		{
			return (this.QuestRaidItem != null && this.QuestRaidItem.TryFindItem(predicate, out result)) || (this.QuestStashItem != null && this.QuestStashItem.TryFindItem(predicate, out result)) || base.TryFindItem(predicate, out result);
		}

		// Token: 0x0600CD7A RID: 52602 RVA: 0x001FF4E8 File Offset: 0x001FD6E8
		[CanBeNull]
		public virtual GClass3393 FindQuestGridToPickUp(Item item)
		{
			return this.Inventory.QuestRaidItems.Grid.FindLocationForItem(item);
		}

		// Token: 0x0600CD7B RID: 52603 RVA: 0x001FF500 File Offset: 0x001FD700
		public virtual bool IsInventoryBlocked()
		{
			return this.Locked;
		}

		// Token: 0x0600CD7C RID: 52604 RVA: 0x0055DDA4 File Offset: 0x0055BFA4
		public virtual bool IsAllowedToSeeSlot(Slot slot, EquipmentSlot slotName)
		{
			IItemOwner owner = slot.ParentItem.Parent.GetOwner();
			if (slot.Deleted)
			{
				return false;
			}
			if (owner != this)
			{
				return !InventoryController.HiddenFromOthers.Contains(slotName);
			}
			return !InventoryController.HiddenFromSelf.Contains(slotName);
		}

		// Token: 0x0600CD7D RID: 52605 RVA: 0x0055DDF0 File Offset: 0x0055BFF0
		public virtual bool IsAllowedToSeeEquipmentSlot(Slot slot, EquipmentSlot slotName)
		{
			IItemOwner owner = slot.ParentItem.Parent.GetOwner();
			if (slot.Deleted)
			{
				return false;
			}
			if (owner != this)
			{
				return !InventoryController.HiddenFromOthers.Contains(slotName);
			}
			return this.Side != EPlayerSide.Savage || !InventoryController.HiddenFromSelf.Contains(slotName);
		}

		// Token: 0x0600CD7E RID: 52606 RVA: 0x001FF508 File Offset: 0x001FD708
		public virtual bool IsAllowedToSort(CompoundItem item)
		{
			return false;
		}

		// Token: 0x0600CD7F RID: 52607 RVA: 0x001FF50B File Offset: 0x001FD70B
		public virtual bool HasCultistAmulet(out CultistAmuletItemClass amulet)
		{
			amulet = null;
			return false;
		}

		// Token: 0x0600CD80 RID: 52608 RVA: 0x0055DE44 File Offset: 0x0055C044
		public bool IsAtBindablePlace(Item item)
		{
			InventoryController.Class2402 @class = new InventoryController.Class2402();
			@class.inventoryController_0 = this;
			if (item.CurrentAddress != null && !(item.Parent is GClass3390))
			{
				ItemAddress currentAddress = item.Parent.Container.ParentItem.CurrentAddress;
				@class.parentSlot = (((currentAddress != null) ? currentAddress.Container : null) as Slot);
				CompoundItem compoundItem = item as CompoundItem;
				return Inventory.FastAccessSlots.Select(new Func<EquipmentSlot, Slot>(@class.method_0)).Any(new Func<Slot, bool>(@class.method_1)) && (compoundItem == null || !compoundItem.MissingVitalParts.Any<Slot>()) && this.Examined(item) && (item is Weapon || item is ThrowWeapItemClass || item.GetItemComponent<KnifeComponent>() != null || item is MedsItemClass || item is FoodDrinkItemClass || item is PortableRangeFinderItemClass || item is CompassItemClass || item is RadioTransmitterItemClass);
			}
			return false;
		}

		// Token: 0x0600CD81 RID: 52609 RVA: 0x0055DF38 File Offset: 0x0055C138
		public bool IsAnimatedSlot(ItemAddress itemAddress)
		{
			if (itemAddress == null)
			{
				return false;
			}
			foreach (EquipmentSlot slotName in InventoryController.AnimatedSlots)
			{
				if (this.Inventory.Equipment.GetSlot(slotName) == itemAddress.Container)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600CD82 RID: 52610 RVA: 0x0055DF80 File Offset: 0x0055C180
		public bool IsAtReachablePlace(Item item)
		{
			if (item.CurrentAddress == null)
			{
				return false;
			}
			IContainer container = item.Parent.Container;
			if (this.Inventory.Stash == null || container != this.Inventory.Stash.Grid)
			{
				CompoundItem compoundItem = item as CompoundItem;
				if ((compoundItem == null || !compoundItem.MissingVitalParts.Any<Slot>()) && this.Inventory.GetItemsInSlots(Inventory.BindAvailableSlotsExtended).Contains(item) && this.Examined(item))
				{
					return item is Weapon || item is ThrowWeapItemClass || item.GetItemComponent<KnifeComponent>() != null || item is MedsItemClass || item is FoodDrinkItemClass || item is PortableRangeFinderItemClass || item is CompassItemClass || item is RadioTransmitterItemClass;
				}
			}
			return false;
		}

		// Token: 0x0600CD83 RID: 52611 RVA: 0x0055E040 File Offset: 0x0055C240
		public Task<bool> method_27(ETraderServiceType serviceType, AbstractQuestControllerClass questController, string subServiceId = null)
		{
			InventoryController.Struct894 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.inventoryController_0 = this;
			@struct.serviceType = serviceType;
			@struct.questController = questController;
			@struct.subServiceId = subServiceId;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InventoryController.Struct894>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600CD84 RID: 52612 RVA: 0x0055E09C File Offset: 0x0055C29C
		public override bool IsRootAddressIsStash(ItemAddress location)
		{
			using (IEnumerator<Item> enumerator = location.GetAllParentItems(false).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == this.Inventory.Stash)
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x0600CD85 RID: 52613 RVA: 0x001FF511 File Offset: 0x001FD711
		public virtual Task<IResult> UnloadMagazine(MagazineItemClass magazine, bool equipmentBlocked)
		{
			return this.UnloadAmmoInstantly<MagazineItemClass>(magazine, equipmentBlocked);
		}

		// Token: 0x0600CD86 RID: 52614 RVA: 0x001FF51B File Offset: 0x001FD71B
		public virtual bool CheckedMagazine(MagazineItemClass magazine)
		{
			return true;
		}

		// Token: 0x0600CD87 RID: 52615 RVA: 0x001FF51E File Offset: 0x001FD71E
		public virtual void InventoryCheckMagazine(MagazineItemClass magazine, bool notify)
		{
			if (!this.CheckedMagazine(magazine))
			{
				this.Profile.CheckMagazines(magazine.Id, 0);
			}
		}

		// Token: 0x0600CD88 RID: 52616 RVA: 0x0055E0FC File Offset: 0x0055C2FC
		public Task<IResult> UnloadAmmoInstantly<TContainer>(TContainer ammoContainer, bool equipmentBlocked) where TContainer : Item, IAmmoContainer
		{
			InventoryController.Struct895<TContainer> @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
			@struct.inventoryController_0 = this;
			@struct.ammoContainer = ammoContainer;
			@struct.equipmentBlocked = equipmentBlocked;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<InventoryController.Struct895<TContainer>>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600CD89 RID: 52617 RVA: 0x0055E150 File Offset: 0x0055C350
		public void UnbindItem(EBoundItem boundItemIndex, Callback callback = null)
		{
			Item item;
			this.Inventory.FastAccess.BoundItems.TryGetValue(boundItemIndex, out item);
			if (item == null)
			{
				TraderControllerClass.RaiseCallback(new FailedResult("no item bound to " + boundItemIndex.ToString(), 0), callback, "Unbind");
				return;
			}
			GStruct154<GClass3432> gstruct = GClass3432.Run(this, item, boundItemIndex, true);
			if (gstruct.Failed)
			{
				TraderControllerClass.RaiseCallback(gstruct.ToResult(), callback, "Unbind");
				return;
			}
			this.vmethod_1(new GClass3504(base.method_12(), this, gstruct.Value, true), callback);
		}

		// Token: 0x0600CD8A RID: 52618 RVA: 0x0055E1E8 File Offset: 0x0055C3E8
		public GStruct154<GClass3432> UnbindItemDirect(Item item, bool simulate)
		{
			InventoryController.Class2403 @class = new InventoryController.Class2403();
			@class.item = item;
			KeyValuePair<EBoundItem, Item> keyValuePair = this.Inventory.FastAccess.BoundItems.FirstOrDefault(new Func<KeyValuePair<EBoundItem, Item>, bool>(@class.method_0));
			if (keyValuePair.Value == null)
			{
				return new GClass1522("Can't unbind item");
			}
			return GClass3432.Run(this, @class.item, keyValuePair.Key, simulate);
		}

		// Token: 0x0600CD8B RID: 52619 RVA: 0x001FF540 File Offset: 0x001FD740
		public virtual void SetupItem(Item item, string zone, Vector3 position, Quaternion rotation, float setupTime, Callback callback = null)
		{
		}

		// Token: 0x0600CD8C RID: 52620 RVA: 0x001FF542 File Offset: 0x001FD742
		public virtual void PlantTripwire(ThrowWeapItemClass grenade, PlantingKitsItemClass plantingKit, Vector3 fromPosition, Vector3 toPosition, Callback callback = null)
		{
		}

		// Token: 0x0600CD8D RID: 52621 RVA: 0x0055E254 File Offset: 0x0055C454
		public override void Examine(Item item, Callback callback = null)
		{
			InventoryController.Class2404 @class = new InventoryController.Class2404();
			@class.inventoryController_0 = this;
			@class.callback = callback;
			if (this.Examined(item))
			{
				return;
			}
			if (this.Examining)
			{
				NotificationManagerClass.DisplayWarningNotification("You can't examine two items at the same time".Localized(null), ENotificationDurationType.Default);
				return;
			}
			this.Examining = true;
			@class.operation = new ExamineOperationClass(base.method_12(), this, this.Profile, item);
			@class.operation.FakeExecute(new Callback(@class.method_0));
		}

		// Token: 0x0600CD8E RID: 52622 RVA: 0x001FF544 File Offset: 0x001FD744
		public override void OnAmmoLoadedCall(int count)
		{
			Action<int> onAmmoLoaded = this.OnAmmoLoaded;
			if (onAmmoLoaded == null)
			{
				return;
			}
			onAmmoLoaded(count);
		}

		// Token: 0x0600CD8F RID: 52623 RVA: 0x001FF557 File Offset: 0x001FD757
		public override void OnAmmoUnloadedCall(int count)
		{
			Action<int> onAmmoUnloaded = this.OnAmmoUnloaded;
			if (onAmmoUnloaded == null)
			{
				return;
			}
			onAmmoUnloaded(count);
		}

		// Token: 0x0600CD90 RID: 52624 RVA: 0x001FF56A File Offset: 0x001FD76A
		public override void OnMagazineCheckCall()
		{
			Action onMagazineCheck = this.OnMagazineCheck;
			if (onMagazineCheck == null)
			{
				return;
			}
			onMagazineCheck();
		}

		// Token: 0x0600CD91 RID: 52625 RVA: 0x001FF57C File Offset: 0x001FD77C
		public override bool CheckedChamber(Weapon weapon)
		{
			return this.Profile.IsCheckedChambers(weapon.Id);
		}

		// Token: 0x0600CD92 RID: 52626 RVA: 0x0055E2D0 File Offset: 0x0055C4D0
		public override void CheckChamber(Weapon weapon, bool status)
		{
			if (status)
			{
				if (!this.Profile.IsCheckedChambers(weapon.Id))
				{
					this.Profile.CheckChamber(weapon.Id);
				}
			}
			else if (this.Profile.IsCheckedChambers(weapon.Id))
			{
				this.Profile.UnCheckChamber(weapon.Id);
			}
			base.CheckChamber(weapon, status);
		}

		// Token: 0x0600CD93 RID: 52627 RVA: 0x0055E348 File Offset: 0x0055C548
		public override bool IsLimitedAtAddress(string templateId, ItemAddress address, out int limit)
		{
			InventoryEquipment inventoryEquipment;
			return this.RestrictionsInRaid.TryGetValue(templateId, out limit) && limit >= 0 && this.Inventory.IsEquipmentAddress(address, out inventoryEquipment);
		}

		// Token: 0x0600CD94 RID: 52628 RVA: 0x0055E37C File Offset: 0x0055C57C
		public override bool IsLimitedAtAddress(Item item, [CanBeNull] ItemAddress address, out int limit)
		{
			if (address == null)
			{
				return this.IsLimitedAtAddress(item.TemplateId, item.CurrentAddress, out limit);
			}
			InventoryEquipment rootItem;
			if (this.Inventory.IsEquipmentAddress(item.CurrentAddress, out rootItem) && address.IsChildOf(rootItem, false))
			{
				limit = -1;
				return false;
			}
			return this.IsLimitedAtAddress(item.TemplateId, address, out limit);
		}

		// Token: 0x0600CD95 RID: 52629 RVA: 0x0055E3E0 File Offset: 0x0055C5E0
		public override bool CheckOverLimit(IEnumerable<Item> items, [CanBeNull] ItemAddress to, bool useItemCountInEquipment, out InteractionsHandlerClass.GClass1609 error)
		{
			foreach (IGrouping<MongoID, Item> source in items.GroupBy(new Func<Item, MongoID>(InventoryController.Class2401.class2401_0.method_2)))
			{
				InventoryController.Class2405 @class = new InventoryController.Class2405();
				@class.first = source.First<Item>();
				int num;
				if (this.IsLimitedAtAddress(@class.first, to, out num) && num >= 0)
				{
					int num2 = num;
					if (useItemCountInEquipment)
					{
						InventoryEquipment inventoryEquipment = to.GetAllParentItems(false).OfType<InventoryEquipment>().FirstOrDefault<InventoryEquipment>();
						if (inventoryEquipment != null)
						{
							IEnumerable<Item> source2 = inventoryEquipment.GetAllItemsFromCollection().Where(new Func<Item, bool>(@class.method_0));
							num2 -= source2.Sum(new Func<Item, int>(InventoryController.Class2401.class2401_0.method_3));
						}
					}
					if (source.Sum(new Func<Item, int>(InventoryController.Class2401.class2401_0.method_4)) > num2)
					{
						error = new InteractionsHandlerClass.GClass1609(@class.first, num, num2);
						return false;
					}
				}
			}
			error = null;
			return true;
		}

		// Token: 0x0600CD96 RID: 52630 RVA: 0x0055E524 File Offset: 0x0055C724
		public IResult CheckInRaidItemsRestrictions()
		{
			InteractionsHandlerClass.GClass1609 gclass;
			if (!this.CheckOverLimit(this.Inventory.GetPlayerItems(EPlayerItems.Equipment), null, false, out gclass))
			{
				return new FailedResult(gclass.GetLocalizedDescription(), 0);
			}
			return SuccessfulResult.New;
		}

		// Token: 0x0600CD97 RID: 52631 RVA: 0x001FF594 File Offset: 0x001FD794
		public virtual void NotifyMagazineChecked(string name)
		{
		}

		// Token: 0x0600CD98 RID: 52632 RVA: 0x0055E560 File Offset: 0x0055C760
		public void SetMagazineCheckedStatus(MagazineItemClass magazine, bool status, int skill, bool useOperation = true, bool notify = true)
		{
			InventoryController.Class2406 @class = new InventoryController.Class2406();
			@class.magazine = magazine;
			@class.status = status;
			if (useOperation)
			{
				this.vmethod_1(new CheckMagazineOperationClass(base.method_12(), this, @class.status, skill, @class.magazine, this.Profile), new Callback(@class.method_0));
				return;
			}
			CheckMagazineOperationClass.CheckMagazine(this, @class.magazine, this.Profile, @class.status, skill, notify);
		}

		// Token: 0x0600CD99 RID: 52633 RVA: 0x001FF596 File Offset: 0x001FD796
		public override bool Examined(Item item)
		{
			return this.Examined || item.ExaminedByDefault || this.Profile.Examined(item.TemplateId);
		}

		// Token: 0x0600CD9A RID: 52634 RVA: 0x001FF5BD File Offset: 0x001FD7BD
		public bool HasKnownMalfunction(Weapon weapon)
		{
			return weapon.MalfState.IsKnownMalfunction(this.Profile.ProfileId);
		}

		// Token: 0x0600CD9B RID: 52635 RVA: 0x001FF5D5 File Offset: 0x001FD7D5
		public bool HasKnownMalfType_1(Weapon weapon)
		{
			return this.HasKnownMalfType(weapon);
		}

		// Token: 0x0600CD9C RID: 52636 RVA: 0x001FF5DE File Offset: 0x001FD7DE
		public bool HasKnownMalfType(Weapon weapon)
		{
			return weapon.MalfState.IsKnownMalfType(this.Profile.ProfileId);
		}

		// Token: 0x0600CD9D RID: 52637 RVA: 0x0055E5D4 File Offset: 0x0055C7D4
		public virtual void ExamineMalfunction(Weapon weapon, bool clearRest = false)
		{
			if (weapon.MalfState.IsKnownMalfunction(this.Profile.ProfileId))
			{
				return;
			}
			weapon.MalfState.AddPlayerWhoKnowMalfunction(this.Profile.ProfileId, clearRest);
			Action<Weapon> examineMalfunctionEvent = this.ExamineMalfunctionEvent;
			if (examineMalfunctionEvent != null)
			{
				examineMalfunctionEvent(weapon);
			}
			if (this.Profile.SkillsInfo.IsTroubleFixingExamineMalfElite)
			{
				this.ExamineMalfunctionType(weapon);
			}
			GClass3509 operation = new GClass3509(base.method_12(), this, this.Profile.ProfileId, weapon);
			this.vmethod_1(operation, null);
		}

		// Token: 0x0600CD9E RID: 52638 RVA: 0x0055E660 File Offset: 0x0055C860
		public virtual void ExamineMalfunctionType(Weapon weapon)
		{
			if (weapon.MalfState.IsKnownMalfType(this.Profile.ProfileId))
			{
				return;
			}
			weapon.MalfState.AddPlayerWhoKnowMalfType(this.Profile.ProfileId);
			GClass3508 operation = new GClass3508(base.method_12(), this, this.Profile.ProfileId, weapon);
			this.vmethod_1(operation, null);
		}

		// Token: 0x0600CD9F RID: 52639 RVA: 0x001FF5F6 File Offset: 0x001FD7F6
		public virtual void CallUnknownMalfunctionStartRepair(Weapon weapon)
		{
		}

		// Token: 0x0600CDA0 RID: 52640 RVA: 0x001FF5F8 File Offset: 0x001FD7F8
		public virtual void CallMalfunctionRepaired(Weapon weapon)
		{
		}

		// Token: 0x0600CDA1 RID: 52641 RVA: 0x001FF5FA File Offset: 0x001FD7FA
		public virtual void ProcessFastWeaponSwitchAvailability()
		{
		}

		// Token: 0x0600CDA2 RID: 52642 RVA: 0x001FF5FC File Offset: 0x001FD7FC
		public bool Examined(string item)
		{
			return this.Profile.Examined(item);
		}

		// Token: 0x0600CDA3 RID: 52643 RVA: 0x001FF60F File Offset: 0x001FD80F
		public virtual Task<bool> TryPurchaseTraderService(ETraderServiceType serviceType, AbstractQuestControllerClass questController, string subServiceId = null)
		{
			return this.method_27(serviceType, questController, subServiceId);
		}

		// Token: 0x0600CDA4 RID: 52644 RVA: 0x0055E6C0 File Offset: 0x0055C8C0
		public void RechamberWeapon(Weapon weapon, Callback callback = null)
		{
			GStruct154<GClass3408> gstruct = InteractionsHandlerClass.SimulateRechamberWeapon(this, weapon);
			if (!gstruct.Failed)
			{
				this.vmethod_1(new GClass3505(base.method_12(), this, weapon, gstruct.Value), callback);
				return;
			}
			if (callback != null)
			{
				callback(gstruct.ToResult());
				return;
			}
			this.Logger.LogError(gstruct.Error.ToString(), Array.Empty<object>());
		}

		// Token: 0x0600CDA5 RID: 52645 RVA: 0x001FF61A File Offset: 0x001FD81A
		public virtual void GetTraderServicesDataFromServer(string traderId)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600CDA6 RID: 52646 RVA: 0x0055E72C File Offset: 0x0055C92C
		[Obsolete("Use GetReachableItemsOfTypeNonAlloc instead")]
		public IEnumerable<TItem> GetReachableItemsOfType<TItem>(Predicate<TItem> predicate = null) where TItem : Item
		{
			List<TItem> list = new List<TItem>();
			this.GetReachableItemsOfTypeNonAlloc<TItem>(list, predicate);
			return list;
		}

		// Token: 0x0600CDA7 RID: 52647 RVA: 0x001FF621 File Offset: 0x001FD821
		public void GetReachableItemsOfTypeNonAlloc<TItem>([NotNull] IList<TItem> preAllocatedList, Predicate<TItem> predicate = null) where TItem : Item
		{
			this.GetAcceptableItemsNonAlloc<TItem>(Inventory.FastAccessSlots, preAllocatedList, predicate, null);
		}

		// Token: 0x0600CDA8 RID: 52648 RVA: 0x0055E748 File Offset: 0x0055C948
		public virtual void GetAcceptableItemsNonAlloc<TItem>([NotNull] EquipmentSlot[] equipmentSlots, [NotNull] IList<TItem> preAllocatedList, Predicate<TItem> predicate = null, Predicate<GClass3248> goDeeperPredicate = null) where TItem : Item
		{
			InventoryEquipment equipment = this.Inventory.Equipment;
			foreach (EquipmentSlot slotName in equipmentSlots)
			{
				GClass3248 gclass = equipment.GetSlot(slotName).ContainedItem as GClass3248;
				if (gclass != null && (goDeeperPredicate == null || goDeeperPredicate(gclass)))
				{
					foreach (IContainer container in gclass.Containers)
					{
						foreach (Item item in container.Items)
						{
							TItem titem = item as TItem;
							if (titem != null && (predicate == null || predicate(titem)))
							{
								preAllocatedList.Add(titem);
							}
						}
					}
				}
			}
		}

		// Token: 0x0600CDA9 RID: 52649 RVA: 0x001FF631 File Offset: 0x001FD831
		public new int GetHashSum()
		{
			return this.Inventory.CreateInventoryHashSum(null);
		}

		// Token: 0x0600CDAA RID: 52650 RVA: 0x001FF63F File Offset: 0x001FD83F
		public void RaiseCriticalError()
		{
			Action criticalInventoryErrorHappened = this.CriticalInventoryErrorHappened;
			if (criticalInventoryErrorHappened == null)
			{
				return;
			}
			criticalInventoryErrorHappened();
		}

		// Token: 0x0600CDAB RID: 52651 RVA: 0x0055E84C File Offset: 0x0055CA4C
		public void RaiseEvent(GEventArgs9 args)
		{
			base.method_19(args);
			foreach (IOnSetInHands handler in this.HashSet_0.OfType<IOnSetInHands>().ToList<IOnSetInHands>())
			{
				handler.SafeOnSetInHandsInvoke(args);
			}
		}

		// Token: 0x0600CDAC RID: 52652 RVA: 0x0055E8B0 File Offset: 0x0055CAB0
		public void RaiseEvent(GEventArgs10 args)
		{
			base.method_19(args);
			foreach (GInterface191 handler in this.HashSet_0.OfType<GInterface191>().ToList<GInterface191>())
			{
				handler.SafeOnRemoveFromHandsInvoke(args);
			}
		}

		// Token: 0x0600CDAD RID: 52653 RVA: 0x001FF651 File Offset: 0x001FD851
		public void RaiseEvent(GEventArgs4 args)
		{
			base.method_19(args);
		}

		// Token: 0x0600CDAE RID: 52654 RVA: 0x001FF65A File Offset: 0x001FD85A
		public void RaiseEvent(GEventArgs5 args)
		{
			base.method_19(args);
		}

		// Token: 0x0600CDAF RID: 52655 RVA: 0x0055E914 File Offset: 0x0055CB14
		public override void RaiseBindItemEvent(GEventArgs11 args)
		{
			base.method_19(args);
			foreach (GInterface188 handler in this.HashSet_0.OfType<GInterface188>().ToList<GInterface188>())
			{
				handler.SafeOnBindItemInvoke(args);
			}
		}

		// Token: 0x0600CDB0 RID: 52656 RVA: 0x0055E978 File Offset: 0x0055CB78
		public override void RaiseUnbindItemEvent(GEventArgs12 args)
		{
			base.method_19(args);
			foreach (GInterface189 handler in this.HashSet_0.OfType<GInterface189>().ToList<GInterface189>())
			{
				handler.SafeOnUnbindItemInvoke(args);
			}
		}

		// Token: 0x0400A016 RID: 40982
		[NonSerialized]
		public static EquipmentSlot[] HiddenFromSelf = new EquipmentSlot[]
		{
			EquipmentSlot.Dogtag
		};

		// Token: 0x0400A017 RID: 40983
		[NonSerialized]
		public static EquipmentSlot[] HiddenFromOthers = new EquipmentSlot[]
		{
			EquipmentSlot.SecuredContainer
		};

		// Token: 0x0400A018 RID: 40984
		[NonSerialized]
		public static EquipmentSlot[] AnimatedSlots = new EquipmentSlot[]
		{
			EquipmentSlot.Backpack
		};

		// Token: 0x0400A01F RID: 40991
		[NonSerialized]
		public Dictionary<string, int> RestrictionsInRaid;

		// Token: 0x0400A020 RID: 40992
		[NonSerialized]
		public new bool Examined;

		// Token: 0x0400A021 RID: 40993
		[NonSerialized]
		public bool Examining;

		// Token: 0x02003171 RID: 12657
		[CompilerGenerated]
		[Serializable]
		public class Class2401
		{
			// Token: 0x06014121 RID: 82209 RVA: 0x0025216F File Offset: 0x0025036F
			public string method_0(BackendConfigSettingsClass.GClass1737 restriction)
			{
				return restriction.TemplateId;
			}

			// Token: 0x06014122 RID: 82210 RVA: 0x00252177 File Offset: 0x00250377
			public int method_1(BackendConfigSettingsClass.GClass1737 restriction)
			{
				return restriction.MaxInRaid;
			}

			// Token: 0x06014123 RID: 82211 RVA: 0x0025217F File Offset: 0x0025037F
			public MongoID method_2(Item selecting)
			{
				return selecting.TemplateId;
			}

			// Token: 0x06014124 RID: 82212 RVA: 0x00252187 File Offset: 0x00250387
			public int method_3(Item x)
			{
				return x.StackObjectsCount;
			}

			// Token: 0x06014125 RID: 82213 RVA: 0x0025218F File Offset: 0x0025038F
			public int method_4(Item x)
			{
				return x.StackObjectsCount;
			}

			// Token: 0x04010B6B RID: 68459
			public static readonly InventoryController.Class2401 class2401_0 = new InventoryController.Class2401();

			// Token: 0x04010B6C RID: 68460
			public static Func<BackendConfigSettingsClass.GClass1737, string> func_0;

			// Token: 0x04010B6D RID: 68461
			public static Func<BackendConfigSettingsClass.GClass1737, int> func_1;

			// Token: 0x04010B6E RID: 68462
			public static Func<Item, MongoID> func_2;

			// Token: 0x04010B6F RID: 68463
			public static Func<Item, int> func_3;

			// Token: 0x04010B70 RID: 68464
			public static Func<Item, int> func_4;
		}

		// Token: 0x02003172 RID: 12658
		[CompilerGenerated]
		public class Class2402
		{
			// Token: 0x06014127 RID: 82215 RVA: 0x0025219F File Offset: 0x0025039F
			public Slot method_0(EquipmentSlot slotType)
			{
				return this.inventoryController_0.Inventory.Equipment.GetSlot(slotType);
			}

			// Token: 0x06014128 RID: 82216 RVA: 0x002521B7 File Offset: 0x002503B7
			public bool method_1(Slot slot)
			{
				return slot == this.parentSlot;
			}

			// Token: 0x04010B71 RID: 68465
			public InventoryController inventoryController_0;

			// Token: 0x04010B72 RID: 68466
			public Slot parentSlot;
		}

		// Token: 0x02003173 RID: 12659
		[CompilerGenerated]
		public class Class2403
		{
			// Token: 0x0601412A RID: 82218 RVA: 0x002521CA File Offset: 0x002503CA
			public bool method_0(KeyValuePair<EBoundItem, Item> x)
			{
				return x.Value == this.item;
			}

			// Token: 0x04010B73 RID: 68467
			public Item item;
		}

		// Token: 0x02003174 RID: 12660
		[CompilerGenerated]
		public class Class2404
		{
			// Token: 0x0601412C RID: 82220 RVA: 0x006E1888 File Offset: 0x006DFA88
			public void method_0(IResult examineResult)
			{
				if (examineResult.Failed)
				{
					return;
				}
				TraderControllerClass traderControllerClass = this.inventoryController_0;
				BaseInventoryOperationClass baseInventoryOperationClass = this.operation;
				Callback callback;
				if ((callback = this.callback_0) == null)
				{
					callback = (this.callback_0 = new Callback(this.method_1));
				}
				traderControllerClass.vmethod_1(baseInventoryOperationClass, callback);
			}

			// Token: 0x0601412D RID: 82221 RVA: 0x002521E3 File Offset: 0x002503E3
			public void method_1(IResult result)
			{
				this.inventoryController_0.Examining = false;
				Callback callback = this.callback;
				if (callback == null)
				{
					return;
				}
				callback(result);
			}

			// Token: 0x04010B74 RID: 68468
			public InventoryController inventoryController_0;

			// Token: 0x04010B75 RID: 68469
			public ExamineOperationClass operation;

			// Token: 0x04010B76 RID: 68470
			public Callback callback;

			// Token: 0x04010B77 RID: 68471
			public Callback callback_0;
		}

		// Token: 0x02003175 RID: 12661
		[CompilerGenerated]
		public class Class2405
		{
			// Token: 0x0601412F RID: 82223 RVA: 0x0025220A File Offset: 0x0025040A
			public bool method_0(Item x)
			{
				return x.TemplateId == this.first.TemplateId;
			}

			// Token: 0x04010B78 RID: 68472
			public Item first;
		}

		// Token: 0x02003176 RID: 12662
		[CompilerGenerated]
		public class Class2406
		{
			// Token: 0x06014131 RID: 82225 RVA: 0x0025222A File Offset: 0x0025042A
			public void method_0(IResult arg)
			{
				Debug.Log(string.Format("> Change checked status on ({0}) to: {1}", this.magazine.ShortName.Localized(null), this.status));
			}

			// Token: 0x04010B79 RID: 68473
			public MagazineItemClass magazine;

			// Token: 0x04010B7A RID: 68474
			public bool status;
		}
	}
}
