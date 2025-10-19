using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using Diz.Binding;
using UnityEngine.Events;

// Token: 0x020006C5 RID: 1733
public class CompositeDisposableClass : IDisposable
{
	// Token: 0x1700094D RID: 2381
	// (get) Token: 0x06003986 RID: 14726 RVA: 0x0019D74B File Offset: 0x0019B94B
	public CancellationToken CancellationToken
	{
		get
		{
			if (this.CancellationTokenSource_0 == null)
			{
				this.CancellationTokenSource_0 = new CancellationTokenSource();
				this.AddDisposable(new Action(this.method_0));
			}
			return this.CancellationTokenSource_0.Token;
		}
	}

	// Token: 0x06003987 RID: 14727 RVA: 0x0019D77D File Offset: 0x0019B97D
	public CompositeDisposableClass()
	{
		this.List_0 = null;
	}

	// Token: 0x06003988 RID: 14728 RVA: 0x0019D78C File Offset: 0x0019B98C
	public CompositeDisposableClass(int capacity)
	{
		this.List_0 = new List<Action>(capacity);
	}

	// Token: 0x06003989 RID: 14729 RVA: 0x00350998 File Offset: 0x0034EB98
	public void AddDisposable(Action destroy)
	{
		if (this.List_0 == null && this.Action_0 == null)
		{
			this.Action_0 = destroy;
			return;
		}
		this.List_0 = (this.List_0 ?? new List<Action>(8));
		if (this.Action_0 != null)
		{
			this.List_0.Add(this.Action_0);
			this.Action_0 = null;
		}
		this.List_0.Add(destroy);
	}

	// Token: 0x0600398A RID: 14730 RVA: 0x0019D7A0 File Offset: 0x0019B9A0
	public T AddDisposable<T>(T disposable) where T : class, IDisposable
	{
		this.AddDisposable(new Action(disposable.Dispose));
		return disposable;
	}

	// Token: 0x0600398B RID: 14731 RVA: 0x00350A00 File Offset: 0x0034EC00
	public void DisposeReference<T>(ref T disposable) where T : class, IDisposable
	{
		if (disposable == null)
		{
			return;
		}
		Action action = new Action(disposable.Dispose);
		if (this.List_0 != null)
		{
			this.List_0.Remove(action);
		}
		else if (this.Action_0 == action)
		{
			this.Action_0 = null;
		}
		action();
		disposable = default(T);
	}

	// Token: 0x0600398C RID: 14732 RVA: 0x00350A6C File Offset: 0x0034EC6C
	public void SubscribeEvent(UnityEvent unityEvent, UnityAction handler)
	{
		CompositeDisposableClass.Class486 @class = new CompositeDisposableClass.Class486();
		@class.unityEvent = unityEvent;
		@class.handler = handler;
		@class.unityEvent.AddListener(@class.handler);
		this.AddDisposable(new Action(@class.method_0));
	}

	// Token: 0x0600398D RID: 14733 RVA: 0x00350AB0 File Offset: 0x0034ECB0
	public void SubscribeEvent<T>(UnityEvent<T> unityEvent, UnityAction<T> handler)
	{
		CompositeDisposableClass.Class487<T> @class = new CompositeDisposableClass.Class487<T>();
		@class.unityEvent = unityEvent;
		@class.handler = handler;
		@class.unityEvent.AddListener(@class.handler);
		this.AddDisposable(new Action(@class.method_0));
	}

	// Token: 0x0600398E RID: 14734 RVA: 0x0019D7BB File Offset: 0x0019B9BB
	public void BindEvent(UnityEvent unityEvent, UnityAction handler)
	{
		this.SubscribeEvent(unityEvent, handler);
		handler();
	}

	// Token: 0x0600398F RID: 14735 RVA: 0x0019D7CB File Offset: 0x0019B9CB
	public void BindEvent<T>(UnityEvent<T> unityEvent, UnityAction<T> handler, T value)
	{
		this.SubscribeEvent<T>(unityEvent, handler);
		handler(value);
	}

	// Token: 0x06003990 RID: 14736 RVA: 0x0019D7DC File Offset: 0x0019B9DC
	public void SubscribeEvent(IBindableEvent @event, Action handler)
	{
		this.AddDisposable(@event.Subscribe(handler));
	}

	// Token: 0x06003991 RID: 14737 RVA: 0x0019D7EB File Offset: 0x0019B9EB
	public void SubscribeEvent<T>(GInterface152<T> @event, Action<T> handler)
	{
		this.AddDisposable(@event.Subscribe(handler));
	}

	// Token: 0x06003992 RID: 14738 RVA: 0x0019D7FA File Offset: 0x0019B9FA
	public void BindEvent(IBindableEvent @event, Action handler)
	{
		this.AddDisposable(@event.Bind(handler));
	}

	// Token: 0x06003993 RID: 14739 RVA: 0x0019D809 File Offset: 0x0019BA09
	public void BindEvent<T>(GInterface152<T> @event, Action<T> handler, T defaultValue)
	{
		this.AddDisposable(@event.Bind(handler, defaultValue));
	}

	// Token: 0x06003994 RID: 14740 RVA: 0x0019D819 File Offset: 0x0019BA19
	public void BindState<T>(IBindable<T> state, Action<T> handler)
	{
		this.AddDisposable(state.Bind(handler));
	}

	// Token: 0x06003995 RID: 14741 RVA: 0x0019D828 File Offset: 0x0019BA28
	public void SubscribeState<T>(IBindable<T> state, Action<T> handler)
	{
		this.AddDisposable(state.Subscribe(handler));
	}

	// Token: 0x06003996 RID: 14742 RVA: 0x00350AF4 File Offset: 0x0034ECF4
	public void Dispose()
	{
		Action action_ = this.Action_0;
		if (action_ != null)
		{
			action_();
		}
		this.Action_0 = null;
		if (this.List_0 != null && this.List_0.Count >= 1)
		{
			foreach (Action action in this.List_0)
			{
				action();
			}
			this.List_0.Clear();
			return;
		}
	}

	// Token: 0x06003997 RID: 14743 RVA: 0x0019D837 File Offset: 0x0019BA37
	public void method_0()
	{
		if (this.CancellationTokenSource_0 == null)
		{
			return;
		}
		this.CancellationTokenSource_0.Cancel(false);
		this.CancellationTokenSource_0.Dispose();
		this.CancellationTokenSource_0 = null;
	}

	// Token: 0x04002E17 RID: 11799
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04002E18 RID: 11800
	[NonSerialized]
	public List<Action> List_0;

	// Token: 0x04002E19 RID: 11801
	[NonSerialized]
	public CancellationTokenSource CancellationTokenSource_0;

	// Token: 0x02002430 RID: 9264
	[CompilerGenerated]
	public class Class486
	{
		// Token: 0x0601137D RID: 70525 RVA: 0x0023313F File Offset: 0x0023133F
		public void method_0()
		{
			this.unityEvent.RemoveListener(this.handler);
		}

		// Token: 0x0400D6BE RID: 54974
		public UnityEvent unityEvent;

		// Token: 0x0400D6BF RID: 54975
		public UnityAction handler;
	}

	// Token: 0x02002431 RID: 9265
	[CompilerGenerated]
	public class Class487<T>
	{
		// Token: 0x0601137F RID: 70527 RVA: 0x0023315A File Offset: 0x0023135A
		public void method_0()
		{
			this.unityEvent.RemoveListener(this.handler);
		}

		// Token: 0x0400D6C0 RID: 54976
		public UnityEvent<T> unityEvent;

		// Token: 0x0400D6C1 RID: 54977
		public UnityAction<T> handler;
	}
}
