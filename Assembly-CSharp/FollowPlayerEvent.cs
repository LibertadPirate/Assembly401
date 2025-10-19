using System;
using System.Collections.Generic;
using EFT;

// Token: 0x0200057A RID: 1402
public class FollowPlayerEvent : GClass670
{
	// Token: 0x170007C2 RID: 1986
	// (get) Token: 0x06002D71 RID: 11633 RVA: 0x00195071 File Offset: 0x00193271
	public override List<int> LayersToActivate
	{
		get
		{
			return new List<int>
			{
				504
			};
		}
	}

	// Token: 0x170007C3 RID: 1987
	// (get) Token: 0x06002D72 RID: 11634 RVA: 0x00195083 File Offset: 0x00193283
	public override List<int> LayersToDeActivate
	{
		get
		{
			return new List<int>();
		}
	}

	// Token: 0x06002D73 RID: 11635 RVA: 0x0019508A File Offset: 0x0019328A
	public FollowPlayerEvent(BotsClass botsList) : base(botsList)
	{
	}

	// Token: 0x06002D74 RID: 11636 RVA: 0x00195093 File Offset: 0x00193293
	public override void Activate()
	{
		this.BotsClass.OnBotAdd += this.method_1;
		base.Activate();
		if (LocalBotSettingsProviderClass.Core.START_ACTIVE_FOLLOW_PLAYER_EVENT)
		{
			this.Start("OnStart");
		}
	}

	// Token: 0x06002D75 RID: 11637 RVA: 0x001950CA File Offset: 0x001932CA
	public void method_1(BotOwner bot)
	{
		if (this.Bool_0)
		{
			base.method_0(bot);
		}
	}

	// Token: 0x06002D76 RID: 11638 RVA: 0x001950DB File Offset: 0x001932DB
	public override void Dispose()
	{
		this.BotsClass.OnBotAdd -= this.method_1;
		base.Dispose();
	}

	// Token: 0x06002D77 RID: 11639 RVA: 0x001950FA File Offset: 0x001932FA
	public override bool CanActivate(BotOwner bot)
	{
		return bot.Settings.FileSettings.Mind.ACTIVE_FOLLOW_PLAYER_EVENTS;
	}

	// Token: 0x06002D78 RID: 11640 RVA: 0x00195111 File Offset: 0x00193311
	public void DebugActivate()
	{
		this.Start("debug");
	}
}
