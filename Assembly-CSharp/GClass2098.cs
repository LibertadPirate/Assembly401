using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT;

// Token: 0x02001132 RID: 4402
public class GClass2098 : GClass2097, IBipodToggleEvents
{
	// Token: 0x06008966 RID: 35174 RVA: 0x001D3BFA File Offset: 0x001D1DFA
	public GClass2098()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				1639949611,
				new Action<IAnimatorEventParameter>(this.method_0)
			}
		};
	}

	// Token: 0x140001DE RID: 478
	// (add) Token: 0x06008967 RID: 35175 RVA: 0x00496A88 File Offset: 0x00494C88
	// (remove) Token: 0x06008968 RID: 35176 RVA: 0x00496AC0 File Offset: 0x00494CC0
	public event Action<IAnimatorEventParameter> OnBipodToggleEvent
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

	// Token: 0x06008969 RID: 35177 RVA: 0x001D3C24 File Offset: 0x001D1E24
	public void method_0(IAnimatorEventParameter parameter)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(parameter);
	}

	// Token: 0x0400727D RID: 29309
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;
}
