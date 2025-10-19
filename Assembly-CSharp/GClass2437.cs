using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Communications;
using EFT.Hideout;
using EFT.InventoryLogic;

// Token: 0x020013D3 RID: 5075
public class GClass2437 : GInterface229
{
	// Token: 0x1400026F RID: 623
	// (add) Token: 0x0600A31D RID: 41757 RVA: 0x004EAEBC File Offset: 0x004E90BC
	// (remove) Token: 0x0600A31E RID: 41758 RVA: 0x004EAEF4 File Offset: 0x004E90F4
	public event Action<GClass2431> OnProductionComplete
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2431> action = this.action_0;
			Action<GClass2431> action2;
			do
			{
				action2 = action;
				Action<GClass2431> value2 = (Action<GClass2431>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2431> action = this.action_0;
			Action<GClass2431> action2;
			do
			{
				action2 = action;
				Action<GClass2431> value2 = (Action<GClass2431>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2431>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000270 RID: 624
	// (add) Token: 0x0600A31F RID: 41759 RVA: 0x004EAF2C File Offset: 0x004E912C
	// (remove) Token: 0x0600A320 RID: 41760 RVA: 0x004EAF64 File Offset: 0x004E9164
	public event Action<GClass2437> OnProducedItemCountChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2437> action = this.action_1;
			Action<GClass2437> action2;
			do
			{
				action2 = action;
				Action<GClass2437> value2 = (Action<GClass2437>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2437>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2437> action = this.action_1;
			Action<GClass2437> action2;
			do
			{
				action2 = action;
				Action<GClass2437> value2 = (Action<GClass2437>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2437>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000271 RID: 625
	// (add) Token: 0x0600A321 RID: 41761 RVA: 0x004EAF9C File Offset: 0x004E919C
	// (remove) Token: 0x0600A322 RID: 41762 RVA: 0x004EAFD4 File Offset: 0x004E91D4
	public event Action<GClass2437> OnProductionStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<GClass2437> action = this.action_2;
			Action<GClass2437> action2;
			do
			{
				action2 = action;
				Action<GClass2437> value2 = (Action<GClass2437>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2437>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass2437> action = this.action_2;
			Action<GClass2437> action2;
			do
			{
				action2 = action;
				Action<GClass2437> value2 = (Action<GClass2437>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass2437>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700182C RID: 6188
	// (get) Token: 0x0600A323 RID: 41763 RVA: 0x004EB00C File Offset: 0x004E920C
	public int TotalProducedItemsCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair in this.Dictionary_0)
			{
				AreaData areaData;
				List<GClass2431> list;
				keyValuePair.Deconstruct(out areaData, out list);
				List<GClass2431> source = list;
				num += source.Sum(new Func<GClass2431, int>(GClass2437.Class1939.class1939_0.method_0));
			}
			return num;
		}
	}

	// Token: 0x1700182D RID: 6189
	// (get) Token: 0x0600A324 RID: 41764 RVA: 0x004EB094 File Offset: 0x004E9294
	public int TotalFailedItemsCount
	{
		get
		{
			int num = 0;
			foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair in this.Dictionary_0)
			{
				AreaData areaData;
				List<GClass2431> list;
				keyValuePair.Deconstruct(out areaData, out list);
				List<GClass2431> source = list;
				num += source.Sum(new Func<GClass2431, int>(GClass2437.Class1939.class1939_0.method_1));
			}
			return num;
		}
	}

	// Token: 0x0600A325 RID: 41765 RVA: 0x004EB11C File Offset: 0x004E931C
	public IEnumerable<GClass2431> GetProducersWithProducedItem()
	{
		List<GClass2431> list = new List<GClass2431>();
		foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair in this.Dictionary_0)
		{
			AreaData areaData;
			List<GClass2431> list2;
			keyValuePair.Deconstruct(out areaData, out list2);
			List<GClass2431> source = list2;
			list.AddRange(source.Where(new Func<GClass2431, bool>(GClass2437.Class1939.class1939_0.method_2)));
		}
		return list;
	}

	// Token: 0x0600A326 RID: 41766 RVA: 0x001E467B File Offset: 0x001E287B
	public GClass2437(float defaultNoEnergyCoefficient)
	{
		this.Float_0 = defaultNoEnergyCoefficient;
	}

	// Token: 0x0600A327 RID: 41767 RVA: 0x004EB1AC File Offset: 0x004E93AC
	public void Update(float deltaTime)
	{
		foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair in this.Dictionary_0)
		{
			AreaData areaData;
			List<GClass2431> list;
			keyValuePair.Deconstruct(out areaData, out list);
			foreach (GClass2431 gclass in list)
			{
				gclass.Update(deltaTime);
			}
		}
		this.method_0();
	}

	// Token: 0x0600A328 RID: 41768 RVA: 0x004EB248 File Offset: 0x004E9448
	public void method_0()
	{
		if (!GClass2340.InRaid && this.Dictionary_1.Count != 0)
		{
			foreach (KeyValuePair<GClass2447, GClass2437.Class1938> keyValuePair in this.Dictionary_1)
			{
				GClass2447 gclass;
				GClass2437.Class1938 @class;
				keyValuePair.Deconstruct(out gclass, out @class);
				GClass2447 gclass2 = gclass;
				GClass2437.Class1938 class2 = @class;
				gclass2.PlaySound(EAreaActivityType.ItemReady);
				GClass2431 producer = class2.Producer;
				if (producer is GClass2436)
				{
					gclass2.ShowNotification(producer.NotificationType, null);
				}
				else if (class2.ProducingItemController.IsCodeProducer)
				{
					gclass2.ShowNotification(EHideoutNotificationType.DecryptionComplete, null);
				}
				else
				{
					foreach (Item item in class2.Items)
					{
						gclass2.ShowNotification(producer.NotificationType, item);
					}
				}
			}
			this.Dictionary_1.Clear();
			return;
		}
	}

	// Token: 0x0600A329 RID: 41769 RVA: 0x004EB360 File Offset: 0x004E9560
	public void EnergySupplyChanged(bool isEnergyOn)
	{
		foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair in this.Dictionary_0)
		{
			AreaData areaData;
			List<GClass2431> list;
			keyValuePair.Deconstruct(out areaData, out list);
			AreaData areaData2 = areaData;
			foreach (GClass2431 gclass in list)
			{
				GInterface250 ginterface = areaData2.Template.AreaBehaviour as GInterface250;
				if (ginterface != null)
				{
					gclass.ProductionSpeedCoefficient = ginterface.GetProductionCoefficient(isEnergyOn);
				}
				else
				{
					gclass.ProductionSpeedCoefficient = ((!areaData2.Template.NeedsFuel || isEnergyOn) ? 1f : this.Float_0);
				}
				gclass.CanStart = (!areaData2.Template.NeedsFuel || isEnergyOn);
			}
		}
	}

	// Token: 0x0600A32A RID: 41770 RVA: 0x004EB460 File Offset: 0x004E9660
	public void SetProducer(AreaData data, List<GClass2431> producers)
	{
		GClass2437.Class1940 @class = new GClass2437.Class1940();
		@class.data = data;
		@class.gclass2437_0 = this;
		List<GClass2431> list;
		if (this.Dictionary_0.TryGetValue(@class.data, out list))
		{
			list.AddRange(producers);
		}
		else
		{
			this.Dictionary_0[@class.data] = producers;
		}
		this.List_0.Add(@class.data.AreaUpgraded.Bind(new Action(@class.method_2)));
		this.List_0.Add(@class.data.LevelUpdated.Bind(new Action<bool>(@class.method_3), false));
		using (IEnumerator<GClass2431> enumerator = this.Dictionary_0.Values.SelectMany(new Func<List<GClass2431>, IEnumerable<GClass2431>>(GClass2437.Class1939.class1939_0.method_3)).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass2437.Class1941 class2 = new GClass2437.Class1941();
				class2.class1940_0 = @class;
				class2.producer = enumerator.Current;
				this.List_0.Add(new Action(class2.method_0));
				this.List_0.Add(new Action(class2.method_1));
				this.List_0.Add(new Action(class2.method_2));
				this.List_0.Add(new Action(class2.method_3));
			}
		}
		foreach (GClass2431 gclass in producers)
		{
			gclass.OnProductionComplete += @class.method_0;
			gclass.OnProductionStarted += @class.method_1;
			gclass.OnProduceStatusChanged += this.method_1;
			gclass.CompleteItemsStorage.OnCompleteItemsCountChanged += this.method_2;
		}
	}

	// Token: 0x0600A32B RID: 41771 RVA: 0x001E46AB File Offset: 0x001E28AB
	public void method_1()
	{
		Action<GClass2437> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A32C RID: 41772 RVA: 0x004EB654 File Offset: 0x004E9854
	public List<GClass2431> GetAreaProducers(AreaData behaviour)
	{
		List<GClass2431> result;
		this.Dictionary_0.TryGetValue(behaviour, out result);
		return result;
	}

	// Token: 0x0600A32D RID: 41773 RVA: 0x004EB674 File Offset: 0x004E9874
	public void UpdateProductions(Dictionary<string, HideoutProductionsDataClass> productionDataChanges)
	{
		foreach (KeyValuePair<string, HideoutProductionsDataClass> keyValuePair in productionDataChanges)
		{
			string text;
			HideoutProductionsDataClass hideoutProductionsDataClass;
			keyValuePair.Deconstruct(out text, out hideoutProductionsDataClass);
			string schemeId = text;
			HideoutProductionsDataClass productionData = hideoutProductionsDataClass;
			foreach (KeyValuePair<AreaData, List<GClass2431>> keyValuePair2 in this.Dictionary_0)
			{
				AreaData areaData;
				List<GClass2431> list;
				keyValuePair2.Deconstruct(out areaData, out list);
				using (List<GClass2431>.Enumerator enumerator3 = list.GetEnumerator())
				{
					while (enumerator3.MoveNext())
					{
						if (enumerator3.Current.TryUpdateProduction(schemeId, productionData))
						{
							break;
						}
					}
				}
			}
		}
	}

	// Token: 0x0600A32E RID: 41774 RVA: 0x001E46BE File Offset: 0x001E28BE
	public void method_2(ICompleteItemsStorage sender)
	{
		Action<GClass2437> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A32F RID: 41775 RVA: 0x004EB760 File Offset: 0x004E9960
	public void method_3(AreaData data)
	{
		List<GClass2431> list;
		if (this.Dictionary_0.TryGetValue(data, out list))
		{
			foreach (GClass2431 gclass in list)
			{
				gclass.InitAreaDataEarly(data);
			}
		}
	}

	// Token: 0x0600A330 RID: 41776 RVA: 0x004EB7C0 File Offset: 0x004E99C0
	public void method_4(AreaData data)
	{
		List<GClass2431> list;
		if (this.Dictionary_0.TryGetValue(data, out list))
		{
			foreach (GClass2431 gclass in list)
			{
				gclass.InitAreaDataLate(data);
			}
		}
	}

	// Token: 0x0600A331 RID: 41777 RVA: 0x004EB820 File Offset: 0x004E9A20
	public bool HasWorkingProducerOnArea(AreaData areaData)
	{
		List<GClass2431> areaProducers = this.GetAreaProducers(areaData);
		if (!areaProducers.IsNullOrEmpty<GClass2431>())
		{
			return areaProducers.Any(new Func<GClass2431, bool>(GClass2437.Class1939.class1939_0.method_4));
		}
		return false;
	}

	// Token: 0x0600A332 RID: 41778 RVA: 0x004EB864 File Offset: 0x004E9A64
	public bool HasFulfilledProducerOnArea(AreaData areaData)
	{
		List<GClass2431> areaProducers = this.GetAreaProducers(areaData);
		if (!areaProducers.IsNullOrEmpty<GClass2431>())
		{
			return areaProducers.Any(new Func<GClass2431, bool>(GClass2437.Class1939.class1939_0.method_5));
		}
		return false;
	}

	// Token: 0x0600A333 RID: 41779 RVA: 0x004EB8A8 File Offset: 0x004E9AA8
	public bool HasCompletedItemOnArea(AreaData areaData)
	{
		List<GClass2431> areaProducers = this.GetAreaProducers(areaData);
		if (!areaProducers.IsNullOrEmpty<GClass2431>())
		{
			return areaProducers.Any(new Func<GClass2431, bool>(GClass2437.Class1939.class1939_0.method_6));
		}
		return false;
	}

	// Token: 0x0600A334 RID: 41780 RVA: 0x004EB8EC File Offset: 0x004E9AEC
	public GClass2438 GetClosestToEndProducingItemOnArea(AreaData areaData)
	{
		List<GClass2438> list = this.GetAreaProducers(areaData).Select(new Func<GClass2431, GClass2438>(GClass2437.Class1939.class1939_0.method_7)).ToList<GClass2438>();
		GClass2438 gclass = null;
		foreach (GClass2438 gclass2 in list)
		{
			if (gclass2 != null)
			{
				if (gclass == null)
				{
					gclass = gclass2;
				}
				else if (gclass2.EstimatedTimeLeft < gclass.EstimatedTimeLeft)
				{
					gclass = gclass2;
				}
			}
		}
		return gclass;
	}

	// Token: 0x0400848C RID: 33932
	[CompilerGenerated]
	private Action<GClass2431> action_0;

	// Token: 0x0400848D RID: 33933
	[CompilerGenerated]
	private Action<GClass2437> action_1;

	// Token: 0x0400848E RID: 33934
	[CompilerGenerated]
	private Action<GClass2437> action_2;

	// Token: 0x0400848F RID: 33935
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008490 RID: 33936
	[NonSerialized]
	public Dictionary<AreaData, List<GClass2431>> Dictionary_0 = new Dictionary<AreaData, List<GClass2431>>();

	// Token: 0x04008491 RID: 33937
	[NonSerialized]
	public List<Action> List_0 = new List<Action>();

	// Token: 0x04008492 RID: 33938
	[NonSerialized]
	public Dictionary<GClass2447, GClass2437.Class1938> Dictionary_1 = new Dictionary<GClass2447, GClass2437.Class1938>();

	// Token: 0x02002D9C RID: 11676
	public class Class1938
	{
		// Token: 0x17003098 RID: 12440
		// (get) Token: 0x0601341C RID: 78876 RVA: 0x0024917D File Offset: 0x0024737D
		public GClass2431 Producer { get; }

		// Token: 0x17003099 RID: 12441
		// (get) Token: 0x0601341D RID: 78877 RVA: 0x00249185 File Offset: 0x00247385
		public List<Item> Items { get; }

		// Token: 0x1700309A RID: 12442
		// (get) Token: 0x0601341E RID: 78878 RVA: 0x0024918D File Offset: 0x0024738D
		public GClass2438 ProducingItemController { get; }

		// Token: 0x0601341F RID: 78879 RVA: 0x00249195 File Offset: 0x00247395
		public Class1938(GClass2431 producer, IEnumerable<Item> items, GClass2438 producingItemController)
		{
			this.ProducingItemController = producingItemController;
			this.Producer = producer;
			this.Items = new List<Item>(items);
		}

		// Token: 0x0400FE59 RID: 65113
		[CompilerGenerated]
		[NonSerialized]
		public GClass2431 Gclass2431_0;

		// Token: 0x0400FE5A RID: 65114
		[CompilerGenerated]
		[NonSerialized]
		public List<Item> List_0;

		// Token: 0x0400FE5B RID: 65115
		[CompilerGenerated]
		[NonSerialized]
		public GClass2438 Gclass2438_0;
	}

	// Token: 0x02002D9D RID: 11677
	[CompilerGenerated]
	[Serializable]
	public class Class1939
	{
		// Token: 0x06013422 RID: 78882 RVA: 0x002491CB File Offset: 0x002473CB
		public int method_0(GClass2431 producer)
		{
			return producer.CompleteItemsCount;
		}

		// Token: 0x06013423 RID: 78883 RVA: 0x002491D3 File Offset: 0x002473D3
		public int method_1(GClass2431 producer)
		{
			return producer.GetErrorsCount();
		}

		// Token: 0x06013424 RID: 78884 RVA: 0x002491DB File Offset: 0x002473DB
		public bool method_2(GClass2431 producer)
		{
			return producer.CompleteItemsCount > 0;
		}

		// Token: 0x06013425 RID: 78885 RVA: 0x002491E6 File Offset: 0x002473E6
		public IEnumerable<GClass2431> method_3(List<GClass2431> areaProducers)
		{
			return areaProducers;
		}

		// Token: 0x06013426 RID: 78886 RVA: 0x002491E9 File Offset: 0x002473E9
		public bool method_4(GClass2431 p)
		{
			return p.IsWorking;
		}

		// Token: 0x06013427 RID: 78887 RVA: 0x002491F1 File Offset: 0x002473F1
		public bool method_5(GClass2431 p)
		{
			return p.IsFulfilled;
		}

		// Token: 0x06013428 RID: 78888 RVA: 0x002491F9 File Offset: 0x002473F9
		public bool method_6(GClass2431 p)
		{
			return p.HasCompletedItems;
		}

		// Token: 0x06013429 RID: 78889 RVA: 0x00249201 File Offset: 0x00247401
		public GClass2438 method_7(GClass2431 producer)
		{
			if (producer == null)
			{
				return null;
			}
			return producer.ClosestToEndProducingItem;
		}

		// Token: 0x0400FE5C RID: 65116
		public static readonly GClass2437.Class1939 class1939_0 = new GClass2437.Class1939();

		// Token: 0x0400FE5D RID: 65117
		public static Func<GClass2431, int> func_0;

		// Token: 0x0400FE5E RID: 65118
		public static Func<GClass2431, int> func_1;

		// Token: 0x0400FE5F RID: 65119
		public static Func<GClass2431, bool> func_2;

		// Token: 0x0400FE60 RID: 65120
		public static Func<List<GClass2431>, IEnumerable<GClass2431>> func_3;

		// Token: 0x0400FE61 RID: 65121
		public static Func<GClass2431, bool> func_4;

		// Token: 0x0400FE62 RID: 65122
		public static Func<GClass2431, bool> func_5;

		// Token: 0x0400FE63 RID: 65123
		public static Func<GClass2431, bool> func_6;

		// Token: 0x0400FE64 RID: 65124
		public static Func<GClass2431, GClass2438> func_7;
	}

	// Token: 0x02002D9E RID: 11678
	[CompilerGenerated]
	public class Class1940
	{
		// Token: 0x0601342B RID: 78891 RVA: 0x006BC0B8 File Offset: 0x006BA2B8
		public void method_0(GClass2431 producer, Item[] items, GClass2438 producingItem)
		{
			GClass2447 areaBehaviour = this.data.Template.AreaBehaviour;
			GClass2437.Class1938 @class;
			if (!this.gclass2437_0.Dictionary_1.TryGetValue(areaBehaviour, out @class))
			{
				@class = new GClass2437.Class1938(producer, items, producingItem);
				this.gclass2437_0.Dictionary_1.Add(areaBehaviour, @class);
			}
			else
			{
				@class.Items.AddRange(items);
			}
			Action<GClass2431> action_ = this.gclass2437_0.action_0;
			if (action_ == null)
			{
				return;
			}
			action_(producer);
		}

		// Token: 0x0601342C RID: 78892 RVA: 0x00249216 File Offset: 0x00247416
		public void method_1(GClass2431 producer, GClass2438 item)
		{
			this.data.SetProductionState(true);
			if (producer is GClass2433 || producer is GClass2436 || producer is GClass2432)
			{
				this.data.Template.AreaBehaviour.PlaySound(EAreaActivityType.ItemStarted);
			}
		}

		// Token: 0x0601342D RID: 78893 RVA: 0x00249253 File Offset: 0x00247453
		public void method_2()
		{
			this.gclass2437_0.method_3(this.data);
		}

		// Token: 0x0601342E RID: 78894 RVA: 0x00249266 File Offset: 0x00247466
		public void method_3(bool silent)
		{
			this.gclass2437_0.method_4(this.data);
		}

		// Token: 0x0400FE65 RID: 65125
		public AreaData data;

		// Token: 0x0400FE66 RID: 65126
		public GClass2437 gclass2437_0;
	}

	// Token: 0x02002D9F RID: 11679
	[CompilerGenerated]
	public class Class1941
	{
		// Token: 0x06013430 RID: 78896 RVA: 0x00249281 File Offset: 0x00247481
		public void method_0()
		{
			this.producer.OnProductionComplete -= this.class1940_0.method_0;
		}

		// Token: 0x06013431 RID: 78897 RVA: 0x0024929F File Offset: 0x0024749F
		public void method_1()
		{
			this.producer.OnProductionStarted -= this.class1940_0.method_1;
		}

		// Token: 0x06013432 RID: 78898 RVA: 0x002492BD File Offset: 0x002474BD
		public void method_2()
		{
			this.producer.CompleteItemsStorage.OnCompleteItemsCountChanged -= this.class1940_0.gclass2437_0.method_2;
		}

		// Token: 0x06013433 RID: 78899 RVA: 0x002492E5 File Offset: 0x002474E5
		public void method_3()
		{
			this.producer.OnProduceStatusChanged -= this.class1940_0.gclass2437_0.method_1;
		}

		// Token: 0x0400FE67 RID: 65127
		public GClass2431 producer;

		// Token: 0x0400FE68 RID: 65128
		public GClass2437.Class1940 class1940_0;
	}
}
