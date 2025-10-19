using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Quests;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02002181 RID: 8577
public class QuestRewardDataClass
{
	// Token: 0x06010ACD RID: 68301 RVA: 0x00638498 File Offset: 0x00636698
	[CanBeNull]
	public Item GetItem()
	{
		if (this.type != ERewardType.Item && this.type != ERewardType.AssortmentUnlock && this.type != ERewardType.ProductionScheme)
		{
			Debug.LogError("Wrong quest reward type: " + this.type.ToString());
			return null;
		}
		if (this.type != ERewardType.TraderStanding)
		{
			if (this.type != ERewardType.Achievement)
			{
				Item item = null;
				if (this.items != null)
				{
					StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(new MongoID?(this.MongoID_0));
					GClass3116 gclass = new GClass3116("hideout", 99, 99, false, false, Array.Empty<ItemFilter>(), stashItemClass, false);
					stashItemClass.Grids[0] = gclass;
					foreach (FlatItemsDataClass flatItemsDataClass in this.items)
					{
						if (flatItemsDataClass.parentId == null)
						{
							flatItemsDataClass.parentId = new MongoID?(this.MongoID_0);
							flatItemsDataClass.slotId = gclass.ID;
						}
					}
					Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(this.items, false, new Dictionary<string, Item>
					{
						{
							stashItemClass.Id,
							stashItemClass
						}
					}).Items.TryGetValue(this.target, out item);
				}
				if (item != null)
				{
					item.StackObjectsCount = (int)this.value;
				}
				else
				{
					string str = "Warning: quest item reward is null. Id: ";
					string str2 = this.target;
					string str3 = ", items: ";
					IEnumerable<FlatItemsDataClass> enumerable = this.items.LogList(LogType.Log);
					Debug.LogError(str + str2 + str3 + ((enumerable != null) ? enumerable.ToString() : null));
				}
				return item;
			}
		}
		return null;
	}

	// Token: 0x06010ACE RID: 68302 RVA: 0x0022D62E File Offset: 0x0022B82E
	public void TryAddStandingToAccumulator(ref Dictionary<string, float> standingsAccumulator)
	{
		if (this.type != ERewardType.TraderStanding)
		{
			return;
		}
		standingsAccumulator.Add(this.target, this.value);
	}

	// Token: 0x06010ACF RID: 68303 RVA: 0x0022D64D File Offset: 0x0022B84D
	public void TryAddXPToAccumulator(ref float xpAccumulator)
	{
		if (this.type != ERewardType.Experience)
		{
			return;
		}
		xpAccumulator += this.value;
	}

	// Token: 0x06010AD0 RID: 68304 RVA: 0x0063860C File Offset: 0x0063680C
	public static void ApplyStandingsFromAccumulator(Dictionary<string, float> standingsAccumulator, Profile profile)
	{
		foreach (KeyValuePair<string, float> keyValuePair in standingsAccumulator)
		{
			string text;
			float num;
			keyValuePair.Deconstruct(out text, out num);
			string text2 = text;
			float num2 = num;
			Profile.TraderInfo traderInfo;
			if (profile.TryGetTraderInfo(text2, out traderInfo))
			{
				traderInfo.SetStanding(traderInfo.Standing + (double)num2);
			}
		}
	}

