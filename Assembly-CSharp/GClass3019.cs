using System;
using System.Collections.Generic;
using System.Text;
using EFT;
using EFT.HealthSystem;
using UnityEngine;

// Token: 0x0200182B RID: 6187
public class GClass3019
{
	// Token: 0x04009A5D RID: 39517
	public GClass3019.GClass3020 Existence;

	// Token: 0x04009A5E RID: 39518
	public GClass3019.GClass3021 Dehydration;

	// Token: 0x04009A5F RID: 39519
	public GClass3019.GClass3022 LightBleeding;

	// Token: 0x04009A60 RID: 39520
	public GClass3019.GClass3022 HeavyBleeding;

	// Token: 0x04009A61 RID: 39521
	public GClass3019.GClass3023 Fracture;

	// Token: 0x04009A62 RID: 39522
	public GClass3019.GClass3024 Contusion;

	// Token: 0x04009A63 RID: 39523
	public GClass3019.GClass3025 Disorientation;

	// Token: 0x04009A64 RID: 39524
	public GClass3019.GClass3026 Exhaustion;

	// Token: 0x04009A65 RID: 39525
	public GClass3019.GClass3027 LowEdgeHealth;

	// Token: 0x04009A66 RID: 39526
	public GClass3019.GClass3028 RadExposure;

	// Token: 0x04009A67 RID: 39527
	public GClass3019.GClass3029 Stun;

	// Token: 0x04009A68 RID: 39528
	public GClass3019.GClass3030 Intoxication;

	// Token: 0x04009A69 RID: 39529
	public GClass3019.GClass3031 LethalIntoxication;

	// Token: 0x04009A6A RID: 39530
	public GClass3019.GClass3033 Regeneration;

	// Token: 0x04009A6B RID: 39531
	public GClass3019.GClass3036 Wound;

	// Token: 0x04009A6C RID: 39532
	public GClass3019.GClass3038 Berserk;

	// Token: 0x04009A6D RID: 39533
	public GClass3019.GClass3040 MedEffect;

	// Token: 0x04009A6E RID: 39534
	public GClass3019.GClass3039 Flash;

	// Token: 0x04009A6F RID: 39535
	public GClass3019.GClass3041 Pain;

	// Token: 0x04009A70 RID: 39536
	public GClass3019.GClass3042 PainKiller;

	// Token: 0x04009A71 RID: 39537
	public GClass3019.GClass3043 SandingScreen;

	// Token: 0x04009A72 RID: 39538
	public GClass3019.GClass3044 Stimulator;

	// Token: 0x04009A73 RID: 39539
	public GClass3019.GClass3046 Tremor;

	// Token: 0x04009A74 RID: 39540
	public GClass3019.GClass3037 ChronicStaminaFatigue;

	// Token: 0x04009A75 RID: 39541
	public GClass3019.GClass3047 BodyTemperature;

	// Token: 0x04009A76 RID: 39542
	public GClass3019.GClass3048 HealthBoost = new GClass3019.GClass3048();

	// Token: 0x04009A77 RID: 39543
	public GClass3019.GClass3050 MildMusclePain;

	// Token: 0x04009A78 RID: 39544
	public GClass3019.GClass3050 SevereMusclePain;

	// Token: 0x04009A79 RID: 39545
	public GClass3019.ZombieInfectionSettings ZombieInfection;

	// Token: 0x02003084 RID: 12420
	public class GClass3020
	{
		// Token: 0x04010812 RID: 67602
		public float EnergyLoopTime;

		// Token: 0x04010813 RID: 67603
		public float HydrationLoopTime;

		// Token: 0x04010814 RID: 67604
		public float EnergyDamage;

		// Token: 0x04010815 RID: 67605
		public float HydrationDamage;

		// Token: 0x04010816 RID: 67606
		public float DestroyedStomachEnergyTimeFactor;

		// Token: 0x04010817 RID: 67607
		public float DestroyedStomachHydrationTimeFactor;
	}

	// Token: 0x02003085 RID: 12421
	public class GClass3021
	{
		// Token: 0x04010818 RID: 67608
		public float DefaultDelay;

		// Token: 0x04010819 RID: 67609
		public float DefaultResidueTime;

