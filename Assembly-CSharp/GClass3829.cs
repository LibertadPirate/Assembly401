using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02001F70 RID: 8048
public class GClass3829 : IDisposable
{
	// Token: 0x14000410 RID: 1040
	// (add) Token: 0x0600F837 RID: 63543 RVA: 0x005EFC94 File Offset: 0x005EDE94
	// (remove) Token: 0x0600F838 RID: 63544 RVA: 0x005EFCCC File Offset: 0x005EDECC
	public event Action OnSelected
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000411 RID: 1041
	// (add) Token: 0x0600F839 RID: 63545 RVA: 0x005EFD04 File Offset: 0x005EDF04
	// (remove) Token: 0x0600F83A RID: 63546 RVA: 0x005EFD3C File Offset: 0x005EDF3C
	public event Action OnClose
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_1;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600F83B RID: 63547 RVA: 0x0021F798 File Offset: 0x0021D998
	public void SetSelected()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600F83C RID: 63548 RVA: 0x0021F7AA File Offset: 0x0021D9AA
	public virtual void Close()
	{
		Action action = this.action_1;
		if (action != null)
		{
			action();
		}
		this.action_1 = null;
	}

	// Token: 0x0600F83D RID: 63549 RVA: 0x0021F7C4 File Offset: 0x0021D9C4
	public void Dispose()
	{
		this.Close();
	}

	// Token: 0x0400BE3D RID: 48701
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x0400BE3E RID: 48702
	[CompilerGenerated]
	private Action action_1;
}
