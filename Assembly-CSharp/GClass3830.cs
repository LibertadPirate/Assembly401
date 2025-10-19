using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02001E2D RID: 7725
public class GClass3830 : GClass3829
{
	// Token: 0x140003DA RID: 986
	// (add) Token: 0x0600ECFF RID: 60671 RVA: 0x005C3270 File Offset: 0x005C1470
	// (remove) Token: 0x0600ED00 RID: 60672 RVA: 0x005C32A8 File Offset: 0x005C14A8
	public event Action<string, int> OnSave
	{
		[CompilerGenerated]
		add
		{
			Action<string, int> action = this.action_2;
			Action<string, int> action2;
			do
			{
				action2 = action;
				Action<string, int> value2 = (Action<string, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<string, int>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string, int> action = this.action_2;
			Action<string, int> action2;
			do
			{
				action2 = action;
				Action<string, int> value2 = (Action<string, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<string, int>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600ED01 RID: 60673 RVA: 0x00216AC5 File Offset: 0x00214CC5
	public void Save(string tag, int index)
	{
		Action<string, int> action = this.action_2;
		if (action != null)
		{
			action(tag, index);
		}
		this.Close();
	}

	// Token: 0x0400B3F2 RID: 46066
	[CompilerGenerated]
	private Action<string, int> action_2;
}