		// Token: 0x0401081A RID: 67610
		public float DamageOnStrongDehydration;

		// Token: 0x0401081B RID: 67611
		public float StrongDehydrationLoopTime;
	}

	// Token: 0x02003086 RID: 12422
	public class GClass3022
	{
		// Token: 0x0401081C RID: 67612
		public float DefaultDelay;

		// Token: 0x0401081D RID: 67613
		public float DefaultResidueTime;

		// Token: 0x0401081E RID: 67614
		public float DamageEnergy;

		// Token: 0x0401081F RID: 67615
		public float DamageHealth;

		// Token: 0x04010820 RID: 67616
		public float EnergyLoopTime;

		// Token: 0x04010821 RID: 67617
		public float HealthLoopTime;

		// Token: 0x04010822 RID: 67618
		public float DamageHealthDehydrated;

		// Token: 0x04010823 RID: 67619
		public float HealthLoopTimeDehydrated;

		// Token: 0x04010824 RID: 67620
		public float LifeTimeDehydrated;

		// Token: 0x04010825 RID: 67621
		public int HealExperience;

		// Token: 0x04010826 RID: 67622
		public float RemovePrice;

		// Token: 0x04010827 RID: 67623
		public float EliteVitalityDuration;

		// Token: 0x04010828 RID: 67624
		public GClass3019.GClass3049 Probability = new GClass3019.GClass3049();
	}

	// Token: 0x02003087 RID: 12423
	public class GClass3023
	{
		// Token: 0x04010829 RID: 67625
		public float DefaultDelay;

		// Token: 0x0401082A RID: 67626
		public float DefaultResidueTime;

		// Token: 0x0401082B RID: 67627
		public int HealExperience;

		// Token: 0x0401082C RID: 67628
		public float RemovePrice;

		// Token: 0x0401082D RID: 67629
		public GClass3019.GClass3049 FallingProbability = new GClass3019.GClass3049();

		// Token: 0x0401082E RID: 67630
		public GClass3019.GClass3049 BulletHitProbability = new GClass3019.GClass3049();
	}

	// Token: 0x02003088 RID: 12424
	public class GClass3024
	{
	}

	// Token: 0x02003089 RID: 12425
	public class GClass3025
	{
	}

	// Token: 0x0200308A RID: 12426
	public class GClass3026
	{
		// Token: 0x0401082F RID: 67631
		public float DefaultDelay;

		// Token: 0x04010830 RID: 67632
		public float DefaultResidueTime;

		// Token: 0x04010831 RID: 67633
		public float Damage;

		// Token: 0x04010832 RID: 67634
		public float DamageLoopTime;
	}

	// Token: 0x0200308B RID: 12427
	public class GClass3027
	{
		// Token: 0x04010833 RID: 67635
		public float DefaultDelay;

		// Token: 0x04010834 RID: 67636
		public float DefaultResidueTime;

		// Token: 0x04010835 RID: 67637
		public float StartCommonHealth;
	}

	// Token: 0x0200308C RID: 12428
	public class GClass3028
	{
		// Token: 0x04010836 RID: 67638
		public float Damage;

		// Token: 0x04010837 RID: 67639
		public float DamageLoopTime;
	}

	// Token: 0x0200308D RID: 12429
	public class GClass3029
	{
	}

	// Token: 0x0200308E RID: 12430
	public class GClass3030
	{
		// Token: 0x04010838 RID: 67640
		public float DefaultDelay;

		// Token: 0x04010839 RID: 67641
		public float DefaultResidueTime;

		// Token: 0x0401083A RID: 67642
		public float DamageHealth;

		// Token: 0x0401083B RID: 67643
		public float HealthLoopTime;

		// Token: 0x0401083C RID: 67644
		public int HealExperience;

		// Token: 0x0401083D RID: 67645
		public float RemovePrice;
	}

	// Token: 0x0200308F RID: 12431
	public class GClass3031
	{
		// Token: 0x0401083E RID: 67646
		public float DefaultDelay;

		// Token: 0x0401083F RID: 67647
		public float DefaultResidueTime;

		// Token: 0x04010840 RID: 67648
		public int HealExperience;

		// Token: 0x04010841 RID: 67649
		public float RemovePrice;
	}

