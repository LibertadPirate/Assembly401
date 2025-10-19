using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.Counters;
using EFT.InventoryLogic;

// Token: 0x0200166C RID: 5740
public abstract class SessionCounterTypesAbstractClass
{
	// Token: 0x0600B5F4 RID: 46580 RVA: 0x0051FCA0 File Offset: 0x0051DEA0
	public static SessionCountersClass.SessionCounterIdentifierValueClass GetCounter(string name)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass result;
		SessionCounterTypesAbstractClass.Dictionary_0.TryGetValue(name, out result);
		return result;
	}

	// Token: 0x0600B5F5 RID: 46581 RVA: 0x0051FCBC File Offset: 0x0051DEBC
	public static SessionCountersClass.SessionCounterIdentifierValueClass GetCounter(int hash)
	{
		SessionCountersClass.SessionCounterIdentifierValueClass result;
		SessionCounterTypesAbstractClass.Dictionary_1.TryGetValue(hash, out result);
		return result;
	}

	// Token: 0x0600B5F6 RID: 46582 RVA: 0x0051FCD8 File Offset: 0x0051DED8
	static SessionCounterTypesAbstractClass()
	{
		foreach (FieldInfo fieldInfo in typeof(SessionCounterTypesAbstractClass).GetFields(BindingFlags.Static | BindingFlags.Public))
		{
			SessionCountersClass.SessionCounterIdentifierValueClass sessionCounterIdentifierValueClass = fieldInfo.GetValue(null) as SessionCountersClass.SessionCounterIdentifierValueClass;
			if (sessionCounterIdentifierValueClass != null)
			{
				SessionCounterTypesAbstractClass.Dictionary_0[fieldInfo.Name] = sessionCounterIdentifierValueClass;
				SessionCounterTypesAbstractClass.Dictionary_1[sessionCounterIdentifierValueClass.GetHashCode()] = sessionCounterIdentifierValueClass;
			}
		}
	}

	// Token: 0x0600B5F7 RID: 46583 RVA: 0x001EFDE5 File Offset: 0x001EDFE5
	public static void Warmup()
	{
		RuntimeHelpers.RunClassConstructor(typeof(SessionCounterTypesAbstractClass).TypeHandle);
	}

	// Token: 0x040091FF RID: 37375
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpKillBase = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpKill,
		CounterTag.ExpKillBase
	});

	// Token: 0x04009200 RID: 37376
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpKillBodyPartBonus = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpKill,
		CounterTag.ExpKillBodyPartBonus
	});

	// Token: 0x04009201 RID: 37377
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpKillStreakBonus = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpKill,
		CounterTag.ExpKillStreakBonus
	});

	// Token: 0x04009202 RID: 37378
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpItemLooting = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpLooting,
		CounterTag.ExpItemLooting
	});

	// Token: 0x04009203 RID: 37379
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpDoorUnlocked = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpDoorUnlocked
	});

	// Token: 0x04009204 RID: 37380
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpDoorBreached = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpDoorBreached
	});

	// Token: 0x04009205 RID: 37381
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpDamage
	});

	// Token: 0x04009206 RID: 37382
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpHeal = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpHeal
	});

	// Token: 0x04009207 RID: 37383
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpEnergy = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpEnergy
	});

	// Token: 0x04009208 RID: 37384
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpHydration = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpHydration
	});

	// Token: 0x04009209 RID: 37385
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpExitStatus = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpExitStatus
	});

	// Token: 0x0400920A RID: 37386
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpTrigger = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpLooting,
		CounterTag.ExpTrigger
	});

	// Token: 0x0400920B RID: 37387
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpStationaryContainer = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpLooting,
		CounterTag.ExpStationaryContainer
	});

	// Token: 0x0400920C RID: 37388
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpExamine = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exp,
		CounterTag.ExpExamine
	});

	// Token: 0x0400920D RID: 37389
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Deaths = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Deaths
	});

	// Token: 0x0400920E RID: 37390
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Kills = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Kills
	});

	// Token: 0x0400920F RID: 37391
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledLevel0010 = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledLevel0010
	});

	// Token: 0x04009210 RID: 37392
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledLevel1030 = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledLevel1030
	});

	// Token: 0x04009211 RID: 37393
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledLevel3050 = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledLevel3050
	});

	// Token: 0x04009212 RID: 37394
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledLevel5070 = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledLevel5070
	});

	// Token: 0x04009213 RID: 37395
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledLevel7099 = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledLevel7099
	});

	// Token: 0x04009214 RID: 37396
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledLevel100 = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledLevel100
	});

	// Token: 0x04009215 RID: 37397
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledBear = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledBear
	});

	// Token: 0x04009216 RID: 37398
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledUsec = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledUsec
	});

	// Token: 0x04009217 RID: 37399
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledSavage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledSavage
	});

	// Token: 0x04009218 RID: 37400
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledPmc = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledPmc
	});

	// Token: 0x04009219 RID: 37401
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledBoss = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledBoss
	});

	// Token: 0x0400921A RID: 37402
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithKnife = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithKnife
	});

	// Token: 0x0400921B RID: 37403
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithPistol = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithPistol
	});

	// Token: 0x0400921C RID: 37404
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithSmg = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithSmg
	});

	// Token: 0x0400921D RID: 37405
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithShotgun = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithShotgun
	});

	// Token: 0x0400921E RID: 37406
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithAssaultRifle = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithAssaultRifle
	});

	// Token: 0x0400921F RID: 37407
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithAssaultCarbine = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithAssaultCarbine
	});

	// Token: 0x04009220 RID: 37408
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithGrenadeLauncher = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithGrenadeLauncher
	});

	// Token: 0x04009221 RID: 37409
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithMachineGun = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithMachineGun
	});

	// Token: 0x04009222 RID: 37410
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithMarksmanRifle = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithMarksmanRifle
	});

	// Token: 0x04009223 RID: 37411
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithSniperRifle = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithSniperRifle
	});

	// Token: 0x04009224 RID: 37412
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithSpecialWeapon = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithSpecialWeapon
	});

	// Token: 0x04009225 RID: 37413
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithThrowWeapon = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithThrowWeapon
	});

	// Token: 0x04009226 RID: 37414
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass KilledWithTripwires = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.KilledWithTripwires
	});

	// Token: 0x04009227 RID: 37415
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass HeadShots = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.HeadShots
	});

	// Token: 0x04009228 RID: 37416
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BloodLoss = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BloodLoss
	});

	// Token: 0x04009229 RID: 37417
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartsDestroyed = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.BodyPartsDestroyed
	});

	// Token: 0x0400922A RID: 37418
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Heal = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.Heal
	});

	// Token: 0x0400922B RID: 37419
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Fractures = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Fractures
	});

	// Token: 0x0400922C RID: 37420
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Contusions = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Contusions
	});

	// Token: 0x0400922D RID: 37421
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Dehydrations = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Dehydrations
	});

	// Token: 0x0400922E RID: 37422
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Exhaustions = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Exhaustions
	});

	// Token: 0x0400922F RID: 37423
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Medicines = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Medicines
	});

	// Token: 0x04009230 RID: 37424
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass UsedFoods = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.UsedFoods
	});

	// Token: 0x04009231 RID: 37425
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass UsedDrinks = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.UsedDrinks
	});

	// Token: 0x04009232 RID: 37426
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Pedometer = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Pedometer
	});

	// Token: 0x04009233 RID: 37427
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodiesLooted = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.BodiesLooted
	});

	// Token: 0x04009234 RID: 37428
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass SafeLooted = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.SafeLooted
	});

	// Token: 0x04009235 RID: 37429
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Triggers = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Triggers
	});

	// Token: 0x04009236 RID: 37430
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass LockableContainers = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.LockableContainers
	});

	// Token: 0x04009237 RID: 37431
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Weapons = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Weapons
	});

	// Token: 0x04009238 RID: 37432
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Ammunitions = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Ammunitions
	});

	// Token: 0x04009239 RID: 37433
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Mods = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Mods
	});

	// Token: 0x0400923A RID: 37434
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ThrowWeapons = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.ThrowWeapons
	});

	// Token: 0x0400923B RID: 37435
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass SpecialItems = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.SpecialItems
	});

	// Token: 0x0400923C RID: 37436
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass FoodDrinks = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.FoodDrinks
	});

	// Token: 0x0400923D RID: 37437
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Keys = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Keys
	});

	// Token: 0x0400923E RID: 37438
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BartItems = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.BartItems
	});

	// Token: 0x0400923F RID: 37439
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass MobContainers = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.MobContainers
	});

	// Token: 0x04009240 RID: 37440
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass Equipments = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Equipments
	});

	// Token: 0x04009241 RID: 37441
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass CauseBodyDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.CauseBodyDamage
	});

	// Token: 0x04009242 RID: 37442
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass CauseArmorDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.CauseArmorDamage
	});

	// Token: 0x04009243 RID: 37443
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass HitCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.HitCount
	});

	// Token: 0x04009244 RID: 37444
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass LongShots = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.LongShots
	});

	// Token: 0x04009245 RID: 37445
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass LongestShot = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.LongestShot
	});

	// Token: 0x04009246 RID: 37446
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass LongestKillShot = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.LongestKillShot
	});

	// Token: 0x04009247 RID: 37447
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass LongestKillShotOnBot = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.LongestKillShotOnBot
	});

	// Token: 0x04009248 RID: 37448
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass LongestKillStreak = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.LongestKillStreak
	});

	// Token: 0x04009249 RID: 37449
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpKill = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.ExpKill
	});

	// Token: 0x0400924A RID: 37450
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass ExpLooting = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.ExpLooting
	});

	// Token: 0x0400924B RID: 37451
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass MoneyRub = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Money,
		ECurrencyType.RUB
	});

	// Token: 0x0400924C RID: 37452
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass MoneyEur = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Money,
		ECurrencyType.EUR
	});

	// Token: 0x0400924D RID: 37453
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass MoneyUsd = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.Money,
		ECurrencyType.USD
	});

	// Token: 0x0400924E RID: 37454
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass AmmoUsed = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.AmmoUsed
	});

	// Token: 0x0400924F RID: 37455
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass AmmoReached = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.AmmoReached
	});

	// Token: 0x04009250 RID: 37456
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass TriggersVisited = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.TriggerVisited
	});

	// Token: 0x04009251 RID: 37457
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartHeadDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.Head
	});

	// Token: 0x04009252 RID: 37458
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartChestDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.Chest
	});

	// Token: 0x04009253 RID: 37459
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartStomachDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.Stomach
	});

	// Token: 0x04009254 RID: 37460
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartLeftArmDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.LeftArm
	});

	// Token: 0x04009255 RID: 37461
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartRightArmDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.RightArm
	});

	// Token: 0x04009256 RID: 37462
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartLeftLegDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.LeftLeg
	});

	// Token: 0x04009257 RID: 37463
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass BodyPartRightLegDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.BodyPartDamage,
		EBodyPart.RightLeg
	});

	// Token: 0x04009258 RID: 37464
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass CombatDamage = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.CombatDamage
	});

	// Token: 0x04009259 RID: 37465
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyTotalCompleteCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyTotalCompleteCount
	});

	// Token: 0x0400925A RID: 37466
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyVeryEasyCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyVeryEasyCount
	});

	// Token: 0x0400925B RID: 37467
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyEasyCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyEasyCount
	});

	// Token: 0x0400925C RID: 37468
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyMediumCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyMediumCount
	});

	// Token: 0x0400925D RID: 37469
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyHardCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyHardCount
	});

	// Token: 0x0400925E RID: 37470
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyVeryHardCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyVeryHardCount
	});

	// Token: 0x0400925F RID: 37471
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyAvgCompletionTimeDay = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyAvgCompletionTimeDay
	});

	// Token: 0x04009260 RID: 37472
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyAvgCompletionTimeWeek = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Float, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyAvgCompletionTimeWeek
	});

	// Token: 0x04009261 RID: 37473
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyMaxCompleteStreak = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyMaxCompleteStreak
	});

	// Token: 0x04009262 RID: 37474
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyCurrentCompleteStreak = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyCurrentCompleteStreak
	});

	// Token: 0x04009263 RID: 37475
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyFavoriteQuestType = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Undefined, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.QuestTypes
	});

	// Token: 0x04009264 RID: 37476
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyTotalFailCount = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyTotalFailCount
	});

	// Token: 0x04009265 RID: 37477
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyMaxFailStreak = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyMaxFailStreak
	});

	// Token: 0x04009266 RID: 37478
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyMoneyEarned = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyMoneyEarned
	});

	// Token: 0x04009267 RID: 37479
	public static readonly SessionCountersClass.SessionCounterIdentifierValueClass DailyExpEarned = new SessionCountersClass.SessionCounterIdentifierValueClass(CounterValueType.Long, new object[]
	{
		CounterTag.RepeatableQuest,
		CounterTag.DailyExpEarned
	});

	// Token: 0x04009268 RID: 37480
	public static readonly List<SessionCountersClass.SessionCounterIdentifierValueClass> SessionToOverallCounters = new List<SessionCountersClass.SessionCounterIdentifierValueClass>
	{
		SessionCounterTypesAbstractClass.ExpHeal,
		SessionCounterTypesAbstractClass.ExpExitStatus,
		SessionCounterTypesAbstractClass.Kills,
		SessionCounterTypesAbstractClass.Deaths,
		SessionCounterTypesAbstractClass.KilledLevel0010,
		SessionCounterTypesAbstractClass.KilledLevel1030,
		SessionCounterTypesAbstractClass.KilledLevel3050,
		SessionCounterTypesAbstractClass.KilledLevel5070,
		SessionCounterTypesAbstractClass.KilledLevel7099,
		SessionCounterTypesAbstractClass.KilledLevel100,
		SessionCounterTypesAbstractClass.KilledBear,
		SessionCounterTypesAbstractClass.KilledUsec,
		SessionCounterTypesAbstractClass.KilledSavage,
		SessionCounterTypesAbstractClass.KilledPmc,
		SessionCounterTypesAbstractClass.KilledBoss,
		SessionCounterTypesAbstractClass.KilledWithKnife,
		SessionCounterTypesAbstractClass.KilledWithPistol,
		SessionCounterTypesAbstractClass.KilledWithSmg,
		SessionCounterTypesAbstractClass.KilledWithShotgun,
		SessionCounterTypesAbstractClass.KilledWithAssaultRifle,
		SessionCounterTypesAbstractClass.KilledWithAssaultCarbine,
		SessionCounterTypesAbstractClass.KilledWithGrenadeLauncher,
		SessionCounterTypesAbstractClass.KilledWithMachineGun,
		SessionCounterTypesAbstractClass.KilledWithMarksmanRifle,
		SessionCounterTypesAbstractClass.KilledWithSniperRifle,
		SessionCounterTypesAbstractClass.KilledWithSpecialWeapon,
		SessionCounterTypesAbstractClass.KilledWithThrowWeapon,
		SessionCounterTypesAbstractClass.KilledWithTripwires,
		SessionCounterTypesAbstractClass.BodyPartHeadDamage,
		SessionCounterTypesAbstractClass.BodyPartChestDamage,
		SessionCounterTypesAbstractClass.BodyPartStomachDamage,
		SessionCounterTypesAbstractClass.BodyPartLeftArmDamage,
		SessionCounterTypesAbstractClass.BodyPartRightArmDamage,
		SessionCounterTypesAbstractClass.BodyPartLeftLegDamage,
		SessionCounterTypesAbstractClass.BodyPartRightLegDamage,
		SessionCounterTypesAbstractClass.HeadShots,
		SessionCounterTypesAbstractClass.BloodLoss,
		SessionCounterTypesAbstractClass.BodyPartsDestroyed,
		SessionCounterTypesAbstractClass.Heal,
		SessionCounterTypesAbstractClass.Fractures,
		SessionCounterTypesAbstractClass.Contusions,
		SessionCounterTypesAbstractClass.Dehydrations,
		SessionCounterTypesAbstractClass.Exhaustions,
		SessionCounterTypesAbstractClass.Medicines,
		SessionCounterTypesAbstractClass.UsedFoods,
		SessionCounterTypesAbstractClass.UsedDrinks,
		SessionCounterTypesAbstractClass.Pedometer,
		SessionCounterTypesAbstractClass.BodiesLooted,
		SessionCounterTypesAbstractClass.SafeLooted,
		SessionCounterTypesAbstractClass.Triggers,
		SessionCounterTypesAbstractClass.LockableContainers,
		SessionCounterTypesAbstractClass.Weapons,
		SessionCounterTypesAbstractClass.Ammunitions,
		SessionCounterTypesAbstractClass.Mods,
		SessionCounterTypesAbstractClass.ThrowWeapons,
		SessionCounterTypesAbstractClass.SpecialItems,
		SessionCounterTypesAbstractClass.FoodDrinks,
		SessionCounterTypesAbstractClass.Keys,
		SessionCounterTypesAbstractClass.BartItems,
		SessionCounterTypesAbstractClass.MobContainers,
		SessionCounterTypesAbstractClass.Equipments,
		SessionCounterTypesAbstractClass.CauseBodyDamage,
		SessionCounterTypesAbstractClass.CauseArmorDamage,
		SessionCounterTypesAbstractClass.HitCount,
		SessionCounterTypesAbstractClass.LongShots,
		SessionCounterTypesAbstractClass.LongestShot,
		SessionCounterTypesAbstractClass.LongestKillShot,
		SessionCounterTypesAbstractClass.LongestKillShotOnBot,
		SessionCounterTypesAbstractClass.LongestKillStreak,
		SessionCounterTypesAbstractClass.ExpKill,
		SessionCounterTypesAbstractClass.ExpLooting,
		SessionCounterTypesAbstractClass.MoneyRub,
		SessionCounterTypesAbstractClass.MoneyEur,
		SessionCounterTypesAbstractClass.MoneyUsd,
		SessionCounterTypesAbstractClass.AmmoUsed,
		SessionCounterTypesAbstractClass.AmmoReached,
		SessionCounterTypesAbstractClass.TriggersVisited,
		SessionCounterTypesAbstractClass.CombatDamage
	};

	// Token: 0x04009269 RID: 37481
	public static readonly List<SessionCountersClass.SessionCounterIdentifierValueClass> SessionToOverallMaxCounters = new List<SessionCountersClass.SessionCounterIdentifierValueClass>
	{
		SessionCounterTypesAbstractClass.LongestShot,
		SessionCounterTypesAbstractClass.LongestKillShot,
		SessionCounterTypesAbstractClass.LongestKillShotOnBot,
		SessionCounterTypesAbstractClass.LongestKillStreak
	};

	// Token: 0x0400926A RID: 37482
	public static readonly List<SessionCountersClass.SessionCounterIdentifierValueClass> SessionToOverallMinCounters = new List<SessionCountersClass.SessionCounterIdentifierValueClass>();

	// Token: 0x0400926B RID: 37483
	[NonSerialized]
	public static Dictionary<string, SessionCountersClass.SessionCounterIdentifierValueClass> Dictionary_0 = new Dictionary<string, SessionCountersClass.SessionCounterIdentifierValueClass>();

	// Token: 0x0400926C RID: 37484
	[NonSerialized]
	public static Dictionary<int, SessionCountersClass.SessionCounterIdentifierValueClass> Dictionary_1 = new Dictionary<int, SessionCountersClass.SessionCounterIdentifierValueClass>();
}
