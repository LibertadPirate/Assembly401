using System;

namespace EFT.Communications
{
	// Token: 0x020014A9 RID: 5289
	public enum ENotificationType
	{
		// Token: 0x040088DA RID: 35034
		[GAttribute24("ping")]
		Ping,
		// Token: 0x040088DB RID: 35035
		[GAttribute24("channel_deleted")]
		ChannelDeleted,
		// Token: 0x040088DC RID: 35036
		[GAttribute24("trader_supply")]
		TraderSupply,
		// Token: 0x040088DD RID: 35037
		[GAttribute24("groupMatchInviteAccept")]
		GroupMatchInviteAccept,
		// Token: 0x040088DE RID: 35038
		[GAttribute24("groupMatchInviteDecline")]
		GroupMatchInviteDecline,
		// Token: 0x040088DF RID: 35039
		[GAttribute24("groupMatchWasRemoved")]
		GroupMatchWasRemoved,
		// Token: 0x040088E0 RID: 35040
		[GAttribute24("groupMatchInviteSend")]
		GroupMatchInviteSend,
		// Token: 0x040088E1 RID: 35041
		[GAttribute24("groupMatchInviteCancel")]
		GroupMatchInviteCancel,
		// Token: 0x040088E2 RID: 35042
		[GAttribute24("groupMatchInviteExpired")]
		GroupMatchInviteExpired,
		// Token: 0x040088E3 RID: 35043
		[GAttribute24("groupMatchLeaderChanged")]
		GroupMatchLeaderChanged,
		// Token: 0x040088E4 RID: 35044
		[GAttribute24("groupMatchUserLeave")]
		GroupMatchUserLeave,
		// Token: 0x040088E5 RID: 35045
		[GAttribute24("groupMaxCountReached")]
		GroupMaxCountReached,
		// Token: 0x040088E6 RID: 35046
		[GAttribute24("groupMatchStartGame")]
		GroupMatchStartGame,
		// Token: 0x040088E7 RID: 35047
		[GAttribute24("groupMatchRaidSettings")]
		GroupMatchRaidSettings,
		// Token: 0x040088E8 RID: 35048
		[GAttribute24("groupMatchRaidReady")]
		GroupMatchRaidReady,
		// Token: 0x040088E9 RID: 35049
		[GAttribute24("groupMatchRaidNotReady")]
		GroupMatchRaidNotReady,
		// Token: 0x040088EA RID: 35050
		[GAttribute24("groupMatchAbort")]
		GroupMatchAbort,
		// Token: 0x040088EB RID: 35051
		[GAttribute24("groupMatchUserHasBadVersion")]
		WrongMajorVersion,
		// Token: 0x040088EC RID: 35052
		[GAttribute24("new_message")]
		ChatMessageReceived,
		// Token: 0x040088ED RID: 35053
		[GAttribute24("youAreRemovedFromFriendList")]
		RemovedFromFriendsList,
		// Token: 0x040088EE RID: 35054
		[GAttribute24("friendListNewRequest")]
		FriendsListNewRequest,
		// Token: 0x040088EF RID: 35055
		[GAttribute24("friendListRequestCancel")]
		FriendsListRequestCanceled,
		// Token: 0x040088F0 RID: 35056
		[GAttribute24("tournamentWarning")]
		TournamentWarning,
		// Token: 0x040088F1 RID: 35057
		[GAttribute24("friendListRequestDecline")]
		FriendsListDecline,
		// Token: 0x040088F2 RID: 35058
		[GAttribute24("friendListRequestAccept")]
		FriendsListAccept,
		// Token: 0x040088F3 RID: 35059
		[GAttribute24("groupMatchYouWasKicked")]
		YouWasKickedFromDialogue,
		// Token: 0x040088F4 RID: 35060
		[GAttribute24("youAreAddToIgnoreList")]
		YouWereAddedToIgnoreList,
		// Token: 0x040088F5 RID: 35061
		[GAttribute24("youAreRemoveFromIgnoreList")]
		YouWereRemovedToIgnoreList,
		// Token: 0x040088F6 RID: 35062
		[GAttribute24("CustomizationUpdateRequired")]
		CustomizationUpdateRequired,
		// Token: 0x040088F7 RID: 35063
		RagfairOfferSold,
		// Token: 0x040088F8 RID: 35064
		RagfairRatingChange,
		// Token: 0x040088F9 RID: 35065
		RagfairNewRating,
		// Token: 0x040088FA RID: 35066
		ForceLogout,
		// Token: 0x040088FB RID: 35067
		InGameBan,
		// Token: 0x040088FC RID: 35068
		InGameUnBan,
		// Token: 0x040088FD RID: 35069
		Hideout,
		// Token: 0x040088FE RID: 35070
		TraderStanding,
		// Token: 0x040088FF RID: 35071
		ProfileLevel,
		// Token: 0x04008900 RID: 35072
		SkillPoints,
		// Token: 0x04008901 RID: 35073
		HideoutAreaLevel,
		// Token: 0x04008902 RID: 35074
		AssortmentUnlockRule,
		// Token: 0x04008903 RID: 35075
		ExamineItems,
		// Token: 0x04008904 RID: 35076
		ExamineAllItems,
		// Token: 0x04008905 RID: 35077
		TraderSalesSum,
		// Token: 0x04008906 RID: 35078
		UnlockTrader,
		// Token: 0x04008907 RID: 35079
		StashRows,
		// Token: 0x04008908 RID: 35080
		ProfileLockTimer,
		// Token: 0x04008909 RID: 35081
		MasteringSkill,
		// Token: 0x0400890A RID: 35082
		ProfileExperienceDelta,
		// Token: 0x0400890B RID: 35083
		TraderStandingDelta,
		// Token: 0x0400890C RID: 35084
		TraderSalesSumDelta,
		// Token: 0x0400890D RID: 35085
		SkillPointsDelta,
		// Token: 0x0400890E RID: 35086
		MasteringSkillDelta,
		// Token: 0x0400890F RID: 35087
		[GAttribute24("userMatched")]
		UserMatched,
		// Token: 0x04008910 RID: 35088
		[GAttribute24("userMatchOver")]
		UserMatchOver,
		// Token: 0x04008911 RID: 35089
		[GAttribute24("userConfirmed")]
		UserConfirmed,
		// Token: 0x04008912 RID: 35090
		[GAttribute24("PopupMessage")]
		NotificationPopup,
		// Token: 0x04008913 RID: 35091
		[GAttribute24("arenaCustomGamePlayerJoined")]
		ACGPlayerJoined,
		// Token: 0x04008914 RID: 35092
		[GAttribute24("arenaCustomGameSquadMemberInvite")]
		ACGSquadInvite,
		// Token: 0x04008915 RID: 35093
		[GAttribute24("arenaCustomGameSquadMemberInviteError")]
		ACGMemberCantJoin,
		// Token: 0x04008916 RID: 35094
		[GAttribute24("arenaCustomGamePlayerLeft")]
		ACGPlayerLeft,
		// Token: 0x04008917 RID: 35095
		[GAttribute24("arenaCustomGamePlayerKicked")]
		ACGPlayerKicked,
		// Token: 0x04008918 RID: 35096
		[GAttribute24("arenaCustomGamePlayerMoved")]
		ACGPlayerMoved,
		// Token: 0x04008919 RID: 35097
		[GAttribute24("arenaCustomGameSquadLeaderLeft")]
		ACGGroupLeaderLeft,
		// Token: 0x0400891A RID: 35098
		[GAttribute24("arenaCustomGameSquadLeaderKicked")]
		ACGGroupLeaderKicked,
		// Token: 0x0400891B RID: 35099
		[GAttribute24("arenaCustomGameRemoved")]
		ACGGameRemoved,
		// Token: 0x0400891C RID: 35100
		[GAttribute24("arenaCustomGameStarted")]
		ACGGameStarted,
		// Token: 0x0400891D RID: 35101
		[GAttribute24("arenaCustomGameConfigurationUpdated")]
		ACGGameSettingsUpdated,
		// Token: 0x0400891E RID: 35102
		[GAttribute24("arenaCustomGameCountdownStarted")]
		ACGCountdownStarted,
		// Token: 0x0400891F RID: 35103
		[GAttribute24("arenaCustomGameCountdownCanceled")]
		ACGTCountdownStopped,
		// Token: 0x04008920 RID: 35104
		[GAttribute24("arenaCustomGameTeamNameChanged")]
		ACGTeamNameChanged,
		// Token: 0x04008921 RID: 35105
		[GAttribute24("arenaCustomGameNewOwnerAppointed")]
		SCGNewLobbyOwner,
		// Token: 0x04008922 RID: 35106
		[GAttribute24("arenaAchievementObtain")]
		ArenaAchievementObtain
	}
}