	// Token: 0x02003090 RID: 12432
	public class GClass3032
	{
	}

	// Token: 0x02003091 RID: 12433
	public class GClass3033
	{
		// Token: 0x04010842 RID: 67650
		public float LoopTime;

		// Token: 0x04010843 RID: 67651
		public float MinimumHealthPercentage;

		// Token: 0x04010844 RID: 67652
		public float Energy;

		// Token: 0x04010845 RID: 67653
		public float Hydration;

		// Token: 0x04010846 RID: 67654
		public Dictionary<EBodyPart, GClass3019.GClass3033.GClass3034> BodyHealth;

		// Token: 0x04010847 RID: 67655
		public Dictionary<string, GClass3019.GClass3033.GClass3035> Influences;

		// Token: 0x02003A9E RID: 15006
		public class GClass3034
		{
			// Token: 0x04012BA7 RID: 76711
			public float Value;
		}

		// Token: 0x02003A9F RID: 15007
		public class GClass3035
		{
			// Token: 0x04012BA8 RID: 76712
			public float HealthSlowDownPercentage;

			// Token: 0x04012BA9 RID: 76713
			public float HydrationSlowDownPercentage;

			// Token: 0x04012BAA RID: 76714
			public float EnergySlowDownPercentage;
		}
	}

	// Token: 0x02003092 RID: 12434
	public class GClass3036
	{
		// Token: 0x04010848 RID: 67656
		public float WorkingTime;

		// Token: 0x04010849 RID: 67657
		public float ThresholdMin;

		// Token: 0x0401084A RID: 67658
		public float ThresholdMax;
	}

	// Token: 0x02003093 RID: 12435
	public class GClass3037
	{
		// Token: 0x0401084B RID: 67659
		public float EnergyRate;

		// Token: 0x0401084C RID: 67660
		public float TicksEvery;

		// Token: 0x0401084D RID: 67661
		public float WorkingTime;

		// Token: 0x0401084E RID: 67662
		public float EnergyRatePerStack;
	}

	// Token: 0x02003094 RID: 12436
	public class GClass3038
	{
		// Token: 0x0401084F RID: 67663
		public float DefaultDelay;

		// Token: 0x04010850 RID: 67664
		public float WorkingTime;

		// Token: 0x04010851 RID: 67665
		public float DefaultResidueTime;
	}

	// Token: 0x02003095 RID: 12437
	public class GClass3039
	{
	}

	// Token: 0x02003096 RID: 12438
	public class GClass3040
	{
		// Token: 0x04010852 RID: 67666
		public float LoopTime;

		// Token: 0x04010853 RID: 67667
		public float StartDelay;

		// Token: 0x04010854 RID: 67668
		public float DrinkStartDelay;

		// Token: 0x04010855 RID: 67669
		public float FoodStartDelay;

		// Token: 0x04010856 RID: 67670
		public float DrugsStartDelay;

		// Token: 0x04010857 RID: 67671
		public float MedKitStartDelay;

		// Token: 0x04010858 RID: 67672
		public float MedicalStartDelay;

		// Token: 0x04010859 RID: 67673
		public float StimulatorStartDelay;
	}

	// Token: 0x02003097 RID: 12439
	public class GClass3041
	{
		// Token: 0x0401085A RID: 67674
		public float TremorDelay;

		// Token: 0x0401085B RID: 67675
		public int HealExperience;
	}

	// Token: 0x02003098 RID: 12440
	public class GClass3042
	{
	}

	// Token: 0x02003099 RID: 12441
	public class GClass3043
	{
	}

	// Token: 0x0200309A RID: 12442
	public class GClass3044
	{
		// Token: 0x06013D45 RID: 81221 RVA: 0x006DC934 File Offset: 0x006DAB34
		public GClass3019.GClass3044.GClass3045 GetPersonalBuffSettings(string buffName, int index, SkillManager skills, float strength = 1f)
		{
			GClass3019.GClass3044.GClass3045 gclass = (GClass3019.GClass3044.GClass3045)this.Buffs[buffName][index].Clone();
			if (!gclass.IsBuff)
			{
				skills.MetabolismMiscDebuffTime.Apply(ref gclass.Duration);
				skills.ImmunityMiscEffects.Apply(ref gclass.Value);
			}
			gclass.Duration *= strength;
			return gclass;
		}

