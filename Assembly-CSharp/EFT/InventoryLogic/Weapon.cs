using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using Comfort.Common;
using Diz.LanguageExtensions;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.InventoryLogic
{
	// Token: 0x02001A32 RID: 6706
	[Serializable]
	public class Weapon : CompoundItem, IWeapon
	{
		// Token: 0x17002282 RID: 8834
		// (get) Token: 0x0600CC45 RID: 52293 RVA: 0x0055AB30 File Offset: 0x00558D30
		public Weapon.EReloadMode ReloadMode
		{
			get
			{
				MagazineItemClass currentMagazine = this.GetCurrentMagazine();
				Weapon.EReloadMode reloadMode = base.GetTemplate<WeaponTemplate>().ReloadMode;
				if (currentMagazine == null)
				{
					return reloadMode;
				}
				Weapon.EReloadMode reloadMagType = currentMagazine.ReloadMagType;
				if (reloadMagType == reloadMode)
				{
					return reloadMode;
				}
				if (reloadMode != Weapon.EReloadMode.InternalMagazine || reloadMagType != Weapon.EReloadMode.ExternalMagazine)
				{
					throw new NotImplementedException(string.Format("Not supported weapon-magazine reload modes. Weapon reload mode '{0}', mag reload mode '{1}'", reloadMode, reloadMagType));
				}
				return Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport;
			}
		}

		// Token: 0x17002283 RID: 8835
		// (get) Token: 0x0600CC46 RID: 52294 RVA: 0x001FEC51 File Offset: 0x001FCE51
		public string WeapClass
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().weapClass;
			}
		}

		// Token: 0x17002284 RID: 8836
		// (get) Token: 0x0600CC47 RID: 52295 RVA: 0x001FEC5E File Offset: 0x001FCE5E
		public Weapon.EFireMode[] WeapFireType
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().weapFireType;
			}
		}

		// Token: 0x17002285 RID: 8837
		// (get) Token: 0x0600CC48 RID: 52296 RVA: 0x001FEC6B File Offset: 0x001FCE6B
		public float RecoilForceBack
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().RecoilForceBack;
			}
		}

		// Token: 0x17002286 RID: 8838
		// (get) Token: 0x0600CC49 RID: 52297 RVA: 0x001FEC78 File Offset: 0x001FCE78
		public bool IsBoltCatch
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().isBoltCatch;
			}
		}

		// Token: 0x17002287 RID: 8839
		// (get) Token: 0x0600CC4A RID: 52298 RVA: 0x001FEC85 File Offset: 0x001FCE85
		public bool MustBoltBeOpennedForExternalReload
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().MustBoltBeOpennedForExternalReload;
			}
		}

		// Token: 0x17002288 RID: 8840
		// (get) Token: 0x0600CC4B RID: 52299 RVA: 0x001FEC92 File Offset: 0x001FCE92
		public bool MustBoltBeOpennedForInternalReload
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().MustBoltBeOpennedForInternalReload;
			}
		}

		// Token: 0x17002289 RID: 8841
		// (get) Token: 0x0600CC4C RID: 52300 RVA: 0x001FEC9F File Offset: 0x001FCE9F
		public bool BoltAction
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().BoltAction;
			}
		}

		// Token: 0x1700228A RID: 8842
		// (get) Token: 0x0600CC4D RID: 52301 RVA: 0x001FECAC File Offset: 0x001FCEAC
		public float DoubleActionAccuracyPenalty
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().DoubleActionAccuracyPenalty;
			}
		}

		// Token: 0x1700228B RID: 8843
		// (get) Token: 0x0600CC4E RID: 52302 RVA: 0x001FECB9 File Offset: 0x001FCEB9
		public bool CompactHandling
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().CompactHandling;
			}
		}

		// Token: 0x1700228C RID: 8844
		// (get) Token: 0x0600CC4F RID: 52303 RVA: 0x001FECC6 File Offset: 0x001FCEC6
		public bool ManualBoltCatch
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().ManualBoltCatch;
			}
		}

		// Token: 0x1700228D RID: 8845
		// (get) Token: 0x0600CC50 RID: 52304 RVA: 0x001FECD3 File Offset: 0x001FCED3
		public float SightingRange
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().SightingRange;
			}
		}

		// Token: 0x1700228E RID: 8846
		// (get) Token: 0x0600CC51 RID: 52305 RVA: 0x001FECE0 File Offset: 0x001FCEE0
		public int FireRate
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().bFirerate;
			}
		}

		// Token: 0x1700228F RID: 8847
		// (get) Token: 0x0600CC52 RID: 52306 RVA: 0x001FECED File Offset: 0x001FCEED
		public bool AllowJam
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().AllowJam;
			}
		}

		// Token: 0x17002290 RID: 8848
		// (get) Token: 0x0600CC53 RID: 52307 RVA: 0x001FECFA File Offset: 0x001FCEFA
		public bool AllowFeed
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().AllowFeed;
			}
		}

		// Token: 0x17002291 RID: 8849
		// (get) Token: 0x0600CC54 RID: 52308 RVA: 0x001FED07 File Offset: 0x001FCF07
		public bool AllowMisfire
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().AllowMisfire;
			}
		}

		// Token: 0x17002292 RID: 8850
		// (get) Token: 0x0600CC55 RID: 52309 RVA: 0x001FED14 File Offset: 0x001FCF14
		public bool AllowSlide
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().AllowSlide;
			}
		}

		// Token: 0x17002293 RID: 8851
		// (get) Token: 0x0600CC56 RID: 52310 RVA: 0x001FED21 File Offset: 0x001FCF21
		public bool AllowOverheat
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().AllowOverheat;
			}
		}

		// Token: 0x17002294 RID: 8852
		// (get) Token: 0x0600CC57 RID: 52311 RVA: 0x001FED2E File Offset: 0x001FCF2E
		public bool AllowMalfunction
		{
			get
			{
				return this.AllowJam || this.AllowFeed || this.AllowMisfire || this.AllowSlide;
			}
		}

		// Token: 0x17002295 RID: 8853
		// (get) Token: 0x0600CC58 RID: 52312 RVA: 0x001FED50 File Offset: 0x001FCF50
		public float BaseMalfunctionChance
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().BaseMalfunctionChance;
			}
		}

		// Token: 0x17002296 RID: 8854
		// (get) Token: 0x0600CC59 RID: 52313 RVA: 0x001FED5D File Offset: 0x001FCF5D
		public float DurabilityBurnRatio
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().DurabilityBurnRatio;
			}
		}

		// Token: 0x17002297 RID: 8855
		// (get) Token: 0x0600CC5A RID: 52314 RVA: 0x001FED6A File Offset: 0x001FCF6A
		public float HeatFactorGun
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().HeatFactorGun;
			}
		}

		// Token: 0x17002298 RID: 8856
		// (get) Token: 0x0600CC5B RID: 52315 RVA: 0x001FED77 File Offset: 0x001FCF77
		public float CoolFactorGun
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().CoolFactorGun;
			}
		}

		// Token: 0x17002299 RID: 8857
		// (get) Token: 0x0600CC5C RID: 52316 RVA: 0x001FED84 File Offset: 0x001FCF84
		public float HeatFactorByShot
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().HeatFactorByShot;
			}
		}

		// Token: 0x1700229A RID: 8858
		// (get) Token: 0x0600CC5D RID: 52317 RVA: 0x001FED91 File Offset: 0x001FCF91
		public bool IsFlareGun
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().IsFlareGun;
			}
		}

		// Token: 0x1700229B RID: 8859
		// (get) Token: 0x0600CC5E RID: 52318 RVA: 0x001FED9E File Offset: 0x001FCF9E
		public bool IsOneOff
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().IsOneoff;
			}
		}

		// Token: 0x1700229C RID: 8860
		// (get) Token: 0x0600CC5F RID: 52319 RVA: 0x001FEDAB File Offset: 0x001FCFAB
		public bool IsGrenadeLauncher
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().IsGrenadeLauncher;
			}
		}

		// Token: 0x1700229D RID: 8861
		// (get) Token: 0x0600CC60 RID: 52320 RVA: 0x001FEDB8 File Offset: 0x001FCFB8
		public bool NoFiremodeOnBoltcatch
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().NoFiremodeOnBoltcatch;
			}
		}

		// Token: 0x1700229E RID: 8862
		// (get) Token: 0x0600CC61 RID: 52321 RVA: 0x001FEDC5 File Offset: 0x001FCFC5
		public string AmmoCaliber
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().ammoCaliber.Replace("Caliber", string.Empty);
			}
		}

		// Token: 0x1700229F RID: 8863
		// (get) Token: 0x0600CC62 RID: 52322 RVA: 0x001FEDE1 File Offset: 0x001FCFE1
		public bool IsStationaryWeapon
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().IsStationaryWeapon;
			}
		}

		// Token: 0x170022A0 RID: 8864
		// (get) Token: 0x0600CC63 RID: 52323 RVA: 0x001FEDEE File Offset: 0x001FCFEE
		public bool IsBeltMachineGun
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().IsBeltMachineGun;
			}
		}

		// Token: 0x170022A1 RID: 8865
		// (get) Token: 0x0600CC64 RID: 52324 RVA: 0x001FEDFB File Offset: 0x001FCFFB
		public bool BlockLeftStance
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().BlockLeftStance;
			}
		}

		// Token: 0x170022A2 RID: 8866
		// (get) Token: 0x0600CC65 RID: 52325 RVA: 0x001FEE08 File Offset: 0x001FD008
		public bool WithAnimatorAiming
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().WithAnimatorAiming;
			}
		}

		// Token: 0x170022A3 RID: 8867
		// (get) Token: 0x0600CC66 RID: 52326 RVA: 0x001FEE15 File Offset: 0x001FD015
		public bool IsMountable
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().IsMountable;
			}
		}

		// Token: 0x170022A4 RID: 8868
		// (get) Token: 0x0600CC67 RID: 52327 RVA: 0x001FEE22 File Offset: 0x001FD022
		public bool UseAltMountBone
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().UseAltMountBone;
			}
		}

		// Token: 0x170022A5 RID: 8869
		// (get) Token: 0x0600CC68 RID: 52328 RVA: 0x001FEE2F File Offset: 0x001FD02F
		public bool CanUnloadAmmoByPlayer
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().CanUnloadAmmoByPlayer;
			}
		}

		// Token: 0x170022A6 RID: 8870
		// (get) Token: 0x0600CC69 RID: 52329 RVA: 0x0055AB88 File Offset: 0x00558D88
		public int SingleFireRate
		{
			get
			{
				if (base.GetTemplate<WeaponTemplate>().SingleFireRate <= 0)
				{
					UnityEngine.Debug.LogErrorFormat(string.Format("ALERT! SingleFireRate value is {0} for {1}, setting it to {2}", base.GetTemplate<WeaponTemplate>().SingleFireRate, base.GetTemplate<WeaponTemplate>()._name, 240), Array.Empty<object>());
					base.GetTemplate<WeaponTemplate>().SingleFireRate = 240;
				}
				return Mathf.Max(base.GetTemplate<WeaponTemplate>().SingleFireRate, 240);
			}
		}

		// Token: 0x170022A7 RID: 8871
		// (get) Token: 0x0600CC6A RID: 52330 RVA: 0x001FEE3C File Offset: 0x001FD03C
		public bool CanQueueSecondShot
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>().CanQueueSecondShot;
			}
		}

		// Token: 0x170022A8 RID: 8872
		// (get) Token: 0x0600CC6B RID: 52331 RVA: 0x001FEE49 File Offset: 0x001FD049
		// (set) Token: 0x0600CC6C RID: 52332 RVA: 0x001FEE51 File Offset: 0x001FD051
		public Slot[] Chambers { get; set; }

		// Token: 0x170022A9 RID: 8873
		// (get) Token: 0x0600CC6D RID: 52333 RVA: 0x0055AC04 File Offset: 0x00558E04
		public Slot FirstFreeChamberSlot
		{
			get
			{
				for (int i = 0; i < this.Chambers.Length; i++)
				{
					if (this.Chambers[i].ContainedItem == null)
					{
						return this.Chambers[i];
					}
				}
				return null;
			}
		}

		// Token: 0x170022AA RID: 8874
		// (get) Token: 0x0600CC6E RID: 52334 RVA: 0x0055AC40 File Offset: 0x00558E40
		public Slot FirstLoadedChamberSlot
		{
			get
			{
				for (int i = 0; i < this.Chambers.Length; i++)
				{
					if (this.Chambers[i].ContainedItem != null)
					{
						return this.Chambers[i];
					}
				}
				return null;
			}
		}

		// Token: 0x170022AB RID: 8875
		// (get) Token: 0x0600CC6F RID: 52335 RVA: 0x0055AC7C File Offset: 0x00558E7C
		public Slot[] FreeChambersForLoading
		{
			get
			{
				List<Slot> list = new List<Slot>();
				int i = 0;
				while (i < this.Chambers.Length)
				{
					if (this.Chambers[i].ContainedItem == null)
					{
						goto IL_37;
					}
					AmmoItemClass ammoItemClass = this.Chambers[i].ContainedItem as AmmoItemClass;
					if (ammoItemClass != null && ammoItemClass.IsUsed)
					{
						goto IL_37;
					}
					IL_45:
					i++;
					continue;
					IL_37:
					list.Add(this.Chambers[i]);
					goto IL_45;
				}
				return list.ToArray();
			}
		}

		// Token: 0x170022AC RID: 8876
		// (get) Token: 0x0600CC70 RID: 52336 RVA: 0x001FEE5A File Offset: 0x001FD05A
		public int FreeChamberSlotsCount
		{
			get
			{
				return this.FreeChambersForLoading.Length;
			}
		}

		// Token: 0x170022AD RID: 8877
		// (get) Token: 0x0600CC71 RID: 52337 RVA: 0x001FEE64 File Offset: 0x001FD064
		public bool IsMultiBarrel
		{
			get
			{
				return this.Chambers.Length > 1;
			}
		}

		// Token: 0x170022AE RID: 8878
		// (get) Token: 0x0600CC72 RID: 52338 RVA: 0x001FEE71 File Offset: 0x001FD071
		public bool SupportsInternalReload
		{
			get
			{
				return this.ReloadMode == Weapon.EReloadMode.InternalMagazine || this.ReloadMode == Weapon.EReloadMode.ExternalMagazineWithInternalReloadSupport;
			}
		}

		// Token: 0x0600CC73 RID: 52339 RVA: 0x001FEE87 File Offset: 0x001FD087
		public FoldableComponent GetFoldable()
		{
			return this.GetItemComponentsInChildren(true).FirstOrDefault<FoldableComponent>();
		}

		// Token: 0x170022AF RID: 8879
		// (get) Token: 0x0600CC74 RID: 52340 RVA: 0x0055ACE4 File Offset: 0x00558EE4
		public bool Folded
		{
			get
			{
				FoldableComponent foldable = this.GetFoldable();
				return foldable != null && foldable.Folded;
			}
		}

		// Token: 0x0600CC75 RID: 52341 RVA: 0x0055AD04 File Offset: 0x00558F04
		public Weapon(string id, WeaponTemplate template) : base(id, template)
		{
			this.Components.Add(this.Repairable = new RepairableComponent(this, template));
			if (template.Foldable || template.Retractable)
			{
				this.Components.Add(this.Foldable = new FoldableComponent(this, template));
			}
			this.Components.Add(this.Buff = new BuffComponent(this));
			this.Components.Add(this.FireMode = new FireModeComponent(this, template));
			this.Chambers = Array.ConvertAll<Slot, Slot>(template.Chambers, new Converter<Slot, Slot>(this.method_12));
			this.ShellsInChambers = new AmmoTemplate[this.Chambers.Length];
			List<ItemAttributeClass> attributes = this.Attributes;
			GClass3378 gclass = new GClass3378(EItemAttributeId.Ergonomics);
			gclass.Name = EItemAttributeId.Ergonomics.GetName();
			gclass.Range = new Vector2(0f, 100f);
			gclass.Base = new Func<float>(this.method_13);
			gclass.Delta = new Func<float>(this.method_14);
			gclass.StringValue = new Func<string>(this.method_15);
			gclass.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_0);
			attributes.Add(gclass);
			List<ItemAttributeClass> attributes2 = this.Attributes;
			GClass3378 gclass2 = new GClass3378(EItemAttributeId.CenterOfImpact);
			gclass2.Name = EItemAttributeId.CenterOfImpact.GetName();
			gclass2.Base = new Func<float>(this.method_16);
			gclass2.Delta = new Func<float>(this.method_17);
			gclass2.StringValue = new Func<string>(this.method_18);
			gclass2.Range = new Vector2(BarrelTemplateClass.MaxCenterOfImpact + 0.1f, 0.001f);
			gclass2.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_1);
			gclass2.LessIsGood = true;
			attributes2.Add(gclass2);
			List<ItemAttributeClass> attributes3 = this.Attributes;
			GClass3378 gclass3 = new GClass3378(EItemAttributeId.SightingRange);
			gclass3.Name = EItemAttributeId.SightingRange.GetName();
			gclass3.Base = new Func<float>(this.method_19);
			gclass3.StringValue = new Func<string>(this.method_20);
			gclass3.Range = new Vector2(0f, 5000f);
			gclass3.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_2);
			attributes3.Add(gclass3);
			List<ItemAttributeClass> attributes4 = this.Attributes;
			GClass3378 gclass4 = new GClass3378(EItemAttributeId.RecoilUp);
			gclass4.Name = EItemAttributeId.RecoilUp.GetName();
			gclass4.Range = new Vector2(0f, 1000f);
			gclass4.LessIsGood = true;
			gclass4.Base = new Func<float>(this.method_21);
			gclass4.Delta = new Func<float>(this.method_22);
			gclass4.StringValue = new Func<string>(this.method_23);
			gclass4.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_3);
			attributes4.Add(gclass4);
			List<ItemAttributeClass> attributes5 = this.Attributes;
			GClass3378 gclass5 = new GClass3378(EItemAttributeId.RecoilBack);
			gclass5.Name = EItemAttributeId.RecoilBack.GetName();
			gclass5.Range = new Vector2(0f, 1000f);
			gclass5.LessIsGood = true;
			gclass5.Base = new Func<float>(this.method_24);
			gclass5.Delta = new Func<float>(this.method_25);
			gclass5.StringValue = new Func<string>(this.method_26);
			gclass5.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_4);
			attributes5.Add(gclass5);
			List<ItemAttributeClass> attributes6 = this.Attributes;
			GClass3378 gclass6 = new GClass3378(EItemAttributeId.Velocity);
			gclass6.Name = EItemAttributeId.Velocity.GetName();
			gclass6.Range = new Vector2(0f, 1500f);
			gclass6.Base = new Func<float>(this.method_27);
			gclass6.Delta = new Func<float>(this.method_28);
			gclass6.StringValue = new Func<string>(this.method_29);
			gclass6.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_5);
			attributes6.Add(gclass6);
			GClass3378 gclass7 = new GClass3378(EItemAttributeId.WeaponFireType);
			gclass7.Name = EItemAttributeId.WeaponFireType.GetName();
			gclass7.Base = new Func<float>(this.method_30);
			gclass7.StringValue = new Func<string>(this.method_31);
			gclass7.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_6);
			base.SafelyAddAttributeToList(gclass7);
			GClass3378 gclass8 = new GClass3378(EItemAttributeId.AmmoCaliber);
			gclass8.Name = EItemAttributeId.AmmoCaliber.GetName();
			gclass8.Base = new Func<float>(this.method_32);
			gclass8.StringValue = new Func<string>(this.method_33);
			gclass8.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_7);
			base.SafelyAddAttributeToList(gclass8);
			GClass3378 gclass9 = new GClass3378(EItemAttributeId.FireRate);
			gclass9.Name = EItemAttributeId.FireRate.GetName();
			gclass9.Base = new Func<float>(this.method_34);
			gclass9.StringValue = new Func<string>(this.method_35);
			gclass9.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_8);
			base.SafelyAddAttributeToList(gclass9);
			GClass3378 gclass10 = new GClass3378(EItemAttributeId.EffectiveDist);
			gclass10.Name = EItemAttributeId.EffectiveDist.GetName();
			gclass10.Base = new Func<float>(this.method_36);
			gclass10.StringValue = new Func<string>(this.method_37);
			gclass10.DisplayType = new Func<EItemAttributeDisplayType>(Weapon.Class2392.class2392_0.method_9);
			base.SafelyAddAttributeToList(gclass10);
		}

		// Token: 0x170022B0 RID: 8880
		// (get) Token: 0x0600CC76 RID: 52342 RVA: 0x0055B2C8 File Offset: 0x005594C8
		public float DeviationCurve
		{
			get
			{
				BarrelComponent barrelComponent = this.GetItemComponentsInChildren(true).FirstOrDefault<BarrelComponent>();
				if (barrelComponent == null)
				{
					return this.Template.DeviationCurve;
				}
				return barrelComponent.Template.DeviationCurve;
			}
		}

		// Token: 0x170022B1 RID: 8881
		// (get) Token: 0x0600CC77 RID: 52343 RVA: 0x0055B2FC File Offset: 0x005594FC
		public float Single_0
		{
			get
			{
				BarrelComponent barrelComponent = this.GetItemComponentsInChildren(true).FirstOrDefault<BarrelComponent>();
				float num = (barrelComponent != null) ? barrelComponent.Template.DeviationMax : this.Template.DeviationMax;
				if (num != 0f)
				{
					return num;
				}
				return 100f;
			}
		}

		// Token: 0x170022B2 RID: 8882
		// (get) Token: 0x0600CC78 RID: 52344 RVA: 0x001FEE95 File Offset: 0x001FD095
		public float RecoilBase
		{
			get
			{
				return this.Template.RecoilForceUp + this.Template.RecoilForceBack;
			}
		}

		// Token: 0x170022B3 RID: 8883
		// (get) Token: 0x0600CC79 RID: 52345 RVA: 0x0055B344 File Offset: 0x00559544
		public float RecoilDelta
		{
			get
			{
				float num;
				if (!this.Folded)
				{
					num = this.Mods.Sum(new Func<Mod, float>(Weapon.Class2392.class2392_0.method_12));
				}
				else
				{
					num = this.Mods.Where(new Func<Mod, bool>(Weapon.Class2392.class2392_0.method_10)).Sum(new Func<Mod, float>(Weapon.Class2392.class2392_0.method_11));
				}
				return num / 100f;
			}
		}

		// Token: 0x170022B4 RID: 8884
		// (get) Token: 0x0600CC7A RID: 52346 RVA: 0x0055B3DC File Offset: 0x005595DC
		public float StockRecoilDelta
		{
			get
			{
				float num;
				if (!this.Folded)
				{
					num = this.Mods.Where(new Func<Mod, bool>(Weapon.Class2392.class2392_0.method_13)).Sum(new Func<Mod, float>(Weapon.Class2392.class2392_0.method_14));
				}
				else
				{
					num = 0f;
				}
				return num / 100f;
			}
		}

		// Token: 0x170022B5 RID: 8885
		// (get) Token: 0x0600CC7B RID: 52347 RVA: 0x001FEEAE File Offset: 0x001FD0AE
		public float RecoilTotal
		{
			get
			{
				return this.RecoilBase + this.RecoilBase * this.RecoilDelta;
			}
		}

		// Token: 0x170022B6 RID: 8886
		// (get) Token: 0x0600CC7C RID: 52348 RVA: 0x001FEEC4 File Offset: 0x001FD0C4
		public float ErgonomicsTotal
		{
			get
			{
				return this.Template.Ergonomics * (1f + this.ErgonomicsDelta);
			}
		}

		// Token: 0x170022B7 RID: 8887
		// (get) Token: 0x0600CC7D RID: 52349 RVA: 0x0055B44C File Offset: 0x0055964C
		public float ErgonomicsDelta
		{
			get
			{
				return this.Mods.Sum(new Func<Mod, float>(Weapon.Class2392.class2392_0.method_15)) / Mathf.Max(1f, this.Template.Ergonomics);
			}
		}

		// Token: 0x0600CC7E RID: 52350 RVA: 0x0055B49C File Offset: 0x0055969C
		public float GetSightingRange()
		{
			float a = 0f;
			if (this.Mods.Count<Mod>() > 0)
			{
				a = this.Mods.Max(new Func<Mod, float>(Weapon.Class2392.class2392_0.method_16));
			}
			return Mathf.Max(a, this.SightingRange);
		}

		// Token: 0x170022B8 RID: 8888
		// (get) Token: 0x0600CC7F RID: 52351 RVA: 0x0055B4F4 File Offset: 0x005596F4
		public int EmptyTacticalSlotCount
		{
			get
			{
				return this.AllSlots.Where(new Func<Slot, bool>(Weapon.Class2392.class2392_0.method_17)).Where(new Func<Slot, bool>(Weapon.Class2392.class2392_0.method_18)).Count<Slot>();
			}
		}

		// Token: 0x170022B9 RID: 8889
		// (get) Token: 0x0600CC80 RID: 52352 RVA: 0x001FEEDE File Offset: 0x001FD0DE
		public bool CanReloadFast
		{
			get
			{
				return this.Template.isFastReload;
			}
		}

		// Token: 0x170022BA RID: 8890
		// (get) Token: 0x0600CC81 RID: 52353 RVA: 0x001FEEEB File Offset: 0x001FD0EB
		public bool CanLoadAmmoToChamber
		{
			get
			{
				return this.Template.isChamberLoad;
			}
		}

		// Token: 0x170022BB RID: 8891
		// (get) Token: 0x0600CC82 RID: 52354 RVA: 0x0055B554 File Offset: 0x00559754
		public float ShotgunDispersionBase
		{
			get
			{
				BarrelComponent barrelComponent = this.GetItemComponentsInChildren(true).FirstOrDefault<BarrelComponent>();
				if (barrelComponent == null)
				{
					return (float)this.Template.ShotgunDispersion;
				}
				return barrelComponent.Template.ShotgunDispersion;
			}
		}

		// Token: 0x170022BC RID: 8892
		// (get) Token: 0x0600CC83 RID: 52355 RVA: 0x001FEEF8 File Offset: 0x001FD0F8
		public float TotalShotgunDispersion
		{
			get
			{
				return this.ShotgunDispersionBase * (1f + this.CenterOfImpactDelta);
			}
		}

		// Token: 0x170022BD RID: 8893
		// (get) Token: 0x0600CC84 RID: 52356 RVA: 0x0055B58C File Offset: 0x0055978C
		public float CenterOfImpactBase
		{
			get
			{
				BarrelComponent barrelComponent = this.GetItemComponentsInChildren(true).FirstOrDefault<BarrelComponent>();
				if (barrelComponent == null)
				{
					return this.Template.CenterOfImpact;
				}
				return barrelComponent.Template.CenterOfImpact;
			}
		}

		// Token: 0x170022BE RID: 8894
		// (get) Token: 0x0600CC85 RID: 52357 RVA: 0x001FEF0D File Offset: 0x001FD10D
		public float CenterOfImpactDelta
		{
			get
			{
				return (float)(-(float)this.Mods.Sum(new Func<Mod, int>(Weapon.Class2392.class2392_0.method_19))) / 100f;
			}
		}

		// Token: 0x170022BF RID: 8895
		// (get) Token: 0x0600CC86 RID: 52358 RVA: 0x0055B5C0 File Offset: 0x005597C0
		public float StockDoubleActionAccuracyPenaltyMult
		{
			get
			{
				Mod mod = this.Mods.FirstOrDefault(new Func<Mod, bool>(Weapon.Class2392.class2392_0.method_20));
				if (mod == null)
				{
					return 1f;
				}
				return mod.DoubleActionAccuracyPenaltyMult;
			}
		}

		// Token: 0x0600CC87 RID: 52359 RVA: 0x0055B608 File Offset: 0x00559808
		public float GetTotalCenterOfImpact(bool includeAmmo)
		{
			float num = this.CenterOfImpactBase * (1f + this.CenterOfImpactDelta);
			if (!includeAmmo)
			{
				return num;
			}
			float num2 = num;
			AmmoTemplate currentAmmoTemplate = this.CurrentAmmoTemplate;
			return num2 * ((currentAmmoTemplate != null) ? currentAmmoTemplate.AmmoFactor : 1f);
		}

		// Token: 0x170022C0 RID: 8896
		// (get) Token: 0x0600CC88 RID: 52360 RVA: 0x001FEF41 File Offset: 0x001FD141
		public float TotalAccuracy
		{
			get
			{
				return this.GetTotalCenterOfImpact(true);
			}
		}

		// Token: 0x0600CC89 RID: 52361 RVA: 0x001FEF4A File Offset: 0x001FD14A
		public float GetBarrelDeviation()
		{
			return this.method_9(this.Repairable.Durability) * (float)this.Buff.WeaponSpread;
		}

		// Token: 0x0600CC8A RID: 52362 RVA: 0x0055B648 File Offset: 0x00559848
		public float method_9(float durability)
		{
			float deviationCurve = this.DeviationCurve;
			float num = 2f * deviationCurve;
			float num2 = (100f - num == 0f) ? (durability / num) : ((-deviationCurve + Mathf.Sqrt((-num + 100f) * durability + deviationCurve * deviationCurve)) / (-num + 100f));
			float num3 = 1f - num2;
			float single_ = this.Single_0;
			return num3 * num3 * single_ + 2f * num2 * num3 * deviationCurve + num2 * num2;
		}

		// Token: 0x170022C1 RID: 8897
		// (get) Token: 0x0600CC8B RID: 52363 RVA: 0x0055B6C0 File Offset: 0x005598C0
		public float VelocityBase
		{
			get
			{
				AmmoTemplate currentAmmoTemplate = this.CurrentAmmoTemplate;
				if (currentAmmoTemplate != null)
				{
					return currentAmmoTemplate.InitialSpeed;
				}
				return 0f;
			}
		}

		// Token: 0x170022C2 RID: 8898
		// (get) Token: 0x0600CC8C RID: 52364 RVA: 0x0055B6E4 File Offset: 0x005598E4
		[CanBeNull]
		public AmmoTemplate CurrentAmmoTemplate
		{
			get
			{
				Slot slot = this.Chambers.FirstOrDefault<Slot>();
				AmmoItemClass ammoItemClass = (slot == null) ? null : (slot.ContainedItem as AmmoItemClass);
				if (ammoItemClass != null)
				{
					return ammoItemClass.Template as AmmoTemplate;
				}
				MagazineItemClass currentMagazine = this.GetCurrentMagazine();
				if (currentMagazine != null && currentMagazine.Cartridges != null)
				{
					Item item = currentMagazine.FirstRealAmmo();
					if (item != null)
					{
						return item.Template as AmmoTemplate;
					}
				}
				AmmoTemplate defAmmoTemplate = this.Template.DefAmmoTemplate;
				if (defAmmoTemplate != null)
				{
					return defAmmoTemplate;
				}
				return null;
			}
		}

		// Token: 0x170022C3 RID: 8899
		// (get) Token: 0x0600CC8D RID: 52365 RVA: 0x001FEF6A File Offset: 0x001FD16A
		public float VelocityDelta
		{
			get
			{
				return (this.Mods.Sum(new Func<Mod, float>(Weapon.Class2392.class2392_0.method_21)) + this.Template.Velocity) / 100f;
			}
		}

		// Token: 0x170022C4 RID: 8900
		// (get) Token: 0x0600CC8E RID: 52366 RVA: 0x001FEFA8 File Offset: 0x001FD1A8
		public float SpeedFactor
		{
			get
			{
				return 1f + this.VelocityDelta;
			}
		}

		// Token: 0x170022C5 RID: 8901
		// (get) Token: 0x0600CC8F RID: 52367 RVA: 0x001FEFB6 File Offset: 0x001FD1B6
		public float TotalVelocity
		{
			get
			{
				return this.VelocityBase * this.SpeedFactor;
			}
		}

		// Token: 0x0600CC90 RID: 52368 RVA: 0x0055B75C File Offset: 0x0055995C
		public bool IsModSuitable(Mod mod)
		{
			Slot[] array = this.AllSlots.Where(new Func<Slot, bool>(Weapon.Class2392.class2392_0.method_22)).ToArray<Slot>();
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i].CanAccept(mod))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x170022C6 RID: 8902
		// (get) Token: 0x0600CC91 RID: 52369 RVA: 0x001FEFC5 File Offset: 0x001FD1C5
		public override IEnumerable<IContainer> Containers
		{
			get
			{
				Weapon.Class2393 @class = new Weapon.Class2393(-2);
				@class.weapon_0 = this;
				return @class;
			}
		}

		// Token: 0x0600CC92 RID: 52370 RVA: 0x001FEFD5 File Offset: 0x001FD1D5
		public override bool TryFindItem(string itemId, out Item item)
		{
			return base.method_5(itemId, out item) || this.Chambers.TryFindItem(itemId, out item) || base.TryFindItem(itemId, out item);
		}

		// Token: 0x0600CC93 RID: 52371 RVA: 0x0055B7B8 File Offset: 0x005599B8
		public override IContainer GetContainer(string containerId)
		{
			for (int i = 0; i < this.Chambers.Length; i++)
			{
				if (this.Chambers[i].ID == containerId)
				{
					return this.Chambers[i];
				}
			}
			return base.GetContainer(containerId);
		}

		// Token: 0x170022C7 RID: 8903
		// (get) Token: 0x0600CC94 RID: 52372 RVA: 0x001FEFFA File Offset: 0x001FD1FA
		public override IEnumerable<EItemInfoButton> ItemInteractionButtons
		{
			get
			{
				return base.ItemInteractionButtons.Concat(Weapon.WeaponInteractions);
			}
		}

		// Token: 0x0600CC95 RID: 52373 RVA: 0x001FF00C File Offset: 0x001FD20C
		[OnDeserializing]
		public void method_10(StreamingContext context)
		{
			this.Buff.DisableComponent();
		}

		// Token: 0x170022C8 RID: 8904
		// (get) Token: 0x0600CC96 RID: 52374 RVA: 0x001FF019 File Offset: 0x001FD219
		public Vector3[] OpticCalibrationPointsForAll
		{
			get
			{
				return this.OpticCalibrationPoints;
			}
		}

		// Token: 0x0600CC97 RID: 52375 RVA: 0x0055B800 File Offset: 0x00559A00
		public void CreateOpticCalibrationPoints(SightComponent sight)
		{
			for (int i = 0; i < sight.ScopesCount; i++)
			{
				if (sight.OpticCalibrationPoints == null)
				{
					sight.OpticCalibrationPoints = new Vector3[sight.ScopesCount][];
				}
				if (sight.GetScopeCalibrationDistances(i) != null)
				{
					if (sight.OpticCalibrationPoints == null)
					{
						this.RecalculateOpticCalibrationPoints();
					}
				}
				else if (sight.OpticCalibrationPoints[i] == null)
				{
					sight.OpticCalibrationPoints[i] = new Vector3[0];
				}
			}
		}

		// Token: 0x0600CC98 RID: 52376 RVA: 0x0055B868 File Offset: 0x00559A68
		public void RecalculateOpticCalibrationPoints()
		{
			foreach (SightComponent sightComponent in this.GetAllItemsFromCollection().GetComponents<SightComponent>().ToArray<SightComponent>())
			{
				if (sightComponent.OpticCalibrationPoints == null)
				{
					sightComponent.OpticCalibrationPoints = new Vector3[sightComponent.ScopesCount][];
				}
				for (int j = 0; j < sightComponent.ScopesCount; j++)
				{
					this.method_11(sightComponent, j);
				}
			}
		}

		// Token: 0x0600CC99 RID: 52377 RVA: 0x0055B8CC File Offset: 0x00559ACC
		public void method_11(SightComponent sight, int scopeIndex)
		{
			List<int> list = new List<int>();
			int[] scopeCalibrationDistances = sight.GetScopeCalibrationDistances(scopeIndex);
			if (scopeCalibrationDistances != null)
			{
				foreach (int item in scopeCalibrationDistances)
				{
					if (!list.Contains(item))
					{
						list.Add(item);
					}
				}
			}
			list.Sort();
			AmmoTemplate defAmmoTemplate = this.Template.DefAmmoTemplate;
			if (defAmmoTemplate != null)
			{
				this.OpticCalibrationPoints = this.CreateOpticCalibrationData(list.ToArray(), defAmmoTemplate, this.SpeedFactor, 0.001f);
				Vector3[] array = new Vector3[scopeCalibrationDistances.Length];
				for (int j = 0; j < scopeCalibrationDistances.Length; j++)
				{
					int item2 = scopeCalibrationDistances[j];
					int num = list.IndexOf(item2);
					array[j] = this.OpticCalibrationPoints[num];
				}
				sight.OpticCalibrationPoints[scopeIndex] = array;
				return;
			}
			UnityEngine.Debug.LogError("cant find default ammo template for: " + base.Name);
		}

		// Token: 0x0600CC9A RID: 52378 RVA: 0x0055B9A8 File Offset: 0x00559BA8
		public Vector3[] CreateOpticCalibrationData(int[] opticCalibrationDistances, AmmoTemplate ammoTemplate, float speedFactor, float deltaTime)
		{
			Vector3[] array = new Vector3[opticCalibrationDistances.Length];
			Vector3 zero = Vector3.zero;
			Vector3 forward = Vector3.forward;
			float d = ammoTemplate.InitialSpeed * speedFactor;
			Vector3 vector = forward * d;
			Vector3 vector2 = zero;
			Vector3 vector3 = vector;
			float num = 0f;
			float num2 = 0f;
			GClass3735 trajectoryInfo;
			EftBulletClass.FormTrajectory(zero, vector, ammoTemplate.BulletMassGram, ammoTemplate.BulletDiameterMilimeters, ammoTemplate.BallisticCoeficient, out trajectoryInfo);
			for (int i = 0; i < opticCalibrationDistances.Length; i++)
			{
				float num3 = (float)(opticCalibrationDistances[i] * opticCalibrationDistances[i]);
				while (num < num3)
				{
					EftBulletClass.PredictedTrajectoryCalculation(out vector2, out vector3, trajectoryInfo, num2);
					num = Vector3.SqrMagnitude(zero - vector2);
					num2 += deltaTime;
				}
				array[i] = vector2;
			}
			return array;
		}

		// Token: 0x0600CC9B RID: 52379 RVA: 0x0055BA5C File Offset: 0x00559C5C
		public Vector3 CalculateShotDirectionForIron(Vector3 localPosition, float CachedSpeedFactor, int calibrationRange)
		{
			AmmoTemplate defAmmoTemplate = this.Template.DefAmmoTemplate;
			float x = defAmmoTemplate.InitialSpeed * CachedSpeedFactor;
			GClass3735 gclass;
			EftBulletClass.FormTrajectory(Vector3.zero, new Vector3(x, 0f, 0f), defAmmoTemplate.BulletMassGram, defAmmoTemplate.BulletDiameterMilimeters, defAmmoTemplate.BallisticCoeficient, out gclass);
			float num = 0f;
			int i = 0;
			int num2 = gclass.MaxAllowedLength - 1;
			while (i <= num2)
			{
				int num3 = (i + num2) / 2;
				if (gclass[num3].position.magnitude < (float)calibrationRange && gclass[num3 + 1].position.magnitude > (float)calibrationRange)
				{
					num = gclass[num3].position.y;
					IL_FC:
					gclass.Reset();
					i = 0;
					num2 = gclass.MaxAllowedLength - 1;
					while (i <= num2)
					{
						int num4 = (i + num2) / 2;
						if (gclass[num4].position.x < (float)calibrationRange && gclass[num4 + 1].position.x > (float)calibrationRange)
						{
							num = gclass[num4].position.y;
							IL_19F:
							return new Vector3(0f, -1f, (localPosition.y - num) / localPosition.z);
						}
						if (gclass[num4].position.x > (float)calibrationRange && gclass[num4 + 1].position.x > (float)calibrationRange)
						{
							num2 = num4 - 1;
						}
						else
						{
							i = num4 + 1;
						}
					}
					goto IL_19F;
				}
				if (gclass[num3].position.magnitude > (float)calibrationRange && gclass[num3 + 1].position.magnitude > (float)calibrationRange)
				{
					num2 = num3 - 1;
				}
				else
				{
					i = num3 + 1;
				}
			}
			goto IL_FC;
		}

		// Token: 0x0600CC9C RID: 52380 RVA: 0x0055BC28 File Offset: 0x00559E28
		public Vector3 ZeroLevelPosition(Vector3 direction, Vector3 startPosition, float height, out float time)
		{
			AmmoTemplate defAmmoTemplate = this.Template.DefAmmoTemplate;
			float initialSpeed = defAmmoTemplate.InitialSpeed;
			Vector3 vector = direction * initialSpeed;
			Vector3 vector2 = vector;
			float num = EftBulletClass.TimeToLevel(height, vector.y);
			EftBulletClass.FormTrajectory(startPosition, vector, defAmmoTemplate.BulletMassGram, defAmmoTemplate.BulletDiameterMilimeters, defAmmoTemplate.BallisticCoeficient, out this.OpticTrajectoryInfosForAGS);
			time = num;
			Vector3 result;
			EftBulletClass.PredictedTrajectoryCalculation(out result, out vector2, this.OpticTrajectoryInfosForAGS, num);
			return result;
		}

		// Token: 0x170022C9 RID: 8905
		// (get) Token: 0x0600CC9D RID: 52381 RVA: 0x001FF021 File Offset: 0x001FD221
		public bool IsUnderbarrelWeapon
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170022CA RID: 8906
		// (get) Token: 0x0600CC9E RID: 52382 RVA: 0x001FF024 File Offset: 0x001FD224
		public Item Item
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170022CB RID: 8907
		// (get) Token: 0x0600CC9F RID: 52383 RVA: 0x001FF027 File Offset: 0x001FD227
		public WeaponTemplate WeaponTemplate
		{
			get
			{
				return this.Template;
			}
		}

		// Token: 0x170022CC RID: 8908
		// (get) Token: 0x0600CCA0 RID: 52384 RVA: 0x001FF02F File Offset: 0x001FD22F
		public override bool CanBePickedUp
		{
			get
			{
				return !this.Template.IsStationaryWeapon;
			}
		}

		// Token: 0x0600CCA1 RID: 52385 RVA: 0x001FF03F File Offset: 0x001FD23F
		public int GetCurrentMagazineCount_1()
		{
			return this.GetCurrentMagazineCount();
		}

		// Token: 0x170022CD RID: 8909
		// (get) Token: 0x0600CCA2 RID: 52386 RVA: 0x001FF047 File Offset: 0x001FD247
		public new WeaponTemplate Template
		{
			get
			{
				return base.GetTemplate<WeaponTemplate>();
			}
		}

		// Token: 0x170022CE RID: 8910
		// (get) Token: 0x0600CCA3 RID: 52387 RVA: 0x001FF04F File Offset: 0x001FD24F
		public Weapon.EFireMode SelectedFireMode
		{
			get
			{
				return this.FireMode.FireMode;
			}
		}

		// Token: 0x170022CF RID: 8911
		// (get) Token: 0x0600CCA4 RID: 52388 RVA: 0x001FF05C File Offset: 0x001FD25C
		public bool HasChambers
		{
			get
			{
				return this.Chambers.Length != 0;
			}
		}

		// Token: 0x170022D0 RID: 8912
		// (get) Token: 0x0600CCA5 RID: 52389 RVA: 0x0055BC98 File Offset: 0x00559E98
		public int ChamberAmmoCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.Chambers.Length; i++)
				{
					int num2 = num;
					AmmoItemClass ammoItemClass = this.Chambers[i].ContainedItem as AmmoItemClass;
					num = num2 + ((ammoItemClass == null || ammoItemClass.IsUsed) ? 0 : 1);
				}
				return num;
			}
		}

		// Token: 0x170022D1 RID: 8913
		// (get) Token: 0x0600CCA6 RID: 52390 RVA: 0x0055BCE0 File Offset: 0x00559EE0
		public int ShellsInWeaponCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.ShellsInChambers.Length; i++)
				{
					num += ((this.ShellsInChambers[i] != null) ? 1 : 0);
				}
				return num;
			}
		}

		// Token: 0x170022D2 RID: 8914
		// (get) Token: 0x0600CCA7 RID: 52391 RVA: 0x0055BD14 File Offset: 0x00559F14
		public int ShellsInChamberCount
		{
			get
			{
				int num = 0;
				for (int i = 0; i < this.Chambers.Length; i++)
				{
					int num2 = num;
					AmmoItemClass ammoItemClass = this.Chambers[i].ContainedItem as AmmoItemClass;
					num = num2 + ((ammoItemClass == null || !ammoItemClass.IsUsed) ? 0 : 1);
				}
				return num;
			}
		}

		// Token: 0x0600CCA8 RID: 52392 RVA: 0x0055BD5C File Offset: 0x00559F5C
		public override int GetHashSum()
		{
			int num = base.GetHashSum();
			if (this.Chambers == null)
			{
				return num;
			}
			if (this.Foldable != null)
			{
				num = num * 27 + this.Foldable.Folded.GetHashCode();
			}
			for (int i = 0; i < this.Chambers.Length; i++)
			{
				num = num * 23 + this.Chambers[i].GetHashSum();
			}
			return num;
		}

		// Token: 0x170022D3 RID: 8915
		// (get) Token: 0x0600CCA9 RID: 52393 RVA: 0x0055BDC0 File Offset: 0x00559FC0
		public IEnumerable<Mod> Mods
		{
			get
			{
				if (this.LastModsCalculateFrame == Time.frameCount)
				{
					return this.Mods_1;
				}
				this.Mods_1 = this.AllSlots.Select(new Func<Slot, Item>(Weapon.Class2392.class2392_0.method_23)).OfType<Mod>();
				this.LastModsCalculateFrame = Time.frameCount;
				return this.Mods_1;
			}
		}

		// Token: 0x0600CCAA RID: 52394 RVA: 0x0055BE28 File Offset: 0x0055A028
		public int GetModsHashSumWithoutMag()
		{
			int num = 0;
			foreach (Slot slot in this.Slots)
			{
				if (slot.ContainedItem != null && !(slot.ContainedItem is MagazineItemClass) && !(slot.ContainedItem is AmmoItemClass))
				{
					num += slot.ContainedItem.GetHashSum();
				}
			}
			return num;
		}

		// Token: 0x0600CCAB RID: 52395 RVA: 0x001FF068 File Offset: 0x001FD268
		[CanBeNull]
		public T GetFirstOrDefaultMod<T>()
		{
			return this.Mods.OfType<T>().FirstOrDefault<T>();
		}

		// Token: 0x170022D4 RID: 8916
		// (get) Token: 0x0600CCAC RID: 52396 RVA: 0x001FF07A File Offset: 0x001FD27A
		public override IEnumerable<Slot> AllSlots
		{
			get
			{
				return base.AllSlotsWithoutArrayInside.Concat(this.Chambers);
			}
		}

		// Token: 0x1400035F RID: 863
		// (add) Token: 0x0600CCAD RID: 52397 RVA: 0x0055BE84 File Offset: 0x0055A084
		// (remove) Token: 0x0600CCAE RID: 52398 RVA: 0x0055BEBC File Offset: 0x0055A0BC
		public event Func<Weapon.EMalfunctionState, bool> OnMalfunctionValidate;

		// Token: 0x170022D5 RID: 8917
		// (get) Token: 0x0600CCAF RID: 52399 RVA: 0x0055BEF4 File Offset: 0x0055A0F4
		// (set) Token: 0x0600CCB0 RID: 52400 RVA: 0x001FF08D File Offset: 0x001FD28D
		public AmmoTemplate[] ShellsInChambers
		{
			get
			{
				CylinderMagazineItemClass cylinderMagazineItemClass = this.GetCurrentMagazine() as CylinderMagazineItemClass;
				if (cylinderMagazineItemClass != null && this.ShellsInChambers_1.Length < cylinderMagazineItemClass.MaxCount)
				{
					this.ShellsInChambers_1 = new AmmoTemplate[cylinderMagazineItemClass.MaxCount];
				}
				return this.ShellsInChambers_1;
			}
			set
			{
				this.ShellsInChambers_1 = value;
			}
		}

		// Token: 0x0600CCB1 RID: 52401 RVA: 0x0055BF38 File Offset: 0x0055A138
		public void GetShellsIndexes(List<int> shellsIndexes)
		{
			shellsIndexes.Clear();
			for (int i = 0; i < this.ShellsInChambers_1.Length; i++)
			{
				if (this.ShellsInChambers_1[i] != null)
				{
					shellsIndexes.Add(i);
				}
			}
		}

		// Token: 0x0600CCB2 RID: 52402 RVA: 0x0055BF70 File Offset: 0x0055A170
		public int GetShellsInWeaponCount()
		{
			int num = 0;
			for (int i = 0; i < this.ShellsInChambers_1.Length; i++)
			{
				if (this.ShellsInChambers_1[i] != null)
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x170022D6 RID: 8918
		// (get) Token: 0x0600CCB3 RID: 52403 RVA: 0x0055BFA4 File Offset: 0x0055A1A4
		public bool HasShellsInChamberBarrelOnlyWeapon
		{
			get
			{
				AmmoTemplate[] shellsInChambers = this.ShellsInChambers;
				for (int i = 0; i < shellsInChambers.Length; i++)
				{
					if (shellsInChambers[i] != null)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x0600CCB4 RID: 52404 RVA: 0x0055BFD0 File Offset: 0x0055A1D0
		[CanBeNull]
		public Slot GetMagazineSlot()
		{
			Slot result;
			if ((result = this.MagSlotCache) == null)
			{
				result = (this.MagSlotCache = Array.Find<Slot>(this.Slots, new Predicate<Slot>(Weapon.Class2392.class2392_0.method_24)));
			}
			return result;
		}

		// Token: 0x0600CCB5 RID: 52405 RVA: 0x0055C01C File Offset: 0x0055A21C
		public bool HasMagazineWithBelt()
		{
			MagazineItemClass currentMagazine = this.GetCurrentMagazine();
			return currentMagazine != null && currentMagazine.IsMagazineWithBelt;
		}

		// Token: 0x0600CCB6 RID: 52406 RVA: 0x001FF096 File Offset: 0x001FD296
		public override MagazineItemClass GetCurrentMagazine()
		{
			Slot magazineSlot = this.GetMagazineSlot();
			return (MagazineItemClass)((magazineSlot != null) ? magazineSlot.ContainedItem : null);
		}

		// Token: 0x0600CCB7 RID: 52407 RVA: 0x001FF0AF File Offset: 0x001FD2AF
		public int GetCurrentMagazineCount()
		{
			MagazineItemClass currentMagazine = this.GetCurrentMagazine();
			if (currentMagazine == null)
			{
				return 0;
			}
			return currentMagazine.Count;
		}

		// Token: 0x0600CCB8 RID: 52408 RVA: 0x001FF0C2 File Offset: 0x001FD2C2
		public int GetMaxMagazineCount()
		{
			MagazineItemClass currentMagazine = this.GetCurrentMagazine();
			if (currentMagazine == null)
			{
				return 0;
			}
			return currentMagazine.MaxCount;
		}

		// Token: 0x0600CCB9 RID: 52409 RVA: 0x001FF0D5 File Offset: 0x001FD2D5
		[CanBeNull]
		public LauncherItemClass GetUnderbarrelWeapon()
		{
			Slot slot = this.AllSlots.FirstOrDefault(new Func<Slot, bool>(Weapon.Class2392.class2392_0.method_25));
			return ((slot != null) ? slot.ContainedItem : null) as LauncherItemClass;
		}

		// Token: 0x0600CCBA RID: 52410 RVA: 0x001FF112 File Offset: 0x001FD312
		[CanBeNull]
		public Slot GetLauncherSlot()
		{
			return this.AllSlots.FirstOrDefault(new Func<Slot, bool>(Weapon.Class2392.class2392_0.method_26));
		}

		// Token: 0x0600CCBB RID: 52411 RVA: 0x0055C03C File Offset: 0x0055A23C
		public override GStruct153 Apply([NotNull] TraderControllerClass itemController, [NotNull] Item item, int count, bool simulate)
		{
			Weapon.Struct893 @struct;
			@struct.itemController = itemController;
			if (!@struct.itemController.Examined(item))
			{
				return new GClass1551(item);
			}
			if (!@struct.itemController.Examined(this))
			{
				return new GClass1551(this);
			}
			Slot magazineSlot = this.GetMagazineSlot();
			MagazineItemClass magazineItemClass = item as MagazineItemClass;
			Error error;
			if (magazineItemClass != null && magazineSlot != null)
			{
				if (!magazineSlot.CanAccept(magazineItemClass))
				{
					return new Slot.GClass1579(magazineItemClass, magazineSlot);
				}
				ItemAddress itemAddress = magazineSlot.CreateItemAddress();
				IResult result = Weapon.smethod_1(itemAddress, ref @struct);
				if (result.Failed)
				{
					return new GClass1522(result.Error);
				}
				GStruct154<GClass3411> value = InteractionsHandlerClass.Move(magazineItemClass, itemAddress, @struct.itemController, simulate);
				if (value.Succeeded)
				{
					return value;
				}
				error = value.Error;
				Item containedItem = magazineSlot.ContainedItem;
				if (!GClass842.DisabledForNow && containedItem != null && GClass3396.CanSwap(magazineItemClass, magazineSlot))
				{
					return new GStruct153(null);
				}
			}
			else if (item is AmmoItemClass && this.IsMultiBarrel)
			{
				GStruct153 result2 = base.Apply(@struct.itemController, item, count, simulate);
				if (result2.Succeeded)
				{
					return result2;
				}
				return result2.Error;
			}
			else
			{
				GStruct153 result3 = base.Apply(@struct.itemController, item, count, simulate);
				if (result3.Succeeded)
				{
					return result3;
				}
				error = result3.Error;
				AmmoItemClass ammoItemClass = item as AmmoItemClass;
				if (ammoItemClass != null)
				{
					MagazineItemClass magazineItemClass2 = ((magazineSlot != null) ? magazineSlot.ContainedItem : null) as MagazineItemClass;
					if (magazineItemClass2 != null && this.SupportsInternalReload && magazineItemClass2.MaxCount > magazineItemClass2.Count && !this.Contains(ammoItemClass))
					{
						IResult result4 = Weapon.smethod_1(magazineSlot.CreateItemAddress(), ref @struct);
						if (result4.Failed)
						{
							return new GClass1522(result4.Error);
						}
						GStruct153 result5 = magazineItemClass2.ApplyWithoutRestrictions(@struct.itemController, ammoItemClass, count, simulate);
						if (result5.Succeeded)
						{
							return result5;
						}
						error = result5.Error;
						goto IL_1EC;
					}
				}
				return error;
			}
			IL_1EC:
			return error;
		}

		// Token: 0x170022D7 RID: 8919
		// (get) Token: 0x0600CCBC RID: 52412 RVA: 0x001FF13E File Offset: 0x001FD33E
		public Weapon.WeaponMalfunctionStateClass MalfState { get; } = new Weapon.WeaponMalfunctionStateClass();

		// Token: 0x0600CCBD RID: 52413 RVA: 0x0055C244 File Offset: 0x0055A444
		public void OnShot(float ammoBurnRatio, float ammoHeatFactor, float skillWeaponTreatmentFactor, BackendConfigSettingsClass.GClass1739 overheatSettings, float pastTime)
		{
			if (this.AllowOverheat)
			{
				float num;
				float currentOverheat = this.GetCurrentOverheat(pastTime, overheatSettings, out num);
				float num2;
				float shotOverheat = this.GetShotOverheat(ammoHeatFactor, overheatSettings.ModHeatFactor, out num2);
				this.MalfState.OverheatBarrelMoveDir = this.GetCurrentOverheatBarrelMove(pastTime, overheatSettings.BarrelMoveRndDuration);
				this.MalfState.LastShotOverheat = Mathf.Clamp(currentOverheat + shotOverheat, overheatSettings.MinOverheat, overheatSettings.MaxOverheat);
				this.MalfState.LastShotTime = pastTime;
			}
			else
			{
				this.MalfState.LastShotOverheat = 0f;
			}
			float num3 = Mathf.Clamp(this.MalfState.LastShotOverheat, overheatSettings.OverheatProblemsStart, overheatSettings.MaxOverheat) / 100f;
			float overheatFactor = Mathf.Lerp(overheatSettings.DurReduceMinMult, overheatSettings.DurReduceMaxMult, num3 - 1f);
			this.MalfState.OverheatBarrelMoveMult = (this.AllowOverheat ? Mathf.Lerp(0f, overheatSettings.BarrelMoveMaxMult, num3 - 1f) : 0f);
			if (this.Repairable.Durability > 0f)
			{
				float num4;
				this.Repairable.Durability -= this.GetDurabilityLossOnShot(ammoBurnRatio, overheatFactor, skillWeaponTreatmentFactor, out num4);
				this.Repairable.Durability = Mathf.Max(this.Repairable.Durability, 0f);
				this.Buff.TryDisableComponent(this.Repairable.Durability);
			}
			if (this.Repairable.Durability < 0f)
			{
				this.Repairable.Durability = 0f;
			}
			if (this.MalfState.LastShotOverheat >= overheatSettings.OverheatProblemsStart && this.Repairable.MaxDurability / 100f >= overheatSettings.OverheatWearLimit)
			{
				num3 -= 1f;
				float num5;
				if (Mathf.Abs(this.MalfState.LastShotOverheat - overheatSettings.MaxOverheat) <= Mathf.Epsilon)
				{
					num5 = UnityEngine.Random.Range(overheatSettings.MinWearOnMaxOverheat, overheatSettings.MaxWearOnMaxOverheat);
				}
				else
				{
					num5 = Mathf.Lerp(overheatSettings.MinWearOnOverheat, overheatSettings.MaxWearOnOverheat, num3);
				}
				if (this.Repairable.Durability < this.Repairable.MaxDurability - num5)
				{
					this.Repairable.MaxDurability = Mathf.Max(this.Repairable.MaxDurability - num5, overheatSettings.OverheatWearLimit * 100f);
				}
			}
			if (overheatSettings.EnableSlideOnMaxOverheat)
			{
				if (!this.MalfState.SlideOnOverheatReached && this.MalfState.LastShotOverheat >= overheatSettings.StartSlideOverheat)
				{
					this.MalfState.SlideOnOverheatReached = true;
				}
				if (this.MalfState.LastShotOverheat <= overheatSettings.FixSlideOverheat)
				{
					this.MalfState.SlideOnOverheatReached = false;
				}
			}
			if (this.MalfState.LastShotOverheat > overheatSettings.FirerateOverheatBorder)
			{
				if (!this.MalfState.OverheatFirerateMultInited)
				{
					this.MalfState.OverheatFirerateMultInited = true;
					this.MalfState.OverheatFirerateMult = UnityEngine.Random.Range(overheatSettings.FirerateReduceMinMult, overheatSettings.FirerateReduceMaxMult);
				}
			}
			else
			{
				this.MalfState.OverheatFirerateMult = 0f;
				this.MalfState.OverheatFirerateMultInited = false;
			}
			if (this.MalfState.LastShotOverheat >= overheatSettings.AutoshotMinOverheat)
			{
				if (!this.MalfState.AutoshotChanceInited)
				{
					float num6 = UnityEngine.Random.Range(0.05f, overheatSettings.AutoshotPossibilityDuration);
					bool flag = UnityEngine.Random.Range(0f, 1f) <= overheatSettings.AutoshotChance;
					this.MalfState.AutoshotTime = (flag ? (this.MalfState.LastShotTime + num6) : -1f);
					this.MalfState.AutoshotChanceInited = true;
					return;
				}
			}
			else
			{
				this.MalfState.AutoshotChanceInited = false;
				this.MalfState.AutoshotTime = -1f;
			}
		}

		// Token: 0x0600CCBE RID: 52414 RVA: 0x001FF146 File Offset: 0x001FD346
		public bool CanQuickdrawPistolAfterMalf(float pastTime, BackendConfigSettingsClass.GClass1738 malfSettings)
		{
			return pastTime - this.MalfState.LastMalfunctionTime < malfSettings.TimeToQuickdrawPistol;
		}

		// Token: 0x0600CCBF RID: 52415 RVA: 0x0055C604 File Offset: 0x0055A804
		public float GetCurrentOverheat(float pastTime, BackendConfigSettingsClass.GClass1739 overheatSettings, out float modsCoolFactor)
		{
			if (this.MalfState.LastShotOverheat <= 0f)
			{
				modsCoolFactor = 1f;
				return 0f;
			}
			modsCoolFactor = this.Template.CoolFactorGunMods;
			Weapon.PreallocatedMods.Clear();
			this.GetAllItemsNonAlloc(Weapon.PreallocatedMods, false, true);
			foreach (Mod mod in Weapon.PreallocatedMods)
			{
				modsCoolFactor *= mod.CoolFactor;
			}
			Weapon.PreallocatedMods.Clear();
			float num = modsCoolFactor * overheatSettings.ModCoolFactor;
			float num2 = pastTime - this.MalfState.LastShotTime;
			float lastShotOverheat = this.MalfState.LastShotOverheat;
			return Mathf.Clamp(lastShotOverheat - num2 * lastShotOverheat * this.CoolFactorGun * num / (lastShotOverheat - Mathf.Pow(lastShotOverheat / overheatSettings.MaxOverheat + overheatSettings.MaxOverheatCoolCoef * 0.0338f + 0.2925f, 9.667f - overheatSettings.MaxOverheatCoolCoef * -0.0668f)), overheatSettings.MinOverheat, overheatSettings.MaxOverheat);
		}

		// Token: 0x0600CCC0 RID: 52416 RVA: 0x0055C724 File Offset: 0x0055A924
		public float GetCurrentOverheat(float pastTime, BackendConfigSettingsClass.GClass1739 overheatSettings, List<Mod> weaponCurrentMods, out float modsCoolFactor)
		{
			if (this.MalfState.LastShotOverheat <= 0f)
			{
				modsCoolFactor = 1f;
				return 0f;
			}
			modsCoolFactor = this.Template.CoolFactorGunMods;
			foreach (Mod mod in weaponCurrentMods)
			{
				modsCoolFactor *= mod.CoolFactor;
			}
			float num = modsCoolFactor * overheatSettings.ModCoolFactor;
			float num2 = pastTime - this.MalfState.LastShotTime;
			float lastShotOverheat = this.MalfState.LastShotOverheat;
			return Mathf.Clamp(lastShotOverheat - num2 * lastShotOverheat * this.CoolFactorGun * num / (lastShotOverheat - Mathf.Pow(lastShotOverheat / overheatSettings.MaxOverheat + overheatSettings.MaxOverheatCoolCoef * 0.0338f + 0.2925f, 9.667f - overheatSettings.MaxOverheatCoolCoef * -0.0668f)), overheatSettings.MinOverheat, overheatSettings.MaxOverheat);
		}

		// Token: 0x0600CCC1 RID: 52417 RVA: 0x001FF15D File Offset: 0x001FD35D
		public Vector2 GetCurrentOverheatBarrelMove(float pastTime, float timeToChangeDir)
		{
			if (pastTime - this.MalfState.LastShotTime >= timeToChangeDir)
			{
				return UnityEngine.Random.insideUnitCircle;
			}
			return this.MalfState.OverheatBarrelMoveDir;
		}

		// Token: 0x0600CCC2 RID: 52418 RVA: 0x0055C824 File Offset: 0x0055AA24
		public float GetDurabilityLossOnShot(float ammoBurnRatio, float overheatFactor, float skillWeaponTreatmentFactor, out float modsBurnRatio)
		{
			modsBurnRatio = 1f;
			foreach (Mod mod in this.Mods)
			{
				modsBurnRatio *= mod.DurabilityBurnModificator;
			}
			return (float)this.Repairable.TemplateDurability / this.Template.OperatingResource * this.DurabilityBurnRatio * (modsBurnRatio * ammoBurnRatio) * overheatFactor * (1f - skillWeaponTreatmentFactor);
		}

		// Token: 0x0600CCC3 RID: 52419 RVA: 0x0055C8B0 File Offset: 0x0055AAB0
		public float GetShotOverheat(float ammoHeatFactor, float globalModHeatFactor, out float modsHeatFactor)
		{
			modsHeatFactor = ammoHeatFactor;
			foreach (Mod mod in this.Mods)
			{
				modsHeatFactor *= mod.HeatFactor;
			}
			return this.Template.HeatFactorByShot * modsHeatFactor * this.Template.HeatFactorGun * globalModHeatFactor;
		}

		// Token: 0x0600CCC4 RID: 52420 RVA: 0x001FF180 File Offset: 0x001FD380
		public bool ValidateMalfunction(Weapon.EMalfunctionState malfState)
		{
			return this.OnMalfunctionValidate == null || this.OnMalfunctionValidate(malfState);
		}

		// Token: 0x0600CCC6 RID: 52422 RVA: 0x001FF198 File Offset: 0x001FD398
		[CompilerGenerated]
		public Slot method_12(Slot x)
		{
			return new Slot(x, this);
		}

		// Token: 0x0600CCC7 RID: 52423 RVA: 0x001FF1A1 File Offset: 0x001FD3A1
		[CompilerGenerated]
		public float method_13()
		{
			return (float)Mathf.RoundToInt(this.Template.Ergonomics);
		}

		// Token: 0x0600CCC8 RID: 52424 RVA: 0x001FF1B4 File Offset: 0x001FD3B4
		[CompilerGenerated]
		public float method_14()
		{
			return this.ErgonomicsDelta;
		}

		// Token: 0x0600CCC9 RID: 52425 RVA: 0x0055C990 File Offset: 0x0055AB90
		[CompilerGenerated]
		public string method_15()
		{
			return Mathf.Clamp(this.ErgonomicsTotal, 0f, 100f).ToString("0.##");
		}

		// Token: 0x0600CCCA RID: 52426 RVA: 0x001FF1BC File Offset: 0x001FD3BC
		[CompilerGenerated]
		public float method_16()
		{
			return this.CenterOfImpactBase;
		}

		// Token: 0x0600CCCB RID: 52427 RVA: 0x0055C9C0 File Offset: 0x0055ABC0
		[CompilerGenerated]
		public float method_17()
		{
			float num = this.method_9((float)this.Repairable.TemplateDurability);
			float num2 = (this.GetBarrelDeviation() - num) / (this.Single_0 - num);
			return this.CenterOfImpactDelta + num2;
		}

		// Token: 0x0600CCCC RID: 52428 RVA: 0x0055C9FC File Offset: 0x0055ABFC
		[CompilerGenerated]
		public string method_18()
		{
			return (this.GetTotalCenterOfImpact(true) * this.GetBarrelDeviation() * 100f / 2.9089f).ToString("0.0#") + " " + "moa".Localized(null);
		}

		// Token: 0x0600CCCD RID: 52429 RVA: 0x001FF1C4 File Offset: 0x001FD3C4
		[CompilerGenerated]
		public float method_19()
		{
			return this.GetSightingRange();
		}

		// Token: 0x0600CCCE RID: 52430 RVA: 0x0055CA48 File Offset: 0x0055AC48
		[CompilerGenerated]
		public string method_20()
		{
			if (this.GetSightingRange() <= 0f)
			{
				return "N/A";
			}
			return this.GetSightingRange().ToString();
		}

		// Token: 0x0600CCCF RID: 52431 RVA: 0x001FF1CC File Offset: 0x001FD3CC
		[CompilerGenerated]
		public float method_21()
		{
			return this.Template.RecoilForceUp;
		}

		// Token: 0x0600CCD0 RID: 52432 RVA: 0x001FF1D9 File Offset: 0x001FD3D9
		[CompilerGenerated]
		public float method_22()
		{
			return this.RecoilDelta;
		}

		// Token: 0x0600CCD1 RID: 52433 RVA: 0x0055CA78 File Offset: 0x0055AC78
		[CompilerGenerated]
		public string method_23()
		{
			return Mathf.RoundToInt(this.Template.RecoilForceUp + this.Template.RecoilForceUp * this.RecoilDelta).ToString();
		}

		// Token: 0x0600CCD2 RID: 52434 RVA: 0x001FF1E1 File Offset: 0x001FD3E1
		[CompilerGenerated]
		public float method_24()
		{
			return this.Template.RecoilForceBack;
		}

		// Token: 0x0600CCD3 RID: 52435 RVA: 0x001FF1EE File Offset: 0x001FD3EE
		[CompilerGenerated]
		public float method_25()
		{
			return this.RecoilDelta;
		}

		// Token: 0x0600CCD4 RID: 52436 RVA: 0x0055CAB0 File Offset: 0x0055ACB0
		[CompilerGenerated]
		public string method_26()
		{
			return Mathf.RoundToInt(this.Template.RecoilForceBack + this.Template.RecoilForceBack * this.RecoilDelta).ToString();
		}

		// Token: 0x0600CCD5 RID: 52437 RVA: 0x001FF1F6 File Offset: 0x001FD3F6
		[CompilerGenerated]
		public float method_27()
		{
			return this.VelocityBase;
		}

		// Token: 0x0600CCD6 RID: 52438 RVA: 0x001FF1FE File Offset: 0x001FD3FE
		[CompilerGenerated]
		public float method_28()
		{
			return this.VelocityDelta;
		}

		// Token: 0x0600CCD7 RID: 52439 RVA: 0x0055CAE8 File Offset: 0x0055ACE8
		[CompilerGenerated]
		public string method_29()
		{
			return this.TotalVelocity.ToString("0") + " " + "m/s".Localized(null);
		}

		// Token: 0x0600CCD8 RID: 52440 RVA: 0x001FF206 File Offset: 0x001FD406
		[CompilerGenerated]
		public float method_30()
		{
			return (float)this.WeapFireType.Length;
		}

		// Token: 0x0600CCD9 RID: 52441 RVA: 0x001FF211 File Offset: 0x001FD411
		[CompilerGenerated]
		public string method_31()
		{
			return this.WeapFireType.CastToStringValue(", ", true);
		}

		// Token: 0x0600CCDA RID: 52442 RVA: 0x001FF224 File Offset: 0x001FD424
		[CompilerGenerated]
		public float method_32()
		{
			return (float)this.AmmoCaliber.Length;
		}

		// Token: 0x0600CCDB RID: 52443 RVA: 0x001FF232 File Offset: 0x001FD432
		[CompilerGenerated]
		public string method_33()
		{
			return this.AmmoCaliber.Localized(null);
		}

		// Token: 0x0600CCDC RID: 52444 RVA: 0x001FF240 File Offset: 0x001FD440
		[CompilerGenerated]
		public float method_34()
		{
			return (float)this.Template.bFirerate;
		}

		// Token: 0x0600CCDD RID: 52445 RVA: 0x001FF24E File Offset: 0x001FD44E
		[CompilerGenerated]
		public string method_35()
		{
			return this.Template.bFirerate.ToString() + " " + "rpm".Localized(null);
		}

		// Token: 0x0600CCDE RID: 52446 RVA: 0x001FF275 File Offset: 0x001FD475
		[CompilerGenerated]
		public float method_36()
		{
			return (float)this.Template.bEffDist;
		}

		// Token: 0x0600CCDF RID: 52447 RVA: 0x001FF283 File Offset: 0x001FD483
		[CompilerGenerated]
		public string method_37()
		{
			return this.Template.bEffDist.ToString() + " " + "meters".Localized(null);
		}

		// Token: 0x0600CCE0 RID: 52448 RVA: 0x001FF2AA File Offset: 0x001FD4AA
		[CompilerGenerated]
		[DebuggerHidden]
		public IEnumerable<IContainer> method_38()
		{
			return base.Containers;
		}

		// Token: 0x0600CCE1 RID: 52449 RVA: 0x0055CB20 File Offset: 0x0055AD20
		[CompilerGenerated]
		public static IResult smethod_1(ItemAddress itemAddress, ref Weapon.Struct893 struct893_0)
		{
			InventoryController inventoryController = struct893_0.itemController as InventoryController;
			if (inventoryController != null && inventoryController.Inventory.Equipment.ContainerSlots.Contains(itemAddress.Container) && struct893_0.itemController.SelectEvents(null).Any<GEventArgs1>())
			{
				return new FailedResult("Inventory/PlayerIsBusy", 0);
			}
			return SuccessfulResult.New;
		}

		// Token: 0x04009FA9 RID: 40873
		public const string WEAPON_CLASS_PISTOL = "pistol";

		// Token: 0x04009FAA RID: 40874
		public const float MOA_ON_100_METERS = 2.9089f;

		// Token: 0x04009FAB RID: 40875
		[NonSerialized]
		public const float ERGONOMICS_MIN = 0f;

		// Token: 0x04009FAC RID: 40876
		[NonSerialized]
		public const float ERGONOMICS_MAX = 100f;

		// Token: 0x04009FAD RID: 40877
		[GAttribute26]
		public readonly RepairableComponent Repairable;

		// Token: 0x04009FAE RID: 40878
		[GAttribute26]
		public readonly FoldableComponent Foldable;

		// Token: 0x04009FAF RID: 40879
		[GAttribute26]
		public readonly FireModeComponent FireMode;

		// Token: 0x04009FB0 RID: 40880
		[GAttribute26]
		public BuffComponent Buff;

		// Token: 0x04009FB2 RID: 40882
		[NonSerialized]
		public static IEnumerable<EItemInfoButton> WeaponInteractions = new List<EItemInfoButton>
		{
			EItemInfoButton.Modding,
			EItemInfoButton.EditBuild,
			EItemInfoButton.ApplyMagPreset,
			EItemInfoButton.Reload,
			EItemInfoButton.Load,
			EItemInfoButton.Unload,
			EItemInfoButton.UnloadAmmo,
			EItemInfoButton.Equip,
			EItemInfoButton.Unequip,
			EItemInfoButton.Disassemble
		};

		// Token: 0x04009FB3 RID: 40883
		[NonSerialized]
		public Vector3[] OpticCalibrationPoints;

		// Token: 0x04009FB4 RID: 40884
		[NonSerialized]
		public GClass3735 OpticTrajectoryInfosForAGS;

		// Token: 0x04009FB5 RID: 40885
		[NonSerialized]
		public Slot MagSlotCache;

		// Token: 0x04009FB6 RID: 40886
		[NonSerialized]
		public int LastModsCalculateFrame;

		// Token: 0x04009FB7 RID: 40887
		[NonSerialized]
		public IEnumerable<Mod> Mods_1;

		// Token: 0x04009FB8 RID: 40888
		public BindableStateClass<int> AimIndex = new BindableStateClass<int>();

		// Token: 0x04009FB9 RID: 40889
		public bool CompatibleAmmo;

		// Token: 0x04009FBA RID: 40890
		public bool Armed;

		// Token: 0x04009FBB RID: 40891
		public bool IsUnderBarrelDeviceActive;

		// Token: 0x04009FBD RID: 40893
		public bool CylinderHammerClosed;

		// Token: 0x04009FBE RID: 40894
		[NonSerialized]
		public AmmoTemplate[] ShellsInChambers_1;

		// Token: 0x04009FBF RID: 40895
		public const float OVERHEAT_PROBLEMS_START = 100f;

		// Token: 0x04009FC0 RID: 40896
		[NonSerialized]
		public static List<Mod> PreallocatedMods = new List<Mod>(63);

		// Token: 0x02003162 RID: 12642
		[Flags]
		public enum EFireMode : byte
		{
			// Token: 0x04010B08 RID: 68360
			fullauto = 0,
			// Token: 0x04010B09 RID: 68361
			single = 1,
			// Token: 0x04010B0A RID: 68362
			doublet = 2,
			// Token: 0x04010B0B RID: 68363
			burst = 3,
			// Token: 0x04010B0C RID: 68364
			doubleaction = 4,
			// Token: 0x04010B0D RID: 68365
			semiauto = 5,
			// Token: 0x04010B0E RID: 68366
			grenadeThrowing = 6,
			// Token: 0x04010B0F RID: 68367
			greanadePlanting = 7
		}

		// Token: 0x02003163 RID: 12643
		public enum EReloadMode
		{
			// Token: 0x04010B11 RID: 68369
			ExternalMagazine,
			// Token: 0x04010B12 RID: 68370
			InternalMagazine,
			// Token: 0x04010B13 RID: 68371
			OnlyBarrel,
			// Token: 0x04010B14 RID: 68372
			ExternalMagazineWithInternalReloadSupport
		}

		// Token: 0x02003164 RID: 12644
		public enum EMalfunctionState
		{
			// Token: 0x04010B16 RID: 68374
			None,
			// Token: 0x04010B17 RID: 68375
			Misfire,
			// Token: 0x04010B18 RID: 68376
			Jam,
			// Token: 0x04010B19 RID: 68377
			HardSlide,
			// Token: 0x04010B1A RID: 68378
			SoftSlide,
			// Token: 0x04010B1B RID: 68379
			Feed
		}

		// Token: 0x02003165 RID: 12645
		[Flags]
		public enum EMalfunctionSource
		{
			// Token: 0x04010B1D RID: 68381
			Durability = 0,
			// Token: 0x04010B1E RID: 68382
			Ammo = 1,
			// Token: 0x04010B1F RID: 68383
			Magazine = 2,
			// Token: 0x04010B20 RID: 68384
			Overheat = 4,
			// Token: 0x04010B21 RID: 68385
			ConsoleCommand = 8,
			// Token: 0x04010B22 RID: 68386
			Effect = 16
		}

		// Token: 0x02003166 RID: 12646
		public class WeaponMalfunctionStateClass
		{
			// Token: 0x1400049B RID: 1179
			// (add) Token: 0x060140CC RID: 82124 RVA: 0x006E1398 File Offset: 0x006DF598
			// (remove) Token: 0x060140CD RID: 82125 RVA: 0x006E13D0 File Offset: 0x006DF5D0
			public event Action OnStateChanged;

			// Token: 0x17003259 RID: 12889
			// (get) Token: 0x060140CE RID: 82126 RVA: 0x00251D5A File Offset: 0x0024FF5A
			public IEnumerable<string> PlayersWhoKnowAboutMalfunction
			{
				get
				{
					return this.PlayersWhoKnowAboutMalfunction_1;
				}
			}

			// Token: 0x1700325A RID: 12890
			// (get) Token: 0x060140CF RID: 82127 RVA: 0x00251D62 File Offset: 0x0024FF62
			public IEnumerable<string> PlayersWhoKnowMalfType
			{
				get
				{
					return this.PlayersWhoKnowMalfType_1;
				}
			}

			// Token: 0x1700325B RID: 12891
			// (get) Token: 0x060140D0 RID: 82128 RVA: 0x00251D6A File Offset: 0x0024FF6A
			public IDictionary<string, Weapon.EMalfunctionSource> PlayersReducedMalfChances
			{
				get
				{
					return this.PlayersReducedMalfChances_1;
				}
			}

			// Token: 0x1700325C RID: 12892
			// (get) Token: 0x060140D1 RID: 82129 RVA: 0x00251D72 File Offset: 0x0024FF72
			public bool IsAnyMalfExceptMisfire
			{
				get
				{
					return this.State_1 == Weapon.EMalfunctionState.Feed || this.State_1 == Weapon.EMalfunctionState.Jam || this.State_1 == Weapon.EMalfunctionState.HardSlide || this.State_1 == Weapon.EMalfunctionState.SoftSlide;
				}
			}

			// Token: 0x1700325D RID: 12893
			// (get) Token: 0x060140D2 RID: 82130 RVA: 0x00251D9A File Offset: 0x0024FF9A
			// (set) Token: 0x060140D3 RID: 82131 RVA: 0x00251DA2 File Offset: 0x0024FFA2
			public Weapon.EMalfunctionState State
			{
				get
				{
					return this.State_1;
				}
				set
				{
					if (this.State_1 == value)
					{
						return;
					}
					this.State_1 = value;
					Action onStateChanged = this.OnStateChanged;
					if (onStateChanged == null)
					{
						return;
					}
					onStateChanged();
				}
			}

			// Token: 0x1700325E RID: 12894
			// (get) Token: 0x060140D4 RID: 82132 RVA: 0x00251DC5 File Offset: 0x0024FFC5
			// (set) Token: 0x060140D5 RID: 82133 RVA: 0x00251DCD File Offset: 0x0024FFCD
			public Weapon.EMalfunctionSource Source { get; set; }

			// Token: 0x060140D6 RID: 82134 RVA: 0x00251DD6 File Offset: 0x0024FFD6
			public void ChangeStateSilent(Weapon.EMalfunctionState state)
			{
				this.State_1 = state;
			}

			// Token: 0x060140D7 RID: 82135 RVA: 0x00251DDF File Offset: 0x0024FFDF
			public bool IsKnownMalfunction(string profileId)
			{
				return this.State != Weapon.EMalfunctionState.None && this.PlayersWhoKnowAboutMalfunction_1.Contains(profileId);
			}

			// Token: 0x060140D8 RID: 82136 RVA: 0x00251DF7 File Offset: 0x0024FFF7
			public bool IsKnownMalfType(string profileId)
			{
				return this.State != Weapon.EMalfunctionState.None && this.PlayersWhoKnowMalfType_1.Contains(profileId);
			}

			// Token: 0x060140D9 RID: 82137 RVA: 0x00251E0F File Offset: 0x0025000F
			public void AddPlayerWhoKnowMalfunction(string playerId, bool clearRest = false)
			{
				if (clearRest)
				{
					this.PlayersWhoKnowAboutMalfunction_1.Clear();
				}
				else if (this.PlayersWhoKnowAboutMalfunction_1.Contains(playerId))
				{
					return;
				}
				this.PlayersWhoKnowAboutMalfunction_1.Add(playerId);
				Action onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged();
			}

			// Token: 0x060140DA RID: 82138 RVA: 0x006E1408 File Offset: 0x006DF608
			public void AddPlayerWhoKnowMalfType(string playerId)
			{
				if (this.PlayersWhoKnowMalfType_1.Contains(playerId))
				{
					return;
				}
				this.PlayersWhoKnowMalfType_1.Add(playerId);
				if (!this.PlayersWhoKnowAboutMalfunction_1.Contains(playerId))
				{
					this.PlayersWhoKnowAboutMalfunction_1.Add(playerId);
				}
				Action onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged();
			}

			// Token: 0x060140DB RID: 82139 RVA: 0x00251E4C File Offset: 0x0025004C
			public void ClearPlayersWhoKnow()
			{
				this.PlayersWhoKnowAboutMalfunction_1.Clear();
				this.PlayersWhoKnowMalfType_1.Clear();
				Action onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged();
			}

			// Token: 0x060140DC RID: 82140 RVA: 0x00251E74 File Offset: 0x00250074
			public void Repair()
			{
				this.State_1 = Weapon.EMalfunctionState.None;
				this.ClearPlayersWhoKnow();
			}

			// Token: 0x060140DD RID: 82141 RVA: 0x006E145C File Offset: 0x006DF65C
			public bool HasMalfReduceChance(string profileId, Weapon.EMalfunctionSource malfSource)
			{
				Weapon.EMalfunctionSource emalfunctionSource;
				return this.PlayersReducedMalfChances_1.TryGetValue(profileId, out emalfunctionSource) && emalfunctionSource.HasFlag(malfSource);
			}

			// Token: 0x060140DE RID: 82142 RVA: 0x006E148C File Offset: 0x006DF68C
			public void AddMalfReduceChance(string profileId, Weapon.EMalfunctionSource malfSource)
			{
				if (!this.PlayersReducedMalfChances_1.ContainsKey(profileId))
				{
					this.PlayersReducedMalfChances_1.Add(profileId, malfSource);
					return;
				}
				if ((this.PlayersReducedMalfChances_1[profileId] & malfSource) != malfSource)
				{
					Dictionary<string, Weapon.EMalfunctionSource> playersReducedMalfChances_ = this.PlayersReducedMalfChances_1;
					playersReducedMalfChances_[profileId] |= malfSource;
				}
			}

			// Token: 0x060140DF RID: 82143 RVA: 0x006E14E0 File Offset: 0x006DF6E0
			public void CopyFrom(GClass1917 descriptor, ItemFactoryClass itemFactory)
			{
				this.State_1 = (Weapon.EMalfunctionState)descriptor.Malfunction;
				this.LastShotOverheat = descriptor.LastShotOverheat;
				this.SlideOnOverheatReached = descriptor.SlideOnOverheatReached;
				this.LastShotTime = descriptor.LastShotTime;
				this.PlayersWhoKnowAboutMalfunction_1.Clear();
				this.PlayersWhoKnowAboutMalfunction_1.AddRange(descriptor.PlayersWhoKnowAboutMalfunction.Select(new Func<MongoID, string>(Weapon.WeaponMalfunctionStateClass.Class2391.class2391_0.method_0)));
				this.PlayersWhoKnowMalfType_1.Clear();
				this.PlayersWhoKnowMalfType_1.AddRange(descriptor.PlayersWhoKnowMalfType.Select(new Func<MongoID, string>(Weapon.WeaponMalfunctionStateClass.Class2391.class2391_0.method_1)));
				this.PlayersReducedMalfChances_1.Clear();
				foreach (KeyValuePair<MongoID, byte> keyValuePair in descriptor.PlayersReducedMalfChances)
				{
					MongoID mongoID;
					byte b;
					keyValuePair.Deconstruct(out mongoID, out b);
					MongoID mongoId = mongoID;
					byte value = b;
					this.PlayersReducedMalfChances_1.Add(mongoId, (Weapon.EMalfunctionSource)value);
				}
				MongoID? ammoToFireTemplateId = descriptor.AmmoToFireTemplateId;
				MongoID? ammoWillBeLoadedToChamberTemplateId = descriptor.AmmoWillBeLoadedToChamberTemplateId;
				MongoID? ammoMalfunctionedTemplateId = descriptor.AmmoMalfunctionedTemplateId;
				if (ammoToFireTemplateId != null)
				{
					this.AmmoToFire = (AmmoItemClass)itemFactory.CreateItem(MongoID.Generate(true), ammoToFireTemplateId.Value, null);
				}
				if (ammoWillBeLoadedToChamberTemplateId != null)
				{
					this.AmmoWillBeLoadedToChamber = (AmmoItemClass)itemFactory.CreateItem(MongoID.Generate(true), ammoWillBeLoadedToChamberTemplateId.Value, null);
				}
				if (ammoMalfunctionedTemplateId != null)
				{
					this.MalfunctionedAmmo = (AmmoItemClass)itemFactory.CreateItem(MongoID.Generate(true), ammoMalfunctionedTemplateId.Value, null);
				}
				Action onStateChanged = this.OnStateChanged;
				if (onStateChanged == null)
				{
					return;
				}
				onStateChanged();
			}

			// Token: 0x04010B24 RID: 68388
			public AmmoItemClass AmmoToFire;

			// Token: 0x04010B25 RID: 68389
			public AmmoItemClass AmmoWillBeLoadedToChamber;

			// Token: 0x04010B26 RID: 68390
			public AmmoItemClass MalfunctionedAmmo;

			// Token: 0x04010B27 RID: 68391
			public float LastShotOverheat;

			// Token: 0x04010B28 RID: 68392
			public float LastShotTime;

			// Token: 0x04010B29 RID: 68393
			public float LastMalfunctionTime;

			// Token: 0x04010B2A RID: 68394
			public float OverheatBarrelMoveMult;

			// Token: 0x04010B2B RID: 68395
			public Vector2 OverheatBarrelMoveDir;

			// Token: 0x04010B2C RID: 68396
			public float OverheatFirerateMult;

			// Token: 0x04010B2D RID: 68397
			public bool OverheatFirerateMultInited;

			// Token: 0x04010B2E RID: 68398
			public bool SlideOnOverheatReached;

			// Token: 0x04010B2F RID: 68399
			public bool AutoshotChanceInited;

			// Token: 0x04010B30 RID: 68400
			public float AutoshotTime;

			// Token: 0x04010B31 RID: 68401
			[NonSerialized]
			public Weapon.EMalfunctionState State_1;

			// Token: 0x04010B32 RID: 68402
			[NonSerialized]
			public List<string> PlayersWhoKnowAboutMalfunction_1 = new List<string>(3);

			// Token: 0x04010B33 RID: 68403
			[NonSerialized]
			public List<string> PlayersWhoKnowMalfType_1 = new List<string>(3);

			// Token: 0x04010B34 RID: 68404
			[NonSerialized]
			public Dictionary<string, Weapon.EMalfunctionSource> PlayersReducedMalfChances_1 = new Dictionary<string, Weapon.EMalfunctionSource>(3);

			// Token: 0x02003AAC RID: 15020
			[CompilerGenerated]
			[Serializable]
			public class Class2391
			{
				// Token: 0x06016186 RID: 90502 RVA: 0x00269998 File Offset: 0x00267B98
				public string method_0(MongoID id)
				{
					return id.ToString();
				}

				// Token: 0x06016187 RID: 90503 RVA: 0x002699A7 File Offset: 0x00267BA7
				public string method_1(MongoID id)
				{
					return id.ToString();
				}

				// Token: 0x04012BD6 RID: 76758
				public static readonly Weapon.WeaponMalfunctionStateClass.Class2391 class2391_0 = new Weapon.WeaponMalfunctionStateClass.Class2391();

				// Token: 0x04012BD7 RID: 76759
				public static Func<MongoID, string> func_0;

				// Token: 0x04012BD8 RID: 76760
				public static Func<MongoID, string> func_1;
			}
		}

		// Token: 0x02003167 RID: 12647
		[CompilerGenerated]
		[Serializable]
		public class Class2392
		{
			// Token: 0x060140E3 RID: 82147 RVA: 0x00251EC3 File Offset: 0x002500C3
			public EItemAttributeDisplayType method_0()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x060140E4 RID: 82148 RVA: 0x00251EC6 File Offset: 0x002500C6
			public EItemAttributeDisplayType method_1()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x060140E5 RID: 82149 RVA: 0x00251EC9 File Offset: 0x002500C9
			public EItemAttributeDisplayType method_2()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x060140E6 RID: 82150 RVA: 0x00251ECC File Offset: 0x002500CC
			public EItemAttributeDisplayType method_3()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x060140E7 RID: 82151 RVA: 0x00251ECF File Offset: 0x002500CF
			public EItemAttributeDisplayType method_4()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x060140E8 RID: 82152 RVA: 0x00251ED2 File Offset: 0x002500D2
			public EItemAttributeDisplayType method_5()
			{
				return EItemAttributeDisplayType.FullBar;
			}

			// Token: 0x060140E9 RID: 82153 RVA: 0x00251ED5 File Offset: 0x002500D5
			public EItemAttributeDisplayType method_6()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x060140EA RID: 82154 RVA: 0x00251ED8 File Offset: 0x002500D8
			public EItemAttributeDisplayType method_7()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x060140EB RID: 82155 RVA: 0x00251EDB File Offset: 0x002500DB
			public EItemAttributeDisplayType method_8()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x060140EC RID: 82156 RVA: 0x00251EDE File Offset: 0x002500DE
			public EItemAttributeDisplayType method_9()
			{
				return EItemAttributeDisplayType.Compact;
			}

			// Token: 0x060140ED RID: 82157 RVA: 0x00251EE1 File Offset: 0x002500E1
			public bool method_10(Mod mod)
			{
				return !(mod is StockItemClass);
			}

			// Token: 0x060140EE RID: 82158 RVA: 0x00251EEF File Offset: 0x002500EF
			public float method_11(Mod mod)
			{
				return mod.Template.Recoil;
			}

			// Token: 0x060140EF RID: 82159 RVA: 0x00251EFC File Offset: 0x002500FC
			public float method_12(Mod mod)
			{
				return mod.Template.Recoil;
			}

			// Token: 0x060140F0 RID: 82160 RVA: 0x00251F09 File Offset: 0x00250109
			public bool method_13(Mod mod)
			{
				return mod is StockItemClass;
			}

			// Token: 0x060140F1 RID: 82161 RVA: 0x00251F14 File Offset: 0x00250114
			public float method_14(Mod mod)
			{
				return mod.Template.Recoil;
			}

			// Token: 0x060140F2 RID: 82162 RVA: 0x00251F21 File Offset: 0x00250121
			public float method_15(Mod mod)
			{
				return mod.Template.Ergonomics;
			}

			// Token: 0x060140F3 RID: 82163 RVA: 0x00251F2E File Offset: 0x0025012E
			public float method_16(Mod x)
			{
				return x.SightingRange;
			}

			// Token: 0x060140F4 RID: 82164 RVA: 0x00251F36 File Offset: 0x00250136
			public bool method_17(Slot x)
			{
				return x.ID.Contains("mod_tactical");
			}

			// Token: 0x060140F5 RID: 82165 RVA: 0x00251F48 File Offset: 0x00250148
			public bool method_18(Slot x)
			{
				return x.ContainedItem == null;
			}

			// Token: 0x060140F6 RID: 82166 RVA: 0x00251F53 File Offset: 0x00250153
			public int method_19(Mod mod)
			{
				return mod.Accuracy;
			}

			// Token: 0x060140F7 RID: 82167 RVA: 0x00251F5B File Offset: 0x0025015B
			public bool method_20(Mod mod)
			{
				return mod is StockItemClass;
			}

			// Token: 0x060140F8 RID: 82168 RVA: 0x00251F66 File Offset: 0x00250166
			public float method_21(Mod mod)
			{
				return mod.Template.Velocity;
			}

			// Token: 0x060140F9 RID: 82169 RVA: 0x00251F73 File Offset: 0x00250173
			public bool method_22(Slot x)
			{
				return !x.ID.StartsWith("chamber");
			}

			// Token: 0x060140FA RID: 82170 RVA: 0x00251F88 File Offset: 0x00250188
			public Item method_23(Slot slot)
			{
				return slot.ContainedItem;
			}

			// Token: 0x060140FB RID: 82171 RVA: 0x006E16CC File Offset: 0x006DF8CC
			public bool method_24(Slot x)
			{
				return x.ID == EWeaponModType.mod_magazine.ToString();
			}

			// Token: 0x060140FC RID: 82172 RVA: 0x00251F90 File Offset: 0x00250190
			public bool method_25(Slot slot)
			{
				return slot.ContainedItem is LauncherItemClass;
			}

			// Token: 0x060140FD RID: 82173 RVA: 0x00251FA0 File Offset: 0x002501A0
			public bool method_26(Slot slot)
			{
				return slot.ContainedItem is LauncherItemClass;
			}

			// Token: 0x04010B36 RID: 68406
			public static readonly Weapon.Class2392 class2392_0 = new Weapon.Class2392();

			// Token: 0x04010B37 RID: 68407
			public static Func<EItemAttributeDisplayType> func_0;

			// Token: 0x04010B38 RID: 68408
			public static Func<EItemAttributeDisplayType> func_1;

			// Token: 0x04010B39 RID: 68409
			public static Func<EItemAttributeDisplayType> func_2;

			// Token: 0x04010B3A RID: 68410
			public static Func<EItemAttributeDisplayType> func_3;

			// Token: 0x04010B3B RID: 68411
			public static Func<EItemAttributeDisplayType> func_4;

			// Token: 0x04010B3C RID: 68412
			public static Func<EItemAttributeDisplayType> func_5;

			// Token: 0x04010B3D RID: 68413
			public static Func<EItemAttributeDisplayType> func_6;

			// Token: 0x04010B3E RID: 68414
			public static Func<EItemAttributeDisplayType> func_7;

			// Token: 0x04010B3F RID: 68415
			public static Func<EItemAttributeDisplayType> func_8;

			// Token: 0x04010B40 RID: 68416
			public static Func<EItemAttributeDisplayType> func_9;

			// Token: 0x04010B41 RID: 68417
			public static Func<Mod, bool> func_10;

			// Token: 0x04010B42 RID: 68418
			public static Func<Mod, float> func_11;

			// Token: 0x04010B43 RID: 68419
			public static Func<Mod, float> func_12;

			// Token: 0x04010B44 RID: 68420
			public static Func<Mod, bool> func_13;

			// Token: 0x04010B45 RID: 68421
			public static Func<Mod, float> func_14;

			// Token: 0x04010B46 RID: 68422
			public static Func<Mod, float> func_15;

			// Token: 0x04010B47 RID: 68423
			public static Func<Mod, float> func_16;

			// Token: 0x04010B48 RID: 68424
			public static Func<Slot, bool> func_17;

			// Token: 0x04010B49 RID: 68425
			public static Func<Slot, bool> func_18;

			// Token: 0x04010B4A RID: 68426
			public static Func<Mod, int> func_19;

			// Token: 0x04010B4B RID: 68427
			public static Func<Mod, bool> func_20;

			// Token: 0x04010B4C RID: 68428
			public static Func<Mod, float> func_21;

			// Token: 0x04010B4D RID: 68429
			public static Func<Slot, bool> func_22;

			// Token: 0x04010B4E RID: 68430
			public static Func<Slot, Item> func_23;

			// Token: 0x04010B4F RID: 68431
			public static Predicate<Slot> predicate_0;

			// Token: 0x04010B50 RID: 68432
			public static Func<Slot, bool> func_24;

			// Token: 0x04010B51 RID: 68433
			public static Func<Slot, bool> func_25;
		}

		// Token: 0x02003168 RID: 12648
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct893
		{
			// Token: 0x04010B52 RID: 68434
			public TraderControllerClass itemController;
		}
	}
}
