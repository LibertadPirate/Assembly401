using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT;

// Token: 0x02001137 RID: 4407
public class Class1394 : GClass2097, ILeftHandInteractionEvents
{
	// Token: 0x0600897F RID: 35199 RVA: 0x00496DA4 File Offset: 0x00494FA4
	public Class1394()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				394005479,
				new Action<IAnimatorEventParameter>(this.method_0)
			},
			{
				1664323360,
				new Action<IAnimatorEventParameter>(this.method_1)
			},
			{
				73904771,
				new Action<IAnimatorEventParameter>(this.method_2)
			},
			{
				311617654,
				new Action<IAnimatorEventParameter>(this.method_3)
			}
		};
	}

	// Token: 0x140001E6 RID: 486
	// (add) Token: 0x06008980 RID: 35200 RVA: 0x00496E20 File Offset: 0x00495020
	// (remove) Token: 0x06008981 RID: 35201 RVA: 0x00496E58 File Offset: 0x00495058
	public event Action<IAnimatorEventParameter> OnTakeEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_0;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_0;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001E7 RID: 487
	// (add) Token: 0x06008982 RID: 35202 RVA: 0x00496E90 File Offset: 0x00495090
	// (remove) Token: 0x06008983 RID: 35203 RVA: 0x00496EC8 File Offset: 0x004950C8
	public event Action<IAnimatorEventParameter> OnRemoveEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_1;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_1;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001E8 RID: 488
	// (add) Token: 0x06008984 RID: 35204 RVA: 0x00496F00 File Offset: 0x00495100
	// (remove) Token: 0x06008985 RID: 35205 RVA: 0x00496F38 File Offset: 0x00495138
	public event Action<IAnimatorEventParameter> OnActionStartedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_2;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_2;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001E9 RID: 489
	// (add) Token: 0x06008986 RID: 35206 RVA: 0x00496F70 File Offset: 0x00495170
	// (remove) Token: 0x06008987 RID: 35207 RVA: 0x00496FA8 File Offset: 0x004951A8
	public event Action<IAnimatorEventParameter> OnActionEndedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_3;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_3;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06008988 RID: 35208 RVA: 0x001D3CC0 File Offset: 0x001D1EC0
	public void method_0(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x06008989 RID: 35209 RVA: 0x001D3CD3 File Offset: 0x001D1ED3
	public void method_1(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x0600898A RID: 35210 RVA: 0x001D3CE6 File Offset: 0x001D1EE6
	public void method_2(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x0600898B RID: 35211 RVA: 0x001D3CF9 File Offset: 0x001D1EF9
	public void method_3(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x04007283 RID: 29315
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;

	// Token: 0x04007284 RID: 29316
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_1;

	// Token: 0x04007285 RID: 29317
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_2;

	// Token: 0x04007286 RID: 29318
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_3;
}
