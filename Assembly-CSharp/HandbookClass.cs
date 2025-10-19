using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HandBook;
using EFT.InventoryLogic;
using EFT.UI;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001B4D RID: 6989
public class HandbookClass : GClass3535<EntityNodeClass>, IBasePriceSource
{
	// Token: 0x0600D3F6 RID: 54262 RVA: 0x0020449C File Offset: 0x0020269C
	public HandbookClass(HandbookData[] categories, HandbookData[] items, IBackEndSession session, Dictionary<MongoID, bool> profileEncyclopedia, List<MongoID> questItems)
	{
		this.Categories = categories;
		this.Items = items;
		this.IBackEndSession = session;
		this.Dictionary_0 = profileEncyclopedia;
		this.List_0 = questItems;
		this.RootNode = new EntityNodeClass();
		this.method_0();
	}

	// Token: 0x1700243E RID: 9278
	// (get) Token: 0x0600D3F7 RID: 54263 RVA: 0x002044DA File Offset: 0x002026DA
	// (set) Token: 0x0600D3F8 RID: 54264 RVA: 0x002044E2 File Offset: 0x002026E2
	public GClass1625 StructuredItems { get; set; }

	// Token: 0x1700243F RID: 9279
	// (get) Token: 0x0600D3F9 RID: 54265 RVA: 0x002044EB File Offset: 0x002026EB
	public override EntityNodeClass RootNode { get; }

	// Token: 0x17002440 RID: 9280
	// (get) Token: 0x0600D3FA RID: 54266 RVA: 0x002044F3 File Offset: 0x002026F3
	public override Dictionary<string, EntityNodeClass> AllNodes
	{
		get
		{
			return this.Dictionary_1;
		}
	}

	// Token: 0x17002441 RID: 9281
	// (get) Token: 0x0600D3FB RID: 54267 RVA: 0x002044FB File Offset: 0x002026FB
	// (set) Token: 0x0600D3FC RID: 54268 RVA: 0x00204503 File Offset: 0x00202703
	public GClass1625 StructuredKnownItems { get; set; }

	// Token: 0x17002442 RID: 9282
	// (get) Token: 0x0600D3FD RID: 54269 RVA: 0x0020450C File Offset: 0x0020270C
	// (set) Token: 0x0600D3FE RID: 54270 RVA: 0x00204514 File Offset: 0x00202714
	public GClass1625 WeaponNodesWithParent { get; set; }

	// Token: 0x17002443 RID: 9283
	// (get) Token: 0x0600D3FF RID: 54271 RVA: 0x0020451D File Offset: 0x0020271D
	// (set) Token: 0x0600D400 RID: 54272 RVA: 0x00204525 File Offset: 0x00202725
	public GClass1625 EncyclopediaNodes { get; set; }

