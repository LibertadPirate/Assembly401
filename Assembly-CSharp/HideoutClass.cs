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
using EFT.UI.Screens;
using JetBrains.Annotations;
using UI.Hideout;
using UnityEngine;

// Token: 0x020013B9 RID: 5049
public class HideoutClass : GInterface229
{
	// Token: 0x1400025D RID: 605
	// (add) Token: 0x0600A164 RID: 41316 RVA: 0x004E4850 File Offset: 0x004E2A50
	// (remove) Token: 0x0600A165 RID: 41317 RVA: 0x004E4888 File Offset: 0x004E2A88
	public event Action OnItemsChanged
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

	// Token: 0x1400025E RID: 606
	// (add) Token: 0x0600A166 RID: 41318 RVA: 0x004E48C0 File Offset: 0x004E2AC0
	// (remove) Token: 0x0600A167 RID: 41319 RVA: 0x004E48F8 File Offset: 0x004E2AF8
	public event Action<Item> OnItemChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Item> action = this.action_1;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item> action = this.action_1;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400025F RID: 607
	// (add) Token: 0x0600A168 RID: 41320 RVA: 0x004E4930 File Offset: 0x004E2B30
	// (remove) Token: 0x0600A169 RID: 41321 RVA: 0x004E4968 File Offset: 0x004E2B68
	public event Action OnAreaUpdated
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000260 RID: 608
	// (add) Token: 0x0600A16A RID: 41322 RVA: 0x004E49A0 File Offset: 0x004E2BA0
	// (remove) Token: 0x0600A16B RID: 41323 RVA: 0x004E49D8 File Offset: 0x004E2BD8
	public event Action<GClass2431, string> OnProducedItemsReceived
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2431, string> action = this.action_3;
			Action<GClass2431, string> action2;
			do
			{
				action2 = action;
				Action<GClass2431, string> value2 = (Action<GClass2431, string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431, string>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2431, string> action = this.action_3;
			Action<GClass2431, string> action2;
			do
			{
				action2 = action;
				Action<GClass2431, string> value2 = (Action<GClass2431, string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431, string>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000261 RID: 609
	// (add) Token: 0x0600A16C RID: 41324 RVA: 0x004E4A10 File Offset: 0x004E2C10
	// (remove) Token: 0x0600A16D RID: 41325 RVA: 0x004E4A48 File Offset: 0x004E2C48
	public event Action OnInited
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170017D5 RID: 6101
	// (get) Token: 0x0600A16E RID: 41326 RVA: 0x001E35B4 File Offset: 0x001E17B4
	public IEnumerable<Item> AllStashItems
	{
		get
		{
			return this.List_2;
		}
	}

	// Token: 0x170017D6 RID: 6102
	// (get) Token: 0x0600A16F RID: 41327 RVA: 0x001E35BC File Offset: 0x001E17BC
	// (set) Token: 0x0600A170 RID: 41328 RVA: 0x001E35C4 File Offset: 0x001E17C4
	public EnergyControllerClass EnergyController { get; set; }

	// Token: 0x170017D7 RID: 6103
	// (get) Token: 0x0600A171 RID: 41329 RVA: 0x001E35CD File Offset: 0x001E17CD
	// (set) Token: 0x0600A172 RID: 41330 RVA: 0x001E35D5 File Offset: 0x001E17D5
	public bool IsClientBusy { get; set; }

	// Token: 0x170017D8 RID: 6104
	// (get) Token: 0x0600A173 RID: 41331 RVA: 0x001E35DE File Offset: 0x001E17DE
	// (set) Token: 0x0600A174 RID: 41332 RVA: 0x001E35E6 File Offset: 0x001E17E6
	public GClass2443 ProductionSchemesCollection { get; set; }

	// Token: 0x170017D9 RID: 6105
	// (get) Token: 0x0600A175 RID: 41333 RVA: 0x001E35EF File Offset: 0x001E17EF
	// (set) Token: 0x0600A176 RID: 41334 RVA: 0x001E35F7 File Offset: 0x001E17F7
	public GClass2437 ProductionController { get; set; }

	// Token: 0x170017DA RID: 6106
	// (get) Token: 0x0600A177 RID: 41335 RVA: 0x001E3600 File Offset: 0x001E1800
	// (set) Token: 0x0600A178 RID: 41336 RVA: 0x001E3608 File Offset: 0x001E1808
	public ImprovementControllerClass ImprovementController { get; set; }

	// Token: 0x170017DB RID: 6107
	// (get) Token: 0x0600A179 RID: 41337 RVA: 0x001E3611 File Offset: 0x001E1811
	// (set) Token: 0x0600A17A RID: 41338 RVA: 0x001E3619 File Offset: 0x001E1819
	public HideoutSettingsClass Settings { get; set; }

	// Token: 0x170017DC RID: 6108
	// (get) Token: 0x0600A17B RID: 41339 RVA: 0x001E3622 File Offset: 0x001E1822
	public IEnumerable<GClass2440> FavoriteProductionSchemes
	{
		get
		{
			return this.HashSet_0;
		}
	}

	// Token: 0x170017DD RID: 6109
	// (get) Token: 0x0600A17C RID: 41340 RVA: 0x001E362A File Offset: 0x001E182A
	// (set) Token: 0x0600A17D RID: 41341 RVA: 0x001E3632 File Offset: 0x001E1832
	public GClass2204[] GClass2204_0 { get; set; }

	// Token: 0x170017DE RID: 6110
	// (get) Token: 0x0600A17E RID: 41342 RVA: 0x001E363B File Offset: 0x001E183B
	// (set) Token: 0x0600A17F RID: 41343 RVA: 0x001E3643 File Offset: 0x001E1843
	public AreaTemplate[] AreaTemplate_0 { get; set; }

	// Token: 0x170017DF RID: 6111
	// (get) Token: 0x0600A180 RID: 41344 RVA: 0x004E4A80 File Offset: 0x004E2C80
	public List<AreaData> AreaDatas
	{
		get
		{
			List<AreaData> result;
			if ((result = this.List_6) == null)
			{
				result = (this.List_6 = new List<AreaData>());
			}
			return result;
		}
	}

	// Token: 0x170017E0 RID: 6112
	// (get) Token: 0x0600A181 RID: 41345 RVA: 0x001E364C File Offset: 0x001E184C
	// (set) Token: 0x0600A182 RID: 41346 RVA: 0x001E3654 File Offset: 0x001E1854
	public GClass2421 CustomizationController { get; set; }

	// Token: 0x170017E1 RID: 6113
	// (get) Token: 0x0600A183 RID: 41347 RVA: 0x001E365D File Offset: 0x001E185D
	// (set) Token: 0x0600A184 RID: 41348 RVA: 0x001E3665 File Offset: 0x001E1865
	public EEventType[] Events
	{
		get
		{
			return this.EeventType_0;
		}
		set
		{
			this.EeventType_0 = value;
			GClass2452.SaveGlobalEvents(this.EeventType_0);
		}
	}

	// Token: 0x0600A185 RID: 41349 RVA: 0x004E4AA8 File Offset: 0x004E2CA8
	public Task Init(ISession session)
	{
		HideoutClass.Struct635 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.session = session;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct635>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A186 RID: 41350 RVA: 0x004E4AF4 File Offset: 0x004E2CF4
	public Task method_0()
	{
		HideoutClass.Struct630 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct630>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A187 RID: 41351 RVA: 0x004E4B38 File Offset: 0x004E2D38
	public Task method_1()
	{
		HideoutClass.Struct629 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct629>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A188 RID: 41352 RVA: 0x004E4B7C File Offset: 0x004E2D7C
	public Task method_2()
	{
		HideoutClass.Struct632 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct632>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A189 RID: 41353 RVA: 0x004E4BC0 File Offset: 0x004E2DC0
	public Task method_3()
	{
		HideoutClass.Struct631 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct631>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A18A RID: 41354 RVA: 0x004E4C04 File Offset: 0x004E2E04
	public Task method_4()
	{
		HideoutClass.Struct634 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct634>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A18B RID: 41355 RVA: 0x004E4C48 File Offset: 0x004E2E48
	public void method_5()
	{
		this.Bool_1 = false;
		this.List_1.Clear();
		foreach (AreaData areaData in this.AreaDatas)
		{
			areaData.ReleaseSubscriptions();
		}
		this.HashSet_0.Clear();
		foreach (GClass2440 gclass in this.ProductionSchemesCollection.ProductionSchemes)
		{
			gclass.OnAddToFavorite -= this.method_38;
			gclass.OnRemoveFromFavorite -= this.method_39;
		}
		if (Singleton<EnergyControllerClass>.Instantiated)
		{
			EnergyControllerClass instance = Singleton<EnergyControllerClass>.Instance;
			instance.OnEnergyGenerationChanged -= this.ProductionController.EnergySupplyChanged;
			instance.OnEnergyGenerationChanged -= this.method_20;
			instance.Dispose();
			Singleton<EnergyControllerClass>.Release(instance);
		}
	}

	// Token: 0x0600A18C RID: 41356 RVA: 0x001E3679 File Offset: 0x001E1879
	public void UpdateProduction(Dictionary<string, HideoutProductionsDataClass> productionDataChanges)
	{
		if (productionDataChanges != null && productionDataChanges.Count != 0)
		{
			this.ProductionController.UpdateProductions(productionDataChanges);
			return;
		}
	}

	// Token: 0x0600A18D RID: 41357 RVA: 0x001E3693 File Offset: 0x001E1893
	public void UpdateImprovements(Dictionary<string, HideoutImprovementsDataClass> improvements)
	{
		if (improvements != null && improvements.Count != 0)
		{
			this.ImprovementController.UpdateImprovementDataset(improvements);
			return;
		}
	}

	// Token: 0x0600A18E RID: 41358 RVA: 0x004E4D38 File Offset: 0x004E2F38
	public Task SetHideoutData(GClass2212 hideoutData, bool updateVisual)
	{
		HideoutClass.Struct638 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.hideoutData = hideoutData;
		@struct.updateVisual = updateVisual;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct638>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A18F RID: 41359 RVA: 0x004E4D8C File Offset: 0x004E2F8C
	public void method_6(GClass2204 areaInfo, AreaData areaData)
	{
		HideoutClass.Class1910 @class = new HideoutClass.Class1910();
		@class.areaInfo = areaInfo;
		GClass2204 gclass = this.ISession.Profile.Hideout.Areas.FirstOrDefault(new Func<GClass2204, bool>(@class.method_0));
		if (gclass != null)
		{
			gclass.Constructing = (areaData.CurrentStage.ActionReady || areaData.CurrentStage.ActionGoing);
			DateTime startTime = areaData.CurrentStage.StartTime;
			float data = areaData.NextStage.ConstructionTime.Data;
			int value = (int)startTime.AddSeconds((double)data).ToUnixTime();
			gclass.CompleteTime = new int?(value);
		}
	}

	// Token: 0x0600A190 RID: 41360 RVA: 0x004E4E2C File Offset: 0x004E302C
	public void SetInventoryController(InventoryController inventoryController, HealthControllerClass healthController, LocalQuestControllerClass questController, AbstractAchievementControllerClass achievementsController, AbstractPrestigeControllerClass prestigeController, GClass3617 dialogController)
	{
		HideoutClass.Class1911 @class = new HideoutClass.Class1911();
		@class.inventoryController = inventoryController;
		@class.HideoutClass = this;
		this.CompositeDisposableClass.Dispose();
		this.HideoutSeedDataStruct = this.ISession.Profile.Hideout.Seed;
		@class.profile = this.ISession.Profile;
		this.method_13();
		this.InventoryController_0 = @class.inventoryController;
		this.HealthControllerClass = healthController;
		this.Gclass4005_0 = questController;
		this.AbstractAchievementControllerClass = achievementsController;
		this.AbstractPrestigeControllerClass = prestigeController;
		this.Gclass3617_0 = dialogController;
		@class.profile.Skills.OnSkillLevelChanged += this.method_10;
		@class.profile.OnTraderLoyaltyChanged += this.method_11;
		@class.inventoryController.AddItemEvent += this.method_26;
		@class.inventoryController.RemoveItemEvent += this.method_27;
		@class.inventoryController.RefreshItemEvent += this.method_28;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_0));
		this.ProductionController = new GClass2437(this.Settings.generatorSpeedWithoutFuel);
		this.List_1.Add(this.ProductionController);
		this.ImprovementController = new ImprovementControllerClass();
		this.List_1.Add(this.ImprovementController);
		@class.energyController = new EnergyControllerClass();
		this.EnergyController = @class.energyController;
		Singleton<EnergyControllerClass>.Create(this.EnergyController);
		this.List_1.Add(this.EnergyController);
		@class.energyController.OnEnergyGenerationChanged += this.ProductionController.EnergySupplyChanged;
		@class.energyController.OnEnergyGenerationChanged += this.method_20;
		this.CompositeDisposableClass.AddDisposable(new Action(@class.method_1));
		this.method_14();
		if (this.Gclass2425_0 == null)
		{
			this.Gclass2425_0 = new GClass2425();
		}
		else
		{
			this.Gclass2425_0.DeInit();
		}
		this.Gclass2425_0.Init(@class.profile, this);
		this.method_25();
		this.method_12();
		this.method_37();
		this.method_20(this.EnergyController.IsEnergyGenerationOn);
		this.CustomizationController = new GClass2421(this.HideoutCustomizationOffersCollection_0, this.InventoryController_0.Inventory.HideoutCustomizationStash, this.InventoryController_0, this.ISession.Profile, this.Gclass4005_0.Quests, this.ISession);
		MonoBehaviourSingleton<PreloaderUI>.Instance.MenuTaskBar.InitHideout(this);
		GClass2447.CanShowReadyNotifications = true;
	}

	// Token: 0x0600A191 RID: 41361 RVA: 0x004E50C0 File Offset: 0x004E32C0
	public void method_7(AreaData areaData)
	{
		HideoutClass.Class1912 @class = new HideoutClass.Class1912();
		@class.HideoutClass = this;
		@class.areaData = areaData;
		this.CompositeDisposableClass.SubscribeEvent(@class.areaData.RecalculateAreas, new Action(@class.method_0));
		GClass2204 gclass;
		if ((gclass = this.GClass2204_0.FirstOrDefault(new Func<GClass2204, bool>(@class.method_1))) == null)
		{
			GClass2204 gclass2 = new GClass2204();
			gclass2.Type = (int)@class.areaData.Template.Type;
			gclass = gclass2;
			gclass2.Active = false;
		}
		GClass2204 areaInfo = gclass;
		@class.areaData.InitProfileData(areaInfo, this.InventoryController_0, this.ISession, false);
		this.CompositeDisposableClass.SubscribeEvent(@class.areaData.RecalculateAreas, new Action(this.method_12));
		this.CompositeDisposableClass.SubscribeEvent<bool>(@class.areaData.LevelUpdated, new Action<bool>(@class.method_2));
		this.method_8(@class.areaData);
		if (@class.areaData.Enabled)
		{
			this.method_19(@class.areaData, areaInfo, @class.areaData.Template.Type, this.ISession.Profile);
		}
	}

	// Token: 0x0600A192 RID: 41362 RVA: 0x004E51E0 File Offset: 0x004E33E0
	public void method_8(AreaData areaData)
	{
		HideoutClass.Class1913 @class = new HideoutClass.Class1913();
		@class.areaData = areaData;
		if (@class.areaData.ParentAreaId.IsNullOrEmpty())
		{
			return;
		}
		this.List_6.First(new Func<AreaData, bool>(@class.method_0)).AddChildArea(@class.areaData);
	}

	// Token: 0x0600A193 RID: 41363 RVA: 0x004E5230 File Offset: 0x004E3430
	public void method_9(AreaData areaData)
	{
		HideoutClass.Class1914 @class = new HideoutClass.Class1914();
		@class.areaData = areaData;
		this.List_5 = this.List_5.Where(new Func<Requirement, bool>(@class.method_0)).ToList<Requirement>();
		Stage nextStage = @class.areaData.NextStage;
		if (nextStage != null)
		{
			this.List_5.AddRange(nextStage.Requirements);
		}
		if (@class.areaData.CurrentStage.QteData != null && !@class.areaData.CurrentStage.QteData.Data.IsNullOrEmpty<QteHandleData>())
		{
			foreach (QteHandleData qteHandleData in @class.areaData.CurrentStage.QteData.Data.Where(new Func<QteHandleData, bool>(HideoutClass.Class1907.class1907_0.method_1)))
			{
				this.List_5.AddRange(qteHandleData.Requirements);
			}
		}
		this.List_5.AddRange(@class.areaData.Template.Requirements);
		IEnumerable<Requirement> collection = @class.areaData.CurrentStage.Improvements.Select(new Func<GClass2427, Requirement[]>(HideoutClass.Class1907.class1907_0.method_2)).Flatten<Requirement>();
		this.List_5.AddRange(collection);
	}

	// Token: 0x0600A194 RID: 41364 RVA: 0x001E36AD File Offset: 0x001E18AD
	public double GetMaxBonus(EBonusType bonusType, double input)
	{
		return this.BonusController_0.Calculate(bonusType, input);
	}

	// Token: 0x0600A195 RID: 41365 RVA: 0x001E36BC File Offset: 0x001E18BC
	public void ApplyChanges()
	{
		this.ISession.FlushOperationQueue();
	}

	// Token: 0x0600A196 RID: 41366 RVA: 0x001E36CA File Offset: 0x001E18CA
	public void method_10(AbstractSkillClass skill)
	{
		this.method_30(true);
	}

	// Token: 0x0600A197 RID: 41367 RVA: 0x001E36D3 File Offset: 0x001E18D3
	public void method_11(Profile.TraderInfo traderInfo)
	{
		this.method_31(true);
	}

	// Token: 0x0600A198 RID: 41368 RVA: 0x004E53A0 File Offset: 0x004E35A0
	public void method_12()
	{
		this.method_29();
		this.method_30(false);
		this.method_31(false);
		this.method_34(false);
		this.method_32(this.HealthControllerClass);
		this.method_33(this.HealthControllerClass);
		foreach (AreaData areaData in this.List_6)
		{
			areaData.CheckVisibility();
		}
	}

	// Token: 0x0600A199 RID: 41369 RVA: 0x004E5424 File Offset: 0x004E3624
	public void method_13()
	{
		if (this.BonusController_0 == null)
		{
			this.BonusController_0 = new BonusController(Array.Empty<SkillBonusAbstractClass>(), this.ISession.Profile.Skills);
		}
		else
		{
			this.BonusController_0.Reset();
		}
		AreaTemplate[] areaTemplate_ = this.AreaTemplate_0;
		for (int i = 0; i < areaTemplate_.Length; i++)
		{
			foreach (KeyValuePair<int, Stage> keyValuePair in areaTemplate_[i].Stages)
			{
				int num;
				Stage stage;
				keyValuePair.Deconstruct(out num, out stage);
				foreach (SkillBonusAbstractClass skillBonusAbstractClass in stage.Bonuses)
				{
					this.BonusController_0.AddBonus(skillBonusAbstractClass.Clone(), false);
				}
			}
		}
	}

	// Token: 0x0600A19A RID: 41370 RVA: 0x004E5520 File Offset: 0x004E3720
	public void method_14()
	{
		if (this.AreaTemplate_0 == null)
		{
			return;
		}
		GClass2447.CanShowReadyNotifications = false;
		this.Dictionary_0 = new Dictionary<EAreaType, AreaData>();
		this.Events = (Singleton<BackendConfigSettingsClass>.Instance.EventType ?? Array.Empty<EEventType>());
		Profile profile = this.ISession.Profile;
		bool flag = false;
		if (!this.List_6.IsNullOrEmpty<AreaData>())
		{
			flag = true;
			foreach (AreaData areaData in this.List_6)
			{
				areaData.Dispose();
			}
		}
		this.AreaDatas.Clear();
		AreaTemplate[] areaTemplate_0_ = this.AreaTemplate_0_1;
		for (int i = 0; i < areaTemplate_0_.Length; i++)
		{
			HideoutClass.Class1915 @class = new HideoutClass.Class1915();
			@class.HideoutClass = this;
			@class.areaTemplate = areaTemplate_0_[i];
			HideoutClass.Class1916 class2 = new HideoutClass.Class1916();
			class2.class1915_0 = @class;
			AreaTemplate areaTemplate = this.AreaTemplate_0.FirstOrDefault(new Func<AreaTemplate, bool>(class2.class1915_0.method_0));
			IEnumerable<QteData> areaQteDatas = this.QteData_0.Where(new Func<QteData, bool>(class2.class1915_0.method_1));
			if (areaTemplate != null)
			{
				class2.class1915_0.areaTemplate.UpdateData(areaTemplate);
				this.method_15(areaTemplate.Stages, class2.class1915_0.areaTemplate, areaQteDatas);
			}
			GInterface229 ginterface = class2.class1915_0.areaTemplate.AreaBehaviour as GInterface229;
			if (ginterface != null)
			{
				this.List_1.Add(ginterface);
			}
			class2.data = new AreaData(class2.class1915_0.areaTemplate);
			EAreaType type = class2.class1915_0.areaTemplate.Type;
			if (type != EAreaType.Generator)
			{
				if (type == EAreaType.ChristmasIllumination)
				{
					class2.data.Template.Enabled = this.Events.Contains(EEventType.Christmas);
				}
			}
			else
			{
				this.AreaData_0 = class2.data;
			}
			this.AreaDatas.Add(class2.data);
			this.Dictionary_0.Add(class2.data.Template.Type, class2.data);
			GInterface244 ginterface2 = class2.class1915_0.areaTemplate.AreaBehaviour as GInterface244;
			if (ginterface2 != null)
			{
				this.EnergyController.AddGenerator(ginterface2, this.Gclass2204_0.Active);
			}
			this.ImprovementController.SetImprovements(class2.data);
			GInterface248 ginterface3 = class2.data.Template.AreaBehaviour as GInterface248;
			if (ginterface3 != null)
			{
				ginterface3.EnergyGenerationChanged(this.EnergyController.IsEnergyGenerationOn);
				this.EnergyController.OnEnergyGenerationChanged += ginterface3.EnergyGenerationChanged;
			}
			class2.data.OnSelected.Subscribe(new Action<bool>(class2.method_0));
			this.method_7(class2.data);
			if (flag)
			{
				class2.data.TryContinueWaitUpgrade();
			}
		}
		this.ProductionController.EnergySupplyChanged(this.EnergyController.IsEnergyGenerationOn);
		this.ImprovementController.SetImprovementDataset(profile.Hideout.Improvements);
	}

	// Token: 0x0600A19B RID: 41371 RVA: 0x004E5844 File Offset: 0x004E3A44
	public void method_15(Dictionary<int, Stage> stages, AreaTemplate areaTemplate, IEnumerable<QteData> areaQteDatas)
	{
		using (Dictionary<int, Stage>.Enumerator enumerator = stages.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				HideoutClass.Class1917 @class = new HideoutClass.Class1917();
				KeyValuePair<int, Stage> keyValuePair = enumerator.Current;
				int level;
				Stage stage;
				keyValuePair.Deconstruct(out level, out stage);
				@class.level = level;
				Stage stage2 = stage;
				Stage stage3;
				if (!areaTemplate.Stages.TryGetValue(@class.level, out stage3))
				{
					Debug.LogErrorFormat("There is no stage level {1} for area type {0} on client", new object[]
					{
						areaTemplate.Type,
						@class.level
					});
				}
				else
				{
					QteData[] backendQteData = areaQteDatas.Where(new Func<QteData, bool>(@class.method_0)).ToArray<QteData>();
					stage2.QteData.UpdateBackend(backendQteData);
					stage3.UpdateData(stage2);
					this.method_17(stage3, @class.level, areaTemplate.Type);
				}
			}
		}
	}

	// Token: 0x0600A19C RID: 41372 RVA: 0x004E5934 File Offset: 0x004E3B34
	public void method_16(EAreaType type, bool selected)
	{
		if (!selected)
		{
			return;
		}
		foreach (AreaData areaData in this.AreaDatas)
		{
			if (areaData.Template.Type != type)
			{
				areaData.SetSelectedStatus(false);
			}
		}
	}

	// Token: 0x0600A19D RID: 41373 RVA: 0x004E599C File Offset: 0x004E3B9C
	public void method_17(Stage stage, int level, EAreaType type)
	{
		if (level <= 0)
		{
			return;
		}
		if (type == EAreaType.Generator)
		{
			stage.FuelSupply.Data = new List<HideoutControllerClass>
			{
				new HideoutControllerClass
				{
					AmountPerSecond = this.Settings.generatorFuelFlowRate
				}
			};
			return;
		}
		if (type != EAreaType.AirFilteringUnit)
		{
			return;
		}
		stage.FuelSupply.Data = new List<HideoutControllerClass>
		{
			new HideoutControllerClass
			{
				AmountPerSecond = this.Settings.airFilterUnitFlowRate
			}
		};
	}

	// Token: 0x0600A19E RID: 41374 RVA: 0x004E5A14 File Offset: 0x004E3C14
	public List<ProductionBuildAbstractClass> method_18(EAreaType type)
	{
		HideoutClass.Class1918 @class = new HideoutClass.Class1918();
		@class.type = type;
		if (EAreaType.ScavCase == @class.type)
		{
			return this.ProductionSchemesCollection.ScavCaseSchemes.ToList<ProductionBuildAbstractClass>();
		}
		if (EAreaType.CircleOfCultists == @class.type)
		{
			return this.ProductionSchemesCollection.CultistsSchemes.ToList<ProductionBuildAbstractClass>();
		}
		return this.ProductionSchemesCollection.ProductionSchemes.Where(new Func<GClass2440, bool>(@class.method_0)).ToList<ProductionBuildAbstractClass>();
	}

	// Token: 0x0600A19F RID: 41375 RVA: 0x004E5A88 File Offset: 0x004E3C88
	public void method_19(AreaData data, GClass2204 areaInfo, EAreaType type, Profile profile)
	{
		List<ProductionBuildAbstractClass> list = this.method_18(type);
		if (!list.Any<ProductionBuildAbstractClass>())
		{
			return;
		}
		List<MongoID> unlockedSchemeList = profile.UnlockedRecipeInfo.unlockedSchemeList;
		foreach (ProductionBuildAbstractClass productionBuildAbstractClass in list)
		{
			if (unlockedSchemeList.Contains(productionBuildAbstractClass._id))
			{
				productionBuildAbstractClass.locked = false;
			}
		}
		data.SetProductionSchemes(list, profile.Info);
		List<HideoutProductionsDataClass> list2 = new List<HideoutProductionsDataClass>();
		Dictionary<string, HideoutProductionsDataClass> production = profile.Hideout.Production;
		if (production != null && production.Count > 0)
		{
			foreach (ProductionBuildAbstractClass productionBuildAbstractClass2 in list)
			{
				HideoutProductionsDataClass item;
				if (profile.Hideout.Production.TryGetValue(productionBuildAbstractClass2._id, out item))
				{
					list2.Add(item);
				}
			}
		}
		this.ProductionController.SetProducer(data, GClass2431.GetProducer(data, areaInfo, list2, list, profile.Skills, profile.FenceInfo));
	}

	// Token: 0x0600A1A0 RID: 41376 RVA: 0x004E5BBC File Offset: 0x004E3DBC
	public void method_20(bool isPowerOn)
	{
		ELightStatus lightStatus = isPowerOn ? ELightStatus.Working : ELightStatus.OutOfFuel;
		foreach (AreaData areaData in this.AreaDatas)
		{
			areaData.LightStatus = lightStatus;
		}
	}

	// Token: 0x0600A1A1 RID: 41377 RVA: 0x004E5C18 File Offset: 0x004E3E18
	public List<GStruct299> method_21(ItemRequirement[] requirements)
	{
		List<GStruct299> list = new List<GStruct299>(requirements.Length);
		foreach (ItemRequirement itemRequirement in requirements)
		{
			bool isTool = itemRequirement is ToolRequirement;
			int num = itemRequirement.IntCount;
			this.method_40(HideoutClass.List_0, itemRequirement);
			foreach (Item item in HideoutClass.List_0)
			{
				StackableItemItemClass stackableItemItemClass = item as StackableItemItemClass;
				GStruct299 gstruct = new GStruct299
				{
					Item = item,
					IsTool = isTool,
					Count = ((stackableItemItemClass == null) ? 1 : Mathf.Min(num, stackableItemItemClass.StackObjectsCount)),
					RemoveReferenceItem = (stackableItemItemClass == null || num >= stackableItemItemClass.StackObjectsCount),
					Requirements = requirements
				};
				num -= gstruct.Count;
				list.Add(gstruct);
				if (num <= 0)
				{
					break;
				}
			}
		}
		HideoutClass.List_0.Clear();
		return list;
	}

	// Token: 0x0600A1A2 RID: 41378 RVA: 0x001E36DC File Offset: 0x001E18DC
	[CanBeNull]
	public IEnumerable<GInterface424> method_22(IEnumerable<GStruct299> references)
	{
		return this.method_23(references.Select(new Func<GStruct299, GClass1433>(HideoutClass.Class1907.class1907_0.method_3)));
	}

	// Token: 0x0600A1A3 RID: 41379 RVA: 0x004E5D40 File Offset: 0x004E3F40
	[CanBeNull]
	public IEnumerable<GInterface424> method_23(IEnumerable<GClass1433> items)
	{
		List<GInterface424> list = null;
		using (IEnumerator<GClass1433> enumerator = items.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				HideoutClass.Class1919 @class = new HideoutClass.Class1919();
				@class.itemReference = enumerator.Current;
				Item item = this.List_2.FirstOrDefault(new Func<Item, bool>(@class.method_0));
				bool flag;
				if (item == null)
				{
					flag = (null != null);
				}
				else
				{
					ItemAddress currentAddress = item.CurrentAddress;
					flag = (((currentAddress != null) ? currentAddress.GetOwnerOrNull() : null) != null);
				}
				if (flag)
				{
					if (list == null)
					{
						list = new List<GInterface424>();
					}
					GStruct154<GInterface424> gstruct = default(GStruct154<GInterface424>);
					StackableItemItemClass stackableItemItemClass = item as StackableItemItemClass;
					if (stackableItemItemClass != null && stackableItemItemClass.StackObjectsCount > @class.itemReference.count)
					{
						gstruct = InteractionsHandlerClass.SplitToNowhere(stackableItemItemClass, @class.itemReference.count, this.InventoryController_0, this.InventoryController_0, false).Cast<GClass3422, GInterface424>();
					}
					else
					{
						gstruct = InteractionsHandlerClass.Remove(item, this.InventoryController_0, false).Cast<GClass3410, GInterface424>();
					}
					if (gstruct.Succeeded)
					{
						list.Add(gstruct.Value);
					}
					else
					{
						Debug.LogError(gstruct.Error);
					}
				}
			}
		}
		this.method_24();
		return list;
	}

	// Token: 0x0600A1A4 RID: 41380 RVA: 0x001E3709 File Offset: 0x001E1909
	public void method_24()
	{
		this.method_25();
		this.method_34(true);
	}

	// Token: 0x0600A1A5 RID: 41381 RVA: 0x004E5E64 File Offset: 0x004E4064
	public void method_25()
	{
		Inventory inventory = this.InventoryController_0.Inventory;
		this.List_2.Clear();
		inventory.Stash.GetAllAssembledItemsNonAlloc(this.List_2);
		inventory.QuestStashItems.GetAllAssembledItemsNonAlloc(this.List_2);
		inventory.QuestRaidItems.GetAllAssembledItemsNonAlloc(this.List_2);
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600A1A6 RID: 41382 RVA: 0x004E5ECC File Offset: 0x004E40CC
	public void method_26(GEventArgs2 args)
	{
		if (args.Status != CommandStatus.Succeed)
		{
			return;
		}
		Item item = args.Item;
		if (this.List_2.Contains(item))
		{
			return;
		}
		ItemAddress currentAddress = item.CurrentAddress;
		Inventory inventory = this.InventoryController_0.Inventory;
		if (!currentAddress.IsChildOf(inventory.Stash, true) && !currentAddress.IsChildOf(inventory.QuestStashItems, true) && !currentAddress.IsChildOf(inventory.QuestRaidItems, true))
		{
			return;
		}
		item.GetAllAssembledItemsNonAlloc(this.List_2);
		this.method_34(true);
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		Action<Item> action2 = this.action_1;
		if (action2 == null)
		{
			return;
		}
		action2(item);
	}

	// Token: 0x0600A1A7 RID: 41383 RVA: 0x004E5F70 File Offset: 0x004E4170
	public void method_27(GEventArgs3 args)
	{
		if (args.Status != CommandStatus.Succeed)
		{
			return;
		}
		Item item = args.Item;
		if (!this.List_2.Remove(item))
		{
			return;
		}
		this.List_3.Clear();
		item.GetAllAssembledItemsNonAlloc(this.List_3);
		foreach (Item item2 in this.List_3)
		{
			this.List_2.Remove(item2);
		}
		this.method_34(true);
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		Action<Item> action2 = this.action_1;
		if (action2 == null)
		{
			return;
		}
		action2(item);
	}

	// Token: 0x0600A1A8 RID: 41384 RVA: 0x004E602C File Offset: 0x004E422C
	public void method_28(GEventArgs18 args)
	{
		Item item = args.Item;
		if (item.CurrentAddress.IsChildOf(this.InventoryController_0.Inventory.Stash, true))
		{
			this.List_3.Clear();
			item.GetAllAssembledItemsNonAlloc(this.List_3);
			foreach (Item item2 in this.List_3)
			{
				if (!this.List_2.Contains(item2))
				{
					this.List_2.Add(item2);
				}
			}
		}
		this.method_34(true);
		Action action = this.action_0;
		if (action != null)
		{
			action();
		}
		Action<Item> action2 = this.action_1;
		if (action2 == null)
		{
			return;
		}
		action2(item);
	}

	// Token: 0x0600A1A9 RID: 41385 RVA: 0x004E60F8 File Offset: 0x004E42F8
	public Task UpgradeZone(EAreaType areaType, RelatedRequirements requirements)
	{
		HideoutClass.Struct643 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.areaType = areaType;
		@struct.requirements = requirements;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct643>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1AA RID: 41386 RVA: 0x004E614C File Offset: 0x004E434C
	public Task CompleteUpgradeZone(EAreaType areaType)
	{
		HideoutClass.Struct628 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.areaType = areaType;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct628>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1AB RID: 41387 RVA: 0x004E6198 File Offset: 0x004E4398
	public IEnumerable<T> GetAvailableItemsByFilter<T>(IEnumerable<MongoID> templateIdFilter = null, Func<Item, bool> predicate = null, bool onlyExamined = false) where T : Item
	{
		HideoutClass.Class1921<T> @class = new HideoutClass.Class1921<T>();
		@class.templateIdFilter = templateIdFilter;
		@class.HideoutClass = this;
		IEnumerable<Item> source = this.List_2;
		if (@class.templateIdFilter != null)
		{
			source = source.Where(new Func<Item, bool>(@class.method_0));
		}
		if (predicate != null)
		{
			source = source.Where(predicate);
		}
		if (onlyExamined)
		{
			source = source.Where(new Func<Item, bool>(@class.method_1));
		}
		source = source.OrderBy(new Func<Item, MongoID>(HideoutClass.Class1908<T>.class1908_0.method_0)).ThenBy(new Func<Item, bool>(HideoutClass.Class1908<T>.class1908_0.method_1));
		return source.OfType<T>();
	}

	// Token: 0x0600A1AC RID: 41388 RVA: 0x004E624C File Offset: 0x004E444C
	public void PutItemInAreaSlot(EAreaType areaType, int slotIndex, Item item, int count = 1)
	{
		Dictionary<int, GStruct299> items = new Dictionary<int, GStruct299>
		{
			{
				slotIndex,
				new GStruct299
				{
					Item = item,
					Count = count
				}
			}
		};
		this.ISession.PutItemsInAreaSlots(areaType, items, null);
		this.method_24();
	}

	// Token: 0x0600A1AD RID: 41389 RVA: 0x001E3718 File Offset: 0x001E1918
	public void PutManyInAreaSlots(EAreaType areaType, Dictionary<int, GStruct299> slotItems, Action onComplete)
	{
		this.ISession.PutItemsInAreaSlots(areaType, slotItems, onComplete);
		this.method_24();
	}

	// Token: 0x0600A1AE RID: 41390 RVA: 0x004E6294 File Offset: 0x004E4494
	public bool TakeItemsFromAreaSlot(EAreaType areaType, int slotIndex, MongoID itemTemplate, Action onComplete = null)
	{
		HideoutClass.Class1922 @class = new HideoutClass.Class1922();
		@class.HideoutClass = this;
		@class.onComplete = onComplete;
		@class.templateItem = Singleton<ItemFactoryClass>.Instance.GetPresetItem(itemTemplate);
		this.List_4.Add(@class.templateItem);
		if (!this.InventoryController_0.Inventory.Stash.Grid.HasFreeSpaceForItems(this.List_4))
		{
			this.List_4.Remove(@class.templateItem);
			if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
			{
				MonoBehaviourSingleton<PreloaderUI>.Instance.ShowErrorScreen("no_free_space_title".Localized(null), "no_free_space_message".Localized(null), null);
			}
			Action onComplete2 = @class.onComplete;
			if (onComplete2 != null)
			{
				onComplete2();
			}
			return false;
		}
		this.ISession.TakeItemsFromAreaSlots(areaType, new int[]
		{
			slotIndex
		}, new Callback(@class.method_0));
		return true;
	}

	// Token: 0x0600A1AF RID: 41391 RVA: 0x004E6370 File Offset: 0x004E4570
	public Task<IResult> RestartProduction(ProductionBuildAbstractClass scheme)
	{
		HideoutClass.Struct636 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.HideoutClass = this;
		@struct.scheme = scheme;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct636>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1B0 RID: 41392 RVA: 0x004E63BC File Offset: 0x004E45BC
	public Task<IResult> CancelProduction(ProductionBuildAbstractClass scheme)
	{
		HideoutClass.Struct627 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IResult>.Create();
		@struct.HideoutClass = this;
		@struct.scheme = scheme;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct627>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1B1 RID: 41393 RVA: 0x004E6408 File Offset: 0x004E4608
	public Task StartSingleProduction(ProductionBuildAbstractClass scheme, Action callback)
	{
		HideoutClass.Struct642 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.scheme = scheme;
		@struct.callback = callback;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct642>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1B2 RID: 41394 RVA: 0x004E645C File Offset: 0x004E465C
	public Task StartScavCaseProduction(string schemeId, ItemRequirement[] requirements)
	{
		HideoutClass.Struct641 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.schemeId = schemeId;
		@struct.requirements = requirements;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct641>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1B3 RID: 41395 RVA: 0x004E64B0 File Offset: 0x004E46B0
	public Task StartCultistsProduction()
	{
		HideoutClass.Struct639 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct639>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1B4 RID: 41396 RVA: 0x004E64F4 File Offset: 0x004E46F4
	public Task<bool> GetProducedItems(GClass2431 producer, string schemeId, bool showItemsListWindow)
	{
		HideoutClass.Struct633 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
		@struct.HideoutClass = this;
		@struct.producer = producer;
		@struct.schemeId = schemeId;
		@struct.showItemsListWindow = showItemsListWindow;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct633>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1B5 RID: 41397 RVA: 0x001E372E File Offset: 0x001E192E
	public void StartContinuousProduction(string schemeId)
	{
		this.ISession.StartContinuousProduction(schemeId);
	}

	// Token: 0x0600A1B6 RID: 41398 RVA: 0x004E6550 File Offset: 0x004E4750
	public void Update(float deltaTime)
	{
		if (!this.Bool_0)
		{
			if (!this.Bool_1)
			{
				return;
			}
			float profileDecayTime = Time.time - this.ISession.ProfilesUpdateTime;
			foreach (GInterface229 ginterface in this.List_1)
			{
				GInterface252 ginterface2 = ginterface as GInterface252;
				if (ginterface2 != null)
				{
					ginterface2.Start(profileDecayTime);
				}
			}
			this.Bool_0 = true;
		}
		foreach (GInterface229 ginterface3 in this.List_1)
		{
			ginterface3.Update(deltaTime);
		}
	}

	// Token: 0x0600A1B7 RID: 41399 RVA: 0x004E6618 File Offset: 0x004E4818
	public void method_29()
	{
		foreach (AreaRequirement areaRequirement in this.List_5.OfType<AreaRequirement>())
		{
			areaRequirement.Test(this.Dictionary_0);
		}
		this.method_36();
	}

	// Token: 0x0600A1B8 RID: 41400 RVA: 0x004E6674 File Offset: 0x004E4874
	public void method_30(bool decide)
	{
		SkillManager skills = this.ISession.Profile.Skills;
		foreach (SkillRequirement skillRequirement in this.List_5.OfType<SkillRequirement>())
		{
			skillRequirement.Test(skills);
		}
		if (decide)
		{
			this.method_37();
		}
	}

	// Token: 0x0600A1B9 RID: 41401 RVA: 0x004E66E0 File Offset: 0x004E48E0
	public void method_31(bool decide)
	{
		List<Profile.TraderInfo> tradersList = this.ISession.Traders.Select(new Func<TraderClass, Profile.TraderInfo>(HideoutClass.Class1907.class1907_0.method_4)).ToList<Profile.TraderInfo>();
		foreach (GClass2455 gclass in this.List_5.OfType<GClass2455>())
		{
			gclass.Test(tradersList);
		}
		if (decide)
		{
			this.method_37();
		}
	}

	// Token: 0x0600A1BA RID: 41402 RVA: 0x004E6770 File Offset: 0x004E4970
	public void method_32(HealthControllerClass healthController)
	{
		foreach (HealthRequirement healthRequirement in this.List_5.OfType<HealthRequirement>())
		{
			healthRequirement.Test(healthController);
		}
	}

	// Token: 0x0600A1BB RID: 41403 RVA: 0x004E67C4 File Offset: 0x004E49C4
	public void method_33(HealthControllerClass healthController)
	{
		foreach (BodyPartBuffRequirement bodyPartBuffRequirement in this.List_5.OfType<BodyPartBuffRequirement>())
		{
			bodyPartBuffRequirement.Test(healthController);
		}
	}

	// Token: 0x0600A1BC RID: 41404 RVA: 0x004E6818 File Offset: 0x004E4A18
	public void method_34(bool decide)
	{
		HideoutClass.Struct626 @struct;
		@struct.asyncVoidMethodBuilder_0 = AsyncVoidMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.decide = decide;
		@struct.int_0 = -1;
		@struct.asyncVoidMethodBuilder_0.Start<HideoutClass.Struct626>(ref @struct);
	}

	// Token: 0x0600A1BD RID: 41405 RVA: 0x004E6858 File Offset: 0x004E4A58
	public Task StartImprovement(GClass2427 improvement, EAreaType areaType)
	{
		HideoutClass.Struct640 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.HideoutClass = this;
		@struct.improvement = improvement;
		@struct.areaType = areaType;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct640>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1BE RID: 41406 RVA: 0x004E68AC File Offset: 0x004E4AAC
	public Task<IEnumerable<GClass2358>> method_35(ItemRequirement[] requirements)
	{
		HideoutClass.Struct637 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<IEnumerable<GClass2358>>.Create();
		@struct.HideoutClass = this;
		@struct.requirements = requirements;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<HideoutClass.Struct637>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x0600A1BF RID: 41407 RVA: 0x004E68F8 File Offset: 0x004E4AF8
	public void method_36()
	{
		foreach (AreaData areaData in this.AreaDatas)
		{
			areaData.IconStatusUpdated.Invoke();
		}
	}

	// Token: 0x0600A1C0 RID: 41408 RVA: 0x004E6950 File Offset: 0x004E4B50
	public void method_37()
	{
		foreach (AreaData areaData in this.AreaDatas)
		{
			areaData.DecideStatus(areaData.CurrentLevel);
		}
	}

	// Token: 0x0600A1C1 RID: 41409 RVA: 0x004E69A8 File Offset: 0x004E4BA8
	public void ActivateWeapon(HideoutPlayerOwner owner)
	{
		AreaData areaData = this.List_6.FirstOrDefault(new Func<AreaData, bool>(HideoutClass.Class1907.class1907_0.method_6));
		ShootingRangeBehaviour shootingRangeBehaviour = ((areaData != null) ? areaData.Template.AreaBehaviour : null) as ShootingRangeBehaviour;
		if (shootingRangeBehaviour != null)
		{
			shootingRangeBehaviour.ManualEnterLocation(owner);
		}
	}

	// Token: 0x0600A1C2 RID: 41410 RVA: 0x001E373C File Offset: 0x001E193C
	public int GetShootingRangeScore()
	{
		return this.ISession.GetHideoutShootingRangeScore();
	}

	// Token: 0x0600A1C3 RID: 41411 RVA: 0x001E3749 File Offset: 0x001E1949
	public void SetShootingRangeScore(int value)
	{
		this.ISession.SetHideoutShootingRangeScore(value);
	}

	// Token: 0x0600A1C4 RID: 41412 RVA: 0x001E3757 File Offset: 0x001E1957
	public void WorkoutOperation(IEnumerable<bool> qtesResult, string qteId, string accountId)
	{
		this.ISession.WorkoutEnded(qtesResult, qteId, accountId, new Callback(this.method_41));
	}

	// Token: 0x0600A1C5 RID: 41413 RVA: 0x001E3773 File Offset: 0x001E1973
	public bool InQteRandomChance(float chance)
	{
		return (float)this.QteRandomNext(0, 101) <= chance;
	}

	// Token: 0x0600A1C6 RID: 41414 RVA: 0x001E3785 File Offset: 0x001E1985
	public int QteRandomNext(int min, int max)
	{
		if (this.Gclass2659_0 == null)
		{
			this.Gclass2659_0 = new GClass2659(this.HideoutSeedDataStruct);
		}
		return this.Gclass2659_0.Random(min, max);
	}

	// Token: 0x0600A1C7 RID: 41415 RVA: 0x004E6A00 File Offset: 0x004E4C00
	public void ShowAreaItemsTransferScreen(EAreaType areaType, Action exitAction = null)
	{
		HideoutClass.Class1924 @class = new HideoutClass.Class1924();
		@class.areaType = areaType;
		CompoundItem compoundItem;
		if (!this.InventoryController_0.Inventory.HideoutAreaStashes.TryGetValue(@class.areaType, out compoundItem))
		{
			Debug.LogError(string.Format("Area {0} does not have a stash.", @class.areaType));
			return;
		}
		EAreaType areaType2 = @class.areaType;
		if (areaType2 == EAreaType.EquipmentPresetsStand)
		{
			HideoutMannequinEquipmentScreen.GClass3904 gclass = new HideoutMannequinEquipmentScreen.GClass3904(this.AreaDatas.First(new Func<AreaData, bool>(@class.method_0)), this.ISession, this.InventoryController_0, this.HealthControllerClass);
			if (exitAction != null)
			{
				gclass.OnClose += exitAction;
			}
			gclass.ShowScreen(EScreenState.Queued);
			return;
		}
		if (areaType2 != EAreaType.CircleOfCultists)
		{
			HideoutAreaTransferItemsScreen.GClass3902 gclass2 = new HideoutAreaTransferItemsScreen.GClass3902(this.AreaDatas.First(new Func<AreaData, bool>(@class.method_2)), this.InventoryController_0, this.ISession);
			if (exitAction != null)
			{
				gclass2.OnClose += exitAction;
			}
			gclass2.ShowScreen(EScreenState.Queued);
			return;
		}
		HideoutCircleOfCultistsScreen.GClass3903 gclass3 = new HideoutCircleOfCultistsScreen.GClass3903(this.AreaDatas.First(new Func<AreaData, bool>(@class.method_1)), this.ISession, this.InventoryController_0);
		if (exitAction != null)
		{
			gclass3.OnClose += exitAction;
		}
		gclass3.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x0600A1C8 RID: 41416 RVA: 0x004E6B24 File Offset: 0x004E4D24
	public void ShowInventoryScreen(Action exitAction = null)
	{
		InventoryScreen.GClass3873 gclass = new InventoryScreen.GClass3873(this.ISession, this.HealthControllerClass, this.InventoryController_0, this.Gclass4005_0, this.AbstractAchievementControllerClass, this.AbstractPrestigeControllerClass, this.InventoryController_0.Inventory.Stash, EInventoryTab.Gear);
		if (exitAction != null)
		{
			gclass.OnClose += exitAction;
		}
		gclass.ShowScreen(EScreenState.Queued);
	}

	// Token: 0x0600A1C9 RID: 41417 RVA: 0x004E6B80 File Offset: 0x004E4D80
	public AreaData InitHideoutArea(EAreaType type, HideoutArea area)
	{
		HideoutClass.Class1925 @class = new HideoutClass.Class1925();
		@class.type = type;
		AreaData areaData = this.AreaDatas.First(new Func<AreaData, bool>(@class.method_0));
		area.Init(areaData, this.InventoryController_0, this.ISession.Profile, this.CustomizationController);
		return areaData;
	}

	// Token: 0x0600A1CA RID: 41418 RVA: 0x001E37AD File Offset: 0x001E19AD
	public void method_38(ProductionBuildAbstractClass scheme)
	{
		this.HashSet_0.Add(scheme as GClass2440);
	}

	// Token: 0x0600A1CB RID: 41419 RVA: 0x001E37C1 File Offset: 0x001E19C1
	public void method_39(ProductionBuildAbstractClass scheme)
	{
		this.HashSet_0.Remove(scheme as GClass2440);
	}

	// Token: 0x0600A1CC RID: 41420 RVA: 0x001E37D5 File Offset: 0x001E19D5
	public EventDialogScreen.GClass3863 StartGameScreen(MongoID dialogId)
	{
		EventDialogScreen.GClass3863 gclass = new EventDialogScreen.GClass3863(this.ISession.Profile, this.ISession, this.Gclass3617_0, dialogId);
		gclass.ShowScreen(EScreenState.Queued);
		return gclass;
	}

	// Token: 0x0600A1CF RID: 41423 RVA: 0x004E6C40 File Offset: 0x004E4E40
	[CompilerGenerated]
	public void method_40(List<Item> itemsBuffer, ItemRequirement requirement)
	{
		itemsBuffer.Clear();
		foreach (Item item in this.List_2)
		{
			if (requirement.IsSuitableItem(item) && item.IsEmpty())
			{
				itemsBuffer.Add(item);
			}
		}
		itemsBuffer.Sort(HideoutClass.Gclass3751_0);
	}

	// Token: 0x0600A1D0 RID: 41424 RVA: 0x001E3813 File Offset: 0x001E1A13
	[CompilerGenerated]
	public void method_41(IResult result)
	{
		if (result.Succeed)
		{
			if (this.Gclass2659_0 != null)
			{
				this.HideoutSeedDataStruct = this.Gclass2659_0.GetNewSeed();
			}
			this.Gclass2659_0 = null;
		}
	}

	// Token: 0x040083A9 RID: 33705
	public const string NO_FREE_SPACE_TITLE = "no_free_space_title";

	// Token: 0x040083AA RID: 33706
	public const string NO_FREE_SPACE_MESSAGE = "no_free_space_message";

	// Token: 0x040083AB RID: 33707
	[NonSerialized]
	public const float Float_0 = 0.5f;

	// Token: 0x040083AC RID: 33708
	[NonSerialized]
	public static GClass3751 Gclass3751_0 = new GClass3751(0);

	// Token: 0x040083AD RID: 33709
	[NonSerialized]
	public static List<Item> List_0 = new List<Item>(8);

	// Token: 0x040083AE RID: 33710
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x040083AF RID: 33711
	[CompilerGenerated]
	private Action<Item> action_1;

	// Token: 0x040083B0 RID: 33712
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x040083B1 RID: 33713
	[CompilerGenerated]
	private Action<GClass2431, string> action_3;

	// Token: 0x040083B2 RID: 33714
	[CompilerGenerated]
	private Action action_4;

	// Token: 0x040083B3 RID: 33715
	[NonSerialized]
	public AreaTemplate[] AreaTemplate_0_1;

	// Token: 0x040083B4 RID: 33716
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x040083B5 RID: 33717
	[NonSerialized]
	public ISession ISession;

	// Token: 0x040083B6 RID: 33718
	[NonSerialized]
	public GClass2425 Gclass2425_0;

	// Token: 0x040083B7 RID: 33719
	[NonSerialized]
	public BonusController BonusController_0;

	// Token: 0x040083B8 RID: 33720
	[NonSerialized]
	public GClass4005 Gclass4005_0;

	// Token: 0x040083B9 RID: 33721
	[NonSerialized]
	public AbstractAchievementControllerClass AbstractAchievementControllerClass;

	// Token: 0x040083BA RID: 33722
	[NonSerialized]
	public AbstractPrestigeControllerClass AbstractPrestigeControllerClass;

	// Token: 0x040083BB RID: 33723
	[NonSerialized]
	public GClass3617 Gclass3617_0;

	// Token: 0x040083BC RID: 33724
	[NonSerialized]
	public List<GInterface229> List_1 = new List<GInterface229>();

	// Token: 0x040083BD RID: 33725
	[NonSerialized]
	public List<Item> List_2 = new List<Item>();

	// Token: 0x040083BE RID: 33726
	[NonSerialized]
	public List<Item> List_3 = new List<Item>();

	// Token: 0x040083BF RID: 33727
	[NonSerialized]
	public List<Item> List_4 = new List<Item>();

	// Token: 0x040083C0 RID: 33728
	[NonSerialized]
	public CompositeDisposableClass CompositeDisposableClass = new CompositeDisposableClass();

	// Token: 0x040083C1 RID: 33729
	[NonSerialized]
	public List<Requirement> List_5 = new List<Requirement>();

	// Token: 0x040083C2 RID: 33730
	[NonSerialized]
	public Dictionary<EAreaType, AreaData> Dictionary_0;

	// Token: 0x040083C3 RID: 33731
	[NonSerialized]
	public List<AreaData> List_6;

	// Token: 0x040083C4 RID: 33732
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040083C5 RID: 33733
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040083C6 RID: 33734
	[NonSerialized]
	public GClass2204 Gclass2204_0;

	// Token: 0x040083C7 RID: 33735
	[NonSerialized]
	public AreaData AreaData_0;

	// Token: 0x040083C8 RID: 33736
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x040083C9 RID: 33737
	[NonSerialized]
	public QteData[] QteData_0;

	// Token: 0x040083CA RID: 33738
	[NonSerialized]
	public HideoutSeedDataStruct HideoutSeedDataStruct;

	// Token: 0x040083CB RID: 33739
	[NonSerialized]
	public GClass2659 Gclass2659_0;

	// Token: 0x040083CC RID: 33740
	[CompilerGenerated]
	[NonSerialized]
	public EnergyControllerClass EnergyControllerClass;

	// Token: 0x040083CD RID: 33741
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_3;

	// Token: 0x040083CE RID: 33742
	[CompilerGenerated]
	[NonSerialized]
	public GClass2443 Gclass2443_0;

	// Token: 0x040083CF RID: 33743
	[CompilerGenerated]
	[NonSerialized]
	public GClass2437 Gclass2437_0;

	// Token: 0x040083D0 RID: 33744
	[CompilerGenerated]
	[NonSerialized]
	public ImprovementControllerClass ImprovementControllerClass;

	// Token: 0x040083D1 RID: 33745
	[CompilerGenerated]
	[NonSerialized]
	public HideoutSettingsClass HideoutSettingsClass;

	// Token: 0x040083D2 RID: 33746
	[CompilerGenerated]
	[NonSerialized]
	public GClass2204[] Gclass2204_1;

	// Token: 0x040083D3 RID: 33747
	[CompilerGenerated]
	[NonSerialized]
	public AreaTemplate[] AreaTemplate_1;

	// Token: 0x040083D4 RID: 33748
	[CompilerGenerated]
	[NonSerialized]
	public GClass2421 Gclass2421_0;

	// Token: 0x040083D5 RID: 33749
	[NonSerialized]
	public HealthControllerClass HealthControllerClass;

	// Token: 0x040083D6 RID: 33750
	[NonSerialized]
	public EEventType[] EeventType_0 = Array.Empty<EEventType>();

	// Token: 0x040083D7 RID: 33751
	[NonSerialized]
	public HashSet<GClass2440> HashSet_0 = new HashSet<GClass2440>();

	// Token: 0x040083D8 RID: 33752
	[NonSerialized]
	public HideoutCustomizationOffersCollection HideoutCustomizationOffersCollection_0;

	// Token: 0x02002D65 RID: 11621
	public class Class404 : LoggerClass
	{
		// Token: 0x17003097 RID: 12439
		// (get) Token: 0x06013371 RID: 78705 RVA: 0x0024896E File Offset: 0x00246B6E
		public static HideoutClass.Class404 Instance
		{
			get
			{
				if (Singleton<HideoutClass.Class404>.Instantiated)
				{
					return Singleton<HideoutClass.Class404>.Instance;
				}
				HideoutClass.Class404 @class = new HideoutClass.Class404();
				Singleton<HideoutClass.Class404>.Create(@class);
				return @class;
			}
		}

		// Token: 0x06013372 RID: 78706 RVA: 0x00248988 File Offset: 0x00246B88
		public Class404() : base("hideout", LoggerMode.Add, false)
		{
		}

		// Token: 0x0400FD87 RID: 64903
		[NonSerialized]
		public const string String_0 = "hideout";
	}

	// Token: 0x02002D66 RID: 11622
	[CompilerGenerated]
	[Serializable]
	public class Class1907
	{
		// Token: 0x06013375 RID: 78709 RVA: 0x002489AB File Offset: 0x00246BAB
		public bool method_0(GClass2204 x)
		{
			return x.AreaType == EAreaType.Generator;
		}

		// Token: 0x06013376 RID: 78710 RVA: 0x002489B6 File Offset: 0x00246BB6
		public bool method_1(QteHandleData qteData)
		{
			return qteData.Requirements != null;
		}

		// Token: 0x06013377 RID: 78711 RVA: 0x002489C1 File Offset: 0x00246BC1
		public Requirement[] method_2(GClass2427 v)
		{
			return v.Requirements;
		}

		// Token: 0x06013378 RID: 78712 RVA: 0x002489C9 File Offset: 0x00246BC9
		public GClass1433 method_3(GStruct299 reference)
		{
			return new GClass1433(reference.Item, reference.Count);
		}

		// Token: 0x06013379 RID: 78713 RVA: 0x002489DD File Offset: 0x00246BDD
		public Profile.TraderInfo method_4(TraderClass trader)
		{
			return trader.Info;
		}

		// Token: 0x0601337A RID: 78714 RVA: 0x002489E5 File Offset: 0x00246BE5
		public IEnumerable<GClass2358> method_5(GClass2362 x)
		{
			return x.Items;
		}

		// Token: 0x0601337B RID: 78715 RVA: 0x002489ED File Offset: 0x00246BED
		public bool method_6(AreaData v)
		{
			return v.Template.Type == EAreaType.ShootingRange;
		}

		// Token: 0x0400FD88 RID: 64904
		public static readonly HideoutClass.Class1907 class1907_0 = new HideoutClass.Class1907();

		// Token: 0x0400FD89 RID: 64905
		public static Func<GClass2204, bool> func_0;

		// Token: 0x0400FD8A RID: 64906
		public static Func<QteHandleData, bool> func_1;

		// Token: 0x0400FD8B RID: 64907
		public static Func<GClass2427, Requirement[]> func_2;

		// Token: 0x0400FD8C RID: 64908
		public static Func<GStruct299, GClass1433> func_3;

		// Token: 0x0400FD8D RID: 64909
		public static Func<TraderClass, Profile.TraderInfo> func_4;

		// Token: 0x0400FD8E RID: 64910
		public static Func<GClass2362, IEnumerable<GClass2358>> func_5;

		// Token: 0x0400FD8F RID: 64911
		public static Func<AreaData, bool> func_6;
	}

	// Token: 0x02002D67 RID: 11623
	[CompilerGenerated]
	[Serializable]
	public class Class1908<T> where T : Item
	{
		// Token: 0x0601337E RID: 78718 RVA: 0x00248A12 File Offset: 0x00246C12
		public MongoID method_0(Item item)
		{
			return item.TemplateId;
		}

		// Token: 0x0601337F RID: 78719 RVA: 0x00248A1A File Offset: 0x00246C1A
		public bool method_1(Item item)
		{
			return item.SpawnedInSession;
		}

		// Token: 0x0400FD90 RID: 64912
		public static readonly HideoutClass.Class1908<T> class1908_0 = new HideoutClass.Class1908<T>();

		// Token: 0x0400FD91 RID: 64913
		public static Func<Item, MongoID> func_0;

		// Token: 0x0400FD92 RID: 64914
		public static Func<Item, bool> func_1;
	}

	// Token: 0x02002D68 RID: 11624
	[CompilerGenerated]
	public class Class1909
	{
		// Token: 0x06013381 RID: 78721 RVA: 0x00248A2A File Offset: 0x00246C2A
		public bool method_0(GClass2204 areaInfo)
		{
			return areaInfo.AreaType == this.areaTemplate.Type;
		}

		// Token: 0x06013382 RID: 78722 RVA: 0x00248A3F File Offset: 0x00246C3F
		public bool method_1(AreaData data)
		{
			return data.Template.Type == this.areaTemplate.Type;
		}

		// Token: 0x0400FD93 RID: 64915
		public AreaTemplate areaTemplate;
	}

	// Token: 0x02002D69 RID: 11625
	[CompilerGenerated]
	public class Class1910
	{
		// Token: 0x06013384 RID: 78724 RVA: 0x00248A61 File Offset: 0x00246C61
		public bool method_0(GClass2204 a)
		{
			return a.AreaType == this.areaInfo.AreaType;
		}

		// Token: 0x0400FD94 RID: 64916
		public GClass2204 areaInfo;
	}

	// Token: 0x02002D6A RID: 11626
	[CompilerGenerated]
	public class Class1911
	{
		// Token: 0x06013386 RID: 78726 RVA: 0x006B9FB4 File Offset: 0x006B81B4
		public void method_0()
		{
			this.inventoryController.AddItemEvent -= this.HideoutClass.method_26;
			this.inventoryController.RemoveItemEvent -= this.HideoutClass.method_27;
			this.inventoryController.RefreshItemEvent -= this.HideoutClass.method_28;
			this.profile.Skills.OnSkillLevelChanged -= this.HideoutClass.method_10;
			this.profile.OnTraderLoyaltyChanged -= this.HideoutClass.method_11;
		}

		// Token: 0x06013387 RID: 78727 RVA: 0x00248A7E File Offset: 0x00246C7E
		public void method_1()
		{
			this.energyController.OnEnergyGenerationChanged -= this.HideoutClass.ProductionController.EnergySupplyChanged;
			this.energyController.OnEnergyGenerationChanged -= this.HideoutClass.method_20;
		}

		// Token: 0x0400FD95 RID: 64917
		public InventoryController inventoryController;

		// Token: 0x0400FD96 RID: 64918
		public HideoutClass HideoutClass;

		// Token: 0x0400FD97 RID: 64919
		public Profile profile;

		// Token: 0x0400FD98 RID: 64920
		public EnergyControllerClass energyController;
	}

	// Token: 0x02002D6B RID: 11627
	[CompilerGenerated]
	public class Class1912
	{
		// Token: 0x06013389 RID: 78729 RVA: 0x00248AC5 File Offset: 0x00246CC5
		public void method_0()
		{
			this.HideoutClass.method_9(this.areaData);
		}

		// Token: 0x0601338A RID: 78730 RVA: 0x00248AD8 File Offset: 0x00246CD8
		public bool method_1(GClass2204 info)
		{
			return info.AreaType == this.areaData.Template.Type;
		}

		// Token: 0x0601338B RID: 78731 RVA: 0x00248AF2 File Offset: 0x00246CF2
		public void method_2(bool silent)
		{
			this.HideoutClass.method_37();
		}

		// Token: 0x0400FD99 RID: 64921
		public HideoutClass HideoutClass;

		// Token: 0x0400FD9A RID: 64922
		public AreaData areaData;
	}

	// Token: 0x02002D6C RID: 11628
	[CompilerGenerated]
	public class Class1913
	{
		// Token: 0x0601338D RID: 78733 RVA: 0x00248B07 File Offset: 0x00246D07
		public bool method_0(AreaData x)
		{
			return x.Template.Id == this.areaData.ParentAreaId;
		}

		// Token: 0x0400FD9B RID: 64923
		public AreaData areaData;
	}

	// Token: 0x02002D6D RID: 11629
	[CompilerGenerated]
	public class Class1914
	{
		// Token: 0x0601338F RID: 78735 RVA: 0x00248B2C File Offset: 0x00246D2C
		public bool method_0(Requirement requirement)
		{
			return requirement.SourceAreaType != this.areaData.Template.Type;
		}

		// Token: 0x0400FD9C RID: 64924
		public AreaData areaData;
	}

	// Token: 0x02002D6E RID: 11630
	[CompilerGenerated]
	public class Class1915
	{
		// Token: 0x06013391 RID: 78737 RVA: 0x00248B51 File Offset: 0x00246D51
		public bool method_0(AreaTemplate v)
		{
			return v.Type == this.areaTemplate.Type;
		}

		// Token: 0x06013392 RID: 78738 RVA: 0x00248B66 File Offset: 0x00246D66
		public bool method_1(QteData qteData)
		{
			return qteData.AreaType == this.areaTemplate.Type;
		}

		// Token: 0x0400FD9D RID: 64925
		public AreaTemplate areaTemplate;

		// Token: 0x0400FD9E RID: 64926
		public HideoutClass HideoutClass;
	}

	// Token: 0x02002D6F RID: 11631
	[CompilerGenerated]
	public class Class1916
	{
		// Token: 0x06013394 RID: 78740 RVA: 0x00248B83 File Offset: 0x00246D83
		public void method_0(bool selected)
		{
			this.class1915_0.HideoutClass.method_16(this.data.Template.Type, selected);
		}

		// Token: 0x0400FD9F RID: 64927
		public AreaData data;

		// Token: 0x0400FDA0 RID: 64928
		public HideoutClass.Class1915 class1915_0;
	}

	// Token: 0x02002D70 RID: 11632
	[CompilerGenerated]
	public class Class1917
	{
		// Token: 0x06013396 RID: 78742 RVA: 0x00248BAE File Offset: 0x00246DAE
		public bool method_0(QteData qteData)
		{
			return qteData.AreaLevel == this.level;
		}

		// Token: 0x0400FDA1 RID: 64929
		public int level;
	}

	// Token: 0x02002D71 RID: 11633
	[CompilerGenerated]
	public class Class1918
	{
		// Token: 0x06013398 RID: 78744 RVA: 0x00248BC6 File Offset: 0x00246DC6
		public bool method_0(GClass2440 scheme)
		{
			return scheme.areaType == (int)this.type;
		}

		// Token: 0x0400FDA2 RID: 64930
		public EAreaType type;
	}

	// Token: 0x02002D72 RID: 11634
	[CompilerGenerated]
	public class Class1919
	{
		// Token: 0x0601339A RID: 78746 RVA: 0x00248BDE File Offset: 0x00246DDE
		public bool method_0(Item playerItem)
		{
			return playerItem.Id == this.itemReference.id;
		}

		// Token: 0x0400FDA3 RID: 64931
		public GClass1433 itemReference;
	}

	// Token: 0x02002D73 RID: 11635
	[CompilerGenerated]
	public class Class1920
	{
		// Token: 0x0601339C RID: 78748 RVA: 0x00248BFE File Offset: 0x00246DFE
		public bool method_0(GClass2204 a)
		{
			return a.Type == this.type;
		}

		// Token: 0x0601339D RID: 78749 RVA: 0x00248C0E File Offset: 0x00246E0E
		public bool method_1(AreaData data)
		{
			return data.Template.Type == this.areaType;
		}

		// Token: 0x0400FDA4 RID: 64932
		public int type;

		// Token: 0x0400FDA5 RID: 64933
		public EAreaType areaType;
	}

	// Token: 0x02002D74 RID: 11636
	[CompilerGenerated]
	public class Class1921<T> where T : Item
	{
		// Token: 0x0601339F RID: 78751 RVA: 0x00248C2B File Offset: 0x00246E2B
		public bool method_0(Item item)
		{
			return this.templateIdFilter.Contains(item.TemplateId);
		}

		// Token: 0x060133A0 RID: 78752 RVA: 0x00248C3E File Offset: 0x00246E3E
		public bool method_1(Item item)
		{
			return this.HideoutClass.ISession.Profile.Examined(item);
		}

		// Token: 0x0400FDA6 RID: 64934
		public IEnumerable<MongoID> templateIdFilter;

		// Token: 0x0400FDA7 RID: 64935
		public HideoutClass HideoutClass;
	}

	// Token: 0x02002D75 RID: 11637
	[CompilerGenerated]
	public class Class1922
	{
		// Token: 0x060133A2 RID: 78754 RVA: 0x00248C5E File Offset: 0x00246E5E
		public void method_0(IResult result)
		{
			this.HideoutClass.List_4.Remove(this.templateItem);
			if (result.Succeed)
			{
				this.HideoutClass.method_24();
			}
			Action action = this.onComplete;
			if (action == null)
			{
				return;
			}
			action();
		}

		// Token: 0x0400FDA8 RID: 64936
		public HideoutClass HideoutClass;

		// Token: 0x0400FDA9 RID: 64937
		public Item templateItem;

		// Token: 0x0400FDAA RID: 64938
		public Action onComplete;
	}

	// Token: 0x02002D76 RID: 11638
	[CompilerGenerated]
	public class Class1923
	{
		// Token: 0x060133A4 RID: 78756 RVA: 0x006BA054 File Offset: 0x006B8254
		public void method_0(GEventArgs2 args)
		{
			if (args.Status != CommandStatus.Succeed)
			{
				return;
			}
			Item item = args.Item;
			ItemAddress currentAddress = item.CurrentAddress;
			EFT.InventoryLogic.IContainer container = (currentAddress != null) ? currentAddress.Container : null;
			if (item.SpawnedInSession && container != null && !container.MergesWithChildren() && !(container.ParentItem.Id != this.stashId))
			{
				this.producedItems.Add(item);
				this.behaviour.ShowNotification(EHideoutNotificationType.ItemCollected, item);
				return;
			}
		}

		// Token: 0x0400FDAB RID: 64939
		public string stashId;

		// Token: 0x0400FDAC RID: 64940
		public List<Item> producedItems;

		// Token: 0x0400FDAD RID: 64941
		public GClass2447 behaviour;
	}

	// Token: 0x02002D77 RID: 11639
	[CompilerGenerated]
	public class Class1924
	{
		// Token: 0x060133A6 RID: 78758 RVA: 0x00248CAA File Offset: 0x00246EAA
		public bool method_0(AreaData data)
		{
			return data.Template.Type == this.areaType;
		}

		// Token: 0x060133A7 RID: 78759 RVA: 0x00248CBF File Offset: 0x00246EBF
		public bool method_1(AreaData data)
		{
			return data.Template.Type == this.areaType;
		}

		// Token: 0x060133A8 RID: 78760 RVA: 0x00248CD4 File Offset: 0x00246ED4
		public bool method_2(AreaData data)
		{
			return data.Template.Type == this.areaType;
		}

		// Token: 0x0400FDAE RID: 64942
		public EAreaType areaType;
	}

	// Token: 0x02002D78 RID: 11640
	[CompilerGenerated]
	public class Class1925
	{
		// Token: 0x060133AA RID: 78762 RVA: 0x00248CF1 File Offset: 0x00246EF1
		public bool method_0(AreaData data)
		{
			return data.Template.Type == this.type;
		}

		// Token: 0x0400FDAF RID: 64943
		public EAreaType type;
	}
}
