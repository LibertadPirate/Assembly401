using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;

// Token: 0x02000EB3 RID: 3763
public class GClass1629<T, U> : GClass1628<U>, IDisposable
{
	// Token: 0x06007407 RID: 29703 RVA: 0x001C5F0E File Offset: 0x001C410E
	public GClass1629(GClass1628<T> source, GClass1629<T, U>.GDelegate63 converter, [CanBeNull] Comparison<U> comparer) : base(comparer)
	{
		this.Gdelegate63_0 = converter;
		this.AddSource(source);
	}

	// Token: 0x06007408 RID: 29704 RVA: 0x00452974 File Offset: 0x00450B74
	public void AddSource(GClass1628<T> source)
	{
		GClass1629<T, U>.Class1046 @class = new GClass1629<T, U>.Class1046();
		@class.gclass1629_0 = this;
		@class.source = source;
		this.Dictionary_0.Add(@class.source, new Action(@class.method_4));
		@class.method_1(@class.source.ToList<T>());
		@class.source.ItemAdded += @class.method_2;
		@class.source.ItemRemoved += this.method_10;
		@class.source.ItemsAdded += @class.method_1;
		@class.source.AllItemsRemoved += @class.method_0;
		@class.source.ItemUpdated += @class.method_3;
	}

	// Token: 0x06007409 RID: 29705 RVA: 0x00452A38 File Offset: 0x00450C38
	public void RemoveSource(GClass1628<T> source)
	{
		Action action;
		if (!this.Dictionary_0.TryGetValue(source, out action))
		{
			return;
		}
		action();
		this.Dictionary_0.Remove(source);
		this.method_12(source);
	}

	// Token: 0x0600740A RID: 29706 RVA: 0x00452A70 File Offset: 0x00450C70
	public void method_8(GClass1628<T> source, T item)
	{
		U newItem;
		if (this.method_13(source, item, out newItem))
		{
			this.Add(newItem);
		}
	}

	// Token: 0x0600740B RID: 29707 RVA: 0x00452A90 File Offset: 0x00450C90
	public void method_9(GClass1628<T> source, T item)
	{
		U item2;
		if (this.method_13(source, item, out item2))
		{
			base.method_0(item2);
		}
	}

	// Token: 0x0600740C RID: 29708 RVA: 0x00452AB0 File Offset: 0x00450CB0
	public void method_10(T item)
	{
		U resultItem = this.Dictionary_1[item].ResultItem;
		this.Remove(resultItem);
		if (base.IndexOf(resultItem) < 0)
		{
			this.Dictionary_1.Remove(item);
		}
	}

	// Token: 0x0600740D RID: 29709 RVA: 0x00452AF0 File Offset: 0x00450CF0
	public void method_11(GClass1628<T> source, IEnumerable<T> items)
	{
		List<U> list = new List<U>();
		foreach (T item in items)
		{
			U item2;
			if (this.method_13(source, item, out item2))
			{
				list.Add(item2);
			}
		}
		base.AddRange(list);
	}

	// Token: 0x0600740E RID: 29710 RVA: 0x00452B54 File Offset: 0x00450D54
	public void method_12(GClass1628<T> source)
	{
		if (this.Dictionary_0.Count <= 1 && base.Count == this.Dictionary_1.Count)
		{
			this.Dictionary_1.Clear();
			base.Clear();
			return;
		}
		for (int i = this.Dictionary_1.Count - 1; i >= 0; i--)
		{
			KeyValuePair<T, GClass1629<T, U>.Class1045> keyValuePair = this.Dictionary_1.ElementAt(i);
			if (keyValuePair.Value.Source == source)
			{
				this.method_10(keyValuePair.Key);
			}
		}
	}

	// Token: 0x0600740F RID: 29711 RVA: 0x00452BD8 File Offset: 0x00450DD8
	public bool method_13(GClass1628<T> source, T item, out U resultItem)
	{
		GClass1629<T, U>.Class1045 @class;
		if (this.Dictionary_1.TryGetValue(item, out @class))
		{
			resultItem = @class.ResultItem;
			return true;
		}
		if (!this.Gdelegate63_0(item, out resultItem))
		{
			return false;
		}
		this.Dictionary_1.Add(item, new GClass1629<T, U>.Class1045
		{
			Source = source,
			ResultItem = resultItem
		});
		return true;
	}

	// Token: 0x06007410 RID: 29712 RVA: 0x00452C3C File Offset: 0x00450E3C
	public override void Clear()
	{
		foreach (KeyValuePair<GClass1628<T>, Action> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value();
		}
		this.Dictionary_0.Clear();
		this.Dictionary_1.Clear();
		base.Clear();
	}

	// Token: 0x06007411 RID: 29713 RVA: 0x001C5F3B File Offset: 0x001C413B
	public void Dispose()
	{
		this.Clear();
	}

	// Token: 0x0400641D RID: 25629
	[NonSerialized]
	public Dictionary<GClass1628<T>, Action> Dictionary_0 = new Dictionary<GClass1628<T>, Action>();

	// Token: 0x0400641E RID: 25630
	[NonSerialized]
	public GClass1629<T, U>.GDelegate63 Gdelegate63_0;

	// Token: 0x0400641F RID: 25631
	[NonSerialized]
	public Dictionary<T, GClass1629<T, U>.Class1045> Dictionary_1 = new Dictionary<T, GClass1629<T, U>.Class1045>();

	// Token: 0x02002850 RID: 10320
	public class Class1045
	{
		// Token: 0x0400E7E1 RID: 59361
		public U ResultItem;

		// Token: 0x0400E7E2 RID: 59362
		public GClass1628<T> Source;
	}

	// Token: 0x02002851 RID: 10321
	// (Invoke) Token: 0x06011FAE RID: 73646
	public delegate bool GDelegate63(T sourceItem, out U resultItem);

	// Token: 0x02002852 RID: 10322
	[CompilerGenerated]
	public class Class1046
	{
		// Token: 0x06011FB2 RID: 73650 RVA: 0x0023B67F File Offset: 0x0023987F
		public void method_0()
		{
			this.gclass1629_0.method_12(this.source);
		}

		// Token: 0x06011FB3 RID: 73651 RVA: 0x0023B692 File Offset: 0x00239892
		public void method_1(IEnumerable<T> items)
		{
			this.gclass1629_0.method_11(this.source, items);
		}

		// Token: 0x06011FB4 RID: 73652 RVA: 0x0023B6A6 File Offset: 0x002398A6
		public void method_2(T item)
		{
			this.gclass1629_0.method_8(this.source, item);
		}

		// Token: 0x06011FB5 RID: 73653 RVA: 0x0023B6BA File Offset: 0x002398BA
		public void method_3(T item)
		{
			this.gclass1629_0.method_9(this.source, item);
		}

		// Token: 0x06011FB6 RID: 73654 RVA: 0x00677F20 File Offset: 0x00676120
		public void method_4()
		{
			this.source.ItemAdded -= this.method_2;
			this.source.ItemRemoved -= this.gclass1629_0.method_10;
			this.source.ItemsAdded -= this.method_1;
			this.source.AllItemsRemoved -= this.method_0;
			this.source.ItemUpdated -= this.method_3;
		}

		// Token: 0x0400E7E3 RID: 59363
		public GClass1629<T, U> gclass1629_0;

		// Token: 0x0400E7E4 RID: 59364
		public GClass1628<T> source;
	}
}
