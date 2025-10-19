using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.Communications;
using EFT.Hideout;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x020013CE RID: 5070
public abstract class GClass2431 : GInterface229
{
	// Token: 0x170017FD RID: 6141
	// (get) Token: 0x0600A268 RID: 41576 RVA: 0x001E3F8E File Offset: 0x001E218E
	// (set) Token: 0x0600A269 RID: 41577 RVA: 0x001E3F96 File Offset: 0x001E2196
	public EAreaType AreaType { get; set; }

	// Token: 0x170017FE RID: 6142
	// (get) Token: 0x0600A26A RID: 41578 RVA: 0x001E3F9F File Offset: 0x001E219F
	// (set) Token: 0x0600A26B RID: 41579 RVA: 0x001E3FA7 File Offset: 0x001E21A7
	public string LastRecipe { get; set; }

	// Token: 0x170017FF RID: 6143
	// (get) Token: 0x0600A26C RID: 41580 RVA: 0x001E3FB0 File Offset: 0x001E21B0
	public EnergyControllerClass EnergyControllerClass
	{
		get
		{
			if (this.EnergyControllerClass_1 == null)
			{
				this.EnergyControllerClass_1 = Singleton<HideoutClass>.Instance.EnergyController;
			}
			return this.EnergyControllerClass_1;
		}
	}

	// Token: 0x14000265 RID: 613
	// (add) Token: 0x0600A26D RID: 41581 RVA: 0x004E88D8 File Offset: 0x004E6AD8
	// (remove) Token: 0x0600A26E RID: 41582 RVA: 0x004E8910 File Offset: 0x004E6B10
	public event Action OnProductionSpeedChanged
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

	// Token: 0x14000266 RID: 614
	// (add) Token: 0x0600A26F RID: 41583 RVA: 0x004E8948 File Offset: 0x004E6B48
	// (remove) Token: 0x0600A270 RID: 41584 RVA: 0x004E8980 File Offset: 0x004E6B80
	public event Action OnWorkingStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000267 RID: 615
	// (add) Token: 0x0600A271 RID: 41585 RVA: 0x004E89B8 File Offset: 0x004E6BB8
	// (remove) Token: 0x0600A272 RID: 41586 RVA: 0x004E89F0 File Offset: 0x004E6BF0
	public event Action OnProduceStatusChanged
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

