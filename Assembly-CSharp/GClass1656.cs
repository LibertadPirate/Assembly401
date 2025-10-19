using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000EB6 RID: 3766
public class GClass1656<T> : GInterface156<T>, IEnumerable<!0>, IEnumerable
{
	// Token: 0x1400016B RID: 363
	// (add) Token: 0x06007420 RID: 29728 RVA: 0x00452FF0 File Offset: 0x004511F0
	// (remove) Token: 0x06007421 RID: 29729 RVA: 0x00453028 File Offset: 0x00451228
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

	// Token: 0x1400016C RID: 364
	// (add) Token: 0x06007422 RID: 29730 RVA: 0x00453060 File Offset: 0x00451260
	// (remove) Token: 0x06007423 RID: 29731 RVA: 0x00453098 File Offset: 0x00451298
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

	// Token: 0x1400016D RID: 365
	// (add) Token: 0x06007424 RID: 29732 RVA: 0x004530D0 File Offset: 0x004512D0
	// (remove) Token: 0x06007425 RID: 29733 RVA: 0x00453108 File Offset: 0x00451308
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

	// Token: 0x1400016E RID: 366
	// (add) Token: 0x06007426 RID: 29734 RVA: 0x00453140 File Offset: 0x00451340
	// (remove) Token: 0x06007427 RID: 29735 RVA: 0x00453178 File Offset: 0x00451378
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

	// Token: 0x1400016F RID: 367
	// (add) Token: 0x06007428 RID: 29736 RVA: 0x004531B0 File Offset: 0x004513B0
	// (remove) Token: 0x06007429 RID: 29737 RVA: 0x004531E8 File Offset: 0x004513E8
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

	// Token: 0x0600742A RID: 29738 RVA: 0x00453220 File Offset: 0x00451420
	public GClass1656(GInterface156<T> source, Predicate<T> predicate)
	{
		this.Predicate_0 = predicate;
		this.Ginterface156_0 = source;
		source.ItemAdded += this.method_0;
		source.ItemsAdded += this.method_1;
		source.ItemRemoved += this.method_3;
		source.ItemsRemoved += this.method_4;
		source.AllItemsRemoved += this.method_6;
	}

	// Token: 0x0600742B RID: 29739 RVA: 0x001C5F6A File Offset: 0x001C416A
	public IEnumerator<T> GetEnumerator()
	{
		return this.Ginterface156_0.Where(new Func<T, bool>(this.method_7)).GetEnumerator();
	}

	// Token: 0x0600742C RID: 29740 RVA: 0x001C5F88 File Offset: 0x001C4188
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x0600742D RID: 29741 RVA: 0x001C5F90 File Offset: 0x001C4190
	[CompilerGenerated]
	public void method_0(T item)
	{
		if (this.Predicate_0(item))
		{
			Action<T> action_ = this.Action_0;
			if (action_ == null)
			{
				return;
			}
			action_(item);
		}
	}

	// Token: 0x0600742E RID: 29742 RVA: 0x0045329C File Offset: 0x0045149C
	[CompilerGenerated]
	public void method_1(IEnumerable<T> items)
	{
		IEnumerable<T> obj = items.Where(new Func<T, bool>(this.method_2));
		Action<IEnumerable<T>> action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_(obj);
	}

	// Token: 0x0600742F RID: 29743 RVA: 0x001C5FB1 File Offset: 0x001C41B1
	[CompilerGenerated]
	public bool method_2(T item)
	{
		return this.Predicate_0(item);
	}

	// Token: 0x06007430 RID: 29744 RVA: 0x001C5FBF File Offset: 0x001C41BF
	[CompilerGenerated]
	public void method_3(T item)
	{
		if (this.Predicate_0(item))
		{
			Action<T> action_ = this.Action_1;
			if (action_ == null)
			{
				return;
			}
			action_(item);
		}
	}

	// Token: 0x06007431 RID: 29745 RVA: 0x004532D0 File Offset: 0x004514D0
	[CompilerGenerated]
	public void method_4(IEnumerable<T> items)
	{
		IEnumerable<T> enumerable = items.Where(new Func<T, bool>(this.method_5));
		if (enumerable.Any<T>())
		{
			Action<IEnumerable<T>> action_ = this.Action_3;
			if (action_ == null)
			{
				return;
			}
			action_(enumerable);
		}
	}

	// Token: 0x06007432 RID: 29746 RVA: 0x001C5FE0 File Offset: 0x001C41E0
	[CompilerGenerated]
	public bool method_5(T item)
	{
		return this.Predicate_0(item);
	}

	// Token: 0x06007433 RID: 29747 RVA: 0x001C5FEE File Offset: 0x001C41EE
	[CompilerGenerated]
	public void method_6()
	{
		Action action_ = this.Action_4;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x06007434 RID: 29748 RVA: 0x001C6000 File Offset: 0x001C4200
	[CompilerGenerated]
	public bool method_7(T x)
	{
		return this.Predicate_0(x);
	}

	// Token: 0x04006428 RID: 25640
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x04006429 RID: 25641
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_1;

	// Token: 0x0400642A RID: 25642
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<T>> Action_2;

	// Token: 0x0400642B RID: 25643
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<T>> Action_3;

	// Token: 0x0400642C RID: 25644
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x0400642D RID: 25645
	[NonSerialized]
	public Predicate<T> Predicate_0;

	// Token: 0x0400642E RID: 25646
	[NonSerialized]
	public GInterface156<T> Ginterface156_0;
}
