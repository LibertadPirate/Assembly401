using System;
using EFT;

// Token: 0x02000575 RID: 1397
public class BotsEventsController
{
	// Token: 0x170007B2 RID: 1970
	// (get) Token: 0x06002D31 RID: 11569 RVA: 0x00194C8B File Offset: 0x00192E8B
	public BotHalloweenWithZombies BotHalloweenWithZombies { get; }

	// Token: 0x170007B3 RID: 1971
	// (get) Token: 0x06002D32 RID: 11570 RVA: 0x00194C93 File Offset: 0x00192E93
	public BotsForceAttackEvent ForceAttackEvent { get; }

	// Token: 0x170007B4 RID: 1972
	// (get) Token: 0x06002D33 RID: 11571 RVA: 0x00194C9B File Offset: 0x00192E9B
	public BotsKhorovodEvent KhorovodEvent { get; }

	// Token: 0x170007B5 RID: 1973
	// (get) Token: 0x06002D34 RID: 11572 RVA: 0x00194CA3 File Offset: 0x00192EA3
	public FollowPlayerEvent FollowPlayerEvent { get; }

	// Token: 0x170007B6 RID: 1974
	// (get) Token: 0x06002D35 RID: 11573 RVA: 0x00194CAB File Offset: 0x00192EAB
	public BotHalloweenEvent BotHalloweenEvent { get; }

	// Token: 0x170007B7 RID: 1975
	// (get) Token: 0x06002D36 RID: 11574 RVA: 0x00194CB3 File Offset: 0x00192EB3
	public BotsMinotaurLabirint BotsMinotaurLabirint { get; }

	// Token: 0x170007B8 RID: 1976
	// (get) Token: 0x06002D37 RID: 11575 RVA: 0x00194CBB File Offset: 0x00192EBB
	public BotsPatrolGeneratorGameEvent BotPatrolGeneratorGameEvent { get; }

	// Token: 0x06002D38 RID: 11576 RVA: 0x00329EF4 File Offset: 0x003280F4
	public BotsEventsController(GameDateTime gameDateTime, BotsClass botsList, ZoneLeaveControllerClass botZonesLeaveController, BotSpawner spawner, AIPlaceInfoHolder placesInfo, LocationSettingsClass.Location.EventsDataClass events, AICoversData covers)
	{
		this.ForceAttackEvent = new BotsForceAttackEvent(gameDateTime, botsList, botZonesLeaveController);
		this.FollowPlayerEvent = new FollowPlayerEvent(botsList);
		this.KhorovodEvent = new BotsKhorovodEvent(this, botsList, (events != null) ? events.Khorovod : null);
		this.BotHalloweenEvent = new BotHalloweenEvent(this, spawner, placesInfo);
		this.BotsMinotaurLabirint = new BotsMinotaurLabirint();
		this.BotHalloweenWithZombies = new BotHalloweenWithZombies(this, botsList, spawner, (events != null) ? events.Halloween2024 : null);
		this.BotPatrolGeneratorGameEvent = new BotsPatrolGeneratorGameEvent(botsList, covers);
	}

	// Token: 0x06002D39 RID: 11577 RVA: 0x00329F84 File Offset: 0x00328184
	public void Activate()
	{
		if (LocalBotSettingsProviderClass.Core.ACTIVE_FORCE_ATTACK_EVENTS)
		{
			this.ForceAttackEvent.Activate();
		}
		if (LocalBotSettingsProviderClass.Core.ACTIVE_FOLLOW_PLAYER_EVENT)
		{
			this.FollowPlayerEvent.Activate();
		}
		if (LocalBotSettingsProviderClass.Core.ACTIVE_HALLOWEEN_ZOMBIES_EVENT)
		{
			this.BotHalloweenWithZombies.Activate();
		}
		if (LocalBotSettingsProviderClass.Core.ACTIVE_PATROL_GENERATOR_EVENT)
		{
			this.BotPatrolGeneratorGameEvent.Activate();
		}
	}

	// Token: 0x06002D3A RID: 11578 RVA: 0x00194CC3 File Offset: 0x00192EC3
	public void ManualUpdate()
	{
		if (LocalBotSettingsProviderClass.Core.ACTIVE_HALLOWEEN_ZOMBIES_EVENT)
		{
			this.BotHalloweenWithZombies.ManualUpdate();
		}
		if (LocalBotSettingsProviderClass.Core.ACTIVE_FORCE_KHOROVOD_EVENTS)
		{
			this.KhorovodEvent.ManualUpdate();
		}
	}

	// Token: 0x06002D3B RID: 11579 RVA: 0x00194CF3 File Offset: 0x00192EF3
	public void SpawnAction()
	{
		if (LocalBotSettingsProviderClass.Core.ACTIVE_HALLOWEEN_ZOMBIES_EVENT)
		{
			BotHalloweenWithZombies botHalloweenWithZombies = this.BotHalloweenWithZombies;
			if (botHalloweenWithZombies == null)
			{
				return;
			}
			botHalloweenWithZombies.SpawnAction();
		}
	}

	// Token: 0x06002D3C RID: 11580 RVA: 0x00329FF0 File Offset: 0x003281F0
	public void Dispose()
	{
		this.BotsMinotaurLabirint.Dispose();
		this.KhorovodEvent.Dispose();
		this.ForceAttackEvent.Dispose();
		this.FollowPlayerEvent.Dispose();
		this.BotHalloweenWithZombies.Dispose();
		this.BotPatrolGeneratorGameEvent.Dispose();
	}
}
