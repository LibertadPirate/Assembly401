using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using AnimationEventSystem;
using EFT;

// Token: 0x02001139 RID: 4409
public class GClass2101 : GClass2097, IVaultingSoundsEvents
{
	// Token: 0x06008994 RID: 35220 RVA: 0x00496FE0 File Offset: 0x004951E0
	public GClass2101()
	{
		this.Dictionary_0 = new Dictionary<int, Action<IAnimatorEventParameter>>
		{
			{
				-1499280491,
				new Action<IAnimatorEventParameter>(this.method_0)
			},
			{
				202360014,
				new Action<IAnimatorEventParameter>(this.method_1)
			},
			{
				105020291,
				new Action<IAnimatorEventParameter>(this.method_2)
			},
			{
				-612157090,
				new Action<IAnimatorEventParameter>(this.method_3)
			}
		};
	}

	// Token: 0x140001EE RID: 494
	// (add) Token: 0x06008995 RID: 35221 RVA: 0x0049705C File Offset: 0x0049525C
	// (remove) Token: 0x06008996 RID: 35222 RVA: 0x00497094 File Offset: 0x00495294
	public event Action<IAnimatorEventParameter> OnStartEvent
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

	// Token: 0x140001EF RID: 495
	// (add) Token: 0x06008997 RID: 35223 RVA: 0x004970CC File Offset: 0x004952CC
	// (remove) Token: 0x06008998 RID: 35224 RVA: 0x00497104 File Offset: 0x00495304
	public event Action<IAnimatorEventParameter> OnEndEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_1;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_1;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001F0 RID: 496
	// (add) Token: 0x06008999 RID: 35225 RVA: 0x0049713C File Offset: 0x0049533C
	// (remove) Token: 0x0600899A RID: 35226 RVA: 0x00497174 File Offset: 0x00495374
	public event Action<IAnimatorEventParameter> OnGrabEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_2;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_2;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_2, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x140001F1 RID: 497
	// (add) Token: 0x0600899B RID: 35227 RVA: 0x004971AC File Offset: 0x004953AC
	// (remove) Token: 0x0600899C RID: 35228 RVA: 0x004971E4 File Offset: 0x004953E4
	public event Action<IAnimatorEventParameter> OnSlideEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IAnimatorEventParameter> action = this.action_3;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IAnimatorEventParameter> action = this.action_3;
			Action<IAnimatorEventParameter> action2;
			do
			{
				action2 = action;
				Action<IAnimatorEventParameter> value2 = (Action<IAnimatorEventParameter>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IAnimatorEventParameter>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600899D RID: 35229 RVA: 0x001D3D0C File Offset: 0x001D1F0C
	public void method_0(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_0;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x0600899E RID: 35230 RVA: 0x001D3D1F File Offset: 0x001D1F1F
	public void method_1(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_1;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x0600899F RID: 35231 RVA: 0x001D3D32 File Offset: 0x001D1F32
	public void method_2(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_2;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x060089A0 RID: 35232 RVA: 0x001D3D45 File Offset: 0x001D1F45
	public void method_3(IAnimatorEventParameter param)
	{
		Action<IAnimatorEventParameter> action = this.action_3;
		if (action == null)
		{
			return;
		}
		action(param);
	}

	// Token: 0x04007287 RID: 29319
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_0;

	// Token: 0x04007288 RID: 29320
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_1;

	// Token: 0x04007289 RID: 29321
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_2;

	// Token: 0x0400728A RID: 29322
	[CompilerGenerated]
	private Action<IAnimatorEventParameter> action_3;
}
