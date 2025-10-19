using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;

// Token: 0x02001091 RID: 4241
public class GClass2067
{
	// Token: 0x140001D3 RID: 467
	// (add) Token: 0x0600848E RID: 33934 RVA: 0x00488E30 File Offset: 0x00487030
	// (remove) Token: 0x0600848F RID: 33935 RVA: 0x00488E68 File Offset: 0x00487068
	public event Action<MongoID, EWishlistGroup> OnAddInWishlist
	{
		[CompilerGenerated]
		add
		{
			Action<MongoID, EWishlistGroup> action = this.action_0;
			Action<MongoID, EWishlistGroup> action2;
			do
			{
				action2 = action;
				Action<MongoID, EWishlistGroup> value2 = (Action<MongoID, EWishlistGroup>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, EWishlistGroup>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongoID, EWishlistGroup> action = this.action_0;
			Action<MongoID, EWishlistGroup> action2;
			do
			{
				action2 = action;
				Action<MongoID, EWishlistGroup> value2 = (Action<MongoID, EWishlistGroup>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, EWishlistGroup>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001D4 RID: 468
	// (add) Token: 0x06008490 RID: 33936 RVA: 0x00488EA0 File Offset: 0x004870A0
	// (remove) Token: 0x06008491 RID: 33937 RVA: 0x00488ED8 File Offset: 0x004870D8
	public event Action<MongoID, EWishlistGroup> OnRemoveFromWishlist
	{
		[CompilerGenerated]
		add
		{
			Action<MongoID, EWishlistGroup> action = this.action_1;
			Action<MongoID, EWishlistGroup> action2;
			do
			{
				action2 = action;
				Action<MongoID, EWishlistGroup> value2 = (Action<MongoID, EWishlistGroup>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, EWishlistGroup>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongoID, EWishlistGroup> action = this.action_1;
			Action<MongoID, EWishlistGroup> action2;
			do
			{
				action2 = action;
				Action<MongoID, EWishlistGroup> value2 = (Action<MongoID, EWishlistGroup>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, EWishlistGroup>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001D5 RID: 469
	// (add) Token: 0x06008492 RID: 33938 RVA: 0x00488F10 File Offset: 0x00487110
	// (remove) Token: 0x06008493 RID: 33939 RVA: 0x00488F48 File Offset: 0x00487148
	public event Action<MongoID, EWishlistGroup> OnChangeGroup
	{
		[CompilerGenerated]
		add
		{
			Action<MongoID, EWishlistGroup> action = this.action_2;
			Action<MongoID, EWishlistGroup> action2;
			do
			{
				action2 = action;
				Action<MongoID, EWishlistGroup> value2 = (Action<MongoID, EWishlistGroup>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, EWishlistGroup>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<MongoID, EWishlistGroup> action = this.action_2;
			Action<MongoID, EWishlistGroup> action2;
			do
			{
				action2 = action;
				Action<MongoID, EWishlistGroup> value2 = (Action<MongoID, EWishlistGroup>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<MongoID, EWishlistGroup>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170013D3 RID: 5075
	// (get) Token: 0x06008494 RID: 33940 RVA: 0x001D04D1 File Offset: 0x001CE6D1
	public IReadOnlyDictionary<MongoID, EWishlistGroup> UserItems
	{
		get
		{
			return this.Dictionary_0;
		}
	}

	// Token: 0x170013D4 RID: 5076
	// (get) Token: 0x06008495 RID: 33941 RVA: 0x001D04D9 File Offset: 0x001CE6D9
	public static GClass1085.EAutoAddToWishlist EAutoAddToWishlist_0
	{
		get
		{
			return Singleton<SharedGameSettingsClass>.Instance.Game.Settings.AutoAddToWishlist.Value;
		}
	}

	// Token: 0x170013D5 RID: 5077
	// (get) Token: 0x06008496 RID: 33942 RVA: 0x001D04F4 File Offset: 0x001CE6F4
	public static bool Boolean_0
	{
		get
		{
			return GClass2067.EAutoAddToWishlist_0 == GClass1085.EAutoAddToWishlist.Zones || GClass2067.EAutoAddToWishlist_0 == GClass1085.EAutoAddToWishlist.AllHideout;
		}
	}

	// Token: 0x170013D6 RID: 5078
	// (get) Token: 0x06008497 RID: 33943 RVA: 0x001D0508 File Offset: 0x001CE708
	public static bool Boolean_1
	{
		get
		{
			return GClass2067.EAutoAddToWishlist_0 == GClass1085.EAutoAddToWishlist.Recipes || GClass2067.EAutoAddToWishlist_0 == GClass1085.EAutoAddToWishlist.AllHideout;
		}
	}

	// Token: 0x06008498 RID: 33944 RVA: 0x00488F80 File Offset: 0x00487180
	public GClass2067(Dictionary<MongoID, byte> wishlistItems)
	{
		this.Dictionary_1 = wishlistItems.ToDictionary(new Func<KeyValuePair<MongoID, byte>, MongoID>(GClass2067.Class1376.class1376_0.method_0), new Func<KeyValuePair<MongoID, byte>, EWishlistGroup>(GClass2067.Class1376.class1376_0.method_1));
		this.Dictionary_0 = this.Dictionary_1.ToDictionary(new Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID>(GClass2067.Class1376.class1376_0.method_2), new Func<KeyValuePair<MongoID, EWishlistGroup>, EWishlistGroup>(GClass2067.Class1376.class1376_0.method_3));
	}

	// Token: 0x06008499 RID: 33945 RVA: 0x001D051C File Offset: 0x001CE71C
	public bool IsInWishlist(MongoID templateId, bool includeQol, out EWishlistGroup group)
	{
		if (this.Dictionary_0.TryGetValue(templateId, out group))
		{
			return true;
		}
		group = EWishlistGroup.Hideout;
		return includeQol && this.method_2(templateId);
	}

	// Token: 0x0600849A RID: 33946 RVA: 0x00489038 File Offset: 0x00487238
	public GStruct154<GClass3530> AddToWishlist(MongoID templateId, EWishlistGroup groupType, bool simulate)
	{
		EWishlistGroup ewishlistGroup;
		if (this.IsInWishlist(templateId, false, out ewishlistGroup))
		{
			return new GClass1522("Wishlist/AlreadyInWishlist");
		}
		if (!simulate)
		{
			this.Dictionary_0.Add(templateId, groupType);
			this.Dictionary_1.Add(templateId, groupType);
			Action<MongoID, EWishlistGroup> action = this.action_0;
			if (action != null)
			{
				action(templateId, groupType);
			}
		}
		return new GClass3530(this, templateId, groupType);
	}

	// Token: 0x0600849B RID: 33947 RVA: 0x004890A0 File Offset: 0x004872A0
	public GStruct154<GClass3533> RemoveFromWishlist(MongoID templateId, bool simulate)
	{
		EWishlistGroup ewishlistGroup;
		if (!this.IsInWishlist(templateId, false, out ewishlistGroup))
		{
			return new GClass1522("Wishlist/NotInWishlist");
		}
		if (!simulate)
		{
			this.Dictionary_0.Remove(templateId);
			this.Dictionary_1.Remove(templateId);
			Action<MongoID, EWishlistGroup> action = this.action_1;
			if (action != null)
			{
				action(templateId, ewishlistGroup);
			}
		}
		return new GClass3533(this, templateId, ewishlistGroup);
	}

	// Token: 0x0600849C RID: 33948 RVA: 0x00489108 File Offset: 0x00487308
	public GStruct154<GClass3531> ChangeItemGroup(MongoID templateId, EWishlistGroup groupType, bool simulate)
	{
		EWishlistGroup ewishlistGroup;
		if (!this.IsInWishlist(templateId, false, out ewishlistGroup))
		{
			return new GClass1522("Wishlist/NotInWishlist");
		}
		if (ewishlistGroup == groupType)
		{
			return new GClass1522("Wishlist/AlreadyInWishlist");
		}
		if (!simulate)
		{
			this.Dictionary_0[templateId] = groupType;
			if (this.Dictionary_1.ContainsKey(templateId))
			{
				this.Dictionary_1[templateId] = groupType;
			}
			Action<MongoID, EWishlistGroup> action = this.action_2;
			if (action != null)
			{
				action(templateId, groupType);
			}
		}
		return new GClass3531(this, templateId, groupType, ewishlistGroup);
	}

	// Token: 0x0600849D RID: 33949 RVA: 0x00489194 File Offset: 0x00487394
	public IReadOnlyDictionary<MongoID, EWishlistGroup> GetWishlist()
	{
		if (GClass2067.EAutoAddToWishlist_0 == GClass1085.EAutoAddToWishlist.Disabled)
		{
			return this.Dictionary_0;
		}
		Dictionary<MongoID, EWishlistGroup> dictionary = new Dictionary<MongoID, EWishlistGroup>();
		foreach (KeyValuePair<MongoID, EWishlistGroup> keyValuePair in this.Dictionary_0)
		{
			dictionary[keyValuePair.Key] = keyValuePair.Value;
		}
		foreach (MongoID key in this.method_1())
		{
			dictionary[key] = EWishlistGroup.Hideout;
		}
		return dictionary;
	}

	// Token: 0x0600849E RID: 33950 RVA: 0x001D053E File Offset: 0x001CE73E
	public static bool IsAvailableForWishlist(Item item)
	{
		return !item.QuestItem && !GClass3130.IsCurrencyId(item.TemplateId) && !(item.Template is SpecItemTemplateClass) && !ItemViewFactory.IsSecureContainer(item);
	}

	// Token: 0x0600849F RID: 33951 RVA: 0x00489250 File Offset: 0x00487450
	public static bool IsNotificationsEnableInRaid()
	{
		GClass1085.EWishlistNotificationsType value = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.WishlistNotificationsType.Value;
		return value == GClass1085.EWishlistNotificationsType.All || value == GClass1085.EWishlistNotificationsType.RaidOnly;
	}

	// Token: 0x060084A0 RID: 33952 RVA: 0x00489284 File Offset: 0x00487484
	public static bool IsNotificationsEnableInMenu()
	{
		GClass1085.EWishlistNotificationsType value = Singleton<SharedGameSettingsClass>.Instance.Game.Settings.WishlistNotificationsType.Value;
		return value == GClass1085.EWishlistNotificationsType.All || value == GClass1085.EWishlistNotificationsType.MenuOnly;
	}

	// Token: 0x060084A1 RID: 33953 RVA: 0x001D056D File Offset: 0x001CE76D
	public static ENotificationIconType GroupToWishlistIcon(EWishlistGroup group)
	{
		switch (group)
		{
		case EWishlistGroup.Quests:
			return ENotificationIconType.WishlistQuest;
		case EWishlistGroup.Hideout:
			return ENotificationIconType.WishlistHideout;
		case EWishlistGroup.Trading:
			return ENotificationIconType.WishlistTrading;
		case EWishlistGroup.Equipment:
			return ENotificationIconType.WishlistEquipment;
		case EWishlistGroup.Other:
			return ENotificationIconType.WishlistOther;
		default:
			return ENotificationIconType.Default;
		}
	}

	// Token: 0x060084A2 RID: 33954 RVA: 0x004892B8 File Offset: 0x004874B8
	public bool method_0(MongoID templateId)
	{
		Item item;
		if (this.Dictionary_2.TryGetValue(templateId, out item))
		{
			return GClass2067.IsAvailableForWishlist(item);
		}
		item = Singleton<ItemFactoryClass>.Instance.CreateItem("item" + templateId, templateId, null);
		this.Dictionary_2[templateId] = item;
		return GClass2067.IsAvailableForWishlist(item);
	}

	// Token: 0x060084A3 RID: 33955 RVA: 0x00489314 File Offset: 0x00487514
	public HashSet<MongoID> method_1()
	{
		HashSet<MongoID> hashSet = new HashSet<MongoID>();
		foreach (MongoID item in this.method_3())
		{
			hashSet.Add(item);
		}
		return hashSet;
	}

	// Token: 0x060084A4 RID: 33956 RVA: 0x0048936C File Offset: 0x0048756C
	public bool method_2(MongoID templateId)
	{
		using (IEnumerator<MongoID> enumerator = this.method_3().GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current == templateId)
				{
					return true;
				}
			}
		}
		return false;
	}

	// Token: 0x060084A5 RID: 33957 RVA: 0x001D0599 File Offset: 0x001CE799
	public IEnumerable<MongoID> method_3()
	{
		GClass2067.Class1377 @class = new GClass2067.Class1377(-2);
		@class.gclass2067_0 = this;
		return @class;
	}

	// Token: 0x04006EB9 RID: 28345
	[CompilerGenerated]
	private Action<MongoID, EWishlistGroup> action_0;

	// Token: 0x04006EBA RID: 28346
	[CompilerGenerated]
	private Action<MongoID, EWishlistGroup> action_1;

	// Token: 0x04006EBB RID: 28347
	[CompilerGenerated]
	private Action<MongoID, EWishlistGroup> action_2;

	// Token: 0x04006EBC RID: 28348
	[NonSerialized]
	public Dictionary<MongoID, EWishlistGroup> Dictionary_0;

	// Token: 0x04006EBD RID: 28349
	[NonSerialized]
	public Dictionary<MongoID, EWishlistGroup> Dictionary_1;

	// Token: 0x04006EBE RID: 28350
	[NonSerialized]
	public Dictionary<MongoID, Item> Dictionary_2 = new Dictionary<MongoID, Item>();

	// Token: 0x020029EE RID: 10734
	[CompilerGenerated]
	[Serializable]
	public class Class1376
	{
		// Token: 0x06012822 RID: 75810 RVA: 0x00241652 File Offset: 0x0023F852
		public MongoID method_0(KeyValuePair<MongoID, byte> pair)
		{
			return pair.Key;
		}

		// Token: 0x06012823 RID: 75811 RVA: 0x0024165B File Offset: 0x0023F85B
		public EWishlistGroup method_1(KeyValuePair<MongoID, byte> pair)
		{
			return GClass866<EWishlistGroup>.GetValue((int)pair.Value);
		}

		// Token: 0x06012824 RID: 75812 RVA: 0x00241669 File Offset: 0x0023F869
		public MongoID method_2(KeyValuePair<MongoID, EWishlistGroup> pair)
		{
			return pair.Key;
		}

		// Token: 0x06012825 RID: 75813 RVA: 0x00241672 File Offset: 0x0023F872
		public EWishlistGroup method_3(KeyValuePair<MongoID, EWishlistGroup> pair)
		{
			return pair.Value;
		}

		// Token: 0x0400EF11 RID: 61201
		public static readonly GClass2067.Class1376 class1376_0 = new GClass2067.Class1376();

		// Token: 0x0400EF12 RID: 61202
		public static Func<KeyValuePair<MongoID, byte>, MongoID> func_0;

		// Token: 0x0400EF13 RID: 61203
		public static Func<KeyValuePair<MongoID, byte>, EWishlistGroup> func_1;

		// Token: 0x0400EF14 RID: 61204
		public static Func<KeyValuePair<MongoID, EWishlistGroup>, MongoID> func_2;

		// Token: 0x0400EF15 RID: 61205
		public static Func<KeyValuePair<MongoID, EWishlistGroup>, EWishlistGroup> func_3;
	}
}
