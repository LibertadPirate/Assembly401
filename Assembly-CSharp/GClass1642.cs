using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Diz.Binding;
using JetBrains.Annotations;

// Token: 0x02000EA6 RID: 3750
public abstract class GClass1642<T> : IBindable<!0>
{
	// Token: 0x060073D1 RID: 29649 RVA: 0x001C5C22 File Offset: 0x001C3E22
	public GClass1642(IEqualityComparer<T> equalityComparer = null)
	{
		this.IequalityComparer_0 = equalityComparer;
	}

	// Token: 0x17001033 RID: 4147
	// (get) Token: 0x060073D2 RID: 29650 RVA: 0x001C5C3C File Offset: 0x001C3E3C
	[CanBeNull]
	public IReadOnlyList<Action<T>> Handlers
	{
		get
		{
			return this.List_0_1;
		}
	}

	// Token: 0x17001034 RID: 4148
	// (get) Token: 0x060073D3 RID: 29651 RVA: 0x001C5C44 File Offset: 0x001C3E44
	public bool HasHandlers
	{
		get
		{
			return this.List_0_1 != null && this.List_0_1.Count > 0;
		}
	}

	// Token: 0x17001035 RID: 4149
	// (get) Token: 0x060073D4 RID: 29652 RVA: 0x001C5C5E File Offset: 0x001C3E5E
	public bool HasCheckChanges
	{
		get
		{
			return this.List_1_1 != null && this.List_1_1.Count > 0;
		}
	}

	// Token: 0x17001036 RID: 4150
	// (get) Token: 0x060073D5 RID: 29653 RVA: 0x00451EF8 File Offset: 0x004500F8
	public List<Action<T>> List_0
	{
		get
		{
			List<Action<T>> result;
			if ((result = this.List_0_1) == null)
			{
				result = (this.List_0_1 = new List<Action<T>>(16));
			}
			return result;
		}
	}

	// Token: 0x17001037 RID: 4151
	// (get) Token: 0x060073D6 RID: 29654 RVA: 0x00451F20 File Offset: 0x00450120
	public List<IHandler> List_1
	{
		get
		{
			List<IHandler> result;
			if ((result = this.List_1_1) == null)
			{
				result = (this.List_1_1 = new List<IHandler>(16));
			}
			return result;
		}
	}

	// Token: 0x17001038 RID: 4152
	// (get) Token: 0x060073D7 RID: 29655 RVA: 0x001C5C78 File Offset: 0x001C3E78
	// (set) Token: 0x060073D8 RID: 29656 RVA: 0x001C5C80 File Offset: 0x001C3E80
	public virtual T Value
	{
		get
		{
			return this.Gparam_0;
		}
		set
		{
		}
	}

	// Token: 0x060073D9 RID: 29657 RVA: 0x001C5C82 File Offset: 0x001C3E82
	public virtual Action Bind(Action<T> handler)
	{
		Action result = this.Subscribe(handler);
		handler(this.Gparam_0);
		return result;
	}

	// Token: 0x060073DA RID: 29658 RVA: 0x00451F48 File Offset: 0x00450148
	public Action Subscribe(Action<T> handler)
	{
		GClass1642<T>.Class1043 @class = new GClass1642<T>.Class1043();
		@class.gclass1642_0 = this;
		@class.handler = handler;
		this.method_2();
		this.List_0.Add(@class.handler);
		return new Action(@class.method_0);
	}

	// Token: 0x060073DB RID: 29659 RVA: 0x001C5C97 File Offset: 0x001C3E97
	public virtual void Unbind(Action<T> handler)
	{
		if (this.Bool_0)
		{
			this.Queue_0.Enqueue(handler);
			return;
		}
		List<Action<T>> list_0_ = this.List_0_1;
		if (list_0_ == null)
		{
			return;
		}
		list_0_.Remove(handler);
	}

	// Token: 0x060073DC RID: 29660 RVA: 0x00451F8C File Offset: 0x0045018C
	public virtual Action BindWithoutValue(IHandler handler)
	{
		GClass1642<T>.Class1044 @class = new GClass1642<T>.Class1044();
		@class.gclass1642_0 = this;
		@class.handler = handler;
		this.method_2();
		this.List_1.Add(@class.handler);
		@class.handler.CheckChanges();
		return new Action(@class.method_0);
	}

	// Token: 0x060073DD RID: 29661 RVA: 0x00451FDC File Offset: 0x004501DC
	public void method_0(T newState)
	{
		if (this.method_1(newState))
		{
			return;
		}
		this.Bool_0 = true;
		this.Gparam_0 = newState;
		if (this.HasHandlers)
		{
			foreach (Action<T> action in this.List_0_1)
			{
				action(this.Gparam_0);
			}
		}
		if (this.HasCheckChanges)
		{
			foreach (IHandler handler in this.List_1_1)
			{
				handler.CheckChanges();
			}
		}
		this.Bool_0 = false;
		while (this.Queue_0.Count > 0)
		{
			this.Unbind(this.Queue_0.Dequeue());
		}
	}

	// Token: 0x060073DE RID: 29662 RVA: 0x001C5CC0 File Offset: 0x001C3EC0
	public bool method_1(T newState)
	{
		return (this.IequalityComparer_0 ?? EqualityComparer<T>.Default).Equals(this.Gparam_0, newState);
	}

	// Token: 0x060073DF RID: 29663 RVA: 0x001C5CDD File Offset: 0x001C3EDD
	public void method_2()
	{
		if (this.Bool_0)
		{
			throw new Exception("Current operation is not supported while updating value!");
		}
	}

	// Token: 0x060073E0 RID: 29664 RVA: 0x001C5CF2 File Offset: 0x001C3EF2
	public static implicit operator T(GClass1642<T> setting)
	{
		return setting.Value;
	}

	// Token: 0x040063E0 RID: 25568
	[NonSerialized]
	public T Gparam_0;

	// Token: 0x040063E1 RID: 25569
	[NonSerialized]
	public IEqualityComparer<T> IequalityComparer_0;

	// Token: 0x040063E2 RID: 25570
	[NonSerialized]
	public List<Action<T>> List_0_1;

	// Token: 0x040063E3 RID: 25571
	[NonSerialized]
	public List<IHandler> List_1_1;

	// Token: 0x040063E4 RID: 25572
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040063E5 RID: 25573
	[NonSerialized]
	public Queue<Action<T>> Queue_0 = new Queue<Action<T>>();

	// Token: 0x0200284E RID: 10318
	[CompilerGenerated]
	public class Class1043
	{
		// Token: 0x06011FA9 RID: 73641 RVA: 0x0023B630 File Offset: 0x00239830
		public void method_0()
		{
			this.gclass1642_0.Unbind(this.handler);
		}

		// Token: 0x0400E7DD RID: 59357
		public GClass1642<T> gclass1642_0;

		// Token: 0x0400E7DE RID: 59358
		public Action<T> handler;
	}

	// Token: 0x0200284F RID: 10319
	[CompilerGenerated]
	public class Class1044
	{
		// Token: 0x06011FAB RID: 73643 RVA: 0x0023B64B File Offset: 0x0023984B
		public void method_0()
		{
			this.gclass1642_0.method_2();
			this.gclass1642_0.List_1.Remove(this.handler);
		}

		// Token: 0x0400E7DF RID: 59359
		public GClass1642<T> gclass1642_0;

		// Token: 0x0400E7E0 RID: 59360
		public IHandler handler;
	}
}
