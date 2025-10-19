using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x0200192C RID: 6444
	public class Slot : IContainer, IItemContainer
	{
		// Token: 0x1400035E RID: 862
		// (add) Token: 0x0600C7F6 RID: 51190 RVA: 0x00551F80 File Offset: 0x00550180
		// (remove) Token: 0x0600C7F7 RID: 51191 RVA: 0x00551FB8 File Offset: 0x005501B8
		public event Action<Item> OnAddOrRemoveItem;

		// Token: 0x17002072 RID: 8306
		// (get) Token: 0x0600C7F8 RID: 51192 RVA: 0x001FBE73 File Offset: 0x001FA073
		// (set) Token: 0x0600C7F9 RID: 51193 RVA: 0x001FBE7B File Offset: 0x001FA07B
		[CanBeNull]
		public virtual Item ContainedItem { get; set; }

		// Token: 0x17002073 RID: 8307
		// (get) Token: 0x0600C7FA RID: 51194 RVA: 0x001FBE84 File Offset: 0x001FA084
		[NotNull]
		public virtual Item ParentItem { get; }

		// Token: 0x17002074 RID: 8308
		// (get) Token: 0x0600C7FB RID: 51195 RVA: 0x001FBE8C File Offset: 0x001FA08C
		public BindableStateClass<Item> ReactiveContainedItem
		{
			get
			{
				this.ReactiveContainedItem_1.Value = this.ContainedItem;
				return this.ReactiveContainedItem_1;
			}
		}

		// Token: 0x17002075 RID: 8309
		// (get) Token: 0x0600C7FC RID: 51196 RVA: 0x001FBEA5 File Offset: 0x001FA0A5
		public string ID { get; }

		// Token: 0x17002076 RID: 8310
		// (get) Token: 0x0600C7FD RID: 51197 RVA: 0x001FBEAD File Offset: 0x001FA0AD
		public string FullId
		{
			get
			{
				return string.Format("{0} {1}", this.ID, this.ParentItem.TemplateId);
			}
		}

		// Token: 0x17002077 RID: 8311
		// (get) Token: 0x0600C7FE RID: 51198 RVA: 0x00551FF0 File Offset: 0x005501F0
		public string Name
		{
			get
			{
				if (!string.IsNullOrEmpty(this.CachedSlotName))
				{
					return this.CachedSlotName;
				}
				foreach (object obj in Enum.GetValues(typeof(EWeaponModType)))
				{
					string text = ((EWeaponModType)obj).ToString();
					if (this.ID.Contains(text))
					{
						this.CachedSlotName = text;
						return text;
					}
				}
				this.CachedSlotName = this.ID;
				return this.ID;
			}
		}

		// Token: 0x17002078 RID: 8312
		// (get) Token: 0x0600C7FF RID: 51199 RVA: 0x005520A0 File Offset: 0x005502A0
		public bool IsSpecial
		{
			get
			{
				bool? isSpecial_ = this.IsSpecial_1;
				if (isSpecial_ == null)
				{
					bool? flag = this.IsSpecial_1 = new bool?(this.ID.Contains("SpecialSlot"));
					return flag.Value;
				}
				return isSpecial_.GetValueOrDefault();
			}
		}

		// Token: 0x0600C800 RID: 51200 RVA: 0x001FBECF File Offset: 0x001FA0CF
		public string LocalizedName()
		{
			return this.Name.Localized(null);
		}

		// Token: 0x17002079 RID: 8313
		// (get) Token: 0x0600C801 RID: 51201 RVA: 0x001FBEDD File Offset: 0x001FA0DD
		public IEnumerable<Item> Items
		{
			get
			{
				if (this.ContainedItem != null)
				{
					yield return this.ContainedItem;
				}
				yield break;
			}
		}

		// Token: 0x0600C802 RID: 51202 RVA: 0x005520EC File Offset: 0x005502EC
		public bool TryFindItem(string itemId, out Item item)
		{
			if (this.ContainedItem == null)
			{
				item = null;
				return false;
			}
			if (this.ContainedItem.Id == itemId)
			{
				item = this.ContainedItem;
				return true;
			}
			GClass3248 gclass = this.ContainedItem as GClass3248;
			if (gclass != null)
			{
				return gclass.TryFindItem(itemId, out item);
			}
			item = null;
			return false;
		}

		// Token: 0x0600C803 RID: 51203 RVA: 0x00552140 File Offset: 0x00550340
		public bool TryFindItem(Func<Item, bool> predicate, out Item item)
		{
			item = null;
			if (this.ContainedItem == null)
			{
				return false;
			}
			if (predicate(this.ContainedItem))
			{
				item = this.ContainedItem;
				return true;
			}
			GClass3248 gclass = this.ContainedItem as GClass3248;
			return gclass != null && gclass.TryFindItem(predicate, out item);
		}

		// Token: 0x1700207A RID: 8314
		// (get) Token: 0x0600C804 RID: 51204 RVA: 0x001FBEED File Offset: 0x001FA0ED
		public EParentMergeType MergeContainerWithChildren { get; }

		// Token: 0x1700207B RID: 8315
		// (get) Token: 0x0600C805 RID: 51205 RVA: 0x001FBEF5 File Offset: 0x001FA0F5
		public EBodyPartColliderType[] ArmorColliders { get; }

		// Token: 0x1700207C RID: 8316
		// (get) Token: 0x0600C806 RID: 51206 RVA: 0x001FBEFD File Offset: 0x001FA0FD
		public EArmorPlateCollider ArmorPlateColliderMask { get; }

		// Token: 0x1700207D RID: 8317
		// (get) Token: 0x0600C807 RID: 51207 RVA: 0x001FBF05 File Offset: 0x001FA105
		public ItemFilter[] Filters { get; }

		// Token: 0x1700207E RID: 8318
		// (get) Token: 0x0600C808 RID: 51208 RVA: 0x001FBF0D File Offset: 0x001FA10D
		public bool Locked { get; }

		// Token: 0x1700207F RID: 8319
		// (get) Token: 0x0600C809 RID: 51209 RVA: 0x001FBF15 File Offset: 0x001FA115
		// (set) Token: 0x0600C80A RID: 51210 RVA: 0x001FBF1D File Offset: 0x001FA11D
		public bool BluntDamageReduceFromSoftArmor { get; set; }

		// Token: 0x0600C80B RID: 51211 RVA: 0x001FBF26 File Offset: 0x001FA126
		public Slot(Slot slot, CompoundItem parentItem) : this(slot.ID, slot.Filters, slot.Required, slot.MergeContainerWithChildren)
		{
			this.ParentItem = parentItem;
		}

		// Token: 0x0600C80C RID: 51212 RVA: 0x0055218C File Offset: 0x0055038C
		public Slot(string id, ItemFilter[] filters, bool required, EParentMergeType mergeSlotWithChildren)
		{
			this.ID = id;
			this.ParentItem = null;
			this.Required = required;
			this.MergeContainerWithChildren = mergeSlotWithChildren;
			this.Filters = filters;
			if (filters.Any<ItemFilter>() && filters.First<ItemFilter>() != null)
			{
				this.Locked = filters.First<ItemFilter>().locked;
			}
			if (filters.Any<ItemFilter>() && filters.First<ItemFilter>() != null)
			{
				this.BluntDamageReduceFromSoftArmor = filters.First<ItemFilter>().bluntDamageReduceFromSoftArmor;
			}
			this.ArmorColliders = this.method_0().ToArray<EBodyPartColliderType>();
			this.ArmorPlateColliderMask = this.method_1();
		}

		// Token: 0x0600C80D RID: 51213 RVA: 0x001FBF4D File Offset: 0x001FA14D
		public IEnumerable<EBodyPartColliderType> method_0()
		{
			Slot.Class2327 @class = new Slot.Class2327(-2);
			@class.slot_0 = this;
			return @class;
		}

		// Token: 0x0600C80E RID: 51214 RVA: 0x00552238 File Offset: 0x00550438
		public EArmorPlateCollider method_1()
		{
			EArmorPlateCollider earmorPlateCollider = (EArmorPlateCollider)0;
			foreach (ItemFilter itemFilter in this.Filters)
			{
				if (((itemFilter != null) ? itemFilter.armorPlateColliders : null) != null)
				{
					foreach (EArmorPlateCollider earmorPlateCollider2 in itemFilter.armorPlateColliders)
					{
						earmorPlateCollider |= earmorPlateCollider2;
					}
				}
			}
			return earmorPlateCollider;
		}

		// Token: 0x0600C80F RID: 51215 RVA: 0x001FBF5D File Offset: 0x001FA15D
		public void ApplyContainedItem()
		{
			this.ReactiveContainedItem_1.Value = this.ContainedItem;
		}

		// Token: 0x0600C810 RID: 51216 RVA: 0x00552298 File Offset: 0x00550498
		public bool method_2(Item item)
		{
			InventoryController inventoryController = this.ParentItem.CurrentAddress.GetOwnerOrNull() as InventoryController;
			return inventoryController == null || inventoryController.Examined(item);
		}

		// Token: 0x0600C811 RID: 51217 RVA: 0x001FBF70 File Offset: 0x001FA170
		public IEnumerable<Slot> method_3(Item item)
		{
			Slot.Class2328 @class = new Slot.Class2328(-2);
			@class.slot_1 = this;
			@class.item_1 = item;
			return @class;
		}

		// Token: 0x0600C812 RID: 51218 RVA: 0x005522C8 File Offset: 0x005504C8
		public GStruct156<bool> method_4(Item item)
		{
			if (!this.MergesWithChildren())
			{
				return true;
			}
			Item item2 = this.ParentItem.GetRootItem();
			ItemAddress currentAddress = item2.CurrentAddress;
			if (currentAddress != null && currentAddress.Container.MergesWithChildren())
			{
				item2 = item2.CurrentAddress.Container.ParentItem;
			}
			Item[] array = item2.GetMergedItemContent().ToArray<Item>();
			Slot.Struct892[] source = array.SelectMany(new Func<Item, IEnumerable<Slot.Struct892>>(Slot.Class2322.class2322_0.method_0)).ToArray<Slot.Struct892>();
			Item[] array2 = item.GetMergedItemContent().ToArray<Item>();
			Slot.Struct892[] source2 = array2.SelectMany(new Func<Item, IEnumerable<Slot.Struct892>>(Slot.Class2322.class2322_0.method_1)).ToArray<Slot.Struct892>();
			Item[] array3 = array;
			for (int i = 0; i < array3.Length; i++)
			{
				Slot.Class2325 @class = new Slot.Class2325();
				@class.existingItem = array3[i];
				Slot.Struct892 @struct = source2.FirstOrDefault(new Func<Slot.Struct892, bool>(@class.method_0));
				if (@struct.Item != null)
				{
					return new Slot.GClass1580(@struct.Item, item2, @class.existingItem);
				}
			}
			array3 = array2;
			for (int i = 0; i < array3.Length; i++)
			{
				Slot.Class2326 class2 = new Slot.Class2326();
				class2.newItem = array3[i];
				Slot.Struct892 struct2 = source.FirstOrDefault(new Func<Slot.Struct892, bool>(class2.method_0));
				if (struct2.Item != null)
				{
					return new Slot.GClass1580(class2.newItem, item2, struct2.Item);
				}
			}
			return true;
		}

		// Token: 0x0600C813 RID: 51219 RVA: 0x001FBF87 File Offset: 0x001FA187
		public virtual bool CanAcceptRaid(out InventoryError error)
		{
			error = null;
			return true;
		}

		// Token: 0x0600C814 RID: 51220 RVA: 0x001FBF8D File Offset: 0x001FA18D
		public bool CheckCompatibility(Item item)
		{
			return this.Filters.CheckItemFilter(item);
		}

		// Token: 0x0600C815 RID: 51221 RVA: 0x00552450 File Offset: 0x00550650
		public GStruct156<bool> method_5(Item item, bool ignoreRestrictions = false, bool ignoreMalfunction = false)
		{
			if (this.ContainedItem != null)
			{
				return new Slot.GClass1578(item, this);
			}
			if (ignoreRestrictions)
			{
				return true;
			}
			if (this.Locked)
			{
				return new Slot.GClass1571(this);
			}
			InventoryError error;
			if (!this.CanAcceptRaid(out error))
			{
				return error;
			}
			if (!this.method_2(item) && !(item is AmmoItemClass))
			{
				return new Slot.GClass1575(item, this);
			}
			if (!this.CheckCompatibility(item))
			{
				return new Slot.GClass1579(item, this);
			}
			if (this.BlockerSlots.Count > 0)
			{
				return new Slot.GClass1572(item, this);
			}
			GStruct156<bool> gstruct = this.method_4(item);
			if (gstruct.Failed)
			{
				return gstruct.Error;
			}
			if (item.IsSpecialSlotOnly && !this.IsSpecial)
			{
				return new Slot.GClass1579(item, this);
			}
			if (this.ConflictingSlots != null)
			{
				using (IEnumerator<Slot> enumerator = this.method_3(item).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						Slot slot = enumerator.Current;
						if (slot.ContainedItem != null)
						{
							return new Slot.GClass1573(item, this, slot);
						}
					}
					goto IL_125;
				}
				GStruct156<bool> result;
				return result;
			}
			IL_125:
			if (!ignoreMalfunction)
			{
				Weapon weapon = this.ParentItem.GetRootItem() as Weapon;
				if (weapon != null && weapon.IncompatibleByMalfunction(item))
				{
					return new InteractionsHandlerClass.GClass1591(item, weapon);
				}
			}
			Weapon weapon2 = item as Weapon;
			if (weapon2 != null && this.ID != "BuildSlot")
			{
				List<Slot> list = weapon2.MissingVitalParts.ToList<Slot>();
				if (list.Any<Slot>())
				{
					return new Slot.GClass1577(weapon2, this, list);
				}
			}
			return true;
		}

		// Token: 0x0600C816 RID: 51222 RVA: 0x001FBF9B File Offset: 0x001FA19B
		public void ChangeContainedItemDirectly(Item item)
		{
			this.ContainedItem = item;
			if (this.ContainedItem != null)
			{
				this.ContainedItem.CurrentAddress = this.CreateItemAddress();
			}
		}

		// Token: 0x0600C817 RID: 51223 RVA: 0x00552608 File Offset: 0x00550808
		public void method_6(Item item)
		{
			if (item.CurrentAddress != null)
			{
				throw new GException16(string.Format("Trying to add {0} to {1} when it is already in {2}", item, this, item.Parent));
			}
			this.ContainedItem = item;
			item.CurrentAddress = this.CreateItemAddress();
			Action<Item> onAddOrRemoveItem = this.OnAddOrRemoveItem;
			if (onAddOrRemoveItem == null)
			{
				return;
			}
			onAddOrRemoveItem(item);
		}

		// Token: 0x0600C818 RID: 51224 RVA: 0x001FBFBD File Offset: 0x001FA1BD
		public GStruct154<GClass3414> Add(Item item, bool simulate, bool ignoreMalfunction = false)
		{
			return this.method_7(item, false, ignoreMalfunction, simulate);
		}

		// Token: 0x0600C819 RID: 51225 RVA: 0x001FBFC9 File Offset: 0x001FA1C9
		public GStruct154<GClass3414> AddWithoutRestrictions(Item item)
		{
			return this.method_7(item, true, true, false);
		}

		// Token: 0x0600C81A RID: 51226 RVA: 0x0055265C File Offset: 0x0055085C
		public GStruct154<GClass3414> method_7(Item item, bool ignoreRestrictions, bool ignoreMalfunction, bool simulate)
		{
			GStruct156<bool> gstruct = this.method_5(item, ignoreRestrictions, ignoreMalfunction);
			if (gstruct.Failed)
			{
				return gstruct.Error;
			}
			if (item.StackObjectsCount != 1)
			{
				return new Slot.GClass1574(item, this, 1);
			}
			if (!ignoreRestrictions && !item.ParentRecursiveCheck(this.ParentItem))
			{
				return new Slot.GClass1579(item, this);
			}
			if (simulate)
			{
				return new GClass3414(item, this.CreateItemAddress(), 1, true);
			}
			this.method_6(item);
			foreach (Slot slot in this.method_3(item))
			{
				slot.BlockerSlots.Add(this);
			}
			return new GClass3414(item, item.Parent, 1, false);
		}

		// Token: 0x0600C81B RID: 51227 RVA: 0x001FBFD5 File Offset: 0x001FA1D5
		public GStruct154<GClass3413> RemoveItem(bool simulate = false)
		{
			return this.RemoveItemInternal(simulate, false);
		}

		// Token: 0x0600C81C RID: 51228 RVA: 0x001FBFDF File Offset: 0x001FA1DF
		public GStruct154<GClass3413> RemoveItemWithoutRestrictions()
		{
			return this.RemoveItemInternal(false, true);
		}

		// Token: 0x0600C81D RID: 51229 RVA: 0x00552738 File Offset: 0x00550938
		public virtual GStruct154<GClass3413> RemoveItemInternal(bool simulate, bool ignoreRestrictions)
		{
			Item containedItem = this.ContainedItem;
			if (containedItem == null)
			{
				return new Slot.Class1025(null, this);
			}
			if (containedItem.CurrentAddress == null)
			{
				Debug.LogError(string.Format("Item in slot {0} doesn't have an address: {1}", this.ID, containedItem));
			}
			if (!ignoreRestrictions)
			{
				if (this.Locked)
				{
					return new Slot.GClass1571(this);
				}
				if (!(containedItem is AmmoItemClass) && !this.method_2(containedItem))
				{
					return new Slot.GClass1576(containedItem, this);
				}
				Weapon weapon = this.ParentItem.GetRootItem() as Weapon;
				if (weapon != null && weapon.IncompatibleByMalfunction(containedItem))
				{
					return new InteractionsHandlerClass.GClass1591(containedItem, weapon);
				}
			}
			ItemAddress from = this.CreateItemAddress();
			if (simulate)
			{
				return new GClass3413(containedItem, from, true);
			}
			foreach (Slot slot in this.method_3(containedItem))
			{
				slot.BlockerSlots.Remove(this);
			}
			this.ContainedItem = null;
			containedItem.CurrentAddress = null;
			Action<Item> onAddOrRemoveItem = this.OnAddOrRemoveItem;
			if (onAddOrRemoveItem != null)
			{
				onAddOrRemoveItem(containedItem);
			}
			return new GClass3413(containedItem, from, false);
		}

		// Token: 0x0600C81E RID: 51230 RVA: 0x001FBFE9 File Offset: 0x001FA1E9
		public ItemAddress CreateItemAddress()
		{
			return new Slot.Class2456(this);
		}

		// Token: 0x0600C81F RID: 51231 RVA: 0x00552864 File Offset: 0x00550A64
		public bool CanReplace(Item item)
		{
			return this.RemoveItem(true).Succeeded && this.CheckCompatibility(item);
		}

		// Token: 0x0600C820 RID: 51232 RVA: 0x001FBFF1 File Offset: 0x001FA1F1
		public override string ToString()
		{
			string str = "slot ";
			string id = this.ID;
			string str2 = " in ";
			Item parentItem = this.ParentItem;
			return str + id + str2 + ((parentItem != null) ? parentItem.ToString() : null);
		}

		// Token: 0x0600C821 RID: 51233 RVA: 0x0055288C File Offset: 0x00550A8C
		public bool TryFindLocationForItem(Item item, out ItemAddress location)
		{
			Error error;
			location = this.FindLocationForItem(item, out error);
			return location != null;
		}

		// Token: 0x0600C822 RID: 51234 RVA: 0x005528AC File Offset: 0x00550AAC
		[CanBeNull]
		public ItemAddress FindLocationForItem(Item item, out Error error)
		{
			GStruct156<bool> gstruct = this.method_5(item, false, false);
			ItemAddress result = gstruct.Succeeded ? this.CreateItemAddress() : null;
			error = gstruct.Error;
			return result;
		}

		// Token: 0x0600C823 RID: 51235 RVA: 0x001FC01A File Offset: 0x001FA21A
		public ItemAddress CreateItemAddress_1(GClass1950 descriptor)
		{
			return this.CreateItemAddress();
		}

		// Token: 0x0600C824 RID: 51236 RVA: 0x005528E0 File Offset: 0x00550AE0
		public int GetHashSum()
		{
			int num = 391 + this.ParentItem.Id.GetHashCode();
			num = num * 23 + this.ID.GetHashCode();
			if (this.ContainedItem != null)
			{
				num = num * 23 + this.ContainedItem.GetHashSum();
			}
			return num;
		}

		// Token: 0x04009CB1 RID: 40113
		[NonSerialized]
		public const string SPECIAL_SLOT_PREFIX = "SpecialSlot";

		// Token: 0x04009CB2 RID: 40114
		public const string BUILD_SLOT = "BuildSlot";

		// Token: 0x04009CB4 RID: 40116
		public readonly bool Required;

		// Token: 0x04009CB5 RID: 40117
		[NonSerialized]
		public BindableStateClass<Item> ReactiveContainedItem_1 = new BindableStateClass<Item>();

		// Token: 0x04009CB6 RID: 40118
		public Dictionary<string, Slot> ConflictingSlots;

		// Token: 0x04009CB7 RID: 40119
		public readonly List<Slot> BlockerSlots = new List<Slot>();

		// Token: 0x04009CB8 RID: 40120
		[NonSerialized]
		public string CachedSlotName;

		// Token: 0x04009CB9 RID: 40121
		public bool Deleted;

		// Token: 0x04009CBA RID: 40122
		[NonSerialized]
		public bool? IsSpecial_1;

		// Token: 0x02003106 RID: 12550
		public class Class2456 : GClass3391
		{
			// Token: 0x06013E7E RID: 81534 RVA: 0x0025036F File Offset: 0x0024E56F
			public Class2456(Slot slot) : base(slot)
			{
			}
		}

		// Token: 0x02003107 RID: 12551
		public struct Struct892
		{
			// Token: 0x06013E7F RID: 81535 RVA: 0x00250378 File Offset: 0x0024E578
			public Struct892(Item item, string conflictingTemplateId)
			{
				this.Item = item;
				this.ConflictingTemplateId = conflictingTemplateId;
			}

			// Token: 0x040109BF RID: 68031
			public readonly Item Item;

			// Token: 0x040109C0 RID: 68032
			public readonly string ConflictingTemplateId;
		}

		// Token: 0x02003108 RID: 12552
		public class GClass1570 : InventoryError
		{
			// Token: 0x06013E80 RID: 81536 RVA: 0x00250388 File Offset: 0x0024E588
			public override string ToString()
			{
				return "Equipped locked slot";
			}

			// Token: 0x06013E81 RID: 81537 RVA: 0x0025038F File Offset: 0x0024E58F
			public override string GetLocalizedDescription()
			{
				return "<color=red>" + "Equipped locked slot".Localized(null) + "</color>";
			}
		}

		// Token: 0x02003109 RID: 12553
		public class GClass1571 : InventoryError
		{
			// Token: 0x06013E83 RID: 81539 RVA: 0x002503B3 File Offset: 0x0024E5B3
			public GClass1571(Slot slot)
			{
				this.Slot = slot;
			}

			// Token: 0x06013E84 RID: 81540 RVA: 0x002503C2 File Offset: 0x0024E5C2
			public override string ToString()
			{
				Slot slot = this.Slot;
				return ((slot != null) ? slot.ToString() : null) + "is locked";
			}

			// Token: 0x06013E85 RID: 81541 RVA: 0x002503E0 File Offset: 0x0024E5E0
			public override string GetLocalizedDescription()
			{
				return "Inventory Errors/Slot is locked".Localized(null);
			}

			// Token: 0x040109C1 RID: 68033
			public readonly Slot Slot;
		}

		// Token: 0x0200310A RID: 12554
		public class GClass1572 : InventoryError
		{
			// Token: 0x06013E86 RID: 81542 RVA: 0x002503ED File Offset: 0x0024E5ED
			public GClass1572(Item item, Slot slot)
			{
				this.Item = item;
				this.Slot = slot;
			}

			// Token: 0x06013E87 RID: 81543 RVA: 0x006DE4A8 File Offset: 0x006DC6A8
			public override string ToString()
			{
				string[] array = new string[5];
				int num = 0;
				Slot slot = this.Slot;
				array[num] = ((slot != null) ? slot.ToString() : null);
				array[1] = " is blocked by ";
				array[2] = string.Join(", ", this.Slot.BlockerSlots.Select(new Func<Slot, string>(Slot.GClass1572.Class2319.class2319_0.method_0)).ToArray<string>());
				array[3] = " when adding ";
				int num2 = 4;
				Item item = this.Item;
				array[num2] = ((item != null) ? item.ToString() : null);
				return string.Concat(array);
			}

			// Token: 0x06013E88 RID: 81544 RVA: 0x006DE53C File Offset: 0x006DC73C
			public override string GetLocalizedDescription()
			{
				return string.Format("Inventory Errors/Slot is blocked".Localized(null), string.Join(", ", this.Slot.BlockerSlots.Select(new Func<Slot, string>(Slot.GClass1572.Class2319.class2319_0.method_1)).ToArray<string>()));
			}

			// Token: 0x040109C2 RID: 68034
			public readonly Item Item;

			// Token: 0x040109C3 RID: 68035
			public readonly Slot Slot;

			// Token: 0x02003AA8 RID: 15016
			[CompilerGenerated]
			[Serializable]
			public class Class2319
			{
				// Token: 0x06016173 RID: 90483 RVA: 0x0026987E File Offset: 0x00267A7E
				public string method_0(Slot x)
				{
					Item containedItem = x.ContainedItem;
					return ((containedItem != null) ? containedItem.ToString() : null) + " in " + ((x != null) ? x.ToString() : null);
				}

				// Token: 0x06016174 RID: 90484 RVA: 0x002698A9 File Offset: 0x00267AA9
				public string method_1(Slot x)
				{
					Item containedItem = x.ContainedItem;
					if (containedItem == null)
					{
						return null;
					}
					return containedItem.Name.Localized(null);
				}

				// Token: 0x04012BC7 RID: 76743
				public static readonly Slot.GClass1572.Class2319 class2319_0 = new Slot.GClass1572.Class2319();

				// Token: 0x04012BC8 RID: 76744
				public static Func<Slot, string> func_0;

				// Token: 0x04012BC9 RID: 76745
				public static Func<Slot, string> func_1;
			}
		}

		// Token: 0x0200310B RID: 12555
		public class GClass1573 : InventoryError
		{
			// Token: 0x06013E89 RID: 81545 RVA: 0x00250403 File Offset: 0x0024E603
			public GClass1573(Item item, Slot slot, Slot conflictingSlot)
			{
				this.Item = item;
				this.Slot = slot;
				this.ConflictingSlot = conflictingSlot;
			}

			// Token: 0x06013E8A RID: 81546 RVA: 0x006DE598 File Offset: 0x006DC798
			public override string ToString()
			{
				string[] array = new string[7];
				int num = 0;
				Item item = this.Item;
				array[num] = ((item != null) ? item.ToString() : null);
				array[1] = " requires ";
				int num2 = 2;
				Slot conflictingSlot = this.ConflictingSlot;
				array[num2] = ((conflictingSlot != null) ? conflictingSlot.ToString() : null);
				array[3] = " not to be blocked which is taken by ";
				int num3 = 4;
				Item containedItem = this.ConflictingSlot.ContainedItem;
				array[num3] = ((containedItem != null) ? containedItem.ToString() : null);
				array[5] = " when adding to ";
				int num4 = 6;
				Slot slot = this.Slot;
				array[num4] = ((slot != null) ? slot.ToString() : null);
				return string.Concat(array);
			}

			// Token: 0x06013E8B RID: 81547 RVA: 0x00250420 File Offset: 0x0024E620
			public override string GetLocalizedDescription()
			{
				return string.Format("Inventory Errors/Conflicting slot".Localized(null), this.ConflictingSlot.ID.Localized(null));
			}

			// Token: 0x040109C4 RID: 68036
			public readonly Item Item;

			// Token: 0x040109C5 RID: 68037
			public readonly Slot Slot;

			// Token: 0x040109C6 RID: 68038
			public readonly Slot ConflictingSlot;
		}

		// Token: 0x0200310C RID: 12556
		public class GClass1574 : InventoryError
		{
			// Token: 0x06013E8C RID: 81548 RVA: 0x00250443 File Offset: 0x0024E643
			public GClass1574(Item item, Slot slot, int maxAllowedCount)
			{
				this.Item = item;
				this.Slot = slot;
				this.MaxAllowedCount = maxAllowedCount;
			}

			// Token: 0x06013E8D RID: 81549 RVA: 0x006DE624 File Offset: 0x006DC824
			public override string ToString()
			{
				string[] array = new string[7];
				int num = 0;
				Item item = this.Item;
				array[num] = ((item != null) ? item.ToString() : null);
				array[1] = " has too large stack count ";
				array[2] = this.Item.StackObjectsCount.ToString();
				array[3] = " when ";
				int num2 = 4;
				Slot slot = this.Slot;
				array[num2] = ((slot != null) ? slot.ToString() : null);
				array[5] = " only allows ";
				array[6] = this.MaxAllowedCount.ToString();
				return string.Concat(array);
			}

			// Token: 0x040109C7 RID: 68039
			public readonly Item Item;

			// Token: 0x040109C8 RID: 68040
			public readonly Slot Slot;

			// Token: 0x040109C9 RID: 68041
			public readonly int MaxAllowedCount;
		}

		// Token: 0x0200310D RID: 12557
		public class GClass1575 : InventoryError
		{
			// Token: 0x06013E8E RID: 81550 RVA: 0x00250460 File Offset: 0x0024E660
			public GClass1575(Item item, Slot slot)
			{
				this.Item = item;
				this.Slot = slot;
			}

			// Token: 0x06013E8F RID: 81551 RVA: 0x00250476 File Offset: 0x0024E676
			public override string ToString()
			{
				Slot slot = this.Slot;
				string str = (slot != null) ? slot.ToString() : null;
				string str2 = " doesn't allow adding ";
				Item item = this.Item;
				return str + str2 + ((item != null) ? item.ToString() : null) + " when it's not examined";
			}

			// Token: 0x06013E90 RID: 81552 RVA: 0x002504AB File Offset: 0x0024E6AB
			public override string GetLocalizedDescription()
			{
				if (!(this.Slot.ParentItem is InventoryEquipment))
				{
					return "Inventory Errors/Not examined install".Localized(null);
				}
				return "Inventory Errors/Not examined equip".Localized(null);
			}

			// Token: 0x040109CA RID: 68042
			public readonly Item Item;

			// Token: 0x040109CB RID: 68043
			public readonly Slot Slot;
		}

		// Token: 0x0200310E RID: 12558
		public class GClass1576 : InventoryError
		{
			// Token: 0x06013E91 RID: 81553 RVA: 0x002504D6 File Offset: 0x0024E6D6
			public GClass1576(Item item, Slot slot)
			{
				this.Item = item;
				this.Slot = slot;
			}

			// Token: 0x06013E92 RID: 81554 RVA: 0x002504EC File Offset: 0x0024E6EC
			public override string ToString()
			{
				Slot slot = this.Slot;
				string str = (slot != null) ? slot.ToString() : null;
				string str2 = " doesn't allow removing ";
				Item item = this.Item;
				return str + str2 + ((item != null) ? item.ToString() : null) + " when it's not examined";
			}

			// Token: 0x06013E93 RID: 81555 RVA: 0x00250521 File Offset: 0x0024E721
			public override string GetLocalizedDescription()
			{
				if (!(this.Slot.ParentItem is InventoryEquipment))
				{
					return "Inventory Errors/Take not examined install".Localized(null);
				}
				return "Inventory Errors/Take not examined equip".Localized(null);
			}

			// Token: 0x040109CC RID: 68044
			public readonly Item Item;

			// Token: 0x040109CD RID: 68045
			public readonly Slot Slot;
		}

		// Token: 0x0200310F RID: 12559
		public class GClass1577 : InventoryError
		{
			// Token: 0x06013E94 RID: 81556 RVA: 0x0025054C File Offset: 0x0024E74C
			public GClass1577(Item item, IContainer container, IEnumerable<Slot> missingParts)
			{
				this.Item = item;
				this.Container = container;
				this.MissingParts = missingParts;
			}

			// Token: 0x06013E95 RID: 81557 RVA: 0x006DE6A4 File Offset: 0x006DC8A4
			public override string ToString()
			{
				string[] array = new string[6];
				array[0] = "Cannot add ";
				int num = 1;
				Item item = this.Item;
				array[num] = ((item != null) ? item.ToString() : null);
				array[2] = " to ";
				int num2 = 3;
				IContainer container = this.Container;
				array[num2] = ((container != null) ? container.ToString() : null);
				array[4] = " because it is missing vital parts:\n";
				array[5] = string.Join("\n", this.MissingParts.Select(new Func<Slot, string>(Slot.GClass1577.Class2320.class2320_0.method_0)).ToArray<string>());
				return string.Concat(array);
			}

			// Token: 0x06013E96 RID: 81558 RVA: 0x006DE73C File Offset: 0x006DC93C
			public override string GetLocalizedDescription()
			{
				return string.Format("Inventory Errors/No vital parts".Localized(null), string.Join(", ", this.MissingParts.Select(new Func<Slot, string>(Slot.GClass1577.Class2320.class2320_0.method_1)).ToArray<string>()));
			}

			// Token: 0x040109CE RID: 68046
			public readonly Item Item;

			// Token: 0x040109CF RID: 68047
			public readonly IContainer Container;

			// Token: 0x040109D0 RID: 68048
			public IEnumerable<Slot> MissingParts;

			// Token: 0x02003AA9 RID: 15017
			[CompilerGenerated]
			[Serializable]
			public class Class2320
			{
				// Token: 0x06016177 RID: 90487 RVA: 0x002698D6 File Offset: 0x00267AD6
				public string method_0(Slot x)
				{
					return x.ID;
				}

				// Token: 0x06016178 RID: 90488 RVA: 0x002698DE File Offset: 0x00267ADE
				public string method_1(Slot x)
				{
					return x.ID.ToUpperInvariant().Localized(null);
				}

				// Token: 0x04012BCA RID: 76746
				public static readonly Slot.GClass1577.Class2320 class2320_0 = new Slot.GClass1577.Class2320();

				// Token: 0x04012BCB RID: 76747
				public static Func<Slot, string> func_0;

				// Token: 0x04012BCC RID: 76748
				public static Func<Slot, string> func_1;
			}
		}

		// Token: 0x02003110 RID: 12560
		public class GClass1578 : InventoryError
		{
			// Token: 0x06013E97 RID: 81559 RVA: 0x00250569 File Offset: 0x0024E769
			public GClass1578(Item item, Slot slot)
			{
				this.Item = item;
				this.Slot = slot;
			}

			// Token: 0x06013E98 RID: 81560 RVA: 0x006DE794 File Offset: 0x006DC994
			public override string ToString()
			{
				string[] array = new string[6];
				array[0] = "Cannot put ";
				int num = 1;
				Item item = this.Item;
				array[num] = ((item != null) ? item.ToString() : null);
				array[2] = " to ";
				int num2 = 3;
				Slot slot = this.Slot;
				array[num2] = ((slot != null) ? slot.ToString() : null);
				array[4] = " because it contains ";
				int num3 = 5;
				Item containedItem = this.Slot.ContainedItem;
				array[num3] = ((containedItem != null) ? containedItem.ToString() : null);
				return string.Concat(array);
			}

			// Token: 0x06013E99 RID: 81561 RVA: 0x0025057F File Offset: 0x0024E77F
			public override string GetLocalizedDescription()
			{
				return string.Format("Inventory Errors/Slot not empty".Localized(null), this.Slot.ID.Localized(null));
			}

			// Token: 0x040109D1 RID: 68049
			public readonly Item Item;

			// Token: 0x040109D2 RID: 68050
			public readonly Slot Slot;
		}

		// Token: 0x02003111 RID: 12561
		public class GClass1579 : InventoryError
		{
			// Token: 0x06013E9A RID: 81562 RVA: 0x002505A2 File Offset: 0x0024E7A2
			public GClass1579(Item item, Slot slot)
			{
				this.Item = item;
				this.Slot = slot;
			}

			// Token: 0x06013E9B RID: 81563 RVA: 0x006DE808 File Offset: 0x006DCA08
			public override string ToString()
			{
				string text = string.Join("\n", this.Slot.Filters.SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(Slot.GClass1579.Class2321.class2321_0.method_0)).Select(new Func<MongoID, string>(Slot.GClass1579.Class2321.class2321_0.method_1)).ToArray<string>());
				string text2 = string.Join("\n", this.Slot.Filters.Where(new Func<ItemFilter, bool>(Slot.GClass1579.Class2321.class2321_0.method_2)).SelectMany(new Func<ItemFilter, IEnumerable<MongoID>>(Slot.GClass1579.Class2321.class2321_0.method_3)).Select(new Func<MongoID, string>(Slot.GClass1579.Class2321.class2321_0.method_4)).ToArray<string>());
				return string.Format("No filter for {0} in {1}.\nAcceptable filters:\n{2}\nExclude filters:\n {3}", new object[]
				{
					this.Item,
					this.Slot,
					text,
					text2
				});
			}

			// Token: 0x06013E9C RID: 81564 RVA: 0x002505B8 File Offset: 0x0024E7B8
			public override string GetLocalizedDescription()
			{
				return "Inventory Errors/Item is incompatible".Localized(null);
			}

			// Token: 0x040109D3 RID: 68051
			public readonly Item Item;

			// Token: 0x040109D4 RID: 68052
			public readonly Slot Slot;

			// Token: 0x02003AAA RID: 15018
			[CompilerGenerated]
			[Serializable]
			public class Class2321
			{
				// Token: 0x0601617B RID: 90491 RVA: 0x00269905 File Offset: 0x00267B05
				public IEnumerable<MongoID> method_0(ItemFilter x)
				{
					return x.Filter;
				}

				// Token: 0x0601617C RID: 90492 RVA: 0x0026990D File Offset: 0x00267B0D
				public string method_1(MongoID x)
				{
					return (x + " Name").Localized(null);
				}

				// Token: 0x0601617D RID: 90493 RVA: 0x00269925 File Offset: 0x00267B25
				public bool method_2(ItemFilter x)
				{
					return x.ExcludedFilter != null;
				}

				// Token: 0x0601617E RID: 90494 RVA: 0x00269930 File Offset: 0x00267B30
				public IEnumerable<MongoID> method_3(ItemFilter x)
				{
					return x.ExcludedFilter;
				}

				// Token: 0x0601617F RID: 90495 RVA: 0x00269938 File Offset: 0x00267B38
				public string method_4(MongoID x)
				{
					return (x + " Name").Localized(null);
				}

				// Token: 0x04012BCD RID: 76749
				public static readonly Slot.GClass1579.Class2321 class2321_0 = new Slot.GClass1579.Class2321();

				// Token: 0x04012BCE RID: 76750
				public static Func<ItemFilter, IEnumerable<MongoID>> func_0;

				// Token: 0x04012BCF RID: 76751
				public static Func<MongoID, string> func_1;

				// Token: 0x04012BD0 RID: 76752
				public static Func<ItemFilter, bool> func_2;

				// Token: 0x04012BD1 RID: 76753
				public static Func<ItemFilter, IEnumerable<MongoID>> func_3;

				// Token: 0x04012BD2 RID: 76754
				public static Func<MongoID, string> func_4;
			}
		}

		// Token: 0x02003112 RID: 12562
		public class GClass1580 : InventoryError
		{
			// Token: 0x06013E9D RID: 81565 RVA: 0x002505C5 File Offset: 0x0024E7C5
			public GClass1580(Item item, Item rootItem, Item conflictingItem)
			{
				this.Item = item;
				this.RootItem = rootItem;
				this.ConflictingItem = conflictingItem;
			}

			// Token: 0x06013E9E RID: 81566 RVA: 0x006DE92C File Offset: 0x006DCB2C
			public override string ToString()
			{
				string[] array = new string[6];
				int num = 0;
				Item rootItem = this.RootItem;
				array[num] = ((rootItem != null) ? rootItem.ToString() : null);
				array[1] = " cannot contain both ";
				int num2 = 2;
				Item item = this.Item;
				array[num2] = ((item != null) ? item.ToString() : null);
				array[3] = " and ";
				int num3 = 4;
				Item conflictingItem = this.ConflictingItem;
				array[num3] = ((conflictingItem != null) ? conflictingItem.ToString() : null);
				array[5] = " at the same time";
				return string.Concat(array);
			}

			// Token: 0x06013E9F RID: 81567 RVA: 0x002505E2 File Offset: 0x0024E7E2
			public override string GetLocalizedDescription()
			{
				return string.Format("Inventory Errors/Conflicting Items".Localized(null), this.ConflictingItem.ShortName.Localized(null), this.Item.ShortName.Localized(null));
			}

			// Token: 0x040109D5 RID: 68053
			public readonly Item Item;

			// Token: 0x040109D6 RID: 68054
			public readonly Item RootItem;

			// Token: 0x040109D7 RID: 68055
			public readonly Item ConflictingItem;
		}

		// Token: 0x02003113 RID: 12563
		public class GClass1581 : InventoryError
		{
			// Token: 0x06013EA0 RID: 81568 RVA: 0x00250616 File Offset: 0x0024E816
			public GClass1581(Item item, Item rootItem)
			{
				this.Item = item;
				this.RootItem = rootItem;
			}

			// Token: 0x06013EA1 RID: 81569 RVA: 0x0025062C File Offset: 0x0024E82C
			public override string ToString()
			{
				Item rootItem = this.RootItem;
				string str = (rootItem != null) ? rootItem.ToString() : null;
				string str2 = " is folded, can't attach ";
				Item item = this.Item;
				return str + str2 + ((item != null) ? item.ToString() : null);
			}

			// Token: 0x06013EA2 RID: 81570 RVA: 0x0025065C File Offset: 0x0024E85C
			public override string GetLocalizedDescription()
			{
				return "Inventory Errors/Cant Attach Folded".Localized(null);
			}

			// Token: 0x040109D8 RID: 68056
			public readonly Item Item;

			// Token: 0x040109D9 RID: 68057
			public readonly Item RootItem;
		}

		// Token: 0x02003114 RID: 12564
		public class Class1025 : InventoryError
		{
			// Token: 0x06013EA3 RID: 81571 RVA: 0x00250669 File Offset: 0x0024E869
			public Class1025(Item item, Slot slot)
			{
				this.Item_0 = item;
				Item item_ = this.Item_0;
				this.String_0 = ((item_ != null) ? item_.Id : null);
				this.Slot_0 = slot;
			}

			// Token: 0x06013EA4 RID: 81572 RVA: 0x00250697 File Offset: 0x0024E897
			public override string ToString()
			{
				string format = "Cannot remove {0} from {1} because it's not there. Actually it's at {2}";
				Item item_ = this.Item_0;
				string arg;
				if (item_ != null)
				{
					if ((arg = item_.ToString()) != null)
					{
						goto IL_21;
					}
				}
				arg = this.String_0;
				IL_21:
				object slot_ = this.Slot_0;
				Item item_2 = this.Item_0;
				return string.Format(format, arg, slot_, (item_2 != null) ? item_2.Parent : null);
			}

			// Token: 0x040109DA RID: 68058
			[NonSerialized]
			public string String_0;

			// Token: 0x040109DB RID: 68059
			[NonSerialized]
			public Item Item_0;

			// Token: 0x040109DC RID: 68060
			[NonSerialized]
			public Slot Slot_0;
		}

		// Token: 0x02003115 RID: 12565
		[CompilerGenerated]
		[Serializable]
		public class Class2322
		{
			// Token: 0x06013EA7 RID: 81575 RVA: 0x006DE99C File Offset: 0x006DCB9C
			public IEnumerable<Slot.Struct892> method_0(Item x)
			{
				Slot.Class2323 @class = new Slot.Class2323();
				@class.x = x;
				return @class.x.ConflictingItems.Select(new Func<string, Slot.Struct892>(@class.method_0));
			}

			// Token: 0x06013EA8 RID: 81576 RVA: 0x006DE9D4 File Offset: 0x006DCBD4
			public IEnumerable<Slot.Struct892> method_1(Item x)
			{
				Slot.Class2324 @class = new Slot.Class2324();
				@class.x = x;
				return @class.x.ConflictingItems.Select(new Func<string, Slot.Struct892>(@class.method_0));
			}

			// Token: 0x040109DD RID: 68061
			public static readonly Slot.Class2322 class2322_0 = new Slot.Class2322();

			// Token: 0x040109DE RID: 68062
			public static Func<Item, IEnumerable<Slot.Struct892>> func_0;

			// Token: 0x040109DF RID: 68063
			public static Func<Item, IEnumerable<Slot.Struct892>> func_1;
		}

		// Token: 0x02003116 RID: 12566
		[CompilerGenerated]
		public class Class2323
		{
			// Token: 0x06013EAA RID: 81578 RVA: 0x002506F3 File Offset: 0x0024E8F3
			public Slot.Struct892 method_0(string y)
			{
				return new Slot.Struct892(this.x, y);
			}

			// Token: 0x040109E0 RID: 68064
			public Item x;
		}

		// Token: 0x02003117 RID: 12567
		[CompilerGenerated]
		public class Class2324
		{
			// Token: 0x06013EAC RID: 81580 RVA: 0x00250709 File Offset: 0x0024E909
			public Slot.Struct892 method_0(string y)
			{
				return new Slot.Struct892(this.x, y);
			}

			// Token: 0x040109E1 RID: 68065
			public Item x;
		}

		// Token: 0x02003118 RID: 12568
		[CompilerGenerated]
		public class Class2325
		{
			// Token: 0x06013EAE RID: 81582 RVA: 0x0025071F File Offset: 0x0024E91F
			public bool method_0(Slot.Struct892 x)
			{
				return x.ConflictingTemplateId == this.existingItem.TemplateId;
			}

			// Token: 0x040109E2 RID: 68066
			public Item existingItem;
		}

		// Token: 0x02003119 RID: 12569
		[CompilerGenerated]
		public class Class2326
		{
			// Token: 0x06013EB0 RID: 81584 RVA: 0x00250744 File Offset: 0x0024E944
			public bool method_0(Slot.Struct892 x)
			{
				return x.ConflictingTemplateId == this.newItem.TemplateId;
			}

			// Token: 0x040109E3 RID: 68067
			public Item newItem;
		}
	}
}
