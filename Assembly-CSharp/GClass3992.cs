using System;
using System.Runtime.CompilerServices;
using System.Threading;

// Token: 0x02002117 RID: 8471
public class GClass3992
{
	// Token: 0x14000462 RID: 1122
	// (add) Token: 0x060108C6 RID: 67782 RVA: 0x00630B8C File Offset: 0x0062ED8C
	// (remove) Token: 0x060108C7 RID: 67783 RVA: 0x00630BC4 File Offset: 0x0062EDC4
	public event Action<int, int> OnChanged
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = this.action_0;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = this.action_0;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, int>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17002BCE RID: 11214
	// (get) Token: 0x060108C8 RID: 67784 RVA: 0x0022C489 File Offset: 0x0022A689
	// (set) Token: 0x060108C9 RID: 67785 RVA: 0x00630BFC File Offset: 0x0062EDFC
	public int value
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			int num = value - this.Int_0;
			if (num != 0)
			{
				this.Int_0 = value;
				if (this.action_0 != null)
				{
					this.action_0(this.Int_0, num);
				}
			}
		}
	}

	// Token: 0x0400CBB6 RID: 52150
	[CompilerGenerated]
	private Action<int, int> action_0;

	// Token: 0x0400CBB7 RID: 52151
	public string id;

	// Token: 0x0400CBB8 RID: 52152
	public string qid;

	// Token: 0x0400CBB9 RID: 52153
	[NonSerialized]
	public int Int_0;
}
