using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using JetBrains.Annotations;

// Token: 0x02001AF2 RID: 6898
public abstract class GClass3476<T> : GClass3475<T>, GInterface442, GInterface446, GInterface192 where T : class, IExecute, GInterface427
{
	// Token: 0x170023DA RID: 9178
	// (get) Token: 0x0600D21B RID: 53787
	public abstract Item Item { get; }

	// Token: 0x170023DB RID: 9179
	// (get) Token: 0x0600D21C RID: 53788
	public abstract ItemAddress From { get; }

	// Token: 0x170023DC RID: 9180
	// (get) Token: 0x0600D21D RID: 53789
	public abstract bool DestroysMainItem { get; }

	// Token: 0x170023DD RID: 9181
	// (get) Token: 0x0600D21E RID: 53790 RVA: 0x0020290F File Offset: 0x00200B0F
	[CanBeNull]
	public IEnumerable<DestroyedItemsStruct> IEnumerable_1
	{
		get
		{
			return this.Ienumerable_1 ?? this.Ienumerable_0;
		}
	}

	// Token: 0x0600D21F RID: 53791 RVA: 0x00202921 File Offset: 0x00200B21
	public GClass3476(ushort id, TraderControllerClass controller, T simulatedResult, [CanBeNull] IEnumerable<DestroyedItemsStruct> itemsToDestroy) : base(id, controller, simulatedResult)
	{
		this.Ienumerable_0 = itemsToDestroy;
	}

	// Token: 0x0600D220 RID: 53792 RVA: 0x0056C3A8 File Offset: 0x0056A5A8
	public sealed override GStruct154<T> Execute()
	{
		GStruct154<T> gstruct = base.Execute();
		if (gstruct.Failed || !(this.TraderControllerClass is GInterface416))
		{
			return gstruct;
		}
		this.Ienumerable_1 = gstruct.Value.ItemsToDestroy;
		IEnumerable<DestroyedItemsStruct> enumerable = this.Ienumerable_0.EmptyIfNull<DestroyedItemsStruct>();
		GClass1582 gclass = null;
		foreach (ValueTuple<Item, int, int> valueTuple in GClass3476<T>.smethod_4(enumerable, this.Ienumerable_1))
		{
			Item item = valueTuple.Item1;
			int item2 = valueTuple.Item2;
			int item3 = valueTuple.Item3;
			if (gclass == null)
			{
				gclass = new GClass1582(item, item3, item2);
			}
			this.TraderControllerClass.Logger.LogError(string.Format("{0}: Unexpected item destroyed. Expected: {1}, Destroyed: {2}\r\n{3}", new object[]
			{
				base.GetType().Name,
				item3,
				item2,
				item
			}), Array.Empty<object>());
		}
		foreach (ValueTuple<Item, int, int> valueTuple2 in GClass3476<T>.smethod_4(this.Ienumerable_1, enumerable))
		{
			Item item4 = valueTuple2.Item1;
			int item5 = valueTuple2.Item2;
			int item6 = valueTuple2.Item3;
			if (gclass == null)
			{
				gclass = new GClass1582(item4, item5, item6);
			}
			this.TraderControllerClass.Logger.LogError(string.Format("{0}: Expected item was not destroyed. Expected: {1}, Destroyed: {2}\r\n{3}", new object[]
			{
				base.GetType().Name,
				item5,
				item6,
				item4
			}), Array.Empty<object>());
		}
		if (gclass != null)
		{
			throw new GClass3475<T>.ExecutionException(gclass);
		}
		return gstruct;
	}

	// Token: 0x0600D221 RID: 53793 RVA: 0x00202934 File Offset: 0x00200B34
	[return: TupleElementNames(new string[]
	{
		"UnexpectedItem",
		"ExpectedCount",
		"FoundCount"
	})]
	public static IEnumerable<ValueTuple<Item, int, int>> smethod_4(IEnumerable<DestroyedItemsStruct> searchIn, IEnumerable<DestroyedItemsStruct> itemsToSearch)
	{
		GClass3476<T>.Class2506 @class = new GClass3476<T>.Class2506(-2);
		@class.ienumerable_3 = searchIn;
		@class.ienumerable_1 = itemsToSearch;
		return @class;
	}

	// Token: 0x0400A2B2 RID: 41650
	[NonSerialized]
	public IEnumerable<DestroyedItemsStruct> Ienumerable_0;

	// Token: 0x0400A2B3 RID: 41651
	[NonSerialized]
	public IEnumerable<DestroyedItemsStruct> Ienumerable_1;
}
