using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.GlobalEvents;

// Token: 0x02001B76 RID: 7030
public abstract class GClass3542 : GInterface450
{
	// Token: 0x1400038E RID: 910
	// (add) Token: 0x0600D5D0 RID: 54736 RVA: 0x0057691C File Offset: 0x00574B1C
	// (remove) Token: 0x0600D5D1 RID: 54737 RVA: 0x00576950 File Offset: 0x00574B50
	public static event Action<Type, GClass3542> InvokeAction
	{
		[CompilerGenerated]
		add
		{
			Action<Type, GClass3542> action = GClass3542.action_0;
			Action<Type, GClass3542> action2;
			do
			{
				action2 = action;
				Action<Type, GClass3542> value2 = (Action<Type, GClass3542>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Type, GClass3542>>(ref GClass3542.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Type, GClass3542> action = GClass3542.action_0;
			Action<Type, GClass3542> action2;
			do
			{
				action2 = action;
				Action<Type, GClass3542> value2 = (Action<Type, GClass3542>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Type, GClass3542>>(ref GClass3542.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600D5D2 RID: 54738 RVA: 0x00205809 File Offset: 0x00203A09
	public virtual void Invoke()
	{
		GClass3670.GetData<CommonEventData>().Dispatch(base.GetType(), this);
		Action<Type, GClass3542> action = GClass3542.action_0;
		if (action == null)
		{
			return;
		}
		action(base.GetType(), this);
	}

	// Token: 0x0600D5D3 RID: 54739
	public abstract void Reset();

	// Token: 0x0600D5D4 RID: 54740 RVA: 0x00205832 File Offset: 0x00203A32
	public virtual void ParseParams(Dictionary<string, object> data)
	{
	}

	// Token: 0x0600D5D5 RID: 54741 RVA: 0x00205834 File Offset: 0x00203A34
	public GClass3542()
	{
	}

	// Token: 0x0400A507 RID: 42247
	public int ID;

	// Token: 0x0400A508 RID: 42248
	[CompilerGenerated]
	private static Action<Type, GClass3542> action_0;
}
