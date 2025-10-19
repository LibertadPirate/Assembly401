using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using JsonType;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x0200193C RID: 6460
	public class AmmoTemplate : StackableItemTemplateClass, GInterface386, IItemTemplate
	{
		// Token: 0x1700208D RID: 8333
		// (get) Token: 0x0600C870 RID: 51312 RVA: 0x001FC368 File Offset: 0x001FA568
		public float AmmoFactor
		{
			get
			{
				if (this.ammoAccr <= 0)
				{
					return (100f + (float)Mathf.Abs(this.ammoAccr)) / 100f;
				}
				return 100f / (float)(100 + this.ammoAccr);
			}
		}

		// Token: 0x1700208E RID: 8334
		// (get) Token: 0x0600C871 RID: 51313 RVA: 0x001FC39C File Offset: 0x001FA59C
		public float ArmorDamagePortion
		{
			get
			{
				return (float)this.ArmorDamage / 100f;
			}
		}

		// Token: 0x1700208F RID: 8335
		// (get) Token: 0x0600C872 RID: 51314 RVA: 0x001FC3AB File Offset: 0x001FA5AB
		public float FuzeArmTimeSec
		{
			get
			{
				return this.FuzeArmTimeSec;
			}
		}

		// Token: 0x17002090 RID: 8336
		// (get) Token: 0x0600C873 RID: 51315 RVA: 0x001FC3B3 File Offset: 0x001FA5B3
		public float MinExplosionDistance
		{
			get
			{
				return this.MinExplosionDistance;
			}
		}

		// Token: 0x17002091 RID: 8337
		// (get) Token: 0x0600C874 RID: 51316 RVA: 0x001FC3BB File Offset: 0x001FA5BB
		public float MaxExplosionDistance
		{
			get
			{
				return this.MaxExplosionDistance;
			}
		}

		// Token: 0x17002092 RID: 8338
		// (get) Token: 0x0600C875 RID: 51317 RVA: 0x001FC3C3 File Offset: 0x001FA5C3
		public int FragmentsCount
		{
			get
			{
				return this.FragmentsCount;
			}
		}

		// Token: 0x17002093 RID: 8339
		// (get) Token: 0x0600C876 RID: 51318 RVA: 0x001FC3CB File Offset: 0x001FA5CB
		public string FragmentType
		{
			get
			{
				return this.FragmentType;
			}
		}

		// Token: 0x17002094 RID: 8340
		// (get) Token: 0x0600C877 RID: 51319 RVA: 0x001FC3D3 File Offset: 0x001FA5D3
		public string ExplosionType
		{
			get
			{
				return this.ExplosionType;
			}
		}

		// Token: 0x17002095 RID: 8341
		// (get) Token: 0x0600C878 RID: 51320 RVA: 0x001FC3DB File Offset: 0x001FA5DB
		public float ExplosionStrength
		{
			get
			{
				return this.ExplosionStrength;
			}
		}

		// Token: 0x17002096 RID: 8342
		// (get) Token: 0x0600C879 RID: 51321 RVA: 0x001FC3E3 File Offset: 0x001FA5E3
		public bool ShowHitEffectOnExplode
		{
			get
			{
				return this.ShowHitEffectOnExplode;
			}
		}

		// Token: 0x17002097 RID: 8343
		// (get) Token: 0x0600C87A RID: 51322 RVA: 0x001FC3EB File Offset: 0x001FA5EB
		public Vector3 ArmorDistanceDistanceDamage
		{
			get
			{
				return this.ArmorDistanceDistanceDamage;
			}
		}

		// Token: 0x17002098 RID: 8344
		// (get) Token: 0x0600C87B RID: 51323 RVA: 0x001FC3F3 File Offset: 0x001FA5F3
		public Vector3 Contusion
		{
			get
			{
				return this.Contusion;
			}
		}

		// Token: 0x17002099 RID: 8345
		// (get) Token: 0x0600C87C RID: 51324 RVA: 0x001FC3FB File Offset: 0x001FA5FB
		public Vector3 Blindness
		{
			get
			{
				return this.Blindness;
			}
		}

		// Token: 0x1700209A RID: 8346
		// (get) Token: 0x0600C87D RID: 51325 RVA: 0x001FC403 File Offset: 0x001FA603
		public bool GrenadeComponentIsDummy
		{
			get
			{
				return this.Blindness.y < float.Epsilon && this.Contusion.y < float.Epsilon && this.MaxExplosionDistance < float.Epsilon;
			}
		}

		// Token: 0x1700209B RID: 8347
		// (get) Token: 0x0600C87E RID: 51326 RVA: 0x001FC438 File Offset: 0x001FA638
		public string AirDropTemplateId
		{
			get
			{
				return this.airDropTemplateId;
			}
		}

		// Token: 0x0600C87F RID: 51327 RVA: 0x005538B0 File Offset: 0x00551AB0
		public bool ContainsType(FlareEventType flareEventType)
		{
			if (this.FlareTypes == null)
			{
				return false;
			}
			FlareEventType[] flareTypes = this.FlareTypes;
			for (int i = 0; i < flareTypes.Length; i++)
			{
				if (flareTypes[i] == flareEventType)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C880 RID: 51328 RVA: 0x001FC440 File Offset: 0x001FA640
		public override void OnInit()
		{
			AmmoTemplate.MaxMalfFeedChance = Math.Max(this.MalfFeedChance, AmmoTemplate.MaxMalfFeedChance);
			AmmoTemplate.MaxMalfMisfireChance = Math.Max(this.MalfMisfireChance, AmmoTemplate.MaxMalfMisfireChance);
		}

		// Token: 0x0600C881 RID: 51329 RVA: 0x005538E8 File Offset: 0x00551AE8
		public List<ItemAttributeClass> GetCachedReadonlyQualities()
		{
			if (this.CachedQualities != null)
			{
				return this.CachedQualities;
			}
			this.CachedQualities = new List<ItemAttributeClass>(6);
			ItemAttributeClass itemAttributeClass = new ItemAttributeClass(EItemAttributeId.MaxAmmoDamage);
			itemAttributeClass.Name = EItemAttributeId.MaxAmmoDamage.GetName();
			itemAttributeClass.Base = new Func<float>(this.method_0);
			itemAttributeClass.StringValue = new Func<string>(this.method_1);
			itemAttributeClass.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_0);
			this.SafelyAddQualityToList(itemAttributeClass);
			ItemAttributeClass itemAttributeClass2 = new ItemAttributeClass(EItemAttributeId.AmmoPenetrationPower);
			itemAttributeClass2.Name = EItemAttributeId.AmmoPenetrationPower.GetName();
			itemAttributeClass2.Base = new Func<float>(this.method_2);
			itemAttributeClass2.StringValue = new Func<string>(this.method_3);
			itemAttributeClass2.MultiLineInfo = new Func<GClass3843>(this.method_4);
			itemAttributeClass2.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_1);
			this.SafelyAddQualityToList(itemAttributeClass2);
			List<ItemAttributeClass> cachedQualities = this.CachedQualities;
			ItemAttributeClass itemAttributeClass3 = new ItemAttributeClass(EItemAttributeId.Caliber);
			itemAttributeClass3.Name = EItemAttributeId.Caliber.GetName();
			itemAttributeClass3.Base = new Func<float>(AmmoTemplate.Class2332.class2332_0.method_2);
			itemAttributeClass3.StringValue = new Func<string>(this.method_5);
			itemAttributeClass3.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_3);
			cachedQualities.Add(itemAttributeClass3);
			if (this.ProjectileCount > 1)
			{
				ItemAttributeClass itemAttributeClass4 = new ItemAttributeClass(EItemAttributeId.AmmoProjectileCount);
				itemAttributeClass4.Name = EItemAttributeId.AmmoProjectileCount.GetName();
				itemAttributeClass4.Base = new Func<float>(this.method_6);
				itemAttributeClass4.StringValue = new Func<string>(this.method_7);
				itemAttributeClass4.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_4);
				this.SafelyAddQualityToList(itemAttributeClass4);
			}
			ItemAttributeClass itemAttributeClass5 = new ItemAttributeClass(EItemAttributeId.BulletSpeed);
			itemAttributeClass5.Name = EItemAttributeId.BulletSpeed.GetName();
			itemAttributeClass5.Base = new Func<float>(this.method_8);
			itemAttributeClass5.StringValue = new Func<string>(this.method_9);
			itemAttributeClass5.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_5);
			this.SafelyAddQualityToList(itemAttributeClass5);
			ItemAttributeClass itemAttributeClass6 = new ItemAttributeClass(EItemAttributeId.CenterOfImpact);
			itemAttributeClass6.Name = EItemAttributeId.CenterOfImpact.GetName();
			itemAttributeClass6.Base = new Func<float>(this.method_10);
			itemAttributeClass6.StringValue = new Func<string>(this.method_11);
			itemAttributeClass6.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_6);
			itemAttributeClass6.LabelVariations = EItemAttributeLabelVariations.Colored;
			this.SafelyAddQualityToList(itemAttributeClass6);
			ItemAttributeClass itemAttributeClass7 = new ItemAttributeClass(EItemAttributeId.Recoil);
			itemAttributeClass7.Name = EItemAttributeId.Recoil.GetName();
			itemAttributeClass7.Base = new Func<float>(this.method_12);
			itemAttributeClass7.StringValue = new Func<string>(this.method_13);
			itemAttributeClass7.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_7);
			itemAttributeClass7.LabelVariations = EItemAttributeLabelVariations.Colored;
			itemAttributeClass7.LessIsGood = true;
			this.SafelyAddQualityToList(itemAttributeClass7);
			ItemAttributeClass itemAttributeClass8 = new ItemAttributeClass(EItemAttributeId.HeavyBleedingDelta);
			itemAttributeClass8.Name = EItemAttributeId.HeavyBleedingDelta.GetName();
			itemAttributeClass8.Base = new Func<float>(this.method_14);
			itemAttributeClass8.StringValue = new Func<string>(this.method_15);
			itemAttributeClass8.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_8);
			this.SafelyAddQualityToList(itemAttributeClass8);
			ItemAttributeClass itemAttributeClass9 = new ItemAttributeClass(EItemAttributeId.LightBleedingDelta);
			itemAttributeClass9.Name = EItemAttributeId.LightBleedingDelta.GetName();
			itemAttributeClass9.Base = new Func<float>(this.method_16);
			itemAttributeClass9.StringValue = new Func<string>(this.method_17);
			itemAttributeClass9.DisplayType = new Func<EItemAttributeDisplayType>(AmmoTemplate.Class2332.class2332_0.method_9);
			this.SafelyAddQualityToList(itemAttributeClass9);
			return this.CachedQualities;
		}

		// Token: 0x0600C882 RID: 51330 RVA: 0x001FC46C File Offset: 0x001FA66C
		public void SafelyAddQualityToList(ItemAttributeClass itemAttribute)
		{
			if (!itemAttribute.Base().IsZero())
			{
				this.CachedQualities.Add(itemAttribute);
			}
		}

		// Token: 0x0600C883 RID: 51331 RVA: 0x00553D08 File Offset: 0x00551F08
		public SonicBulletSoundPlayer.SonicType GetCachedSonicType()
		{
			if (this.CachedSonicType != null)
			{
				return this.CachedSonicType.Value;
			}
			if (!this.casingSounds.Contains("pistol") && !this.casingSounds.Contains("40mm"))
			{
				if (this.casingSounds.Contains("762"))
				{
					this.CachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.Sonic762);
				}
				else if (!this.casingSounds.Contains("shotgun") && !this.casingSounds.Contains("50cal"))
				{
					this.CachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.Sonic545);
				}
				else
				{
					this.CachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.SonicShotgun);
				}
			}
			else
			{
				this.CachedSonicType = new SonicBulletSoundPlayer.SonicType?(SonicBulletSoundPlayer.SonicType.Sonic9);
			}
			return this.CachedSonicType.Value;
		}

		// Token: 0x0600C884 RID: 51332 RVA: 0x00553DCC File Offset: 0x00551FCC
		public override List<IItemComponent> CreateReadonlyComponentsCollection()
		{
			List<IItemComponent> list = base.CreateReadonlyComponentsCollection();
			if (this.HasGrenaderComponent)
			{
				list.Add(new ExplosiveItemComponentClass(this));
			}
			return list;
		}

		// Token: 0x0600C887 RID: 51335 RVA: 0x001FC4C9 File Offset: 0x001FA6C9
		[CompilerGenerated]
		public float method_0()
		{
			return (float)this.Damage;
		}

		// Token: 0x0600C888 RID: 51336 RVA: 0x001FC4D2 File Offset: 0x001FA6D2
		[CompilerGenerated]
		public string method_1()
		{
			return this.Damage.ToString();
		}

		// Token: 0x0600C889 RID: 51337 RVA: 0x001FC4DF File Offset: 0x001FA6DF
		[CompilerGenerated]
		public float method_2()
		{
			return (float)this.PenetrationPower;
		}

		// Token: 0x0600C88A RID: 51338 RVA: 0x001FC4E8 File Offset: 0x001FA6E8
		[CompilerGenerated]
		public string method_3()
		{
			return this.PenetrationPower.ToString();
		}

		// Token: 0x0600C88B RID: 51339 RVA: 0x001FC4F5 File Offset: 0x001FA6F5
		[CompilerGenerated]
		public GClass3843 method_4()
		{
			return new GClass3843((float)this.PenetrationPower);
		}

		// Token: 0x0600C88C RID: 51340 RVA: 0x001FC503 File Offset: 0x001FA703
		[CompilerGenerated]
		public string method_5()
		{
			return this.Caliber.Localized(null);
		}

		// Token: 0x0600C88D RID: 51341 RVA: 0x001FC511 File Offset: 0x001FA711
		[CompilerGenerated]
		public float method_6()
		{
			return (float)this.ProjectileCount;
		}

		// Token: 0x0600C88E RID: 51342 RVA: 0x001FC51A File Offset: 0x001FA71A
		[CompilerGenerated]
		public string method_7()
		{
			return this.ProjectileCount.ToString();
		}

		// Token: 0x0600C88F RID: 51343 RVA: 0x001FC527 File Offset: 0x001FA727
		[CompilerGenerated]
		public float method_8()
		{
			return this.InitialSpeed;
		}

		// Token: 0x0600C890 RID: 51344 RVA: 0x001FC52F File Offset: 0x001FA72F
		[CompilerGenerated]
		public string method_9()
		{
			return this.InitialSpeed.ToString() + " " + "m/s".Localized(null);
		}

		// Token: 0x0600C891 RID: 51345 RVA: 0x001FC551 File Offset: 0x001FA751
		[CompilerGenerated]
		public float method_10()
		{
			return (float)this.ammoAccr;
		}

		// Token: 0x0600C892 RID: 51346 RVA: 0x001FC55A File Offset: 0x001FA75A
		[CompilerGenerated]
		public string method_11()
		{
			return this.ammoAccr.ToString("F1") + "%";
		}

		// Token: 0x0600C893 RID: 51347 RVA: 0x001FC576 File Offset: 0x001FA776
		[CompilerGenerated]
		public float method_12()
		{
			return (float)this.ammoRec;
		}

		// Token: 0x0600C894 RID: 51348 RVA: 0x001FC57F File Offset: 0x001FA77F
		[CompilerGenerated]
		public string method_13()
		{
			return this.ammoRec.ToString();
		}

		// Token: 0x0600C895 RID: 51349 RVA: 0x001FC58C File Offset: 0x001FA78C
		[CompilerGenerated]
		public float method_14()
		{
			return this.HeavyBleedingDelta;
		}

		// Token: 0x0600C896 RID: 51350 RVA: 0x001FC594 File Offset: 0x001FA794
		[CompilerGenerated]
		public string method_15()
		{
			return this.HeavyBleedingDelta.ToString("P0");
		}

		// Token: 0x0600C897 RID: 51351 RVA: 0x001FC5A6 File Offset: 0x001FA7A6
		[CompilerGenerated]
		public float method_16()
		{
			return this.LightBleedingDelta;
		}

		// Token: 0x0600C898 RID: 51352 RVA: 0x001FC5AE File Offset: 0x001FA7AE
		[CompilerGenerated]
		public string method_17()
		{
			return this.LightBleedingDelta.ToString("P0");
		}

		// Token: 0x04009D14 RID: 40212
		[NonSerialized]
		public static float MaxMalfMisfireChance;

		// Token: 0x04009D15 RID: 40213
		[NonSerialized]
		public static float MaxMalfFeedChance;

		// Token: 0x04009D16 RID: 40214
		[NonSerialized]
		public static string[] MalfChancesKeys = new string[]
		{
			"Malfunction/NoneChance",
			"Malfunction/VeryLowChance",
			"Malfunction/LowChance",
			"Malfunction/MediumChance",
			"Malfunction/HighChance",
			"Malfunction/VeryHighChance"
		};

		// Token: 0x04009D17 RID: 40215
		public string ammoType;

		// Token: 0x04009D18 RID: 40216
		public int Damage;

		// Token: 0x04009D19 RID: 40217
		public int ammoAccr;

		// Token: 0x04009D1A RID: 40218
		public int ammoRec;

		// Token: 0x04009D1B RID: 40219
		public int ammoDist;

		// Token: 0x04009D1C RID: 40220
		public int buckshotBullets;

		// Token: 0x04009D1D RID: 40221
		public int PenetrationPower = 40;

		// Token: 0x04009D1E RID: 40222
		public float PenetrationPowerDiviation;

		// Token: 0x04009D1F RID: 40223
		public int ammoHear;

		// Token: 0x04009D20 RID: 40224
		public string ammoSfx;

		// Token: 0x04009D21 RID: 40225
		public float MisfireChance;

		// Token: 0x04009D22 RID: 40226
		public int MinFragmentsCount = 2;

		// Token: 0x04009D23 RID: 40227
		public int MaxFragmentsCount = 3;

		// Token: 0x04009D24 RID: 40228
		public int ammoShiftChance;

		// Token: 0x04009D25 RID: 40229
		public string casingName;

		// Token: 0x04009D26 RID: 40230
		public float casingEjectPower;

		// Token: 0x04009D27 RID: 40231
		public float casingMass;

		// Token: 0x04009D28 RID: 40232
		public string casingSounds;

		// Token: 0x04009D29 RID: 40233
		public int ProjectileCount = 1;

		// Token: 0x04009D2A RID: 40234
		public float InitialSpeed = 700f;

		// Token: 0x04009D2B RID: 40235
		public float PenetrationDamageMod = 0.1f;

		// Token: 0x04009D2C RID: 40236
		public float PenetrationChanceObstacle = 0.2f;

		// Token: 0x04009D2D RID: 40237
		public float RicochetChance = 0.1f;

		// Token: 0x04009D2E RID: 40238
		public float FragmentationChance = 0.03f;

		// Token: 0x04009D2F RID: 40239
		public float BallisticCoeficient = 1f;

		// Token: 0x04009D30 RID: 40240
		public bool Tracer;

		// Token: 0x04009D31 RID: 40241
		public TaxonomyColor TracerColor;

		// Token: 0x04009D32 RID: 40242
		public float TracerDistance;

		// Token: 0x04009D33 RID: 40243
		public int ArmorDamage;

		// Token: 0x04009D34 RID: 40244
		public string Caliber;

		// Token: 0x04009D35 RID: 40245
		public float StaminaBurnPerDamage;

		// Token: 0x04009D36 RID: 40246
		public bool HasGrenaderComponent;

		// Token: 0x04009D37 RID: 40247
		public float FuzeArmTimeSec;

		// Token: 0x04009D38 RID: 40248
		public float MinExplosionDistance;

		// Token: 0x04009D39 RID: 40249
		public float MaxExplosionDistance;

		// Token: 0x04009D3A RID: 40250
		public int FragmentsCount;

		// Token: 0x04009D3B RID: 40251
		public string FragmentType;

		// Token: 0x04009D3C RID: 40252
		public string ExplosionType;

		// Token: 0x04009D3D RID: 40253
		public bool ShowHitEffectOnExplode;

		// Token: 0x04009D3E RID: 40254
		public float ExplosionStrength;

		// Token: 0x04009D3F RID: 40255
		public bool ShowBullet;

		// Token: 0x04009D40 RID: 40256
		public float AmmoLifeTimeSec = 2f;

		// Token: 0x04009D41 RID: 40257
		public float MalfMisfireChance;

		// Token: 0x04009D42 RID: 40258
		public float MalfFeedChance;

		// Token: 0x04009D43 RID: 40259
		public Vector3 ArmorDistanceDistanceDamage;

		// Token: 0x04009D44 RID: 40260
		public Vector3 Contusion;

		// Token: 0x04009D45 RID: 40261
		public Vector3 Blindness;

		// Token: 0x04009D46 RID: 40262
		public float LightBleedingDelta;

		// Token: 0x04009D47 RID: 40263
		public float HeavyBleedingDelta;

		// Token: 0x04009D48 RID: 40264
		public bool IsLightAndSoundShot;

		// Token: 0x04009D49 RID: 40265
		public float LightAndSoundShotAngle;

		// Token: 0x04009D4A RID: 40266
		public float LightAndSoundShotSelfContusionTime;

		// Token: 0x04009D4B RID: 40267
		public float LightAndSoundShotSelfContusionStrength;

		// Token: 0x04009D4C RID: 40268
		public float DurabilityBurnModificator = 1f;

		// Token: 0x04009D4D RID: 40269
		public float HeatFactor = 1f;

		// Token: 0x04009D4E RID: 40270
		public float BulletMassGram;

		// Token: 0x04009D4F RID: 40271
		public float BulletDiameterMilimeters;

		// Token: 0x04009D50 RID: 40272
		public bool RemoveShellAfterFire;

		// Token: 0x04009D51 RID: 40273
		public string airDropTemplateId;

		// Token: 0x04009D52 RID: 40274
		public FlareEventType[] FlareTypes;

		// Token: 0x04009D53 RID: 40275
		[NonSerialized]
		public List<ItemAttributeClass> CachedQualities;

		// Token: 0x04009D54 RID: 40276
		[NonSerialized]
		public SonicBulletSoundPlayer.SonicType? CachedSonicType;

		// Token: 0x02003123 RID: 12579
		[CompilerGenerated]
		[Serializable]
		public class Class2332
		{
			// Token: 0x06013ED6 RID: 81622 RVA: 0x00250899 File Offset: 0x0024EA99
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013ED7 RID: 81623 RVA: 0x0025089C File Offset: 0x0024EA9C
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.CompactWithTooltip;
			}

			// Token: 0x06013ED8 RID: 81624 RVA: 0x0025089F File Offset: 0x0024EA9F
			public float method_2()
			{
				return 0f;
			}

			// Token: 0x06013ED9 RID: 81625 RVA: 0x002508A6 File Offset: 0x0024EAA6
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013EDA RID: 81626 RVA: 0x002508A9 File Offset: 0x0024EAA9
			public EItemAttributeDisplayType method_4()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013EDB RID: 81627 RVA: 0x002508AC File Offset: 0x0024EAAC
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013EDC RID: 81628 RVA: 0x002508AF File Offset: 0x0024EAAF
			public EItemAttributeDisplayType method_6()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013EDD RID: 81629 RVA: 0x002508B2 File Offset: 0x0024EAB2
			public EItemAttributeDisplayType method_7()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013EDE RID: 81630 RVA: 0x002508B5 File Offset: 0x0024EAB5
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x06013EDF RID: 81631 RVA: 0x002508B8 File Offset: 0x0024EAB8
			public EItemAttributeDisplayType method_9()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x04010A04 RID: 68100
			public static readonly AmmoTemplate.Class2332 class2332_0 = new AmmoTemplate.Class2332();

			// Token: 0x04010A05 RID: 68101
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x04010A06 RID: 68102
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010A07 RID: 68103
			public static Func<float> func_2;

			// Token: 0x04010A08 RID: 68104
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x04010A09 RID: 68105
			public static Func<EItemAttributeDisplayType> func_4;

			// Token: 0x04010A0A RID: 68106
			public static Func<EItemAttributeDisplayType> func_5;

			// Token: 0x04010A0B RID: 68107
			public static Func<EItemAttributeDisplayType> func_6;

			// Token: 0x04010A0C RID: 68108
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x04010A0D RID: 68109
			public static Func<EItemAttributeDisplayType> func_8;

			// Token: 0x04010A0E RID: 68110
			public static Func<EItemAttributeDisplayType> func_9;
		}
	}
}
