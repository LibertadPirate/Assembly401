using System;

namespace EFT
{
	// Token: 0x02000F33 RID: 3891
	public enum NetworkMessageType : short
	{
		// Token: 0x04006683 RID: 26243
		None,
		// Token: 0x04006684 RID: 26244
		Connect,
		// Token: 0x04006685 RID: 26245
		Disconnect = 5,
		// Token: 0x04006686 RID: 26246
		MsgTypeRpcStartAuthority = 32,
		// Token: 0x04006687 RID: 26247
		MsgTypeRpcGameSpawned,
		// Token: 0x04006688 RID: 26248
		MsgTypeRpcGameMatching,
		// Token: 0x04006689 RID: 26249
		MsgTypeRpcGameStarting,
		// Token: 0x0400668A RID: 26250
		MsgTypeRpcGameStartingWithTeleport,
		// Token: 0x0400668B RID: 26251
		MsgTypeRpcGameStarted,
		// Token: 0x0400668C RID: 26252
		MsgTypeRpcGameRestarting,
		// Token: 0x0400668D RID: 26253
		MsgTypeRpcGameRestarted,
		// Token: 0x0400668E RID: 26254
		MsgTypeRpcGameStopping,
		// Token: 0x0400668F RID: 26255
		MsgTypeRpcGameStopped,
		// Token: 0x04006690 RID: 26256
		MsgTypeRpcSyncGameTime,
		// Token: 0x04006691 RID: 26257
		MsgTypeRpcDevelopSendBotData,
		// Token: 0x04006692 RID: 26258
		MsgTypeRpcDevelopSendBotDataZone,
		// Token: 0x04006693 RID: 26259
		MsgTypeRpcDevelopSendBotDataGroups,
		// Token: 0x04006694 RID: 26260
		MsgTypeRpcDevelopSendBotDataProfiles,
		// Token: 0x04006695 RID: 26261
		MsgTypeRpcSoftStopNotification,
		// Token: 0x04006696 RID: 26262
		MsgTypeRpcStartDisconnectionProcedure,
		// Token: 0x04006697 RID: 26263
		MsgTypeRpcVoipAbuseNotification,
		// Token: 0x04006698 RID: 26264
		MsgTypeRpcAirdropContainerData,
		// Token: 0x04006699 RID: 26265
		MsgTypeRpcMineDirectionExplosion,
		// Token: 0x0400669A RID: 26266
		MsgTypeRpcSuccessAirdropFlareEvent,
		// Token: 0x0400669B RID: 26267
		MsgTypeRpcBufferZoneData,
		// Token: 0x0400669C RID: 26268
		MsgTypeRpcSendClientRadioTransmitterData,
		// Token: 0x0400669D RID: 26269
		MsgTypeRpcSendObserverRadioTransmitterData,
		// Token: 0x0400669E RID: 26270
		MsgTypeRpcSendTraderServicesData,
		// Token: 0x0400669F RID: 26271
		MsgTypeRpcSyncLighthouseTraderZoneData,
		// Token: 0x040066A0 RID: 26272
		MsgTypeRpcSendCompletedAchievementsData,
		// Token: 0x040066A1 RID: 26273
		MsgTypeRpcReceiveProfile,
		// Token: 0x040066A2 RID: 26274
		MsgTypeRpcReceiveArtilleryShellingData,
		// Token: 0x040066A3 RID: 26275
		MsgTypeRpcSendArtilleryZoneData,
		// Token: 0x040066A4 RID: 26276
		MsgTypeRpcSendLeftHandData,
		// Token: 0x040066A5 RID: 26277
		MsgTypeCmdStartAuthority,
		// Token: 0x040066A6 RID: 26278
		MsgTypeCmdSpawn,
		// Token: 0x040066A7 RID: 26279
		MsgTypeCmdRespawn,
		// Token: 0x040066A8 RID: 26280
		MsgTypeCmdStartGame,
		// Token: 0x040066A9 RID: 26281
		MsgTypeCmdStartGameAfterTeleport,
		// Token: 0x040066AA RID: 26282
		MsgTypeCmdRestartGameInitiate,
		// Token: 0x040066AB RID: 26283
		MsgTypeCmdRestartGame,
		// Token: 0x040066AC RID: 26284
		MsgTypeCmdGameStarted,
		// Token: 0x040066AD RID: 26285
		MsgTypeCmdStopGame,
		// Token: 0x040066AE RID: 26286
		MsgTypeCmdSyncGameTime,
		// Token: 0x040066AF RID: 26287
		MsgTypeCmdDisconnectAcceptedOnClient,
		// Token: 0x040066B0 RID: 26288
		MsgTypeCmdWorldSpawnConfirm,
		// Token: 0x040066B1 RID: 26289
		MsgTypeCmdSpawnConfirm,
		// Token: 0x040066B2 RID: 26290
		MsgTypeCmdReportVoipAbuse,
		// Token: 0x040066B3 RID: 26291
		MsgTypeCmdPlayerEffectsPause,
		// Token: 0x040066B4 RID: 26292
		MsgTypeCmdOnPlayerKeeperStatisticsChanged,
		// Token: 0x040066B5 RID: 26293
		MsgTypeCmdGetRadiotransmitterData,
		// Token: 0x040066B6 RID: 26294
		MsgTypeCmdGetTraderServicesData,
		// Token: 0x040066B7 RID: 26295
		MsgTypeCmdRequestProfile,
		// Token: 0x040066B8 RID: 26296
		MsgTypeAccept,
		// Token: 0x040066B9 RID: 26297
		MsgTypeReject,
		// Token: 0x040066BA RID: 26298
		MsgTypeResources,
		// Token: 0x040066BB RID: 26299
		MsgTypeTotalProgress,
		// Token: 0x040066BC RID: 26300
		MsgTypeProgress,
		// Token: 0x040066BD RID: 26301
		MsgWorldSpawn,
		// Token: 0x040066BE RID: 26302
		MsgWorldSpawnLoot,
		// Token: 0x040066BF RID: 26303
		MsgPlayerSpawn,
		// Token: 0x040066C0 RID: 26304
		MsgObserverDespawn,
		// Token: 0x040066C1 RID: 26305
		MsgTypeCreateCorpse,
		// Token: 0x040066C2 RID: 26306
		MsgAnticheatPacket,
		// Token: 0x040066C3 RID: 26307
		MsgTypeChannelData,
		// Token: 0x040066C4 RID: 26308
		MessageTypeSpawnObservedPlayer,
		// Token: 0x040066C5 RID: 26309
		MessageTypeSpawnObservedPlayers,
		// Token: 0x040066C6 RID: 26310
		MessageTypeSnapshotObservedPlayers,
		// Token: 0x040066C7 RID: 26311
		MessageTypeCommandsObservedPlayers,
		// Token: 0x040066C8 RID: 26312
		MessageTypeFramerate,
		// Token: 0x040066C9 RID: 26313
		MessageTypeSnapShotVehicles,
		// Token: 0x040066CA RID: 26314
		MsgTypeTrace,
		// Token: 0x040066CB RID: 26315
		MsgTypeTraceWithCode,
		// Token: 0x040066CC RID: 26316
		MsgTypeTraceError,
		// Token: 0x040066CD RID: 26317
		MsgTypeTraceErrorWithCode,
		// Token: 0x040066CE RID: 26318
		MsgTypeWorldSynchronization,
		// Token: 0x040066CF RID: 26319
		MsgTypePlayerSynchronization,
		// Token: 0x040066D0 RID: 26320
		MsgTypeFastPlayerSynchronization,
		// Token: 0x040066D1 RID: 26321
		CommonEvent
	}
}