		// Token: 0x0401085C RID: 67676
		public float BuffLoopTime;

		// Token: 0x0401085D RID: 67677
		public Dictionary<string, GClass3019.GClass3044.GClass3045[]> Buffs;

		// Token: 0x02003AA0 RID: 15008
		public class GClass3045 : ICloneable
		{
			// Token: 0x1700358B RID: 13707
			// (get) Token: 0x06016152 RID: 90450 RVA: 0x002696ED File Offset: 0x002678ED
			public string BuffName
			{
				get
				{
					if (this.BuffType != EStimulatorBuffType.SkillRate)
					{
						return this.BuffType.ToString();
					}
					return this.SkillName;
				}
			}

			// Token: 0x06016153 RID: 90451 RVA: 0x00738370 File Offset: 0x00736570
			public object Clone()
			{
				return new GClass3019.GClass3044.GClass3045
				{
					BuffType = this.BuffType,
					Chance = this.Chance,
					Delay = this.Delay,
					Duration = this.Duration,
					Value = this.Value,
					AbsoluteValue = this.AbsoluteValue,
					SkillName = this.SkillName,
					AppliesTo = (this.AppliesTo.IsNullOrEmpty<EBodyPart>() ? null : ((EBodyPart[])this.AppliesTo.Clone()))
				};
			}

			// Token: 0x1700358C RID: 13708
			// (get) Token: 0x06016154 RID: 90452 RVA: 0x00269710 File Offset: 0x00267910
			public bool IsBuff
			{
				get
				{
					return this.BuffType.IsBuff(this.Value);
				}
			}

			// Token: 0x06016155 RID: 90453 RVA: 0x007383FC File Offset: 0x007365FC
			public string GetFullStringValue(string displayName)
			{
				bool flag = this.Value.IsZero();
				if (this.Delay.IsZero() && (this.Duration.IsZero() || this.Duration >= 7200f) && this.Value.IsZero())
				{
					return null;
				}
				StringBuilder stringBuilder = new StringBuilder();
				string text = this.BuffName.Localized(null);
				if (flag && !GClass3019.GClass3044.GClass3045.HashSet_0.Contains(this.BuffName))
				{
					stringBuilder.Append("Applies".Localized(null) + " ");
					text = text.ToLower();
				}
				stringBuilder.Append(text);
				if (!flag)
				{
					stringBuilder.Append("\n");
					stringBuilder.Append((this.Value.Positive() ? "Increase".Localized(null) : "Decrease".Localized(null)) + " ");
					stringBuilder.Append(this.BuffAbsoluteStringValue());
				}
				if (this.Chance < 1f)
				{
					stringBuilder.Append(string.Format("\n{0} {1}%", "UI/ItemAttribute/Chance".Localized(null), Math.Round((double)(this.Chance * 100f))));
				}
				if (this.Delay > 1f)
				{
					stringBuilder.Append(string.Format("\n{0} {1}{2}", "Delay".Localized(null), this.Delay, "sec".Localized(null)));
				}
				if (this.Duration > 0f && this.Duration < 7200f)
				{
					stringBuilder.AppendFormat("\n{0} {1}{2}", "Duration".Localized(null), this.Duration, "sec".Localized(null));
				}
				return stringBuilder.ToString();
			}

