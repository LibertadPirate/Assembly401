using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using UnityEngine;

// Token: 0x02000EA0 RID: 3744
public class GClass1628<T> : GInterface155<T>, GInterface156<T>, IEnumerable<!0>, IEnumerable, IList<T>, ICollection<T>
{
	// Token: 0x14000157 RID: 343
	// (add) Token: 0x06007376 RID: 29558 RVA: 0x00451290 File Offset: 0x0044F490
	// (remove) Token: 0x06007377 RID: 29559 RVA: 0x004512C8 File Offset: 0x0044F4C8
	public event Action<T> ItemAdded
	{
		[CompilerGenerated]
		add
		{
			Action<T> action = this.Action_0;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T> action = this.Action_0;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000158 RID: 344
	// (add) Token: 0x06007378 RID: 29560 RVA: 0x00451300 File Offset: 0x0044F500
	// (remove) Token: 0x06007379 RID: 29561 RVA: 0x00451338 File Offset: 0x0044F538
	public event Action<T> ItemRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<T> action = this.Action_1;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T> action = this.Action_1;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000159 RID: 345
	// (add) Token: 0x0600737A RID: 29562 RVA: 0x00451370 File Offset: 0x0044F570
	// (remove) Token: 0x0600737B RID: 29563 RVA: 0x004513A8 File Offset: 0x0044F5A8
	public event Action<IEnumerable<T>> ItemsAdded
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<T>> action = this.Action_2;
			Action<IEnumerable<T>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<T>> value2 = (Action<IEnumerable<T>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<T>>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<T>> action = this.Action_2;
			Action<IEnumerable<T>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<T>> value2 = (Action<IEnumerable<T>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<T>>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400015A RID: 346
	// (add) Token: 0x0600737C RID: 29564 RVA: 0x004513E0 File Offset: 0x0044F5E0
	// (remove) Token: 0x0600737D RID: 29565 RVA: 0x00451418 File Offset: 0x0044F618
	public event Action<IEnumerable<T>> ItemsRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<T>> action = this.Action_3;
			Action<IEnumerable<T>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<T>> value2 = (Action<IEnumerable<T>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<T>>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<T>> action = this.Action_3;
			Action<IEnumerable<T>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<T>> value2 = (Action<IEnumerable<T>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<T>>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400015B RID: 347
	// (add) Token: 0x0600737E RID: 29566 RVA: 0x00451450 File Offset: 0x0044F650
	// (remove) Token: 0x0600737F RID: 29567 RVA: 0x00451488 File Offset: 0x0044F688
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

	// Token: 0x1400015C RID: 348
	// (add) Token: 0x06007380 RID: 29568 RVA: 0x004514C0 File Offset: 0x0044F6C0
	// (remove) Token: 0x06007381 RID: 29569 RVA: 0x004514F8 File Offset: 0x0044F6F8
	public event Action<T> ItemUpdated
	{
		[CompilerGenerated]
		add
		{
			Action<T> action = this.Action_5;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<T> action = this.Action_5;
			Action<T> action2;
			do
			{
				action2 = action;
				Action<T> value2 = (Action<T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<T>>(ref this.Action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1700102A RID: 4138
	// (get) Token: 0x06007382 RID: 29570 RVA: 0x001C5979 File Offset: 0x001C3B79
	// (set) Token: 0x06007383 RID: 29571 RVA: 0x001C5981 File Offset: 0x001C3B81
	public bool IsExceptionSafe { get; set; }

	// Token: 0x1700102B RID: 4139
	// (get) Token: 0x06007384 RID: 29572 RVA: 0x001C598A File Offset: 0x001C3B8A
	public BindableEvent ItemsChanged { get; } = new BindableEvent();

	// Token: 0x1700102C RID: 4140
	// (get) Token: 0x06007385 RID: 29573 RVA: 0x001C5992 File Offset: 0x001C3B92
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x1700102D RID: 4141
	// (get) Token: 0x06007386 RID: 29574 RVA: 0x001C599F File Offset: 0x001C3B9F
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700102E RID: 4142
	public T this[int index]
	{
		get
		{
			return this.List_0[index];
		}
		set
		{
			T obj = this.List_0[index];
			this.List_0[index] = value;
			this.method_2(obj);
			this.method_1(value);
			this.ItemsChanged.Invoke();
		}
	}

	// Token: 0x1700102F RID: 4143
	public T this[T item]
	{
		get
		{
			int num = this.IndexOf(item);
			if (num == -1)
			{
				return default(T);
			}
			return this.List_0[num];
		}
		set
		{
			this[this.IndexOf(value)] = value;
		}
	}

	// Token: 0x0600738B RID: 29579 RVA: 0x001C59C0 File Offset: 0x001C3BC0
	public GClass1628()
	{
		this.List_0 = new List<T>();
	}

	// Token: 0x0600738C RID: 29580 RVA: 0x001C59E9 File Offset: 0x001C3BE9
	public GClass1628(IEnumerable<T> items)
	{
		this.List_0 = new List<T>(items);
	}

	// Token: 0x0600738D RID: 29581 RVA: 0x001C5A13 File Offset: 0x001C3C13
	public GClass1628(Comparison<T> comparer)
	{
		this.List_0 = new List<T>();
		this.Comparison_0 = comparer;
		this.Bool_1 = (comparer != null);
	}

	// Token: 0x0600738E RID: 29582 RVA: 0x001C5A4D File Offset: 0x001C3C4D
	public void CopyTo(T[] array, int arrayIndex)
	{
		this.List_0.CopyTo(array, arrayIndex);
	}

	// Token: 0x0600738F RID: 29583 RVA: 0x001C5A5C File Offset: 0x001C3C5C
	public void method_0(T item)
	{
		if (!this.Bool_1)
		{
			return;
		}
		this.List_0.Sort(this.Comparison_0);
		this.ItemsChanged.Invoke();
		this.method_6(item);
	}

	// Token: 0x06007390 RID: 29584 RVA: 0x001C5A8A File Offset: 0x001C3C8A
	public virtual bool Remove(T existingItem)
	{
		if (!this.List_0.Remove(existingItem))
		{
			return false;
		}
		this.method_2(existingItem);
		this.ItemsChanged.Invoke();
		this.CountChanged.Value = this.List_0.Count;
		return true;
	}

	// Token: 0x06007391 RID: 29585 RVA: 0x001C5AC5 File Offset: 0x001C3CC5
	public int IndexOf(T item)
	{
		return this.List_0.IndexOf(item);
	}

	// Token: 0x06007392 RID: 29586 RVA: 0x004515A0 File Offset: 0x0044F7A0
	public void Insert(int index, T item)
	{
		this.List_0.Insert(index, item);
		if (this.Bool_1)
		{
			this.List_0.Sort(this.Comparison_0);
		}
		this.method_1(item);
		this.ItemsChanged.Invoke();
		this.CountChanged.Value = this.List_0.Count;
	}

	// Token: 0x06007393 RID: 29587 RVA: 0x004515FC File Offset: 0x0044F7FC
	public void RemoveAt(int index)
	{
		T obj = this.List_0[index];
		this.List_0.RemoveAt(index);
		this.method_2(obj);
		this.ItemsChanged.Invoke();
		this.CountChanged.Value = this.List_0.Count;
	}

	// Token: 0x06007394 RID: 29588 RVA: 0x0045164C File Offset: 0x0044F84C
	public virtual void Add(T newItem)
	{
		this.List_0.Add(newItem);
		if (this.Bool_1)
		{
			this.List_0.Sort(this.Comparison_0);
		}
		this.method_1(newItem);
		this.ItemsChanged.Invoke();
		this.CountChanged.Value = this.List_0.Count;
	}

	// Token: 0x06007395 RID: 29589 RVA: 0x004516A8 File Offset: 0x0044F8A8
	public void AddRange(IEnumerable<T> list)
	{
		T[] array = list.Where(new Func<T, bool>(this.method_7)).ToArray<T>();
		this.List_0.AddRange(array);
		if (this.Bool_1)
		{
			this.List_0.Sort(this.Comparison_0);
		}
		this.method_3(array);
		this.ItemsChanged.Invoke();
		this.CountChanged.Value = this.List_0.Count;
	}

	// Token: 0x06007396 RID: 29590 RVA: 0x0045171C File Offset: 0x0044F91C
	public virtual void Clear()
	{
		List<T> list_ = this.List_0;
		this.List_0 = new List<T>();
		this.CountChanged.Value = 0;
		this.method_4(list_);
		this.method_5();
		this.ItemsChanged.Invoke();
	}

	// Token: 0x06007397 RID: 29591 RVA: 0x001C5AD3 File Offset: 0x001C3CD3
	public bool Contains(T item)
	{
		return this.List_0.Contains(item);
	}

	// Token: 0x06007398 RID: 29592 RVA: 0x001C5AE1 File Offset: 0x001C3CE1
	public IEnumerator<T> GetEnumerator()
	{
		return this.List_0.GetEnumerator();
	}

	// Token: 0x06007399 RID: 29593 RVA: 0x001C5AF3 File Offset: 0x001C3CF3
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600739A RID: 29594 RVA: 0x00451760 File Offset: 0x0044F960
	public void method_1(T obj)
	{
		try
		{
			Action<T> action_ = this.Action_0;
			if (action_ != null)
			{
				action_(obj);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (!this.IsExceptionSafe)
			{
				throw;
			}
		}
	}

	// Token: 0x0600739B RID: 29595 RVA: 0x004517A4 File Offset: 0x0044F9A4
	public void method_2(T obj)
	{
		try
		{
			Action<T> action_ = this.Action_1;
			if (action_ != null)
			{
				action_(obj);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (!this.IsExceptionSafe)
			{
				throw;
			}
		}
	}

	// Token: 0x0600739C RID: 29596 RVA: 0x004517E8 File Offset: 0x0044F9E8
	public void method_3(IEnumerable<T> obj)
	{
		try
		{
			Action<IEnumerable<T>> action_ = this.Action_2;
			if (action_ != null)
			{
				action_(obj);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (!this.IsExceptionSafe)
			{
				throw;
			}
		}
	}

	// Token: 0x0600739D RID: 29597 RVA: 0x0045182C File Offset: 0x0044FA2C
	public void method_4(IEnumerable<T> obj)
	{
		try
		{
			Action<IEnumerable<T>> action_ = this.Action_3;
			if (action_ != null)
			{
				action_(obj);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (!this.IsExceptionSafe)
			{
				throw;
			}
		}
	}

	// Token: 0x0600739E RID: 29598 RVA: 0x00451870 File Offset: 0x0044FA70
	public void method_5()
	{
		try
		{
			Action action_ = this.Action_4;
			if (action_ != null)
			{
				action_();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (!this.IsExceptionSafe)
			{
				throw;
			}
		}
	}

	// Token: 0x0600739F RID: 29599 RVA: 0x004518B4 File Offset: 0x0044FAB4
	public void method_6(T obj)
	{
		try
		{
			Action<T> action_ = this.Action_5;
			if (action_ != null)
			{
				action_(obj);
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			if (!this.IsExceptionSafe)
			{
				throw;
			}
		}
	}

	// Token: 0x060073A0 RID: 29600 RVA: 0x001C5AFB File Offset: 0x001C3CFB
	[CompilerGenerated]
	public bool method_7(T x)
	{
		return !this.List_0.Contains(x);
	}

	// Token: 0x040063CA RID: 25546
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x040063CB RID: 25547
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_1;

	// Token: 0x040063CC RID: 25548
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<T>> Action_2;

	// Token: 0x040063CD RID: 25549
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<T>> Action_3;

	// Token: 0x040063CE RID: 25550
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x040063CF RID: 25551
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_5;

	// Token: 0x040063D0 RID: 25552
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040063D1 RID: 25553
	[CompilerGenerated]
	[NonSerialized]
	public BindableEvent BindableEvent_0;

	// Token: 0x040063D2 RID: 25554
	public readonly BindableStateClass<int> CountChanged = new BindableStateClass<int>();

	// Token: 0x040063D3 RID: 25555
	[NonSerialized]
	public List<T> List_0;

	// Token: 0x040063D4 RID: 25556
	[NonSerialized]
	public Comparison<T> Comparison_0;

	// Token: 0x040063D5 RID: 25557
	[NonSerialized]
	public bool Bool_1;
}
