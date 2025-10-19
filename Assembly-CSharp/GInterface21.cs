using System;
using System.Threading;
using System.Threading.Tasks;
using EFT;

// Token: 0x02000584 RID: 1412
public interface GInterface21
{
	// Token: 0x06002DE5 RID: 11749
	Task<Profile> CreateProfile(BotCreationDataClass data, CancellationToken cancellationToken, bool withDelete);

	// Token: 0x170007D3 RID: 2003
	// (get) Token: 0x06002DE6 RID: 11750
	bool StartProfilesLoaded { get; }

	// Token: 0x170007D4 RID: 2004
	// (get) Token: 0x06002DE7 RID: 11751
	int BundlesLoading { get; }

	// Token: 0x06002DE8 RID: 11752
	void FillBackupProfilesData(GClass406 resultCache);

	// Token: 0x06002DE9 RID: 11753
	void AddToTargetBackup(BotDifficulty difficulty, WildSpawnType role, int count);
}
