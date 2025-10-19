using System;
using System.Threading.Tasks;
using ChatShared;
using Comfort.Common;
using EFT;

// Token: 0x02001267 RID: 4711
public interface IChatInteractions : IPlayerAndPetProfile
{
	// Token: 0x17001692 RID: 5778
	// (get) Token: 0x060095E3 RID: 38371
	SocialNetworkClass SocialNetwork { get; }

	// Token: 0x17001693 RID: 5779
	// (get) Token: 0x060095E4 RID: 38372
	ChatServerClass[] ChatServers { get; }

	// Token: 0x060095E5 RID: 38373
	void ChatGetDialogList(int limit, int offset, Callback<GClass1059[]> callback);

	// Token: 0x060095E6 RID: 38374
	void ChatCreateGroupDialog(string chatName, string[] groupMembers, Callback callback);

	// Token: 0x060095E7 RID: 38375
	void ChatSendMessage(string id, int type, string text, string replyTo, Callback<string> callback);

	// Token: 0x060095E8 RID: 38376
	void ChatDeleteMessage(string dialogId, string messageId, Callback<string> callback);

	// Token: 0x060095E9 RID: 38377
	Task<bool> ChatDeleteAllMessages(string dialogId);

	// Token: 0x060095EA RID: 38378
	Task<bool> DeleteDialog(string dialogId);

	// Token: 0x060095EB RID: 38379
	void ChatGetDialogMessages(string id, int type, int limit, double time, Callback<GClass1061> callback);

	// Token: 0x060095EC RID: 38380
	void PinDialog(string dialogId, Callback callback);

	// Token: 0x060095ED RID: 38381
	void UnpinDialog(string dialogId, Callback callback);

	// Token: 0x060095EE RID: 38382
	void AllAttachmentsFromDialog(string dialogId, Callback<GClass1061> callback);

	// Token: 0x060095EF RID: 38383
	void GetDialogInformation(string dialogId, Callback<GClass1059> callback);

	// Token: 0x060095F0 RID: 38384
	Task<bool> RedeemProfileRewards(GStruct87[] rewards);

	// Token: 0x060095F1 RID: 38385
	void MutePlayer(string uid, Callback callback);

	// Token: 0x060095F2 RID: 38386
	void UnmutePlayer(string uid, Callback callback);

	// Token: 0x060095F3 RID: 38387
	void InviteToDialogue(string dialogId, string[] uid, Callback callback);

	// Token: 0x060095F4 RID: 38388
	void RemoveFromDialogue(string dialogId, string uid, Callback callback);

	// Token: 0x060095F5 RID: 38389
	void LeaveChatDialogue(string dialogId, Callback callback);

	// Token: 0x060095F6 RID: 38390
	void ChatReadDialogues(string[] dialogs, Callback callback);

	// Token: 0x060095F7 RID: 38391
	void FindAccountByNickname(string nickname, Callback<UpdatableChatMember[]> callback);

	// Token: 0x060095F8 RID: 38392
	void GetFriendsList(Callback<GClass1055> callback);

	// Token: 0x060095F9 RID: 38393
	void RemoveFromFriendsList(string id, Callback callback);

	// Token: 0x060095FA RID: 38394
	void GetInputFriendsRequests(Callback<GClass1056[]> callback);

	// Token: 0x060095FB RID: 38395
	void GetOutputFriendsRequests(Callback<GClass1056[]> callback);

	// Token: 0x060095FC RID: 38396
	void SendFriendRequest(string id, Callback<GClass3934> callback);

	// Token: 0x060095FD RID: 38397
	Task<IResult> CancelFriendRequest(string profileId);

	// Token: 0x060095FE RID: 38398
	void AcceptFriendRequest(string profileId, Callback callback);

	// Token: 0x060095FF RID: 38399
	Task AcceptAllFriendRequests();

	// Token: 0x06009600 RID: 38400
	void DeclineFriendRequest(string profileId, Callback callback);

	// Token: 0x06009601 RID: 38401
	void TransferChatLeadership(string dialogId, string uid, Callback callback);

	// Token: 0x06009602 RID: 38402
	void GetChatServers(string versionId, Callback<ChatServerClass[]> callback);

	// Token: 0x06009603 RID: 38403
	Task<Result<GClass2213>> GetOtherPlayerProfile(string accountId);

	// Token: 0x17001694 RID: 5780
	// (get) Token: 0x06009604 RID: 38404
	bool ReportAvailable { get; }

	// Token: 0x06009605 RID: 38405
	bool PlayerAlreadyReported(string accountId, EReportType reportType);

	// Token: 0x06009606 RID: 38406
	void ReportNickname(string aId, Callback callback);
}
