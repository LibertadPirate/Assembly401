using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.Interactive;

// Token: 0x0200059B RID: 1435
public class LookAtProxy : InteractableObject
{
	// Token: 0x14000074 RID: 116
	// (add) Token: 0x06002EC1 RID: 11969 RVA: 0x0032E544 File Offset: 0x0032C744
	// (remove) Token: 0x06002EC2 RID: 11970 RVA: 0x0032E57C File Offset: 0x0032C77C
	public event Action OnLookAt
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

	// Token: 0x06002EC3 RID: 11971 RVA: 0x00195BBE File Offset: 0x00193DBE
	public void Execute()
	{
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x040024F3 RID: 9459
	[CompilerGenerated]
	private Action action_0;
}
