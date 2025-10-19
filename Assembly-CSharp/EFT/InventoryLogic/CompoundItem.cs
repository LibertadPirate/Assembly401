using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using JetBrains.Annotations;

namespace EFT.InventoryLogic
{
	// Token: 0x0200197F RID: 6527
	public class CompoundItem : GClass3248, GInterface408
	{
		// Token: 0x170020FD RID: 8445
		// (get) Token: 0x0600C94C RID: 51532 RVA: 0x001FCDA7 File Offset: 0x001FAFA7
		[NotNull]
		public virtual IEnumerable<Slot> AllSlots
		{
			get
			{
				return this.Slots.Flatten(new Func<Slot, IEnumerable<Slot>>(CompoundItem.Class2341.class2341_0.method_0));
			}
		}

		// Token: 0x170020FE RID: 8446
		// (get) Token: 0x0600C94D RID: 51533 RVA: 0x001FCDD3 File Offset: 0x001FAFD3
		[NotNull]
		public virtual IEnumerable<Slot> AllSlotsWithoutArrayInside
		{
			get
			{
				return this.Slots.FlattenWithoutArray(new Func<Slot, IEnumerable<Slot>>(CompoundItem.Class2341.class2341_0.method_2));
			}
		}

		// Token: 0x170020FF RID: 8447
		// (get) Token: 0x0600C94E RID: 51534 RVA: 0x001FCDFF File Offset: 0x001FAFFF
		public bool IsEmpty
		{
			get
			{
				return this.Grids.Sum(new Func<StashGridClass, int>(CompoundItem.Class2341.class2341_0.method_4)) <= 0;
			}
		}

		// Token: 0x17002100 RID: 8448
		// (get) Token: 0x0600C94F RID: 51535 RVA: 0x001FCE31 File Offset: 0x001FB031
		[NotNull]
		public override IEnumerable<IContainer> Containers
		{
			get
			{
				CompoundItem.Class2343 @class = new CompoundItem.Class2343(-2);
				@class.compoundItem_0 = this;
				return @class;
			}
		}

		// Token: 0x0600C950 RID: 51536 RVA: 0x001FCE41 File Offset: 0x001FB041
		public override bool TryFindItem(string itemId, out Item item)
		{
			return base.method_5(itemId, out item) || this.Slots.TryFindItem(itemId, out item) || this.Grids.TryFindItem(itemId, out item);
		}

