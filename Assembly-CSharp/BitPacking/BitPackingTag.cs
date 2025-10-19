using System;

namespace BitPacking
{
	// Token: 0x02000D0C RID: 3340
	public enum BitPackingTag
	{
		// Token: 0x04005AA2 RID: 23202
		Unknown,
		// Token: 0x04005AA3 RID: 23203
		DebugBotStruct1,
		// Token: 0x04005AA4 RID: 23204
		DebugBotStruct2,
		// Token: 0x04005AA5 RID: 23205
		DebugBotStruct3,
		// Token: 0x04005AA6 RID: 23206
		DebugBotStruct4,
		// Token: 0x04005AA7 RID: 23207
		DebugBotStruct5,
		// Token: 0x04005AA8 RID: 23208
		DebugBotStruct6,
		// Token: 0x04005AA9 RID: 23209
		DebugBotStruct7,
		// Token: 0x04005AAA RID: 23210
		DebugBotStruct8,
		// Token: 0x04005AAB RID: 23211
		DebugBotStruct9,
		// Token: 0x04005AAC RID: 23212
		DebugBotStruct10,
		// Token: 0x04005AAD RID: 23213
		DebugBotStruct11,
		// Token: 0x04005AAE RID: 23214
		DebugBotStruct12,
		// Token: 0x04005AAF RID: 23215
		DebugBotStruct13,
		// Token: 0x04005AB0 RID: 23216
		DebugBotStruct14,
		// Token: 0x04005AB1 RID: 23217
		DebugBotStruct15,
		// Token: 0x04005AB2 RID: 23218
		DebugBotStruct16,
		// Token: 0x04005AB3 RID: 23219
		DebugBotStruct17,
		// Token: 0x04005AB4 RID: 23220
		DebugBotStruct18,
		// Token: 0x04005AB5 RID: 23221
		DebugBotStruct19,
		// Token: 0x04005AB6 RID: 23222
		DebugBotSpawnStructDataAlive,
		// Token: 0x04005AB7 RID: 23223
		DebugBotSpawnStructDataProfileWait,
		// Token: 0x04005AB8 RID: 23224
		DebugBotSpawnStructDataDelayed,
		// Token: 0x04005AB9 RID: 23225
		DebugBotSpawnStructDataSpawnProcess,
		// Token: 0x04005ABA RID: 23226
		DebugBotSpawnStructDataSpawnHour,
		// Token: 0x04005ABB RID: 23227
		DebugBotSpawnStructDataGroupsCount,
		// Token: 0x04005ABC RID: 23228
		DebugBotSpawnStructDataGroupsCountArray,
		// Token: 0x04005ABD RID: 23229
		DebugBotSpawnStructDataSpawnBundlesWait,
		// Token: 0x04005ABE RID: 23230
		SpawnDelayDebugModelCount,
		// Token: 0x04005ABF RID: 23231
		SpawnDelayDebugModelRole,
		// Token: 0x04005AC0 RID: 23232
		SpawnDelayDebugModelDifficulty,
		// Token: 0x04005AC1 RID: 23233
		DebugGroupStructA,
		// Token: 0x04005AC2 RID: 23234
		DebugGroupStructB,
		// Token: 0x04005AC3 RID: 23235
		DebugGroupStructC,
		// Token: 0x04005AC4 RID: 23236
		DebugGroupStructD,
		// Token: 0x04005AC5 RID: 23237
		DebugGroupStructF,
		// Token: 0x04005AC6 RID: 23238
		DebugGroupStructG,
		// Token: 0x04005AC7 RID: 23239
		DebugGroupStructGE,
		// Token: 0x04005AC8 RID: 23240
		DebugGroupStructGN,
		// Token: 0x04005AC9 RID: 23241
		DebugGroupStructGA,
		// Token: 0x04005ACA RID: 23242
		GameWorldPacketExtension1,
		// Token: 0x04005ACB RID: 23243
		GameWorldPacketExtension2,
		// Token: 0x04005ACC RID: 23244
		GameWorldPacketExtension3,
		// Token: 0x04005ACD RID: 23245
		GameWorldPacketExtension4,
		// Token: 0x04005ACE RID: 23246
		QuaternionQuantizer,
		// Token: 0x04005ACF RID: 23247
		WriteUInt32UsingBitRange1,
		// Token: 0x04005AD0 RID: 23248
		WriteUInt32UsingBitRange2,
		// Token: 0x04005AD1 RID: 23249
		PhraseCommandPacket0,
		// Token: 0x04005AD2 RID: 23250
		PhraseCommandPacket1,
		// Token: 0x04005AD3 RID: 23251
		LimitedIntSettings,
		// Token: 0x04005AD4 RID: 23252
		Client2ServerPacket0,
		// Token: 0x04005AD5 RID: 23253
		Client2ServerPacket1,
		// Token: 0x04005AD6 RID: 23254
		Client2ServerPacket2,
		// Token: 0x04005AD7 RID: 23255
		Client2ServerPacket3,
		// Token: 0x04005AD8 RID: 23256
		InteractWithDoorPacket0,
		// Token: 0x04005AD9 RID: 23257
		InteractWithDoorPacket1,
		// Token: 0x04005ADA RID: 23258
		MovementInfoPacket0,
		// Token: 0x04005ADB RID: 23259
		MovementInfoPacket1,
		// Token: 0x04005ADC RID: 23260
		MovementInfoPacket2,
		// Token: 0x04005ADD RID: 23261
		MovementInfoPacket3,
		// Token: 0x04005ADE RID: 23262
		HandsChangePacket0,
		// Token: 0x04005ADF RID: 23263
		HandsChangePacket1,
		// Token: 0x04005AE0 RID: 23264
		HandsChangePacket2,
		// Token: 0x04005AE1 RID: 23265
		HandsChangePacket3,
		// Token: 0x04005AE2 RID: 23266
		HandsChangePacket4,
		// Token: 0x04005AE3 RID: 23267
		HandsChangePacket5,
		// Token: 0x04005AE4 RID: 23268
		HandsChangePacket6,
		// Token: 0x04005AE5 RID: 23269
		HandsChangePacket7,
		// Token: 0x04005AE6 RID: 23270
		HandsChangePacket8,
		// Token: 0x04005AE7 RID: 23271
		HandsChangePacket9,
		// Token: 0x04005AE8 RID: 23272
		HandsChangePacket10,
		// Token: 0x04005AE9 RID: 23273
		HandsChangePacket11,
		// Token: 0x04005AEA RID: 23274
		HandsChangePacket12,
		// Token: 0x04005AEB RID: 23275
		HandsChangePacket13,
		// Token: 0x04005AEC RID: 23276
		HandsChangePacket14,
		// Token: 0x04005AED RID: 23277
		HandsChangePacket15,
		// Token: 0x04005AEE RID: 23278
		HandsChangePacket16,
		// Token: 0x04005AEF RID: 23279
		HandsChangePacket17,
		// Token: 0x04005AF0 RID: 23280
		HandsChangePacket18,
		// Token: 0x04005AF1 RID: 23281
		HandsChangePacket19,
		// Token: 0x04005AF2 RID: 23282
		HandsChangePacket20,
		// Token: 0x04005AF3 RID: 23283
		HandsChangePacket21,
		// Token: 0x04005AF4 RID: 23284
		HandsChangePacket22,
		// Token: 0x04005AF5 RID: 23285
		HandsChangePacket23,
		// Token: 0x04005AF6 RID: 23286
		SelfPlayerInfo0,
		// Token: 0x04005AF7 RID: 23287
		SelfPlayerInfo1,
		// Token: 0x04005AF8 RID: 23288
		SelfPlayerInfo2,
		// Token: 0x04005AF9 RID: 23289
		SelfPlayerInfo3,
		// Token: 0x04005AFA RID: 23290
		SelfPlayerInfo4,
		// Token: 0x04005AFB RID: 23291
		SelfPlayerInfo5,
		// Token: 0x04005AFC RID: 23292
		DetailedHitInfo0,
		// Token: 0x04005AFD RID: 23293
		DetailedHitInfo1,
		// Token: 0x04005AFE RID: 23294
		DetailedHitInfo2,
		// Token: 0x04005AFF RID: 23295
		DetailedHitInfo3,
		// Token: 0x04005B00 RID: 23296
		DetailedHitInfo4,
		// Token: 0x04005B01 RID: 23297
		InventoryOperationStatus,
		// Token: 0x04005B02 RID: 23298
		ServerWorld0,
		// Token: 0x04005B03 RID: 23299
		ServerWorld1,
		// Token: 0x04005B04 RID: 23300
		DebugBotDataSender0,
		// Token: 0x04005B05 RID: 23301
		DebugBotDataSender1,
		// Token: 0x04005B06 RID: 23302
		DebugBotDataSender2,
		// Token: 0x04005B07 RID: 23303
		DataSender0,
		// Token: 0x04005B08 RID: 23304
		DataSender1,
		// Token: 0x04005B09 RID: 23305
		DataSender2,
		// Token: 0x04005B0A RID: 23306
		DataSender3,
		// Token: 0x04005B0B RID: 23307
		ServerFixedUpdate,
		// Token: 0x04005B0C RID: 23308
		ServerTime,
		// Token: 0x04005B0D RID: 23309
		TrajectoryLengthSettings,
		// Token: 0x04005B0E RID: 23310
		DamageSerializationSettings,
		// Token: 0x04005B0F RID: 23311
		StaminaBurnRateSerializationSettings,
		// Token: 0x04005B10 RID: 23312
		PenetrationPowerSerializationSettings,
		// Token: 0x04005B11 RID: 23313
		ArmorDamageSerializationSettings,
		// Token: 0x04005B12 RID: 23314
		HitCosSerializationSettings,
		// Token: 0x04005B13 RID: 23315
		BulletMassGram,
		// Token: 0x04005B14 RID: 23316
		BulletDiameterMilimeters,
		// Token: 0x04005B15 RID: 23317
		BallisticCoefficient,
		// Token: 0x04005B16 RID: 23318
		DurationSettings,
		// Token: 0x04005B17 RID: 23319
		PoseLevelSettings,
		// Token: 0x04005B18 RID: 23320
		SpeedSettings,
		// Token: 0x04005B19 RID: 23321
		TiltSettings,
		// Token: 0x04005B1A RID: 23322
		DeltaTimeSettings,
		// Token: 0x04005B1B RID: 23323
		AddEffectEffectId,
		// Token: 0x04005B1C RID: 23324
		RemoveEffect,
		// Token: 0x04005B1D RID: 23325
		EffectNextState,
		// Token: 0x04005B1E RID: 23326
		EffectStateTime,
		// Token: 0x04005B1F RID: 23327
		EffectStrengthEffectId,
		// Token: 0x04005B20 RID: 23328
		EffectMedResourceEffectId,
		// Token: 0x04005B21 RID: 23329
		EffectStimulatorBuff0,
		// Token: 0x04005B22 RID: 23330
		EffectStimulatorBuff1,
		// Token: 0x04005B23 RID: 23331
		HealerDone,
		// Token: 0x04005B24 RID: 23332
		ToggleTacticalComboPacket0,
		// Token: 0x04005B25 RID: 23333
		SelectedMode,
		// Token: 0x04005B26 RID: 23334
		ScopeCalibrationIndex,
		// Token: 0x04005B27 RID: 23335
		SelectedMode0,
		// Token: 0x04005B28 RID: 23336
		ScopeIndexInsideSight0,
		// Token: 0x04005B29 RID: 23337
		ScopeCalibrationIndex0,
		// Token: 0x04005B2A RID: 23338
		SightsModePacketLength,
		// Token: 0x04005B2B RID: 23339
		AmmoIdsLength,
		// Token: 0x04005B2C RID: 23340
		AmmoLoadedToMag,
		// Token: 0x04005B2D RID: 23341
		BorderZonePacketPacketId,
		// Token: 0x04005B2E RID: 23342
		IClientPlayerDataSenderPacketsCount,
		// Token: 0x04005B2F RID: 23343
		LootSyncPacketRotationQuantizer,
		// Token: 0x04005B30 RID: 23344
		CorpseSyncPacketRotationQuantizer,
		// Token: 0x04005B31 RID: 23345
		GrenadeSyncPacketRotationQuantizer,
		// Token: 0x04005B32 RID: 23346
		AddEffectStrength,
		// Token: 0x04005B33 RID: 23347
		EffectStrengthStrength,
		// Token: 0x04005B34 RID: 23348
		EffectMedResourceResource,
		// Token: 0x04005B35 RID: 23349
		BodyHealth,
		// Token: 0x04005B36 RID: 23350
		Energy,
		// Token: 0x04005B37 RID: 23351
		Hydration,
		// Token: 0x04005B38 RID: 23352
		Temperature,
		// Token: 0x04005B39 RID: 23353
		Poison,
		// Token: 0x04005B3A RID: 23354
		HealthRatesHealRate,
		// Token: 0x04005B3B RID: 23355
		HealthRatesDamageRate,
		// Token: 0x04005B3C RID: 23356
		HealthRatesDamageMultiplier,
		// Token: 0x04005B3D RID: 23357
		HealthRatesEnergy,
		// Token: 0x04005B3E RID: 23358
		HealthRatesHydration,
		// Token: 0x04005B3F RID: 23359
		HealthRatesTemperature,
		// Token: 0x04005B40 RID: 23360
		ArmorUpdateDurability,
		// Token: 0x04005B41 RID: 23361
		HeadRotationX,
		// Token: 0x04005B42 RID: 23362
		HeadRotationY,
		// Token: 0x04005B43 RID: 23363
		ShotInfoFragmentId,
		// Token: 0x04005B44 RID: 23364
		ShotInfoShotsCount,
		// Token: 0x04005B45 RID: 23365
		InteractiveObjectsCount,
		// Token: 0x04005B46 RID: 23366
		LauncherReloadInfoAmmoIds,
		// Token: 0x04005B47 RID: 23367
		ArmorUpdateId,
		// Token: 0x04005B48 RID: 23368
		PoisonUpdateId,
		// Token: 0x04005B49 RID: 23369
		PoisonUpdateResource,
		// Token: 0x04005B4A RID: 23370
		InventoryOperationStatusError,
		// Token: 0x04005B4B RID: 23371
		DebugGroupStructName,
		// Token: 0x04005B4C RID: 23372
		DebugGroupStructEnemiesCountId,
		// Token: 0x04005B4D RID: 23373
		DebugBotStructName,
		// Token: 0x04005B4E RID: 23374
		DebugBotStructTarget,
		// Token: 0x04005B4F RID: 23375
		DebugBotStructProfileId,
		// Token: 0x04005B50 RID: 23376
		DebugBotStructNodeInfo,
		// Token: 0x04005B51 RID: 23377
		DebugBotStructNodeReasonInfo,
		// Token: 0x04005B52 RID: 23378
		DebugBotStructFightType,
		// Token: 0x04005B53 RID: 23379
		MedEffectItemId,
		// Token: 0x04005B54 RID: 23380
		StimulatorBuffsName,
		// Token: 0x04005B55 RID: 23381
		EInteractionTypeItemId,
		// Token: 0x04005B56 RID: 23382
		HandsChangePacketItemId,
		// Token: 0x04005B57 RID: 23383
		QuickReloadMagMagId,
		// Token: 0x04005B58 RID: 23384
		TacticalComboStatusId,
		// Token: 0x04005B59 RID: 23385
		SightModeStatusId,
		// Token: 0x04005B5A RID: 23386
		ReloadMagPacketMagId,
		// Token: 0x04005B5B RID: 23387
		ReloadBarrelsAmmoId,
		// Token: 0x04005B5C RID: 23388
		ReloadWithAmmoAmmoIds,
		// Token: 0x04005B5D RID: 23389
		SearchedStateKey,
		// Token: 0x04005B5E RID: 23390
		SearchableItemInfoId,
		// Token: 0x04005B5F RID: 23391
		SearchableGridInfoId,
		// Token: 0x04005B60 RID: 23392
		DebugZoneInfoStructZonesCount,
		// Token: 0x04005B61 RID: 23393
		DebugZoneInfoStructWildTypesCount,
		// Token: 0x04005B62 RID: 23394
		DebugZoneInfoStructZoneName,
		// Token: 0x04005B63 RID: 23395
		DebugZoneInfoStructBlockElement,
		// Token: 0x04005B64 RID: 23396
		DebugBotStructHandsAnim,
		// Token: 0x04005B65 RID: 23397
		DebugBotStructShotNameWeapon,
		// Token: 0x04005B66 RID: 23398
		const_196,
		// Token: 0x04005B67 RID: 23399
		const_197,
		// Token: 0x04005B68 RID: 23400
		DebugZoneInfoBlocksZones,
		// Token: 0x04005B69 RID: 23401
		ChamberFireIndex,
		// Token: 0x04005B6A RID: 23402
		Overheat,
		// Token: 0x04005B6B RID: 23403
		Halloween,
		// Token: 0x04005B6C RID: 23404
		CamoraIndex,
		// Token: 0x04005B6D RID: 23405
		Airplane,
		// Token: 0x04005B6E RID: 23406
		DevelopSynchronizableData,
		// Token: 0x04005B6F RID: 23407
		Airdrop,
		// Token: 0x04005B70 RID: 23408
		SyncPacketObjectId,
		// Token: 0x04005B71 RID: 23409
		GameWorldPacketSyncObjectsPacketsCount,
		// Token: 0x04005B72 RID: 23410
		ConditionValue1,
		// Token: 0x04005B73 RID: 23411
		ConditionValue2,
		// Token: 0x04005B74 RID: 23412
		WeaponOverlap,
		// Token: 0x04005B75 RID: 23413
		DataProvider,
		// Token: 0x04005B76 RID: 23414
		InteractWithBtr,
		// Token: 0x04005B77 RID: 23415
		InteractWithTripwire,
		// Token: 0x04005B78 RID: 23416
		DebugbotStructGroupId,
		// Token: 0x04005B79 RID: 23417
		DebugBotEnergy,
		// Token: 0x04005B7A RID: 23418
		DebugBotHydration
	}
}
