using System;
using EFT.Communications;
using JetBrains.Annotations;
using Newtonsoft.Json;

// Token: 0x020014B6 RID: 5302
public abstract class GClass2568
{
	// Token: 0x17001972 RID: 6514
	// (get) Token: 0x0600AA1C RID: 43548 RVA: 0x001E9385 File Offset: 0x001E7585
	public static LoggerClass Logger
	{
		get
		{
			return NotificationManagerClass.Logger;
		}
	}

	// Token: 0x0600AA1D RID: 43549 RVA: 0x004FD548 File Offset: 0x004FB748
	[CanBeNull]
	public static NotificationAbstractClass ParseNotificationByType(ENotificationType type, GClass846 data)
	{
		NotificationAbstractClass result = null;
		switch (type)
		{
		case ENotificationType.Ping:
		case ENotificationType.ChannelDeleted:
			goto IL_476;
		case ENotificationType.TraderSupply:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchInviteAccept:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchInviteDecline:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchWasRemoved:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchInviteSend:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchInviteCancel:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchInviteExpired:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchLeaderChanged:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchUserLeave:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMaxCountReached:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchStartGame:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchRaidSettings:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchRaidReady:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchRaidNotReady:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.GroupMatchAbort:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.WrongMajorVersion:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ChatMessageReceived:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.RemovedFromFriendsList:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.FriendsListNewRequest:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.FriendsListRequestCanceled:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.TournamentWarning:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.FriendsListDecline:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.FriendsListAccept:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.YouWasKickedFromDialogue:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.YouWereAddedToIgnoreList:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.YouWereRemovedToIgnoreList:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.CustomizationUpdateRequired:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.RagfairOfferSold:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.RagfairRatingChange:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.RagfairNewRating:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ForceLogout:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.InGameBan:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.InGameUnBan:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.TraderStanding:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ProfileLevel:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.SkillPoints:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.HideoutAreaLevel:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.AssortmentUnlockRule:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ExamineItems:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ExamineAllItems:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.TraderSalesSum:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.UnlockTrader:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.StashRows:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ProfileLockTimer:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.MasteringSkill:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.ProfileExperienceDelta:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.TraderStandingDelta:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.TraderSalesSumDelta:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.SkillPointsDelta:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.MasteringSkillDelta:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		case ENotificationType.UserMatched:
		case ENotificationType.UserMatchOver:
		case ENotificationType.UserConfirmed:
			result = new GClass2503
			{
				Status = data.ParseJsonTo(Array.Empty<JsonConverter>())
			};
			goto IL_476;
		case ENotificationType.NotificationPopup:
			result = data.ParseJsonTo(Array.Empty<JsonConverter>());
			goto IL_476;
		}
		GClass2568.Logger.LogError("Not specified type for notification: {0}", new object[]
		{
			type
		});
		IL_476:
		GClass2568.Logger.LogInfo(string.Format("Got notification | {0}\n{1}", type, data.JToken), Array.Empty<object>());
		return result;
	}
}
