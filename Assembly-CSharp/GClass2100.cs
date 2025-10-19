using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT;

// Token: 0x02001135 RID: 4405
public class GClass2100 : GClass2097, IDropBackPackEvents
{
	// Token: 0x06008979 RID: 35193 RVA: 0x001D3C83 File Offset: 0x001D1E83
	public GClass2100()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				224242560,
				new Action<IAnimatorEventParameter>(this.method_0)
			}
		};
	}

	// Token: 0x140001E4 RID: 484
	// (add) Token: 0x0600897A RID: 35194 RVA: 0x00496D34 File Offset: 0x00494F34
	// (remove) Token: 0x0600897B RID: 35195 RVA: 0x00496D6C File Offset: 0x00494F6C
	public event Action<IAnimatorEventParameter> OnBackpackDropEvent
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

	// Token: 0x0600897C RID: 35196 RVA: 0x001D3CAD File Offset: 0x001D1EAD
	public void method_0(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x04007282 RID: 29314
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;
}
