using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001AE5 RID: 6885
public class GClass3468 : GClass3467
{
	// Token: 0x0600D1DC RID: 53724 RVA: 0x0056B308 File Offset: 0x00569508
	public GClass3468(InventoryController controller, CompoundItem[] manipulationCollections, Item[] playerItems, Profile profile, bool ragfairAvailable) : base(manipulationCollections, controller)
	{
		this.Item_0 = playerItems;
		this.Profile_0 = profile;
		this.Bool_0 = ragfairAvailable;
		if (this.Item_0 == null)
		{
			return;
		}
		this.Dictionary_0 = new Dictionary<MongoID, EEditBuildItemAvailability>();
		foreach (Item item in this.Item_0)
		{
			this.method_0(item, true);
		}
	}

	// Token: 0x0600D1DD RID: 53725 RVA: 0x002026C4 File Offset: 0x002008C4
	public GClass3468 CreateOtherManipulation(Item[] playerItems, Profile profile, bool ragfairAvailable)
	{
		return new GClass3468(base.InventoryController_0, base.CompoundItem_0, playerItems, profile, ragfairAvailable);
	}

	// Token: 0x0600D1DE RID: 53726 RVA: 0x0056B36C File Offset: 0x0056956C
	public override IEnumerable<Item> GetItemCollections(Slot slot)
	{
		GClass3468.Class2489 @class = new GClass3468.Class2489();
		@class.gclass3468_0 = this;
		@class.slot = slot;
		return base.CompoundItem_0.GetAllItemsFromCollections().Distinct(new Func<Item, MongoID>(GClass3468.Class2485.class2485_0.method_0)).Where(new Func<Item, bool>(@class.slot.CanAccept)).Where(new Func<Item, bool>(@class.method_0)).Where(new Func<Item, bool>(@class.method_1));
	}

	// Token: 0x0600D1DF RID: 53727 RVA: 0x0056B3F4 File Offset: 0x005695F4
	public override bool Select(Item item, Slot slot, bool simulate, out Error error)
	{
		Item containedItem = slot.ContainedItem;
		MongoID? mongoID = (item != null) ? new MongoID?(item.TemplateId) : null;
		if (mongoID == ((containedItem != null) ? new MongoID?(containedItem.TemplateId) : null))
		{
			error = null;
			return true;
		}
		GStruct153 gstruct = default(GStruct153);
		if (containedItem != null)
		{
			gstruct = InteractionsHandlerClass.Remove(containedItem, base.InventoryController_0, item == null && simulate);
			error = gstruct.Error;
			if (gstruct.Failed)
			{
				return false;
			}
		}
		if (item == null)
		{
			error = null;
			return true;
		}
		GStruct154<GClass3405> gstruct2 = InteractionsHandlerClass.Add(item.CloneItem(base.InventoryController_0), slot.CreateItemAddress(), base.InventoryController_0, simulate);
		if (simulate)
		{
			IRaiseEvents value = gstruct.Value;
			if (value != null)
			{
				value.RollBack();
			}
		}
		error = gstruct2.Error;
		return gstruct2.Succeeded;
	}

	// Token: 0x0600D1E0 RID: 53728 RVA: 0x002026DA File Offset: 0x002008DA
	public override EEditBuildItemAvailability GetItemAvailability(Item item)
	{
		return this.method_0(item, false);
	}

	// Token: 0x0600D1E1 RID: 53729 RVA: 0x0056B500 File Offset: 0x00569700
	public EEditBuildItemAvailability method_0(Item item, bool isInventoryItem)
	{
		if (this.Dictionary_0 == null)
		{
			return EEditBuildItemAvailability.InInventory;
		}
		EEditBuildItemAvailability result;
		if (this.Dictionary_0.TryGetValue(item.TemplateId, out result))
		{
			return result;
		}
		foreach (KeyValuePair<MongoID, Profile.TraderInfo> keyValuePair in this.Profile_0.TradersInfo)
		{
			MongoID mongoID;
			Profile.TraderInfo traderInfo;
			keyValuePair.Deconstruct(out mongoID, out traderInfo);
			Profile.TraderInfo traderInfo2 = traderInfo;
			if (traderInfo2.Available && !traderInfo2.Settings.SellItems.IsNullOrEmpty<KeyValuePair<int, BackendConfigSettingsClass.TraderSettings.HandbookEntities>>())
			{
				int loyaltyLevel = traderInfo2.LoyaltyLevel;
				List<MongoID> list = new List<MongoID>();
				for (int i = loyaltyLevel; i > 0; i--)
				{
					list.AddRange(traderInfo2.Settings.SellItems[i].Items);
				}
				if (!list.IsNullOrEmpty<MongoID>() && list.Contains(item.Template._id))
				{
					this.Dictionary_0.TryAdd(item.TemplateId, EEditBuildItemAvailability.AvailableFromMerchants);
					return EEditBuildItemAvailability.AvailableFromMerchants;
				}
			}
		}
		if (isInventoryItem)
		{
			this.Dictionary_0.TryAdd(item.TemplateId, EEditBuildItemAvailability.InInventory);
			return EEditBuildItemAvailability.InInventory;
		}
		this.Dictionary_0.TryAdd(item.TemplateId, EEditBuildItemAvailability.NotAvailable);
		return EEditBuildItemAvailability.NotAvailable;
	}

	// Token: 0x0600D1E2 RID: 53730 RVA: 0x0056B640 File Offset: 0x00569840
	public IEnumerable<Item> GetMissingItems(IEnumerable<Item> itemsToCheck, IEnumerable<Mod> alreadyInstalledItems)
	{
		GClass3468.Class2486 @class = new GClass3468.Class2486();
		if (this.Item_0 == null)
		{
			return itemsToCheck;
		}
		List<Item> list = itemsToCheck.ToList<Item>();
		@class.availableItems = new List<string>();
		this.method_1(this.Item_0, list, ref @class.availableItems, new Func<Item, bool>(GClass3468.Class2485.class2485_0.method_1));
		foreach (Mod mod in alreadyInstalledItems)
		{
			@class.availableItems.Add(mod.TemplateId);
		}
		list.RemoveAll(new Predicate<Item>(@class.method_0));
		return list;
	}