	// Token: 0x17002444 RID: 9284
	// (get) Token: 0x0600D401 RID: 54273 RVA: 0x0020452E File Offset: 0x0020272E
	// (set) Token: 0x0600D402 RID: 54274 RVA: 0x00204536 File Offset: 0x00202736
	public int NewNodesCount
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			this.Int_0 = value;
			Action action = this.action_0;
			if (action == null)
			{
				return;
			}
			action();
		}
	}

	// Token: 0x14000383 RID: 899
	// (add) Token: 0x0600D403 RID: 54275 RVA: 0x0056F944 File Offset: 0x0056DB44
	// (remove) Token: 0x0600D404 RID: 54276 RVA: 0x0056F97C File Offset: 0x0056DB7C
	public event Action OnNodesCountChanged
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

	// Token: 0x0600D405 RID: 54277 RVA: 0x0056F9B4 File Offset: 0x0056DBB4
	public void method_0()
	{
		HandbookData[] array = this.Categories;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Type = ENodeType.Category;
		}
		array = this.Items;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Type = ENodeType.Item;
		}
		this.Dictionary_1 = this.method_3(this.Categories.Concat(this.Items).ToArray<HandbookData>(), false, true);
		Dictionary<string, EntityNodeClass> dictionary = HandbookClass.smethod_2(this.Dictionary_1);
		foreach (KeyValuePair<string, EntityNodeClass> keyValuePair in dictionary)
		{
			string text;
			EntityNodeClass entityNodeClass;
			keyValuePair.Deconstruct(out text, out entityNodeClass);
			EntityNodeClass node = entityNodeClass;
			this.RootNode.AddNodeInitial(node);
		}
		this.StructuredItems = new GClass1625(dictionary);
		this.UpdateProfile(this.Dictionary_0, this.List_0);
		if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
		{
			MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.InitHandbook(this);
		}
	}

	// Token: 0x0600D406 RID: 54278 RVA: 0x0056FABC File Offset: 0x0056DCBC
	public void UpdateProfile(Dictionary<MongoID, bool> profileEncyclopedia, List<MongoID> questItems)
	{
		this.Int_0 = 0;
		this.Dictionary_0 = profileEncyclopedia;
		this.List_0 = questItems;
		Dictionary<string, EntityNodeClass> nodes = this.CreateNodesTree(true);
		this.StructuredKnownItems = new GClass1625(nodes);
		this.EncyclopediaNodes = new GClass1625(nodes);
		this.EncyclopediaNodes.Remove(HandbookClass.String_1);
		this.WeaponNodesWithParent = new GClass1625(this.method_1());
		foreach (KeyValuePair<string, EntityNodeClass> item in this.WeaponNodesWithParent)
		{
			this.EncyclopediaNodes.Add(item);
		}
		foreach (KeyValuePair<string, EntityNodeClass> item2 in this.method_2())
		{
			this.EncyclopediaNodes.Add(item2);
		}
	}

	// Token: 0x0600D407 RID: 54279 RVA: 0x0056FBB0 File Offset: 0x0056DDB0
	public void ValidateWishlistNodes()
	{
		HandbookClass.Class2520 @class = new HandbookClass.Class2520();
		if (!this.EncyclopediaNodes.TryGetValue("Wishlist", out @class.wlRoot))
		{
			return;
		}
		@class.wlRoot.Count = 0;
		Dictionary<EWishlistGroup, EntityNodeClass> dictionary = GClass866<EWishlistGroup>.Values.ToDictionary(new Func<EWishlistGroup, EWishlistGroup>(HandbookClass.Class2519.class2519_0.method_0), new Func<EWishlistGroup, EntityNodeClass>(@class.method_0));
		IReadOnlyDictionary<MongoID, EWishlistGroup> wishlist = this.IBackEndSession.Profile.WishlistManager.GetWishlist();
		foreach (EntityNodeClass entityNodeClass in dictionary.Values)
		{
			entityNodeClass.ChildrenDict.Clear();
			entityNodeClass.Count = 0;
		}
		foreach (KeyValuePair<MongoID, EWishlistGroup> keyValuePair in wishlist)
		{
			MongoID mongoID;
			EWishlistGroup ewishlistGroup;
			keyValuePair.Deconstruct(out mongoID, out ewishlistGroup);
			MongoID mongoId = mongoID;
			EWishlistGroup key = ewishlistGroup;
			EntityNodeClass entityNodeClass2 = dictionary[key];
			EntityNodeClass entityNodeClass3 = this[mongoId];
			if (entityNodeClass3 != null && this.method_4(entityNodeClass3.Data))
			{
				EntityNodeClass entityNodeClass4 = entityNodeClass3.Clone() as EntityNodeClass;
				if (entityNodeClass4 != null)
				{
					entityNodeClass4.Depth = entityNodeClass2.Depth + 1;
					entityNodeClass4.Data.ParentId = entityNodeClass2.Data.Id;
					entityNodeClass4.New = false;
					entityNodeClass2.InsertChildren(entityNodeClass4);
				}
			}
		}
	}

	// Token: 0x0600D408 RID: 54280 RVA: 0x0056FD4C File Offset: 0x0056DF4C
	public Dictionary<string, EntityNodeClass> method_1()
	{
		HandbookClass.Class2521 @class = new HandbookClass.Class2521();
		HandbookData handbookData = new HandbookData
		{
			Id = "Builds",
			ParentId = string.Empty,
			Name = "Builds",
			Type = ENodeType.Category,
			Order = 2147483646
		};
		List<HandbookData> list = new List<HandbookData>(this.Categories.Select(new Func<HandbookData, HandbookData>(HandbookClass.Class2519.class2519_0.method_1)).Where(new Func<HandbookData, bool>(HandbookClass.Class2519.class2519_0.method_2)));
		@class.categoryIds = list.Select(new Func<HandbookData, string>(HandbookClass.Class2519.class2519_0.method_3));
		foreach (HandbookData handbookData2 in list)
		{
			handbookData2.ParentId = handbookData.Id;
		}
		HandbookData[] second = this.Items.Select(new Func<HandbookData, HandbookData>(HandbookClass.Class2519.class2519_0.method_4)).Where(new Func<HandbookData, bool>(@class.method_0)).ToArray<HandbookData>();
		List<HandbookData> list2 = list.Concat(second).ToList<HandbookData>();
		list2.Add(handbookData);
		return this.method_3(list2.ToArray(), false, true).Where(new Func<KeyValuePair<string, EntityNodeClass>, bool>(HandbookClass.Class2519.class2519_0.method_5)).ToDictionary(new Func<KeyValuePair<string, EntityNodeClass>, string>(HandbookClass.Class2519.class2519_0.method_6), new Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass>(HandbookClass.Class2519.class2519_0.method_7));
	}

	// Token: 0x0600D409 RID: 54281 RVA: 0x0056FF2C File Offset: 0x0056E12C
	public Dictionary<string, EntityNodeClass> method_2()
	{
		HandbookData handbookData = new HandbookData
		{
			Id = "Wishlist",
			ParentId = string.Empty,
			Name = "Wishlist",
			Type = ENodeType.Category,
			Order = int.MaxValue,
			Icon = "/files/handbook/Wishlist.png".ToLower()
		};
		ReadOnlyCollection<EWishlistGroup> values = GClass866<EWishlistGroup>.Values;
		List<HandbookData> list = new List<HandbookData>();
		foreach (EWishlistGroup ewishlistGroup in values)
		{
			list.Add(new HandbookData
			{
				Id = ewishlistGroup.ToString(),
				ParentId = handbookData.Id,
				Name = string.Format("EWishlistGroup/{0}", ewishlistGroup),
				Type = ENodeType.Category,
				Order = (int)ewishlistGroup,
				Icon = string.Format("{0}{1}_{2}.png", "/files/handbook/", "Wishlist", ewishlistGroup).ToLower()
			});
		}
		list.Add(handbookData);
		return this.method_3(list.ToArray(), false, true).Where(new Func<KeyValuePair<string, EntityNodeClass>, bool>(HandbookClass.Class2519.class2519_0.method_8)).ToDictionary(new Func<KeyValuePair<string, EntityNodeClass>, string>(HandbookClass.Class2519.class2519_0.method_9), new Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass>(HandbookClass.Class2519.class2519_0.method_10));
	}

	// Token: 0x0600D40A RID: 54282 RVA: 0x005700B4 File Offset: 0x0056E2B4
	public static Dictionary<string, EntityNodeClass> smethod_2(Dictionary<string, EntityNodeClass> fromNodes)
	{
		return fromNodes.Where(new Func<KeyValuePair<string, EntityNodeClass>, bool>(HandbookClass.Class2519.class2519_0.method_11)).ToDictionary(new Func<KeyValuePair<string, EntityNodeClass>, string>(HandbookClass.Class2519.class2519_0.method_12), new Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass>(HandbookClass.Class2519.class2519_0.method_13));
	}

	// Token: 0x0600D40B RID: 54283 RVA: 0x0057012C File Offset: 0x0056E32C
	public Dictionary<string, EntityNodeClass> CreateNodesTree(bool onlyKnown = false)
	{
		return this.method_3(this.Categories.Concat(this.Items).ToArray<HandbookData>(), onlyKnown, true).Where(new Func<KeyValuePair<string, EntityNodeClass>, bool>(HandbookClass.Class2519.class2519_0.method_14)).ToDictionary(new Func<KeyValuePair<string, EntityNodeClass>, string>(HandbookClass.Class2519.class2519_0.method_15), new Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass>(HandbookClass.Class2519.class2519_0.method_16));
	}

	// Token: 0x0600D40C RID: 54284 RVA: 0x005701C0 File Offset: 0x0056E3C0
	public Dictionary<string, EntityNodeClass> method_3(HandbookData[] data, bool onlyKnown, bool setChildCount = true)
	{
		HandbookClass.Class2522 @class = new HandbookClass.Class2522();
		@class.onlyKnown = onlyKnown;
		@class.HandbookClass = this;
		Dictionary<string, EntityNodeClass> dictionary = data.Select(new Func<HandbookData, EntityNodeClass>(HandbookClass.Class2519.class2519_0.method_17)).Where(new Func<EntityNodeClass, bool>(@class.method_0)).ToDictionary(new Func<EntityNodeClass, string>(HandbookClass.Class2519.class2519_0.method_18));
		for (int i = dictionary.Count - 1; i >= 0; i--)
		{
			string text;
			EntityNodeClass entityNodeClass;
			dictionary.ElementAt(i).Deconstruct(out text, out entityNodeClass);
			string text2 = text;
			EntityNodeClass entityNodeClass2 = entityNodeClass;
			if (!string.IsNullOrEmpty(entityNodeClass2.Data.ParentId))
			{
				try
				{
					string parentId = entityNodeClass2.Data.ParentId;
					if (dictionary.ContainsKey(parentId))
					{
						dictionary[parentId].AddNodeInitial(entityNodeClass2);
					}
					else
					{
						Debug.LogError("Node " + text2 + " have no parent.");
						dictionary.Remove(text2);
					}
				}
				catch (Exception)
				{
					dictionary.Remove(text2);
				}
			}
		}
		foreach (EntityNodeClass entityNodeClass3 in dictionary.Values)
		{
			Item item = entityNodeClass3.Data.Item;
			if (@class.onlyKnown && this.method_4(entityNodeClass3.Data) && entityNodeClass3.Data.Type == ENodeType.Item)
			{
				if (item.QuestItem && !this.List_0.Contains(item.TemplateId))
				{
					continue;
				}
				bool flag = !this.Dictionary_0.ContainsKey(entityNodeClass3.Data.Id) || !this.Dictionary_0[entityNodeClass3.Data.Id];
				if (item.ExaminedByDefault)
				{
					flag = false;
				}
				entityNodeClass3.New = flag;
				if (flag)
				{
					int newNodesCount = this.NewNodesCount;
					this.NewNodesCount = newNodesCount + 1;
				}
			}
			if (setChildCount)
			{
				entityNodeClass3.Count = HandbookClass.smethod_3(entityNodeClass3.ChildrenDict);
			}
		}
		foreach (EntityNodeClass entityNodeClass4 in dictionary.Values)
		{
			if (entityNodeClass4.Data.Type == ENodeType.Category)
			{
				entityNodeClass4.New = entityNodeClass4.Children.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(HandbookClass.Class2519.class2519_0.method_19)).Any(new Func<EntityNodeClass, bool>(HandbookClass.Class2519.class2519_0.method_20));
			}
			entityNodeClass4.CacheParentsAndDepth();
		}
		return dictionary;
	}

	// Token: 0x0600D40D RID: 54285 RVA: 0x0020454F File Offset: 0x0020274F
	public bool method_4(HandbookData data)
	{
		return this.Dictionary_0 == null || data.Type == ENodeType.Category || this.Dictionary_0.ContainsKey(data.Id) || data.Item.ExaminedByDefault;
	}

	// Token: 0x0600D40E RID: 54286 RVA: 0x005704B8 File Offset: 0x0056E6B8
	public void ExamineItem(string templateId)
	{
		EntityNodeClass entityNodeClass = this[templateId];
		if (entityNodeClass == null)
		{
			return;
		}
		this.method_5(entityNodeClass, entityNodeClass.Parent);
	}

	// Token: 0x0600D40F RID: 54287 RVA: 0x005704E0 File Offset: 0x0056E6E0
	public void method_5(EntityNodeClass node, [CanBeNull] EntityNodeClass parent)
	{
		if (parent == null)
		{
			return;
		}
		node.New = true;
		EntityNodeClass entityNodeClass = this.StructuredKnownItems[parent.Data.Id];
		if (entityNodeClass != null)
		{
			int newNodesCount = this.NewNodesCount;
			this.NewNodesCount = newNodesCount + 1;
			node.Parent = entityNodeClass;
			node.New = true;
			entityNodeClass.InsertChildren(node);
			return;
		}
		Dictionary<string, EntityNodeClass> childrenDict = new Dictionary<string, EntityNodeClass>
		{
			{
				node.Id,
				node
			}
		};
		entityNodeClass = new EntityNodeClass
		{
			Category = parent.Category,
			Data = parent.Data,
			Depth = parent.Depth,
			Parent = parent.Parent,
			ChildrenDict = childrenDict,
			Count = HandbookClass.smethod_3(childrenDict),
			New = true
		};
		node.Parent = entityNodeClass;
		this.StructuredKnownItems.Add(entityNodeClass.Data.Id, entityNodeClass);
		this.method_5(entityNodeClass, entityNodeClass.Parent);
	}

	// Token: 0x0600D410 RID: 54288 RVA: 0x005705C8 File Offset: 0x0056E7C8
	public void Forget(string templateId)
	{
		EntityNodeClass entityNodeClass = this[templateId];
		if (entityNodeClass == null)
		{
			return;
		}
		int newNodesCount = this.NewNodesCount;
		this.NewNodesCount = newNodesCount - 1;
		EntityNodeClass parent = entityNodeClass.Parent;
		if (parent == null)
		{
			return;
		}
		entityNodeClass.New = false;
		parent.RemoveChildren(entityNodeClass);
	}

	// Token: 0x0600D411 RID: 54289 RVA: 0x0057060C File Offset: 0x0056E80C
	public void ReadEncyclopedia(EntityNodeClass node)
	{
		this.method_6(new EntityNodeClass[]
		{
			node
		});
		int newNodesCount = this.NewNodesCount;
		this.NewNodesCount = newNodesCount - 1;
	}

	// Token: 0x0600D412 RID: 54290 RVA: 0x0057063C File Offset: 0x0056E83C
	public void ReadWholeEncyclopedia()
	{
		this.method_6(this.StructuredKnownItems.Values.Flatten(new Func<EntityNodeClass, IEnumerable<EntityNodeClass>>(HandbookClass.Class2519.class2519_0.method_21)).Where(new Func<EntityNodeClass, bool>(HandbookClass.Class2519.class2519_0.method_22)).Where(new Func<EntityNodeClass, bool>(HandbookClass.Class2519.class2519_0.method_23)).ToArray<EntityNodeClass>());
		this.NewNodesCount = 0;
	}

	// Token: 0x0600D413 RID: 54291 RVA: 0x005706D4 File Offset: 0x0056E8D4
	public void method_6(EntityNodeClass[] nodes)
	{
		List<string> list = new List<string>();
		foreach (EntityNodeClass entityNodeClass in nodes)
		{
			if (!entityNodeClass.New)
			{
				return;
			}
			entityNodeClass.SetViewedStatus();
			list.Add(entityNodeClass.Data.Id);
		}
		this.IBackEndSession.ReadEncyclopedia(list.ToArray(), new Callback(HandbookClass.Class2519.class2519_0.method_24));
	}

	// Token: 0x0600D414 RID: 54292 RVA: 0x0057074C File Offset: 0x0056E94C
	public static int smethod_3(Dictionary<string, EntityNodeClass> childrenDict)
	{
		int num = 0;
		if (childrenDict.Any<KeyValuePair<string, EntityNodeClass>>())
		{
			num += childrenDict.Sum(new Func<KeyValuePair<string, EntityNodeClass>, int>(HandbookClass.Class2519.class2519_0.method_25));
		}
		return num;
	}

	// Token: 0x0600D415 RID: 54293 RVA: 0x0057078C File Offset: 0x0056E98C
	public override bool IsCategory(string testId)
	{
		HandbookClass.Class2523 @class = new HandbookClass.Class2523();
		@class.testId = testId;
		return this.Categories.Any(new Func<HandbookData, bool>(@class.method_0));
	}

	// Token: 0x17002445 RID: 9285
	[CanBeNull]
	public EntityNodeClass this[string id]
	{
		get
		{
			return this.StructuredItems[id];
		}
	}

	// Token: 0x0600D417 RID: 54295 RVA: 0x005707C0 File Offset: 0x0056E9C0
	public double GetBasePrice(MongoID itemId)
	{
		EntityNodeClass entityNodeClass = this.StructuredItems[itemId];
		if (entityNodeClass == null)
		{
			Debug.LogError(string.Format("node for item id: {0} is null", itemId));
			return 0.0;
		}
		return (double)entityNodeClass.Data.Price;
	}

	// Token: 0x0400A3AF RID: 41903
	public const string HANDBOOK_FILES_FOLDER = "/files/handbook/";

	// Token: 0x0400A3B0 RID: 41904
	public const string BUILD_CATEGORY_ID = "Builds";

	// Token: 0x0400A3B1 RID: 41905
	public const string WISHLIST_CATEGORY_ID = "Wishlist";

	// Token: 0x0400A3B2 RID: 41906
	public const string WEAPON_MODS_CATEGORY_ID = "5b5f71a686f77447ed5636ab";

	// Token: 0x0400A3B3 RID: 41907
	[NonSerialized]
	public const string String_0 = "5b5f78dc86f77409407a7f8e";

	// Token: 0x0400A3B4 RID: 41908
	[CompilerGenerated]
	[NonSerialized]
	public GClass1625 Gclass1625_0;

	// Token: 0x0400A3B5 RID: 41909
	[CompilerGenerated]
	[NonSerialized]
	public EntityNodeClass EntityNodeClass;

	// Token: 0x0400A3B6 RID: 41910
	[CompilerGenerated]
	[NonSerialized]
	public GClass1625 Gclass1625_1;

	// Token: 0x0400A3B7 RID: 41911
	[CompilerGenerated]
	[NonSerialized]
	public GClass1625 Gclass1625_2;

	// Token: 0x0400A3B8 RID: 41912
	[CompilerGenerated]
	[NonSerialized]
	public GClass1625 Gclass1625_3;

	// Token: 0x0400A3B9 RID: 41913
	public readonly HandbookData[] Categories;

	// Token: 0x0400A3BA RID: 41914
	public readonly HandbookData[] Items;

	// Token: 0x0400A3BB RID: 41915
	[NonSerialized]
	public IBackEndSession IBackEndSession;

	// Token: 0x0400A3BC RID: 41916
	[NonSerialized]
	public Dictionary<MongoID, bool> Dictionary_0;

	// Token: 0x0400A3BD RID: 41917
	[NonSerialized]
	public List<MongoID> List_0;

	// Token: 0x0400A3BE RID: 41918
	[NonSerialized]
	public static string String_1 = "6564b96a189fe36f356d177c";

	// Token: 0x0400A3BF RID: 41919
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400A3C0 RID: 41920
	[NonSerialized]
	public Dictionary<string, EntityNodeClass> Dictionary_1;

	// Token: 0x0400A3C1 RID: 41921
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x02003244 RID: 12868
	[CompilerGenerated]
	[Serializable]
	public class Class2519
	{
		// Token: 0x060143EE RID: 82926 RVA: 0x002543A8 File Offset: 0x002525A8
		public EWishlistGroup method_0(EWishlistGroup k)
		{
			return k;
		}

		// Token: 0x060143EF RID: 82927 RVA: 0x002543AB File Offset: 0x002525AB
		public HandbookData method_1(HandbookData x)
		{
			return x.Clone();
		}

		// Token: 0x060143F0 RID: 82928 RVA: 0x002543B3 File Offset: 0x002525B3
		public bool method_2(HandbookData x)
		{
			return x.ParentId == "5b5f78dc86f77409407a7f8e";
		}

		// Token: 0x060143F1 RID: 82929 RVA: 0x002543C5 File Offset: 0x002525C5
		public string method_3(HandbookData x)
		{
			return x.Id;
		}

		// Token: 0x060143F2 RID: 82930 RVA: 0x002543CD File Offset: 0x002525CD
		public HandbookData method_4(HandbookData x)
		{
			return x.CloneAsCategory();
		}

		// Token: 0x060143F3 RID: 82931 RVA: 0x002543D5 File Offset: 0x002525D5
		public bool method_5(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x060143F4 RID: 82932 RVA: 0x002543E6 File Offset: 0x002525E6
		public string method_6(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Key;
		}

		// Token: 0x060143F5 RID: 82933 RVA: 0x002543EF File Offset: 0x002525EF
		public EntityNodeClass method_7(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value;
		}

		// Token: 0x060143F6 RID: 82934 RVA: 0x002543F8 File Offset: 0x002525F8
		public bool method_8(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x060143F7 RID: 82935 RVA: 0x00254409 File Offset: 0x00252609
		public string method_9(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Key;
		}

		// Token: 0x060143F8 RID: 82936 RVA: 0x00254412 File Offset: 0x00252612
		public EntityNodeClass method_10(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value;
		}

		// Token: 0x060143F9 RID: 82937 RVA: 0x0025441B File Offset: 0x0025261B
		public bool method_11(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x060143FA RID: 82938 RVA: 0x0025442C File Offset: 0x0025262C
		public string method_12(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Key;
		}

		// Token: 0x060143FB RID: 82939 RVA: 0x00254435 File Offset: 0x00252635
		public EntityNodeClass method_13(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value;
		}

		// Token: 0x060143FC RID: 82940 RVA: 0x0025443E File Offset: 0x0025263E
		public bool method_14(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value.Parent == null;
		}

		// Token: 0x060143FD RID: 82941 RVA: 0x0025444F File Offset: 0x0025264F
		public string method_15(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Key;
		}

		// Token: 0x060143FE RID: 82942 RVA: 0x00254458 File Offset: 0x00252658
		public EntityNodeClass method_16(KeyValuePair<string, EntityNodeClass> x)
		{
			return x.Value;
		}

		// Token: 0x060143FF RID: 82943 RVA: 0x00254461 File Offset: 0x00252661
		public EntityNodeClass method_17(HandbookData x)
		{
			return new EntityNodeClass
			{
				Data = x.Clone()
			};
		}

		// Token: 0x06014400 RID: 82944 RVA: 0x00254474 File Offset: 0x00252674
		public string method_18(EntityNodeClass x)
		{
			return x.Data.Id;
		}

		// Token: 0x06014401 RID: 82945 RVA: 0x00254481 File Offset: 0x00252681
		public IEnumerable<EntityNodeClass> method_19(EntityNodeClass x)
		{
			return x.Children;
		}

		// Token: 0x06014402 RID: 82946 RVA: 0x00254489 File Offset: 0x00252689
		public bool method_20(EntityNodeClass y)
		{
			return y.New;
		}

		// Token: 0x06014403 RID: 82947 RVA: 0x00254491 File Offset: 0x00252691
		public IEnumerable<EntityNodeClass> method_21(EntityNodeClass x)
		{
			return x.Children;
		}

		// Token: 0x06014404 RID: 82948 RVA: 0x00254499 File Offset: 0x00252699
		public bool method_22(EntityNodeClass x)
		{
			return x.New;
		}

		// Token: 0x06014405 RID: 82949 RVA: 0x002544A1 File Offset: 0x002526A1
		public bool method_23(EntityNodeClass x)
		{
			return x.Data.Type == ENodeType.Item;
		}

		// Token: 0x06014406 RID: 82950 RVA: 0x002544B1 File Offset: 0x002526B1
		public void method_24(IResult result)
		{
		}

		// Token: 0x06014407 RID: 82951 RVA: 0x002544B3 File Offset: 0x002526B3
		public int method_25(KeyValuePair<string, EntityNodeClass> kvp)
		{
			if (kvp.Value.ChildrenDict.Count > 0)
			{
				return HandbookClass.smethod_3(kvp.Value.ChildrenDict);
			}
			if (kvp.Value.Data.Type != ENodeType.Item)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x04010E53 RID: 69203
		public static readonly HandbookClass.Class2519 class2519_0 = new HandbookClass.Class2519();

		// Token: 0x04010E54 RID: 69204
		public static Func<EWishlistGroup, EWishlistGroup> func_0;

		// Token: 0x04010E55 RID: 69205
		public static Func<HandbookData, HandbookData> func_1;

		// Token: 0x04010E56 RID: 69206
		public static Func<HandbookData, bool> func_2;

		// Token: 0x04010E57 RID: 69207
		public static Func<HandbookData, string> func_3;

		// Token: 0x04010E58 RID: 69208
		public static Func<HandbookData, HandbookData> func_4;

		// Token: 0x04010E59 RID: 69209
		public static Func<KeyValuePair<string, EntityNodeClass>, bool> func_5;

		// Token: 0x04010E5A RID: 69210
		public static Func<KeyValuePair<string, EntityNodeClass>, string> func_6;

		// Token: 0x04010E5B RID: 69211
		public static Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass> func_7;

		// Token: 0x04010E5C RID: 69212
		public static Func<KeyValuePair<string, EntityNodeClass>, bool> func_8;

		// Token: 0x04010E5D RID: 69213
		public static Func<KeyValuePair<string, EntityNodeClass>, string> func_9;

		// Token: 0x04010E5E RID: 69214
		public static Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass> func_10;

		// Token: 0x04010E5F RID: 69215
		public static Func<KeyValuePair<string, EntityNodeClass>, bool> func_11;

		// Token: 0x04010E60 RID: 69216
		public static Func<KeyValuePair<string, EntityNodeClass>, string> func_12;

		// Token: 0x04010E61 RID: 69217
		public static Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass> func_13;

		// Token: 0x04010E62 RID: 69218
		public static Func<KeyValuePair<string, EntityNodeClass>, bool> func_14;

		// Token: 0x04010E63 RID: 69219
		public static Func<KeyValuePair<string, EntityNodeClass>, string> func_15;

		// Token: 0x04010E64 RID: 69220
		public static Func<KeyValuePair<string, EntityNodeClass>, EntityNodeClass> func_16;

		// Token: 0x04010E65 RID: 69221
		public static Func<HandbookData, EntityNodeClass> func_17;

		// Token: 0x04010E66 RID: 69222
		public static Func<EntityNodeClass, string> func_18;

		// Token: 0x04010E67 RID: 69223
		public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_19;

		// Token: 0x04010E68 RID: 69224
		public static Func<EntityNodeClass, bool> func_20;

		// Token: 0x04010E69 RID: 69225
		public static Func<EntityNodeClass, IEnumerable<EntityNodeClass>> func_21;

		// Token: 0x04010E6A RID: 69226
		public static Func<EntityNodeClass, bool> func_22;

		// Token: 0x04010E6B RID: 69227
		public static Func<EntityNodeClass, bool> func_23;

		// Token: 0x04010E6C RID: 69228
		public static Callback callback_0;

		// Token: 0x04010E6D RID: 69229
		public static Func<KeyValuePair<string, EntityNodeClass>, int> func_24;
	}

	// Token: 0x02003245 RID: 12869
	[CompilerGenerated]
	public class Class2520
	{
		// Token: 0x06014409 RID: 82953 RVA: 0x002544FA File Offset: 0x002526FA
		public EntityNodeClass method_0(EWishlistGroup v)
		{
			return this.wlRoot.ChildrenDict[v.ToString()];
		}

		// Token: 0x04010E6E RID: 69230
		public EntityNodeClass wlRoot;
	}

	// Token: 0x02003246 RID: 12870
	[CompilerGenerated]
	public class Class2521
	{
		// Token: 0x0601440B RID: 82955 RVA: 0x00254521 File Offset: 0x00252721
		public bool method_0(HandbookData x)
		{
			return this.categoryIds.Contains(x.ParentId);
		}

		// Token: 0x04010E6F RID: 69231
		public IEnumerable<string> categoryIds;
	}

	// Token: 0x02003247 RID: 12871
	[CompilerGenerated]
	public class Class2522
	{
		// Token: 0x0601440D RID: 82957 RVA: 0x0025453C File Offset: 0x0025273C
		public bool method_0(EntityNodeClass x)
		{
			return !this.onlyKnown || this.HandbookClass.method_4(x.Data);
		}

		// Token: 0x04010E70 RID: 69232
		public bool onlyKnown;

		// Token: 0x04010E71 RID: 69233
		public HandbookClass HandbookClass;
	}

	// Token: 0x02003248 RID: 12872
	[CompilerGenerated]
	public class Class2523
	{
		// Token: 0x0601440F RID: 82959 RVA: 0x00254561 File Offset: 0x00252761
		public bool method_0(HandbookData category)
		{
			return category.Id.Equals(this.testId, StringComparison.InvariantCultureIgnoreCase);
		}

		// Token: 0x04010E72 RID: 69234
		public string testId;
	}
}
