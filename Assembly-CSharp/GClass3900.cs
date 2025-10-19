using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.UI.Screens;

// Token: 0x02001FB8 RID: 8120
public abstract class GClass3900<T, U> : CurrentScreenSingletonClass.GClass3861<T, U> where T : GClass3900<T, U> where U : BaseScreen<T, U, EEftScreenType>
{
	// Token: 0x14000417 RID: 1047
	// (add) Token: 0x0600FA7C RID: 64124 RVA: 0x005F92EC File Offset: 0x005F74EC
	// (remove) Token: 0x0600FA7D RID: 64125 RVA: 0x005F9324 File Offset: 0x005F7524
	public event Action OnShowNextScreen
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_2;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600FA7E RID: 64126 RVA: 0x002212DD File Offset: 0x0021F4DD
	public void ShowNextScreen()
	{
		Action action_ = this.Action_2;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600FA7F RID: 64127 RVA: 0x002212EF File Offset: 0x0021F4EF
	public GClass3900()
	{
	}

	// Token: 0x0400C091 RID: 49297
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_2;
}
