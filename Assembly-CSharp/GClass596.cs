using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.Interactive;

// Token: 0x02000489 RID: 1161
public class GClass596 : BotRequest
{
	// Token: 0x14000061 RID: 97
	// (add) Token: 0x060026B6 RID: 9910 RVA: 0x0030E370 File Offset: 0x0030C570
	// (remove) Token: 0x060026B7 RID: 9911 RVA: 0x0030E3A8 File Offset: 0x0030C5A8
	public event Action<bool> OnComplete
	{
		[CompilerGenerated]
		add
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<bool> action = this.action_1;
			Action<bool> action2;
			do
			{
				action2 = action;
				Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<bool>>(ref this.action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17000698 RID: 1688
	// (get) Token: 0x060026B8 RID: 9912 RVA: 0x0019070B File Offset: 0x0018E90B
	public Door Door { get; }

	// Token: 0x17000699 RID: 1689
	// (get) Token: 0x060026B9 RID: 9913 RVA: 0x00190713 File Offset: 0x0018E913
	public override EBotRequestMode RequestMode
	{
		get
		{
			return EBotRequestMode.Peace;
		}
	}

	// Token: 0x060026BA RID: 9914 RVA: 0x00190716 File Offset: 0x0018E916
	public GClass596(Door door, Player requester, Action completeCallback = null) : base(requester, BotRequestType.doorOpen)
	{
		this.Action_0 = completeCallback;
		this.Door = door;
	}

	// Token: 0x060026BB RID: 9915 RVA: 0x0019072E File Offset: 0x0018E92E
	public override void PlayerDestroy(Player player)
	{
	}

	// Token: 0x060026BC RID: 9916 RVA: 0x00190730 File Offset: 0x0018E930
	public override void Take(BotOwner executor)
	{
		base.Take(executor);
		base.SetEndTimeOnTake(LocalBotSettingsProviderClass.Core.HOLD_REQUEST_TIME_SEC);
	}

	// Token: 0x060026BD RID: 9917 RVA: 0x00190749 File Offset: 0x0018E949
	public override bool CanProceed()
	{
		if (this.Door.DoorState == EDoorState.Open)
		{
			this.Complete();
		}
		return true;
	}

	// Token: 0x060026BE RID: 9918 RVA: 0x00190760 File Offset: 0x0018E960
	public override void Complete()
	{
		if (this.action_1 != null)
		{
			this.action_1(true);
		}
		base.Complete();
	}

	// Token: 0x060026BF RID: 9919 RVA: 0x0019077C File Offset: 0x0018E97C
	public override bool CanRequest(BotOwner requester)
	{
		return true;
	}

	// Token: 0x060026C0 RID: 9920 RVA: 0x0019077F File Offset: 0x0018E97F
	public override void Dispose()
	{
		if (this.action_1 != null)
		{
			this.action_1(false);
		}
		if (this.Action_0 != null)
		{
			this.Action_0();
		}
		base.Dispose();
	}

	// Token: 0x04001AEA RID: 6890
	[NonSerialized]
	public Action Action_0;

	// Token: 0x04001AEB RID: 6891
	[CompilerGenerated]
	private Action<bool> action_1;

	// Token: 0x04001AEC RID: 6892
	[CompilerGenerated]
	[NonSerialized]
	public Door Door_0;
}
