using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using Diz.Binding;
using EFT;
using EFT.HandBook;
using JetBrains.Annotations;
using JsonType;

// Token: 0x02001262 RID: 4706
public interface IBackEndSession : GInterface19, ITraderInteractions, IChatInteractions, IPlayerAndPetProfile, GInterface221
{
	// Token: 0x14000234 RID: 564
	// (add) Token: 0x0600952D RID: 38189
	// (remove) Token: 0x0600952E RID: 38190
	event Action<EBackendErrorCode, string> OnSessionError;

	// Token: 0x0600952F RID: 38191
	Task<IResult> CreateProfile(EPlayerSide profileSide, string profileNickname, string headId, string voiceId);

	// Token: 0x06009530 RID: 38192
	void RegisterProfileUpdater(string profileId, GInterface219 profileUpdater);

	// Token: 0x06009531 RID: 38193
	void ClearProfileUpdaters();

	// Token: 0x17001671 RID: 5745
	// (get) Token: 0x06009532 RID: 38194
	ESessionMode SessionMode { get; }

	// Token: 0x06009533 RID: 38195
	void SendOperationRightNow(object operation, Callback callback);

	// Token: 0x06009534 RID: 38196
	void TrySendCommands();

	// Token: 0x06009535 RID: 38197
	Task<IResult> FlushOperationQueue();

	// Token: 0x06009536 RID: 38198
	void SendOperationQueued(object operation, Action<Callback> execute, [CanBeNull] Callback callback);

	// Token: 0x06009537 RID: 38199
	void ReadEncyclopedia(string[] ids, Callback callback);

	// Token: 0x17001672 RID: 5746
	// (get) Token: 0x06009538 RID: 38200
	// (set) Token: 0x06009539 RID: 38201
	bool IsFlushing { get; set; }

	// Token: 0x17001673 RID: 5747
	// (get) Token: 0x0600953A RID: 38202
	// (set) Token: 0x0600953B RID: 38203
	EOperationQueueStatus QueueStatus { get; set; }

	// Token: 0x17001674 RID: 5748
	// (get) Token: 0x0600953C RID: 38204
	BindableEvent QueueStatusChanged { get; }

	// Token: 0x17001675 RID: 5749
	// (get) Token: 0x0600953D RID: 38205
	// (set) Token: 0x0600953E RID: 38206
	Action<string> ExamineRequestFailed { get; set; }

	// Token: 0x0600953F RID: 38207
	void ChangeProfileStatus(ProfileStatusClass status);

	// Token: 0x06009540 RID: 38208
	Task<bool> WaitForProfileStatus(EProfileStatus status, EProfileStatus interruptStatus, bool isPet);

	// Token: 0x06009541 RID: 38209
	void RefreshProfileStatuses(bool isPet, Callback<ProfileStatusClass[]> callback = null);

	// Token: 0x17001676 RID: 5750
	// (get) Token: 0x06009542 RID: 38210
	Profile[] AllProfiles { get; }

	// Token: 0x17001677 RID: 5751
	// (get) Token: 0x06009543 RID: 38211
	[CanBeNull]
	ProfileStatusClass[] AllProfileStatus { get; }

	// Token: 0x17001678 RID: 5752
	// (get) Token: 0x06009544 RID: 38212
	[CanBeNull]
	ProfileStatusClass ActiveProfileStatus { get; }

	// Token: 0x06009545 RID: 38213
	Task<IResult> Logout();

	// Token: 0x17001679 RID: 5753
	// (get) Token: 0x06009546 RID: 38214
	SessionCountersClass OverallAccountStats { get; }

	// Token: 0x06009547 RID: 38215
	Task<GClass1851> GetAvailableCustomizationsStorage();

	// Token: 0x06009548 RID: 38216
	Task<IResult> ApplyCustomization(IEnumerable<GClass1852> customizations);

	// Token: 0x06009549 RID: 38217
	void ChangeNickname(string profileId, string nickname, Callback<GClass786> callback);

	// Token: 0x0600954A RID: 38218
	void ValidateNickname(string nickname, Callback<object> callback);

	// Token: 0x0600954B RID: 38219
	void GetReservedNickname(Callback<string> callback);

	// Token: 0x0600954C RID: 38220
	void SendClientProfileSettings(bool? groupInvitesRestrict, EMemberCategory? selectedIcon, Callback callback);

