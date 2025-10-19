using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using EFT.InventoryLogic;
using JsonType;
using UnityEngine;

// Token: 0x0200193D RID: 6461
public class AmmoItemClass : StackableItemItemClass
{
	// Token: 0x1700209C RID: 8348
	// (get) Token: 0x0600C899 RID: 51353 RVA: 0x001FC5C0 File Offset: 0x001FA7C0
	public override bool ImportantForCheckSpawnedInSession
	{
		get
		{
			return false;
		}
	}

	// Token: 0x1700209D RID: 8349
	// (get) Token: 0x0600C89A RID: 51354 RVA: 0x001FC5C3 File Offset: 0x001FA7C3
	// (set) Token: 0x0600C89B RID: 51355 RVA: 0x001FC5C6 File Offset: 0x001FA7C6
	public override bool SpawnedInSession
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	// Token: 0x1700209E RID: 8350
	// (get) Token: 0x0600C89C RID: 51356 RVA: 0x001FC5C8 File Offset: 0x001FA7C8
	public string Caliber
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().Caliber.Replace("Caliber", string.Empty);
		}
	}

	// Token: 0x1700209F RID: 8351
	// (get) Token: 0x0600C89D RID: 51357 RVA: 0x001FC5E4 File Offset: 0x001FA7E4
	public float GetBulletSpeed
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().InitialSpeed;
		}
	}

	// Token: 0x170020A0 RID: 8352
	// (get) Token: 0x0600C89E RID: 51358 RVA: 0x001FC5F1 File Offset: 0x001FA7F1
	public float DurabilityBurnModificator
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().DurabilityBurnModificator;
		}
	}

	// Token: 0x170020A1 RID: 8353
	// (get) Token: 0x0600C89F RID: 51359 RVA: 0x001FC5FE File Offset: 0x001FA7FE
	public float HeatFactor
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().HeatFactor;
		}
	}

	// Token: 0x170020A2 RID: 8354
	// (get) Token: 0x0600C8A0 RID: 51360 RVA: 0x001FC60B File Offset: 0x001FA80B
	public float BulletMassGram
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().BulletMassGram;
		}
	}

	// Token: 0x170020A3 RID: 8355
	// (get) Token: 0x0600C8A1 RID: 51361 RVA: 0x001FC618 File Offset: 0x001FA818
	public float BulletDiameterMilimeters
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().BulletDiameterMilimeters;
		}
	}

	// Token: 0x170020A4 RID: 8356
	// (get) Token: 0x0600C8A2 RID: 51362 RVA: 0x001FC625 File Offset: 0x001FA825
	public AmmoTemplate AmmoTemplate
	{
		get
		{
			return this.Template as AmmoTemplate;
		}
	}

	// Token: 0x170020A5 RID: 8357
	// (get) Token: 0x0600C8A3 RID: 51363 RVA: 0x001FC632 File Offset: 0x001FA832
	public override IEnumerable<EItemInfoButton> ItemInteractionButtons
	{
		get
		{
			return base.ItemInteractionButtons.Append(EItemInfoButton.ApplyMagPreset);
		}
	}

	// Token: 0x0600C8A4 RID: 51364 RVA: 0x001FC641 File Offset: 0x001FA841
	public AmmoItemClass(string id, AmmoTemplate template) : base(id, template)
	{
		this.Attributes = template.GetCachedReadonlyQualities();
		this.SonicType = template.GetCachedSonicType();
	}

	// Token: 0x170020A6 RID: 8358
	// (get) Token: 0x0600C8A5 RID: 51365 RVA: 0x001FC66A File Offset: 0x001FA86A
	public float AmmoFactor
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().AmmoFactor;
		}
	}

	// Token: 0x170020A7 RID: 8359
	// (get) Token: 0x0600C8A6 RID: 51366 RVA: 0x001FC677 File Offset: 0x001FA877
	public string ammoType
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoType;
		}
	}

	// Token: 0x170020A8 RID: 8360
	// (get) Token: 0x0600C8A7 RID: 51367 RVA: 0x001FC684 File Offset: 0x001FA884
	public int Damage
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().Damage;
		}
	}

	// Token: 0x170020A9 RID: 8361
	// (get) Token: 0x0600C8A8 RID: 51368 RVA: 0x001FC691 File Offset: 0x001FA891
	public int ammoAccr
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoAccr;
		}
	}

	// Token: 0x170020AA RID: 8362
	// (get) Token: 0x0600C8A9 RID: 51369 RVA: 0x001FC69E File Offset: 0x001FA89E
	public int ammoRec
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoRec;
		}
	}

	// Token: 0x170020AB RID: 8363
	// (get) Token: 0x0600C8AA RID: 51370 RVA: 0x001FC6AB File Offset: 0x001FA8AB
	public int ArmorDamage
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ArmorDamage;
		}
	}

	// Token: 0x170020AC RID: 8364
	// (get) Token: 0x0600C8AB RID: 51371 RVA: 0x001FC6B8 File Offset: 0x001FA8B8
	public float ArmorDamagePortion
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ArmorDamagePortion;
		}
	}

	// Token: 0x170020AD RID: 8365
	// (get) Token: 0x0600C8AC RID: 51372 RVA: 0x001FC6C5 File Offset: 0x001FA8C5
	public int ammoDist
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoDist;
		}
	}

	// Token: 0x170020AE RID: 8366
	// (get) Token: 0x0600C8AD RID: 51373 RVA: 0x001FC6D2 File Offset: 0x001FA8D2
	public int buckshotBullets
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().buckshotBullets;
		}
	}

	// Token: 0x170020AF RID: 8367
	// (get) Token: 0x0600C8AE RID: 51374 RVA: 0x001FC6DF File Offset: 0x001FA8DF
	public int PenetrationPower
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().PenetrationPower;
		}
	}

	// Token: 0x170020B0 RID: 8368
	// (get) Token: 0x0600C8AF RID: 51375 RVA: 0x001FC6EC File Offset: 0x001FA8EC
	public float PenetrationPowerDiviation
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().PenetrationPowerDiviation;
		}
	}

	// Token: 0x170020B1 RID: 8369
	// (get) Token: 0x0600C8B0 RID: 51376 RVA: 0x001FC6F9 File Offset: 0x001FA8F9
	public int ammoHear
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoHear;
		}
	}

	// Token: 0x170020B2 RID: 8370
	// (get) Token: 0x0600C8B1 RID: 51377 RVA: 0x001FC706 File Offset: 0x001FA906
	public string ammoSfx
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoSfx;
		}
	}

	// Token: 0x170020B3 RID: 8371
	// (get) Token: 0x0600C8B2 RID: 51378 RVA: 0x001FC713 File Offset: 0x001FA913
	public float MisfireChance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().MisfireChance;
		}
	}

	// Token: 0x170020B4 RID: 8372
	// (get) Token: 0x0600C8B3 RID: 51379 RVA: 0x001FC720 File Offset: 0x001FA920
	public int MinFragmentsCount
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().MinFragmentsCount;
		}
	}

	// Token: 0x170020B5 RID: 8373
	// (get) Token: 0x0600C8B4 RID: 51380 RVA: 0x001FC72D File Offset: 0x001FA92D
	public int MaxFragmentsCount
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().MaxFragmentsCount;
		}
	}

	// Token: 0x170020B6 RID: 8374
	// (get) Token: 0x0600C8B5 RID: 51381 RVA: 0x001FC73A File Offset: 0x001FA93A
	public int ammoShiftChance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ammoShiftChance;
		}
	}

	// Token: 0x170020B7 RID: 8375
	// (get) Token: 0x0600C8B6 RID: 51382 RVA: 0x001FC747 File Offset: 0x001FA947
	public string casingName
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().casingName;
		}
	}

	// Token: 0x170020B8 RID: 8376
	// (get) Token: 0x0600C8B7 RID: 51383 RVA: 0x001FC754 File Offset: 0x001FA954
	public float casingEjectPower
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().casingEjectPower;
		}
	}

	// Token: 0x170020B9 RID: 8377
	// (get) Token: 0x0600C8B8 RID: 51384 RVA: 0x001FC761 File Offset: 0x001FA961
	public float casingMass
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().casingMass;
		}
	}

	// Token: 0x170020BA RID: 8378
	// (get) Token: 0x0600C8B9 RID: 51385 RVA: 0x001FC76E File Offset: 0x001FA96E
	public string casingSounds
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().casingSounds;
		}
	}

	// Token: 0x170020BB RID: 8379
	// (get) Token: 0x0600C8BA RID: 51386 RVA: 0x001FC77B File Offset: 0x001FA97B
	public int ProjectileCount
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ProjectileCount;
		}
	}

	// Token: 0x170020BC RID: 8380
	// (get) Token: 0x0600C8BB RID: 51387 RVA: 0x001FC788 File Offset: 0x001FA988
	public float InitialSpeed
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().InitialSpeed;
		}
	}

	// Token: 0x170020BD RID: 8381
	// (get) Token: 0x0600C8BC RID: 51388 RVA: 0x001FC795 File Offset: 0x001FA995
	public float PenetrationDamageMod
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().PenetrationDamageMod;
		}
	}

	// Token: 0x170020BE RID: 8382
	// (get) Token: 0x0600C8BD RID: 51389 RVA: 0x001FC7A2 File Offset: 0x001FA9A2
	public float PenetrationChanceObstacle
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().PenetrationChanceObstacle;
		}
	}

	// Token: 0x170020BF RID: 8383
	// (get) Token: 0x0600C8BE RID: 51390 RVA: 0x001FC7AF File Offset: 0x001FA9AF
	public float RicochetChance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().RicochetChance;
		}
	}

	// Token: 0x170020C0 RID: 8384
	// (get) Token: 0x0600C8BF RID: 51391 RVA: 0x001FC7BC File Offset: 0x001FA9BC
	public float FragmentationChance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().FragmentationChance;
		}
	}

	// Token: 0x170020C1 RID: 8385
	// (get) Token: 0x0600C8C0 RID: 51392 RVA: 0x001FC7C9 File Offset: 0x001FA9C9
	public float BallisticCoeficient
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().BallisticCoeficient;
		}
	}

	// Token: 0x170020C2 RID: 8386
	// (get) Token: 0x0600C8C1 RID: 51393 RVA: 0x001FC7D6 File Offset: 0x001FA9D6
	public bool Tracer
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().Tracer;
		}
	}

	// Token: 0x170020C3 RID: 8387
	// (get) Token: 0x0600C8C2 RID: 51394 RVA: 0x001FC7E3 File Offset: 0x001FA9E3
	public TaxonomyColor TracerColor
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().TracerColor;
		}
	}

	// Token: 0x170020C4 RID: 8388
	// (get) Token: 0x0600C8C3 RID: 51395 RVA: 0x001FC7F0 File Offset: 0x001FA9F0
	public float TracerDistance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().TracerDistance;
		}
	}

	// Token: 0x170020C5 RID: 8389
	// (get) Token: 0x0600C8C4 RID: 51396 RVA: 0x001FC7FD File Offset: 0x001FA9FD
	public float StaminaBurnRate
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().StaminaBurnPerDamage;
		}
	}

	// Token: 0x170020C6 RID: 8390
	// (get) Token: 0x0600C8C5 RID: 51397 RVA: 0x001FC80A File Offset: 0x001FAA0A
	public float HeavyBleedingDelta
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().HeavyBleedingDelta;
		}
	}

	// Token: 0x170020C7 RID: 8391
	// (get) Token: 0x0600C8C6 RID: 51398 RVA: 0x001FC817 File Offset: 0x001FAA17
	public float LightBleedingDelta
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().LightBleedingDelta;
		}
	}

	// Token: 0x170020C8 RID: 8392
	// (get) Token: 0x0600C8C7 RID: 51399 RVA: 0x001FC824 File Offset: 0x001FAA24
	public bool ShowBullet
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().ShowBullet;
		}
	}

	// Token: 0x170020C9 RID: 8393
	// (get) Token: 0x0600C8C8 RID: 51400 RVA: 0x001FC831 File Offset: 0x001FAA31
	public float AmmoLifeTimeSec
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().AmmoLifeTimeSec;
		}
	}

	// Token: 0x170020CA RID: 8394
	// (get) Token: 0x0600C8C9 RID: 51401 RVA: 0x001FC83E File Offset: 0x001FAA3E
	public float MalfMisfireChance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().MalfMisfireChance;
		}
	}

	// Token: 0x170020CB RID: 8395
	// (get) Token: 0x0600C8CA RID: 51402 RVA: 0x001FC84B File Offset: 0x001FAA4B
	public float MalfFeedChance
	{
		get
		{
			return base.GetTemplate<AmmoTemplate>().MalfFeedChance;
		}
	}

	// Token: 0x0600C8CB RID: 51403 RVA: 0x00553E8C File Offset: 0x0055208C
	public static GStruct154<GInterface433> ApplyToAmmo(Item from, Item to, int count, TraderControllerClass itemController, bool simulate)
	{
		int count2 = Mathf.Min(new int[]
		{
			from.StackMaxSize,
			from.StackObjectsCount,
			to.StackMaxSize - to.StackObjectsCount,
			count
		});
		GStruct154<GClass3425> gstruct = InteractionsHandlerClass.TransferMaxStackCount(from, to, count2, itemController, true);
		if (gstruct.Failed)
		{
			return gstruct.Error;
		}
		if (gstruct.Value.Count == 0)
		{
			return new GClass1522("Nothing to tranfer");
		}
		if (from.StackObjectsCount == gstruct.Value.Count)
		{
			return InteractionsHandlerClass.Merge(from, to, itemController, simulate).Cast<GClass3417, GInterface433>();
		}
		if (!simulate)
		{
			gstruct.Value.Execute();
		}
		return gstruct.Cast<GClass3425, GInterface433>();
	}

	// Token: 0x0600C8CC RID: 51404 RVA: 0x00553F44 File Offset: 0x00552144
	public static GStruct154<GInterface433> ApplyToAddress(Item from, ItemAddress toLocation, int count, TraderControllerClass itemController, bool simulate)
	{
		int num = Mathf.Min(new int[]
		{
			from.StackMaxSize,
			from.StackObjectsCount,
			count
		});
		if (num == from.StackObjectsCount)
		{
			return InteractionsHandlerClass.Move(from, toLocation, itemController, simulate).Cast<GClass3411, GInterface433>();
		}
		return InteractionsHandlerClass.SplitMax(from, num, toLocation, itemController, itemController, simulate).Cast<GClass3424, GInterface433>();
	}

	// Token: 0x0600C8CD RID: 51405 RVA: 0x001FC858 File Offset: 0x001FAA58
	public AmmoItemClass Clone(string id)
	{
		return new AmmoItemClass(id, (AmmoTemplate)this.Template)
		{
			IsUsed = this.IsUsed
		};
	}

	// Token: 0x04009D55 RID: 40277
	public float buckshotDispersion;

	// Token: 0x04009D56 RID: 40278
	public SonicBulletSoundPlayer.SonicType SonicType = SonicBulletSoundPlayer.SonicType.Sonic545;

	// Token: 0x04009D57 RID: 40279
	[DefaultValue(false)]
	[GAttribute25]
	public bool IsUsed;
}
