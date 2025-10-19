using System;
using System.Threading.Tasks;
using EFT;
using UnityEngine;

// Token: 0x02001FE5 RID: 8165
public interface IMatchmakerPlayersController
{
	// Token: 0x14000431 RID: 1073
	// (add) Token: 0x0600FC6E RID: 64622
	// (remove) Token: 0x0600FC6F RID: 64623
	event Action<GroupPlayerViewModelClass, bool> OnRaidReadyStatusChanged;

	// Token: 0x14000432 RID: 1074
	// (add) Token: 0x0600FC70 RID: 64624
	// (remove) Token: 0x0600FC71 RID: 64625
	event Action<GroupPlayerViewModelClass, Vector2> OnPlayerContextRequest;

	// Token: 0x17002A15 RID: 10773
	// (get) Token: 0x0600FC72 RID: 64626
	bool IsLookingForGroup { get; }

	// Token: 0x17002A16 RID: 10774
	// (get) Token: 0x0600FC73 RID: 64627
	bool LookingForGroupBlocked { get; }

	// Token: 0x17002A17 RID: 10775
	// (get) Token: 0x0600FC74 RID: 64628
	string GroupId { get; }

	// Token: 0x17002A18 RID: 10776
	// (get) Token: 0x0600FC75 RID: 64629
	bool IsOwner { get; }

	// Token: 0x17002A19 RID: 10777
	// (get) Token: 0x0600FC76 RID: 64630
	GClass1628<GroupPlayerViewModelClass> GroupPlayers { get; }

	// Token: 0x17002A1A RID: 10778
	// (get) Token: 0x0600FC77 RID: 64631
	bool IsLocalGame { get; }

	// Token: 0x17002A1B RID: 10779
	// (get) Token: 0x0600FC78 RID: 64632
	bool GroupIsFull { get; }

	// Token: 0x17002A1C RID: 10780
	// (get) Token: 0x0600FC79 RID: 64633
	// (set) Token: 0x0600FC7A RID: 64634
	bool Enabled { get; set; }

	// Token: 0x17002A1D RID: 10781
	// (get) Token: 0x0600FC7B RID: 64635
	BindableStateClass<GClass3928> GroupState { get; }

	// Token: 0x17002A1E RID: 10782
	// (get) Token: 0x0600FC7C RID: 64636
	bool LeaderRaidReadyStatus { get; }

	// Token: 0x17002A1F RID: 10783
	// (get) Token: 0x0600FC7D RID: 64637
	GClass3928 Group { get; }

	// Token: 0x17002A20 RID: 10784
	// (get) Token: 0x0600FC7E RID: 64638
	int TotalReadyGroupPlayers { get; }

	// Token: 0x17002A21 RID: 10785
	// (get) Token: 0x0600FC7F RID: 64639
	string CurrentProfileAid { get; }

	// Token: 0x17002A22 RID: 10786
	// (get) Token: 0x0600FC80 RID: 64640
	GClass1628<GClass1413> SentInvites { get; }

	// Token: 0x17002A23 RID: 10787
	// (get) Token: 0x0600FC81 RID: 64641
	bool IsSearchingForGame { get; }

	// Token: 0x0600FC82 RID: 64642
	bool IsInvitedByMe(string profileAid);

	// Token: 0x0600FC83 RID: 64643
	Task LeaveGroup();

	// Token: 0x0600FC84 RID: 64644
	void TransferLeadership(string selectedPlayerAccountId, Action action);

	// Token: 0x0600FC85 RID: 64645
	void RemovePlayerFromGroup(string selectedPlayerAccountId, Action action);

	// Token: 0x0600FC86 RID: 64646
	void DisbandGroup(Action action);

	// Token: 0x0600FC87 RID: 64647
	void SendInvite(string selectedPlayerAccountId, bool inLobby, Action action);

	// Token: 0x0600FC88 RID: 64648
	void CancelInvite(string selectedPlayerAccountId, Action action);

	// Token: 0x0600FC89 RID: 64649
	Task StartLookingForGroup();

	// Token: 0x0600FC8A RID: 64650
	Task StopLookingForGroup();

	// Token: 0x0600FC8B RID: 64651
	void CreateGroupForSoloPlayer();

	// Token: 0x0600FC8C RID: 64652
	void ReportNickname(string selectedPlayerId);

	// Token: 0x0600FC8D RID: 64653
	bool CanReportPlayer(string accountId, EReportType reportType);

	// Token: 0x0600FC8E RID: 64654
	bool IsInGroup(string accountId);

	// Token: 0x0600FC8F RID: 64655
	EMatchingType GetMatchingType(string accountId);

	// Token: 0x14000433 RID: 1075
	// (add) Token: 0x0600FC90 RID: 64656
	// (remove) Token: 0x0600FC91 RID: 64657
	event Action<EMatchingType> OnMatchingTypeUpdate;

	// Token: 0x0600FC92 RID: 64658
	ContextInteractionsClass GetContextInteractions(GroupPlayerDataClass player, bool canShowProfile, bool inLobby = false);

	// Token: 0x0600FC93 RID: 64659
	void RequestContextMenuForPlayer(GroupPlayerViewModelClass player, Vector2 position);

	// Token: 0x0600FC94 RID: 64660
	void OpenPlayerProfile(string accountId);
}