	// Token: 0x0600954D RID: 38221
	Task<GClass1398> StartGameGroupLeader(string groupId, bool isPet);

	// Token: 0x0600954E RID: 38222
	Task<GClass1398> StartGameGroupPlayer(string groupId, bool isPet);

	// Token: 0x0600954F RID: 38223
	Task<IResult> CancelGameSearching(bool isPet);

	// Token: 0x06009550 RID: 38224
	Task<bool> IsMatchingAvailable();

	// Token: 0x06009551 RID: 38225
	Task<GClass1398> StartMatching(string locationId, bool isPet, EDateTime dateTime, string keyId);

	// Token: 0x06009552 RID: 38226
	void AbortMatching(bool isPet, Callback callback);

	// Token: 0x06009553 RID: 38227
	void QuestFail(string qid, Callback callback);

	// Token: 0x1700167A RID: 5754
	// (get) Token: 0x06009554 RID: 38228
	long TotalInGameTime { get; }

	// Token: 0x1700167B RID: 5755
	// (get) Token: 0x06009555 RID: 38229
	Dictionary<EGame, bool> PurchasedGames { get; }

	// Token: 0x1700167C RID: 5756
	// (get) Token: 0x06009556 RID: 38230
	bool IsGameSynced { get; }

	// Token: 0x06009557 RID: 38231
	string GetSessionId(bool isPet);

	// Token: 0x06009558 RID: 38232
	Profile GetProfileBySide(ESideType side);

	// Token: 0x1700167D RID: 5757
	// (get) Token: 0x06009559 RID: 38233
	bool LimitedServersAvailability { get; }

	// Token: 0x1700167E RID: 5758
	// (get) Token: 0x0600955A RID: 38234
	GameServerClass[] GameServers { get; }

	// Token: 0x0600955B RID: 38235
	void CreateNotifierChannel(Callback<GClass1437> callback);

	// Token: 0x0600955C RID: 38236
	Task<T> GetGlobalConfig<T>() where T : BackendConfigClass;

	// Token: 0x0600955D RID: 38237
	Task<GClass1441> GetClientSettingsConfig();

	// Token: 0x1700167F RID: 5759
	// (get) Token: 0x0600955E RID: 38238
	BackendConfigClass BackEndConfig { get; }

	// Token: 0x0600955F RID: 38239
	Task<Dictionary<string, string>> GetLocalization(string locale);

	// Token: 0x06009560 RID: 38240
	Task<MetricsConfigClass> GetMetricsConfig();

	// Token: 0x06009561 RID: 38241
	Task<GClass3537<HandbookData>> RequestHandbookInfo();

	// Token: 0x06009562 RID: 38242
	Task SendMetrics(MetricsClass metrics);

	// Token: 0x06009563 RID: 38243
	Task SendDisconnectEvent(string profileId, string clientHost, string serverHost);

	// Token: 0x06009564 RID: 38244
	void StartKeepAliveCoroutine(int keepAliveInterval);

	// Token: 0x06009565 RID: 38245
	void StopKeepAlive();

	// Token: 0x17001680 RID: 5760
	// (get) Token: 0x06009566 RID: 38246
	// (set) Token: 0x06009567 RID: 38247
	LastPlayerStateClass LastPlayerState { get; set; }

	// Token: 0x06009568 RID: 38248
	Task<Profile[]> LoadBots(List<WaveInfoClass> limit);

	// Token: 0x06009569 RID: 38249
	void SetBotSettings(BackendConfigClass backEndConfig);

	// Token: 0x0600956A RID: 38250
	void SendReport(EReportType reportType, string profileId, Callback callback);

	// Token: 0x0600956B RID: 38251
	Task Destroy();

	// Token: 0x0600956C RID: 38252
	Task<IResult> SaveWeaponBuild(MongoID id, string name, string root, FlatItemsDataClass[] items);

	// Token: 0x0600956D RID: 38253
	Task<IResult> SaveEquipmentBuild(MongoID id, string name, string root, FlatItemsDataClass[] items);

	// Token: 0x0600956E RID: 38254
	Task<IResult> RemoveBuild(MongoID id);

	// Token: 0x0600956F RID: 38255
	Task<IResult> RequestBuilds();

	// Token: 0x06009570 RID: 38256
	Task<IResult> SaveMagBuild(MagazineBuildPresetClass preset);

	// Token: 0x06009571 RID: 38257
	Task SendMetricsJson(string output, string error);
}
