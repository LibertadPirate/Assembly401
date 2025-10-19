using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;

// Token: 0x02001265 RID: 4709
public interface GInterface225<T> : IPlayerAndPetProfile, GInterface19 where T : IRaidSettings<T>
{
	// Token: 0x17001690 RID: 5776
	// (get) Token: 0x060095C7 RID: 38343
	DateTime GetCurrentLocationTime { get; }

	// Token: 0x17001691 RID: 5777
	// (get) Token: 0x060095C8 RID: 38344
	WeatherClass Weather { get; }

	// Token: 0x060095C9 RID: 38345
	Task<IResult> SendRaidSettings(T raidSettings);

	// Token: 0x060095CA RID: 38346
	void GetRaidReadyStatus(object readyStatusParams, Callback<GClass1414> callback);

	// Token: 0x060095CB RID: 38347
	void SendGroupInvite(string accountId, bool inLobby, Callback<string> callback);

	// Token: 0x060095CC RID: 38348
	void CancelInvite(string requestId, Callback callback);

	// Token: 0x060095CD RID: 38349
	Task<IResult> CancelAllInvites();

	// Token: 0x060095CE RID: 38350
	void AcceptGroupInvite(string requestId, Callback<GroupPlayerDataClass[]> callback);

	// Token: 0x060095CF RID: 38351
	void GetGroupStatus(Callback<GClass1415<T>> callback);

	// Token: 0x060095D0 RID: 38352
	void DeclineGroupInvite(string requestId, Callback callback);

	// Token: 0x060095D1 RID: 38353
	void SetReadyRaidStatus(Callback callback);

	// Token: 0x060095D2 RID: 38354
	void SetNotReadyReadyStatus(Callback callback);

	// Token: 0x060095D3 RID: 38355
	void DisbandRaidGroup(Callback callback);

	// Token: 0x060095D4 RID: 38356
	Task<IResult> LeaveMatchmakerGroup();

	// Token: 0x060095D5 RID: 38357
	void RemovePlayerFromGroup(string profileAid, Callback callback);

	// Token: 0x060095D6 RID: 38358
	void TransferGroupLeadership(string profileAid, Callback callback);

	// Token: 0x060095D7 RID: 38359
	Task<IResult> ExitFromMatchmakerGroupMenu();

	// Token: 0x060095D8 RID: 38360
	Task<IResult> StartLookingForGroup();

	// Token: 0x060095D9 RID: 38361
	Task<IResult> StopLookingForGroup();
}
