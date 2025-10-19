using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.Trading;
using EFT.UI.Ragfair;
using UnityEngine;

// Token: 0x02001DFD RID: 7677
public abstract class GClass3750
{
	// Token: 0x0600EB5C RID: 60252 RVA: 0x005BDD98 File Offset: 0x005BBF98
	public static Dictionary<GInterface234, GClass2364> RecalculateReferences(IEnumerable<Item> inventoryItems, Dictionary<GInterface234, int> countableToPurchase, IComparer<Item> comparer = null)
	{
		StashItemClass stashItemClass = Singleton<ItemFactoryClass>.Instance.CreateFakeStash(null);
		new TraderControllerClass(stashItemClass, stashItemClass.Id, "temp stash", false, EOwnerType.Profile);
		Dictionary<GInterface234, GClass2364> dictionary = new Dictionary<GInterface234, GClass2364>();
		List<Item> list = inventoryItems.Where(new Func<Item, bool>(GClass3750.Class2853.class2853_0.method_0)).ToList<Item>();
		if (comparer != null)
		{
			list.Sort(comparer);
		}
		Dictionary<Item, int> dictionary2 = new Dictionary<Item, int>();
		foreach (KeyValuePair<GInterface234, int> keyValuePair in countableToPurchase)
		{
			GInterface234 ginterface;
			int i;
			keyValuePair.Deconstruct(out ginterface, out i);
			GInterface234 ginterface2 = ginterface;
			int num = i;
			Dictionary<Item, int> dictionary3 = new Dictionary<Item, int>();
			List<GClass2358> list2 = new List<GClass2358>();
			IExchangeRequirement[] requirements = ginterface2.Requirements;
			for (i = 0; i < requirements.Length; i++)
			{
				GClass3750.Class2854 @class = new GClass3750.Class2854();
				@class.requirement = requirements[i];
				GClass3750.Class2855 class2 = new GClass3750.Class2855();
				class2.templateId = @class.requirement.TemplateId;
				int num2 = 0;
				int num3 = ginterface2.SellInOnePiece ? @class.requirement.IntCount : ((int)Math.Ceiling(@class.requirement.PreciseCount * (double)num));
				List<Item> list3;
				if (@class.requirement.Item.GetItemComponent<DogtagComponent>() == null)
				{
					list3 = list.Where(new Func<Item, bool>(@class.method_0)).Where(new Func<Item, bool>(@class.method_1)).OrderBy(new Func<Item, bool>(GClass3750.Class2853.class2853_0.method_1)).ThenBy(new Func<Item, int>(GClass3750.Class2853.class2853_0.method_2)).ToList<Item>();
				}
				else
				{
					list3 = list.Where(new Func<Item, bool>(@class.method_2)).Select(new Func<Item, DogtagComponent>(GClass3750.Class2853.class2853_0.method_3)).Where(new Func<DogtagComponent, bool>(GClass3750.Class2853.class2853_0.method_4)).OrderBy(new Func<DogtagComponent, int>(GClass3750.Class2853.class2853_0.method_5)).Select(new Func<DogtagComponent, Item>(GClass3750.Class2853.class2853_0.method_6)).ToList<Item>();
				}
				foreach (Item item in list3)
				{
					if (!dictionary3.ContainsKey(item) && !(item.TemplateId != class2.templateId) && GClass3750.smethod_0(item, @class.requirement))
					{
						int num4 = item.StackObjectsCount;
						num2 += num4;
						int num7;
						if (item is MoneyItemClass)
						{
							IEnumerable<KeyValuePair<Item, int>> source = dictionary3;
							Func<KeyValuePair<Item, int>, bool> predicate;
							if ((predicate = class2.func_0) == null)
							{
								predicate = (class2.func_0 = new Func<KeyValuePair<Item, int>, bool>(class2.method_0));
							}
							int num5 = source.Where(predicate).Sum(new Func<KeyValuePair<Item, int>, int>(GClass3750.Class2853.class2853_0.method_7));
							if (num5 >= num3)
							{
								continue;
							}
							int num6;
							if (dictionary2.TryGetValue(item, out num6))
							{
								if (num6 >= num4)
								{
									continue;
								}
								num4 -= num6;
							}
							num7 = Mathf.Min(num3 - num5, num4);
							dictionary2[item] = num6 + num7;
						}
						else
						{
							num7 = num3;
						}
						if (num7 > 0)
						{
							dictionary3.Add(item, num7);
						}
					}
				}
				if (num3 > num2)
				{
					Item presetItem = Singleton<ItemFactoryClass>.Instance.GetPresetItem(@class.requirement.TemplateId);
					presetItem.StackObjectsCount = ((num2 > list.Count) ? Mathf.RoundToInt((float)(num3 - num2)) : Mathf.RoundToInt((float)num3));
					if (stashItemClass.Grid.AddAnywhere(presetItem, EErrorHandlingType.Log).Succeeded)
					{
						dictionary3.Add(presetItem, 0);
					}
				}
				GClass2358 item2 = new GClass2358
				{
					Id = string.Empty,
					TemplateId = class2.templateId,
					ExistingCount = num2,
					RequiredCount = num3,
					OnlyFunctional = (@class.requirement.OnlyFunctional && @class.requirement.Item is CompoundItem)
				};
				list2.Add(item2);
			}
			dictionary.Add(ginterface2, new GClass2364(dictionary3, list2));
		}
		return dictionary;
	}

