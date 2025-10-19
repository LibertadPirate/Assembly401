using System;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x0200058F RID: 1423
public interface IBotCreator
{
	// Token: 0x170007E9 RID: 2025
	// (get) Token: 0x06002E56 RID: 11862
	int BotsLoading { get; }

	// Token: 0x170007EA RID: 2026
	// (get) Token: 0x06002E57 RID: 11863
	bool StartProfilesLoaded { get; }

	// Token: 0x170007EB RID: 2027
	// (get) Token: 0x06002E58 RID: 11864
	int BundlesLoading { get; }

	// Token: 0x06002E59 RID: 11865
	Task<Profile> GenerateProfile(BotCreationDataClass data, CancellationToken cancellationToken, bool withDelete);

	// Token: 0x06002E5A RID: 11866
	Task ActivateBot(BotCreationDataClass data, BotZone zone, bool shallBeGroup, Func<BotOwner, BotZone, BotsGroup> groupAction, Action<BotOwner> callback, CancellationToken cancellationToken);

	// Token: 0x06002E5B RID: 11867
	Task ActivateBot(Profile profile, GClass682 position, BotZone zone, bool shallBeGroup, Func<BotOwner, BotZone, BotsGroup> groupAction, Action<BotOwner> callback, CancellationToken cancellationToken);

	// Token: 0x06002E5C RID: 11868
	void FillBackupProfilesData(GClass406 resultCache);

	// Token: 0x06002E5D RID: 11869
	void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count);
}
