using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x0200168F RID: 5775
public abstract class GClass2738
{
	// Token: 0x17001D0A RID: 7434
	// (get) Token: 0x0600B6D3 RID: 46803 RVA: 0x001F0608 File Offset: 0x001EE808
	public virtual GStruct327 Instruction { get; }

	// Token: 0x140002F2 RID: 754
	// (add) Token: 0x0600B6D4 RID: 46804 RVA: 0x00523238 File Offset: 0x00521438
	// (remove) Token: 0x0600B6D5 RID: 46805 RVA: 0x00523270 File Offset: 0x00521470
	public event Action<GStruct326> OnChangeInteractionStatusEvent
	{
		[CompilerGenerated]
		add
		{
			Action<GStruct326> action = this.action_0;
			Action<GStruct326> action2;
			do
			{
				action2 = action;
				Action<GStruct326> value2 = (Action<GStruct326>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<GStruct326>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<GStruct326> action = this.action_0;
			Action<GStruct326> action2;
			do
			{
				action2 = action;
				Action<GStruct326> value2 = (Action<GStruct326>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<GStruct326>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600B6D6 RID: 46806 RVA: 0x001F0610 File Offset: 0x001EE810
	public virtual void OnStateEnter(GStruct326 callback)
	{
		Action<GStruct326> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(callback);
	}

	// Token: 0x0600B6D7 RID: 46807 RVA: 0x001F0623 File Offset: 0x001EE823
	public virtual void OnStateExit(GStruct326 callback)
	{
		Action<GStruct326> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(callback);
	}

	// Token: 0x0600B6D8 RID: 46808 RVA: 0x001F0636 File Offset: 0x001EE836
	public GClass2738()
	{
	}

	// Token: 0x040092B2 RID: 37554
	[CompilerGenerated]
	[NonSerialized]
	public GStruct327 Gstruct327_0;

	// Token: 0x040092B3 RID: 37555
	[CompilerGenerated]
	private Action<GStruct326> action_0;
}
