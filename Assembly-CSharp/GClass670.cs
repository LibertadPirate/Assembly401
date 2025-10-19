using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;

// Token: 0x0200056E RID: 1390
public abstract class GClass670
{
	// Token: 0x170007A2 RID: 1954
	// (get) Token: 0x06002CDC RID: 11484
	public abstract List<int> LayersToActivate { get; }

	// Token: 0x170007A3 RID: 1955
	// (get) Token: 0x06002CDD RID: 11485
	public abstract List<int> LayersToDeActivate { get; }

	// Token: 0x06002CDE RID: 11486 RVA: 0x001948B9 File Offset: 0x00192AB9
	public GClass670(BotsClass botsList)
	{
		this.BotsClass = botsList;
	}

	// Token: 0x06002CDF RID: 11487 RVA: 0x001948C8 File Offset: 0x00192AC8
	public virtual void Activate()
	{
	}

	// Token: 0x06002CE0 RID: 11488 RVA: 0x001948CA File Offset: 0x00192ACA
	public virtual void Dispose()
	{
	}

	// Token: 0x06002CE1 RID: 11489 RVA: 0x003289A4 File Offset: 0x00326BA4
	public virtual bool Start(string cause)
	{
		if (this.Bool_0)
		{
			return false;
		}
		this.Bool_0 = true;
		foreach (BotOwner bot in this.BotsClass.BotOwners)
		{
			this.method_0(bot);
		}
		return true;
	}

	// Token: 0x06002CE2 RID: 11490 RVA: 0x00328A0C File Offset: 0x00326C0C
	public void method_0(BotOwner bot)
	{
		GClass670.Class336 @class = new GClass670.Class336();
		@class.gclass670_0 = this;
		@class.bot = bot;
		if (!this.CanActivate(@class.bot))
		{
			return;
		}
		if (!@class.bot.Settings.FileSettings.Mind.ACTIVE_FORCE_ATTACK_EVENTS)
		{
			return;
		}
		if (@class.bot.BotState == EBotState.Active)
		{
			this.BotEventActive(@class.bot);
			return;
		}
		@class.bot.Brain.OnSetStrategy += @class.method_0;
	}

	// Token: 0x06002CE3 RID: 11491
	public abstract bool CanActivate(BotOwner bot);

	// Token: 0x06002CE4 RID: 11492 RVA: 0x001948CC File Offset: 0x00192ACC
	public virtual void BotEventActive(BotOwner bot)
	{
		bot.Brain.BaseBrain.ActivateLayers(this.LayersToActivate);
	}

	// Token: 0x040023FC RID: 9212
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040023FD RID: 9213
	[NonSerialized]
	public BotsClass BotsClass;

	// Token: 0x040023FE RID: 9214
	public const int FORCE_ATTACK_EVENT = 501;

	// Token: 0x040023FF RID: 9215
	public const int PURSUIT_LAYER = 502;

	// Token: 0x04002400 RID: 9216
	public const int KHOROVOD_CHRISTMAS_EVENT_LAYER = 503;

	// Token: 0x04002401 RID: 9217
	public const int FOLLOW_PLAYER_LAYER = 504;

	// Token: 0x04002402 RID: 9218
	public const int HALLOWEEN_HIDE_LAYER = 506;

	// Token: 0x04002403 RID: 9219
	public const int GO_TO_GENERATOR_EVENT_LAYER = 507;

	// Token: 0x02002354 RID: 9044
	[CompilerGenerated]
	public class Class336
	{
		// Token: 0x0601107A RID: 69754 RVA: 0x0023138E File Offset: 0x0022F58E
		public void method_0(BaseBrain state)
		{
			this.gclass670_0.BotEventActive(this.bot);
			this.bot.Brain.OnSetStrategy -= this.method_0;
		}

		// Token: 0x0400D3F5 RID: 54261
		public GClass670 gclass670_0;

		// Token: 0x0400D3F6 RID: 54262
		public BotOwner bot;
	}
}
