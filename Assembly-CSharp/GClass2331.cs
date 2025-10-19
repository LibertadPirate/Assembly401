using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using Newtonsoft.Json;
using UnityEngine;

// Token: 0x0200126D RID: 4717
public class GClass2331 : GInterface219
{
	// Token: 0x0600960F RID: 38415 RVA: 0x004BDA50 File Offset: 0x004BBC50
	public static void Bind(Profile profile, ISession backendSession, GClass3388 inventoryController, [CanBeNull] LocalQuestControllerClass questController)
	{
		GClass2331 profileUpdater = new GClass2331(profile, inventoryController, questController, backendSession.RagFair);
		backendSession.RegisterProfileUpdater(profile.Id, profileUpdater);
	}

	// Token: 0x06009610 RID: 38416 RVA: 0x001DBA1D File Offset: 0x001D9C1D
	public GClass2331(Profile profile, GClass3388 inventoryController, LocalQuestControllerClass questController, RagFairClass ragFair)
	{
		this.Profile_0 = profile;
		this.Gclass3388_0 = inventoryController;
		this.LocalQuestControllerClass = questController;
		this.RagFairClass = ragFair;
		this.ItemFactoryClass = Singleton<ItemFactoryClass>.Instance;
		this.HideoutClass = Singleton<HideoutClass>.Instance;
	}

	// Token: 0x06009611 RID: 38417 RVA: 0x004BDA7C File Offset: 0x004BBC7C
	public void UpdateProfile(ProfileChangesPocoClass changes)
	{
		this.method_5(changes.Experience);
		this.method_3(changes.TradersData);
		this.method_4(changes.Skills);
		this.method_8(changes.Stash, changes.HideoutAreaStashes);
		RagFairClass ragFairClass = this.RagFairClass;
		if (ragFairClass != null)
		{
			ragFairClass.UpdateMyOffers(changes.RagFairOffers);
		}
		this.method_2(changes.QuestsStatus);
		this.method_6(changes.Quests);
		this.method_7(changes.RepeatableQuests);
		HideoutClass hideoutClass = this.HideoutClass;
		if (hideoutClass != null)
		{
			hideoutClass.UpdateProduction(changes.Production);
		}
		HideoutClass hideoutClass2 = this.HideoutClass;
		if (hideoutClass2 != null)
		{
			hideoutClass2.UpdateImprovements(changes.Improvements);
		}
		this.method_1(changes.UnlockedRecipes);
		this.method_0(changes.TransferLimitsData);
		this.Gclass3388_0.ReportProfileUpdate();
	}

	// Token: 0x06009612 RID: 38418 RVA: 0x004BDB4C File Offset: 0x004BBD4C
	public void method_0(TransferLimitsData limitsData)
	{
		if (this.Profile_0 != null && limitsData != null)
		{
			this.Profile_0.TransferLimitData.nextResetTime = limitsData.nextResetTime;
			this.Profile_0.TransferLimitData.remainingLimit = limitsData.remainingLimit;
			this.Profile_0.TransferLimitData.totalLimit = limitsData.totalLimit;
			this.Profile_0.TransferLimitData.resetInterval = limitsData.resetInterval;
			return;
		}
	}

