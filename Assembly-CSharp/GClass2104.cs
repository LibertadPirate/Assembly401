using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT.ZombieEventsConsumers;

// Token: 0x02001677 RID: 5751
public class GClass2104 : GClass2097, IZombieFireEndEvents
{
	// Token: 0x0600B661 RID: 46689 RVA: 0x001F01EE File Offset: 0x001EE3EE
	public GClass2104()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				-1677976749,
				new Action<IAnimatorEventParameter>(this.method_0)
			}
		};
	}

	// Token: 0x140002EA RID: 746
	// (add) Token: 0x0600B662 RID: 46690 RVA: 0x0052255C File Offset: 0x0052075C
	// (remove) Token: 0x0600B663 RID: 46691 RVA: 0x00522594 File Offset: 0x00520794
	public event Action<IAnimatorEventParameter> OnZombieFireEndEvent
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

	// Token: 0x0600B664 RID: 46692 RVA: 0x001F0218 File Offset: 0x001EE418
	public void method_0(IAnimatorEventParameter parameter)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(parameter);
	}

	// Token: 0x0400928E RID: 37518
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;
}