	// Token: 0x0600D1E3 RID: 53731 RVA: 0x0056B700 File Offset: 0x00569900
	public void method_1(IEnumerable<Item> items, IEnumerable<Item> requiredItems, ref List<string> availableItems, Func<Item, bool> prerequisites)
	{
		using (IEnumerator<Item> enumerator = items.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass3468.Class2488 @class = new GClass3468.Class2488();
				@class.item = enumerator.Current;
				if (!(@class.item is Weapon) && (prerequisites == null || prerequisites(@class.item)) && !requiredItems.All(new Func<Item, bool>(@class.method_0)))
				{
					availableItems.Add(@class.item.TemplateId);
					CompoundItem compoundItem = @class.item as CompoundItem;
					if (compoundItem != null)
					{
						IEnumerable<Item> items2 = compoundItem.AllSlots.Select(new Func<Slot, Item>(GClass3468.Class2485.class2485_0.method_2)).Where(new Func<Item, bool>(GClass3468.Class2485.class2485_0.method_3));
						this.method_1(items2, requiredItems, ref availableItems, null);
					}
				}
			}
		}
	}

	// Token: 0x0400A2A5 RID: 41637
	[CanBeNull]
	[NonSerialized]
	public Item[] Item_0;

	// Token: 0x0400A2A6 RID: 41638
	[CanBeNull]
	[NonSerialized]
	public Dictionary<MongoID, EEditBuildItemAvailability> Dictionary_0;

	// Token: 0x0400A2A7 RID: 41639
	[CanBeNull]
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x0400A2A8 RID: 41640
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x020031E9 RID: 12777
	[CompilerGenerated]
	[Serializable]
	public class Class2485
	{
		// Token: 0x06014321 RID: 82721 RVA: 0x00253973 File Offset: 0x00251B73
		public MongoID method_0(Item x)
		{
			return x.TemplateId;
		}

		// Token: 0x06014322 RID: 82722 RVA: 0x0025397B File Offset: 0x00251B7B
		public bool method_1(Item item)
		{
			return item.CurrentAddress is GClass3393 && item.Parent.Container.ParentItem.IsContainer;
		}

		// Token: 0x06014323 RID: 82723 RVA: 0x002539A1 File Offset: 0x00251BA1
		public Item method_2(Slot x)
		{
			return x.ContainedItem;
		}

		// Token: 0x06014324 RID: 82724 RVA: 0x002539A9 File Offset: 0x00251BA9
		public bool method_3(Item x)
		{
			return x != null;
		}

		// Token: 0x04010D1C RID: 68892
		public static readonly GClass3468.Class2485 class2485_0 = new GClass3468.Class2485();

		// Token: 0x04010D1D RID: 68893
		public static Func<Item, MongoID> func_0;

		// Token: 0x04010D1E RID: 68894
		public static Func<Item, bool> func_1;

		// Token: 0x04010D1F RID: 68895
		public static Func<Slot, Item> func_2;

		// Token: 0x04010D20 RID: 68896
		public static Func<Item, bool> func_3;
	}

	// Token: 0x020031EA RID: 12778
	[CompilerGenerated]
	public class Class2486
	{
		// Token: 0x06014326 RID: 82726 RVA: 0x006E4CC0 File Offset: 0x006E2EC0
		public bool method_0(Item x)
		{
			GClass3468.Class2487 @class = new GClass3468.Class2487();
			@class.x = x;
			return this.availableItems.Any(new Func<string, bool>(@class.method_0));
		}

		// Token: 0x04010D21 RID: 68897
		public List<string> availableItems;
	}

	// Token: 0x020031EB RID: 12779
	[CompilerGenerated]
	public class Class2487
	{
		// Token: 0x06014328 RID: 82728 RVA: 0x002539BF File Offset: 0x00251BBF
		public bool method_0(string templateId)
		{
			return this.x.TemplateId == templateId;
		}

		// Token: 0x04010D22 RID: 68898
		public Item x;
	}

	// Token: 0x020031EC RID: 12780
	[CompilerGenerated]
	public class Class2488
	{
		// Token: 0x0601432A RID: 82730 RVA: 0x002539DF File Offset: 0x00251BDF
		public bool method_0(Item x)
		{
			return x.TemplateId != this.item.TemplateId;
		}

		// Token: 0x04010D23 RID: 68899
		public Item item;
	}

	// Token: 0x020031ED RID: 12781
	[CompilerGenerated]
	public class Class2489
	{
		// Token: 0x0601432C RID: 82732 RVA: 0x002539FF File Offset: 0x00251BFF
		public bool method_0(Item searchResult)
		{
			return this.gclass3468_0.InventoryController_0.Examined(searchResult);
		}

		// Token: 0x0601432D RID: 82733 RVA: 0x006E4CF4 File Offset: 0x006E2EF4
		public bool method_1(Item item)
		{
			Item containedItem = this.slot.ContainedItem;
			MongoID? mongoID = (containedItem != null) ? new MongoID?(containedItem.TemplateId) : null;
			MongoID templateId = item.TemplateId;
			return mongoID == null || (mongoID != null && mongoID.GetValueOrDefault() != templateId);
		}

		// Token: 0x04010D24 RID: 68900
		public GClass3468 gclass3468_0;

		// Token: 0x04010D25 RID: 68901
		public Slot slot;
	}
}
