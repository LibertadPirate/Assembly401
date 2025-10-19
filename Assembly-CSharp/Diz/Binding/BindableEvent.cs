using System;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Diz.Binding
{
	// Token: 0x02000E9D RID: 3741
	public class BindableEvent : IBindableEvent
	{
		// Token: 0x14000155 RID: 341
		// (add) Token: 0x06007367 RID: 29543 RVA: 0x004510F0 File Offset: 0x0044F2F0
		// (remove) Token: 0x06007368 RID: 29544 RVA: 0x00451128 File Offset: 0x0044F328
		public event Action Event_0
		{
			[CompilerGenerated]
			add
			{
				Action action = this._onChange;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Combine(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._onChange, value2, action2);
				}
				while (action != action2);
			}
			[CompilerGenerated]
			remove
			{
				Action action = this._onChange;
				Action action2;
				do
				{
					action2 = action;
					Action value2 = (Action)Delegate.Remove(action2, value);
					action = Interlocked.CompareExchange<Action>(ref this._onChange, value2, action2);
				}
				while (action != action2);
			}
		}

		// Token: 0x06007369 RID: 29545 RVA: 0x00451160 File Offset: 0x0044F360
		public Action Subscribe(Action handler)
		{
			BindableEvent.Class1035 @class = new BindableEvent.Class1035();
			@class.bindableEvent_0 = this;
			@class.handler = handler;
			this.Event_0 += @class.handler;
			return new Action(@class.method_0);
		}

		// Token: 0x0600736A RID: 29546 RVA: 0x001C591B File Offset: 0x001C3B1B
		public Action Bind(Action handler)
		{
			Action result = this.Subscribe(handler);
			handler();
			return result;
		}

		// Token: 0x0600736B RID: 29547 RVA: 0x001C592A File Offset: 0x001C3B2A
		public void Invoke()
		{
			Action onChange = this._onChange;
			if (onChange == null)
			{
				return;
			}
			onChange();
		}

		// Token: 0x040063C8 RID: 25544
		[CompilerGenerated]
		private Action _onChange;

		// Token: 0x02002846 RID: 10310
		[CompilerGenerated]
		public class Class1035
		{
			// Token: 0x06011F8C RID: 73612 RVA: 0x0023B4FD File Offset: 0x002396FD
			public void method_0()
			{
				this.bindableEvent_0.Event_0 -= this.handler;
			}

			// Token: 0x0400E7C9 RID: 59337
			public BindableEvent bindableEvent_0;

			// Token: 0x0400E7CA RID: 59338
			public Action handler;
		}
	}
}
