using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using JetBrains.Annotations;

// Token: 0x02000E9A RID: 3738
public class GClass1624<T, U> : IDictionary<T, U>, ICollection<KeyValuePair<T, U>>, IEnumerable<KeyValuePair<T, U>>, IEnumerable
{
	// Token: 0x14000150 RID: 336
	// (add) Token: 0x06007344 RID: 29508 RVA: 0x00450D0C File Offset: 0x0044EF0C
	// (remove) Token: 0x06007345 RID: 29509 RVA: 0x00450D44 File Offset: 0x0044EF44
	public event Action<U> ItemAdded
	{
		[CompilerGenerated]
		add
		{
			Action<U> action = this.Action_0;
			Action<U> action2;
			do
			{
				action2 = action;
				Action<U> value2 = (Action<U>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<U>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<U> action = this.Action_0;
			Action<U> action2;
			do
			{
				action2 = action;
				Action<U> value2 = (Action<U>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<U>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000151 RID: 337
	// (add) Token: 0x06007346 RID: 29510 RVA: 0x00450D7C File Offset: 0x0044EF7C
	// (remove) Token: 0x06007347 RID: 29511 RVA: 0x00450DB4 File Offset: 0x0044EFB4
	public event Action<U> ItemRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<U> action = this.Action_1;
			Action<U> action2;
			do
			{
				action2 = action;
				Action<U> value2 = (Action<U>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<U>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<U> action = this.Action_1;
			Action<U> action2;
			do
			{
				action2 = action;
				Action<U> value2 = (Action<U>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<U>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000152 RID: 338
	// (add) Token: 0x06007348 RID: 29512 RVA: 0x00450DEC File Offset: 0x0044EFEC
	// (remove) Token: 0x06007349 RID: 29513 RVA: 0x00450E24 File Offset: 0x0044F024
	public event Action<IEnumerable<U>> ItemsAdded
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<U>> action = this.Action_2;
			Action<IEnumerable<U>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<U>> value2 = (Action<IEnumerable<U>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<U>>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<U>> action = this.Action_2;
			Action<IEnumerable<U>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<U>> value2 = (Action<IEnumerable<U>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<U>>>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000153 RID: 339
	// (add) Token: 0x0600734A RID: 29514 RVA: 0x00450E5C File Offset: 0x0044F05C
	// (remove) Token: 0x0600734B RID: 29515 RVA: 0x00450E94 File Offset: 0x0044F094
	public event Action<IEnumerable<U>> ItemsRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<IEnumerable<U>> action = this.Action_3;
			Action<IEnumerable<U>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<U>> value2 = (Action<IEnumerable<U>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<U>>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEnumerable<U>> action = this.Action_3;
			Action<IEnumerable<U>> action2;
			do
			{
				action2 = action;
				Action<IEnumerable<U>> value2 = (Action<IEnumerable<U>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEnumerable<U>>>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000154 RID: 340
	// (add) Token: 0x0600734C RID: 29516 RVA: 0x00450ECC File Offset: 0x0044F0CC
	// (remove) Token: 0x0600734D RID: 29517 RVA: 0x00450F04 File Offset: 0x0044F104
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

	// Token: 0x0600734E RID: 29518 RVA: 0x001C580E File Offset: 0x001C3A0E
	public GClass1624()
	{
		this.Dictionary_0 = new Dictionary<T, U>();
	}

	// Token: 0x17001025 RID: 4133
	// (get) Token: 0x0600734F RID: 29519 RVA: 0x001C582C File Offset: 0x001C3A2C
	public ICollection<T> Keys
	{
		get
		{
			return this.Dictionary_0.Keys;
		}
	}

	// Token: 0x17001026 RID: 4134
	// (get) Token: 0x06007350 RID: 29520 RVA: 0x001C5839 File Offset: 0x001C3A39
	public ICollection<U> Values
	{
		get
		{
			return this.Dictionary_0.Values;
		}
	}

	// Token: 0x17001027 RID: 4135
	// (get) Token: 0x06007351 RID: 29521 RVA: 0x001C5846 File Offset: 0x001C3A46
	public int Count
	{
		get
		{
			return this.Dictionary_0.Count;
		}
	}

	// Token: 0x17001028 RID: 4136
	// (get) Token: 0x06007352 RID: 29522 RVA: 0x001C5853 File Offset: 0x001C3A53
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x17001029 RID: 4137
	public virtual U this[T key]
	{
		get
		{
			return this.Dictionary_0[key];
		}
		set
		{
			U obj;
			bool flag = this.Dictionary_0.TryGetValue(key, out obj);
			this.Dictionary_0[key] = value;
			if (flag)
			{
				Action<U> action_ = this.Action_1;
				if (action_ != null)
				{
					action_(obj);
				}
			}
			Action<U> action_2 = this.Action_0;
			if (action_2 != null)
			{
				action_2(value);
			}
			this.BindableEvent_0.Invoke();
		}
	}

	// Token: 0x06007355 RID: 29525 RVA: 0x00450F98 File Offset: 0x0044F198
	public GInterface156<U> AsBindableList()
	{
		GClass1623<T, U> result;
		if ((result = this.Gclass1623_0) == null)
		{
			result = (this.Gclass1623_0 = new GClass1623<T, U>(this));
		}
		return result;
	}

	// Token: 0x06007356 RID: 29526 RVA: 0x00450FC0 File Offset: 0x0044F1C0
	public virtual bool Remove(T existingItem)
	{
		U obj;
		if (!this.Dictionary_0.TryGetValue(existingItem, out obj))
		{
			return false;
		}
		Action<U> action_ = this.Action_1;
		if (action_ != null)
		{
			action_(obj);
		}
		if (!this.Dictionary_0.Remove(existingItem))
		{
			return false;
		}
		this.BindableEvent_0.Invoke();
		return true;
	}

	// Token: 0x06007357 RID: 29527 RVA: 0x001C5864 File Offset: 0x001C3A64
	public bool TryGetValue(T key, out U value)
	{
		return this.Dictionary_0.TryGetValue(key, out value);
	}

	// Token: 0x06007358 RID: 29528 RVA: 0x001C5873 File Offset: 0x001C3A73
	public bool ContainsKey(T key)
	{
		return this.Dictionary_0.ContainsKey(key);
	}

	// Token: 0x06007359 RID: 29529 RVA: 0x001C5881 File Offset: 0x001C3A81
	public virtual void Add(T key, [CanBeNull] U value)
	{
		this.Dictionary_0.Add(key, value);
		Action<U> action_ = this.Action_0;
		if (action_ != null)
		{
			action_(value);
		}
		this.BindableEvent_0.Invoke();
	}

	// Token: 0x0600735A RID: 29530 RVA: 0x00451010 File Offset: 0x0044F210
	public virtual void AddRange(IDictionary<T, U> dict)
	{
		foreach (KeyValuePair<T, U> keyValuePair in dict.Where(new Func<KeyValuePair<T, U>, bool>(this.method_0)))
		{
			this.Dictionary_0.Add(keyValuePair.Key, keyValuePair.Value);
		}
		Action<IEnumerable<U>> action_ = this.Action_2;
		if (action_ != null)
		{
			action_(dict.Values);
		}
		this.BindableEvent_0.Invoke();
	}

	// Token: 0x0600735B RID: 29531 RVA: 0x001C58AD File Offset: 0x001C3AAD
	public void Add(KeyValuePair<T, U> item)
	{
		this.Add(item.Key, item.Value);
	}

	// Token: 0x0600735C RID: 29532 RVA: 0x004510A0 File Offset: 0x0044F2A0
	public virtual void Clear()
	{
		Action<IEnumerable<U>> action_ = this.Action_3;
		if (action_ != null)
		{
			action_(this.Dictionary_0.Values);
		}
		Action action_2 = this.Action_4;
		if (action_2 != null)
		{
			action_2();
		}
		this.BindableEvent_0.Invoke();
		this.Dictionary_0.Clear();
	}

	// Token: 0x0600735D RID: 29533 RVA: 0x001C58C3 File Offset: 0x001C3AC3
	public bool Contains(KeyValuePair<T, U> item)
	{
		return this.Dictionary_0.Contains(item);
	}

	// Token: 0x0600735E RID: 29534 RVA: 0x001C58D1 File Offset: 0x001C3AD1
	public void CopyTo(KeyValuePair<T, U>[] array, int arrayIndex)
	{
		((ICollection<KeyValuePair<T, U>>)this.Dictionary_0).CopyTo(array, arrayIndex);
	}

	// Token: 0x0600735F RID: 29535 RVA: 0x001C58E0 File Offset: 0x001C3AE0
	public bool Remove(KeyValuePair<T, U> item)
	{
		return this.Remove(item.Key);
	}

	// Token: 0x06007360 RID: 29536 RVA: 0x001C58EF File Offset: 0x001C3AEF
	public IEnumerator<KeyValuePair<T, U>> GetEnumerator()
	{
		return this.Dictionary_0.GetEnumerator();
	}

	// Token: 0x06007361 RID: 29537 RVA: 0x001C5901 File Offset: 0x001C3B01
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x06007362 RID: 29538 RVA: 0x001C5909 File Offset: 0x001C3B09
	[CompilerGenerated]
	public bool method_0(KeyValuePair<T, U> item)
	{
		return !this.ContainsKey(item.Key);
	}

	// Token: 0x040063C0 RID: 25536
	[CompilerGenerated]
	[NonSerialized]
	public Action<U> Action_0;

	// Token: 0x040063C1 RID: 25537
	[CompilerGenerated]
	[NonSerialized]
	public Action<U> Action_1;

	// Token: 0x040063C2 RID: 25538
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<U>> Action_2;

	// Token: 0x040063C3 RID: 25539
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<U>> Action_3;

	// Token: 0x040063C4 RID: 25540
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x040063C5 RID: 25541
	[NonSerialized]
	public BindableEvent BindableEvent_0 = new BindableEvent();

	// Token: 0x040063C6 RID: 25542
	[NonSerialized]
	public Dictionary<T, U> Dictionary_0;

	// Token: 0x040063C7 RID: 25543
	[NonSerialized]
	public GClass1623<T, U> Gclass1623_0;
}
