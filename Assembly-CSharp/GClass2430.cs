using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;

// Token: 0x020013C9 RID: 5065
public class GClass2430 : ICompleteItemsStorage
{
	// Token: 0x14000263 RID: 611
	// (add) Token: 0x0600A239 RID: 41529 RVA: 0x004E849C File Offset: 0x004E669C
	// (remove) Token: 0x0600A23A RID: 41530 RVA: 0x004E84D4 File Offset: 0x004E66D4
	public event Action<ICompleteItemsStorage> OnCompleteItemsCountChanged
	{
		[CompilerGenerated]
		add
		{
			Action<ICompleteItemsStorage> action = this.action_0;
			Action<ICompleteItemsStorage> action2;
			do
			{
				action2 = action;
				Action<ICompleteItemsStorage> value2 = (Action<ICompleteItemsStorage>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<ICompleteItemsStorage>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<ICompleteItemsStorage> action = this.action_0;
			Action<ICompleteItemsStorage> action2;
			do
			{
				action2 = action;
				Action<ICompleteItemsStorage> value2 = (Action<ICompleteItemsStorage>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<ICompleteItemsStorage>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x170017F3 RID: 6131
	// (get) Token: 0x0600A23B RID: 41531 RVA: 0x001E3D90 File Offset: 0x001E1F90
	public bool AnyItemsReady
	{
		get
		{
			return this.Dictionary_0.Any(new Func<KeyValuePair<string, List<Item>>, bool>(GClass2430.Class1933.class1933_0.method_0));
		}
	}

	// Token: 0x170017F4 RID: 6132
	// (get) Token: 0x0600A23C RID: 41532 RVA: 0x001E3DBC File Offset: 0x001E1FBC
	public int EarliestCompleteTime
	{
		get
		{
			if (this.Dictionary_2.Count != 0)
			{
				return this.Dictionary_2.Values.Min();
			}
			return int.MaxValue;
		}
	}

	// Token: 0x170017F5 RID: 6133
	// (get) Token: 0x0600A23D RID: 41533 RVA: 0x004E850C File Offset: 0x004E670C
	public bool Fulfilled
	{
		get
		{
			foreach (KeyValuePair<string, List<Item>> keyValuePair in this.Dictionary_0)
			{
				string text;
				List<Item> list;
				keyValuePair.Deconstruct(out text, out list);
				string key = text;
				List<Item> list2 = list;
				int num;
				if (this.Dictionary_1.TryGetValue(key, out num) && list2.Count + this.Int_0 >= num)
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x170017F6 RID: 6134
	// (get) Token: 0x0600A23E RID: 41534 RVA: 0x001E3DE1 File Offset: 0x001E1FE1
	public int CompleteItemsCount
	{
		get
		{
			return this.Dictionary_0.Count(new Func<KeyValuePair<string, List<Item>>, bool>(GClass2430.Class1933.class1933_0.method_1));
		}
	}

	// Token: 0x0600A23F RID: 41535 RVA: 0x004E8594 File Offset: 0x004E6794
	public void InitStorage(IEnumerable<ProductionBuildAbstractClass> schemes)
	{
		this.Dictionary_1.Clear();
		if (schemes == null)
		{
			return;
		}
		foreach (ProductionBuildAbstractClass productionBuildAbstractClass in schemes)
		{
			this.Dictionary_1.Add(productionBuildAbstractClass._id, productionBuildAbstractClass.productionLimitCount);
		}
	}

	// Token: 0x0600A240 RID: 41536 RVA: 0x001E3E0D File Offset: 0x001E200D
	public void SetAdditionalProductionLimit(int additionalLimit)
	{
		this.Int_0 = additionalLimit;
	}

	// Token: 0x0600A241 RID: 41537 RVA: 0x004E85FC File Offset: 0x004E67FC
	public void AddItem(string scheme, Item item)
	{
		List<Item> list;
		if (!this.Dictionary_0.TryGetValue(scheme, out list))
		{
			list = new List<Item>();
			this.Dictionary_0.Add(scheme, list);
		}
		list.Add(item);
		Action<ICompleteItemsStorage> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A242 RID: 41538 RVA: 0x001E3E16 File Offset: 0x001E2016
	public void SetItems(string scheme, IEnumerable<Item> items, int completeTime)
	{
		this.Dictionary_0[scheme] = items.ToList<Item>();
		this.Dictionary_2[scheme] = completeTime;
		Action<ICompleteItemsStorage> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A243 RID: 41539 RVA: 0x004E8644 File Offset: 0x004E6844
	public void Clear(string scheme)
	{
		List<Item> list;
		if (this.Dictionary_0.TryGetValue(scheme, out list))
		{
			list.Clear();
		}
		this.Dictionary_2.Remove(scheme);
		Action<ICompleteItemsStorage> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A244 RID: 41540 RVA: 0x004E8688 File Offset: 0x004E6888
	public ValueTuple<string, List<Item>> FindCompleteItems()
	{
		string text;
		List<Item> list;
		this.Dictionary_0.FirstOrDefault(new Func<KeyValuePair<string, List<Item>>, bool>(GClass2430.Class1933.class1933_0.method_2)).Deconstruct(out text, out list);
		string item = text;
		List<Item> item2 = list;
		return new ValueTuple<string, List<Item>>(item, item2);
	}

	// Token: 0x0600A245 RID: 41541 RVA: 0x004E86D4 File Offset: 0x004E68D4
	public List<Item> GetItems(string scheme)
	{
		List<Item> result;
		this.Dictionary_0.TryGetValue(scheme, out result);
		return result;
	}

	// Token: 0x0600A246 RID: 41542 RVA: 0x004E86F4 File Offset: 0x004E68F4
	public int GetItemsCount(string scheme)
	{
		List<Item> list;
		this.Dictionary_0.TryGetValue(scheme, out list);
		if (list == null)
		{
			return 0;
		}
		return list.Count;
	}

	// Token: 0x0600A247 RID: 41543 RVA: 0x004E871C File Offset: 0x004E691C
	public int GetItemsLimit(string scheme)
	{
		int num;
		if (!this.Dictionary_1.TryGetValue(scheme, out num))
		{
			return 0;
		}
		return num + this.Int_0;
	}

	// Token: 0x0400842B RID: 33835
	[CompilerGenerated]
	private Action<ICompleteItemsStorage> action_0;

	// Token: 0x0400842C RID: 33836
	[NonSerialized]
	public Dictionary<string, List<Item>> Dictionary_0 = new Dictionary<string, List<Item>>();

	// Token: 0x0400842D RID: 33837
	[NonSerialized]
	public Dictionary<string, int> Dictionary_1 = new Dictionary<string, int>();

	// Token: 0x0400842E RID: 33838
	[NonSerialized]
	public Dictionary<string, int> Dictionary_2 = new Dictionary<string, int>();

	// Token: 0x0400842F RID: 33839
	[NonSerialized]
	public int Int_0;

	// Token: 0x02002D93 RID: 11667
	[CompilerGenerated]
	[Serializable]
	public class Class1933
	{
		// Token: 0x060133EC RID: 78828 RVA: 0x00248F5C File Offset: 0x0024715C
		public bool method_0(KeyValuePair<string, List<Item>> x)
		{
			return x.Value.Count > 0;
		}

		// Token: 0x060133ED RID: 78829 RVA: 0x00248F6D File Offset: 0x0024716D
		public bool method_1(KeyValuePair<string, List<Item>> x)
		{
			return x.Value != null && x.Value.Count > 0;
		}

		// Token: 0x060133EE RID: 78830 RVA: 0x00248F89 File Offset: 0x00247189
		public bool method_2(KeyValuePair<string, List<Item>> x)
		{
			List<Item> value = x.Value;
			return value != null && value.Count > 0;
		}

		// Token: 0x0400FE27 RID: 65063
		public static readonly GClass2430.Class1933 class1933_0 = new GClass2430.Class1933();

		// Token: 0x0400FE28 RID: 65064
		public static Func<KeyValuePair<string, List<Item>>, bool> func_0;

		// Token: 0x0400FE29 RID: 65065
		public static Func<KeyValuePair<string, List<Item>>, bool> func_1;

		// Token: 0x0400FE2A RID: 65066
		public static Func<KeyValuePair<string, List<Item>>, bool> func_2;
	}
}