	// Token: 0x0600EB5D RID: 60253 RVA: 0x005BE25C File Offset: 0x005BC45C
	public static bool smethod_0(Item item, IExchangeRequirement requirement)
	{
		if (item.PinLockState == EItemPinLockState.Locked)
		{
			return false;
		}
		DogtagComponent itemComponent = item.GetItemComponent<DogtagComponent>();
		if (itemComponent != null)
		{
			HandoverRequirement handoverRequirement = requirement as HandoverRequirement;
			if (handoverRequirement != null)
			{
				if (handoverRequirement.Level > itemComponent.Level)
				{
					return false;
				}
				if (handoverRequirement.Side != EDogtagExchangeSide.Any && handoverRequirement.Side.ToString() != itemComponent.Side.ToString())
				{
					return false;
				}
			}
		}
		if (requirement.OnlyFunctional)
		{
			CompoundItem compoundItem = item as CompoundItem;
			if (compoundItem != null)
			{
				if (!compoundItem.IsEmpty)
				{
					return false;
				}
				if (compoundItem.MissingVitalParts.Any<Slot>())
				{
					return false;
				}
			}
		}
		return true;
	}

	// Token: 0x0600EB5E RID: 60254 RVA: 0x005BE2F8 File Offset: 0x005BC4F8
	public static bool smethod_1(Item item)
	{
		CompoundItem compoundItem = item as CompoundItem;
		return compoundItem == null || !compoundItem.MissingVitalParts.Any<Slot>();
	}

