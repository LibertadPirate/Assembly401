using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Hideout;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x020013AE RID: 5038
public class GClass2421
{
	// Token: 0x1400025B RID: 603
	// (add) Token: 0x0600A104 RID: 41220 RVA: 0x004E35C4 File Offset: 0x004E17C4
	// (remove) Token: 0x0600A105 RID: 41221 RVA: 0x004E35FC File Offset: 0x004E17FC
	public event Action<bool> ItemSelectionInProcessAction
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170017C4 RID: 6084
	// (get) Token: 0x0600A106 RID: 41222 RVA: 0x001E327C File Offset: 0x001E147C
	// (set) Token: 0x0600A107 RID: 41223 RVA: 0x001E3284 File Offset: 0x001E1484
	public HideoutCustomizationIcons Icons { get; set; }

	// Token: 0x1400025C RID: 604
	// (add) Token: 0x0600A108 RID: 41224 RVA: 0x004E3634 File Offset: 0x004E1834
	// (remove) Token: 0x0600A109 RID: 41225 RVA: 0x004E366C File Offset: 0x004E186C
	public event Action<Dictionary<EHideoutCustomizationType, GClass3679>> CustomizationChangedAction
	{
		[CompilerGenerated]
		add
		{
			Action<Dictionary<EHideoutCustomizationType, GClass3679>> action = this.action_1;
			Action<Dictionary<EHideoutCustomizationType, GClass3679>> action2;
			do
			{
				action2 = action;
				Action<Dictionary<EHideoutCustomizationType, GClass3679>> value2 = (Action<Dictionary<EHideoutCustomizationType, GClass3679>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Dictionary<EHideoutCustomizationType, GClass3679>>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Dictionary<EHideoutCustomizationType, GClass3679>> action = this.action_1;
			Action<Dictionary<EHideoutCustomizationType, GClass3679>> action2;
			do
			{
				action2 = action;
				Action<Dictionary<EHideoutCustomizationType, GClass3679>> value2 = (Action<Dictionary<EHideoutCustomizationType, GClass3679>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Dictionary<EHideoutCustomizationType, GClass3679>>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600A10A RID: 41226 RVA: 0x004E36A4 File Offset: 0x004E18A4
	public GClass2421(HideoutCustomizationOffersCollection offersCollection, CompoundItem hideoutCustomizationStash, InventoryController inventoryController, Profile profile, QuestBookClass questBook, ISession session)
	{
		this.ISession = session;
		this.HideoutCustomizationOffersCollection_0 = offersCollection;
		this.CompoundItem_0 = hideoutCustomizationStash;
		this.InventoryController_0 = inventoryController;
		GClass1637 gclass = new GClass1637(offersCollection.AllOffers, profile.Id, profile.Side);
		gclass.LoadAll();
		GClass4028 gclass2 = new GClass4028(profile, inventoryController, questBook, this.ISession);
		foreach (HideoutCustomizationOffer conditional in gclass)
		{
			gclass2.ManageConditionsConnections(conditional);
		}
		this.TestOffersConditions();
		this.Icons = Resources.Load<HideoutCustomizationIcons>("UI/Hideout/HideoutCustomizationIcons");
		this.AvailableCustomizations = Singleton<CustomizationSolverClass>.Instance.GetAvailableHideoutCustomizationItems();
		this.Ienumerable_0 = Singleton<CustomizationSolverClass>.Instance.HideoutCustomizationItems;
	}

	// Token: 0x0600A10B RID: 41227 RVA: 0x001E328D File Offset: 0x001E148D
	public void Init(HideoutCustomizationItemsInstaller customizationItemsInstaller)
	{
		this.HideoutCustomizationItemsInstaller_0 = customizationItemsInstaller;
		this.HideoutAreaStashController_0 = new HideoutAreaStashController();
		this.HideoutAreaStashController_0.Init(null, this.InventoryController_0, this.CompoundItem_0, 0f, this.HideoutCustomizationItemsInstaller_0.SlotsSpawnPoints, null);
	}

	// Token: 0x0600A10C RID: 41228 RVA: 0x004E3788 File Offset: 0x004E1988
	public Task method_0()
	{
		GClass2421.Struct622 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2421_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct622>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A10D RID: 41229 RVA: 0x004E37CC File Offset: 0x004E19CC
	public Task InstallCustomization(Dictionary<EHideoutCustomizationType, MongoID?> customizationPack, CompoundItem stash)
	{
		GClass2421.Struct621 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2421_0 = this;
		@struct.customizationPack = customizationPack;
		@struct.stash = stash;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct621>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A10E RID: 41230 RVA: 0x004E3820 File Offset: 0x004E1A20
	public void method_1(MongoID itemId, EHideoutCustomizationType customizationType)
	{
		GClass2421.Class1897 @class = new GClass2421.Class1897();
		@class.itemId = itemId;
		GClass3679 gclass = Singleton<CustomizationSolverClass>.Instance.HideoutCustomizationItems.FirstOrDefault(new Func<GClass3679, bool>(@class.method_0));
		if (gclass != null)
		{
			this.method_2(gclass.Prefab, customizationType);
			Action<Dictionary<EHideoutCustomizationType, GClass3679>> action = this.action_1;
			if (action != null)
			{
				action(new Dictionary<EHideoutCustomizationType, GClass3679>
				{
					{
						customizationType,
						gclass
					}
				});
			}
			StaticDeferredDecalRenderer instance = StaticDeferredDecalRenderer.Instance;
			if (instance == null)
			{
				return;
			}
			instance.UpdateInstancesBuffers();
		}
	}

	// Token: 0x0600A10F RID: 41231 RVA: 0x004E3894 File Offset: 0x004E1A94
	public void method_2(ResourceKey resourceKey, EHideoutCustomizationType customizationType)
	{
		if (customizationType == EHideoutCustomizationType.ShootingRangeMark)
		{
			string text = resourceKey.ToAssetName();
			Texture paperTargetTexture;
			if (text != null && this.Icons.ShootingRangeMarkTextures.TryGetValue(text, out paperTargetTexture))
			{
				this.HideoutCustomizationItemsInstaller_0.SetPaperTargetTexture(paperTargetTexture);
				return;
			}
			Debug.LogError(string.Format("Can't find texture for paper target with id: {0}", resourceKey));
			return;
		}
		else
		{
			StashItemModel stashItemModel = Singleton<IEasyAssets>.Instance.InstantiateAsset(resourceKey, null);
			if (stashItemModel != null)
			{
				this.HideoutCustomizationItemsInstaller_0.SetItem(customizationType, stashItemModel);
				return;
			}
			Debug.LogError(string.Format("Could not instantiate prefab with path: {0}", resourceKey));
			return;
		}
	}

	// Token: 0x0600A110 RID: 41232 RVA: 0x004E3918 File Offset: 0x004E1B18
	public void InstallCustomization(HideoutCustomizationOffer offer)
	{
		GClass2421.Class1898 @class = new GClass2421.Class1898();
		@class.gclass2421_0 = this;
		@class.globalOffer = (offer as HideoutCustomizationGlobalOffer);
		if (@class.globalOffer != null)
		{
			this.method_1(@class.globalOffer.ItemId, @class.globalOffer.Type);
			@class.lastSelected = this.Dictionary_0[@class.globalOffer.Type];
			MongoID? lastSelected = @class.lastSelected;
			MongoID itemId = @class.globalOffer.ItemId;
			if (lastSelected != null && (lastSelected == null || lastSelected.GetValueOrDefault() == itemId))
			{
				return;
			}
			this.Dictionary_0[@class.globalOffer.Type] = new MongoID?(@class.globalOffer.ItemId);
			this.ISession.SetHideoutCustomizationItem(offer.Id, new Callback(@class.method_0));
		}
	}

	// Token: 0x0600A111 RID: 41233 RVA: 0x001E32CA File Offset: 0x001E14CA
	public void method_3(IResult result, EHideoutCustomizationType customizationType, MongoID? lastSelected)
	{
		if (result.Failed)
		{
			if (lastSelected == null)
			{
				return;
			}
			this.Dictionary_0[customizationType] = lastSelected;
			this.method_1(lastSelected.Value, customizationType);
		}
	}

	// Token: 0x0600A112 RID: 41234 RVA: 0x004E3A04 File Offset: 0x004E1C04
	public string method_4(EHideoutCustomizationType customizationType, out MongoID? itemId)
	{
		GClass2421.Class1899 @class = new GClass2421.Class1899();
		@class.foundItemId = this.GetSelectedCustomizationItemId(customizationType);
		bool flag = this.HideoutCustomizationOffersCollection_0.GlobalOffers.Any(new Func<HideoutCustomizationGlobalOffer, bool>(@class.method_0));
		string text = this.method_9(@class.foundItemId, customizationType == EHideoutCustomizationType.ShootingRangeMark);
		itemId = @class.foundItemId;
		if (!text.IsNullOrEmpty() && flag)
		{
			return text;
		}
		switch (customizationType)
		{
		case EHideoutCustomizationType.Floor:
			text = "assets/content/location_objects/00_hideout/prefabs/customization/floors/floor_default.bundle";
			itemId = "6758443ff94a97cbbe096f18";
			this.Dictionary_0[customizationType] = "6758443ff94a97cbbe096f18";
			return text;
		case EHideoutCustomizationType.Wall:
			text = "assets/content/location_objects/00_hideout/prefabs/customization/walls/wall_default.bundle";
			itemId = "675844bdf94a97cbbe096f1a";
			this.Dictionary_0[customizationType] = "675844bdf94a97cbbe096f1a";
			return text;
		case EHideoutCustomizationType.Ceiling:
			text = "assets/content/location_objects/00_hideout/prefabs/customization/ceilings/ceiling_default.bundle";
			itemId = "673b3f977038192ee006aa09";
			this.Dictionary_0[customizationType] = "673b3f977038192ee006aa09";
			return text;
		case EHideoutCustomizationType.ShootingRangeMark:
			text = "TargetDefault";
			itemId = "67585d416c72998cf60ed85a";
			this.Dictionary_0[customizationType] = "67585d416c72998cf60ed85a";
			return text;
		}
		throw new ArgumentOutOfRangeException("customizationType", customizationType, null);
	}

	// Token: 0x0600A113 RID: 41235 RVA: 0x004E3B58 File Offset: 0x004E1D58
	public void TestOffersConditions()
	{
		foreach (HideoutCustomizationOffer hideoutCustomizationOffer in this.HideoutCustomizationOffersCollection_0.AllOffers)
		{
			hideoutCustomizationOffer.CheckForStatusChange(false, false);
		}
	}

	// Token: 0x0600A114 RID: 41236 RVA: 0x004E3BB0 File Offset: 0x004E1DB0
	public HideoutCustomizationItemModelSpawnPoint GetSpawnPoint(string id)
	{
		GClass2421.Class1900 @class = new GClass2421.Class1900();
		@class.id = id;
		KeyValuePair<string, HideoutCustomizationItemModelSpawnPoint> keyValuePair = this.HideoutCustomizationItemsInstaller_0.AllCustomizationPoints.FirstOrDefault(new Func<KeyValuePair<string, HideoutCustomizationItemModelSpawnPoint>, bool>(@class.method_0));
		if (keyValuePair.Value != null)
		{
			return keyValuePair.Value;
		}
		Debug.LogError("Could not find spawn point with id: " + @class.id);
		return null;
	}

	// Token: 0x0600A115 RID: 41237 RVA: 0x004E3C14 File Offset: 0x004E1E14
	public IEnumerable<HideoutCustomizationSlotOffer> GetSlotOffers(EHideoutCustomizationType customizationType)
	{
		GClass2421.Class1901 @class = new GClass2421.Class1901();
		@class.customizationType = customizationType;
		return this.HideoutCustomizationOffersCollection_0.SlotsOffers.Where(new Func<HideoutCustomizationSlotOffer, bool>(@class.method_0));
	}

	// Token: 0x0600A116 RID: 41238 RVA: 0x004E3C4C File Offset: 0x004E1E4C
	public IEnumerable<HideoutCustomizationGlobalOffer> GetGlobalOffers(EHideoutCustomizationType customizationType)
	{
		GClass2421.Class1902 @class = new GClass2421.Class1902();
		@class.customizationType = customizationType;
		return this.HideoutCustomizationOffersCollection_0.GlobalOffers.Where(new Func<HideoutCustomizationGlobalOffer, bool>(@class.method_0));
	}

	// Token: 0x0600A117 RID: 41239 RVA: 0x004E3C84 File Offset: 0x004E1E84
	public void OnSlotItemSelectionChanged(ItemAddress toAddress, Item selectedItem)
	{
		if (selectedItem == null)
		{
			return;
		}
		GStruct154<GClass3411> value = InteractionsHandlerClass.Move(selectedItem, toAddress, this.InventoryController_0, true);
		if (value.Succeeded)
		{
			this.InventoryController_0.TryRunNetworkTransaction(value, new Callback(this.method_6));
		}
	}

	// Token: 0x0600A118 RID: 41240 RVA: 0x004E3CCC File Offset: 0x004E1ECC
	public bool CanSelect(Item item)
	{
		if (!this.Bool_0)
		{
			return false;
		}
		if (item == null)
		{
			return true;
		}
		ItemAddress itemAddress;
		if (!this.InventoryController_0.Inventory.Stash.Grid.TryFindLocationForItem(item, out itemAddress))
		{
			if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("no_free_space_title".Localized(null), "no_free_space_message".Localized(null), null);
			}
			return false;
		}
		IEnumerable<StashItemClass> targets = this.InventoryController_0.Inventory.Stash.ToEnumerable<StashItemClass>();
		GStruct154<GInterface424> gstruct = InteractionsHandlerClass.QuickFindAppropriatePlace(item, this.InventoryController_0, targets, InteractionsHandlerClass.EMoveItemOrder.MoveToAnotherSide, true);
		if (!gstruct.Failed && this.InventoryController_0.CanExecute(gstruct.Value))
		{
			this.method_5(gstruct, item).HandleExceptions();
			return true;
		}
		GClass2421.smethod_0(item, gstruct);
		return false;
	}

	// Token: 0x0600A119 RID: 41241 RVA: 0x004E3D8C File Offset: 0x004E1F8C
	public static void smethod_0(Item item, GStruct154<GInterface424> quickFindResult)
	{
		InventoryError inventoryError = quickFindResult.Error as InventoryError;
		string text = (inventoryError != null) ? inventoryError.GetLocalizedDescription() : quickFindResult.Error.ToString();
		Debug.LogWarningFormat("Cannot put {0}, {1}", new object[]
		{
			item,
			text
		});
		NotificationManagerClass.DisplayWarningNotification(text.Localized(null), ENotificationDurationType.Default);
	}

	// Token: 0x0600A11A RID: 41242 RVA: 0x004E3DE4 File Offset: 0x004E1FE4
	public Task method_5(GStruct154<GInterface424> quickFindResult, Item item)
	{
		GClass2421.Struct625 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2421_0 = this;
		@struct.quickFindResult = quickFindResult;
		@struct.item = item;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct625>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A11B RID: 41243 RVA: 0x001E32F9 File Offset: 0x001E14F9
	public void method_6(IResult result)
	{
		if (result.Failed)
		{
			Debug.LogError(result.Error);
		}
	}

	// Token: 0x0600A11C RID: 41244 RVA: 0x001E330E File Offset: 0x001E150E
	public MongoID? GetSelectedCustomizationItemId(EHideoutCustomizationType customizationType)
	{
		return this.Dictionary_0.GetValueOrDefault(customizationType);
	}

	// Token: 0x0600A11D RID: 41245 RVA: 0x001E331C File Offset: 0x001E151C
	public Slot[] GetStashSlots()
	{
		return this.CompoundItem_0.Slots;
	}

	// Token: 0x0600A11E RID: 41246 RVA: 0x004E3E38 File Offset: 0x004E2038
	public Dictionary<EHideoutCustomizationType, GClass3679> GetInstalledItemsPack()
	{
		Dictionary<EHideoutCustomizationType, GClass3679> dictionary = new Dictionary<EHideoutCustomizationType, GClass3679>();
		using (Dictionary<EHideoutCustomizationType, MongoID?>.Enumerator enumerator = this.Dictionary_0.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass2421.Class1903 @class = new GClass2421.Class1903();
				KeyValuePair<EHideoutCustomizationType, MongoID?> keyValuePair = enumerator.Current;
				EHideoutCustomizationType ehideoutCustomizationType;
				MongoID? itemId;
				keyValuePair.Deconstruct(out ehideoutCustomizationType, out itemId);
				EHideoutCustomizationType key = ehideoutCustomizationType;
				@class.itemId = itemId;
				GClass3679 gclass = this.Ienumerable_0.FirstOrDefault(new Func<GClass3679, bool>(@class.method_0));
				if (gclass != null)
				{
					dictionary.Add(key, gclass);
				}
			}
		}
		return dictionary;
	}

	// Token: 0x0600A11F RID: 41247 RVA: 0x004E3ED0 File Offset: 0x004E20D0
	public List<string> method_7()
	{
		List<string> list = new List<string>
		{
			"assets/content/location_objects/00_hideout/prefabs/customization/walls/wall_default.bundle",
			"assets/content/location_objects/00_hideout/prefabs/customization/floors/floor_default.bundle",
			"assets/content/location_objects/00_hideout/prefabs/customization/ceilings/ceiling_default.bundle"
		};
		foreach (HideoutCustomizationGlobalOffer hideoutCustomizationGlobalOffer in this.HideoutCustomizationOffersCollection_0.GlobalOffers)
		{
			if (hideoutCustomizationGlobalOffer.Type != EHideoutCustomizationType.ShootingRangeMark)
			{
				string text = this.method_9(new MongoID?(hideoutCustomizationGlobalOffer.ItemId), false);
				if (!text.IsNullOrEmpty())
				{
					list.Add(text);
				}
			}
		}
		return list;
	}

	// Token: 0x0600A120 RID: 41248 RVA: 0x004E3F54 File Offset: 0x004E2154
	public Task method_8()
	{
		GClass2421.Struct620 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2421_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct620>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A121 RID: 41249 RVA: 0x004E3F98 File Offset: 0x004E2198
	public string method_9(MongoID? itemId, bool onlyAssetName = false)
	{
		GClass2421.Class1904 @class = new GClass2421.Class1904();
		@class.itemId = itemId;
		GClass3679 gclass = this.Ienumerable_0.FirstOrDefault(new Func<GClass3679, bool>(@class.method_0));
		if (gclass == null)
		{
			Debug.LogError(string.Format("Could not find customization item with id: {0}", @class.itemId));
			return null;
		}
		if (!onlyAssetName)
		{
			return gclass.Prefab.path;
		}
		return gclass.Prefab.rcid;
	}

	// Token: 0x0600A122 RID: 41250 RVA: 0x004E4004 File Offset: 0x004E2204
	public Task LoadAllBundles(Action callback)
	{
		GClass2421.Struct623 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2421_0 = this;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct623>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A123 RID: 41251 RVA: 0x004E4050 File Offset: 0x004E2250
	public Task<DependencyGraphClass<IEasyBundle>.GClass1661> method_10(IEnumerable<string> bundleKeys)
	{
		GClass2421.Struct624 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<DependencyGraphClass<IEasyBundle>.GClass1661>.Create();
		@struct.bundleKeys = bundleKeys;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct624>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A124 RID: 41252 RVA: 0x004E4094 File Offset: 0x004E2294
	public Task Clear()
	{
		GClass2421.Struct619 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.gclass2421_0 = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass2421.Struct619>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x04008365 RID: 33637
	[NonSerialized]
	public const string String_0 = "6758443ff94a97cbbe096f18";

	// Token: 0x04008366 RID: 33638
	[NonSerialized]
	public const string String_1 = "675844bdf94a97cbbe096f1a";

	// Token: 0x04008367 RID: 33639
	[NonSerialized]
	public const string String_2 = "673b3f977038192ee006aa09";

	// Token: 0x04008368 RID: 33640
	[NonSerialized]
	public const string String_3 = "67585d416c72998cf60ed85a";

	// Token: 0x04008369 RID: 33641
	[NonSerialized]
	public const string String_4 = "no_free_space_title";

	// Token: 0x0400836A RID: 33642
	[NonSerialized]
	public const string String_5 = "no_free_space_message";

	// Token: 0x0400836B RID: 33643
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x0400836C RID: 33644
	[NonSerialized]
	public ISession ISession;

	// Token: 0x0400836D RID: 33645
	[NonSerialized]
	public HideoutAreaStashController HideoutAreaStashController_0;

	// Token: 0x0400836E RID: 33646
	[NonSerialized]
	public CompoundItem CompoundItem_0;

	// Token: 0x0400836F RID: 33647
	[NonSerialized]
	public DependencyGraphClass<IEasyBundle>.GClass1661 Gclass1661_0;

	// Token: 0x04008370 RID: 33648
	[NonSerialized]
	public DependencyGraphClass<IEasyBundle>.GClass1661 Gclass1661_1;

	// Token: 0x04008371 RID: 33649
	[NonSerialized]
	public HideoutCustomizationOffersCollection HideoutCustomizationOffersCollection_0;

	// Token: 0x04008372 RID: 33650
	[NonSerialized]
	public HideoutCustomizationItemsInstaller HideoutCustomizationItemsInstaller_0;

	// Token: 0x04008373 RID: 33651
	[NonSerialized]
	public GClass4028 Gclass4028_0;

	// Token: 0x04008374 RID: 33652
	[NonSerialized]
	public GClass1637 Gclass1637_0;

	// Token: 0x04008375 RID: 33653
	[NonSerialized]
	public Dictionary<EHideoutCustomizationType, MongoID?> Dictionary_0 = new Dictionary<EHideoutCustomizationType, MongoID?>();

	// Token: 0x04008376 RID: 33654
	[NonSerialized]
	public IEnumerable<GClass3679> Ienumerable_0;

	// Token: 0x04008377 RID: 33655
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x04008378 RID: 33656
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x04008379 RID: 33657
	public IEnumerable<GClass3679> AvailableCustomizations;

	// Token: 0x0400837A RID: 33658
	[CompilerGenerated]
	[NonSerialized]
	public HideoutCustomizationIcons HideoutCustomizationIcons_0;

	// Token: 0x0400837B RID: 33659
	[CompilerGenerated]
	private Action<Dictionary<EHideoutCustomizationType, GClass3679>> action_1;

	// Token: 0x02002D54 RID: 11604
	[CompilerGenerated]
	public class Class1897
	{
		// Token: 0x0601334E RID: 78670 RVA: 0x0024882E File Offset: 0x00246A2E
		public bool method_0(GClass3679 i)
		{
			return i.Id == this.itemId;
		}

		// Token: 0x0400FD54 RID: 64852
		public MongoID itemId;
	}

	// Token: 0x02002D55 RID: 11605
	[CompilerGenerated]
	public class Class1898
	{
		// Token: 0x06013350 RID: 78672 RVA: 0x00248849 File Offset: 0x00246A49
		public void method_0(IResult res)
		{
			this.gclass2421_0.method_3(res, this.globalOffer.Type, this.lastSelected);
		}

		// Token: 0x0400FD55 RID: 64853
		public GClass2421 gclass2421_0;

		// Token: 0x0400FD56 RID: 64854
		public HideoutCustomizationGlobalOffer globalOffer;

		// Token: 0x0400FD57 RID: 64855
		public MongoID? lastSelected;
	}

	// Token: 0x02002D56 RID: 11606
	[CompilerGenerated]
	public class Class1899
	{
		// Token: 0x06013352 RID: 78674 RVA: 0x006B9758 File Offset: 0x006B7958
		public bool method_0(HideoutCustomizationGlobalOffer offer)
		{
			return offer.ItemId == this.foundItemId;
		}

		// Token: 0x0400FD58 RID: 64856
		public MongoID? foundItemId;
	}

	// Token: 0x02002D57 RID: 11607
	[CompilerGenerated]
	public class Class1900
	{
		// Token: 0x06013354 RID: 78676 RVA: 0x00248878 File Offset: 0x00246A78
		public bool method_0(KeyValuePair<string, HideoutCustomizationItemModelSpawnPoint> p)
		{
			return p.Key == this.id;
		}

		// Token: 0x0400FD59 RID: 64857
		public string id;
	}

	// Token: 0x02002D58 RID: 11608
	[CompilerGenerated]
	public class Class1901
	{
		// Token: 0x06013356 RID: 78678 RVA: 0x00248894 File Offset: 0x00246A94
		public bool method_0(HideoutCustomizationSlotOffer o)
		{
			return o.Type == this.customizationType;
		}

		// Token: 0x0400FD5A RID: 64858
		public EHideoutCustomizationType customizationType;
	}

	// Token: 0x02002D59 RID: 11609
	[CompilerGenerated]
	public class Class1902
	{
		// Token: 0x06013358 RID: 78680 RVA: 0x002488AC File Offset: 0x00246AAC
		public bool method_0(HideoutCustomizationGlobalOffer o)
		{
			return o.Type == this.customizationType;
		}

		// Token: 0x0400FD5B RID: 64859
		public EHideoutCustomizationType customizationType;
	}

	// Token: 0x02002D5A RID: 11610
	[CompilerGenerated]
	public class Class1903
	{
		// Token: 0x0601335A RID: 78682 RVA: 0x006B978C File Offset: 0x006B798C
		public bool method_0(GClass3679 i)
		{
			return i.Id == this.itemId;
		}

		// Token: 0x0400FD5C RID: 64860
		public MongoID? itemId;
	}

	// Token: 0x02002D5B RID: 11611
	[CompilerGenerated]
	public class Class1904
	{
		// Token: 0x0601335C RID: 78684 RVA: 0x006B97C0 File Offset: 0x006B79C0
		public bool method_0(GClass3679 i)
		{
			return i.Id == this.itemId;
		}

		// Token: 0x0400FD5D RID: 64861
		public MongoID? itemId;
	}
}