		// Token: 0x0600C951 RID: 51537 RVA: 0x00554620 File Offset: 0x00552820
		public override bool TryFindItem(Func<Item, bool> predicate, out Item result)
		{
			result = null;
			if (predicate(this))
			{
				result = this;
				return true;
			}
			for (int i = 0; i < this.Slots.Length; i++)
			{
				if (this.Slots[i].TryFindItem(predicate, out result))
				{
					return true;
				}
			}
			for (int j = 0; j < this.Grids.Length; j++)
			{
				if (this.Grids[j].TryFindItem(predicate, out result))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17002101 RID: 8449
		// (get) Token: 0x0600C952 RID: 51538 RVA: 0x001FCE6B File Offset: 0x001FB06B
		public override bool CanSellOnRagfair
		{
			get
			{
				return base.CanSellOnRagfair && !this.method_6();
			}
		}

		// Token: 0x17002102 RID: 8450
		// (get) Token: 0x0600C953 RID: 51539 RVA: 0x001FCE80 File Offset: 0x001FB080
		public bool IsAllowedToSort
		{
			get
			{
				StashGridClass[] grids = this.Grids;
				return grids != null && grids.Length != 0 && base.CurrentAddress != null && this.TotalGridWidth > 2;
			}
		}

		// Token: 0x17002103 RID: 8451
		// (get) Token: 0x0600C954 RID: 51540 RVA: 0x0055468C File Offset: 0x0055288C
		public override bool MarkedAsSpawnedInSession
		{
			get
			{
				if (this.SpawnedInSession)
				{
					return this.AllSlots.Select(new Func<Slot, Item>(CompoundItem.Class2341.class2341_0.method_5)).All(new Func<Item, bool>(CompoundItem.Class2341.class2341_0.method_6));
				}
				return false;
			}
		}

		// Token: 0x17002104 RID: 8452
		// (get) Token: 0x0600C955 RID: 51541 RVA: 0x001FCEA8 File Offset: 0x001FB0A8
		public IEnumerable<Slot> VitalParts
		{
			get
			{
				return this.AllSlots.Where(new Func<Slot, bool>(CompoundItem.Class2341.class2341_0.method_7));
			}
		}

		// Token: 0x17002105 RID: 8453
		// (get) Token: 0x0600C956 RID: 51542 RVA: 0x001FCED4 File Offset: 0x001FB0D4
		public IEnumerable<Slot> MissingVitalParts
		{
			get
			{
				return this.VitalParts.Where(new Func<Slot, bool>(CompoundItem.Class2341.class2341_0.method_8));
			}
		}

		// Token: 0x17002106 RID: 8454
		// (get) Token: 0x0600C957 RID: 51543 RVA: 0x001FCF00 File Offset: 0x001FB100
		public int TotalGridWidth
		{
			get
			{
				return this.Grids.Sum(new Func<StashGridClass, int>(CompoundItem.Class2341.class2341_0.method_9));
			}
		}

		// Token: 0x0600C958 RID: 51544 RVA: 0x005546F4 File Offset: 0x005528F4
		public CompoundItem(string id, CompoundItemTemplateClass template) : base(id, template)
		{
			CompoundItem.Class2342 @class = new CompoundItem.Class2342();
			this.Slots = Array.ConvertAll<Slot, Slot>(template.Slots, new Converter<Slot, Slot>(this.method_7));
			this.Grids = Array.ConvertAll<StashGridClass, StashGridClass>(template.Grids, new Converter<StashGridClass, StashGridClass>(this.method_8));
			this.ForbidMissingVitalParts = template.ForbidMissingVitalParts;
			this.ForbidNonEmptyContainers = template.ForbidNonEmptyContainers;
			@class.gridsCapacity = this.Grids.Sum(new Func<StashGridClass, int>(CompoundItem.Class2341.class2341_0.method_10));
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.ContainerSize);
			itemAttributeClass.Name = "ContainerSize";
			itemAttributeClass.Base = new Func<float>(@class.method_0);
			itemAttributeClass.StringValue = new Func<string>(@class.method_1);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(CompoundItem.Class2341.class2341_0.method_11);
			base.SafelyAddAttributeToList(itemAttributeClass);
			if (!template.CanPutIntoDuringTheRaid)
			{
				this.Components.Add(new CantPutIntoDuringRaidComponent(this));
			}
			if (template.CantRemoveFromSlotsDuringRaid != null && template.CantRemoveFromSlotsDuringRaid.Length != 0)
			{
				this.Components.Add(new CantRemoveFromSlotsDuringRaidComponent(this, template));
			}
		}

		// Token: 0x0600C959 RID: 51545 RVA: 0x00554834 File Offset: 0x00552A34
		[CanBeNull]
		public override IContainer GetContainer([NotNull] string containerId)
		{
			for (int i = 0; i < this.Slots.Length; i++)
			{
				if (this.Slots[i].ID == containerId)
				{
					return this.Slots[i];
				}
			}
			for (int j = 0; j < this.Grids.Length; j++)
			{
				if (this.Grids[j].ID == containerId)
				{
					return this.Grids[j];
				}
			}
			return null;
		}

		// Token: 0x0600C95A RID: 51546 RVA: 0x001FCF2C File Offset: 0x001FB12C
		public override int GetHashSum()
		{
			return base.GetHashSum() * 23 + this.GetContainersHashSum();
		}

		// Token: 0x0600C95B RID: 51547 RVA: 0x005548A4 File Offset: 0x00552AA4
		public virtual int GetContainersHashSum()
		{
			int num = 6389;
			foreach (IContainer container in this.Containers)
			{
				num = num * 23 + container.GetHashSum();
			}
			return num;
		}

		// Token: 0x0600C95C RID: 51548 RVA: 0x00554900 File Offset: 0x00552B00
		public bool method_6()
		{
			CompoundItem.ContainedItems.Clear();
			this.GetAllItemsNonAlloc(CompoundItem.ContainedItems, false, false);
			for (int i = 0; i < CompoundItem.ContainedItems.Count; i++)
			{
				if (!CompoundItem.ContainedItems[i].Template.CanSellOnRagfair)
				{
					CompoundItem.ContainedItems.Clear();
					return true;
				}
			}
			CompoundItem.ContainedItems.Clear();
			return false;
		}

		// Token: 0x0600C95D RID: 51549 RVA: 0x00554968 File Offset: 0x00552B68
		public bool TryGetLastForbiddenItem(out Item item)
		{
			CompoundItem.ContainedItems.Clear();
			this.GetAllItemsNonAlloc(CompoundItem.ContainedItems, false, false);
			for (int i = CompoundItem.ContainedItems.Count - 1; i >= 0; i--)
			{
				if (CompoundItem.ContainedItems[i].Template.CanSellOnRagfair)
				{
					CompoundItem.ContainedItems.RemoveAt(i);
				}
			}
			if (CompoundItem.ContainedItems.Count == 0)
			{
				item = null;
				return false;
			}
			item = CompoundItem.ContainedItems.Last<Item>();
			CompoundItem.ContainedItems.Clear();
			return true;
		}

		// Token: 0x0600C95E RID: 51550 RVA: 0x005549F0 File Offset: 0x00552BF0
		public virtual GStruct153 Apply(TraderControllerClass itemController, Item item, int count, bool simulate)
		{
			if (!item.ParentRecursiveCheck(this))
			{
				return new GClass1557(item, this);
			}
			bool inRaid = GClass2340.InRaid;
			Error error = null;
			Error error2 = null;
			Mod mod = item as Mod;
			Slot[] array = (mod != null && inRaid) ? this.VitalParts.ToArray<Slot>() : null;
			Slot.GClass1577 gclass;
			if (inRaid && mod != null && !mod.RaidModdable)
			{
				error2 = new GClass1554(mod);
			}
			else if (!InteractionsHandlerClass.CheckMissingParts(mod, base.CurrentAddress, itemController, out gclass))
			{
				error2 = gclass;
			}
			bool flag = false;
			foreach (Slot slot in this.AllSlots)
			{
				if ((error2 == null || !flag) && slot.CanAccept(item))
				{
					if (error2 != null)
					{
						Slot.GClass1577 gclass2 = error2 as Slot.GClass1577;
						if (gclass2 != null)
						{
							error2 = new Slot.GClass1577(gclass2.Item, slot, gclass2.MissingParts);
						}
						flag = true;
					}
					else if (array != null && array.Contains(slot))
					{
						error = new GClass1555(mod);
					}
					else
					{
						ItemAddress to = slot.CreateItemAddress();
						GStruct154<GClass3411> value = InteractionsHandlerClass.Move(item, to, itemController, simulate);
						if (value.Succeeded)
						{
							return value;
						}
						GStruct154<GClass3424> value2 = InteractionsHandlerClass.SplitMax(item, int.MaxValue, to, itemController, itemController, simulate);
						if (value2.Succeeded)
						{
							return value2;
						}
						error = value.Error;
						if (!GClass842.DisabledForNow && GClass3396.CanSwap(item, slot))
						{
							return new GStruct153(null);
						}
					}
				}
			}
			if (!flag)
			{
				error2 = null;
			}
			GStruct154<GInterface424> value3 = InteractionsHandlerClass.QuickFindAppropriatePlace(item, itemController, this.ToEnumerable<CompoundItem>(), InteractionsHandlerClass.EMoveItemOrder.Apply, simulate);
			if (value3.Succeeded)
			{
				return value3;
			}
			if (!(value3.Error is GClass1550))
			{
				error = value3.Error;
			}
			Error error3;
			if ((error3 = error2) == null)
			{
				error3 = (error ?? new GClass1557(item, this));
			}
			return error3;
		}

		// Token: 0x0600C95F RID: 51551 RVA: 0x00554BD8 File Offset: 0x00552DD8
		public override XYCellSizeStruct CalculateCellSize()
		{
			return this.CalculateExtraSize(null, false, null, null).Apply(this.Width, this.Height);
		}

		// Token: 0x0600C960 RID: 51552 RVA: 0x00554C04 File Offset: 0x00552E04
		public XYCellSizeStruct GetSizeAfterAttachment(ItemAddress location, Item attachedItem)
		{
			return this.CalculateExtraSize(null, false, location.Container as Slot, attachedItem).Apply(this.Width, this.Height);
		}

		// Token: 0x0600C961 RID: 51553 RVA: 0x00554C3C File Offset: 0x00552E3C
		public XYCellSizeStruct GetSizeAfterDetachment(ItemAddress location, Item detachedItem)
		{
			return this.CalculateExtraSize(null, false, location.Container as Slot, null).Apply(this.Width, this.Height);
		}

		// Token: 0x0600C962 RID: 51554 RVA: 0x00554C74 File Offset: 0x00552E74
		public XYCellSizeStruct GetSizeAfterFolding(ItemAddress location, FoldableComponent foldedItem, bool folded)
		{
			return this.CalculateExtraSize(foldedItem, folded, null, null).Apply(this.Width, this.Height);
		}

		// Token: 0x0600C963 RID: 51555 RVA: 0x00554CA0 File Offset: 0x00552EA0
		public ExtraSize CalculateExtraSize(FoldableComponent overrideFoldable = null, bool overrideValue = false, Slot overrideSlot = null, Item overrideSlotContent = null)
		{
			ExtraSize extraSize = default(ExtraSize);
			Stack<Item> stack = new Stack<Item>();
			stack.Push(this);
			while (stack.Count > 0)
			{
				Item item = stack.Pop();
				FoldableComponent itemComponent = item.GetItemComponent<FoldableComponent>();
				int num;
				if (itemComponent != overrideFoldable)
				{
					if (itemComponent == null)
					{
						num = 0;
						goto IL_41;
					}
					if ((num = (itemComponent.Folded ? 1 : 0)) == 0)
					{
						goto IL_41;
					}
					goto IL_44;
				}
				else
				{
					num = (overrideValue ? 1 : 0);
					if (!overrideValue)
					{
						goto IL_41;
					}
					goto IL_44;
				}
				IL_4A:
				Slot slot2;
				Slot slot = slot2;
				ExtraSize op = (item == this) ? default(ExtraSize) : item.Template.ExtraSize;
				if (num != 0)
				{
					if (item == this)
					{
						op.ForcedRight -= itemComponent.SizeReduceRight;
					}
					else
					{
						op.Right -= itemComponent.SizeReduceRight;
					}
				}
				extraSize = ExtraSize.Merge(extraSize, op);
				GClass3248 gclass = item as GClass3248;
				if (gclass != null && gclass.MergesWithChildren)
				{
					foreach (IContainer container in gclass.Containers)
					{
						if (container.MergesWithChildren() && container != slot)
						{
							if (container == overrideSlot)
							{
								if (overrideSlotContent != null)
								{
									stack.Push(overrideSlotContent);
								}
							}
							else
							{
								foreach (Item item2 in container.Items)
								{
									if (item2 != null)
									{
										stack.Push(item2);
									}
								}
							}
						}
					}
					continue;
				}
				continue;
				IL_41:
				slot2 = null;
				goto IL_4A;
				IL_44:
				slot2 = itemComponent.FoldedSlot;
				goto IL_4A;
			}
			return extraSize;
		}

		// Token: 0x0600C965 RID: 51557 RVA: 0x001FCF4A File Offset: 0x001FB14A
		[CompilerGenerated]
		public Slot method_7(Slot x)
		{
			if (!(x is GClass3125))
			{
				return new Slot(x, this);
			}
			return new GClass3125(x, this);
		}

		// Token: 0x0600C966 RID: 51558 RVA: 0x001FCF63 File Offset: 0x001FB163
		[CompilerGenerated]
		public StashGridClass method_8(StashGridClass x)
		{
			return new StashGridClass(x, this);
		}

		// Token: 0x04009D9E RID: 40350
		public StashGridClass[] Grids;

		// Token: 0x04009D9F RID: 40351
		public Slot[] Slots;

		// Token: 0x04009DA0 RID: 40352
		public bool ForbidMissingVitalParts;

		// Token: 0x04009DA1 RID: 40353
		public bool ForbidNonEmptyContainers;

		// Token: 0x04009DA2 RID: 40354
		[NonSerialized]
		public static List<Item> ContainedItems = new List<Item>();

		// Token: 0x0200312C RID: 12588
		[CompilerGenerated]
		[Serializable]
		public class Class2341
		{
			// Token: 0x06013F13 RID: 81683 RVA: 0x00250A90 File Offset: 0x0024EC90
			public IEnumerable<Slot> method_0(Slot container)
			{
				return container.Items.OfType<GClass3248>().SelectMany(new Func<GClass3248, IEnumerable<Slot>>(CompoundItem.Class2341.class2341_0.method_1));
			}

			// Token: 0x06013F14 RID: 81684 RVA: 0x00250AC1 File Offset: 0x0024ECC1
			public IEnumerable<Slot> method_1(GClass3248 x)
			{
				return x.Containers.OfType<Slot>();
			}

			// Token: 0x06013F15 RID: 81685 RVA: 0x00250ACE File Offset: 0x0024ECCE
			public IEnumerable<Slot> method_2(Slot container)
			{
				return container.Items.OfType<GClass3248>().SelectMany(new Func<GClass3248, IEnumerable<Slot>>(CompoundItem.Class2341.class2341_0.method_3));
			}

			// Token: 0x06013F16 RID: 81686 RVA: 0x00250AFF File Offset: 0x0024ECFF
			public IEnumerable<Slot> method_3(GClass3248 x)
			{
				return x.Containers.OfType<Slot>();
			}

			// Token: 0x06013F17 RID: 81687 RVA: 0x00250B0C File Offset: 0x0024ED0C
			public int method_4(StashGridClass x)
			{
				return x.Items.Count<Item>();
			}

			// Token: 0x06013F18 RID: 81688 RVA: 0x00250B19 File Offset: 0x0024ED19
			public Item method_5(Slot x)
			{
				return x.ContainedItem;
			}

			// Token: 0x06013F19 RID: 81689 RVA: 0x00250B21 File Offset: 0x0024ED21
			public bool method_6(Item x)
			{
				return x == null || x.MarkedAsSpawnedInSession || !x.ImportantForCheckSpawnedInSession;
			}

			// Token: 0x06013F1A RID: 81690 RVA: 0x00250B39 File Offset: 0x0024ED39
			public bool method_7(Slot x)
			{
				return x.Required;
			}

			// Token: 0x06013F1B RID: 81691 RVA: 0x00250B41 File Offset: 0x0024ED41
			public bool method_8(Slot x)
			{
				return x.ContainedItem == null;
			}

			// Token: 0x06013F1C RID: 81692 RVA: 0x00250B4C File Offset: 0x0024ED4C
			public int method_9(StashGridClass grid)
			{
				return grid.GridWidth;
			}

			// Token: 0x06013F1D RID: 81693 RVA: 0x00250B54 File Offset: 0x0024ED54
			public int method_10(StashGridClass x)
			{
				return x.GridHeight * x.GridWidth;
			}

			// Token: 0x06013F1E RID: 81694 RVA: 0x00250B63 File Offset: 0x0024ED63
			public EItemAttributeDisplayType method_11()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010A2E RID: 68142
			public static readonly CompoundItem.Class2341 class2341_0 = new CompoundItem.Class2341();

			// Token: 0x04010A2F RID: 68143
			public static Func<GClass3248, IEnumerable<Slot>> func_0;

			// Token: 0x04010A30 RID: 68144
			public static Func<Slot, IEnumerable<Slot>> func_1;

			// Token: 0x04010A31 RID: 68145
			public static Func<GClass3248, IEnumerable<Slot>> func_2;

			// Token: 0x04010A32 RID: 68146
			public static Func<Slot, IEnumerable<Slot>> func_3;

			// Token: 0x04010A33 RID: 68147
			public static Func<StashGridClass, int> func_4;

			// Token: 0x04010A34 RID: 68148
			public static Func<Slot, Item> func_5;

			// Token: 0x04010A35 RID: 68149
			public static Func<Item, bool> func_6;

			// Token: 0x04010A36 RID: 68150
			public static Func<Slot, bool> func_7;

			// Token: 0x04010A37 RID: 68151
			public static Func<Slot, bool> func_8;

			// Token: 0x04010A38 RID: 68152
			public static Func<StashGridClass, int> func_9;

			// Token: 0x04010A39 RID: 68153
			public static Func<StashGridClass, int> func_10;

			// Token: 0x04010A3A RID: 68154
			public static Func<EItemAttributeDisplayType> func_11;
		}

		// Token: 0x0200312D RID: 12589
		[CompilerGenerated]
		public class Class2342
		{
			// Token: 0x06013F20 RID: 81696 RVA: 0x00250B6E File Offset: 0x0024ED6E
			public float method_0()
			{
				return (float)this.gridsCapacity;
			}

			// Token: 0x06013F21 RID: 81697 RVA: 0x00250B77 File Offset: 0x0024ED77
			public string method_1()
			{
				return this.gridsCapacity.ToString();
			}

			// Token: 0x04010A3B RID: 68155
			public int gridsCapacity;
		}
	}
}
