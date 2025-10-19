using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT.ZombieEventsConsumers;

// Token: 0x02001675 RID: 5749
public class GClass2103 : GClass2097, IZombieFireBulletEvents
{
	// Token: 0x0600B65B RID: 46683 RVA: 0x001F01B1 File Offset: 0x001EE3B1
	public GClass2103()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				-58181185,
				new Action<IAnimatorEventParameter>(this.method_0)
			}
		};
	}

	// Token: 0x140002E8 RID: 744
	// (add) Token: 0x0600B65C RID: 46684 RVA: 0x005224EC File Offset: 0x005206EC
	// (remove) Token: 0x0600B65D RID: 46685 RVA: 0x00522524 File Offset: 0x00520724
	public event Action<IAnimatorEventParameter> OnZombieFireBulletEvent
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

	// Token: 0x0600B65E RID: 46686 RVA: 0x001F01DB File Offset: 0x001EE3DB
	public void method_0(IAnimatorEventParameter parameter)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(parameter);
	}

	// Token: 0x0400928D RID: 37517
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;
}