			// Token: 0x06016156 RID: 90454 RVA: 0x007385C0 File Offset: 0x007367C0
			public string GetStringValue()
			{
				string str = this.BuffColoredStringValue();
				bool flag = this.Value.IsZero();
				StringBuilder stringBuilder = new StringBuilder();
				if (this.Chance < 1f)
				{
					stringBuilder.Append(string.Format("{0} {1}%", "UI/ItemAttribute/Chance".Localized(null), Math.Round((double)(this.Chance * 100f))));
				}
				if (this.Delay > 1f)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" / ");
					}
					stringBuilder.Append(string.Format("{0} {1}{2}", "Del.".Localized(null), this.Delay, "sec".Localized(null)));
				}
				if (this.Duration > 0f && this.Duration < 7200f)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" / ");
					}
					stringBuilder.Append(string.Format("{0} {1}{2}", "Dur.".Localized(null), this.Duration, "sec".Localized(null)));
					if (!flag)
					{
						stringBuilder.Append(" (" + str + ")");
					}
				}
				else if (!flag)
				{
					if (stringBuilder.Length > 0)
					{
						stringBuilder.Append(" / ");
					}
					stringBuilder.Append(" " + str);
				}
				return stringBuilder.ToString();
			}

			// Token: 0x04012BAB RID: 76715
			public EStimulatorBuffType BuffType;

			// Token: 0x04012BAC RID: 76716
			public float Chance;

			// Token: 0x04012BAD RID: 76717
			public float Delay;

			// Token: 0x04012BAE RID: 76718
			public float Duration;

			// Token: 0x04012BAF RID: 76719
			public float Value;

			// Token: 0x04012BB0 RID: 76720
			public bool AbsoluteValue;

			// Token: 0x04012BB1 RID: 76721
			public string SkillName;

			// Token: 0x04012BB2 RID: 76722
			public GClass3019.GClass3049 Probability;

			// Token: 0x04012BB3 RID: 76723
			public EBodyPart[] AppliesTo;

			// Token: 0x04012BB4 RID: 76724
			[NonSerialized]
			public static HashSet<string> HashSet_0 = new HashSet<string>
			{
				EStimulatorBuffType.RemoveAllBloodLosses.ToString(),
				EStimulatorBuffType.RemoveAllBuffs.ToString(),
				EStimulatorBuffType.RemoveNegativeEffects.ToString(),
				EStimulatorBuffType.Antidote.ToString()
			};
		}
	}

	// Token: 0x0200309B RID: 12443
	public class GClass3046
	{
		// Token: 0x0401085E RID: 67678
		public float DefaultDelay;

		// Token: 0x0401085F RID: 67679
		public float DefaultResidueTime;
	}

	// Token: 0x0200309C RID: 12444
	public class GClass3047
	{
		// Token: 0x04010860 RID: 67680
		public float DefaultBuildUpTime = 15f;

		// Token: 0x04010861 RID: 67681
		public float DefaultResidueTime = 15f;

		// Token: 0x04010862 RID: 67682
		public float LoopTime = 1f;
	}

	// Token: 0x0200309D RID: 12445
	public class GClass3048
	{
		// Token: 0x04010863 RID: 67683
		public float LoopTime = 3f;
	}

	// Token: 0x0200309E RID: 12446
	public class GClass3049
	{
		// Token: 0x06013D4A RID: 81226 RVA: 0x0024F41F File Offset: 0x0024D61F
		public bool Try(float x, float cap, float bias = 0f)
		{
			return x >= this.Threshold && UnityEngine.Random.Range(0f, cap) < this.K * this.GetX(x) + this.B + bias;
		}

		// Token: 0x06013D4B RID: 81227 RVA: 0x006DC994 File Offset: 0x006DAB94
		public float GetX(float x)
		{
			switch (this.FunctionType)
			{
			case EProbabilityFunctionType.Linear:
				return x;
			case EProbabilityFunctionType.Quadratic:
				return x * x;
			case EProbabilityFunctionType.SquareRoot:
				return Mathf.Sqrt(x);
			default:
				return x;
			}
		}

		// Token: 0x04010864 RID: 67684
		public EProbabilityFunctionType FunctionType;

		// Token: 0x04010865 RID: 67685
		public float K;

		// Token: 0x04010866 RID: 67686
		public float B;

		// Token: 0x04010867 RID: 67687
		public float Threshold;
	}

	// Token: 0x0200309F RID: 12447
	public class GClass3050
	{
		// Token: 0x04010868 RID: 67688
		public float GymEffectivity;

		// Token: 0x04010869 RID: 67689
		public float TraumaChance;
	}

	// Token: 0x020030A0 RID: 12448
	[Serializable]
	public class ZombieInfectionSettings
	{
		// Token: 0x0401086A RID: 67690
		public float Dehydration = 10f;

		// Token: 0x0401086B RID: 67691
		public float HearingDebuffPercentage = 0.33f;

		// Token: 0x0401086C RID: 67692
		public float float_0 = 1f;
	}
}
