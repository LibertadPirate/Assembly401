using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02000E9E RID: 3742
public class OnEventClass<T> : GInterface152<T>
{
	// Token: 0x14000156 RID: 342
	// (add) Token: 0x0600736D RID: 29549 RVA: 0x0045119C File Offset: 0x0044F39C
	// (remove) Token: 0x0600736E RID: 29550 RVA: 0x004511D4 File Offset: 0x0044F3D4
	public event Action<T> Event_0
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

	// Token: 0x0600736F RID: 29551 RVA: 0x0045120C File Offset: 0x0044F40C
	public Action Bind(Action<T> handler, T value)
	{
		OnEventClass<T>.Class1036 @class = new OnEventClass<T>.Class1036();
		@class.gclass1626_0 = this;
		@class.handler = handler;
		this.Event_0 += @class.handler;
		@class.handler(value);
		return new Action(@class.method_0);
	}

	// Token: 0x06007370 RID: 29552 RVA: 0x00451254 File Offset: 0x0044F454
	public Action Subscribe(Action<T> handler)
	{
		OnEventClass<T>.Class1037 @class = new OnEventClass<T>.Class1037();
		@class.gclass1626_0 = this;
		@class.handler = handler;
		this.Event_0 += @class.handler;
		return new Action(@class.method_0);
	}

	// Token: 0x06007371 RID: 29553 RVA: 0x001C5944 File Offset: 0x001C3B44
	public void Invoke(T arg)
	{
		Action<T> action_ = this.Action_0;
		if (action_ == null)
		{
			return;
		}
		action_(arg);
	}

	// Token: 0x040063C9 RID: 25545
	[CompilerGenerated]
	[NonSerialized]
	public Action<T> Action_0;

	// Token: 0x02002847 RID: 10311
	[CompilerGenerated]
	public class Class1036
	{
		// Token: 0x06011F8E RID: 73614 RVA: 0x0023B518 File Offset: 0x00239718
		public void method_0()
		{
			this.gclass1626_0.Event_0 -= this.handler;
		}

		// Token: 0x0400E7CB RID: 59339
		public OnEventClass<T> gclass1626_0;

		// Token: 0x0400E7CC RID: 59340
		public Action<T> handler;
	}

	// Token: 0x02002848 RID: 10312
	[CompilerGenerated]
	public class Class1037
	{
		// Token: 0x06011F90 RID: 73616 RVA: 0x0023B533 File Offset: 0x00239733
		public void method_0()
		{
			this.gclass1626_0.Event_0 -= this.handler;
		}

		// Token: 0x0400E7CD RID: 59341
		public OnEventClass<T> gclass1626_0;

		// Token: 0x0400E7CE RID: 59342
		public Action<T> handler;
	}
}