	// Token: 0x06010AD1 RID: 68305 RVA: 0x00638684 File Offset: 0x00636884
	public GStruct153 TryAppendClaimResults(TraderControllerClass itemController, List<GClass3411> results, out int clonedCount)
	{
		QuestRewardDataClass.Class3609 @class = new QuestRewardDataClass.Class3609();
		@class.QuestRewardDataClass = this;
		clonedCount = 0;
		if (this.items != null && this.items.Length != 0)
		{
			if (this.type == ERewardType.Item)
			{
				StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(new MongoID?(this.MongoID_0));
				@class.grid = new StashGridClass("fake stash quest reward", 15, 15, false, Array.Empty<ItemFilter>(), stashItemClass);
				stashItemClass.Grids[0] = @class.grid;
				new TraderControllerClass(stashItemClass, itemController.ID, "fake stash quest reward", false, EOwnerType.Profile);
				@class.idCache = new Dictionary<MongoID, MongoID>();
				foreach (FlatItemsDataClass flatItemsDataClass in this.items)
				{
					@class.idCache[flatItemsDataClass._id] = ((IIdGenerator)itemController).NextId;
				}
				FlatItemsDataClass[] flatItems = this.items.Select(new Func<FlatItemsDataClass, FlatItemsDataClass>(@class.method_0)).ToArray<FlatItemsDataClass>();
				Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(flatItems, false, new Dictionary<string, Item>
				{
					{
						stashItemClass.Id,
						stashItemClass
					}
				});
				foreach (Item item in @class.grid.Items.ToArray<Item>())
				{
					if (this.findInRaid)
					{
						item.SpawnedInSession = true;
					}
					GStruct154<GInterface424> gstruct = InteractionsHandlerClass.QuickFindAppropriatePlace(item, itemController, (itemController.RootItem as CompoundItem).ToEnumerable<CompoundItem>(), InteractionsHandlerClass.EMoveItemOrder.IgnoreItemParent, false);
					if (gstruct.Failed)
					{
						FlatItemsDataClass[] array = this.items;
						for (int j = 0; j < array.Length; j++)
						{
							((IIdGenerator)itemController).RollBack();
						}
						return gstruct;
					}
					results.Add((GClass3411)gstruct.Value);
				}
				clonedCount = this.items.Length;
				return default(GStruct153);
			}
		}
		return default(GStruct153);
	}

	// Token: 0x0400CC9E RID: 52382
	public ERewardType type;

	// Token: 0x0400CC9F RID: 52383
	public string target;

	// Token: 0x0400CCA0 RID: 52384
	public string traderId;

	// Token: 0x0400CCA1 RID: 52385
	public int loyaltyLevel;

	// Token: 0x0400CCA2 RID: 52386
	public float value;

	// Token: 0x0400CCA3 RID: 52387
	public bool findInRaid;

	// Token: 0x0400CCA4 RID: 52388
	public FlatItemsDataClass[] items;

	// Token: 0x0400CCA5 RID: 52389
	public bool unknown;

	// Token: 0x0400CCA6 RID: 52390
	[NonSerialized]
	public MongoID MongoID_0 = MongoID.Generate(true);

	// Token: 0x020038CF RID: 14543
	[CompilerGenerated]
	public class Class3609
	{
		// Token: 0x06015950 RID: 88400 RVA: 0x0071BD70 File Offset: 0x00719F70
		public FlatItemsDataClass method_0(FlatItemsDataClass flatItem)
		{
			MongoID mongoID;
			if (flatItem.parentId != null)
			{
				MongoID? parentId = flatItem.parentId;
				MongoID mongoID_ = this.QuestRewardDataClass.MongoID_0;
				if (parentId == null || (parentId != null && parentId.GetValueOrDefault() != mongoID_))
				{
					mongoID = this.idCache[flatItem.parentId.Value];
					goto IL_6A;
				}
			}
			mongoID = this.QuestRewardDataClass.MongoID_0;
			IL_6A:
			MongoID parent = mongoID;
			string slot = string.IsNullOrEmpty(flatItem.slotId) ? this.grid.ID : flatItem.slotId;
			return flatItem.Clone(this.idCache[flatItem._id], parent, slot);
		}

		// Token: 0x04012558 RID: 75096
		public QuestRewardDataClass QuestRewardDataClass;

		// Token: 0x04012559 RID: 75097
		public Dictionary<MongoID, MongoID> idCache;

		// Token: 0x0401255A RID: 75098
		public StashGridClass grid;
	}
}
