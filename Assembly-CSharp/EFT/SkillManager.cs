using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT
{
	// Token: 0x020011D5 RID: 4565
	public class SkillManager : IInventoryProfileSkillInfo
	{
		// Token: 0x06008F2F RID: 36655 RVA: 0x004A6B94 File Offset: 0x004A4D94
		public SkillManager.GClass2250 GetWeaponInfo(Item weapon)
		{
			Type type = weapon.GetType();
			if (typeof(GClass3308).IsAssignableFrom(type))
			{
				type = typeof(GClass3308);
			}
			float num = 0f;
			float num2 = 0f;
			float x = 0f;
			float deltaErgonomics = 0f;
			float value = this.RecoilControlImprove.Value;
			bool maxed = false;
			float doubleActionRecoilReduce = 0f;
			bool flag = false;
			float mountingBonusErgo = 0f;
			float bipodBonusErgo = 0f;
			if (this.WeaponBuffs.ContainsKey(type))
			{
				Dictionary<EBuffId, SkillManager.SkillBuffClass> dictionary = this.WeaponBuffs[type];
				num2 = dictionary[EBuffId.WeaponReloadBuff].Value + this.BotReloadSpeed;
				num = dictionary[EBuffId.WeaponSwapBuff].Value;
				x = dictionary[EBuffId.WeaponRecoilBuff].Value;
				deltaErgonomics = dictionary[EBuffId.WeaponErgonomicsBuff].Value;
				maxed = (dictionary[EBuffId.WeaponDoubleMastering].Value > 1f);
				doubleActionRecoilReduce = dictionary[EBuffId.WeaponDoubleActionRecoilReduceBuff].Value;
				mountingBonusErgo = dictionary[EBuffId.MountingErgonomicsGainPerLevel].Value;
				bipodBonusErgo = dictionary[EBuffId.BipodErgonomicsGainPerLevel].Value;
			}
			else
			{
				Type type2 = type;
				Debug.Log(((type2 != null) ? type2.ToString() : null) + "<color=yellow> has no buffs</color>");
			}
			if (this.WeaponBoolenBuffs.ContainsKey(type))
			{
				flag = this.WeaponBoolenBuffs[type][EBuffId.DrawElite];
			}
			MasterSkillClass mastering = this.GetMastering(weapon.TemplateId);
			int num3 = (mastering != null) ? mastering.Level : 0;
			return new SkillManager.GClass2250
			{
				DeltaErgonomics = deltaErgonomics,
				SwapSpeed = 1f + num,
				ReloadSpeed = 1f + num2,
				RecoilSupression = new Vector2(x, value),
				FixSpeed = 1f + this.TroubleFixing.Value,
				AimMovementSpeed = (float)num3 * 0.05f,
				Maxed = maxed,
				AimSpeed = this.DrawSpeed,
				StiffDraw = (this.DrawElite || flag),
				DoubleActionRecoilReduce = doubleActionRecoilReduce,
				MountingBonusErgo = mountingBonusErgo,
				BipodBonusErgo = bipodBonusErgo
			};
		}

		// Token: 0x06008F30 RID: 36656 RVA: 0x004A6DB8 File Offset: 0x004A4FB8
		public SkillManager.SkillBuffAbstractClass[] GetWeaponBuffs(Type ofType)
		{
			SkillManager.SkillBuffClass skillBuffClass = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.WeaponReloadBuff
			}.PerLevel(0.004f);
			SkillManager.SkillBuffClass skillBuffClass2 = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.WeaponSwapBuff
			}.PerLevel(0.008f);
			SkillManager.SkillBuffClass skillBuffClass3 = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.WeaponRecoilBuff
			}.PerLevel(this.Settings.WeaponSkillRecoilBonusPerLevel);
			SkillManager.SkillBuffClass skillBuffClass4 = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.WeaponErgonomicsBuff
			}.PerLevel(0.002f);
			SkillManager.SkillBuffClass skillBuffClass5 = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.WeaponDoubleActionRecoilReduceBuff,
				HidenForPlayers = true
			}.PerLevel(0.01f);
			SkillManager.SkillBuffClass skillBuffClass6 = new SkillManager.SkillBuffClass();
			skillBuffClass6.Id = EBuffId.WeaponDoubleMastering;
			skillBuffClass6.BuffType = SkillManager.EBuffType.Elite;
			SkillManager.SkillBuffClass skillBuffClass7 = skillBuffClass6.Custom(new Func<int, float>(SkillManager.Class1434.class1434_0.method_0)).Elite(2f).Default(1f);
			SkillManager.GClass2257 gclass = new SkillManager.GClass2257
			{
				Id = EBuffId.DrawElite,
				BuffType = SkillManager.EBuffType.Elite
			};
			SkillManager.SkillBuffClass skillBuffClass8 = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.MountingErgonomicsGainPerLevel,
				HidenForPlayers = true
			}.PerLevel(this.Settings.MountingErgonomicsBonusPerLevel);
			SkillManager.SkillBuffClass skillBuffClass9 = new SkillManager.SkillBuffClass
			{
				Id = EBuffId.BipodErgonomicsGainPerLevel,
				HidenForPlayers = true
			}.PerLevel(this.Settings.BipodErgonomicsBonusPerLevel);
			this.WeaponBoolenBuffs.Add(ofType, new Dictionary<EBuffId, SkillManager.GClass2257>
			{
				{
					EBuffId.DrawElite,
					gclass
				}
			});
			this.WeaponBuffs.Add(ofType, new Dictionary<EBuffId, SkillManager.SkillBuffClass>
			{
				{
					EBuffId.WeaponReloadBuff,
					skillBuffClass
				},
				{
					EBuffId.WeaponSwapBuff,
					skillBuffClass2
				},
				{
					EBuffId.WeaponRecoilBuff,
					skillBuffClass3
				},
				{
					EBuffId.WeaponErgonomicsBuff,
					skillBuffClass4
				},
				{
					EBuffId.WeaponDoubleMastering,
					skillBuffClass7
				},
				{
					EBuffId.WeaponDoubleActionRecoilReduceBuff,
					skillBuffClass5
				},
				{
					EBuffId.MountingErgonomicsGainPerLevel,
					skillBuffClass8
				},
				{
					EBuffId.BipodErgonomicsGainPerLevel,
					skillBuffClass9
				}
			});
			return new SkillManager.SkillBuffAbstractClass[]
			{
				skillBuffClass,
				skillBuffClass2,
				skillBuffClass3,
				skillBuffClass7,
				skillBuffClass5,
				skillBuffClass4,
				gclass,
				skillBuffClass8,
				skillBuffClass9
			};
		}

		// Token: 0x06008F31 RID: 36657 RVA: 0x001D7EBE File Offset: 0x001D60BE
		public float GetBuffedGrenadeExpense(float raw)
		{
			if (!this.ThrowingEliteBuff)
			{
				return raw - raw * this.ThrowingEnergyExpenses;
			}
			return 0f;
		}

		// Token: 0x06008F32 RID: 36658 RVA: 0x004A6FAC File Offset: 0x004A51AC
		public void method_0()
		{
			float[][] array = new float[][]
			{
				this.Settings.Pistol.ArrayValues(),
				this.Settings.Shotgun.ArrayValues(),
				this.Settings.Assault.ArrayValues(),
				this.Settings.Sniper.ArrayValues(),
				this.Settings.DMR.ArrayValues(),
				this.Settings.Revolver.ArrayValues()
			};
			this.Pistol = new WeaponSkillClass(this, ESkillId.Pistol, typeof(PistolItemClass), array[0]);
			this.Revolver = new WeaponSkillClass(this, ESkillId.Revolver, typeof(RevolverItemClass), array[5]);
			this.SMG = new WeaponSkillClass(this, ESkillId.SMG, typeof(SmgItemClass), array[2]);
			this.Assault = new WeaponSkillClass(this, ESkillId.Assault, typeof(GClass3308), array[2]);
			this.Shotgun = new WeaponSkillClass(this, ESkillId.Shotgun, typeof(ShotgunItemClass), array[1]);
			this.Sniper = new WeaponSkillClass(this, ESkillId.Sniper, typeof(SniperRifleItemClass), array[3]);
			this.LMG = new WeaponSkillClass(this, ESkillId.LMG, typeof(MachineGunItemClass), array[2]);
			this.HMG = new WeaponSkillClass(this, ESkillId.HMG, typeof(int), array[2]);
			this.Launcher = new WeaponSkillClass(this, ESkillId.Launcher, typeof(LauncherItemClass), array[0]);
			this.AttachedLauncher = new WeaponSkillClass(this, ESkillId.AttachedLauncher, typeof(float), array[0]);
			this.Melee = new WeaponSkillClass(this, ESkillId.Melee, typeof(KnifeItemClass), array[0]);
			this.DMR = new WeaponSkillClass(this, ESkillId.DMR, typeof(MarksmanRifleItemClass), array[4]);
			this.Throwing = new SkillClass(this, ESkillId.Throwing, ESkillClass.Combat, new SkillManager.SkillActionClass[]
			{
				this.ThrowAction.Factor(this.Settings.Throwing.ThrowAction, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.ThrowingStrengthBuff.PerLevel(0.005f),
				this.ThrowingEnergyExpenses.PerLevel(0.01f),
				this.ThrowingEliteBuff
			});
			this.RecoilControl = new SkillClass(this, ESkillId.RecoilControl, ESkillClass.Combat, Array.Empty<SkillManager.SkillActionClass>(), new SkillManager.SkillBuffAbstractClass[]
			{
				this.RecoilControlImprove.PerLevel(this.Settings.RecoilControl.RecoilBonusPerLevel)
			});
			this.AimDrills = new SkillClass(this, ESkillId.AimDrills, ESkillClass.Combat, new SkillManager.SkillActionClass[]
			{
				this.WeaponShotAction.Where(new Func<Item, bool>(this.method_8)).Factor(this.Settings.AimDrills.WeaponShotAction, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.DrawSpeed.Max(0.5f),
				this.DrawElite,
				this.DrawTremor,
				this.DrawSound.Max(0.5f)
			});
			this.TroubleShooting = new SkillClass(this, ESkillId.TroubleShooting, ESkillClass.Combat, new SkillManager.SkillActionClass[]
			{
				this.WeaponFixAction.Factor(this.Settings.TroubleShooting.SkillPointsPerMalfFix, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.TroubleFixing.PerLevel(this.Settings.TroubleShooting.MalfRepairSpeedBonusPerLevel),
				this.TroubleFixingExamineMalfElite,
				this.TroubleFixingDurElite,
				this.TroubleFixingMagElite,
				this.TroubleFixingAmmoElite
			});
		}

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06008F33 RID: 36659 RVA: 0x001D7EE2 File Offset: 0x001D60E2
		public float CarryingWeightRelativeModifier
		{
			get
			{
				return 1f + this.StrengthBuffLiftWeightInc;
			}
		}

		// Token: 0x1400021A RID: 538
		// (add) Token: 0x06008F34 RID: 36660 RVA: 0x004A7318 File Offset: 0x004A5518
		// (remove) Token: 0x06008F35 RID: 36661 RVA: 0x004A7350 File Offset: 0x004A5550
		public event Action<AbstractSkillClass> OnSkillLevelChanged;

		// Token: 0x1400021B RID: 539
		// (add) Token: 0x06008F36 RID: 36662 RVA: 0x004A7388 File Offset: 0x004A5588
		// (remove) Token: 0x06008F37 RID: 36663 RVA: 0x004A73C0 File Offset: 0x004A55C0
		public event Action<MasterSkillClass> WeaponMastered;

		// Token: 0x1400021C RID: 540
		// (add) Token: 0x06008F38 RID: 36664 RVA: 0x004A73F8 File Offset: 0x004A55F8
		// (remove) Token: 0x06008F39 RID: 36665 RVA: 0x004A7430 File Offset: 0x004A5630
		public event Action<AbstractSkillClass> OnSkillExperienceChanged;

		// Token: 0x1400021D RID: 541
		// (add) Token: 0x06008F3A RID: 36666 RVA: 0x004A7468 File Offset: 0x004A5668
		// (remove) Token: 0x06008F3B RID: 36667 RVA: 0x004A74A0 File Offset: 0x004A56A0
		public event Action<MasterSkillClass> OnMasteringExperienceChanged;

		// Token: 0x1400021E RID: 542
		// (add) Token: 0x06008F3C RID: 36668 RVA: 0x004A74D8 File Offset: 0x004A56D8
		// (remove) Token: 0x06008F3D RID: 36669 RVA: 0x004A7510 File Offset: 0x004A5710
		public event Action<MasterSkillClass> NewWeaponMastered;

		// Token: 0x06008F3E RID: 36670 RVA: 0x004A7548 File Offset: 0x004A5748
		public SkillManager(SkillsDescriptorClass descriptor) : this()
		{
			foreach (SkillsDescriptorClass.GClass2225 gclass in descriptor.Common.EmptyIfNull<SkillsDescriptorClass.GClass2225>())
			{
				SkillClass skill = this.GetSkill(gclass.Id);
				if (skill != null)
				{
					skill.UpdateFromInfo(gclass);
				}
			}
			BackendConfigSettingsClass.GClass1734[] mastering = Singleton<BackendConfigSettingsClass>.Instance.Mastering;
			using (IEnumerator<SkillsDescriptorClass.GClass2226> enumerator2 = descriptor.Mastering.EmptyIfNull<SkillsDescriptorClass.GClass2226>().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					SkillManager.Class1435 @class = new SkillManager.Class1435();
					@class.mastering = enumerator2.Current;
					this.MasterNewWeapon(mastering.FirstOrDefault(new Func<BackendConfigSettingsClass.GClass1734, bool>(@class.method_0)), @class.mastering.Progress);
				}
			}
		}

		// Token: 0x06008F3F RID: 36671 RVA: 0x004A762C File Offset: 0x004A582C
		public SkillManager()
		{
			this.method_3();
			this.method_2();
			this.method_4();
			this.method_0();
			this.method_7();
			this.DisplayList = new SkillClass[]
			{
				this.Endurance,
				this.Strength,
				this.Vitality,
				this.Health,
				this.StressResistance,
				this.Metabolism,
				this.Immunity,
				this.Perception,
				this.Intellect,
				this.Attention,
				this.Charisma,
				this.Pistol,
				this.Revolver,
				this.SMG,
				this.Assault,
				this.Shotgun,
				this.Sniper,
				this.LMG,
				this.HMG,
				this.Launcher,
				this.AttachedLauncher,
				this.Throwing,
				this.Melee,
				this.DMR,
				this.AimDrills,
				this.TroubleShooting,
				this.Surgery,
				this.CovertMovement,
				this.Search,
				this.MagDrills,
				this.FieldMedicine,
				this.FirstAid,
				this.LightVests,
				this.HeavyVests,
				this.NightOps,
				this.SilentOps,
				this.WeaponTreatment,
				this.Auctions,
				this.Cleanoperations,
				this.Shadowconnections,
				this.Taskperformance,
				this.Crafting,
				this.HideoutManagement
			};
			this.Skills = new SkillClass[]
			{
				this.BotReload,
				this.BotSoundGoef
			}.Concat(this.DisplayList).ToArray<SkillClass>();
			SkillClass[] skills = this.Skills;
			for (int i = 0; i < skills.Length; i++)
			{
				SkillManager.Class1436 @class = new SkillManager.Class1436();
				@class.skillManager_0 = this;
				@class.skill = skills[i];
				this.Unsubscribers.Add(@class.skill.SkillLevelChanged.Subscribe(new Action(@class.method_0)));
				this.Unsubscribers.Add(@class.skill.SkillExperienceChanged.Subscribe(new Action(@class.method_1)));
			}
			this.method_1();
		}

		// Token: 0x06008F40 RID: 36672 RVA: 0x001D7EF5 File Offset: 0x001D60F5
		public void Init(BonusController bonusController)
		{
			this.BonusController = bonusController;
		}

		// Token: 0x06008F41 RID: 36673 RVA: 0x004A8584 File Offset: 0x004A6784
		public void StartClientMode()
		{
			SkillClass[] skills = this.Skills;
			for (int i = 0; i < skills.Length; i++)
			{
				skills[i].Unsubscribe();
			}
			foreach (KeyValuePair<string, MasterSkillClass> keyValuePair in this.Mastering)
			{
				string text;
				MasterSkillClass masterSkillClass;
				keyValuePair.Deconstruct(out text, out masterSkillClass);
				masterSkillClass.Unsubscribe();
			}
		}

		// Token: 0x06008F42 RID: 36674 RVA: 0x004A8600 File Offset: 0x004A6800
		public float GetEffectiveness(int skillPointsEarned)
		{
			BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
			int skillFreshPoints = instance.SkillFreshPoints;
			int num = instance.SkillFreshPoints + instance.SkillPointsBeforeFatigue;
			if (skillPointsEarned < skillFreshPoints)
			{
				return instance.SkillFreshEffectiveness;
			}
			if (skillPointsEarned < num)
			{
				return 1f;
			}
			return Mathf.Max(instance.SkillMinEffectiveness, Mathf.Pow(instance.SkillFatiguePerPoint, (float)(1 + skillPointsEarned - num)));
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06008F43 RID: 36675 RVA: 0x001D7EFE File Offset: 0x001D60FE
		// (set) Token: 0x06008F44 RID: 36676 RVA: 0x001D7F06 File Offset: 0x001D6106
		public BonusController BonusController { get; set; }

		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06008F45 RID: 36677 RVA: 0x001D7F0F File Offset: 0x001D610F
		public BackendConfigSettingsClass.GlobalSkillsSettings Settings
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings;
			}
		}

		// Token: 0x06008F46 RID: 36678 RVA: 0x004A865C File Offset: 0x004A685C
		public void OnWeaponDraw(Item item)
		{
			if (item == null)
			{
				return;
			}
			BackendConfigSettingsClass.GClass1734 gclass = SkillManager.MasteringGroup(item.TemplateId);
			if (gclass != null && !this.Mastering.ContainsKey(gclass.Id))
			{
				this.MasterNewWeapon(gclass, 0f);
			}
		}

		// Token: 0x06008F47 RID: 36679 RVA: 0x001D7F1B File Offset: 0x001D611B
		public static BackendConfigSettingsClass.GClass1734 MasteringGroup(string templateId)
		{
			if (Singleton<BackendConfigSettingsClass>.Instance.Associations.ContainsKey(templateId))
			{
				return Singleton<BackendConfigSettingsClass>.Instance.Associations[templateId];
			}
			Debug.LogWarning("Can't master something " + templateId);
			return null;
		}

		// Token: 0x06008F48 RID: 36680 RVA: 0x004A86A4 File Offset: 0x004A68A4
		public double CalculateCharismaInsuranceDiscount(Profile.TraderInfo traderInfo)
		{
			return 1.0 - ((double)this.CharismaInsuranceDiscount + (double)Math.Min(this.Charisma.Level, 50) * ((double)traderInfo.LoyaltyLevel - 1.0) / 3.0 * (double)Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.Charisma.BonusSettings.LevelBonusSettings.InsuranceTraderDiscount);
		}

		// Token: 0x06008F49 RID: 36681 RVA: 0x004A8718 File Offset: 0x004A6918
		public void ChangeMasteringLevel(string weaponTemplateId, float value, bool silent = false)
		{
			SkillManager.Class1437 @class = new SkillManager.Class1437();
			@class.weaponTemplateId = weaponTemplateId;
			if (this.Skills == null)
			{
				return;
			}
			(this.Mastering.ContainsKey(@class.weaponTemplateId) ? this.Mastering[@class.weaponTemplateId] : this.MasterNewWeapon(Singleton<BackendConfigSettingsClass>.Instance.Mastering.FirstOrDefault(new Func<BackendConfigSettingsClass.GClass1734, bool>(@class.method_0)), value)).SetCurrent(value, silent);
		}

		// Token: 0x06008F4A RID: 36682 RVA: 0x004A878C File Offset: 0x004A698C
		public MasterSkillClass MasterNewWeapon(BackendConfigSettingsClass.GClass1734 group, float progress = 0f)
		{
			SkillManager.Class1438 @class = new SkillManager.Class1438();
			@class.group = group;
			@class.skillManager_0 = this;
			if (@class.group == null)
			{
				Debug.LogWarning("You are trying to master something that not intended to be mastered");
				return null;
			}
			@class.newMastering = new MasterSkillClass(@class.group, new SkillManager.SkillActionClass[]
			{
				this.WeaponShotAction.Where(new Func<Item, bool>(@class.method_0)).Factor(1f, false)
			})
			{
				Current = progress
			};
			this.Unsubscribers.Add(@class.newMastering.SkillLevelChanged.Subscribe(new Action(@class.method_1)));
			this.Unsubscribers.Add(@class.newMastering.SkillExperienceChanged.Subscribe(new Action(@class.method_2)));
			this.Mastering.Add(@class.group.Id, @class.newMastering);
			Action<MasterSkillClass> newWeaponMastered = this.NewWeaponMastered;
			if (newWeaponMastered != null)
			{
				newWeaponMastered(@class.newMastering);
			}
			return @class.newMastering;
		}

		// Token: 0x06008F4B RID: 36683 RVA: 0x004A888C File Offset: 0x004A6A8C
		public bool TryGetSkill(ESkillId skillId, out SkillClass skill)
		{
			foreach (SkillClass skillClass in this.Skills)
			{
				if (skillClass.Id.Equals(skillId))
				{
					skill = skillClass;
					return true;
				}
			}
			skill = null;
			return false;
		}

		// Token: 0x06008F4C RID: 36684 RVA: 0x004A88D4 File Offset: 0x004A6AD4
		public void method_1()
		{
			SkillClass[] skills = this.Skills;
			for (int i = 0; i < skills.Length; i++)
			{
				WeaponSkillClass weaponSkillClass = skills[i] as WeaponSkillClass;
				if (weaponSkillClass != null)
				{
					switch (weaponSkillClass.Id)
					{
					case ESkillId.Pistol:
						this.WeaponSkills.Add(typeof(PistolItemClass), weaponSkillClass);
						break;
					case ESkillId.Revolver:
						this.WeaponSkills.Add(typeof(RevolverItemClass), weaponSkillClass);
						break;
					case ESkillId.SMG:
						this.WeaponSkills.Add(typeof(SmgItemClass), weaponSkillClass);
						break;
					case ESkillId.Assault:
						this.WeaponSkills.Add(typeof(AssaultRifleItemClass), weaponSkillClass);
						break;
					case ESkillId.Shotgun:
						this.WeaponSkills.Add(typeof(ShotgunItemClass), weaponSkillClass);
						break;
					case ESkillId.Sniper:
						this.WeaponSkills.Add(typeof(SniperRifleItemClass), weaponSkillClass);
						break;
					case ESkillId.LMG:
						this.WeaponSkills.Add(typeof(MachineGunItemClass), weaponSkillClass);
						break;
					case ESkillId.DMR:
						this.WeaponSkills.Add(typeof(MarksmanRifleItemClass), weaponSkillClass);
						break;
					}
				}
			}
		}

		// Token: 0x06008F4D RID: 36685 RVA: 0x004A8A1C File Offset: 0x004A6C1C
		public SkillClass GetSkill(ESkillId skillId)
		{
			foreach (SkillClass skillClass in this.Skills)
			{
				if (skillClass.Id == skillId)
				{
					return skillClass;
				}
			}
			Debug.LogWarning("Can't find skill to upgrade: " + skillId.ToStringNoBox<ESkillId>());
			return null;
		}

		// Token: 0x06008F4E RID: 36686 RVA: 0x004A8A68 File Offset: 0x004A6C68
		[CanBeNull]
		public MasterSkillClass GetMastering(string templateId)
		{
			SkillManager.Class1439 @class = new SkillManager.Class1439();
			@class.templateId = templateId;
			return this.Mastering.FirstOrDefault(new Func<KeyValuePair<string, MasterSkillClass>, bool>(@class.method_0)).Value;
		}

		// Token: 0x06008F4F RID: 36687 RVA: 0x004A8AA4 File Offset: 0x004A6CA4
		[CanBeNull]
		public MasterSkillClass GetMasteringGroup(string groupId)
		{
			MasterSkillClass result;
			this.Mastering.TryGetValue(groupId, out result);
			return result;
		}

		// Token: 0x06008F50 RID: 36688 RVA: 0x004A8AC4 File Offset: 0x004A6CC4
		public void Terminate()
		{
			foreach (Action action in this.Unsubscribers)
			{
				action();
			}
			this.Unsubscribers.Clear();
			for (int i = 0; i < this.Skills.Length; i++)
			{
				this.Skills[i].Unsubscribe();
			}
			foreach (KeyValuePair<string, MasterSkillClass> keyValuePair in this.Mastering)
			{
				keyValuePair.Value.Unsubscribe();
			}
		}

		// Token: 0x06008F51 RID: 36689 RVA: 0x004A8B88 File Offset: 0x004A6D88
		public void ApplyChanges(SkillManager skillManager)
		{
			SkillClass[] skills = skillManager.Skills;
			for (int i = 0; i < skills.Length; i++)
			{
				SkillManager.Class1440 @class = new SkillManager.Class1440();
				@class.newSkillInfo = skills[i];
				SkillClass skillClass = this.Skills.FirstOrDefault(new Func<SkillClass, bool>(@class.method_0));
				if (skillClass != null)
				{
					skillClass.UpdateFromAnother(@class.newSkillInfo);
				}
			}
			foreach (KeyValuePair<string, MasterSkillClass> keyValuePair in skillManager.Mastering)
			{
				string text;
				MasterSkillClass masterSkillClass;
				keyValuePair.Deconstruct(out text, out masterSkillClass);
				string key = text;
				MasterSkillClass baseSkill = masterSkillClass;
				MasterSkillClass masterSkillClass2;
				if (this.Mastering.TryGetValue(key, out masterSkillClass2))
				{
					masterSkillClass2.UpdateFromAnother(baseSkill);
				}
			}
		}

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x06008F52 RID: 36690 RVA: 0x001D7F51 File Offset: 0x001D6151
		public bool IsSearchDouble
		{
			get
			{
				return this.SearchDouble.Value;
			}
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06008F53 RID: 36691 RVA: 0x001D7F5E File Offset: 0x001D615E
		public float AttentionExamineValue
		{
			get
			{
				return this.AttentionExamine.Value;
			}
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06008F54 RID: 36692 RVA: 0x001D7F6B File Offset: 0x001D616B
		public float AttentionEliteLuckySearchValue
		{
			get
			{
				return this.AttentionEliteLuckySearch.Value;
			}
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06008F55 RID: 36693 RVA: 0x001D7F78 File Offset: 0x001D6178
		public float AttentionLootSpeedValue
		{
			get
			{
				return this.AttentionLootSpeed.Value;
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06008F56 RID: 36694 RVA: 0x001D7F85 File Offset: 0x001D6185
		public float SearchBuffSpeedValue
		{
			get
			{
				return this.SearchBuffSpeed.Value;
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06008F57 RID: 36695 RVA: 0x001D7F92 File Offset: 0x001D6192
		public bool IsTroubleFixingExamineMalfElite
		{
			get
			{
				return this.TroubleFixingExamineMalfElite.Value;
			}
		}

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06008F58 RID: 36696 RVA: 0x001D7F9F File Offset: 0x001D619F
		public bool IsMagDrillsInstantCheck
		{
			get
			{
				return this.MagDrillsInstantCheck.Value;
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x06008F59 RID: 36697 RVA: 0x001D7FAC File Offset: 0x001D61AC
		public int MagDrillsLevel
		{
			get
			{
				return this.MagDrills.Level;
			}
		}

		// Token: 0x06008F5A RID: 36698 RVA: 0x004A8C50 File Offset: 0x004A6E50
		public void method_2()
		{
			this.Perception = new SkillClass(this, ESkillId.Perception, ESkillClass.Mental, new SkillManager.SkillActionClass[]
			{
				this.OnlineAction.Factor(2.5f, true),
				this.UniqueLoot.Factor(0.334f, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.PerceptionLootDot.PerLevel(0.02f),
				this.PerceptionEliteNoIdea
			});
			List<SkillManager.SkillActionClass> list = new List<SkillManager.SkillActionClass>();
			list.Add(this.ExamineAction.Factor(this.Settings.Intellect.ExamineAction, true));
			list.Add(this.SkillProgress.Where(new Func<SkillClass, bool>(SkillManager.Class1434.class1434_0.method_1)).Factor(this.Settings.Intellect.SkillProgress, true));
			list.Add(this.RepairAction.Factor(this.Settings.Intellect.RepairAction, true));
			List<SkillManager.SkillActionClass> list2 = list;
			BackendConfigSettingsClass.GClass1757 crafting = Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.Crafting;
			if (crafting.CraftingPointsToIntelligence > 0f)
			{
				SkillManager.SkillActionClass skillActionClass = this.SkillProgress.Where(new Func<SkillClass, bool>(SkillManager.Class1434.class1434_0.method_2)).Factor(1f / crafting.CraftingPointsToIntelligence, true);
				skillActionClass.SimpleCalculation = true;
				list2.Add(skillActionClass);
			}
			this.Intellect = new SkillClass(this, ESkillId.Intellect, ESkillClass.Mental, list2.ToArray(), new SkillManager.SkillBuffAbstractClass[]
			{
				this.IntellectEliteAmmoCounter,
				this.IntellectEliteContainerScope,
				this.IntellectEliteNaturalLearner,
				this.IntellectLearningSpeed.PerLevel(0.02f),
				this.IntellectWeaponMaintance.PerLevel(0.02f),
				this.IntellectRepairPointsCostReduction.PerLevel(Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.Intellect.RepairPointsCostReduction)
			});
			ESkillId id = ESkillId.Attention;
			ESkillClass skillClass = ESkillClass.Mental;
			SkillManager.SkillActionClass[] array = new SkillManager.SkillActionClass[3];
			array[0] = this.ExamineWithInstruction.Factor(this.Settings.Attention.ExamineWithInstruction, true);
			array[1] = this.FindAction.Where(new Func<bool, bool>(SkillManager.Class1434.class1434_0.method_3)).Factor(this.Settings.Attention.FindActionTrue, true);
			array[2] = this.FindAction.Where(new Func<bool, bool>(SkillManager.Class1434.class1434_0.method_4)).Factor(this.Settings.Attention.FindActionFalse, true);
			this.Attention = new SkillClass(this, id, skillClass, array, new SkillManager.SkillBuffAbstractClass[]
			{
				this.AttentionEliteExtraLootExp,
				this.AttentionEliteLuckySearch.Elite(0.5f).PerLevel(0f),
				this.AttentionLootSpeed.PerLevel(0.02f),
				this.AttentionExamine.PerLevel(0.02f)
			});
			ESkillId id2 = ESkillId.Charisma;
			ESkillClass skillClass2 = ESkillClass.Mental;
			SkillManager.SkillActionClass[] array2 = new SkillManager.SkillActionClass[3];
			array2[0] = this.SkillProgress.Where(new Func<SkillClass, bool>(SkillManager.Class1434.class1434_0.method_5)).Factor(this.Settings.Charisma.SkillProgressInt, true);
			array2[1] = this.SkillProgress.Where(new Func<SkillClass, bool>(SkillManager.Class1434.class1434_0.method_6)).Factor(this.Settings.Charisma.SkillProgressAtn, true);
			array2[2] = this.SkillProgress.Where(new Func<SkillClass, bool>(SkillManager.Class1434.class1434_0.method_7)).Factor(this.Settings.Charisma.SkillProgressPer, true);
			this.Charisma = new SkillClass(this, id2, skillClass2, array2, new SkillManager.SkillBuffAbstractClass[]
			{
				this.CharismaDailyQuestsRerollDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.RepeatableQuestChangeDiscount),
				this.CharismaHealingDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.HealthRestoreDiscount),
				this.CharismaInsuranceDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.InsuranceDiscount),
				this.CharismaExfiltrationDiscount.PerLevel(this.Settings.Charisma.BonusSettings.LevelBonusSettings.PaidExitDiscount),
				this.CharismaEliteScavCaseDiscount.Elite(this.Settings.Charisma.BonusSettings.EliteBonusSettings.ScavCaseDiscount),
				this.CharismaEliteFenceRepPenaltyReduction.Elite(this.Settings.Charisma.BonusSettings.EliteBonusSettings.FenceStandingLossDiscount),
				this.CharismaEliteAdditionalDailyQuests.Elite((float)this.Settings.Charisma.BonusSettings.EliteBonusSettings.RepeatableQuestExtraCount)
			});
		}

		// Token: 0x06008F5B RID: 36699 RVA: 0x004A913C File Offset: 0x004A733C
		public void method_3()
		{
			SkillManager.Class1441 @class = new SkillManager.Class1441();
			@class.skillManager_0 = this;
			this.Endurance = new SkillClass(this, ESkillId.Endurance, ESkillClass.Physical, new SkillManager.SkillActionClass[]
			{
				this.SprintAction.Factor(new Func<SkillManager.GStruct279, float>(@class.method_0)),
				this.MovementAction.Factor(new Func<SkillManager.GStruct279, float>(@class.method_1))
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.EnduranceBuffEnduranceInc.Max(0.5f).Elite(0.7f),
				this.EnduranceHands.PerLevel(0f).Elite(0.5f),
				this.EnduranceBuffJumpCostRed.Max(0.3f),
				this.EnduranceBuffBreathTimeInc.Max(1f),
				this.EnduranceBuffRestoration.Max(0.5f).Elite(0.75f),
				this.EnduranceBreathElite.PerLevel(0f).Elite(1f)
			});
			this.Strength = new SkillClass(this, ESkillId.Strength, ESkillClass.Physical, new SkillManager.SkillActionClass[]
			{
				this.SprintAction.Factor(new Func<SkillManager.GStruct279, float>(@class.method_2)),
				this.MovementAction.Factor(new Func<SkillManager.GStruct279, float>(@class.method_3)),
				this.PushUp.Factor(new Func<SkillManager.GStruct279, float>(@class.method_4)),
				this.FistfightAction.Factor(0.2f, true),
				this.ThrowAction.Factor(0.2f, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.StrengthBuffJumpHeightInc.Max(0.2f),
				this.StrengthBuffLiftWeightInc.Max(0.3f),
				this.StrengthBuffMeleePowerInc.Max(0.3f),
				this.StrengthBuffSprintSpeedInc.Max(0.2f),
				this.StrengthBuffThrowDistanceInc.Max(0.2f),
				this.StrengthBuffAimFatigue.Max(0.2f),
				this.StrengthBuffElite,
				this.StrengthBuffMeleeCrits.PerLevel(0f).Elite(0.5f)
			});
			ESkillId id = ESkillId.Vitality;
			ESkillClass skillClass = ESkillClass.Physical;
			SkillManager.SkillActionClass[] array = new SkillManager.SkillActionClass[2];
			array[0] = this.DamageTakenAction.Factor(this.Settings.Vitality.DamageTakenAction, true);
			array[1] = this.HealthNegativeEffect.Where(new Func<IEffect, bool>(SkillManager.Class1434.class1434_0.method_8)).Factor(this.Settings.Vitality.HealthNegativeEffect, true);
			this.Vitality = new SkillClass(this, id, skillClass, array, new SkillManager.SkillBuffAbstractClass[]
			{
				this.VitalityBuffBleedChanceRed.PerLevel(0.012f),
				this.VitalityBuffSurviobilityInc.PerLevel(0.004f),
				this.VitalityBuffRegeneration,
				this.VitalityBuffBleedStop
			});
			@class.skillsRelatedToHealth = new ESkillId[]
			{
				ESkillId.Strength,
				ESkillId.Endurance,
				ESkillId.Vitality
			};
			this.Health = new SkillClass(this, ESkillId.Health, ESkillClass.Physical, new SkillManager.SkillActionClass[]
			{
				this.SkillProgress.Where(new Func<SkillClass, bool>(@class.method_5)).Factor(this.Settings.Health.SkillProgress, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.HealthBreakChanceRed.PerLevel(0.012f),
				this.HealthEnergy.PerLevel(0.006f),
				this.HealthHydration.PerLevel(0.006f),
				this.HealthEliteAbsorbDamage
			});
			ESkillId id2 = ESkillId.Metabolism;
			ESkillClass skillClass2 = ESkillClass.Physical;
			SkillManager.SkillActionClass[] array2 = new SkillManager.SkillActionClass[2];
			array2[0] = this.HydrationChanged.Where(new Func<float, bool>(SkillManager.Class1434.class1434_0.method_9)).Factor(this.Settings.Metabolism.HydrationRecoveryRate, true);
			array2[1] = this.EnergyChanged.Where(new Func<float, bool>(SkillManager.Class1434.class1434_0.method_10)).Factor(this.Settings.Metabolism.EnergyRecoveryRate, true);
			this.Metabolism = new SkillClass(this, id2, skillClass2, array2, new SkillManager.SkillBuffAbstractClass[]
			{
				this.MetabolismEliteBuffNoDyhydration,
				this.MetabolismRatioPlus.PerLevel(0.01f),
				this.MetabolismMiscDebuffTime.PerLevel(0.01f)
			});
			ESkillId id3 = ESkillId.StressResistance;
			ESkillClass skillClass3 = ESkillClass.Physical;
			SkillManager.SkillActionClass[] array3 = new SkillManager.SkillActionClass[2];
			array3[0] = this.HealthNegativeEffect.Where(new Func<IEffect, bool>(SkillManager.Class1434.class1434_0.method_11)).Factor(this.Settings.StressResistance.HealthNegativeEffect, true);
			array3[1] = this.LowHPDuration.Factor(this.Settings.StressResistance.LowHPDuration, true);
			this.StressResistance = new SkillClass(this, id3, skillClass3, array3, new SkillManager.SkillBuffAbstractClass[]
			{
				this.StressPain.PerLevel(0.01f),
				this.StressTremor.PerLevel(0.012f),
				this.StressBerserk
			});
			ESkillId id4 = ESkillId.Immunity;
			ESkillClass skillClass4 = ESkillClass.Physical;
			SkillManager.SkillActionClass[] array4 = new SkillManager.SkillActionClass[2];
			array4[0] = this.HealthNegativeEffect.Where(new Func<IEffect, bool>(SkillManager.Class1434.class1434_0.method_12)).Factor(this.Settings.Immunity.HealthNegativeEffect, true);
			array4[1] = this.StimulatorNegativeBuff.Factor(this.Settings.Immunity.StimulatorNegativeBuff, true);
			this.Immunity = new SkillClass(this, id4, skillClass4, array4, new SkillManager.SkillBuffAbstractClass[]
			{
				this.ImmunityMiscEffects.PerLevel(0.01f),
				this.ImmunityPoisonBuff.PerLevel(0.01f),
				this.ImmunityPainKiller.PerLevel(0.006f),
				this.ImmunityAvoidPoisonChance.Default(0f).Elite(0.9f),
				this.ImmunityAvoidMiscEffectsChance.Default(0f).Elite(0.9f)
			});
		}

		// Token: 0x06008F5C RID: 36700 RVA: 0x004A9724 File Offset: 0x004A7924
		public void method_4()
		{
			this.Crafting = new GClass2248(this, ESkillId.Crafting, ESkillClass.Practical, new SkillManager.SkillActionClass[]
			{
				this.HideoutCraftTimerAction.Factor(new Func<float, float>(this.method_9)),
				this.UniqueCrafting.Factor(this.Settings.Crafting.PointsPerOriginalCraft, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.SingleCraftTimeReduce.PerLevel(this.Settings.Crafting.CraftTimeReductionPerLevel / 100f),
				this.ContinueCraftTimeReduce.PerLevel(this.Settings.Crafting.ProductionTimeReductionPerLevel / 100f),
				this.EliteCrafting
			});
			List<SkillManager.SkillActionClass> list = new List<SkillManager.SkillActionClass>
			{
				this.HideoutCompleteCraftAction.Factor(this.Settings.HideoutManagement.SkillPointsPerCraft, true),
				this.HideoutZoneUpgradeAction.Factor(this.Settings.HideoutManagement.SkillPointsPerAreaUpgrade, true)
			};
			using (Dictionary<EAreaType, BackendConfigSettingsClass.GClass1754.GClass1755>.Enumerator enumerator = this.Settings.HideoutManagement.SkillPointsRate.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					SkillManager.Class1442 @class = new SkillManager.Class1442();
					@class.skillManager_0 = this;
					KeyValuePair<EAreaType, BackendConfigSettingsClass.GClass1754.GClass1755> keyValuePair = enumerator.Current;
					EAreaType eareaType;
					BackendConfigSettingsClass.GClass1754.GClass1755 pointsRate;
					keyValuePair.Deconstruct(out eareaType, out pointsRate);
					EAreaType key = eareaType;
					@class.pointsRate = pointsRate;
					SkillManager.GClass2261<ValueTuple<float, bool>> gclass = new SkillManager.GClass2261<ValueTuple<float, bool>>();
					gclass.Factor(new Func<ValueTuple<float, bool>, float>(@class.method_0));
					this.ConsumptionActions.Add(key, gclass);
					list.Add(gclass);
				}
			}
			this.HideoutManagement = new GClass2248(this, ESkillId.HideoutManagement, ESkillClass.Practical, list.ToArray(), new SkillManager.SkillBuffAbstractClass[]
			{
				this.HideoutExtraSlots,
				this.ZoneBonusBoost.PerLevel((float)this.Settings.HideoutManagement.SkillBoostPercent),
				this.HideoutResourceConsumption.PerLevel(this.Settings.HideoutManagement.ConsumptionReductionPerLevel / 100f)
			});
			ESkillId id = ESkillId.CovertMovement;
			ESkillClass skillClass = ESkillClass.Practical;
			SkillManager.SkillActionClass[] actions = new SkillManager.SkillActionClass[]
			{
				this.MovementAction.Factor(new Func<SkillManager.GStruct279, float>(this.method_10))
			};
			SkillManager.SkillBuffAbstractClass[] array = new SkillManager.SkillBuffAbstractClass[5];
			array[0] = this.CovertMovementSoundVolume.PerLevel(0.012f);
			array[1] = this.CovertMovementLoud.PerLevel(0.006f).Elite(0.6f);
			array[2] = this.CovertMovementElite;
			array[3] = this.CovertMovementSpeed.Custom(new Func<int, float>(SkillManager.Class1434.class1434_0.method_13));
			array[4] = this.CovertMovementEquipment.PerLevel(0.012f);
			this.CovertMovement = new SkillClass(this, id, skillClass, actions, array);
			this.FieldMedicine = new SkillClass(this, ESkillId.FieldMedicine, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			ESkillId id2 = ESkillId.Surgery;
			ESkillClass skillClass2 = ESkillClass.Practical;
			SkillManager.SkillActionClass[] array2 = new SkillManager.SkillActionClass[2];
			array2[0] = this.SurgeryAction.Factor(this.Settings.Surgery.SurgeryAction, true);
			array2[1] = this.SkillProgress.Where(new Func<SkillClass, bool>(SkillManager.Class1434.class1434_0.method_14)).Factor(this.Settings.Surgery.SkillProgress, true);
			this.Surgery = new SkillClass(this, id2, skillClass2, array2, new SkillManager.SkillBuffAbstractClass[]
			{
				this.SurgerySpeed.Max(0.2f).Elite(0.4f),
				this.SurgeryReducePenalty.PerLevel(0.01f).Elite(1f)
			});
			ESkillId id3 = ESkillId.Search;
			ESkillClass skillClass3 = ESkillClass.Practical;
			SkillManager.SkillActionClass[] array3 = new SkillManager.SkillActionClass[2];
			array3[0] = this.SearchAction.Factor(this.Settings.Search.SearchAction, true);
			array3[1] = this.FindAction.Where(new Func<bool, bool>(SkillManager.Class1434.class1434_0.method_15)).Factor(this.Settings.Search.FindAction, true);
			this.Search = new SkillClass(this, id3, skillClass3, array3, new SkillManager.SkillBuffAbstractClass[]
			{
				this.SearchDouble,
				this.SearchBuffSpeed.PerLevel(0.01f)
			});
			ESkillId id4 = ESkillId.Sniping;
			ESkillClass skillClass4 = ESkillClass.Practical;
			SkillManager.SkillActionClass[] array4 = new SkillManager.SkillActionClass[1];
			array4[0] = this.KillAction.Where(new Func<SkillManager.GClass2251, bool>(SkillManager.Class1434.class1434_0.method_16)).Factor(1f, true);
			this.Sniping = new SkillClass(this, id4, skillClass4, array4, Array.Empty<SkillManager.SkillBuffAbstractClass>());
			SkillManager.SkillActionClass[] actions2 = Array.Empty<SkillManager.SkillActionClass>();
			SkillManager.SkillBuffAbstractClass[] buffs = Array.Empty<SkillManager.SkillBuffAbstractClass>();
			this.ProneMovement = new SkillClass(this, ESkillId.ProneMovement, ESkillClass.Practical, actions2, buffs);
			this.FirstAid = new SkillClass(this, ESkillId.FirstAid, ESkillClass.Practical, actions2, buffs);
			this.LightVests = new SkillClass(this, ESkillId.LightVests, ESkillClass.Practical, new SkillManager.SkillActionClass[]
			{
				this.LightArmorDamageTakenAction.Factor(0.05f, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.LightVestMoveSpeedPenaltyReduction.PerLevel(this.Settings.LightVests.MoveSpeedPenaltyReductionLVestsReducePerLevel),
				this.LightVestMeleeWeaponDamageReduction.PerLevel(this.Settings.LightVests.MeleeDamageLVestsReducePerLevel),
				this.LightVestRepairDegradationReduction.PerLevel(this.Settings.LightVests.WearAmountRepairLVestsReducePerLevel),
				this.LightVestBleedingProtection,
				this.LightVestDeteriorationChanceOnRepairReduce
			});
			this.HeavyVests = new SkillClass(this, ESkillId.HeavyVests, ESkillClass.Practical, new SkillManager.SkillActionClass[]
			{
				this.HeavyArmorDamageTakenAction.Factor(0.025f, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.HeavyVestMoveSpeedPenaltyReduction.PerLevel(this.Settings.HeavyVests.MoveSpeedPenaltyReductionHVestsReducePerLevel),
				this.HeavyVestBluntThroughputDamageReduction.PerLevel(this.Settings.HeavyVests.BluntThroughputDamageHVestsReducePerLevel),
				this.HeavyVestRepairDegradationReduction.PerLevel(this.Settings.HeavyVests.WearAmountRepairHVestsReducePerLevel),
				this.HeavyVestNoBodyDamageDeflectChance,
				this.HeavyVestDeteriorationChanceOnRepairReduce
			});
			this.WeaponModding = new SkillClass(this, ESkillId.WeaponModding, ESkillClass.Practical, actions2, buffs);
			this.AdvancedModding = new SkillClass(this, ESkillId.AdvancedModding, ESkillClass.Practical, actions2, buffs);
			this.NightOps = new SkillClass(this, ESkillId.NightOps, ESkillClass.Practical, actions2, buffs);
			this.SilentOps = new SkillClass(this, ESkillId.SilentOps, ESkillClass.Practical, actions2, buffs);
			this.Lockpicking = new SkillClass(this, ESkillId.Lockpicking, ESkillClass.Practical, actions2, buffs);
			this.WeaponTreatment = new GClass2248(this, ESkillId.WeaponTreatment, ESkillClass.Practical, new SkillManager.SkillActionClass[]
			{
				this.WeaponRepairedAction.Factor(this.Settings.WeaponTreatment.SkillPointsPerRepair, true)
			}, new SkillManager.SkillBuffAbstractClass[]
			{
				this.WeaponDurabilityLosOnShotReduce.PerLevel(this.Settings.WeaponTreatment.DurabilityLossReducePerLevel),
				this.WearAmountRepairGunsReducePerLevel.PerLevel(this.Settings.WeaponTreatment.WearAmountRepairGunsReducePerLevel),
				this.WearChanceRepairGunsReduceEliteLevel
			});
			ESkillId id5 = ESkillId.MagDrills;
			ESkillClass skillClass5 = ESkillClass.Practical;
			SkillManager.SkillActionClass[] actions3 = new SkillManager.SkillActionClass[]
			{
				this.RaidLoadedAmmoAction.Factor(this.Settings.MagDrills.RaidLoadedAmmoAction, true),
				this.RaidUnloadedAmmoAction.Factor(this.Settings.MagDrills.RaidUnloadedAmmoAction, true),
				this.MagazineCheckAction.Factor(this.Settings.MagDrills.MagazineCheckAction, true)
			};
			SkillManager.SkillBuffAbstractClass[] array5 = new SkillManager.SkillBuffAbstractClass[6];
			array5[0] = this.MagDrillsLoadSpeed.PerLevel(0.6f);
			array5[1] = this.MagDrillsUnloadSpeed.PerLevel(0.6f);
			array5[2] = this.MagDrillsInventoryCheckSpeed.PerLevel(0.8f);
			array5[3] = this.MagDrillsInventoryCheckAccuracy.Custom(new Func<int, float>(SkillManager.Class1434.class1434_0.method_17));
			array5[4] = this.MagDrillsInstantCheck;
			array5[5] = this.MagDrillsLoadProgression;
			this.MagDrills = new SkillClass(this, id5, skillClass5, actions3, array5);
			this.Freetrading = new SkillClass(this, ESkillId.Freetrading, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.Auctions = new SkillClass(this, ESkillId.Auctions, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.Cleanoperations = new SkillClass(this, ESkillId.Cleanoperations, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.Barter = new SkillClass(this, ESkillId.Barter, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.Shadowconnections = new SkillClass(this, ESkillId.Shadowconnections, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.Taskperformance = new SkillClass(this, ESkillId.Taskperformance, ESkillClass.Practical, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
		}

		// Token: 0x06008F5D RID: 36701 RVA: 0x004A9F54 File Offset: 0x004A8154
		public SkillClass[] method_5()
		{
			this.BearAssaultoperations = new SkillClass(this, ESkillId.BearAssaultoperations, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.BearAuthority = new SkillClass(this, ESkillId.BearAuthority, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.BearAksystems = new SkillClass(this, ESkillId.BearAksystems, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.BearHeavycaliber = new SkillClass(this, ESkillId.BearHeavycaliber, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.BearRawpower = new SkillClass(this, ESkillId.BearRawpower, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			return new SkillClass[]
			{
				this.BearAssaultoperations,
				this.BearAuthority,
				this.BearAksystems,
				this.BearHeavycaliber,
				this.BearRawpower
			};
		}

		// Token: 0x06008F5E RID: 36702 RVA: 0x004AA014 File Offset: 0x004A8214
		public SkillClass[] method_6()
		{
			this.UsecArsystems = new SkillClass(this, ESkillId.UsecArsystems, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.UsecDeepweaponmodding = new SkillClass(this, ESkillId.UsecDeepweaponmodding, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.UsecLongrangeoptics = new SkillClass(this, ESkillId.UsecLongrangeoptics, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.UsecNegotiations = new SkillClass(this, ESkillId.UsecNegotiations, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			this.UsecTactics = new SkillClass(this, ESkillId.UsecTactics, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), Array.Empty<SkillManager.SkillBuffAbstractClass>());
			return new SkillClass[]
			{
				this.UsecArsystems,
				this.UsecDeepweaponmodding,
				this.UsecLongrangeoptics,
				this.UsecNegotiations,
				this.UsecTactics
			};
		}

		// Token: 0x06008F5F RID: 36703 RVA: 0x004AA0D4 File Offset: 0x004A82D4
		public void method_7()
		{
			this.BotReload = new SkillClass(this, ESkillId.BotReload, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), new SkillManager.SkillBuffAbstractClass[]
			{
				this.BotReloadSpeed.PerLevel(0.1f)
			});
			this.BotSoundGoef = new SkillClass(this, ESkillId.BotSound, ESkillClass.Special, Array.Empty<SkillManager.SkillActionClass>(), new SkillManager.SkillBuffAbstractClass[]
			{
				this.BotSoundCoef.PerLevel(0.02f)
			});
		}

		// Token: 0x06008F60 RID: 36704 RVA: 0x001D7FB9 File Offset: 0x001D61B9
		[CompilerGenerated]
		public bool method_8(Item _)
		{
			return this.FastAimTimer.Value > 0f && this.FastAimTimer.Target == 0f;
		}

		// Token: 0x06008F61 RID: 36705 RVA: 0x001D7FE1 File Offset: 0x001D61E1
		[CompilerGenerated]
		public float method_9(float craftTime)
		{
			return this.Settings.Crafting.PointsPerSecond * craftTime;
		}

		// Token: 0x06008F62 RID: 36706 RVA: 0x001D7FF5 File Offset: 0x001D61F5
		[CompilerGenerated]
		public float method_10(SkillManager.GStruct279 movement)
		{
			if (movement.Noise >= 1f)
			{
				return 0f;
			}
			return this.Settings.CovertMovement.MovementAction;
		}

		// Token: 0x040076E3 RID: 30435
		public readonly Dictionary<Type, Dictionary<EBuffId, SkillManager.SkillBuffClass>> WeaponBuffs = new Dictionary<Type, Dictionary<EBuffId, SkillManager.SkillBuffClass>>();

		// Token: 0x040076E4 RID: 30436
		public readonly Dictionary<Type, Dictionary<EBuffId, SkillManager.GClass2257>> WeaponBoolenBuffs = new Dictionary<Type, Dictionary<EBuffId, SkillManager.GClass2257>>();

		// Token: 0x040076E5 RID: 30437
		public readonly SkillManager.SkillBuffClass EnduranceBuffEnduranceInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.EnduranceBuffEnduranceInc,
			BuffType = SkillManager.EBuffType.Switching
		};

		// Token: 0x040076E6 RID: 30438
		public readonly SkillManager.SkillBuffClass EnduranceHands = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.EnduranceHands,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076E7 RID: 30439
		public readonly SkillManager.SkillBuffClass EnduranceBuffJumpCostRed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.EnduranceBuffJumpCostRed
		};

		// Token: 0x040076E8 RID: 30440
		public readonly SkillManager.SkillBuffClass EnduranceBuffBreathTimeInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.EnduranceBuffBreathTimeInc
		};

		// Token: 0x040076E9 RID: 30441
		public readonly SkillManager.SkillBuffClass EnduranceBuffRestoration = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.EnduranceBuffRestorationTimeRed,
			BuffType = SkillManager.EBuffType.Plebian
		};

		// Token: 0x040076EA RID: 30442
		public readonly SkillManager.SkillBuffClass EnduranceBreathElite = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.EnduranceBreathElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076EB RID: 30443
		public readonly SkillManager.SkillBuffClass StrengthBuffLiftWeightInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffLiftWeightInc
		};

		// Token: 0x040076EC RID: 30444
		public readonly SkillManager.SkillBuffClass StrengthBuffSprintSpeedInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffSprintSpeedInc
		};

		// Token: 0x040076ED RID: 30445
		public readonly SkillManager.SkillBuffClass StrengthBuffJumpHeightInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffJumpHeightInc
		};

		// Token: 0x040076EE RID: 30446
		public readonly SkillManager.SkillBuffClass StrengthBuffAimFatigue = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffAim
		};

		// Token: 0x040076EF RID: 30447
		public readonly SkillManager.SkillBuffClass StrengthBuffThrowDistanceInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffThrowDistanceInc
		};

		// Token: 0x040076F0 RID: 30448
		public readonly SkillManager.SkillBuffClass StrengthBuffMeleePowerInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffMeleePowerInc
		};

		// Token: 0x040076F1 RID: 30449
		public readonly SkillManager.GClass2257 StrengthBuffElite = new SkillManager.GClass2257
		{
			Id = EBuffId.StrengthBuffElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076F2 RID: 30450
		public readonly SkillManager.SkillBuffClass StrengthBuffMeleeCrits = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StrengthBuffMeleeCrits,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076F3 RID: 30451
		public readonly SkillManager.SkillBuffClass VitalityBuffBleedChanceRed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.VitalityBuffBleedChanceRed
		};

		// Token: 0x040076F4 RID: 30452
		public readonly SkillManager.SkillBuffClass VitalityBuffSurviobilityInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.VitalityBuffSurviobilityInc
		};

		// Token: 0x040076F5 RID: 30453
		public readonly SkillManager.GClass2257 VitalityBuffRegeneration = new SkillManager.GClass2257
		{
			Id = EBuffId.VitalityBuffRegeneration,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076F6 RID: 30454
		public readonly SkillManager.GClass2257 VitalityBuffBleedStop = new SkillManager.GClass2257
		{
			Id = EBuffId.VitalityBuffBleedStop,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076F7 RID: 30455
		public readonly SkillManager.SkillBuffClass HealthBreakChanceRed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.HealthBreakChanceRed
		};

		// Token: 0x040076F8 RID: 30456
		public readonly SkillManager.SkillBuffClass HealthOfflineRegenerationInc = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.HealthOfflineRegenerationInc
		};

		// Token: 0x040076F9 RID: 30457
		public readonly SkillManager.SkillBuffClass HealthEnergy = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.HealthEnergy
		};

		// Token: 0x040076FA RID: 30458
		public readonly SkillManager.SkillBuffClass HealthHydration = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.HealthHydration
		};

		// Token: 0x040076FB RID: 30459
		public readonly SkillManager.GClass2257 HealthEliteAbsorbDamage = new SkillManager.GClass2257
		{
			Id = EBuffId.HealthEliteAbsorbDamage,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076FC RID: 30460
		public readonly SkillManager.SkillBuffClass HealthElitePosion = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.HealthElitePosion,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040076FD RID: 30461
		public readonly SkillManager.SkillBuffClass StressPain = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StressPainChance
		};

		// Token: 0x040076FE RID: 30462
		public readonly SkillManager.SkillBuffClass StressTremor = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.StressTremor
		};

		// Token: 0x040076FF RID: 30463
		public readonly SkillManager.GClass2257 StressBerserk = new SkillManager.GClass2257
		{
			Id = EBuffId.StressBerserk,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007700 RID: 30464
		public readonly SkillManager.GClass2255 MetabolismRatioPlus = new SkillManager.GClass2255
		{
			Id = EBuffId.MetabolismRatioPlus
		};

		// Token: 0x04007701 RID: 30465
		public readonly SkillManager.SkillBuffClass MetabolismPoisonTime = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.MetabolismPoisonTime
		};

		// Token: 0x04007702 RID: 30466
		public readonly SkillManager.GClass2256 MetabolismMiscDebuffTime = new SkillManager.GClass2256
		{
			Id = EBuffId.MetabolismMiscDebuffTime
		};

		// Token: 0x04007703 RID: 30467
		public readonly SkillManager.GClass2257 MetabolismEliteBuffNoDyhydration = new SkillManager.GClass2257
		{
			Id = EBuffId.MetabolismEliteBuffNoDyhydration,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007704 RID: 30468
		public readonly SkillManager.SkillBuffClass PerceptionHearing = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.PerceptionHearing
		};

		// Token: 0x04007705 RID: 30469
		public readonly SkillManager.SkillBuffClass PerceptionLootDot = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.PerceptionLootDot
		};

		// Token: 0x04007706 RID: 30470
		public readonly SkillManager.GClass2257 PerceptionEliteNoIdea = new SkillManager.GClass2257
		{
			Id = EBuffId.PerceptionmEliteNoIdea,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007707 RID: 30471
		public readonly SkillManager.SkillBuffClass IntellectLearningSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.IntellectLearningSpeed
		};

		// Token: 0x04007708 RID: 30472
		public readonly SkillManager.SkillBuffClass IntellectWeaponMaintance = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.IntellectWeaponMaintance
		};

		// Token: 0x04007709 RID: 30473
		public readonly SkillManager.GClass2257 IntellectEliteNaturalLearner = new SkillManager.GClass2257
		{
			Id = EBuffId.IntellectEliteNaturalLearner,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400770A RID: 30474
		public readonly SkillManager.GClass2257 IntellectEliteAmmoCounter = new SkillManager.GClass2257
		{
			Id = EBuffId.IntellectEliteAmmoCounter,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400770B RID: 30475
		public readonly SkillManager.GClass2257 IntellectEliteContainerScope = new SkillManager.GClass2257
		{
			Id = EBuffId.IntellectEliteContainerScope,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400770C RID: 30476
		public readonly SkillManager.SkillBuffClass IntellectRepairPointsCostReduction = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.IntellectRepairPointsCostReduction
		};

		// Token: 0x0400770D RID: 30477
		public readonly SkillManager.SkillBuffClass AttentionLootSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.AttentionLootSpeed
		};

		// Token: 0x0400770E RID: 30478
		public readonly SkillManager.SkillBuffClass AttentionExamine = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.AttentionRareLoot
		};

		// Token: 0x0400770F RID: 30479
		public readonly SkillManager.SkillBuffClass AttentionEliteLuckySearch = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.AttentionEliteLuckySearch,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007710 RID: 30480
		public readonly SkillManager.GClass2257 AttentionEliteExtraLootExp = new SkillManager.GClass2257
		{
			Id = EBuffId.AttentionEliteExtraLootExp,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007711 RID: 30481
		public readonly SkillManager.SkillBuffClass MagDrillsLoadSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.MagDrillsLoadSpeed
		};

		// Token: 0x04007712 RID: 30482
		public readonly SkillManager.SkillBuffClass MagDrillsUnloadSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.MagDrillsUnloadSpeed
		};

		// Token: 0x04007713 RID: 30483
		public readonly SkillManager.SkillBuffClass MagDrillsInventoryCheckSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.MagDrillsInventoryCheckSpeed
		};

		// Token: 0x04007714 RID: 30484
		public readonly SkillManager.SkillBuffClass MagDrillsInventoryCheckAccuracy = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.MagDrillsInventoryCheckAccuracy
		};

		// Token: 0x04007715 RID: 30485
		public readonly SkillManager.GClass2257 MagDrillsInstantCheck = new SkillManager.GClass2257
		{
			Id = EBuffId.MagDrillsInstantCheck,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007716 RID: 30486
		public readonly SkillManager.GClass2257 MagDrillsLoadProgression = new SkillManager.GClass2257
		{
			Id = EBuffId.MagDrillsLoadProgression,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007717 RID: 30487
		public readonly SkillManager.SkillBuffClass CharismaBuff1 = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaBuff1
		};

		// Token: 0x04007718 RID: 30488
		public readonly SkillManager.SkillBuffClass CharismaBuff2 = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaBuff2
		};

		// Token: 0x04007719 RID: 30489
		public readonly SkillManager.SkillBuffClass CharismaDailyQuestsRerollDiscount = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaDailyQuestsRerollDiscount
		};

		// Token: 0x0400771A RID: 30490
		public readonly SkillManager.SkillBuffClass CharismaHealingDiscount = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaHealingDiscount
		};

		// Token: 0x0400771B RID: 30491
		public readonly SkillManager.SkillBuffClass CharismaInsuranceDiscount = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaInsuranceDiscount
		};

		// Token: 0x0400771C RID: 30492
		public readonly SkillManager.SkillBuffClass CharismaExfiltrationDiscount = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaExfiltrationDiscount
		};

		// Token: 0x0400771D RID: 30493
		public readonly SkillManager.SkillBuffClass CharismaEliteScavCaseDiscount = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaScavCaseDiscount,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400771E RID: 30494
		public readonly SkillManager.SkillBuffClass CharismaEliteFenceRepPenaltyReduction = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaFenceRepPenaltyReduction,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400771F RID: 30495
		public readonly SkillManager.SkillBuffClass CharismaEliteAdditionalDailyQuests = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaAdditionalDailyQuests,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007720 RID: 30496
		public readonly SkillManager.GClass2257 CharismaEliteBuff1 = new SkillManager.GClass2257
		{
			Id = EBuffId.CharismaEliteBuff1,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007721 RID: 30497
		public readonly SkillManager.SkillBuffClass CharismaEliteBuff2 = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CharismaEliteBuff2,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007722 RID: 30498
		public readonly SkillManager.GClass2256 ImmunityMiscEffects = new SkillManager.GClass2256
		{
			Id = EBuffId.ImmunityMiscEffects
		};

		// Token: 0x04007723 RID: 30499
		public readonly SkillManager.GClass2256 ImmunityPoisonBuff = new SkillManager.GClass2256
		{
			Id = EBuffId.ImmunityPoisonBuff
		};

		// Token: 0x04007724 RID: 30500
		public readonly SkillManager.GClass2255 ImmunityPainKiller = new SkillManager.GClass2255
		{
			Id = EBuffId.ImmunityPainKiller
		};

		// Token: 0x04007725 RID: 30501
		public readonly SkillManager.GClass2254 ImmunityAvoidPoisonChance = new SkillManager.GClass2254
		{
			Id = EBuffId.ImmunityPoisonChance,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007726 RID: 30502
		public readonly SkillManager.GClass2254 ImmunityAvoidMiscEffectsChance = new SkillManager.GClass2254
		{
			Id = EBuffId.ImmunityMiscEffectsChance,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007727 RID: 30503
		public WeaponSkillClass Pistol;

		// Token: 0x04007728 RID: 30504
		public WeaponSkillClass Revolver;

		// Token: 0x04007729 RID: 30505
		public WeaponSkillClass SMG;

		// Token: 0x0400772A RID: 30506
		public WeaponSkillClass Assault;

		// Token: 0x0400772B RID: 30507
		public WeaponSkillClass Shotgun;

		// Token: 0x0400772C RID: 30508
		public WeaponSkillClass Sniper;

		// Token: 0x0400772D RID: 30509
		public WeaponSkillClass LMG;

		// Token: 0x0400772E RID: 30510
		public WeaponSkillClass HMG;

		// Token: 0x0400772F RID: 30511
		public WeaponSkillClass Launcher;

		// Token: 0x04007730 RID: 30512
		public WeaponSkillClass AttachedLauncher;

		// Token: 0x04007731 RID: 30513
		public WeaponSkillClass Misc;

		// Token: 0x04007732 RID: 30514
		public WeaponSkillClass Melee;

		// Token: 0x04007733 RID: 30515
		public WeaponSkillClass DMR;

		// Token: 0x04007734 RID: 30516
		public SkillClass Throwing;

		// Token: 0x04007735 RID: 30517
		public SkillClass AimDrills;

		// Token: 0x04007736 RID: 30518
		public SkillClass RecoilControl;

		// Token: 0x04007737 RID: 30519
		public SkillClass TroubleShooting;

		// Token: 0x04007738 RID: 30520
		public SkillManager.SkillBuffClass AimMasterSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.AimMasterSpeed
		};

		// Token: 0x04007739 RID: 30521
		public SkillManager.SkillBuffClass AimMasterWiggle = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.AimMasterWiggle
		};

		// Token: 0x0400773A RID: 30522
		public SkillManager.GClass2257 AimMasterElite = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.AimMasterElite
		};

		// Token: 0x0400773B RID: 30523
		public SkillManager.SkillBuffClass RecoilControlImprove = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.RecoilControlImprove
		};

		// Token: 0x0400773C RID: 30524
		public SkillManager.SkillBuffClass RecoilControlElite = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.RecoilControlElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400773D RID: 30525
		public SkillManager.SkillBuffClass TroubleFixing = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.TroubleFixing
		};

		// Token: 0x0400773E RID: 30526
		public SkillManager.GClass2257 TroubleFixingDurElite = new SkillManager.GClass2257
		{
			Id = EBuffId.TroubleFixingDurElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x0400773F RID: 30527
		public SkillManager.GClass2257 TroubleFixingMagElite = new SkillManager.GClass2257
		{
			Id = EBuffId.TroubleFixingMagElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007740 RID: 30528
		public SkillManager.GClass2257 TroubleFixingAmmoElite = new SkillManager.GClass2257
		{
			Id = EBuffId.TroubleFixingAmmoElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007741 RID: 30529
		public SkillManager.GClass2257 TroubleFixingExamineMalfElite = new SkillManager.GClass2257
		{
			Id = EBuffId.TroubleFixingExamineMalfElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007742 RID: 30530
		public SkillManager.SkillBuffClass ThrowingStrengthBuff = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.ThrowingStrengthBuff
		};

		// Token: 0x04007743 RID: 30531
		public SkillManager.SkillBuffClass ThrowingEnergyExpenses = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.ThrowingEnergyExpenses
		};

		// Token: 0x04007744 RID: 30532
		public SkillManager.GClass2257 ThrowingEliteBuff = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.ThrowingWeaponsBuffElite
		};

		// Token: 0x04007745 RID: 30533
		public SkillManager.SkillBuffClass DrawSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.DrawSpeed
		};

		// Token: 0x04007746 RID: 30534
		public SkillManager.SkillBuffClass DrawSound = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.DrawSound
		};

		// Token: 0x04007747 RID: 30535
		public SkillManager.GClass2257 DrawElite = new SkillManager.GClass2257
		{
			Id = EBuffId.DrawElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007748 RID: 30536
		public SkillManager.GClass2257 DrawTremor = new SkillManager.GClass2257
		{
			Id = EBuffId.DrawTremor,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x04007749 RID: 30537
		public const float NO_EXPENSE_AIM_TIMING = 5f;

		// Token: 0x0400774A RID: 30538
		public const float FAST_AIM_TIMING = 2f;

		// Token: 0x0400774B RID: 30539
		public readonly SkillClass[] Skills;

		// Token: 0x0400774C RID: 30540
		public readonly SkillClass[] DisplayList;

		// Token: 0x0400774D RID: 30541
		[NonSerialized]
		public List<Action> Unsubscribers = new List<Action>();

		// Token: 0x0400774E RID: 30542
		public readonly Dictionary<string, MasterSkillClass> Mastering = new Dictionary<string, MasterSkillClass>();

		// Token: 0x0400774F RID: 30543
		public readonly Dictionary<Type, WeaponSkillClass> WeaponSkills = new Dictionary<Type, WeaponSkillClass>();

		// Token: 0x04007755 RID: 30549
		public Player.BetterValueBlender NoExpenseAimSkillTimer = new Player.BetterValueBlender
		{
			Speed = 1f
		};

		// Token: 0x04007756 RID: 30550
		public readonly Player.BetterValueBlender FastAimTimer = new Player.BetterValueBlender
		{
			Speed = 1f
		};

		// Token: 0x04007757 RID: 30551
		public readonly SkillManager.GClass2261<SkillManager.GStruct279> SprintAction = new SkillManager.GClass2261<SkillManager.GStruct279>();

		// Token: 0x04007758 RID: 30552
		public readonly SkillManager.GClass2261<SkillManager.GStruct279> PushUp = new SkillManager.GClass2261<SkillManager.GStruct279>();

		// Token: 0x04007759 RID: 30553
		public readonly SkillManager.SkillActionClass ProneAction = new SkillManager.SkillActionClass();

		// Token: 0x0400775A RID: 30554
		public readonly SkillManager.GClass2261<SkillManager.GStruct279> MovementAction = new SkillManager.GClass2261<SkillManager.GStruct279>();

		// Token: 0x0400775B RID: 30555
		public readonly SkillManager.GClass2260<float> JumpAction = new SkillManager.GClass2260<float>();

		// Token: 0x0400775C RID: 30556
		public readonly SkillManager.GClass2260<Item> WeaponReloadAction = new SkillManager.GClass2260<Item>();

		// Token: 0x0400775D RID: 30557
		public readonly SkillManager.GClass2260<Item> WeaponShotAction = new SkillManager.GClass2260<Item>();

		// Token: 0x0400775E RID: 30558
		public readonly SkillManager.GClass2260<Item> WeaponChamberAction = new SkillManager.GClass2260<Item>();

		// Token: 0x0400775F RID: 30559
		public readonly SkillManager.SkillActionClass WeaponFixAction = new SkillManager.SkillActionClass();

		// Token: 0x04007760 RID: 30560
		public readonly SkillManager.SkillActionClass WeaponDrawAction = new SkillManager.SkillActionClass();

		// Token: 0x04007761 RID: 30561
		public readonly SkillManager.SkillActionClass WeaponAimAction = new SkillManager.SkillActionClass();

		// Token: 0x04007762 RID: 30562
		public readonly SkillManager.GClass2260<float> ShotAfterAim = new SkillManager.GClass2260<float>();

		// Token: 0x04007763 RID: 30563
		public readonly SkillManager.SkillActionClass RecoilAction = new SkillManager.SkillActionClass();

		// Token: 0x04007764 RID: 30564
		public readonly SkillManager.SkillActionClass FistfightAction = new SkillManager.SkillActionClass();

		// Token: 0x04007765 RID: 30565
		public readonly SkillManager.SkillActionClass ThrowAction = new SkillManager.SkillActionClass();

		// Token: 0x04007766 RID: 30566
		public readonly SkillManager.SkillActionClass HoldBreathAction = new SkillManager.SkillActionClass();

		// Token: 0x04007767 RID: 30567
		public readonly SkillManager.SkillActionClass DamageTakenAction = new SkillManager.SkillActionClass();

		// Token: 0x04007768 RID: 30568
		public readonly SkillManager.GClass2260<IEffect> HealthNegativeEffect = new SkillManager.GClass2260<IEffect>();

		// Token: 0x04007769 RID: 30569
		public readonly SkillManager.SkillActionClass LowHPDuration = new SkillManager.SkillActionClass();

		// Token: 0x0400776A RID: 30570
		public readonly SkillManager.SkillActionClass OnlineAction = new SkillManager.SkillActionClass();

		// Token: 0x0400776B RID: 30571
		public readonly SkillManager.SkillActionClass UniqueLoot = new SkillManager.SkillActionClass();

		// Token: 0x0400776C RID: 30572
		public readonly SkillManager.SkillActionClass ExamineAction = new SkillManager.SkillActionClass();

		// Token: 0x0400776D RID: 30573
		public readonly SkillManager.SkillActionClass ExamineWithInstruction = new SkillManager.SkillActionClass();

		// Token: 0x0400776E RID: 30574
		public readonly SkillManager.GClass2260<bool> LockpickAction = new SkillManager.GClass2260<bool>();

		// Token: 0x0400776F RID: 30575
		public readonly SkillManager.SkillActionClass RepairAction = new SkillManager.SkillActionClass();

		// Token: 0x04007770 RID: 30576
		public readonly SkillManager.GClass2260<bool> FindAction = new SkillManager.GClass2260<bool>();

		// Token: 0x04007771 RID: 30577
		public readonly SkillManager.GClass2260<int> TradeAction = new SkillManager.GClass2260<int>();

		// Token: 0x04007772 RID: 30578
		public readonly SkillManager.SkillActionClass SearchAction = new SkillManager.SkillActionClass();

		// Token: 0x04007773 RID: 30579
		public readonly SkillManager.SkillActionClass RaidLoadedAmmoAction = new SkillManager.SkillActionClass();

		// Token: 0x04007774 RID: 30580
		public readonly SkillManager.SkillActionClass RaidUnloadedAmmoAction = new SkillManager.SkillActionClass();

		// Token: 0x04007775 RID: 30581
		public readonly SkillManager.SkillActionClass MagazineCheckAction = new SkillManager.SkillActionClass();

		// Token: 0x04007776 RID: 30582
		public readonly SkillManager.GClass2260<SkillClass> AnySkillUp = new SkillManager.GClass2260<SkillClass>();

		// Token: 0x04007777 RID: 30583
		public readonly SkillManager.GClass2260<SkillClass> SkillProgress = new SkillManager.GClass2260<SkillClass>();

		// Token: 0x04007778 RID: 30584
		public readonly SkillManager.GClass2260<float> HydrationChanged = new SkillManager.GClass2260<float>();

		// Token: 0x04007779 RID: 30585
		public readonly SkillManager.GClass2260<float> EnergyChanged = new SkillManager.GClass2260<float>();

		// Token: 0x0400777A RID: 30586
		public readonly SkillManager.GClass2260<SkillManager.GClass2251> KillAction = new SkillManager.GClass2260<SkillManager.GClass2251>();

		// Token: 0x0400777B RID: 30587
		public readonly SkillManager.SkillActionClass SurgeryAction = new SkillManager.SkillActionClass();

		// Token: 0x0400777C RID: 30588
		public readonly SkillManager.GClass2261<float> HideoutCraftTimerAction = new SkillManager.GClass2261<float>();

		// Token: 0x0400777D RID: 30589
		public readonly SkillManager.SkillActionClass HideoutCompleteCraftAction = new SkillManager.SkillActionClass();

		// Token: 0x0400777E RID: 30590
		public readonly SkillManager.SkillActionClass HideoutZoneUpgradeAction = new SkillManager.GClass2260<float>();

		// Token: 0x0400777F RID: 30591
		public readonly SkillManager.SkillActionClass UniqueCrafting = new SkillManager.SkillActionClass();

		// Token: 0x04007780 RID: 30592
		public readonly SkillManager.SkillActionClass StimulatorNegativeBuff = new SkillManager.SkillActionClass();

		// Token: 0x04007781 RID: 30593
		public readonly SkillManager.SkillActionClass Exhaustion = new SkillManager.SkillActionClass();

		// Token: 0x04007782 RID: 30594
		public readonly SkillManager.SkillActionClass Dehydration = new SkillManager.SkillActionClass();

		// Token: 0x04007783 RID: 30595
		public readonly SkillManager.SkillActionClass WeaponRepairedAction = new SkillManager.SkillActionClass();

		// Token: 0x04007784 RID: 30596
		public readonly SkillManager.SkillActionClass LightArmorDamageTakenAction = new SkillManager.SkillActionClass();

		// Token: 0x04007785 RID: 30597
		public readonly SkillManager.SkillActionClass HeavyArmorDamageTakenAction = new SkillManager.SkillActionClass();

		// Token: 0x04007786 RID: 30598
		public readonly Dictionary<EAreaType, SkillManager.GClass2261<ValueTuple<float, bool>>> ConsumptionActions = new Dictionary<EAreaType, SkillManager.GClass2261<ValueTuple<float, bool>>>();

		// Token: 0x04007788 RID: 30600
		public SkillClass Perception;

		// Token: 0x04007789 RID: 30601
		public SkillClass Intellect;

		// Token: 0x0400778A RID: 30602
		public SkillClass Attention;

		// Token: 0x0400778B RID: 30603
		public SkillClass Immunity;

		// Token: 0x0400778C RID: 30604
		public SkillClass Charisma;

		// Token: 0x0400778D RID: 30605
		public SkillClass Memory;

		// Token: 0x0400778E RID: 30606
		public SkillClass Endurance;

		// Token: 0x0400778F RID: 30607
		public SkillClass Strength;

		// Token: 0x04007790 RID: 30608
		public SkillClass Vitality;

		// Token: 0x04007791 RID: 30609
		public SkillClass Health;

		// Token: 0x04007792 RID: 30610
		public SkillClass Metabolism;

		// Token: 0x04007793 RID: 30611
		public SkillClass StressResistance;

		// Token: 0x04007794 RID: 30612
		public SkillClass Sniping;

		// Token: 0x04007795 RID: 30613
		public SkillClass CovertMovement;

		// Token: 0x04007796 RID: 30614
		public SkillClass ProneMovement;

		// Token: 0x04007797 RID: 30615
		public SkillClass FirstAid;

		// Token: 0x04007798 RID: 30616
		public SkillClass FieldMedicine;

		// Token: 0x04007799 RID: 30617
		public SkillClass LightVests;

		// Token: 0x0400779A RID: 30618
		public SkillClass HeavyVests;

		// Token: 0x0400779B RID: 30619
		public SkillClass WeaponModding;

		// Token: 0x0400779C RID: 30620
		public SkillClass AdvancedModding;

		// Token: 0x0400779D RID: 30621
		public SkillClass NightOps;

		// Token: 0x0400779E RID: 30622
		public SkillClass SilentOps;

		// Token: 0x0400779F RID: 30623
		public SkillClass Lockpicking;

		// Token: 0x040077A0 RID: 30624
		public SkillClass Surgery;

		// Token: 0x040077A1 RID: 30625
		public SkillClass Search;

		// Token: 0x040077A2 RID: 30626
		public SkillClass WeaponTreatment;

		// Token: 0x040077A3 RID: 30627
		public SkillClass MagDrills;

		// Token: 0x040077A4 RID: 30628
		public SkillClass Freetrading;

		// Token: 0x040077A5 RID: 30629
		public SkillClass Auctions;

		// Token: 0x040077A6 RID: 30630
		public SkillClass Cleanoperations;

		// Token: 0x040077A7 RID: 30631
		public SkillClass Barter;

		// Token: 0x040077A8 RID: 30632
		public SkillClass Shadowconnections;

		// Token: 0x040077A9 RID: 30633
		public SkillClass Taskperformance;

		// Token: 0x040077AA RID: 30634
		public SkillClass Crafting;

		// Token: 0x040077AB RID: 30635
		public SkillClass HideoutManagement;

		// Token: 0x040077AC RID: 30636
		public readonly SkillManager.SkillBuffClass CovertMovementSoundVolume = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CovertMovementSoundVolume,
			BuffType = SkillManager.EBuffType.Simple
		};

		// Token: 0x040077AD RID: 30637
		public readonly SkillManager.SkillBuffClass CovertMovementEquipment = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CovertMovementEquipment,
			BuffType = SkillManager.EBuffType.Simple
		};

		// Token: 0x040077AE RID: 30638
		public readonly SkillManager.SkillBuffClass CovertMovementSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CovertMovementSpeed,
			BuffType = SkillManager.EBuffType.Simple
		};

		// Token: 0x040077AF RID: 30639
		public readonly SkillManager.GClass2257 CovertMovementElite = new SkillManager.GClass2257
		{
			Id = EBuffId.CovertMovementElite,
			BuffType = SkillManager.EBuffType.Elite
		};

		// Token: 0x040077B0 RID: 30640
		public readonly SkillManager.SkillBuffClass CovertMovementLoud = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.CovertMovementLoud,
			BuffType = SkillManager.EBuffType.Plebian
		};

		// Token: 0x040077B1 RID: 30641
		public readonly SkillManager.SkillBuffClass ProneMovementSpeed = new SkillManager.SkillBuffClass
		{
			Id = EBuffId.ProneMovementSpeed
		};

		// Token: 0x040077B2 RID: 30642
		public readonly SkillManager.SkillBuffClass ProneMovementVolume = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Switching,
			Id = EBuffId.ProneMovementVolume
		};

		// Token: 0x040077B3 RID: 30643
		public readonly SkillManager.GClass2257 ProneMovementEliteSprint = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.ProneMovementElite
		};

		// Token: 0x040077B4 RID: 30644
		public readonly SkillManager.SkillBuffClass SearchBuffSpeed = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Plebian,
			Id = EBuffId.SearchSpeed
		};

		// Token: 0x040077B5 RID: 30645
		public readonly SkillManager.GClass2257 SearchDouble = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.SearchDouble
		};

		// Token: 0x040077B6 RID: 30646
		public readonly SkillManager.SkillBuffClass SurgeryReducePenalty = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Switching,
			Id = EBuffId.SurgeryReducePenalty
		};

		// Token: 0x040077B7 RID: 30647
		public readonly SkillManager.SkillBuffClass SurgerySpeed = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Switching,
			Id = EBuffId.SurgerySpeed
		};

		// Token: 0x040077B8 RID: 30648
		public readonly SkillManager.SkillBuffClass HideoutResourceConsumption = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.HideoutResourceConsumption
		};

		// Token: 0x040077B9 RID: 30649
		public readonly SkillManager.SkillBuffClass ZoneBonusBoost = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.HideoutZoneBonusBoost
		};

		// Token: 0x040077BA RID: 30650
		public readonly SkillManager.GClass2257 HideoutExtraSlots = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.HideoutExtraSlots
		};

		// Token: 0x040077BB RID: 30651
		public readonly SkillManager.SkillBuffClass SingleCraftTimeReduce = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.CraftingSingleTimeReduce
		};

		// Token: 0x040077BC RID: 30652
		public readonly SkillManager.SkillBuffClass ContinueCraftTimeReduce = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.CraftingContinueTimeReduce
		};

		// Token: 0x040077BD RID: 30653
		public readonly SkillManager.GClass2257 EliteCrafting = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.CraftingElite
		};

		// Token: 0x040077BE RID: 30654
		public readonly SkillManager.SkillBuffClass WeaponDurabilityLosOnShotReduce = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.WeaponDurabilityLossOnShotReduce
		};

		// Token: 0x040077BF RID: 30655
		public readonly SkillManager.SkillBuffClass WearAmountRepairGunsReducePerLevel = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.WearAmountRepairGunsReducePerLevel
		};

		// Token: 0x040077C0 RID: 30656
		public readonly SkillManager.GClass2257 WearChanceRepairGunsReduceEliteLevel = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.WearChanceRepairGunsReduceEliteLevel
		};

		// Token: 0x040077C1 RID: 30657
		public readonly SkillManager.SkillBuffClass LightVestMoveSpeedPenaltyReduction = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.LightVestMoveSpeedPenaltyReduction
		};

		// Token: 0x040077C2 RID: 30658
		public readonly SkillManager.SkillBuffClass LightVestMeleeWeaponDamageReduction = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.LightVestMeleeWeaponDamageReduction
		};

		// Token: 0x040077C3 RID: 30659
		public readonly SkillManager.SkillBuffClass LightVestRepairDegradationReduction = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.LightVestRepairDegradationReduction
		};

		// Token: 0x040077C4 RID: 30660
		public readonly SkillManager.GClass2257 LightVestBleedingProtection = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.LightVestBleedingProtection
		};

		// Token: 0x040077C5 RID: 30661
		public readonly SkillManager.GClass2257 LightVestDeteriorationChanceOnRepairReduce = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.LightVestDeteriorationChanceOnRepairReduce
		};

		// Token: 0x040077C6 RID: 30662
		public readonly SkillManager.SkillBuffClass HeavyVestMoveSpeedPenaltyReduction = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.HeavyVestMoveSpeedPenaltyReduction
		};

		// Token: 0x040077C7 RID: 30663
		public readonly SkillManager.SkillBuffClass HeavyVestBluntThroughputDamageReduction = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.HeavyVestBluntThroughputDamageReduction
		};

		// Token: 0x040077C8 RID: 30664
		public readonly SkillManager.SkillBuffClass HeavyVestRepairDegradationReduction = new SkillManager.SkillBuffClass
		{
			BuffType = SkillManager.EBuffType.Simple,
			Id = EBuffId.HeavyVestRepairDegradationReduction
		};

		// Token: 0x040077C9 RID: 30665
		public readonly SkillManager.GClass2257 HeavyVestNoBodyDamageDeflectChance = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.HeavyVestNoBodyDamageDeflectChance
		};

		// Token: 0x040077CA RID: 30666
		public readonly SkillManager.GClass2257 HeavyVestDeteriorationChanceOnRepairReduce = new SkillManager.GClass2257
		{
			BuffType = SkillManager.EBuffType.Elite,
			Id = EBuffId.HeavyVestDeteriorationChanceOnRepairReduce
		};

		// Token: 0x040077CB RID: 30667
		public SkillClass BearAssaultoperations;

		// Token: 0x040077CC RID: 30668
		public SkillClass BearAuthority;

		// Token: 0x040077CD RID: 30669
		public SkillClass BearAksystems;

		// Token: 0x040077CE RID: 30670
		public SkillClass BearHeavycaliber;

		// Token: 0x040077CF RID: 30671
		public SkillClass BearRawpower;

		// Token: 0x040077D0 RID: 30672
		public SkillClass UsecArsystems;

		// Token: 0x040077D1 RID: 30673
		public SkillClass UsecDeepweaponmodding;

		// Token: 0x040077D2 RID: 30674
		public SkillClass UsecLongrangeoptics;

		// Token: 0x040077D3 RID: 30675
		public SkillClass UsecNegotiations;

		// Token: 0x040077D4 RID: 30676
		public SkillClass UsecTactics;

		// Token: 0x040077D5 RID: 30677
		public SkillClass BotReload;

		// Token: 0x040077D6 RID: 30678
		public SkillClass BotSoundGoef;

		// Token: 0x040077D7 RID: 30679
		public SkillManager.SkillBuffClass BotReloadSpeed = new SkillManager.SkillBuffClass();

		// Token: 0x040077D8 RID: 30680
		public SkillManager.SkillBuffClass BotSoundCoef = new SkillManager.SkillBuffClass();

		// Token: 0x02002A4A RID: 10826
		public class GClass2250
		{
			// Token: 0x0400F079 RID: 61561
			public float DeltaErgonomics;

			// Token: 0x0400F07A RID: 61562
			public float ReloadSpeed = 1f;

			// Token: 0x0400F07B RID: 61563
			public Vector2 RecoilSupression;

			// Token: 0x0400F07C RID: 61564
			public float FixSpeed = 1f;

			// Token: 0x0400F07D RID: 61565
			public float SwapSpeed = 1f;

			// Token: 0x0400F07E RID: 61566
			public float AimSpeed;

			// Token: 0x0400F07F RID: 61567
			public bool StiffDraw;

			// Token: 0x0400F080 RID: 61568
			public float AimMovementSpeed;

			// Token: 0x0400F081 RID: 61569
			public bool Maxed;

			// Token: 0x0400F082 RID: 61570
			public float DoubleActionRecoilReduce;

			// Token: 0x0400F083 RID: 61571
			public float MountingBonusErgo;

			// Token: 0x0400F084 RID: 61572
			public float BipodBonusErgo;
		}

		// Token: 0x02002A4B RID: 10827
		public enum EBuffType
		{
			// Token: 0x0400F086 RID: 61574
			Simple,
			// Token: 0x0400F087 RID: 61575
			Elite,
			// Token: 0x0400F088 RID: 61576
			Switching,
			// Token: 0x0400F089 RID: 61577
			Plebian
		}

		// Token: 0x02002A4C RID: 10828
		public struct GStruct279
		{
			// Token: 0x0400F08A RID: 61578
			public float Noise;

			// Token: 0x0400F08B RID: 61579
			public float Overweight;

			// Token: 0x0400F08C RID: 61580
			public float Fatigue;
		}

		// Token: 0x02002A4D RID: 10829
		public class GClass2251
		{
			// Token: 0x0400F08D RID: 61581
			public float Distance;

			// Token: 0x0400F08E RID: 61582
			public EBodyPart BodyPart;

			// Token: 0x0400F08F RID: 61583
			public bool HoldBreath;
		}

		// Token: 0x02002A4E RID: 10830
		public abstract class SkillBuffAbstractClass
		{
			// Token: 0x17002FFD RID: 12285
			// (get) Token: 0x06012984 RID: 76164 RVA: 0x00242571 File Offset: 0x00240771
			public virtual object ValueObj
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06012985 RID: 76165 RVA: 0x00242574 File Offset: 0x00240774
			public SkillBuffAbstractClass()
			{
			}

			// Token: 0x0400F090 RID: 61584
			public EBuffId Id;

			// Token: 0x0400F091 RID: 61585
			public SkillManager.EBuffType BuffType;

			// Token: 0x0400F092 RID: 61586
			public bool HidenForPlayers;

			// Token: 0x0400F093 RID: 61587
			public Action<int> BaseRuleFunc;

			// Token: 0x0400F094 RID: 61588
			public Action EliteRuleFunc;
		}

		// Token: 0x02002A4F RID: 10831
		public class SkillBuffClass : SkillManager.SkillBuffAbstractClass
		{
			// Token: 0x17002FFE RID: 12286
			// (get) Token: 0x06012986 RID: 76166 RVA: 0x0024257C File Offset: 0x0024077C
			public override object ValueObj
			{
				get
				{
					return this.Value;
				}
			}

			// Token: 0x06012987 RID: 76167 RVA: 0x00242589 File Offset: 0x00240789
			public static implicit operator float(SkillManager.SkillBuffClass buff)
			{
				return buff.Value;
			}

			// Token: 0x06012988 RID: 76168 RVA: 0x00242591 File Offset: 0x00240791
			public virtual SkillManager.SkillBuffClass Default(float val)
			{
				this.Value = val;
				return this;
			}

			// Token: 0x06012989 RID: 76169 RVA: 0x0068B584 File Offset: 0x00689784
			public SkillManager.SkillBuffClass PerLevel(float factor)
			{
				SkillManager.SkillBuffClass.Class1425 @class = new SkillManager.SkillBuffClass.Class1425();
				@class.SkillBuffClass = this;
				@class.factor = factor;
				this.BaseRuleFunc = new Action<int>(@class.method_0);
				return this;
			}

			// Token: 0x0601298A RID: 76170 RVA: 0x0068B5B8 File Offset: 0x006897B8
			public SkillManager.SkillBuffClass Max(float factor)
			{
				SkillManager.SkillBuffClass.Class1426 @class = new SkillManager.SkillBuffClass.Class1426();
				@class.SkillBuffClass = this;
				@class.factor = factor;
				@class.factor /= 50f;
				this.BaseRuleFunc = new Action<int>(@class.method_0);
				return this;
			}

			// Token: 0x0601298B RID: 76171 RVA: 0x0068B600 File Offset: 0x00689800
			public SkillManager.SkillBuffClass Custom(Func<int, float> rule)
			{
				SkillManager.SkillBuffClass.Class1427 @class = new SkillManager.SkillBuffClass.Class1427();
				@class.SkillBuffClass = this;
				@class.rule = rule;
				this.BaseRuleFunc = new Action<int>(@class.method_0);
				return this;
			}

			// Token: 0x0601298C RID: 76172 RVA: 0x0068B634 File Offset: 0x00689834
			public SkillManager.SkillBuffClass Elite(float absolute)
			{
				SkillManager.SkillBuffClass.Class1428 @class = new SkillManager.SkillBuffClass.Class1428();
				@class.SkillBuffClass = this;
				@class.absolute = absolute;
				this.EliteRuleFunc = new Action(@class.method_0);
				return this;
			}

			// Token: 0x0601298D RID: 76173 RVA: 0x0024259B File Offset: 0x0024079B
			public virtual void Apply(ref float val)
			{
				throw new NotImplementedException("FloatBuff shall be applied manually");
			}

			// Token: 0x0601298E RID: 76174 RVA: 0x002425A7 File Offset: 0x002407A7
			public virtual float Apply(float val)
			{
				throw new NotImplementedException("FloatBuff shall be applied manually");
			}

			// Token: 0x0400F095 RID: 61589
			public float Value;

			// Token: 0x02003A3B RID: 14907
			[CompilerGenerated]
			public class Class1425
			{
				// Token: 0x0601600C RID: 90124 RVA: 0x0026880F File Offset: 0x00266A0F
				public void method_0(int level)
				{
					this.SkillBuffClass.Value = (float)level * this.factor;
				}

				// Token: 0x04012A6A RID: 76394
				public SkillManager.SkillBuffClass SkillBuffClass;

				// Token: 0x04012A6B RID: 76395
				public float factor;
			}

			// Token: 0x02003A3C RID: 14908
			[CompilerGenerated]
			public class Class1426
			{
				// Token: 0x0601600E RID: 90126 RVA: 0x0026882D File Offset: 0x00266A2D
				public void method_0(int level)
				{
					this.SkillBuffClass.Value = (float)level * this.factor;
				}

				// Token: 0x04012A6C RID: 76396
				public SkillManager.SkillBuffClass SkillBuffClass;

				// Token: 0x04012A6D RID: 76397
				public float factor;
			}

			// Token: 0x02003A3D RID: 14909
			[CompilerGenerated]
			public class Class1427
			{
				// Token: 0x06016010 RID: 90128 RVA: 0x0026884B File Offset: 0x00266A4B
				public void method_0(int level)
				{
					this.SkillBuffClass.Value = this.rule(level);
				}

				// Token: 0x04012A6E RID: 76398
				public SkillManager.SkillBuffClass SkillBuffClass;

				// Token: 0x04012A6F RID: 76399
				public Func<int, float> rule;
			}

			// Token: 0x02003A3E RID: 14910
			[CompilerGenerated]
			public class Class1428
			{
				// Token: 0x06016012 RID: 90130 RVA: 0x0026886C File Offset: 0x00266A6C
				public void method_0()
				{
					this.SkillBuffClass.Value = this.absolute;
				}

				// Token: 0x04012A70 RID: 76400
				public SkillManager.SkillBuffClass SkillBuffClass;

				// Token: 0x04012A71 RID: 76401
				public float absolute;
			}
		}

		// Token: 0x02002A50 RID: 10832
		public class GClass2254 : SkillManager.SkillBuffClass
		{
			// Token: 0x1400048F RID: 1167
			// (add) Token: 0x06012990 RID: 76176 RVA: 0x0068B668 File Offset: 0x00689868
			// (remove) Token: 0x06012991 RID: 76177 RVA: 0x0068B6A0 File Offset: 0x006898A0
			public event Action<bool> OnResult
			{
				[CompilerGenerated]
				add
				{
					Action<bool> action = this.action_0;
					Action<bool> action2;
					do
					{
						action2 = action;
						Action<bool> value2 = (Action<bool>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<bool> action = this.action_0;
					Action<bool> action2;
					do
					{
						action2 = action;
						Action<bool> value2 = (Action<bool>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<bool>>(ref this.action_0, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x06012992 RID: 76178 RVA: 0x0068B6D8 File Offset: 0x006898D8
			public bool Roll()
			{
				if (this.Value <= 0f)
				{
					return false;
				}
				bool flag = UnityEngine.Random.Range(0f, 1f) <= this.Value;
				Action<bool> action = this.action_0;
				if (action != null)
				{
					action(flag);
				}
				return flag;
			}

			// Token: 0x06012993 RID: 76179 RVA: 0x0068B724 File Offset: 0x00689924
			public bool Roll(float precomputed)
			{
				if (this.Value <= 0f)
				{
					return false;
				}
				bool flag = precomputed <= this.Value;
				Action<bool> action = this.action_0;
				if (action != null)
				{
					action(flag);
				}
				return flag;
			}

			// Token: 0x0400F096 RID: 61590
			[CompilerGenerated]
			private Action<bool> action_0;
		}

		// Token: 0x02002A51 RID: 10833
		public class GClass2255 : SkillManager.SkillBuffClass
		{
			// Token: 0x06012995 RID: 76181 RVA: 0x002425C3 File Offset: 0x002407C3
			public override void Apply(ref float val)
			{
				val *= 1f + this.Value;
			}

			// Token: 0x06012996 RID: 76182 RVA: 0x002425D6 File Offset: 0x002407D6
			public override float Apply(float val)
			{
				return val * (1f + this.Value);
			}
		}

		// Token: 0x02002A52 RID: 10834
		public class GClass2256 : SkillManager.SkillBuffClass
		{
			// Token: 0x06012998 RID: 76184 RVA: 0x002425EE File Offset: 0x002407EE
			public override void Apply(ref float val)
			{
				val *= 1f - this.Value;
			}

			// Token: 0x06012999 RID: 76185 RVA: 0x00242601 File Offset: 0x00240801
			public override float Apply(float val)
			{
				return val * (1f - this.Value);
			}
		}

		// Token: 0x02002A53 RID: 10835
		public class GClass2257 : SkillManager.SkillBuffAbstractClass
		{
			// Token: 0x17002FFF RID: 12287
			// (get) Token: 0x0601299B RID: 76187 RVA: 0x00242619 File Offset: 0x00240819
			public override object ValueObj
			{
				get
				{
					return this.Value;
				}
			}

			// Token: 0x0601299C RID: 76188 RVA: 0x00242626 File Offset: 0x00240826
			public GClass2257()
			{
				this.BaseRuleFunc = new Action<int>(this.method_0);
				this.EliteRuleFunc = new Action(this.method_1);
			}

			// Token: 0x0601299D RID: 76189 RVA: 0x00242652 File Offset: 0x00240852
			public static implicit operator bool(SkillManager.GClass2257 buff)
			{
				return buff.Value;
			}

			// Token: 0x0601299E RID: 76190 RVA: 0x0024265A File Offset: 0x0024085A
			[CompilerGenerated]
			public void method_0(int level)
			{
				this.Value = false;
			}

			// Token: 0x0601299F RID: 76191 RVA: 0x00242663 File Offset: 0x00240863
			[CompilerGenerated]
			public void method_1()
			{
				this.Value = true;
			}

			// Token: 0x0400F097 RID: 61591
			public bool Value;
		}

		// Token: 0x02002A54 RID: 10836
		[Obsolete]
		public class GClass2258<T> : SkillManager.SkillBuffAbstractClass
		{
			// Token: 0x17003000 RID: 12288
			// (get) Token: 0x060129A0 RID: 76192 RVA: 0x0024266C File Offset: 0x0024086C
			public override object ValueObj
			{
				get
				{
					return this.Value;
				}
			}

			// Token: 0x060129A1 RID: 76193 RVA: 0x00242679 File Offset: 0x00240879
			public static implicit operator T(SkillManager.GClass2258<T> buff)
			{
				return buff.Value;
			}

			// Token: 0x060129A2 RID: 76194 RVA: 0x0068B760 File Offset: 0x00689960
			public SkillManager.GClass2258<T> BaseRule(Func<int, T> rule)
			{
				SkillManager.GClass2258<T>.Class1429 @class = new SkillManager.GClass2258<T>.Class1429();
				@class.gclass2258_0 = this;
				@class.rule = rule;
				this.BaseRuleFunc = new Func<int, T>(@class.method_0);
				return this;
			}

			// Token: 0x060129A3 RID: 76195 RVA: 0x0068B794 File Offset: 0x00689994
			public SkillManager.GClass2258<T> EliteRule(Func<T> rule)
			{
				SkillManager.GClass2258<T>.Class1430 @class = new SkillManager.GClass2258<T>.Class1430();
				@class.gclass2258_0 = this;
				@class.rule = rule;
				this.EliteRuleFunc = new Func<T>(@class.method_0);
				return this;
			}

			// Token: 0x0400F098 RID: 61592
			public T Value;

			// Token: 0x0400F099 RID: 61593
			public new Func<int, T> BaseRuleFunc;

			// Token: 0x0400F09A RID: 61594
			public new Func<T> EliteRuleFunc;

			// Token: 0x02003A3F RID: 14911
			[CompilerGenerated]
			public class Class1429
			{
				// Token: 0x06016014 RID: 90132 RVA: 0x00733D1C File Offset: 0x00731F1C
				public T method_0(int level)
				{
					return this.gclass2258_0.Value = this.rule(level);
				}

				// Token: 0x04012A72 RID: 76402
				public SkillManager.GClass2258<T> gclass2258_0;

				// Token: 0x04012A73 RID: 76403
				public Func<int, T> rule;
			}

			// Token: 0x02003A40 RID: 14912
			[CompilerGenerated]
			public class Class1430
			{
				// Token: 0x06016016 RID: 90134 RVA: 0x00733D44 File Offset: 0x00731F44
				public T method_0()
				{
					return this.gclass2258_0.Value = this.rule();
				}

				// Token: 0x04012A74 RID: 76404
				public SkillManager.GClass2258<T> gclass2258_0;

				// Token: 0x04012A75 RID: 76405
				public Func<T> rule;
			}
		}

		// Token: 0x02002A55 RID: 10837
		public class SkillActionClass
		{
			// Token: 0x14000490 RID: 1168
			// (add) Token: 0x060129A5 RID: 76197 RVA: 0x0068B7C8 File Offset: 0x006899C8
			// (remove) Token: 0x060129A6 RID: 76198 RVA: 0x0068B800 File Offset: 0x00689A00
			public event Action<SkillManager.SkillActionClass, float> ExternalEvent
			{
				[CompilerGenerated]
				add
				{
					Action<SkillManager.SkillActionClass, float> action = this.action_0;
					Action<SkillManager.SkillActionClass, float> action2;
					do
					{
						action2 = action;
						Action<SkillManager.SkillActionClass, float> value2 = (Action<SkillManager.SkillActionClass, float>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<SkillManager.SkillActionClass, float>>(ref this.action_0, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<SkillManager.SkillActionClass, float> action = this.action_0;
					Action<SkillManager.SkillActionClass, float> action2;
					do
					{
						action2 = action;
						Action<SkillManager.SkillActionClass, float> value2 = (Action<SkillManager.SkillActionClass, float>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<SkillManager.SkillActionClass, float>>(ref this.action_0, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x060129A7 RID: 76199 RVA: 0x00242689 File Offset: 0x00240889
			public virtual void Complete(float val = 1f)
			{
				if (this.Float_0 > 0f)
				{
					this.method_0(Time.time - this.Float_0);
					this.Float_0 = 0f;
					return;
				}
				this.method_0(val);
			}

			// Token: 0x060129A8 RID: 76200 RVA: 0x0068B838 File Offset: 0x00689A38
			public SkillManager.SkillActionClass Log(string log)
			{
				SkillManager.SkillActionClass.Class1431 @class = new SkillManager.SkillActionClass.Class1431();
				@class.log = log;
				this.ExternalEvent += @class.method_0;
				return this;
			}

			// Token: 0x060129A9 RID: 76201 RVA: 0x002426BD File Offset: 0x002408BD
			public virtual void Begin()
			{
				this.Float_0 = Time.time;
			}

			// Token: 0x060129AA RID: 76202 RVA: 0x002426CA File Offset: 0x002408CA
			public void method_0(float val)
			{
				Action<SkillManager.SkillActionClass, float> action = this.action_0;
				if (action == null)
				{
					return;
				}
				action(this, val * this.FactorValue);
			}

			// Token: 0x060129AB RID: 76203 RVA: 0x002426E5 File Offset: 0x002408E5
			public SkillManager.SkillActionClass Factor(float fac, bool nonWeaponSkill = true)
			{
				this.FactorValue = (nonWeaponSkill ? (fac * Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.SkillProgressRate) : (fac * Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.WeaponSkillProgressRate));
				return this;
			}

			// Token: 0x0400F09B RID: 61595
			[CompilerGenerated]
			private Action<SkillManager.SkillActionClass, float> action_0;

			// Token: 0x0400F09C RID: 61596
			public float FactorValue = 1f;

			// Token: 0x0400F09D RID: 61597
			public bool SimpleCalculation;

			// Token: 0x0400F09E RID: 61598
			[NonSerialized]
			public float Float_0;

			// Token: 0x02003A41 RID: 14913
			[CompilerGenerated]
			public class Class1431
			{
				// Token: 0x06016018 RID: 90136 RVA: 0x00268897 File Offset: 0x00266A97
				public void method_0(SkillManager.SkillActionClass _, float f)
				{
					Debug.Log(string.Format(this.log, f));
				}

				// Token: 0x04012A76 RID: 76406
				public string log;
			}
		}

		// Token: 0x02002A56 RID: 10838
		public class GClass2260<T> : SkillManager.SkillActionClass
		{
			// Token: 0x14000491 RID: 1169
			// (add) Token: 0x060129AD RID: 76205 RVA: 0x0068B868 File Offset: 0x00689A68
			// (remove) Token: 0x060129AE RID: 76206 RVA: 0x0068B8A0 File Offset: 0x00689AA0
			public event Action<float, T> InnerEvent
			{
				[CompilerGenerated]
				add
				{
					Action<float, T> action = this.Action_1;
					Action<float, T> action2;
					do
					{
						action2 = action;
						Action<float, T> value2 = (Action<float, T>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<float, T>>(ref this.Action_1, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<float, T> action = this.Action_1;
					Action<float, T> action2;
					do
					{
						action2 = action;
						Action<float, T> value2 = (Action<float, T>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<float, T>>(ref this.Action_1, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x060129AF RID: 76207 RVA: 0x00242728 File Offset: 0x00240928
			public GClass2260()
			{
			}

			// Token: 0x060129B0 RID: 76208 RVA: 0x0068B8D8 File Offset: 0x00689AD8
			public GClass2260(SkillManager.GClass2260<T> action, Func<T, bool> condition)
			{
				SkillManager.GClass2260<T>.Class1432 @class = new SkillManager.GClass2260<T>.Class1432();
				@class.condition = condition;
				base..ctor();
				@class.gclass2260_0 = this;
				action.InnerEvent += @class.method_0;
			}

			// Token: 0x060129B1 RID: 76209 RVA: 0x00242730 File Offset: 0x00240930
			public void Complete(T filter, float val = 1f)
			{
				Action<float, T> action_ = this.Action_1;
				if (action_ == null)
				{
					return;
				}
				action_((this.Float_0 > 0f) ? (Time.time - this.Float_0) : (val * this.FactorValue), filter);
			}

			// Token: 0x060129B2 RID: 76210 RVA: 0x00242766 File Offset: 0x00240966
			public SkillManager.SkillActionClass Where(Func<T, bool> condition)
			{
				return new SkillManager.GClass2260<T>(this, condition);
			}

			// Token: 0x0400F09F RID: 61599
			[CompilerGenerated]
			[NonSerialized]
			public Action<float, T> Action_1;

			// Token: 0x02003A42 RID: 14914
			[CompilerGenerated]
			public class Class1432
			{
				// Token: 0x0601601A RID: 90138 RVA: 0x002688B7 File Offset: 0x00266AB7
				public void method_0(float val, T filter1)
				{
					if (this.condition(filter1))
					{
						this.gclass2260_0.method_0(val);
					}
				}

				// Token: 0x04012A77 RID: 76407
				public Func<T, bool> condition;

				// Token: 0x04012A78 RID: 76408
				public SkillManager.GClass2260<T> gclass2260_0;
			}
		}

		// Token: 0x02002A57 RID: 10839
		public class GClass2261<T> : SkillManager.SkillActionClass
		{
			// Token: 0x060129B3 RID: 76211 RVA: 0x0024276F File Offset: 0x0024096F
			public GClass2261()
			{
				base.Factor(1f, true);
			}

			// Token: 0x14000492 RID: 1170
			// (add) Token: 0x060129B4 RID: 76212 RVA: 0x0068B914 File Offset: 0x00689B14
			// (remove) Token: 0x060129B5 RID: 76213 RVA: 0x0068B94C File Offset: 0x00689B4C
			public event Action<float, T> InnerEvent
			{
				[CompilerGenerated]
				add
				{
					Action<float, T> action = this.Action_1;
					Action<float, T> action2;
					do
					{
						action2 = action;
						Action<float, T> value2 = (Action<float, T>)Delegate.Combine(action2, value);
						action = Interlocked.CompareExchange<Action<float, T>>(ref this.Action_1, value2, action2);
					}
					while (action != action2);
				}
				[CompilerGenerated]
				remove
				{
					Action<float, T> action = this.Action_1;
					Action<float, T> action2;
					do
					{
						action2 = action;
						Action<float, T> value2 = (Action<float, T>)Delegate.Remove(action2, value);
						action = Interlocked.CompareExchange<Action<float, T>>(ref this.Action_1, value2, action2);
					}
					while (action != action2);
				}
			}

			// Token: 0x060129B6 RID: 76214 RVA: 0x0068B984 File Offset: 0x00689B84
			public GClass2261(SkillManager.GClass2261<T> action, Func<T, float> condition)
			{
				SkillManager.GClass2261<T>.Class1433 @class = new SkillManager.GClass2261<T>.Class1433();
				@class.condition = condition;
				base..ctor();
				@class.gclass2261_0 = this;
				action.InnerEvent += @class.method_0;
			}

			// Token: 0x060129B7 RID: 76215 RVA: 0x00242784 File Offset: 0x00240984
			public void Complete(T filter, float val = 1f)
			{
				Action<float, T> action_ = this.Action_1;
				if (action_ == null)
				{
					return;
				}
				action_((this.Float_0 > 0f) ? (Time.time - this.Float_0) : val, filter);
			}

			// Token: 0x060129B8 RID: 76216 RVA: 0x002427B3 File Offset: 0x002409B3
			public SkillManager.SkillActionClass Factor(Func<T, float> condition)
			{
				return new SkillManager.GClass2261<T>(this, condition);
			}

			// Token: 0x0400F0A0 RID: 61600
			[CompilerGenerated]
			[NonSerialized]
			public Action<float, T> Action_1;

			// Token: 0x02003A43 RID: 14915
			[CompilerGenerated]
			public class Class1433
			{
				// Token: 0x0601601C RID: 90140 RVA: 0x00733D6C File Offset: 0x00731F6C
				public void method_0(float val, T filter1)
				{
					float num = this.condition(filter1);
					this.gclass2261_0.FactorValue = Singleton<BackendConfigSettingsClass>.Instance.SkillsSettings.SkillProgressRate;
					if (num > 0f)
					{
						this.gclass2261_0.method_0(val * num);
					}
				}

				// Token: 0x04012A79 RID: 76409
				public Func<T, float> condition;

				// Token: 0x04012A7A RID: 76410
				public SkillManager.GClass2261<T> gclass2261_0;
			}
		}

		// Token: 0x02002A58 RID: 10840
		[CompilerGenerated]
		[Serializable]
		public class Class1434
		{
			// Token: 0x060129BB RID: 76219 RVA: 0x002427D0 File Offset: 0x002409D0
			public float method_0(int _)
			{
				return 1f;
			}

			// Token: 0x060129BC RID: 76220 RVA: 0x002427D7 File Offset: 0x002409D7
			public bool method_1(SkillClass skill)
			{
				return skill.Id == ESkillId.Lockpicking;
			}

			// Token: 0x060129BD RID: 76221 RVA: 0x002427E3 File Offset: 0x002409E3
			public bool method_2(SkillClass skill)
			{
				return skill.Id == ESkillId.Crafting;
			}

			// Token: 0x060129BE RID: 76222 RVA: 0x002427EF File Offset: 0x002409EF
			public bool method_3(bool x)
			{
				return x;
			}

			// Token: 0x060129BF RID: 76223 RVA: 0x002427F2 File Offset: 0x002409F2
			public bool method_4(bool x)
			{
				return !x;
			}

			// Token: 0x060129C0 RID: 76224 RVA: 0x002427F8 File Offset: 0x002409F8
			public bool method_5(SkillClass skill)
			{
				return skill.Id == ESkillId.Intellect;
			}

			// Token: 0x060129C1 RID: 76225 RVA: 0x00242803 File Offset: 0x00240A03
			public bool method_6(SkillClass skill)
			{
				return skill.Id == ESkillId.Attention;
			}

			// Token: 0x060129C2 RID: 76226 RVA: 0x0024280F File Offset: 0x00240A0F
			public bool method_7(SkillClass skill)
			{
				return skill.Id == ESkillId.Perception;
			}

			// Token: 0x060129C3 RID: 76227 RVA: 0x0024281A File Offset: 0x00240A1A
			public bool method_8(IEffect effect)
			{
				return effect is GInterface341;
			}

			// Token: 0x060129C4 RID: 76228 RVA: 0x00242825 File Offset: 0x00240A25
			public bool method_9(float x)
			{
				return x > 0f;
			}

			// Token: 0x060129C5 RID: 76229 RVA: 0x0024282F File Offset: 0x00240A2F
			public bool method_10(float x)
			{
				return x > 0f;
			}

			// Token: 0x060129C6 RID: 76230 RVA: 0x00242839 File Offset: 0x00240A39
			public bool method_11(IEffect effect)
			{
				return effect is GInterface357;
			}

			// Token: 0x060129C7 RID: 76231 RVA: 0x00242844 File Offset: 0x00240A44
			public bool method_12(IEffect effect)
			{
				return effect is GInterface346;
			}

			// Token: 0x060129C8 RID: 76232 RVA: 0x0024284F File Offset: 0x00240A4F
			public float method_13(int i)
			{
				return 1f + (float)i * 0.01f;
			}

			// Token: 0x060129C9 RID: 76233 RVA: 0x0024285F File Offset: 0x00240A5F
			public bool method_14(SkillClass x)
			{
				return x.Id == ESkillId.FieldMedicine || x.Id == ESkillId.FirstAid;
			}

			// Token: 0x060129CA RID: 76234 RVA: 0x00242877 File Offset: 0x00240A77
			public bool method_15(bool x)
			{
				return x;
			}

			// Token: 0x060129CB RID: 76235 RVA: 0x0024287A File Offset: 0x00240A7A
			public bool method_16(SkillManager.GClass2251 p)
			{
				return p.Distance >= 70f && p.HoldBreath && p.BodyPart == EBodyPart.Head;
			}

			// Token: 0x060129CC RID: 76236 RVA: 0x0024289C File Offset: 0x00240A9C
			public float method_17(int i)
			{
				return Mathf.Clamp((float)i / 10f, 0f, 2f);
			}

			// Token: 0x0400F0A1 RID: 61601
			public static readonly SkillManager.Class1434 class1434_0 = new SkillManager.Class1434();

			// Token: 0x0400F0A2 RID: 61602
			public static Func<int, float> func_0;

			// Token: 0x0400F0A3 RID: 61603
			public static Func<SkillClass, bool> func_1;

			// Token: 0x0400F0A4 RID: 61604
			public static Func<SkillClass, bool> func_2;

			// Token: 0x0400F0A5 RID: 61605
			public static Func<bool, bool> func_3;

			// Token: 0x0400F0A6 RID: 61606
			public static Func<bool, bool> func_4;

			// Token: 0x0400F0A7 RID: 61607
			public static Func<SkillClass, bool> func_5;

			// Token: 0x0400F0A8 RID: 61608
			public static Func<SkillClass, bool> func_6;

			// Token: 0x0400F0A9 RID: 61609
			public static Func<SkillClass, bool> func_7;

			// Token: 0x0400F0AA RID: 61610
			public static Func<IEffect, bool> func_8;

			// Token: 0x0400F0AB RID: 61611
			public static Func<float, bool> func_9;

			// Token: 0x0400F0AC RID: 61612
			public static Func<float, bool> func_10;

			// Token: 0x0400F0AD RID: 61613
			public static Func<IEffect, bool> func_11;

			// Token: 0x0400F0AE RID: 61614
			public static Func<IEffect, bool> func_12;

			// Token: 0x0400F0AF RID: 61615
			public static Func<int, float> func_13;

			// Token: 0x0400F0B0 RID: 61616
			public static Func<SkillClass, bool> func_14;

			// Token: 0x0400F0B1 RID: 61617
			public static Func<bool, bool> func_15;

			// Token: 0x0400F0B2 RID: 61618
			public static Func<SkillManager.GClass2251, bool> func_16;

			// Token: 0x0400F0B3 RID: 61619
			public static Func<int, float> func_17;
		}

		// Token: 0x02002A59 RID: 10841
		[CompilerGenerated]
		public class Class1435
		{
			// Token: 0x060129CE RID: 76238 RVA: 0x002428BD File Offset: 0x00240ABD
			public bool method_0(BackendConfigSettingsClass.GClass1734 x)
			{
				return x.Id == this.mastering.Id;
			}

			// Token: 0x0400F0B4 RID: 61620
			public SkillsDescriptorClass.GClass2226 mastering;
		}

		// Token: 0x02002A5A RID: 10842
		[CompilerGenerated]
		public class Class1436
		{
			// Token: 0x060129D0 RID: 76240 RVA: 0x002428DD File Offset: 0x00240ADD
			public void method_0()
			{
				Action<AbstractSkillClass> onSkillLevelChanged = this.skillManager_0.OnSkillLevelChanged;
				if (onSkillLevelChanged == null)
				{
					return;
				}
				onSkillLevelChanged(this.skill);
			}

			// Token: 0x060129D1 RID: 76241 RVA: 0x002428FA File Offset: 0x00240AFA
			public void method_1()
			{
				Action<AbstractSkillClass> onSkillExperienceChanged = this.skillManager_0.OnSkillExperienceChanged;
				if (onSkillExperienceChanged == null)
				{
					return;
				}
				onSkillExperienceChanged(this.skill);
			}

			// Token: 0x0400F0B5 RID: 61621
			public SkillClass skill;

			// Token: 0x0400F0B6 RID: 61622
			public SkillManager skillManager_0;
		}

		// Token: 0x02002A5B RID: 10843
		[CompilerGenerated]
		public class Class1437
		{
			// Token: 0x060129D3 RID: 76243 RVA: 0x0024291F File Offset: 0x00240B1F
			public bool method_0(BackendConfigSettingsClass.GClass1734 x)
			{
				return x.Id == this.weaponTemplateId;
			}

			// Token: 0x0400F0B7 RID: 61623
			public string weaponTemplateId;
		}

		// Token: 0x02002A5C RID: 10844
		[CompilerGenerated]
		public class Class1438
		{
			// Token: 0x060129D5 RID: 76245 RVA: 0x0024293A File Offset: 0x00240B3A
			public bool method_0(Item x)
			{
				return x != null && SkillManager.MasteringGroup(x.TemplateId) == this.group;
			}

			// Token: 0x060129D6 RID: 76246 RVA: 0x00242959 File Offset: 0x00240B59
			public void method_1()
			{
				Action<MasterSkillClass> weaponMastered = this.skillManager_0.WeaponMastered;
				if (weaponMastered == null)
				{
					return;
				}
				weaponMastered(this.newMastering);
			}

			// Token: 0x060129D7 RID: 76247 RVA: 0x00242976 File Offset: 0x00240B76
			public void method_2()
			{
				Action<MasterSkillClass> onMasteringExperienceChanged = this.skillManager_0.OnMasteringExperienceChanged;
				if (onMasteringExperienceChanged == null)
				{
					return;
				}
				onMasteringExperienceChanged(this.newMastering);
			}

			// Token: 0x0400F0B8 RID: 61624
			public BackendConfigSettingsClass.GClass1734 group;

			// Token: 0x0400F0B9 RID: 61625
			public SkillManager skillManager_0;

			// Token: 0x0400F0BA RID: 61626
			public MasterSkillClass newMastering;
		}

		// Token: 0x02002A5D RID: 10845
		[CompilerGenerated]
		public class Class1439
		{
			// Token: 0x060129D9 RID: 76249 RVA: 0x0024299B File Offset: 0x00240B9B
			public bool method_0(KeyValuePair<string, MasterSkillClass> x)
			{
				return x.Value.MasteringGroup.Templates.Contains(this.templateId);
			}

			// Token: 0x0400F0BB RID: 61627
			public string templateId;
		}

		// Token: 0x02002A5E RID: 10846
		[CompilerGenerated]
		public class Class1440
		{
			// Token: 0x060129DB RID: 76251 RVA: 0x002429C1 File Offset: 0x00240BC1
			public bool method_0(SkillClass x)
			{
				return x.Id == this.newSkillInfo.Id;
			}

			// Token: 0x0400F0BC RID: 61628
			public SkillClass newSkillInfo;
		}

		// Token: 0x02002A5F RID: 10847
		[CompilerGenerated]
		public class Class1441
		{
			// Token: 0x060129DD RID: 76253 RVA: 0x0068B9C0 File Offset: 0x00689BC0
			public float method_0(SkillManager.GStruct279 movement)
			{
				if (movement.Overweight <= 0f)
				{
					return this.skillManager_0.Settings.Endurance.SprintAction * (1f + this.skillManager_0.Settings.Endurance.GainPerFatigueStack * movement.Fatigue);
				}
				return 0f;
			}

			// Token: 0x060129DE RID: 76254 RVA: 0x0068BA18 File Offset: 0x00689C18
			public float method_1(SkillManager.GStruct279 movement)
			{
				if (movement.Overweight <= 0f)
				{
					return this.skillManager_0.Settings.Endurance.MovementAction * (1f + this.skillManager_0.Settings.Endurance.GainPerFatigueStack * movement.Fatigue);
				}
				return 0f;
			}

			// Token: 0x060129DF RID: 76255 RVA: 0x0068BA70 File Offset: 0x00689C70
			public float method_2(SkillManager.GStruct279 movement)
			{
				if (movement.Overweight <= 0f)
				{
					return 0f;
				}
				return Mathf.Lerp(this.skillManager_0.Settings.Strength.SprintActionMin, this.skillManager_0.Settings.Strength.SprintActionMax, movement.Overweight);
			}

			// Token: 0x060129E0 RID: 76256 RVA: 0x0068BAC8 File Offset: 0x00689CC8
			public float method_3(SkillManager.GStruct279 movement)
			{
				if (movement.Overweight <= 0f)
				{
					return 0f;
				}
				return Mathf.Lerp(this.skillManager_0.Settings.Strength.MovementActionMin, this.skillManager_0.Settings.Strength.MovementActionMax, movement.Overweight);
			}

			// Token: 0x060129E1 RID: 76257 RVA: 0x0068BB20 File Offset: 0x00689D20
			public float method_4(SkillManager.GStruct279 movement)
			{
				if (movement.Overweight <= 0f)
				{
					return 0f;
				}
				return Mathf.Lerp(this.skillManager_0.Settings.Strength.PushUpMin, this.skillManager_0.Settings.Strength.PushUpMax, movement.Overweight);
			}

			// Token: 0x060129E2 RID: 76258 RVA: 0x002429DE File Offset: 0x00240BDE
			public bool method_5(SkillClass skill)
			{
				return Array.IndexOf<ESkillId>(this.skillsRelatedToHealth, skill.Id) >= 0;
			}

			// Token: 0x0400F0BD RID: 61629
			public SkillManager skillManager_0;

			// Token: 0x0400F0BE RID: 61630
			public ESkillId[] skillsRelatedToHealth;
		}

		// Token: 0x02002A60 RID: 10848
		[CompilerGenerated]
		public class Class1442
		{
			// Token: 0x060129E4 RID: 76260 RVA: 0x0068BB78 File Offset: 0x00689D78
			public float method_0(ValueTuple<float, bool> tuple)
			{
				if (!tuple.Item2)
				{
					return this.pointsRate.PointsPerResource;
				}
				return this.pointsRate.PointsPerResource + this.skillManager_0.Settings.HideoutManagement.SkillPointsRate[EAreaType.SolarPower].PointsPerResource;
			}

			// Token: 0x0400F0BF RID: 61631
			public BackendConfigSettingsClass.GClass1754.GClass1755 pointsRate;

			// Token: 0x0400F0C0 RID: 61632
			public SkillManager skillManager_0;
		}
	}
}
