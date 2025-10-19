using System;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT;
using EFT.UI.Screens;

// Token: 0x02001FB7 RID: 8119
public abstract class GClass3912<T, U> : GClass3900<T, U> where T : GClass3912<T, U> where U : EftScreen<T, U>
{
	// Token: 0x170029CD RID: 10701
	// (get) Token: 0x0600FA74 RID: 64116 RVA: 0x00221279 File Offset: 0x0021F479
	public override EStateSwitcher TaskBarButtonsAvailability
	{
		get
		{
			return EStateSwitcher.Enabled;
		}
	}

	// Token: 0x14000416 RID: 1046
	// (add) Token: 0x0600FA75 RID: 64117 RVA: 0x005F923C File Offset: 0x005F743C
	// (remove) Token: 0x0600FA76 RID: 64118 RVA: 0x005F9274 File Offset: 0x005F7474
	public event Action OnShowReadyScreen
	{
		[CompilerGenerated]
		add
		{
			Action action = this.Action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.Action_3;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.Action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600FA77 RID: 64119 RVA: 0x0022127C File Offset: 0x0021F47C
	public GClass3912(MatchmakerPlayerControllerClass matchmakerPlayersController, ESessionMode sessionMode)
	{
		this.MatchmakerPlayersController = matchmakerPlayersController;
		this.SessionMode = sessionMode;
	}

	// Token: 0x0600FA78 RID: 64120 RVA: 0x00221292 File Offset: 0x0021F492
	public override void CloseAction(bool moveForward)
	{
		base.CloseAction(moveForward);
		if (moveForward)
		{
			return;
		}
		if (this.MatchmakerPlayersController.CurrentProfileMatchingStatus == EMatchingType.GroupPlayer)
		{
			this.method_12();
		}
	}

	// Token: 0x0600FA79 RID: 64121 RVA: 0x002212B3 File Offset: 0x0021F4B3
	public void method_11()
	{
		Action action_ = this.Action_3;
		if (action_ == null)
		{
			return;
		}
		action_();
	}

	// Token: 0x0600FA7A RID: 64122 RVA: 0x005F92AC File Offset: 0x005F74AC
	public void method_12()
	{
		GInterface495<EEftScreenType> ginterface = base.GInterface495_1;
		while (!ginterface.Root)
		{
			if (GClass3912<T, U>.EeftScreenType_0.IndexOf(ginterface.ScreenType) >= 0)
			{
				ginterface.Disabled = true;
			}
			ginterface = ginterface.PreviousScreen;
		}
	}

	// Token: 0x0400C08D RID: 49293
	[NonSerialized]
	public static EEftScreenType[] EeftScreenType_0 = new EEftScreenType[]
	{
		EEftScreenType.SelectRaidSide,
		EEftScreenType.SelectLocation,
		EEftScreenType.OfflineRaid,
		EEftScreenType.MapPoints
	};

	// Token: 0x0400C08E RID: 49294
	public readonly MatchmakerPlayerControllerClass MatchmakerPlayersController;

	// Token: 0x0400C08F RID: 49295
	public readonly ESessionMode SessionMode;

	// Token: 0x0400C090 RID: 49296
	[CompilerGenerated]
	[NonSerialized]
	public Action Action_3;
}
