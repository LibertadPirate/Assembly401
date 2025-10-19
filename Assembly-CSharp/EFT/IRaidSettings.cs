using System;

namespace EFT
{
	// Token: 0x02001001 RID: 4097
	public interface IRaidSettings<TRaidSettings> where TRaidSettings : IRaidSettings<TRaidSettings>
	{
		// Token: 0x170012EA RID: 4842
		// (get) Token: 0x06007F24 RID: 32548
		ESideType Side { get; }

		// Token: 0x170012EB RID: 4843
		// (get) Token: 0x06007F25 RID: 32549
		LocationSettingsClass.Location SelectedLocation { get; }

		// Token: 0x170012EC RID: 4844
		// (get) Token: 0x06007F26 RID: 32550
		ERaidMode RaidMode { get; }

		// Token: 0x170012ED RID: 4845
		// (get) Token: 0x06007F27 RID: 32551
		// (set) Token: 0x06007F28 RID: 32552
		EPlayersSpawnPlace PlayersSpawnPlace { get; set; }

		// Token: 0x170012EE RID: 4846
		// (get) Token: 0x06007F29 RID: 32553
		bool CanShowGroupPreview { get; }

		// Token: 0x170012EF RID: 4847
		// (get) Token: 0x06007F2A RID: 32554
		int MaxGroupCount { get; }

		// Token: 0x170012F0 RID: 4848
		// (get) Token: 0x06007F2B RID: 32555
		bool Local { get; }

		// Token: 0x06007F2C RID: 32556
		EMatchingStatus GetMatchingStatus(int groupCount, EMatchingType matchingType);

		// Token: 0x06007F2D RID: 32557
		TRaidSettings Clone();

		// Token: 0x06007F2E RID: 32558
		void Apply(TRaidSettings raidSettings);

		// Token: 0x06007F2F RID: 32559
		void ApplyFromBackend(TRaidSettings raidSettings);

		// Token: 0x06007F30 RID: 32560
		object GetUpdateStatusParams();

		// Token: 0x06007F31 RID: 32561
		object GetCreateRaidGroupParams();
	}
}
