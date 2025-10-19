using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT;

// Token: 0x0200113A RID: 4410
public class GClass2102 : GClass2097, IVaultingSoundsEvents
{
	// Token: 0x060089A1 RID: 35233 RVA: 0x0049721C File Offset: 0x0049541C
	public GClass2102()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				459788123,
				new Action<IAnimatorEventParameter>(this.method_0)
			},
			{
				-1712937610,
				new Action<IAnimatorEventParameter>(this.method_1)
			},
			{
				66293869,
				new Action<IAnimatorEventParameter>(this.method_2)
			},
			{
				-1852255694,
				new Action<IAnimatorEventParameter>(this.method_3)
			}
		};
	}

	// Token: 0x140001F2 RID: 498
	// (add) Token: 0x060089A2 RID: 35234 RVA: 0x00497298 File Offset: 0x00495498
	// (remove) Token: 0x060089A3 RID: 35235 RVA: 0x004972D0 File Offset: 0x004954D0
	public event Action<IAnimatorEventParameter> OnStartEvent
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

	// Token: 0x140001F3 RID: 499
	// (add) Token: 0x060089A4 RID: 35236 RVA: 0x00497308 File Offset: 0x00495508
	// (remove) Token: 0x060089A5 RID: 35237 RVA: 0x00497340 File Offset: 0x00495540
	public event Action<IAnimatorEventParameter> OnEndEvent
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

	// Token: 0x140001F4 RID: 500
	// (add) Token: 0x060089A6 RID: 35238 RVA: 0x00497378 File Offset: 0x00495578
	// (remove) Token: 0x060089A7 RID: 35239 RVA: 0x004973B0 File Offset: 0x004955B0
	public event Action<IAnimatorEventParameter> OnGrabEvent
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

	// Token: 0x140001F5 RID: 501
	// (add) Token: 0x060089A8 RID: 35240 RVA: 0x004973E8 File Offset: 0x004955E8
	// (remove) Token: 0x060089A9 RID: 35241 RVA: 0x00497420 File Offset: 0x00495620
	public event Action<IAnimatorEventParameter> OnSlideEvent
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

	// Token: 0x060089AA RID: 35242 RVA: 0x001D3D58 File Offset: 0x001D1F58
	public void method_0(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x060089AB RID: 35243 RVA: 0x001D3D6B File Offset: 0x001D1F6B
	public void method_1(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x060089AC RID: 35244 RVA: 0x001D3D7E File Offset: 0x001D1F7E
	public void method_2(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x060089AD RID: 35245 RVA: 0x001D3D91 File Offset: 0x001D1F91
	public void method_3(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x0400728B RID: 29323
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;

	// Token: 0x0400728C RID: 29324
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_1;

	// Token: 0x0400728D RID: 29325
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_2;

	// Token: 0x0400728E RID: 29326
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_3;
}
