using System;

namespace EFT.Counters
{
	// Token: 0x0200166A RID: 5738
	public enum CounterTag
	{
		// Token: 0x04009183 RID: 37251
		LootItem,
		// Token: 0x04009184 RID: 37252
		HeadShots,
		// Token: 0x04009185 RID: 37253
		BloodLoss,
		// Token: 0x04009186 RID: 37254
		BodyPartsDestroyed,
		// Token: 0x04009187 RID: 37255
		BodyPartDamage,
		// Token: 0x04009188 RID: 37256
		Heal,
		// Token: 0x04009189 RID: 37257
		Fractures,
		// Token: 0x0400918A RID: 37258
		Contusions,
		// Token: 0x0400918B RID: 37259
		Dehydrations,
		// Token: 0x0400918C RID: 37260
		Exhaustions,
		// Token: 0x0400918D RID: 37261
		Medicines,
		// Token: 0x0400918E RID: 37262
		UsedFoods,
		// Token: 0x0400918F RID: 37263
		UsedDrinks,
		// Token: 0x04009190 RID: 37264
		TriggerVisited,
		// Token: 0x04009191 RID: 37265
		Triggers,
		// Token: 0x04009192 RID: 37266
		Pedometer,
		// Token: 0x04009193 RID: 37267
		Money,
		// Token: 0x04009194 RID: 37268
		BodiesLooted,
		// Token: 0x04009195 RID: 37269
		SafeLooted,
		// Token: 0x04009196 RID: 37270
		LockableContainers,
		// Token: 0x04009197 RID: 37271
		Weapons,
		// Token: 0x04009198 RID: 37272
		Ammunitions,
		// Token: 0x04009199 RID: 37273
		Mods,
		// Token: 0x0400919A RID: 37274
		ThrowWeapons,
		// Token: 0x0400919B RID: 37275
		SpecialItems,
		// Token: 0x0400919C RID: 37276
		FoodDrinks,
		// Token: 0x0400919D RID: 37277
		Keys,
		// Token: 0x0400919E RID: 37278
		BartItems,
		// Token: 0x0400919F RID: 37279
		MobContainers,
		// Token: 0x040091A0 RID: 37280
		Equipments,
		// Token: 0x040091A1 RID: 37281
		CauseBodyDamage,
		// Token: 0x040091A2 RID: 37282
		CauseArmorDamage,
		// Token: 0x040091A3 RID: 37283
		HitCount,
		// Token: 0x040091A4 RID: 37284
		LongShots,
		// Token: 0x040091A5 RID: 37285
		LongestShot,
		// Token: 0x040091A6 RID: 37286
		LongestKillShot,
		// Token: 0x040091A7 RID: 37287
		LongestKillShotOnBot,
		// Token: 0x040091A8 RID: 37288
		CurrentWinStreak,
		// Token: 0x040091A9 RID: 37289
		LongestWinStreak,
		// Token: 0x040091AA RID: 37290
		Sessions,
		// Token: 0x040091AB RID: 37291
		ExitStatus,
		// Token: 0x040091AC RID: 37292
		Pmc,
		// Token: 0x040091AD RID: 37293
		Scav,
		// Token: 0x040091AE RID: 37294
		LifeTime,
		// Token: 0x040091AF RID: 37295
		AmmoUsed,
		// Token: 0x040091B0 RID: 37296
		AmmoReached,
		// Token: 0x040091B1 RID: 37297
		Deaths,
		// Token: 0x040091B2 RID: 37298
		KilledLevel0010,
		// Token: 0x040091B3 RID: 37299
		KilledLevel1030,
		// Token: 0x040091B4 RID: 37300
		KilledLevel3050,
		// Token: 0x040091B5 RID: 37301
		KilledLevel5070,
		// Token: 0x040091B6 RID: 37302
		KilledLevel7099,
		// Token: 0x040091B7 RID: 37303
		KilledLevel100,
		// Token: 0x040091B8 RID: 37304
		KilledBear,
		// Token: 0x040091B9 RID: 37305
		KilledUsec,
		// Token: 0x040091BA RID: 37306
		KilledSavage,
		// Token: 0x040091BB RID: 37307
		KilledPmc,
		// Token: 0x040091BC RID: 37308
		KilledBoss,
		// Token: 0x040091BD RID: 37309
		LongestKillStreak,
		// Token: 0x040091BE RID: 37310
		KilledWithKnife,
		// Token: 0x040091BF RID: 37311
		KilledWithPistol,
		// Token: 0x040091C0 RID: 37312
		KilledWithSmg,
		// Token: 0x040091C1 RID: 37313
		KilledWithShotgun,
		// Token: 0x040091C2 RID: 37314
		KilledWithAssaultRifle,
		// Token: 0x040091C3 RID: 37315
		KilledWithAssaultCarbine,
		// Token: 0x040091C4 RID: 37316
		KilledWithGrenadeLauncher,
		// Token: 0x040091C5 RID: 37317
		KilledWithMachineGun,
		// Token: 0x040091C6 RID: 37318
		KilledWithMarksmanRifle,
		// Token: 0x040091C7 RID: 37319
		KilledWithSniperRifle,
		// Token: 0x040091C8 RID: 37320
		KilledWithSpecialWeapon,
		// Token: 0x040091C9 RID: 37321
		KilledWithThrowWeapon,
		// Token: 0x040091CA RID: 37322
		KilledWithTripwires,
		// Token: 0x040091CB RID: 37323
		KilledWithTemplate,
		// Token: 0x040091CC RID: 37324
		KilledBossName,
		// Token: 0x040091CD RID: 37325
		RSPShoot,
		// Token: 0x040091CE RID: 37326
		Kills,
		// Token: 0x040091CF RID: 37327
		Exp,
		// Token: 0x040091D0 RID: 37328
		ExpKill,
		// Token: 0x040091D1 RID: 37329
		ExpLooting,
		// Token: 0x040091D2 RID: 37330
		ExpKillBase,
		// Token: 0x040091D3 RID: 37331
		ExpKillBodyPartBonus,
		// Token: 0x040091D4 RID: 37332
		ExpKillStreakBonus,
		// Token: 0x040091D5 RID: 37333
		ExpDamage,
		// Token: 0x040091D6 RID: 37334
		ExpItemLooting,
		// Token: 0x040091D7 RID: 37335
		ExpContainerLooting,
		// Token: 0x040091D8 RID: 37336
		ExpDoorUnlocked,
		// Token: 0x040091D9 RID: 37337
		ExpDoorBreached,
		// Token: 0x040091DA RID: 37338
		ExpHeal,
		// Token: 0x040091DB RID: 37339
		ExpEnergy,
		// Token: 0x040091DC RID: 37340
		ExpHydration,
		// Token: 0x040091DD RID: 37341
		ExpExitStatus,
		// Token: 0x040091DE RID: 37342
		ExpTrigger,
		// Token: 0x040091DF RID: 37343
		ExpStationaryContainer,
		// Token: 0x040091E0 RID: 37344
		ExpExamine,
		// Token: 0x040091E1 RID: 37345
		FenceStanding,
		// Token: 0x040091E2 RID: 37346
		CombatDamage,
		// Token: 0x040091E3 RID: 37347
		UsecRaidRemainKills,
		// Token: 0x040091E4 RID: 37348
		RepeatableQuest,
		// Token: 0x040091E5 RID: 37349
		DailyTotalCompleteCount,
		// Token: 0x040091E6 RID: 37350
		DailyVeryEasyCount,
		// Token: 0x040091E7 RID: 37351
		DailyEasyCount,
		// Token: 0x040091E8 RID: 37352
		DailyMediumCount,
		// Token: 0x040091E9 RID: 37353
		DailyHardCount,
		// Token: 0x040091EA RID: 37354
		DailyVeryHardCount,
		// Token: 0x040091EB RID: 37355
		DailyAvgCompletionTimeDay,
		// Token: 0x040091EC RID: 37356
		DailyAvgCompletionTimeWeek,
		// Token: 0x040091ED RID: 37357
		DailyMaxCompleteStreak,
		// Token: 0x040091EE RID: 37358
		DailyCurrentCompleteStreak,
		// Token: 0x040091EF RID: 37359
		QuestTypes,
		// Token: 0x040091F0 RID: 37360
		DailyTotalFailCount,
		// Token: 0x040091F1 RID: 37361
		DailyMaxFailStreak,
		// Token: 0x040091F2 RID: 37362
		DailyMoneyEarned,
		// Token: 0x040091F3 RID: 37363
		DailyExpEarned,
		// Token: 0x040091F4 RID: 37364
		ShootingRangePoints,
		// Token: 0x040091F5 RID: 37365
		KilledCasualSavage,
		// Token: 0x040091F6 RID: 37366
		KilledTeammate
	}
}
