using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.InputSystem;

// Token: 0x020012BB RID: 4795
public class GClass2353 : GInterface231
{
	// Token: 0x14000247 RID: 583
	// (add) Token: 0x06009A6A RID: 39530 RVA: 0x004CB8DC File Offset: 0x004C9ADC
	// (remove) Token: 0x06009A6B RID: 39531 RVA: 0x004CB914 File Offset: 0x004C9B14
	public event Action<bool> OnMumbleStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_0;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000248 RID: 584
	// (add) Token: 0x06009A6C RID: 39532 RVA: 0x004CB94C File Offset: 0x004C9B4C
	// (remove) Token: 0x06009A6D RID: 39533 RVA: 0x004CB984 File Offset: 0x004C9B84
	public event Action<int, bool> OnMakeBindAction
	{
		[CompilerGenerated]
		add
		{
			Action<int, bool> action = this.action_1;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, bool> action = this.action_1;
			Action<int, bool> action2;
			do
			{
				action2 = action;
				Action<int, bool> value2 = (Action<int, bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<int, bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000249 RID: 585
	// (add) Token: 0x06009A6E RID: 39534 RVA: 0x004CB9BC File Offset: 0x004C9BBC
	// (remove) Token: 0x06009A6F RID: 39535 RVA: 0x004CB9F4 File Offset: 0x004C9BF4
	public event Action<bool> OnMumbleDropdownStatusChanged
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_2;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400024A RID: 586
	// (add) Token: 0x06009A70 RID: 39536 RVA: 0x004CBA2C File Offset: 0x004C9C2C
	// (remove) Token: 0x06009A71 RID: 39537 RVA: 0x004CBA64 File Offset: 0x004C9C64
	public event Action OnQuickMumble
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x06009A72 RID: 39538 RVA: 0x001DE859 File Offset: 0x001DCA59
	public InputNode.ETranslateResult TranslateCommand(ECommand command)
	{
		return InputNode.ETranslateResult.Ignore;
	}

	// Token: 0x06009A73 RID: 39539 RVA: 0x001DE85C File Offset: 0x001DCA5C
	public void TranslateAxes(ref float[] axes)
	{
	}

	// Token: 0x04007D9D RID: 32157
	[CompilerGenerated]
	private Action<bool> action_0;

	// Token: 0x04007D9E RID: 32158
	[CompilerGenerated]
	private Action<int, bool> action_1;

	// Token: 0x04007D9F RID: 32159
	[CompilerGenerated]
	private Action<bool> action_2;

	// Token: 0x04007DA0 RID: 32160
	[CompilerGenerated]
	private Action action_3;
}