	// Token: 0x14000268 RID: 616
	// (add) Token: 0x0600A273 RID: 41587 RVA: 0x004E8A28 File Offset: 0x004E6C28
	// (remove) Token: 0x0600A274 RID: 41588 RVA: 0x004E8A60 File Offset: 0x004E6C60
	public event Action<GClass2431, GClass2438> OnProductionStarted
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2431, GClass2438> action = this.action_3;
			Action<GClass2431, GClass2438> action2;
			do
			{
				action2 = action;
				Action<GClass2431, GClass2438> value2 = (Action<GClass2431, GClass2438>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431, GClass2438>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2431, GClass2438> action = this.action_3;
			Action<GClass2431, GClass2438> action2;
			do
			{
				action2 = action;
				Action<GClass2431, GClass2438> value2 = (Action<GClass2431, GClass2438>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431, GClass2438>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000269 RID: 617
	// (add) Token: 0x0600A275 RID: 41589 RVA: 0x004E8A98 File Offset: 0x004E6C98
	// (remove) Token: 0x0600A276 RID: 41590 RVA: 0x004E8AD0 File Offset: 0x004E6CD0
	public event Action<GClass2431, Item[], GClass2438> OnProductionComplete
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2431, Item[], GClass2438> action = this.action_4;
			Action<GClass2431, Item[], GClass2438> action2;
			do
			{
				action2 = action;
				Action<GClass2431, Item[], GClass2438> value2 = (Action<GClass2431, Item[], GClass2438>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431, Item[], GClass2438>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2431, Item[], GClass2438> action = this.action_4;
			Action<GClass2431, Item[], GClass2438> action2;
			do
			{
				action2 = action;
				Action<GClass2431, Item[], GClass2438> value2 = (Action<GClass2431, Item[], GClass2438>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431, Item[], GClass2438>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400026A RID: 618
	// (add) Token: 0x0600A277 RID: 41591 RVA: 0x004E8B08 File Offset: 0x004E6D08
	// (remove) Token: 0x0600A278 RID: 41592 RVA: 0x004E8B40 File Offset: 0x004E6D40
	public event Action<IEnumerable<Item>> OnGetProducedItems
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<Item>> action = this.action_5;
			Action<IEnumerable<Item>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<Item>> value2 = (Action<IEnumerable<Item>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<Item>>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<Item>> action = this.action_5;
			Action<IEnumerable<Item>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<Item>> value2 = (Action<IEnumerable<Item>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<Item>>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400026B RID: 619
	// (add) Token: 0x0600A279 RID: 41593 RVA: 0x004E8B78 File Offset: 0x004E6D78
	// (remove) Token: 0x0600A27A RID: 41594 RVA: 0x004E8BB0 File Offset: 0x004E6DB0
	public event Action OnDataChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_6;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_6;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400026C RID: 620
	// (add) Token: 0x0600A27B RID: 41595 RVA: 0x004E8BE8 File Offset: 0x004E6DE8
	// (remove) Token: 0x0600A27C RID: 41596 RVA: 0x004E8C20 File Offset: 0x004E6E20
	public event Action<Item> OnItemChanged
	{
		[CompilerGenerated]
		add
		{
			Action<Item> action = this.action_7;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Item> action = this.action_7;
			Action<Item> action2;
			do
			{
				action2 = action;
				Action<Item> value2 = (Action<Item>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Item>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001800 RID: 6144
	// (get) Token: 0x0600A27D RID: 41597 RVA: 0x001E3FD0 File Offset: 0x001E21D0
	// (set) Token: 0x0600A27E RID: 41598 RVA: 0x001E3FD8 File Offset: 0x001E21D8
	public Dictionary<string, ProductionBuildAbstractClass> Schemes { get; set; }

	// Token: 0x17001801 RID: 6145
	// (get) Token: 0x0600A27F RID: 41599 RVA: 0x001E3FE1 File Offset: 0x001E21E1
	public Dictionary<string, GClass2438> ProducingItems { get; } = new Dictionary<string, GClass2438>();

	// Token: 0x17001802 RID: 6146
	// (get) Token: 0x0600A280 RID: 41600 RVA: 0x001E3FE9 File Offset: 0x001E21E9
	// (set) Token: 0x0600A281 RID: 41601 RVA: 0x001E3FF1 File Offset: 0x001E21F1
	public Dictionary<string, string> DecryptedCodeProductionStorage { get; set; } = new Dictionary<string, string>();

	// Token: 0x0600A282 RID: 41602 RVA: 0x001E3FFA File Offset: 0x001E21FA
	public int GetErrorsCount()
	{
		return this.Dictionary_2.Count(new Func<KeyValuePair<string, GClass2438>, bool>(GClass2431.Class1934.class1934_0.method_0));
	}

	// Token: 0x0600A283 RID: 41603 RVA: 0x001E4026 File Offset: 0x001E2226
	public int GetErrorsCountRaw()
	{
		return this.Dictionary_2.Count;
	}

	// Token: 0x0600A284 RID: 41604 RVA: 0x004E8C58 File Offset: 0x004E6E58
	public void SetErrorsChecked()
	{
		foreach (KeyValuePair<string, GClass2438> keyValuePair in this.Dictionary_2)
		{
			if (!keyValuePair.Value.ErrorChecked)
			{
				keyValuePair.Value.ErrorChecked = true;
				Action action = this.action_2;
				if (action != null)
				{
					action();
				}
			}
		}
	}

	// Token: 0x0600A285 RID: 41605 RVA: 0x001E4033 File Offset: 0x001E2233
	public EProductionState GetProductionState(string schemeId)
	{
		if (!this.Dictionary_2.ContainsKey(schemeId))
		{
			return EProductionState.Active;
		}
		return EProductionState.Error;
	}

	// Token: 0x17001803 RID: 6147
	// (get) Token: 0x0600A286 RID: 41606 RVA: 0x004E8CD4 File Offset: 0x004E6ED4
	public GClass2438 ClosestToEndProducingItem
	{
		get
		{
			if (this.ProducingItems.Count <= 1)
			{
				return this.ProducingItems.Values.FirstOrDefault<GClass2438>();
			}
			float num = float.MaxValue;
			GClass2438 result = null;
			foreach (GClass2438 gclass in this.ProducingItems.Values)
			{
				float estimatedTimeLeft = gclass.EstimatedTimeLeft;
				if (num > estimatedTimeLeft)
				{
					num = estimatedTimeLeft;
					result = gclass;
				}
			}
			return result;
		}
	}

	// Token: 0x17001804 RID: 6148
	// (get) Token: 0x0600A287 RID: 41607 RVA: 0x001E4046 File Offset: 0x001E2246
	public virtual bool IsWorking
	{
		get
		{
			return this.ProducingItems.Count != 0 && this.ProductionSpeedCoefficient.Positive();
		}
	}

	// Token: 0x17001805 RID: 6149
	// (get) Token: 0x0600A288 RID: 41608 RVA: 0x001E4062 File Offset: 0x001E2262
	// (set) Token: 0x0600A289 RID: 41609 RVA: 0x001E406A File Offset: 0x001E226A
	public bool IsFulfilled { get; set; }

	// Token: 0x17001806 RID: 6150
	// (get) Token: 0x0600A28A RID: 41610 RVA: 0x001E4073 File Offset: 0x001E2273
	// (set) Token: 0x0600A28B RID: 41611 RVA: 0x001E407B File Offset: 0x001E227B
	public int Int32_0 { get; set; } = 1;

	// Token: 0x17001807 RID: 6151
	// (get) Token: 0x0600A28C RID: 41612 RVA: 0x004E8D60 File Offset: 0x004E6F60
	public virtual ICompleteItemsStorage CompleteItemsStorage
	{
		get
		{
			ICompleteItemsStorage result;
			if ((result = this.ICompleteItemsStorage) == null)
			{
				result = (this.ICompleteItemsStorage = new GClass2430());
			}
			return result;
		}
	}

	// Token: 0x17001808 RID: 6152
	// (get) Token: 0x0600A28D RID: 41613 RVA: 0x001E4084 File Offset: 0x001E2284
	// (set) Token: 0x0600A28E RID: 41614 RVA: 0x001E408C File Offset: 0x001E228C
	public AreaData AreaData_0 { get; set; }

	// Token: 0x17001809 RID: 6153
	// (get) Token: 0x0600A28F RID: 41615 RVA: 0x001E4095 File Offset: 0x001E2295
	public virtual bool HasCompletedItems
	{
		get
		{
			return this.CompleteItemsStorage.AnyItemsReady;
		}
	}

	// Token: 0x1700180A RID: 6154
	// (get) Token: 0x0600A290 RID: 41616 RVA: 0x001E40A2 File Offset: 0x001E22A2
	public virtual int CompleteItemsCount
	{
		get
		{
			return this.CompleteItemsStorage.CompleteItemsCount;
		}
	}

	// Token: 0x1700180B RID: 6155
	// (get) Token: 0x0600A291 RID: 41617 RVA: 0x001E40AF File Offset: 0x001E22AF
	// (set) Token: 0x0600A292 RID: 41618 RVA: 0x004E8D88 File Offset: 0x004E6F88
	public virtual float ProductionSpeedCoefficient
	{
		get
		{
			return this.Float_0;
		}
		set
		{
			if (Math.Abs(this.Float_0 - value) < Mathf.Epsilon)
			{
				return;
			}
			float productionSpeedCoefficient = this.ProductionSpeedCoefficient;
			this.Float_0 = value;
			float productionSpeedCoefficient2 = this.ProductionSpeedCoefficient;
			if (Math.Abs(productionSpeedCoefficient - productionSpeedCoefficient2) < Mathf.Epsilon)
			{
				return;
			}
			this.method_11();
			if (productionSpeedCoefficient.IsZero() || productionSpeedCoefficient2.IsZero())
			{
				this.method_10();
			}
		}
	}

	// Token: 0x1700180C RID: 6156
	// (get) Token: 0x0600A293 RID: 41619 RVA: 0x001E40B7 File Offset: 0x001E22B7
	public virtual float ReductionCoefficient
	{
		get
		{
			return 1f - this.TimeReduction;
		}
	}

	// Token: 0x1700180D RID: 6157
	// (get) Token: 0x0600A294 RID: 41620 RVA: 0x001E40C5 File Offset: 0x001E22C5
	// (set) Token: 0x0600A295 RID: 41621 RVA: 0x001E40CD File Offset: 0x001E22CD
	public float TimeReduction { get; set; }

	// Token: 0x1700180E RID: 6158
	// (get) Token: 0x0600A296 RID: 41622 RVA: 0x001E40D6 File Offset: 0x001E22D6
	public HideoutClass HideoutClass { get; }

	// Token: 0x0600A297 RID: 41623 RVA: 0x001E40DE File Offset: 0x001E22DE
	public virtual bool CanStartByProductionCount()
	{
		return this.ProducingItems.Count(new Func<KeyValuePair<string, GClass2438>, bool>(GClass2431.Class1934.class1934_0.method_1)) + this.CompleteItemsStorage.CompleteItemsCount < this.Int32_0;
	}

	// Token: 0x1700180F RID: 6159
	// (get) Token: 0x0600A298 RID: 41624 RVA: 0x001E411E File Offset: 0x001E231E
	// (set) Token: 0x0600A299 RID: 41625 RVA: 0x001E4126 File Offset: 0x001E2326
	public virtual bool CanStart { get; set; }

	// Token: 0x17001810 RID: 6160
	// (get) Token: 0x0600A29A RID: 41626 RVA: 0x001E412F File Offset: 0x001E232F
	public virtual EHideoutNotificationType NotificationType
	{
		get
		{
			return EHideoutNotificationType.ItemReady;
		}
	}

	// Token: 0x17001811 RID: 6161
	// (get) Token: 0x0600A29B RID: 41627 RVA: 0x001E4132 File Offset: 0x001E2332
	// (set) Token: 0x0600A29C RID: 41628 RVA: 0x001E413A File Offset: 0x001E233A
	public bool Boolean_0 { get; set; }

	// Token: 0x0600A29D RID: 41629 RVA: 0x004E8DEC File Offset: 0x004E6FEC
	public GClass2431()
	{
		this.HideoutClass = Singleton<HideoutClass>.Instance;
	}

	// Token: 0x0600A29E RID: 41630 RVA: 0x004E8E40 File Offset: 0x004E7040
	public static List<GClass2431> GetProducer(AreaData data, GClass2204 areaInfo, List<HideoutProductionsDataClass> productionData, IEnumerable<ProductionBuildAbstractClass> schemes, SkillManager skillManager, Profile.FenceTraderInfo fenceInfo)
	{
		List<GClass2431> list = new List<GClass2431>();
		bool boolean_ = data.Template.Type == EAreaType.WaterCollector;
		bool flag = schemes.Any(new Func<ProductionBuildAbstractClass, bool>(GClass2431.Class1934.class1934_0.method_2));
		bool flag2 = schemes.Any(new Func<ProductionBuildAbstractClass, bool>(GClass2431.Class1934.class1934_0.method_3));
		if (flag)
		{
			if (data.Template.Type == EAreaType.BitcoinFarm)
			{
				list.Add(new GClass2435());
			}
			else
			{
				list.Add(new GClass2434());
			}
		}
		if (flag2)
		{
			EAreaType type = data.Template.Type;
			if (type != EAreaType.ScavCase)
			{
				if (type != EAreaType.CircleOfCultists)
				{
					list.Add(new GClass2433());
				}
				else
				{
					list.Add(new GClass2432());
				}
			}
			else
			{
				list.Add(new GClass2436(fenceInfo));
			}
		}
		foreach (GClass2431 gclass in list)
		{
			gclass.AreaType = data.Template.Type;
			gclass.Boolean_0 = boolean_;
			gclass.OnProductionComplete += data.SetProducedItemsHandler;
			gclass.OnGetProducedItems += data.GetProducedItemsHandler;
			gclass.InitDetails(data);
			gclass.InitAreaDataEarly(data);
			gclass.InitAreaDataLate(data);
			gclass.ApplySkillsAndBuffsOnInit(skillManager);
			gclass.InitInfo(areaInfo);
			gclass.InitProduction(productionData);
		}
		return list;
	}

	// Token: 0x0600A29F RID: 41631 RVA: 0x001E4143 File Offset: 0x001E2343
	public bool CanStartScheme(GClass2440 scheme)
	{
		return !scheme.needFuelForAllProductionTime || this.EnergyControllerClass.IsEnergyGenerationOn;
	}

	// Token: 0x0600A2A0 RID: 41632 RVA: 0x001E415A File Offset: 0x001E235A
	public virtual void InitInfo(GClass2204 areaInfo)
	{
		this.LastRecipe = areaInfo.LastRecipe;
	}

	// Token: 0x0600A2A1 RID: 41633 RVA: 0x004E8FB8 File Offset: 0x004E71B8
	public virtual void InitProduction(List<HideoutProductionsDataClass> productions)
	{
		if (productions == null)
		{
			return;
		}
		foreach (HideoutProductionsDataClass hideoutProductionsDataClass in productions)
		{
			ProductionBuildAbstractClass activeScheme;
			if (this.Schemes.TryGetValue(hideoutProductionsDataClass.RecipeId, out activeScheme))
			{
				this.method_1(hideoutProductionsDataClass, activeScheme);
				this.method_0(hideoutProductionsDataClass, activeScheme);
				this.method_2(hideoutProductionsDataClass);
				this.method_5();
			}
		}
	}

	// Token: 0x0600A2A2 RID: 41634 RVA: 0x001E4168 File Offset: 0x001E2368
	public virtual bool ShouldCreateProductionItemOnInit(HideoutProductionsDataClass productionData, ProductionBuildAbstractClass activeScheme)
	{
		return activeScheme != null && productionData.InProgress;
	}

	// Token: 0x0600A2A3 RID: 41635 RVA: 0x004E9038 File Offset: 0x004E7238
	public void method_0(HideoutProductionsDataClass productionData, ProductionBuildAbstractClass activeScheme)
	{
		if (!productionData.Interrupted)
		{
			this.Dictionary_2.Remove(activeScheme._id);
			this.method_10();
			Action action = this.action_2;
			if (action == null)
			{
				return;
			}
			action();
			return;
		}
		else
		{
			if (this.Dictionary_2.ContainsKey(activeScheme._id))
			{
				return;
			}
			GClass2438 producingItem = activeScheme.GetProducingItem(this.ProductionSpeedCoefficient, 1f);
			producingItem.UpdateFromProductionData(productionData);
			this.Dictionary_2.Add(activeScheme._id, producingItem);
			this.ProducingItems.Remove(activeScheme._id);
			this.method_10();
			Action action2 = this.action_2;
			if (action2 == null)
			{
				return;
			}
			action2();
			return;
		}
	}

	// Token: 0x0600A2A4 RID: 41636 RVA: 0x004E90E0 File Offset: 0x004E72E0
	public void method_1(HideoutProductionsDataClass productionData, ProductionBuildAbstractClass activeScheme)
	{
		if (productionData.Interrupted)
		{
			return;
		}
		if (!this.ShouldCreateProductionItemOnInit(productionData, activeScheme))
		{
			return;
		}
		GClass2438 producingItem = activeScheme.GetProducingItem(this.ProductionSpeedCoefficient, 1f);
		producingItem.UpdateFromProductionData(productionData);
		this.AddProducingItem(producingItem);
		this.SetDetailsData();
	}

	// Token: 0x0600A2A5 RID: 41637 RVA: 0x004E9128 File Offset: 0x004E7328
	public void method_2(HideoutProductionsDataClass productionData)
	{
		if (!productionData.Code.IsNullOrEmpty())
		{
			string a;
			if (!productionData.InProgress && this.DecryptedCodeProductionStorage.TryGetValue(productionData.RecipeId, out a))
			{
				NotificationManagerClass.DisplayNotification((!(a == productionData.Code) || productionData.Decoded) ? new GClass2551("Hideout/Production/Decryption/Success".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, null) : new GClass2551("Hideout/Production/Decryption/Fail".Localized(null), ENotificationDurationType.Default, ENotificationIconType.Default, new Color?(Color.red)));
			}
			this.DecryptedCodeProductionStorage[productionData.RecipeId] = productionData.Code;
			if (productionData.AvailableForFinish)
			{
				ProductionBuildAbstractClass scheme;
				if (!this.Schemes.TryGetValue(productionData.RecipeId, out scheme))
				{
					throw new Exception("Scheme with id " + productionData.RecipeId + " has not been found.");
				}
				this.CreateCompleteItem(scheme);
				return;
			}
		}
		FlatItemsDataClass[] products = productionData.Products;
		if (products != null && products.Length == 0)
		{
			return;
		}
		Dictionary<string, Item> items = Singleton<ItemFactoryClass>.Instance.FlatItemsToTree(productionData.Products, false, null).Items;
		if (items != null && items.Count != 0)
		{
			int completeTime = productionData.StartTimestamp + productionData.ProductionTime;
			this.CompleteItemsStorage.SetItems(productionData.RecipeId, items.Values, completeTime);
			return;
		}
	}

	// Token: 0x0600A2A6 RID: 41638 RVA: 0x004E9270 File Offset: 0x004E7470
	public virtual void StartProducing(ProductionBuildAbstractClass scheme)
	{
		GClass2438 producingItem = scheme.GetProducingItem(this.ProductionSpeedCoefficient, this.ReductionCoefficient);
		this.AddProducingItem(producingItem);
		this.Gclass2448_1.IsActive = true;
		this.Gclass2448_1.Time = producingItem.EstimatedTimeInt;
		this.method_7(producingItem);
	}

	// Token: 0x0600A2A7 RID: 41639 RVA: 0x004E92BC File Offset: 0x004E74BC
	public virtual bool TryUpdateProduction(string schemeId, HideoutProductionsDataClass productionData)
	{
		ProductionBuildAbstractClass activeScheme;
		if (!this.Schemes.TryGetValue(schemeId, out activeScheme))
		{
			return false;
		}
		if (productionData == null)
		{
			this.ProducingItems.Remove(schemeId);
			this.Dictionary_2.Remove(schemeId);
			Action action = this.action_2;
			if (action != null)
			{
				action();
			}
			return true;
		}
		GClass2438 gclass;
		if (!this.ProducingItems.TryGetValue(schemeId, out gclass))
		{
			this.method_1(productionData, activeScheme);
		}
		else
		{
			gclass.UpdateFromProductionData(productionData);
		}
		this.method_0(productionData, activeScheme);
		this.method_2(productionData);
		this.method_5();
		return true;
	}

	// Token: 0x0600A2A8 RID: 41640 RVA: 0x004E9344 File Offset: 0x004E7544
	public virtual void GetItems(string schemeId)
	{
		List<Item> items = this.CompleteItemsStorage.GetItems(schemeId);
		if (items.IsNullOrEmpty<Item>())
		{
			return;
		}
		this.CompleteItemsStorage.Clear(schemeId);
		this.method_6(items.ToArray());
		this.Gclass2448_0.IsActive = false;
		this.IsFulfilled = false;
	}

	// Token: 0x0600A2A9 RID: 41641 RVA: 0x004E9394 File Offset: 0x004E7594
	public virtual void InitDetails(AreaData data)
	{
		this.Gclass2449_0 = data.Template.AreaBehaviour.DetailsGroup;
		this.Gclass2449_0.Clear();
		this.Gclass2448_1 = new GClass2448
		{
			Type = EDetailsType.Producing
		};
		this.Gclass2448_0 = new GClass2448
		{
			Type = EDetailsType.ItemsReady
		};
		this.Gclass2449_0.Add(this.Gclass2448_1);
		this.Gclass2449_0.Add(this.Gclass2448_0);
	}

	// Token: 0x0600A2AA RID: 41642 RVA: 0x004E9408 File Offset: 0x004E7608
	public virtual void InitAreaDataEarly(AreaData data)
	{
		this.AreaData_0 = data;
		Dictionary<string, ProductionBuildAbstractClass> dictionary;
		if (!(this is GClass2434))
		{
			dictionary = data.CurrentStage.Production.Data.Where(new Func<ProductionBuildAbstractClass, bool>(GClass2431.Class1934.class1934_0.method_7)).ToDictionary(new Func<ProductionBuildAbstractClass, string>(GClass2431.Class1934.class1934_0.method_8), new Func<ProductionBuildAbstractClass, ProductionBuildAbstractClass>(GClass2431.Class1934.class1934_0.method_9));
		}
		else
		{
			dictionary = data.CurrentStage.Production.Data.Where(new Func<ProductionBuildAbstractClass, bool>(GClass2431.Class1934.class1934_0.method_4)).ToDictionary(new Func<ProductionBuildAbstractClass, string>(GClass2431.Class1934.class1934_0.method_5), new Func<ProductionBuildAbstractClass, ProductionBuildAbstractClass>(GClass2431.Class1934.class1934_0.method_6));
		}
		Dictionary<string, ProductionBuildAbstractClass> first = dictionary;
		Dictionary<string, ProductionBuildAbstractClass> second = data.CurrentStage.Decryption.Data.ToDictionary(new Func<ProductionBuildAbstractClass, string>(GClass2431.Class1934.class1934_0.method_10), new Func<ProductionBuildAbstractClass, ProductionBuildAbstractClass>(GClass2431.Class1934.class1934_0.method_11));
		this.Schemes = first.Concat(second).ToDictionary(new Func<KeyValuePair<string, ProductionBuildAbstractClass>, string>(GClass2431.Class1934.class1934_0.method_12), new Func<KeyValuePair<string, ProductionBuildAbstractClass>, ProductionBuildAbstractClass>(GClass2431.Class1934.class1934_0.method_13));
		this.CompleteItemsStorage.InitStorage(this.Schemes.Values);
	}

	// Token: 0x0600A2AB RID: 41643 RVA: 0x001E4175 File Offset: 0x001E2375
	public virtual void InitAreaDataLate(AreaData data)
	{
		this.HideoutClass.OnItemChanged += this.method_9;
	}

	// Token: 0x0600A2AC RID: 41644 RVA: 0x001E418E File Offset: 0x001E238E
	public virtual void ApplySkillsAndBuffsOnInit(SkillManager skillManager)
	{
	}

	// Token: 0x0600A2AD RID: 41645 RVA: 0x001E4190 File Offset: 0x001E2390
	public virtual bool PreUpdate(float deltaTime)
	{
		return this.IsWorking;
	}

	// Token: 0x0600A2AE RID: 41646 RVA: 0x001E4198 File Offset: 0x001E2398
	public virtual void UpdateProductionTimeReduction(float value)
	{
		this.TimeReduction = value;
	}

	// Token: 0x0600A2AF RID: 41647 RVA: 0x001E41A1 File Offset: 0x001E23A1
	public double CalculateProductionTime(ProductionBuildAbstractClass scheme)
	{
		return GClass2438.CalculateProductionTime((double)scheme.productionTime, (double)this.ReductionCoefficient);
	}

	// Token: 0x0600A2B0 RID: 41648 RVA: 0x004E95D0 File Offset: 0x004E77D0
	public void method_3()
	{
		if (this.IsFulfilled)
		{
			return;
		}
		bool flag = false;
		foreach (KeyValuePair<string, GClass2438> keyValuePair in this.ProducingItems)
		{
			if (this.Schemes[keyValuePair.Key].needFuelForAllProductionTime && !this.EnergyControllerClass.IsEnergyGenerationOn)
			{
				if (!this.Dictionary_2.ContainsKey(keyValuePair.Key))
				{
					this.Dictionary_2.Add(keyValuePair.Key, keyValuePair.Value);
				}
				flag = true;
			}
		}
		if (flag)
		{
			this.OnError();
		}
	}

	// Token: 0x0600A2B1 RID: 41649 RVA: 0x004E9688 File Offset: 0x004E7888
	public void Update(float deltaTime)
	{
		this.method_3();
		if (!this.PreUpdate(deltaTime))
		{
			return;
		}
		foreach (KeyValuePair<string, GClass2438> keyValuePair in this.ProducingItems)
		{
			if (!this.Dictionary_2.ContainsKey(keyValuePair.Key))
			{
				keyValuePair.Value.Produce();
				this.SetDetailsData();
				if (keyValuePair.Value.Progress >= 1.0)
				{
					this.Dictionary_1.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}
		this.method_4();
	}

	// Token: 0x0600A2B2 RID: 41650 RVA: 0x004E9744 File Offset: 0x004E7944
	public virtual void OnError()
	{
		foreach (KeyValuePair<string, GClass2438> keyValuePair in this.Dictionary_2)
		{
			this.ProducingItems.Remove(keyValuePair.Key);
			keyValuePair.Value.ResetProgress();
		}
		this.method_10();
		Action action = this.action_2;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600A2B3 RID: 41651 RVA: 0x004E97C8 File Offset: 0x004E79C8
	public void method_4()
	{
		if (!this.Dictionary_1.Any<KeyValuePair<string, GClass2438>>())
		{
			return;
		}
		foreach (KeyValuePair<string, GClass2438> keyValuePair in this.Dictionary_1)
		{
			ProductionBuildAbstractClass scheme;
			if (!this.Schemes.TryGetValue(keyValuePair.Key, out scheme))
			{
				throw new Exception("Scheme with id " + keyValuePair.Key + " has not been found.");
			}
			Item item = this.CreateCompleteItem(scheme);
			this.BeforeProductionComplete(keyValuePair.Key);
			Action<GClass2431, Item[], GClass2438> action = this.action_4;
			if (action != null)
			{
				Item[] arg;
				if (item != null)
				{
					(arg = new Item[1])[0] = item;
				}
				else
				{
					arg = new Item[0];
				}
				action(this, arg, keyValuePair.Value);
			}
		}
		this.Dictionary_1.Clear();
	}

	// Token: 0x0600A2B4 RID: 41652 RVA: 0x004E98A8 File Offset: 0x004E7AA8
	public virtual Item CreateCompleteItem(ProductionBuildAbstractClass scheme)
	{
		GClass2440 gclass = scheme as GClass2440;
		if (gclass == null)
		{
			return null;
		}
		Item item = Singleton<ItemFactoryClass>.Instance.CreateItem(MongoID.Generate(true), gclass.endProduct, null);
		this.CompleteItemsStorage.AddItem(scheme._id, item);
		return item;
	}

	// Token: 0x0600A2B5 RID: 41653 RVA: 0x001E41B6 File Offset: 0x001E23B6
	public virtual void BeforeProductionComplete(string doneItemId)
	{
		this.ProducingItems.Remove(doneItemId);
		this.method_5();
		this.SetDetailsData();
	}

	// Token: 0x0600A2B6 RID: 41654 RVA: 0x004E98F8 File Offset: 0x004E7AF8
	public void method_5()
	{
		bool hasCompletedItems = this.HasCompletedItems;
		this.IsFulfilled = (hasCompletedItems && this.CompleteItemsStorage.Fulfilled);
		this.Gclass2448_0.IsActive = hasCompletedItems;
	}

	// Token: 0x0600A2B7 RID: 41655 RVA: 0x001E41D1 File Offset: 0x001E23D1
	public void method_6(Item[] items)
	{
		Action<IEnumerable<Item>> action = this.action_5;
		if (action == null)
		{
			return;
		}
		action(items);
	}

	// Token: 0x0600A2B8 RID: 41656 RVA: 0x001E41E4 File Offset: 0x001E23E4
	public void method_7(GClass2438 producingItem)
	{
		Action<GClass2431, GClass2438> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(this, producingItem);
	}

	// Token: 0x0600A2B9 RID: 41657 RVA: 0x001E41F8 File Offset: 0x001E23F8
	public void method_8()
	{
		Action action = this.action_6;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600A2BA RID: 41658 RVA: 0x001E420A File Offset: 0x001E240A
	public void method_9(Item item)
	{
		Action<Item> action = this.action_7;
		if (action == null)
		{
			return;
		}
		action(item);
	}

	// Token: 0x0600A2BB RID: 41659 RVA: 0x001E421D File Offset: 0x001E241D
	public void method_10()
	{
		Action action = this.action_1;
		if (action != null)
		{
			action();
		}
		this.SetDetailsData();
	}

	// Token: 0x0600A2BC RID: 41660 RVA: 0x004E9930 File Offset: 0x004E7B30
	public void method_11()
	{
		foreach (KeyValuePair<string, GClass2438> keyValuePair in this.ProducingItems)
		{
			keyValuePair.Value.UpdateSpeedCoefficient(this.ProductionSpeedCoefficient);
		}
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600A2BD RID: 41661 RVA: 0x004E99A0 File Offset: 0x004E7BA0
	public virtual void SetDetailsData()
	{
		if (this.ProducingItems.Any<KeyValuePair<string, GClass2438>>() && !this.CompleteItemsStorage.Fulfilled)
		{
			this.Gclass2448_1.IsActive = true;
			this.Gclass2448_1.Time = this.ProducingItems.Min(new Func<KeyValuePair<string, GClass2438>, int>(GClass2431.Class1934.class1934_0.method_14));
			return;
		}
		this.Gclass2448_1.IsActive = false;
	}

	// Token: 0x0600A2BE RID: 41662 RVA: 0x001E4236 File Offset: 0x001E2436
	public virtual void AddProducingItem(GClass2438 item)
	{
		if (this.ProducingItems.ContainsKey(item.SchemeId))
		{
			return;
		}
		this.ProducingItems.Add(item.SchemeId, item);
		this.method_10();
	}

	// Token: 0x0600A2BF RID: 41663 RVA: 0x001E4264 File Offset: 0x001E2464
	public virtual void SetAdditionalProductionLimit(int extraSlotsCount)
	{
		this.ICompleteItemsStorage.SetAdditionalProductionLimit(extraSlotsCount);
		this.method_5();
	}

	// Token: 0x0400843E RID: 33854
	[CompilerGenerated]
	[NonSerialized]
	public EAreaType EareaType_0;

	// Token: 0x0400843F RID: 33855
	[CompilerGenerated]
	[NonSerialized]
	public string String_0;

	// Token: 0x04008440 RID: 33856
	[NonSerialized]
	public GClass2448 Gclass2448_0;

	// Token: 0x04008441 RID: 33857
	[NonSerialized]
	public GClass2448 Gclass2448_1;

	// Token: 0x04008442 RID: 33858
	[NonSerialized]
	public GClass2449 Gclass2449_0;

	// Token: 0x04008443 RID: 33859
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04008444 RID: 33860
	[CompilerGenerated]
	private Action action_1;

	// Token: 0x04008445 RID: 33861
	[CompilerGenerated]
	private Action action_2;

	// Token: 0x04008446 RID: 33862
	[CompilerGenerated]
	private Action<GClass2431, GClass2438> action_3;

	// Token: 0x04008447 RID: 33863
	[CompilerGenerated]
	private Action<GClass2431, Item[], GClass2438> action_4;

	// Token: 0x04008448 RID: 33864
	[CompilerGenerated]
	private Action<IEnumerable<Item>> action_5;

	// Token: 0x04008449 RID: 33865
	[CompilerGenerated]
	private Action action_6;

	// Token: 0x0400844A RID: 33866
	[CompilerGenerated]
	private Action<Item> action_7;

	// Token: 0x0400844B RID: 33867
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<string, ProductionBuildAbstractClass> Dictionary_0;

	// Token: 0x0400844C RID: 33868
	[NonSerialized]
	public Dictionary<string, GClass2438> Dictionary_1 = new Dictionary<string, GClass2438>();

	// Token: 0x0400844D RID: 33869
	[NonSerialized]
	public Dictionary<string, GClass2438> Dictionary_2 = new Dictionary<string, GClass2438>();

	// Token: 0x0400844E RID: 33870
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<string, GClass2438> Dictionary_3;

	// Token: 0x0400844F RID: 33871
	[CompilerGenerated]
	[NonSerialized]
	public Dictionary<string, string> Dictionary_4;

	// Token: 0x04008450 RID: 33872
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008451 RID: 33873
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04008452 RID: 33874
	[NonSerialized]
	public ICompleteItemsStorage ICompleteItemsStorage;

	// Token: 0x04008453 RID: 33875
	[CompilerGenerated]
	[NonSerialized]
	public AreaData AreaData_0_1;

	// Token: 0x04008454 RID: 33876
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008455 RID: 33877
	[NonSerialized]
	public EnergyControllerClass EnergyControllerClass_1;

	// Token: 0x04008456 RID: 33878
	[CompilerGenerated]
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008457 RID: 33879
	[CompilerGenerated]
	[NonSerialized]
	public HideoutClass HideoutClass_1;

	// Token: 0x04008458 RID: 33880
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008459 RID: 33881
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x02002D94 RID: 11668
	[CompilerGenerated]
	[Serializable]
	public class Class1934
	{
		// Token: 0x060133F1 RID: 78833 RVA: 0x00248FB4 File Offset: 0x002471B4
		public bool method_0(KeyValuePair<string, GClass2438> item)
		{
			return !item.Value.ErrorChecked;
		}

		// Token: 0x060133F2 RID: 78834 RVA: 0x00248FC5 File Offset: 0x002471C5
		public bool method_1(KeyValuePair<string, GClass2438> i)
		{
			return !i.Value.IsCodeProducer || !i.Value.AvailableForFinish;
		}

		// Token: 0x060133F3 RID: 78835 RVA: 0x00248FE6 File Offset: 0x002471E6
		public bool method_2(ProductionBuildAbstractClass scheme)
		{
			return scheme.continuous;
		}

		// Token: 0x060133F4 RID: 78836 RVA: 0x00248FEE File Offset: 0x002471EE
		public bool method_3(ProductionBuildAbstractClass scheme)
		{
			return !scheme.continuous;
		}

		// Token: 0x060133F5 RID: 78837 RVA: 0x00248FF9 File Offset: 0x002471F9
		public bool method_4(ProductionBuildAbstractClass s)
		{
			return s.continuous;
		}

		// Token: 0x060133F6 RID: 78838 RVA: 0x00249001 File Offset: 0x00247201
		public string method_5(ProductionBuildAbstractClass scheme)
		{
			return scheme._id;
		}

		// Token: 0x060133F7 RID: 78839 RVA: 0x00249009 File Offset: 0x00247209
		public ProductionBuildAbstractClass method_6(ProductionBuildAbstractClass scheme)
		{
			return scheme;
		}

		// Token: 0x060133F8 RID: 78840 RVA: 0x0024900C File Offset: 0x0024720C
		public bool method_7(ProductionBuildAbstractClass s)
		{
			return !s.continuous;
		}

		// Token: 0x060133F9 RID: 78841 RVA: 0x00249017 File Offset: 0x00247217
		public string method_8(ProductionBuildAbstractClass scheme)
		{
			return scheme._id;
		}

		// Token: 0x060133FA RID: 78842 RVA: 0x0024901F File Offset: 0x0024721F
		public ProductionBuildAbstractClass method_9(ProductionBuildAbstractClass scheme)
		{
			return scheme;
		}

		// Token: 0x060133FB RID: 78843 RVA: 0x00249022 File Offset: 0x00247222
		public string method_10(ProductionBuildAbstractClass scheme)
		{
			return scheme._id;
		}

		// Token: 0x060133FC RID: 78844 RVA: 0x0024902A File Offset: 0x0024722A
		public ProductionBuildAbstractClass method_11(ProductionBuildAbstractClass scheme)
		{
			return scheme;
		}

		// Token: 0x060133FD RID: 78845 RVA: 0x0024902D File Offset: 0x0024722D
		public string method_12(KeyValuePair<string, ProductionBuildAbstractClass> keyValuePair)
		{
			return keyValuePair.Key;
		}

		// Token: 0x060133FE RID: 78846 RVA: 0x00249036 File Offset: 0x00247236
		public ProductionBuildAbstractClass method_13(KeyValuePair<string, ProductionBuildAbstractClass> keyValuePair)
		{
			return keyValuePair.Value;
		}

		// Token: 0x060133FF RID: 78847 RVA: 0x0024903F File Offset: 0x0024723F
		public int method_14(KeyValuePair<string, GClass2438> x)
		{
			return x.Value.EstimatedTimeInt;
		}

		// Token: 0x0400FE2B RID: 65067
		public static readonly GClass2431.Class1934 class1934_0 = new GClass2431.Class1934();

		// Token: 0x0400FE2C RID: 65068
		public static Func<KeyValuePair<string, GClass2438>, bool> func_0;

		// Token: 0x0400FE2D RID: 65069
		public static Func<KeyValuePair<string, GClass2438>, bool> func_1;

		// Token: 0x0400FE2E RID: 65070
		public static Func<ProductionBuildAbstractClass, bool> func_2;

		// Token: 0x0400FE2F RID: 65071
		public static Func<ProductionBuildAbstractClass, bool> func_3;

		// Token: 0x0400FE30 RID: 65072
		public static Func<ProductionBuildAbstractClass, bool> func_4;

		// Token: 0x0400FE31 RID: 65073
		public static Func<ProductionBuildAbstractClass, string> func_5;

		// Token: 0x0400FE32 RID: 65074
		public static Func<ProductionBuildAbstractClass, ProductionBuildAbstractClass> func_6;

		// Token: 0x0400FE33 RID: 65075
		public static Func<ProductionBuildAbstractClass, bool> func_7;

		// Token: 0x0400FE34 RID: 65076
		public static Func<ProductionBuildAbstractClass, string> func_8;

		// Token: 0x0400FE35 RID: 65077
		public static Func<ProductionBuildAbstractClass, ProductionBuildAbstractClass> func_9;

		// Token: 0x0400FE36 RID: 65078
		public static Func<ProductionBuildAbstractClass, string> func_10;

		// Token: 0x0400FE37 RID: 65079
		public static Func<ProductionBuildAbstractClass, ProductionBuildAbstractClass> func_11;

		// Token: 0x0400FE38 RID: 65080
		public static Func<KeyValuePair<string, ProductionBuildAbstractClass>, string> func_12;

		// Token: 0x0400FE39 RID: 65081
		public static Func<KeyValuePair<string, ProductionBuildAbstractClass>, ProductionBuildAbstractClass> func_13;

		// Token: 0x0400FE3A RID: 65082
		public static Func<KeyValuePair<string, GClass2438>, int> func_14;
	}
}
