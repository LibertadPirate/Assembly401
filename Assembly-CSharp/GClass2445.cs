using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InventoryLogic;

// Token: 0x020013DF RID: 5087
public class GClass2445 : ICompleteItemsStorage
{
	// Token: 0x14000274 RID: 628
	// (add) Token: 0x0600A38D RID: 41869 RVA: 0x004EC584 File Offset: 0x004EA784
	// (remove) Token: 0x0600A38E RID: 41870 RVA: 0x004EC5BC File Offset: 0x004EA7BC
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

	// Token: 0x17001844 RID: 6212
	// (get) Token: 0x0600A38F RID: 41871 RVA: 0x001E496C File Offset: 0x001E2B6C
	public bool AnyItemsReady
	{
		get
		{
			return this.List_0.Count > 0;
		}
	}

	// Token: 0x17001845 RID: 6213
	// (get) Token: 0x0600A390 RID: 41872 RVA: 0x001E497C File Offset: 0x001E2B7C
	public bool Fulfilled
	{
		get
		{
			return this.List_0.Count >= this.Int_0 + this.Int_1;
		}
	}

	// Token: 0x17001846 RID: 6214
	// (get) Token: 0x0600A391 RID: 41873 RVA: 0x001E499B File Offset: 0x001E2B9B
	public int CompleteItemsCount
	{
		get
		{
			if (!this.AnyItemsReady)
			{
				return 0;
			}
			return 1;
		}
	}

	// Token: 0x17001847 RID: 6215
	// (get) Token: 0x0600A392 RID: 41874 RVA: 0x001E49A8 File Offset: 0x001E2BA8
	// (set) Token: 0x0600A393 RID: 41875 RVA: 0x001E49B0 File Offset: 0x001E2BB0
	public int EarliestCompleteTime { get; set; } = int.MaxValue;

	// Token: 0x0600A394 RID: 41876 RVA: 0x004EC5F4 File Offset: 0x004EA7F4
	public void InitStorage(IEnumerable<ProductionBuildAbstractClass> schemes)
	{
		ProductionBuildAbstractClass productionBuildAbstractClass = (schemes != null) ? schemes.FirstOrDefault<ProductionBuildAbstractClass>() : null;
		if (productionBuildAbstractClass == null)
		{
			return;
		}
		this.String_0 = productionBuildAbstractClass._id;
		this.Int_0 = productionBuildAbstractClass.productionLimitCount;
	}

	// Token: 0x0600A395 RID: 41877 RVA: 0x001E49B9 File Offset: 0x001E2BB9
	public void SetAdditionalProductionLimit(int additionalLimit)
	{
		this.Int_1 = additionalLimit;
	}

	// Token: 0x0600A396 RID: 41878 RVA: 0x001E49C2 File Offset: 0x001E2BC2
	public void AddItem(string scheme, Item item)
	{
		this.List_0.Add(item);
		Action<ICompleteItemsStorage> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A397 RID: 41879 RVA: 0x001E49E1 File Offset: 0x001E2BE1
	public void Clear(string scheme)
	{
		this.EarliestCompleteTime = int.MaxValue;
		this.List_0.Clear();
		Action<ICompleteItemsStorage> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x0600A398 RID: 41880 RVA: 0x001E4A0A File Offset: 0x001E2C0A
	public ValueTuple<string, List<Item>> FindCompleteItems()
	{
		return new ValueTuple<string, List<Item>>(this.String_0, this.List_0);
	}

	// Token: 0x0600A399 RID: 41881 RVA: 0x001E4A1D File Offset: 0x001E2C1D
	public List<Item> GetItems(string scheme)
	{
		return this.List_0;
	}

	// Token: 0x0600A39A RID: 41882 RVA: 0x001E4A25 File Offset: 0x001E2C25
	public int GetItemsCount(string scheme)
	{
		return this.List_0.Count;
	}

	// Token: 0x0600A39B RID: 41883 RVA: 0x001E4A32 File Offset: 0x001E2C32
	public int GetItemsLimit(string scheme)
	{
		return this.Int_0 + this.Int_1;
	}

	// Token: 0x0600A39C RID: 41884 RVA: 0x001E4A41 File Offset: 0x001E2C41
	public void SetItems(string scheme, IEnumerable<Item> items, int completeTime)
	{
		this.EarliestCompleteTime = completeTime;
		this.List_0.Clear();
		this.List_0.AddRange(items);
		Action<ICompleteItemsStorage> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(this);
	}

	// Token: 0x040084C4 RID: 33988
	[CompilerGenerated]
	private Action<ICompleteItemsStorage> action_0;

	// Token: 0x040084C5 RID: 33989
	[NonSerialized]
	public List<Item> List_0 = new List<Item>();

	// Token: 0x040084C6 RID: 33990
	[NonSerialized]
	public int Int_0;

	// Token: 0x040084C7 RID: 33991
	[NonSerialized]
	public int Int_1;

	// Token: 0x040084C8 RID: 33992
	[NonSerialized]
	public string String_0;

	// Token: 0x040084C9 RID: 33993
	[CompilerGenerated]
	[NonSerialized]
	public int Int_2;
}
