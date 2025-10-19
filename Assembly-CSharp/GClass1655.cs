using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000EB5 RID: 3765
public class GClass1655<T, U> : GInterface156<GClass1654<T>>, IEnumerable<GClass1654<T>>, IEnumerable
{
	// Token: 0x14000166 RID: 358
	// (add) Token: 0x06007413 RID: 29715 RVA: 0x00452CB4 File Offset: 0x00450EB4
	// (remove) Token: 0x06007414 RID: 29716 RVA: 0x00452CEC File Offset: 0x00450EEC
	public event Action<GClass1654<T>> ItemAdded
	{
		[CompilerGenerated]
		add
		{
			Action<GClass1654<T>> action = this.Action_0;
			Action<GClass1654<T>> action2;
			do
			{
				action2 = action;
				Action<GClass1654<T>> value2 = (Action<GClass1654<T>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass1654<T>>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass1654<T>> action = this.Action_0;
			Action<GClass1654<T>> action2;
			do
			{
				action2 = action;
				Action<GClass1654<T>> value2 = (Action<GClass1654<T>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass1654<T>>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000167 RID: 359
	// (add) Token: 0x06007415 RID: 29717 RVA: 0x00452D24 File Offset: 0x00450F24
	// (remove) Token: 0x06007416 RID: 29718 RVA: 0x00452D5C File Offset: 0x00450F5C
	public event Action<GClass1654<T>> ItemRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<GClass1654<T>> action = this.Action_1;
			Action<GClass1654<T>> action2;
			do
			{
				action2 = action;
				Action<GClass1654<T>> value2 = (Action<GClass1654<T>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GClass1654<T>>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GClass1654<T>> action = this.Action_1;
			Action<GClass1654<T>> action2;
			do
			{
				action2 = action;
				Action<GClass1654<T>> value2 = (Action<GClass1654<T>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GClass1654<T>>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000168 RID: 360
	// (add) Token: 0x06007417 RID: 29719 RVA: 0x00452D94 File Offset: 0x00450F94
	// (remove) Token: 0x06007418 RID: 29720 RVA: 0x00452DCC File Offset: 0x00450FCC
	public event Action<IEnumerable<GClass1654<T>>> ItemsAdded
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<GClass1654<T>>> action = this.Action_2;
			Action<IEnumerable<GClass1654<T>>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GClass1654<T>>> value2 = (Action<IEnumerable<GClass1654<T>>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GClass1654<T>>>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<GClass1654<T>>> action = this.Action_2;
			Action<IEnumerable<GClass1654<T>>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GClass1654<T>>> value2 = (Action<IEnumerable<GClass1654<T>>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GClass1654<T>>>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000169 RID: 361
	// (add) Token: 0x06007419 RID: 29721 RVA: 0x00452E04 File Offset: 0x00451004
	// (remove) Token: 0x0600741A RID: 29722 RVA: 0x00452E3C File Offset: 0x0045103C
	public event Action<IEnumerable<GClass1654<T>>> ItemsRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<GClass1654<T>>> action = this.Action_3;
			Action<IEnumerable<GClass1654<T>>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GClass1654<T>>> value2 = (Action<IEnumerable<GClass1654<T>>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GClass1654<T>>>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<GClass1654<T>>> action = this.Action_3;
			Action<IEnumerable<GClass1654<T>>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<GClass1654<T>>> value2 = (Action<IEnumerable<GClass1654<T>>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<GClass1654<T>>>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400016A RID: 362
	// (add) Token: 0x0600741B RID: 29723 RVA: 0x00452E74 File Offset: 0x00451074
	// (remove) Token: 0x0600741C RID: 29724 RVA: 0x00452EAC File Offset: 0x004510AC
	public event Action AllItemsRemoved
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600741D RID: 29725 RVA: 0x00452EE4 File Offset: 0x004510E4
	public GClass1655(GInterface156<T> source, Func<T, U> keySelector)
	{
		GClass1655<T, U>.Class1047 @class = new GClass1655<T, U>.Class1047();
		@class.keySelector = keySelector;
		base..ctor();
		@class.gclass1655_0 = this;
		this.Dictionary_0 = new Dictionary<U, GClass1654<T>>();
		foreach (T t in source)
		{
			U key = @class.keySelector(t);
			GClass1654<T> gclass;
			if (this.Dictionary_0.TryGetValue(key, out gclass))
			{
				BindableStateClass<int> count = gclass.Count;
				int value = count.Value;
				count.Value = value + 1;
			}
			else
			{
				this.Dictionary_0[key] = new GClass1654<T>
				{
					Value = t,
					Count = new BindableStateClass<int>(1, null)
				};
			}
		}
		source.ItemAdded += @class.method_0;
		source.ItemRemoved += @class.method_1;
		source.ItemsAdded += @class.method_2;
		source.ItemsRemoved += @class.method_3;
	}

	// Token: 0x0600741E RID: 29726 RVA: 0x001C5F4B File Offset: 0x001C414B
	public IEnumerator<GClass1654<T>> GetEnumerator()
	{
		return this.Dictionary_0.Values.GetEnumerator();
	}

	// Token: 0x0600741F RID: 29727 RVA: 0x001C5F62 File Offset: 0x001C4162
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x04006422 RID: 25634
	[CompilerGenerated]
	[NonSerialized]
	public Action<GClass1654<T>> Action_0;

	// Token: 0x04006423 RID: 25635
	[CompilerGenerated]
	[NonSerialized]
	public Action<GClass1654<T>> Action_1;

	// Token: 0x04006424 RID: 25636
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<GClass1654<T>>> Action_2;

	// Token: 0x04006425 RID: 25637
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<GClass1654<T>>> Action_3;

	// Token: 0x04006426 RID: 25638
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x04006427 RID: 25639
	[NonSerialized]
	public Dictionary<U, GClass1654<T>> Dictionary_0;

	// Token: 0x02002853 RID: 10323
	[CompilerGenerated]
	public class Class1047
	{
		// Token: 0x06011FB8 RID: 73656 RVA: 0x00677FA8 File Offset: 0x006761A8
		public void method_0(T element)
		{
			U u = this.keySelector(element);
			GClass1654<T> gclass;
			if (this.gclass1655_0.Dictionary_0.TryGetValue(u, out gclass))
			{
				BindableStateClass<int> count = gclass.Count;
				int value = count.Value;
				count.Value = value + 1;
				return;
			}
			Dictionary<U, GClass1654<T>> dictionary_ = this.gclass1655_0.Dictionary_0;
			U key = u;
			GClass1654<T> gclass2 = new GClass1654<T>();
			gclass2.Value = element;
			gclass2.Count = new BindableStateClass<int>(1, null);
			gclass = gclass2;
			dictionary_[key] = gclass2;
			Action<GClass1654<T>> action_ = this.gclass1655_0.Action_0;
			if (action_ == null)
			{
				return;
			}
			action_(gclass);
		}

		// Token: 0x06011FB9 RID: 73657 RVA: 0x00678030 File Offset: 0x00676230
		public void method_1(T element)
		{
			U key = this.keySelector(element);
			GClass1654<T> gclass;
			if (!this.gclass1655_0.Dictionary_0.TryGetValue(key, out gclass))
			{
				throw new Exception("this should never happen");
			}
			int num = gclass.Count.Value - 1;
			if (num != 0)
			{
				gclass.Count.Value = num;
				return;
			}
			this.gclass1655_0.Dictionary_0.Remove(key);
			Action<GClass1654<T>> action_ = this.gclass1655_0.Action_1;
			if (action_ == null)
			{
				return;
			}
			action_(gclass);
		}

		// Token: 0x06011FBA RID: 73658 RVA: 0x006780B0 File Offset: 0x006762B0
		public void method_2(IEnumerable<T> elements)
		{
			foreach (T element in elements)
			{
				this.method_0(element);
			}
		}

		// Token: 0x06011FBB RID: 73659 RVA: 0x006780FC File Offset: 0x006762FC
		public void method_3(IEnumerable<T> elements)
		{
			foreach (T element in elements)
			{
				this.method_1(element);
			}
		}

		// Token: 0x0400E7E5 RID: 59365
		public Func<T, U> keySelector;

		// Token: 0x0400E7E6 RID: 59366
		public GClass1655<T, U> gclass1655_0;
	}
}
