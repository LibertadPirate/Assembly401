using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT;

// Token: 0x02001134 RID: 4404
public class GClass2099 : GClass2097, IVaultingSoundsEvents
{
	// Token: 0x0600896C RID: 35180 RVA: 0x00496AF8 File Offset: 0x00494CF8
	public GClass2099()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				642199328,
				new Action<IAnimatorEventParameter>(this.method_0)
			},
			{
				362167491,
				new Action<IAnimatorEventParameter>(this.method_1)
			},
			{
				284676750,
				new Action<IAnimatorEventParameter>(this.method_2)
			},
			{
				366522291,
				new Action<IAnimatorEventParameter>(this.method_3)
			}
		};
	}

	// Token: 0x140001E0 RID: 480
	// (add) Token: 0x0600896D RID: 35181 RVA: 0x00496B74 File Offset: 0x00494D74
	// (remove) Token: 0x0600896E RID: 35182 RVA: 0x00496BAC File Offset: 0x00494DAC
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

	// Token: 0x140001E1 RID: 481
	// (add) Token: 0x0600896F RID: 35183 RVA: 0x00496BE4 File Offset: 0x00494DE4
	// (remove) Token: 0x06008970 RID: 35184 RVA: 0x00496C1C File Offset: 0x00494E1C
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

	// Token: 0x140001E2 RID: 482
	// (add) Token: 0x06008971 RID: 35185 RVA: 0x00496C54 File Offset: 0x00494E54
	// (remove) Token: 0x06008972 RID: 35186 RVA: 0x00496C8C File Offset: 0x00494E8C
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

	// Token: 0x140001E3 RID: 483
	// (add) Token: 0x06008973 RID: 35187 RVA: 0x00496CC4 File Offset: 0x00494EC4
	// (remove) Token: 0x06008974 RID: 35188 RVA: 0x00496CFC File Offset: 0x00494EFC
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

	// Token: 0x06008975 RID: 35189 RVA: 0x001D3C37 File Offset: 0x001D1E37
	public void method_0(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x06008976 RID: 35190 RVA: 0x001D3C4A File Offset: 0x001D1E4A
	public void method_1(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x06008977 RID: 35191 RVA: 0x001D3C5D File Offset: 0x001D1E5D
	public void method_2(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x06008978 RID: 35192 RVA: 0x001D3C70 File Offset: 0x001D1E70
	public void method_3(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x0400727E RID: 29310
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;

	// Token: 0x0400727F RID: 29311
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_1;

	// Token: 0x04007280 RID: 29312
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_2;

	// Token: 0x04007281 RID: 29313
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_3;
}
