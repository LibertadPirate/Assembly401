using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000EEF RID: 3823
public abstract class GClass1666<T> : ICollection<T>, IEnumerable<!0>, IEnumerable where T : class, GInterface163
{
	// Token: 0x170010AB RID: 4267
	// (get) Token: 0x06007644 RID: 30276
	public abstract string ItemTypeName { get; }

	// Token: 0x06007645 RID: 30277 RVA: 0x001C7925 File Offset: 0x001C5B25
	public void Add(T item)
	{
		this.Insert(this.List_0.Count, item);
	}

	// Token: 0x06007646 RID: 30278 RVA: 0x00458148 File Offset: 0x00456348
	public bool TryGetIndexByName(string name, out int result)
	{
		for (int i = 0; i < this.List_0.Count; i++)
		{
			if (this.List_0[i].Name == name)
			{
				result = i;
				return true;
			}
		}
		result = -1;
		return false;
	}

	// Token: 0x06007647 RID: 30279 RVA: 0x00458194 File Offset: 0x00456394
	public void Insert(int index, T item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item argument can't be null");
		}
		if (item.Name != null && this.Dictionary_0.ContainsKey(item.Name))
		{
			throw new Exception1(string.Format("A {0} by that name already exists in the data source", this.ItemTypeName));
		}
		if (this.List_0.Contains(item))
		{
			throw new Exception1(string.Format("The {0} is already added to the collection", this.ItemTypeName));
		}
		this.List_0.Insert(index, item);
		item.NameChanged += this.method_0;
		if (item.Name != null)
		{
			this.Dictionary_0.Add(item.Name, item);
		}
		if (this.EventHandler_0 != null)
		{
			this.EventHandler_0(this, EventArgs.Empty);
		}
	}

	// Token: 0x1400017F RID: 383
	// (add) Token: 0x06007648 RID: 30280 RVA: 0x00458274 File Offset: 0x00456474
	// (remove) Token: 0x06007649 RID: 30281 RVA: 0x004582AC File Offset: 0x004564AC
	public event Action<string, GInterface163> NameChanged
	{
		[CompilerGenerated]
		add
		{
			Action<string, GInterface163> action = this.Action_0;
			Action<string, GInterface163> action2;
			do
			{
				action2 = action;
				Action<string, GInterface163> value2 = (Action<string, GInterface163>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string, GInterface163>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, GInterface163> action = this.Action_0;
			Action<string, GInterface163> action2;
			do
			{
				action2 = action;
				Action<string, GInterface163> value2 = (Action<string, GInterface163>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string, GInterface163>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000180 RID: 384
	// (add) Token: 0x0600764A RID: 30282 RVA: 0x004582E4 File Offset: 0x004564E4
	// (remove) Token: 0x0600764B RID: 30283 RVA: 0x0045831C File Offset: 0x0045651C
	public event EventHandler OrderChanged
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = this.EventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.EventHandler_0, value2, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = this.EventHandler_0;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange<EventHandler>(ref this.EventHandler_0, value2, eventHandler2);
			}
			while (eventHandler != eventHandler2);
		}
	}

	// Token: 0x14000181 RID: 385
	// (add) Token: 0x0600764C RID: 30284 RVA: 0x00458354 File Offset: 0x00456554
	// (remove) Token: 0x0600764D RID: 30285 RVA: 0x0045838C File Offset: 0x0045658C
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

	// Token: 0x170010AC RID: 4268
	public T this[int index]
	{
		get
		{
			return this.List_0[index];
		}
	}

	// Token: 0x170010AD RID: 4269
	public T this[string name]
	{
		get
		{
			T result;
			if (!this.Dictionary_0.TryGetValue(name, out result))
			{
				throw new Exception2(string.Format("A {0} by the name {1} does not exist in the collection", this.ItemTypeName, name));
			}
			return result;
		}
	}

	// Token: 0x06007650 RID: 30288 RVA: 0x004583FC File Offset: 0x004565FC
	public void method_0(string prevName, GInterface163 item)
	{
		if (prevName == item.Name)
		{
			return;
		}
		if (this.Dictionary_0.ContainsKey(item.Name))
		{
			item.CancelNameChange();
			throw new Exception1(string.Format("A {0} by that name already exists in the data source", this.ItemTypeName));
		}
		if (prevName != null && !this.Dictionary_0.Remove(prevName))
		{
			item.CancelNameChange();
			throw new Exception0(string.Format("Renaming {0} failed", this.ItemTypeName));
		}
		if (item.Name != null)
		{
			this.Dictionary_0.Add(item.Name, (T)((object)item));
		}
		if (this.Action_0 != null)
		{
			this.Action_0(prevName, item);
		}
	}

	// Token: 0x06007651 RID: 30289 RVA: 0x004584A8 File Offset: 0x004566A8
	public void Clear()
	{
		foreach (T t in this.List_0)
		{
			t.NameChanged -= this.method_0;
			if (this.Action_1 != null)
			{
				this.Action_1(t);
			}
		}
		this.List_0.Clear();
		this.Dictionary_0.Clear();
		if (this.EventHandler_0 != null)
		{
			this.EventHandler_0(this, EventArgs.Empty);
		}
	}

	// Token: 0x06007652 RID: 30290 RVA: 0x001C7947 File Offset: 0x001C5B47
	public bool Contains(T item)
	{
		return this.List_0.Contains(item);
	}

	// Token: 0x06007653 RID: 30291 RVA: 0x001C7955 File Offset: 0x001C5B55
	public void CopyTo(T[] array, int arrayIndex)
	{
		this.List_0.CopyTo(array, arrayIndex);
	}

	// Token: 0x170010AE RID: 4270
	// (get) Token: 0x06007654 RID: 30292 RVA: 0x001C7964 File Offset: 0x001C5B64
	public int Count
	{
		get
		{
			return this.List_0.Count;
		}
	}

	// Token: 0x170010AF RID: 4271
	// (get) Token: 0x06007655 RID: 30293 RVA: 0x001C7971 File Offset: 0x001C5B71
	public bool IsReadOnly
	{
		get
		{
			return false;
		}
	}

	// Token: 0x06007656 RID: 30294 RVA: 0x00458550 File Offset: 0x00456750
	public bool Remove(T item)
	{
		if (this.List_0.Remove(item))
		{
			if (item.Name != null)
			{
				this.Dictionary_0.Remove(item.Name);
			}
			item.NameChanged -= this.method_0;
			if (this.Action_1 != null)
			{
				this.Action_1(item);
			}
			if (this.EventHandler_0 != null)
			{
				this.EventHandler_0(this, EventArgs.Empty);
			}
			return true;
		}
		return false;
	}

	// Token: 0x06007657 RID: 30295 RVA: 0x001C7974 File Offset: 0x001C5B74
	public IEnumerator<T> GetEnumerator()
	{
		return this.List_0.GetEnumerator();
	}

	// Token: 0x06007658 RID: 30296 RVA: 0x001C7986 File Offset: 0x001C5B86
	public IEnumerator GetEnumerator_1()
	{
		return this.List_0.GetEnumerator();
	}

	// Token: 0x06007659 RID: 30297 RVA: 0x001C7998 File Offset: 0x001C5B98
	public GClass1666()
	{
	}

	// Token: 0x04006516 RID: 25878
	[NonSerialized]
	public Dictionary<string, T> Dictionary_0 = new Dictionary<string, T>();

	// Token: 0x04006517 RID: 25879
	[NonSerialized]
	public List<T> List_0 = new List<T>();

	// Token: 0x04006518 RID: 25880
	[CompilerGenerated]
	[NonSerialized]
	public Action<string, GInterface163> Action_0;

	// Token: 0x04006519 RID: 25881
	[CompilerGenerated]
	[NonSerialized]
	public EventHandler EventHandler_0;

	// Token: 0x0400651A RID: 25882
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_1;
}
