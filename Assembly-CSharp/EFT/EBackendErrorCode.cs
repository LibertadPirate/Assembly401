using System;

namespace EFT
{
	// Token: 0x02000F9B RID: 3995
	public enum EBackendErrorCode
	{
		// Token: 0x040069F2 RID: 27122
		None,
		// Token: 0x040069F3 RID: 27123
		UnknownError = 200,
		// Token: 0x040069F4 RID: 27124
		NotAuthorized,
		// Token: 0x040069F5 RID: 27125
		NeedAuthorizationCode = 209,
		// Token: 0x040069F6 RID: 27126
		WrongAuthorizationCode = 211,
		// Token: 0x040069F7 RID: 27127
		NeedCaptcha = 214,
		// Token: 0x040069F8 RID: 27128
		NoNeedCaptcha,
		// Token: 0x040069F9 RID: 27129
		CaptchaInvalidAnswer,
		// Token: 0x040069FA RID: 27130
		CaptchaFailed = 218,
		// Token: 0x040069FB RID: 27131
		CaptchaBruteForced,
		// Token: 0x040069FC RID: 27132
		NoRoomInStash = 223,
		// Token: 0x040069FD RID: 27133
		NicknameNotUnique = 225,
		// Token: 0x040069FE RID: 27134
		NicknameNotValid,
		// Token: 0x040069FF RID: 27135
		UnsupportedClientVersion = 232,
		// Token: 0x04006A00 RID: 27136
		ReportNotAllowed = 238,
		// Token: 0x04006A01 RID: 27137
		NicknameIsAbusive = 241,
		// Token: 0x04006A02 RID: 27138
		NicknameChangeTimeout,
		// Token: 0x04006A03 RID: 27139
		NotEnoughSpaceToUnpack = 257,
		// Token: 0x04006A04 RID: 27140
		NotModified = 304,
		// Token: 0x04006A05 RID: 27141
		HTTPBadRequest = 400,
		// Token: 0x04006A06 RID: 27142
		HTTPNotAuthorized,
		// Token: 0x04006A07 RID: 27143
		HTTPForbidden = 403,
		// Token: 0x04006A08 RID: 27144
		HTTPNotFound,
		// Token: 0x04006A09 RID: 27145
		HTTPMethodNotAllowed,
		// Token: 0x04006A0A RID: 27146
		UnknownTradingError = 500,
		// Token: 0x04006A0B RID: 27147
		HTTPNotImplemented,
		// Token: 0x04006A0C RID: 27148
		HTTPBadGateway,
		// Token: 0x04006A0D RID: 27149
		HTTPServiceUnavailable,
		// Token: 0x04006A0E RID: 27150
		HTTPGatewayTimeout,
		// Token: 0x04006A0F RID: 27151
		TraderOutOfMoney,
		// Token: 0x04006A10 RID: 27152
		HTTPVariantAlsoNegotiates,
		// Token: 0x04006A11 RID: 27153
		PriceChanged = 509,
		// Token: 0x04006A12 RID: 27154
		TraderDisabled = 512,
		// Token: 0x04006A13 RID: 27155
		ItemHasBeenSold,
		// Token: 0x04006A14 RID: 27156
		NotEnoughSpaceForMoney = 518,
		// Token: 0x04006A15 RID: 27157
		HTTPInvalidSSLCertificate = 526,
		// Token: 0x04006A16 RID: 27158
		UnknownRagfairError = 550,
		// Token: 0x04006A17 RID: 27159
		UnknownRagfairError2,
		// Token: 0x04006A18 RID: 27160
		UnknownMatchMakerError = 600,
		// Token: 0x04006A19 RID: 27161
		SessionParametersError,
		// Token: 0x04006A1A RID: 27162
		SessionLost,
		// Token: 0x04006A1B RID: 27163
		ServerNotRegistered = 604,
		// Token: 0x04006A1C RID: 27164
		UnknownQuestError = 700,
		// Token: 0x04006A1D RID: 27165
		QuestBadParam = 702,
		// Token: 0x04006A1E RID: 27166
		QuestNotFound,
		// Token: 0x04006A1F RID: 27167
		QuestIsUnavailable,
		// Token: 0x04006A20 RID: 27168
		NoFreeSpaceForRewards,
		// Token: 0x04006A21 RID: 27169
		WrongQuestStatus,
		// Token: 0x04006A22 RID: 27170
		CantCompleteQuest,
		// Token: 0x04006A23 RID: 27171
		UnknownMailError = 900,
		// Token: 0x04006A24 RID: 27172
		TooManyFriendRequests = 925,
		// Token: 0x04006A25 RID: 27173
		UnknownScriptExecutionError = 1000,
		// Token: 0x04006A26 RID: 27174
		UnknownRepairingError = 1200,
		// Token: 0x04006A27 RID: 27175
		UnknownInsuranceError = 1300,
		// Token: 0x04006A28 RID: 27176
		UnknownCurrencyExchangeError = 1400,
		// Token: 0x04006A29 RID: 27177
		OfferNotFound = 1503,
		// Token: 0x04006A2A RID: 27178
		NotEnoughSpace = 1505,
		// Token: 0x04006A2B RID: 27179
		OfferOutOfStock,
		// Token: 0x04006A2C RID: 27180
		OfferSold,
		// Token: 0x04006A2D RID: 27181
		RagfairUnavailable = 1511,
		// Token: 0x04006A2E RID: 27182
		BannedErrorCode = 1513,
		// Token: 0x04006A2F RID: 27183
		InsufficientNumberInStock = 1516,
		// Token: 0x04006A30 RID: 27184
		TooManyItemsToSell,
		// Token: 0x04006A31 RID: 27185
		IncorrectClientPrice = 1519,
		// Token: 0x04006A32 RID: 27186
		ExaminationFailed = 22001,
		// Token: 0x04006A33 RID: 27187
		ItemAlreadyExamined,
		// Token: 0x04006A34 RID: 27188
		UnknownNginxError = 9000,
		// Token: 0x04006A35 RID: 27189
		ParseResponseError,
		// Token: 0x04006A36 RID: 27190
		UnknownMatchmakerError = 503000,
		// Token: 0x04006A37 RID: 27191
		UnknownGroupError = 502000,
		// Token: 0x04006A38 RID: 27192
		GroupRequestNotFound = 502002,
		// Token: 0x04006A39 RID: 27193
		GroupFull = 502004,
		// Token: 0x04006A3A RID: 27194
		PlayerAlreadyInGroup,
		// Token: 0x04006A3B RID: 27195
		PlayerNotInGroup,
		// Token: 0x04006A3C RID: 27196
		PlayerNotLeader,
		// Token: 0x04006A3D RID: 27197
		CantChangeReadyState = 502010,
		// Token: 0x04006A3E RID: 27198
		PlayerForbiddenGroupInvites,
		// Token: 0x04006A3F RID: 27199
		LeaderAlreadyReady,
		// Token: 0x04006A40 RID: 27200
		GroupSendInviteError,
		// Token: 0x04006A41 RID: 27201
		PlayerIsOffline,
		// Token: 0x04006A42 RID: 27202
		PlayerIsNotSearchingForGroup = 502018,
		// Token: 0x04006A43 RID: 27203
		PlayerTooManyPartyRequests = 502021,
		// Token: 0x04006A44 RID: 27204
		PlayerIsInRegularMode = 502032,
		// Token: 0x04006A45 RID: 27205
		PlayerIsInPveMode,
		// Token: 0x04006A46 RID: 27206
		PlayerAlreadyLookingForGame = 503001,
		// Token: 0x04006A47 RID: 27207
		PlayerInRaid,
		// Token: 0x04006A48 RID: 27208
		LimitForPresetsReached = 504001,
		// Token: 0x04006A49 RID: 27209
		PlayerProfileNotFound = 505001,
		// Token: 0x04006A4A RID: 27210
		NoArenaSync = 507006
	}
}
