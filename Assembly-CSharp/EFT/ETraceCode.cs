using System;

namespace EFT
{
	// Token: 0x02000F5E RID: 3934
	public enum ETraceCode : byte
	{
		// Token: 0x040067A7 RID: 26535
		None,
		// Token: 0x040067A8 RID: 26536
		LoadProfileResourcesException,
		// Token: 0x040067A9 RID: 26537
		ClientDamageReceiveActionException,
		// Token: 0x040067AA RID: 26538
		ClientProcessArmorPointsChangeException,
		// Token: 0x040067AB RID: 26539
		ClientProcessPoisonResourceChangeException,
		// Token: 0x040067AC RID: 26540
		ClientApplyHitDebuffException,
		// Token: 0x040067AD RID: 26541
		ClientProcessRpcClientOperationStatusException,
		// Token: 0x040067AE RID: 26542
		ClientProcessRpcAcceptHitDebugDataException,
		// Token: 0x040067AF RID: 26543
		ClientProcessRpcQuestConditionValueChangedException,
		// Token: 0x040067B0 RID: 26544
		ClientProcessRpcAchievementConditionValueChangedException,
		// Token: 0x040067B1 RID: 26545
		ClientProcessRpcPrestigeConditionValueChangedException,
		// Token: 0x040067B2 RID: 26546
		ClientShowStatNotificationException,
		// Token: 0x040067B3 RID: 26547
		ClientProcessClientConfirmCallbackException,
		// Token: 0x040067B4 RID: 26548
		ClientProcessNetworkDeathException,
		// Token: 0x040067B5 RID: 26549
		ClientProcessWeaponOverheatException,
		// Token: 0x040067B6 RID: 26550
		ObserverProcessHandsChangePacketException,
		// Token: 0x040067B7 RID: 26551
		ObserverProcessPlayerPacketException,
		// Token: 0x040067B8 RID: 26552
		ObserverProcessInterpolationSpanException,
		// Token: 0x040067B9 RID: 26553
		ObserverInventoryCommandPacketException,
		// Token: 0x040067BA RID: 26554
		ObserverSpeakerPlayDirectException,
		// Token: 0x040067BB RID: 26555
		ObserverProcessSendInventoryHashException,
		// Token: 0x040067BC RID: 26556
		ObserverProcessDeathInventorySyncException,
		// Token: 0x040067BD RID: 26557
		ObserverProcessFrameException,
		// Token: 0x040067BE RID: 26558
		ObserverRecordEnemyKillException,
		// Token: 0x040067BF RID: 26559
		ObserverSetDogtagInfoException,
		// Token: 0x040067C0 RID: 26560
		ObserverProcessNetworkDeathException,
		// Token: 0x040067C1 RID: 26561
		ObserverCheckInvetorySyncException,
		// Token: 0x040067C2 RID: 26562
		ObserverOnDeserializeInitialStateJobException,
		// Token: 0x040067C3 RID: 26563
		ObserverDeserializeFromServerException,
		// Token: 0x040067C4 RID: 26564
		ObserverCldrEnabledException,
		// Token: 0x040067C5 RID: 26565
		ObserverRenderEnabledException,
		// Token: 0x040067C6 RID: 26566
		ObserverTemporaryCollidersEnabledException,
		// Token: 0x040067C7 RID: 26567
		ObserverTemporaryRenderersEnabledException,
		// Token: 0x040067C8 RID: 26568
		ObserverTemporaryCharacterControllerException,
		// Token: 0x040067C9 RID: 26569
		ObserverArmsAnimatorCommonEnabledException,
		// Token: 0x040067CA RID: 26570
		ObserverBodyAnimatorCommonEnabledException,
		// Token: 0x040067CB RID: 26571
		ObserverBodyShowException,
		// Token: 0x040067CC RID: 26572
		ObserverSpawnDead,
		// Token: 0x040067CD RID: 26573
		ObserverDestroyedWhileSpawning,
		// Token: 0x040067CE RID: 26574
		ObserverRadioTransmitterStateException
	}
}
