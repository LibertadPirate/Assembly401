using System;
using System.Collections.Generic;
using EFT;

// Token: 0x0200056D RID: 1389
public class BotSpawnLimiter
{
	// Token: 0x170007A1 RID: 1953
	// (get) Token: 0x06002CD6 RID: 11478 RVA: 0x0019486F File Offset: 0x00192A6F
	public int Int32_0
	{
		get
		{
			if (this.BotsController.IsPvE)
			{
				return this.BotsController.BotLocationModifier.NonWaveSpawnBotsLimitPerPlayerPvE;
			}
			return this.BotsController.BotLocationModifier.NonWaveSpawnBotsLimitPerPlayer;
		}
	}

	// Token: 0x06002CD7 RID: 11479 RVA: 0x0019489F File Offset: 0x00192A9F
	public BotSpawnLimiter(BotsController controller)
	{
		this.BotsController = controller;
	}

	// Token: 0x06002CD8 RID: 11480 RVA: 0x003287A4 File Offset: 0x003269A4
	public bool IsInPlayerSpawnLimit(Player player, BotCreationDataClass creationData)
	{
		foreach (Profile profile in creationData.Profiles)
		{
			if ((profile.Info.Settings.Role.IsBossOrFollower() || profile.Info.Settings.Role == WildSpawnType.marksman) && profile.Info.Settings.Role != WildSpawnType.assaultGroup)
			{
				return true;
			}
		}
		int num;
		return !this.PlayerIndividualSpawnLimits.TryGetValue(player.ProfileId, out num) || num < this.Int32_0;
	}

	// Token: 0x06002CD9 RID: 11481 RVA: 0x00328858 File Offset: 0x00326A58
	public float method_0()
	{
		TarkovApplication tarkovApplication;
		if (TarkovApplication.Exist(out tarkovApplication))
		{
			return (float)tarkovApplication.CurrentRaidSettings.SelectedLocation.BotStart;
		}
		return 0f;
	}

	// Token: 0x06002CDA RID: 11482 RVA: 0x00328888 File Offset: 0x00326A88
	public bool method_1()
	{
		TarkovApplication tarkovApplication;
		return TarkovApplication.Exist(out tarkovApplication) && tarkovApplication.CurrentRaidSettings.SelectedLocation.OfflineNewSpawn;
	}

	// Token: 0x06002CDB RID: 11483 RVA: 0x003288B0 File Offset: 0x00326AB0
	public void IncreaseUsedPlayerSpawns(Player player, BotCreationDataClass creationData)
	{
		if (creationData == null)
		{
			return;
		}
		if (!this.method_1())
		{
			return;
		}
		if (GClass1891.PastTime <= this.method_0())
		{
			return;
		}
		foreach (Profile profile in creationData.Profiles)
		{
			if ((profile.Info.Settings.Role.IsBossOrFollower() || profile.Info.Settings.Role == WildSpawnType.marksman) && profile.Info.Settings.Role != WildSpawnType.assaultGroup)
			{
				return;
			}
		}
		int num;
		if (this.PlayerIndividualSpawnLimits.TryGetValue(player.ProfileId, out num))
		{
			Dictionary<string, int> playerIndividualSpawnLimits = this.PlayerIndividualSpawnLimits;
			string profileId = player.ProfileId;
			int num2 = playerIndividualSpawnLimits[profileId];
			playerIndividualSpawnLimits[profileId] = num2 + 1;
			return;
		}
		this.PlayerIndividualSpawnLimits.Add(player.ProfileId, 1);
	}

	// Token: 0x040023FA RID: 9210
	[NonSerialized]
	public BotsController BotsController;

	// Token: 0x040023FB RID: 9211
	[NonSerialized]
	public Dictionary<string, int> PlayerIndividualSpawnLimits = new Dictionary<string, int>();
}