	// Token: 0x06009613 RID: 38419 RVA: 0x004BDBC0 File Offset: 0x004BBDC0
	public void method_1(Dictionary<string, bool> unlockedSchemes)
	{
		if (this.HideoutClass == null)
		{
			return;
		}
		if (unlockedSchemes.IsNullOrEmpty<KeyValuePair<string, bool>>())
		{
			return;
		}
		using (Dictionary<string, bool>.Enumerator enumerator = unlockedSchemes.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass2331.Class1605 @class = new GClass2331.Class1605();
				KeyValuePair<string, bool> keyValuePair = enumerator.Current;
				string schemeId;
				bool flag;
				keyValuePair.Deconstruct(out schemeId, out flag);
				@class.schemeId = schemeId;
				bool flag2 = flag;
				this.HideoutClass.ProductionSchemesCollection.ProductionSchemes.First(new Func<GClass2440, bool>(@class.method_0)).locked = !flag2;
			}
		}
	}

	// Token: 0x06009614 RID: 38420 RVA: 0x001DBA58 File Offset: 0x001D9C58
	public void method_2(QuestDataClass[] statuses)
	{
		if (statuses == null)
		{
			return;
		}
		LocalQuestControllerClass localQuestControllerClass = this.LocalQuestControllerClass;
		if (localQuestControllerClass == null)
		{
			return;
		}
		localQuestControllerClass.Quests.SetQuestStatusData(statuses);
	}

	// Token: 0x06009615 RID: 38421 RVA: 0x004BDC60 File Offset: 0x004BBE60
	public void method_3(Dictionary<string, TraderData> tradersData)
	{
		if (tradersData.IsNullOrEmpty<KeyValuePair<string, TraderData>>())
		{
			return;
		}
		foreach (KeyValuePair<string, TraderData> keyValuePair in tradersData)
		{
			string text;
			TraderData traderData;
			keyValuePair.Deconstruct(out text, out traderData);
			string traderId = text;
			TraderData traderData2 = traderData;
			Profile.TraderInfo traderInfo;
			if (this.Profile_0.TryGetTraderInfo(traderId, out traderInfo))
			{
				traderData2.Apply(traderInfo);
			}
		}
	}

	// Token: 0x06009616 RID: 38422 RVA: 0x001DBA74 File Offset: 0x001D9C74
	public void method_4(SkillsDescriptorClass newSkills)
	{
		if (newSkills != null)
		{
			SkillManager skills = this.Profile_0.Skills;
			if (skills == null)
			{
				return;
			}
			skills.ApplyChanges(new SkillManager(newSkills));
		}
	}

	// Token: 0x06009617 RID: 38423 RVA: 0x001DBA94 File Offset: 0x001D9C94
	public void method_5(int experience)
	{
		if (experience != 0)
		{
			this.Profile_0.Info.Experience = experience;
		}
	}

	// Token: 0x06009618 RID: 38424 RVA: 0x001DBAAA File Offset: 0x001D9CAA
	public void method_6(RawQuestClass[] quests)
	{
		if (quests.IsNullOrEmpty<RawQuestClass>())
		{
			return;
		}
		LocalQuestControllerClass localQuestControllerClass = this.LocalQuestControllerClass;
		if (localQuestControllerClass == null)
		{
			return;
		}
		localQuestControllerClass.Quests.AddTemplates(quests);
	}

	// Token: 0x06009619 RID: 38425 RVA: 0x001DBACB File Offset: 0x001D9CCB
	public void method_7(DailyQuestClass[] questRanges)
	{
		if (questRanges.IsNullOrEmpty<DailyQuestClass>())
		{
			return;
		}
		LocalQuestControllerClass localQuestControllerClass = this.LocalQuestControllerClass;
		if (localQuestControllerClass == null)
		{
			return;
		}
		localQuestControllerClass.Quests.UpdateDailyQuests(questRanges, true);
	}

	// Token: 0x0600961A RID: 38426 RVA: 0x004BDCDC File Offset: 0x004BBEDC
	public void method_8(GClass2337 stashChanges, Dictionary<EAreaType, HideoutAreaStashInfo> changesHideoutAreaStashes)
	{
		InteractionsHandlerClass.UpdateAreaStashes(changesHideoutAreaStashes, this.Gclass3388_0, this.ItemFactoryClass);
		if (stashChanges == null)
		{
			return;
		}
		List<Item> list = this.Profile_0.Inventory.GetPlayerItems(EPlayerItems.All).ToList<Item>();
		this.method_10(list, stashChanges.del);
		this.method_11(list, stashChanges.change);
		this.method_9(stashChanges.@new);
	}

	// Token: 0x0600961B RID: 38427 RVA: 0x004BDD40 File Offset: 0x004BBF40
	public void method_9(FlatItemsDataClass[] newItems)
	{
		Inventory inventory = this.Profile_0.Inventory;
		if (!newItems.IsNullOrEmpty<FlatItemsDataClass>() && inventory != null)
		{
			List<GClass3248> list = new List<GClass3248>();
			list.Add(inventory.Stash);
			list.Add(inventory.Equipment);
			list.Add(inventory.QuestRaidItems);
			list.Add(inventory.QuestStashItems);
			list.Add(inventory.SortingTable);
			list.AddRange(inventory.HideoutAreaStashes.Values);
			Dictionary<string, Dictionary<string, EFT.InventoryLogic.IContainer>> dictionary = list.ToDictionary(new Func<GClass3248, string>(GClass2331.Class1604.class1604_0.method_0), new Func<GClass3248, Dictionary<string, EFT.InventoryLogic.IContainer>>(GClass2331.Class1604.class1604_0.method_1));
			using (IEnumerator<Item> enumerator = this.ItemFactoryClass.FlatItemsToTree(newItems, true, null).Items.Values.Where(new Func<Item, bool>(GClass2331.Class1604.class1604_0.method_4)).GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					GClass2331.Class1606 @class = new GClass2331.Class1606();
					@class.topItem = enumerator.Current;
					FlatItemsDataClass flatItemsDataClass = newItems.First(new Func<FlatItemsDataClass, bool>(@class.method_0));
					if (flatItemsDataClass.parentId != null || !flatItemsDataClass.slotId.IsNullOrEmpty())
					{
						EFT.InventoryLogic.IContainer container = dictionary[flatItemsDataClass.parentId.Value][flatItemsDataClass.slotId];
						StashGridClass stashGridClass = container as StashGridClass;
						ItemAddress to;
						if (stashGridClass != null)
						{
							LocationInGrid location = GClass1911.CreateItemLocation<LocationInGrid>(flatItemsDataClass.location);
							to = stashGridClass.CreateItemAddress(location);
						}
						else
						{
							Slot slot = container as Slot;
							if (slot == null)
							{
								Debug.LogError("Invalid item address");
								continue;
							}
							to = slot.CreateItemAddress();
						}
						GStruct154<GClass3405> gstruct = InteractionsHandlerClass.AddWithoutRestrictions(@class.topItem, to, this.Gclass3388_0);
						if (gstruct.Succeeded)
						{
							gstruct.Value.RaiseEvents(this.Gclass3388_0, CommandStatus.Begin);
							gstruct.Value.RaiseEvents(this.Gclass3388_0, CommandStatus.Succeed);
						}
						else
						{
							string str = "Cannot apply backend changes: ";
							Error error = gstruct.Error;
							Debug.LogError(str + ((error != null) ? error.ToString() : null));
						}
					}
				}
			}
			return;
		}
	}

	// Token: 0x0600961C RID: 38428 RVA: 0x004BDF98 File Offset: 0x004BC198
	public void method_10(IEnumerable<Item> items, FlatItemsDataClass[] deletedItems)
	{
		GClass2331.Class1607 @class = new GClass2331.Class1607();
		if (deletedItems.IsNullOrEmpty<FlatItemsDataClass>())
		{
			return;
		}
		@class.deletedIds = deletedItems.Select(new Func<FlatItemsDataClass, MongoID>(GClass2331.Class1604.class1604_0.method_5));
		foreach (Item item in items.Where(new Func<Item, bool>(@class.method_0)))
		{
			if (item.PinLockState == EItemPinLockState.Locked)
			{
				GStruct154<GClass3534> gstruct = InteractionsHandlerClass.SetPinLockState(this.Gclass3388_0, item, EItemPinLockState.Free, false);
				if (gstruct.Failed)
				{
					Debug.LogError(string.Format("Cannot apply backend changes: {0}", gstruct.Error));
					continue;
				}
			}
			GStruct154<GClass3408> gstruct2 = InteractionsHandlerClass.DiscardWithoutRestrictions(item, this.Gclass3388_0);
			if (gstruct2.Succeeded)
			{
				gstruct2.Value.RaiseEvents(this.Gclass3388_0, CommandStatus.Begin);
				gstruct2.Value.RaiseEvents(this.Gclass3388_0, CommandStatus.Succeed);
			}
			else
			{
				Debug.LogError(string.Format("Cannot apply backend changes: {0}", gstruct2.Error));
			}
		}
	}

	// Token: 0x0600961D RID: 38429 RVA: 0x004BE0B8 File Offset: 0x004BC2B8
	public void method_11(IEnumerable<Item> stashItems, FlatItemsDataClass[] changedItems)
	{
		GClass2331.Class1608 @class = new GClass2331.Class1608();
		@class.stashItems = stashItems;
		if (changedItems.IsNullOrEmpty<FlatItemsDataClass>())
		{
			return;
		}
		foreach (ValueTuple<FlatItemsDataClass, Item> valueTuple in changedItems.Select(new Func<FlatItemsDataClass, ValueTuple<FlatItemsDataClass, Item>>(@class.method_0)))
		{
			FlatItemsDataClass item = valueTuple.Item1;
			Item item2 = valueTuple.Item2;
			if (item2 == null)
			{
				Debug.LogError("Changed item " + item._id + " not found");
			}
			else
			{
				item.upd.ParseJsonTo(typeof(Item), item2, Array.Empty<JsonConverter>());
				item2.RaiseRefreshEvent(false, true);
			}
		}
	}

	// Token: 0x04007BD4 RID: 31700
	[NonSerialized]
	public Profile Profile_0;

	// Token: 0x04007BD5 RID: 31701
	[NonSerialized]
	public GClass3388 Gclass3388_0;

	// Token: 0x04007BD6 RID: 31702
	[NonSerialized]
	public RagFairClass RagFairClass;

	// Token: 0x04007BD7 RID: 31703
	[NonSerialized]
	public ItemFactoryClass ItemFactoryClass;

	// Token: 0x04007BD8 RID: 31704
	[NonSerialized]
	public HideoutClass HideoutClass;

	// Token: 0x04007BD9 RID: 31705
	[CanBeNull]
	[NonSerialized]
	public LocalQuestControllerClass LocalQuestControllerClass;

	// Token: 0x02002BAF RID: 11183
	[CompilerGenerated]
	[Serializable]
	public class Class1604
	{
		// Token: 0x06012E40 RID: 77376 RVA: 0x0024550C File Offset: 0x0024370C
		public string method_0(GClass3248 x)
		{
			return x.Id;
		}

		// Token: 0x06012E41 RID: 77377 RVA: 0x006A603C File Offset: 0x006A423C
		public Dictionary<string, EFT.InventoryLogic.IContainer> method_1(GClass3248 x)
		{
			return x.Containers.ToDictionary(new Func<EFT.InventoryLogic.IContainer, string>(GClass2331.Class1604.class1604_0.method_2), new Func<EFT.InventoryLogic.IContainer, EFT.InventoryLogic.IContainer>(GClass2331.Class1604.class1604_0.method_3));
		}

		// Token: 0x06012E42 RID: 77378 RVA: 0x00245514 File Offset: 0x00243714
		public string method_2(EFT.InventoryLogic.IContainer container)
		{
			return container.ID;
		}

		// Token: 0x06012E43 RID: 77379 RVA: 0x0024551C File Offset: 0x0024371C
		public EFT.InventoryLogic.IContainer method_3(EFT.InventoryLogic.IContainer container)
		{
			return container;
		}

		// Token: 0x06012E44 RID: 77380 RVA: 0x0024551F File Offset: 0x0024371F
		public bool method_4(Item item)
		{
			return item.CurrentAddress == null;
		}

		// Token: 0x06012E45 RID: 77381 RVA: 0x0024552A File Offset: 0x0024372A
		public MongoID method_5(FlatItemsDataClass item)
		{
			return item._id;
		}

		// Token: 0x0400F712 RID: 63250
		public static readonly GClass2331.Class1604 class1604_0 = new GClass2331.Class1604();

		// Token: 0x0400F713 RID: 63251
		public static Func<GClass3248, string> func_0;

		// Token: 0x0400F714 RID: 63252
		public static Func<EFT.InventoryLogic.IContainer, string> func_1;

		// Token: 0x0400F715 RID: 63253
		public static Func<EFT.InventoryLogic.IContainer, EFT.InventoryLogic.IContainer> func_2;

		// Token: 0x0400F716 RID: 63254
		public static Func<GClass3248, Dictionary<string, EFT.InventoryLogic.IContainer>> func_3;

		// Token: 0x0400F717 RID: 63255
		public static Func<Item, bool> func_4;

		// Token: 0x0400F718 RID: 63256
		public static Func<FlatItemsDataClass, MongoID> func_5;
	}

	// Token: 0x02002BB0 RID: 11184
	[CompilerGenerated]
	public class Class1605
	{
		// Token: 0x06012E47 RID: 77383 RVA: 0x0024553A File Offset: 0x0024373A
		public bool method_0(GClass2440 scheme)
		{
			return scheme._id == this.schemeId;
		}

		// Token: 0x0400F719 RID: 63257
		public string schemeId;
	}

	// Token: 0x02002BB1 RID: 11185
	[CompilerGenerated]
	public class Class1606
	{
		// Token: 0x06012E49 RID: 77385 RVA: 0x00245555 File Offset: 0x00243755
		public bool method_0(FlatItemsDataClass item)
		{
			return item._id == this.topItem.Id;
		}

		// Token: 0x0400F71A RID: 63258
		public Item topItem;
	}

	// Token: 0x02002BB2 RID: 11186
	[CompilerGenerated]
	public class Class1607
	{
		// Token: 0x06012E4B RID: 77387 RVA: 0x0024557A File Offset: 0x0024377A
		public bool method_0(Item item)
		{
			return this.deletedIds.Contains(item.Id);
		}

		// Token: 0x0400F71B RID: 63259
		public IEnumerable<MongoID> deletedIds;
	}

	// Token: 0x02002BB3 RID: 11187
	[CompilerGenerated]
	public class Class1608
	{
		// Token: 0x06012E4D RID: 77389 RVA: 0x006A6094 File Offset: 0x006A4294
		[return: TupleElementNames(new string[]
		{
			"changedItem",
			null
		})]
		public ValueTuple<FlatItemsDataClass, Item> method_0(FlatItemsDataClass changedItem)
		{
			GClass2331.Class1609 @class = new GClass2331.Class1609();
			@class.changedItem = changedItem;
			return new ValueTuple<FlatItemsDataClass, Item>(@class.changedItem, this.stashItems.FirstOrDefault(new Func<Item, bool>(@class.method_0)));
		}

		// Token: 0x0400F71C RID: 63260
		public IEnumerable<Item> stashItems;
	}

	// Token: 0x02002BB4 RID: 11188
	[CompilerGenerated]
	public class Class1609
	{
		// Token: 0x06012E4F RID: 77391 RVA: 0x002455A2 File Offset: 0x002437A2
		public bool method_0(Item stashItem)
		{
			return stashItem.Id == this.changedItem._id;
		}

		// Token: 0x0400F71D RID: 63261
		public FlatItemsDataClass changedItem;
	}
}