	// Token: 0x0600EB5F RID: 60255 RVA: 0x005BE320 File Offset: 0x005BC520
	public static bool IsExchangeable(this Item item, bool onlyFunctional = true)
	{
		CompoundItem compoundItem = item as CompoundItem;
		if (compoundItem != null)
		{
			if (!compoundItem.IsEmpty)
			{
				return false;
			}
			if (onlyFunctional && !GClass3750.smethod_1(compoundItem))
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x0600EB60 RID: 60256 RVA: 0x005BE350 File Offset: 0x005BC550
	public static bool IsPreparedForTrade(this List<GClass2571> requisites, Item item)
	{
		using (List<GClass2571>.Enumerator enumerator = requisites.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current.IsPreparedForTrade(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x0600EB61 RID: 60257 RVA: 0x005BE3A8 File Offset: 0x005BC5A8
	public static void AutoFill(this List<GClass2571> requisites, IEnumerable<Item> allItems, Predicate<Item> predicate = null)
	{
		GClass3750.Class2856 @class = new GClass3750.Class2856();
		@class.requisites = requisites;
		@class.predicate = predicate;
		using (List<GClass2571>.Enumerator enumerator = @class.requisites.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass3750.Class2857 class2 = new GClass3750.Class2857();
				class2.class2856_0 = @class;
				class2.requisite = enumerator.Current;
				class2.requisite.Clear();
				List<Item> list;
				if (class2.requisite.IsDogtagRequired)
				{
					list = allItems.Where(new Func<Item, bool>(GClass3750.Class2853.class2853_0.method_8)).Select(new Func<Item, DogtagComponent>(GClass3750.Class2853.class2853_0.method_9)).Where(new Func<DogtagComponent, bool>(GClass3750.Class2853.class2853_0.method_10)).OrderBy(new Func<DogtagComponent, int>(GClass3750.Class2853.class2853_0.method_11)).Select(new Func<DogtagComponent, Item>(GClass3750.Class2853.class2853_0.method_12)).Where(new Func<Item, bool>(class2.method_0)).ToList<Item>();
				}
				else
				{
					list = allItems.Where(new Func<Item, bool>(class2.method_1)).OrderBy(new Func<Item, bool>(GClass3750.Class2853.class2853_0.method_13)).ThenBy(new Func<Item, bool>(GClass3750.Class2853.class2853_0.method_14)).ThenBy(new Func<Item, int>(GClass3750.Class2853.class2853_0.method_15)).ToList<Item>();
				}
				int num = 0;
				while (!class2.requisite.Enough && num < list.Count)
				{
					class2.requisite.PrepareItem(list[num++]);
				}
			}
		}
	}

	// Token: 0x0600EB62 RID: 60258 RVA: 0x0021547B File Offset: 0x0021367B
	public static GClass2358 AsItemReference(this TradingItemReference tradingItemReference)
	{
		return new GClass2358
		{
			Id = tradingItemReference.Item.Id,
			ExistingCount = tradingItemReference.Count,
			TemplateId = tradingItemReference.Item.TemplateId
		};
	}

	// Token: 0x02003482 RID: 13442
	[CompilerGenerated]
	[Serializable]
	public class Class2853
	{
		// Token: 0x06014BC2 RID: 84930 RVA: 0x00259108 File Offset: 0x00257308
		public bool method_0(Item x)
		{
			return x != null;
		}

		// Token: 0x06014BC3 RID: 84931 RVA: 0x0025910E File Offset: 0x0025730E
		public bool method_1(Item x)
		{
			return x.MarkedAsSpawnedInSession;
		}

		// Token: 0x06014BC4 RID: 84932 RVA: 0x00259116 File Offset: 0x00257316
		public int method_2(Item x)
		{
			return x.StackObjectsCount;
		}

		// Token: 0x06014BC5 RID: 84933 RVA: 0x0025911E File Offset: 0x0025731E
		public DogtagComponent method_3(Item x)
		{
			return x.GetItemComponent<DogtagComponent>();
		}

		// Token: 0x06014BC6 RID: 84934 RVA: 0x00259126 File Offset: 0x00257326
		public bool method_4(DogtagComponent x)
		{
			return x != null;
		}

		// Token: 0x06014BC7 RID: 84935 RVA: 0x0025912C File Offset: 0x0025732C
		public int method_5(DogtagComponent x)
		{
			return x.Level;
		}

		// Token: 0x06014BC8 RID: 84936 RVA: 0x00259134 File Offset: 0x00257334
		public Item method_6(DogtagComponent x)
		{
			return x.Item;
		}

		// Token: 0x06014BC9 RID: 84937 RVA: 0x0025913C File Offset: 0x0025733C
		public int method_7(KeyValuePair<Item, int> x)
		{
			return x.Value;
		}

		// Token: 0x06014BCA RID: 84938 RVA: 0x00259145 File Offset: 0x00257345
		public bool method_8(Item x)
		{
			return x.PinLockState != EItemPinLockState.Locked;
		}

		// Token: 0x06014BCB RID: 84939 RVA: 0x00259153 File Offset: 0x00257353
		public DogtagComponent method_9(Item x)
		{
			return x.GetItemComponent<DogtagComponent>();
		}

		// Token: 0x06014BCC RID: 84940 RVA: 0x0025915B File Offset: 0x0025735B
		public bool method_10(DogtagComponent x)
		{
			return x != null;
		}

		// Token: 0x06014BCD RID: 84941 RVA: 0x00259161 File Offset: 0x00257361
		public int method_11(DogtagComponent x)
		{
			return x.Level;
		}

		// Token: 0x06014BCE RID: 84942 RVA: 0x00259169 File Offset: 0x00257369
		public Item method_12(DogtagComponent x)
		{
			return x.Item;
		}

		// Token: 0x06014BCF RID: 84943 RVA: 0x00259171 File Offset: 0x00257371
		public bool method_13(Item x)
		{
			return !x.IsEmpty();
		}

		// Token: 0x06014BD0 RID: 84944 RVA: 0x0025917C File Offset: 0x0025737C
		public bool method_14(Item x)
		{
			return x.MarkedAsSpawnedInSession;
		}

		// Token: 0x06014BD1 RID: 84945 RVA: 0x00259184 File Offset: 0x00257384
		public int method_15(Item x)
		{
			return x.StackObjectsCount;
		}

		// Token: 0x040116D8 RID: 71384
		public static readonly GClass3750.Class2853 class2853_0 = new GClass3750.Class2853();

		// Token: 0x040116D9 RID: 71385
		public static Func<Item, bool> func_0;

		// Token: 0x040116DA RID: 71386
		public static Func<Item, bool> func_1;

		// Token: 0x040116DB RID: 71387
		public static Func<Item, int> func_2;

		// Token: 0x040116DC RID: 71388
		public static Func<Item, DogtagComponent> func_3;

		// Token: 0x040116DD RID: 71389
		public static Func<DogtagComponent, bool> func_4;

		// Token: 0x040116DE RID: 71390
		public static Func<DogtagComponent, int> func_5;

		// Token: 0x040116DF RID: 71391
		public static Func<DogtagComponent, Item> func_6;

		// Token: 0x040116E0 RID: 71392
		public static Func<KeyValuePair<Item, int>, int> func_7;

		// Token: 0x040116E1 RID: 71393
		public static Func<Item, bool> func_8;

		// Token: 0x040116E2 RID: 71394
		public static Func<Item, DogtagComponent> func_9;

		// Token: 0x040116E3 RID: 71395
		public static Func<DogtagComponent, bool> func_10;

		// Token: 0x040116E4 RID: 71396
		public static Func<DogtagComponent, int> func_11;

		// Token: 0x040116E5 RID: 71397
		public static Func<DogtagComponent, Item> func_12;

		// Token: 0x040116E6 RID: 71398
		public static Func<Item, bool> func_13;

		// Token: 0x040116E7 RID: 71399
		public static Func<Item, bool> func_14;

		// Token: 0x040116E8 RID: 71400
		public static Func<Item, int> func_15;
	}

	// Token: 0x02003483 RID: 13443
	[CompilerGenerated]
	public class Class2854
	{
		// Token: 0x06014BD3 RID: 84947 RVA: 0x00259194 File Offset: 0x00257394
		public bool method_0(Item x)
		{
			return GClass3750.smethod_0(x, this.requirement);
		}

		// Token: 0x06014BD4 RID: 84948 RVA: 0x002591A2 File Offset: 0x002573A2
		public bool method_1(Item x)
		{
			return x.TemplateId == this.requirement.TemplateId;
		}

		// Token: 0x06014BD5 RID: 84949 RVA: 0x002591BF File Offset: 0x002573BF
		public bool method_2(Item x)
		{
			return GClass3750.smethod_0(x, this.requirement);
		}

		// Token: 0x040116E9 RID: 71401
		public IExchangeRequirement requirement;
	}

	// Token: 0x02003484 RID: 13444
	[CompilerGenerated]
	public class Class2855
	{
		// Token: 0x06014BD7 RID: 84951 RVA: 0x002591D5 File Offset: 0x002573D5
		public bool method_0(KeyValuePair<Item, int> x)
		{
			return x.Key.TemplateId == this.templateId;
		}

		// Token: 0x040116EA RID: 71402
		public string templateId;

		// Token: 0x040116EB RID: 71403
		public Func<KeyValuePair<Item, int>, bool> func_0;
	}

	// Token: 0x02003485 RID: 13445
	[CompilerGenerated]
	public class Class2856
	{
		// Token: 0x040116EC RID: 71404
		public List<GClass2571> requisites;

		// Token: 0x040116ED RID: 71405
		public Predicate<Item> predicate;
	}

	// Token: 0x02003486 RID: 13446
	[CompilerGenerated]
	public class Class2857
	{
		// Token: 0x06014BDA RID: 84954 RVA: 0x00259203 File Offset: 0x00257403
		public bool method_0(Item x)
		{
			if (this.requisite.IsRequired(x) && !this.class2856_0.requisites.IsPreparedForTrade(x))
			{
				Predicate<Item> predicate = this.class2856_0.predicate;
				return predicate == null || predicate(x);
			}
			return false;
		}

		// Token: 0x06014BDB RID: 84955 RVA: 0x006FB014 File Offset: 0x006F9214
		public bool method_1(Item x)
		{
			if (x.PinLockState != EItemPinLockState.Locked && this.requisite.IsRequired(x) && !this.class2856_0.requisites.IsPreparedForTrade(x) && GClass3750.smethod_1(x))
			{
				Predicate<Item> predicate = this.class2856_0.predicate;
				return predicate == null || predicate(x);
			}
			return false;
		}

		// Token: 0x040116EE RID: 71406
		public GClass2571 requisite;

		// Token: 0x040116EF RID: 71407
		public GClass3750.Class2856 class2856_0;
	}
}
