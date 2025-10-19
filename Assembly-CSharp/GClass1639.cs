using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000EA1 RID: 3745
public class GClass1639<T> : GInterface156<T>, IEnumerable<!0>, IEnumerable
{
	// Token: 0x1400015D RID: 349
	// (add) Token: 0x060073A1 RID: 29601 RVA: 0x004518F8 File Offset: 0x0044FAF8
	// (remove) Token: 0x060073A2 RID: 29602 RVA: 0x00451930 File Offset: 0x0044FB30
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

	// Token: 0x1400015E RID: 350
	// (add) Token: 0x060073A3 RID: 29603 RVA: 0x00451968 File Offset: 0x0044FB68
	// (remove) Token: 0x060073A4 RID: 29604 RVA: 0x004519A0 File Offset: 0x0044FBA0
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

	// Token: 0x1400015F RID: 351
	// (add) Token: 0x060073A5 RID: 29605 RVA: 0x004519D8 File Offset: 0x0044FBD8
	// (remove) Token: 0x060073A6 RID: 29606 RVA: 0x00451A10 File Offset: 0x0044FC10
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

	// Token: 0x14000160 RID: 352
	// (add) Token: 0x060073A7 RID: 29607 RVA: 0x00451A48 File Offset: 0x0044FC48
	// (remove) Token: 0x060073A8 RID: 29608 RVA: 0x00451A80 File Offset: 0x0044FC80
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

	// Token: 0x14000161 RID: 353
	// (add) Token: 0x060073A9 RID: 29609 RVA: 0x00451AB8 File Offset: 0x0044FCB8
	// (remove) Token: 0x060073AA RID: 29610 RVA: 0x00451AF0 File Offset: 0x0044FCF0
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

	// Token: 0x060073AB RID: 29611 RVA: 0x00451B28 File Offset: 0x0044FD28
	public GClass1639(IEnumerable<GInterface156<T>> lists)
	{
		this.Ienumerable_0 = lists.SelectMany(new Func<GInterface156<T>, IEnumerable<T>>(GClass1639<T>.Class1038.class1038_0.method_0));
		foreach (GInterface156<T> ginterface in lists)
		{
			ginterface.ItemAdded += this.method_0;
			ginterface.ItemRemoved += this.method_1;
			ginterface.ItemsAdded += this.method_2;
			ginterface.ItemsRemoved += this.method_3;
		}
	}

	// Token: 0x060073AC RID: 29612 RVA: 0x001C5B0C File Offset: 0x001C3D0C
	public IEnumerator<T> GetEnumerator()
	{
		return this.Ienumerable_0.GetEnumerator();
	}

	// Token: 0x060073AD RID: 29613 RVA: 0x001C5B19 File Offset: 0x001C3D19
	public IEnumerator GetEnumerator_1()
	{
		return this.GetEnumerator();
	}

	// Token: 0x060073AE RID: 29614 RVA: 0x001C5B21 File Offset: 0x001C3D21
	[CompilerGenerated]
	public void method_0(T item)
	{
		Action<T> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(item);
	}

	// Token: 0x060073AF RID: 29615 RVA: 0x001C5B34 File Offset: 0x001C3D34
	[CompilerGenerated]
	public void method_1(T item)
	{
		Action<T> action_ = this.Action_1;
		if (action_ == null)
		{
			return;
		}
		action_(item);
	}

	// Token: 0x060073B0 RID: 29616 RVA: 0x001C5B47 File Offset: 0x001C3D47
	[CompilerGenerated]
	public void method_2(IEnumerable<T> items)
	{
		Action<IEnumerable<T>> action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_(items);
	}

	// Token: 0x060073B1 RID: 29617 RVA: 0x001C5B5A File Offset: 0x001C3D5A
	[CompilerGenerated]
	public void method_3(IEnumerable<T> items)
	{
		Action<IEnumerable<T>> action_ = this.Action_3;
		if (action_ == null)
		{
			return;
		}
		action_(items);
	}

	// Token: 0x040063D6 RID: 25558
	[NonSerialized]
	public IEnumerable<T> Ienumerable_0;

	// Token: 0x040063D7 RID: 25559
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x040063D8 RID: 25560
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_1;

	// Token: 0x040063D9 RID: 25561
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<T>> Action_2;

	// Token: 0x040063DA RID: 25562
	[CompilerGenerated]
	[NonSerialized]
	public Action<IEnumerable<T>> Action_3;

	// Token: 0x040063DB RID: 25563
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_4;

	// Token: 0x02002849 RID: 10313
	[CompilerGenerated]
	[Serializable]
	public class Class1038
	{
		// Token: 0x06011F93 RID: 73619 RVA: 0x0023B55A File Offset: 0x0023975A
		public IEnumerable<TSource> method_0(GInterface156<TSource> x)
		{
			return x;
		}

		// Token: 0x0400E7CF RID: 59343
		public static readonly GClass1639<TSource>.Class1038 class1038_0 = new GClass1639<TSource>.Class1038();

		// Token: 0x0400E7D0 RID: 59344
		public static Func<GInterface156<TSource>, IEnumerable<TSource>> func_0;
	}
}
