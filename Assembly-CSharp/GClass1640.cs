using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;

// Token: 0x02000EA3 RID: 3747
public class GClass1640<T> : GInterface153<int, T>, GInterface157<T> where T : IUpdatable<T>
{
	// Token: 0x14000164 RID: 356
	// (add) Token: 0x060073B7 RID: 29623 RVA: 0x00451BE4 File Offset: 0x0044FDE4
	// (remove) Token: 0x060073B8 RID: 29624 RVA: 0x00451C1C File Offset: 0x0044FE1C
	public event Action<int, T> ItemAdded
	{
		[CompilerGenerated]
		add
		{
			Action<int, T> action = this.Action_0;
			Action<int, T> action2;
			do
			{
				action2 = action;
				Action<int, T> value2 = (Action<int, T>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, T>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, T> action = this.Action_0;
			Action<int, T> action2;
			do
			{
				action2 = action;
				Action<int, T> value2 = (Action<int, T>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, T>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000165 RID: 357
	// (add) Token: 0x060073B9 RID: 29625 RVA: 0x00451C54 File Offset: 0x0044FE54
	// (remove) Token: 0x060073BA RID: 29626 RVA: 0x00451C8C File Offset: 0x0044FE8C
	public event Action<int> ItemRemoved
	{
		[CompilerGenerated]
		add
		{
			Action<int> action = this.Action_1;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int> action = this.Action_1;
			Action<int> action2;
			do
			{
				action2 = action;
				Action<int> value2 = (Action<int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001031 RID: 4145
	// (get) Token: 0x060073BB RID: 29627 RVA: 0x001C5B6D File Offset: 0x001C3D6D
	public IEnumerable<KeyValuePair<int, T>> Items
	{
		get
		{
			GClass1640<T>.Class1042 @class = new GClass1640<T>.Class1042(-2);
			@class.gclass1640_0 = this;
			return @class;
		}
	}

	// Token: 0x060073BC RID: 29628 RVA: 0x00451CC4 File Offset: 0x0044FEC4
	public void Add(T value)
	{
		int hashCode = value.GetHashCode();
		this.SortedList_0.Add(hashCode, value);
		Action<int, T> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(this.SortedList_0.IndexOfKey(hashCode), value);
	}

	// Token: 0x060073BD RID: 29629 RVA: 0x00451D0C File Offset: 0x0044FF0C
	public bool Remove(T value)
	{
		int hashCode = value.GetHashCode();
		int obj = this.SortedList_0.IndexOfKey(hashCode);
		if (!this.SortedList_0.Remove(hashCode))
		{
			return false;
		}
		Action<int> action_ = this.Action_1;
		if (action_ != null)
		{
			action_(obj);
		}
		return true;
	}

	// Token: 0x060073BE RID: 29630 RVA: 0x00451D58 File Offset: 0x0044FF58
	public void UpdateItems(ICollection<T> newItems)
	{
		using (IEnumerator<T> enumerator = newItems.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass1640<T>.Class1039 @class = new GClass1640<T>.Class1039();
				@class.newItem = enumerator.Current;
				KeyValuePair<int, T> keyValuePair = this.SortedList_0.FirstOrDefault(new Func<KeyValuePair<int, T>, bool>(@class.method_0));
				if (keyValuePair.Value != null)
				{
					T value = keyValuePair.Value;
					value.UpdateFromAnotherItem(@class.newItem);
				}
				else
				{
					this.Add(@class.newItem);
				}
			}
		}
		using (IEnumerator<KeyValuePair<int, T>> enumerator2 = this.SortedList_0.GetEnumerator())
		{
			while (enumerator2.MoveNext())
			{
				GClass1640<T>.Class1040 class2 = new GClass1640<T>.Class1040();
				class2.existingItem = enumerator2.Current;
				if (newItems.FirstOrDefault(new Func<T, bool>(class2.method_0)) == null)
				{
					this.Remove(class2.existingItem.Value);
				}
			}
		}
		this.OnItemsChanged.Invoke();
	}

	// Token: 0x060073BF RID: 29631 RVA: 0x00451E74 File Offset: 0x00450074
	public T First()
	{
		return this.SortedList_0.First<KeyValuePair<int, T>>().Value;
	}

	// Token: 0x060073C0 RID: 29632 RVA: 0x00451E94 File Offset: 0x00450094
	public T Last()
	{
		return this.SortedList_0.Last<KeyValuePair<int, T>>().Value;
	}

	// Token: 0x060073C1 RID: 29633 RVA: 0x001C5B7D File Offset: 0x001C3D7D
	public IEnumerator<T> GetEnumerator()
	{
		GClass1640<T>.Class1041 @class = new GClass1640<T>.Class1041(0);
		@class.gclass1640_0 = this;
		return @class;
	}

	// Token: 0x060073C2 RID: 29634 RVA: 0x001C5B8C File Offset: 0x001C3D8C
	public bool Contains(T item)
	{
		return this.SortedList_0.ContainsKey(item.GetHashCode());
	}

	// Token: 0x040063DC RID: 25564
	[CompilerGenerated]
	[NonSerialized]
	public Action<int, T> Action_0;

	// Token: 0x040063DD RID: 25565
	[CompilerGenerated]
	[NonSerialized]
	public Action<int> Action_1;

	// Token: 0x040063DE RID: 25566
	[NonSerialized]
	public BindableEvent OnItemsChanged = new BindableEvent();

	// Token: 0x040063DF RID: 25567
	[NonSerialized]
	public SortedList<int, T> SortedList_0 = new SortedList<int, T>();

	// Token: 0x0200284A RID: 10314
	[CompilerGenerated]
	public class Class1039
	{
		// Token: 0x06011F95 RID: 73621 RVA: 0x00677CC8 File Offset: 0x00675EC8
		public bool method_0(KeyValuePair<int, T> x)
		{
			T value = x.Value;
			return value.Compare(this.newItem);
		}

		// Token: 0x0400E7D1 RID: 59345
		public T newItem;
	}

	// Token: 0x0200284B RID: 10315
	[CompilerGenerated]
	public class Class1040
	{
		// Token: 0x06011F97 RID: 73623 RVA: 0x0023B56D File Offset: 0x0023976D
		public bool method_0(T x)
		{
			return x.Compare(this.existingItem.Value);
		}

		// Token: 0x0400E7D2 RID: 59346
		public KeyValuePair<int, T> existingItem;
	}
}
