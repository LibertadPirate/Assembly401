using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02001E0E RID: 7694
public class GClass3752
{
	// Token: 0x140003D3 RID: 979
	// (add) Token: 0x0600EC0B RID: 60427 RVA: 0x005C07F8 File Offset: 0x005BE9F8
	// (remove) Token: 0x0600EC0C RID: 60428 RVA: 0x005C082C File Offset: 0x005BEA2C
	public static event Action Event_0
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass3752.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3752.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass3752.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3752.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140003D4 RID: 980
	// (add) Token: 0x0600EC0D RID: 60429 RVA: 0x005C0860 File Offset: 0x005BEA60
	// (remove) Token: 0x0600EC0E RID: 60430 RVA: 0x005C0894 File Offset: 0x005BEA94
	public static event Action Event_1
	{
		[CompilerGenerated]
		add
		{
			Action action = GClass3752.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3752.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = GClass3752.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref GClass3752.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600EC0F RID: 60431 RVA: 0x00215F28 File Offset: 0x00214128
	public static void RequestGlobalClose()
	{
		Action action = GClass3752.action_1;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600EC10 RID: 60432 RVA: 0x00215F39 File Offset: 0x00214139
	public static void RequestGlobalRedraw()
	{
		Action action = GClass3752.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0400B3AC RID: 45996
	[CompilerGenerated]
	private static Action action_0;

	// Token: 0x0400B3AD RID: 45997
	[CompilerGenerated]
	private static Action action_1;
}
