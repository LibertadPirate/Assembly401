using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;

// Token: 0x0200182A RID: 6186
public abstract class GClass3018
{
	// Token: 0x0600C361 RID: 50017 RVA: 0x00547418 File Offset: 0x00545618
	public static GClass3056[] GetDisplayableVariations(GInterface377 stimulator)
	{
		IPlayerBuff[] activeBuffs = stimulator.ActiveBuffs;
		List<GClass3054> buffs = GClass3018.ActiveBuffs(activeBuffs).Where(new Func<IPlayerBuff, bool>(GClass3018.Class2254.class2254_0.method_0)).Select(new Func<IPlayerBuff, GClass3055>(GClass3018.Class2254.class2254_0.method_1)).ToList<GClass3054>();
		List<GClass3054> buffs2 = GClass3018.ActiveDebuffs(activeBuffs).Where(new Func<IPlayerBuff, bool>(GClass3018.Class2254.class2254_0.method_2)).Select(new Func<IPlayerBuff, GClass3055>(GClass3018.Class2254.class2254_0.method_3)).ToList<GClass3054>();
		return new GClass3056[]
		{
			new GClass3056(stimulator, typeof(IPlayerBuff), buffs),
			new GClass3056(stimulator, typeof(GInterface324), buffs2)
		};
	}

	// Token: 0x0600C362 RID: 50018 RVA: 0x001F921D File Offset: 0x001F741D
	public static Type BuffType(this GClass3019.GClass3044.GClass3045 buffSettings)
	{
		if (!buffSettings.BuffType.IsBuff(buffSettings.Value))
		{
			return typeof(GInterface324);
		}
		return typeof(IPlayerBuff);
	}

	// Token: 0x0600C363 RID: 50019 RVA: 0x00547500 File Offset: 0x00545700
	public static string BuffName(this GClass3019.GClass3044.GClass3045 buffSettings)
	{
		string text = buffSettings.BuffName.Localized(null);
		if (!buffSettings.Value.IsZero())
		{
			text = text + " (" + buffSettings.BuffColoredStringValue() + ")";
		}
		return text;
	}

	// Token: 0x0600C364 RID: 50020 RVA: 0x00547540 File Offset: 0x00545740
	public static string BuffAbsoluteStringValue(this GClass3019.GClass3044.GClass3045 buffSettings)
	{
		return Math.Abs(GClass3018.smethod_0(buffSettings)).ToString(CultureInfo.InvariantCulture) + buffSettings.UnitsName();
	}

	// Token: 0x0600C365 RID: 50021 RVA: 0x001F9247 File Offset: 0x001F7447
	public static string BuffColoredStringValue(this GClass3019.GClass3044.GClass3045 buffSettings)
	{
		return GClass3018.smethod_0(buffSettings).ColoredWithPrefix(buffSettings.IsBuff, buffSettings.UnitsName());
	}

	// Token: 0x0600C366 RID: 50022 RVA: 0x00547570 File Offset: 0x00545770
	public static float smethod_0(GClass3019.GClass3044.GClass3045 buffSettings)
	{
		bool absoluteValue = buffSettings.AbsoluteValue;
		float value = buffSettings.Value;
		return (float)Math.Round((double)(absoluteValue ? value : (value * 100f)), absoluteValue ? 1 : 0);
	}

	// Token: 0x0600C367 RID: 50023 RVA: 0x005475A8 File Offset: 0x005457A8
	public static string UnitsName(this GClass3019.GClass3044.GClass3045 buffSettings)
	{
		if (!buffSettings.AbsoluteValue)
		{
			return "%";
		}
		EStimulatorBuffType buffType = buffSettings.BuffType;
		if (buffType == EStimulatorBuffType.WeightLimit)
		{
			return " " + " kg".Localized(null);
		}
		if (buffType != EStimulatorBuffType.BodyTemperature)
		{
			return string.Empty;
		}
		return " C°";
	}

	// Token: 0x0600C368 RID: 50024 RVA: 0x005475F8 File Offset: 0x005457F8
	public static bool IsBuff(this EStimulatorBuffType type, float value)
	{
		switch (type)
		{
		case EStimulatorBuffType.HealthRate:
		case EStimulatorBuffType.EnergyRate:
		case EStimulatorBuffType.HydrationRate:
		case EStimulatorBuffType.SkillRate:
		case EStimulatorBuffType.MaxStamina:
		case EStimulatorBuffType.StaminaRate:
		case EStimulatorBuffType.WeightLimit:
			return !value.Negative();
		case EStimulatorBuffType.StomachBloodloss:
		case EStimulatorBuffType.ContusionBlur:
		case EStimulatorBuffType.ContusionWiggle:
		case EStimulatorBuffType.Pain:
		case EStimulatorBuffType.HandsTremor:
		case EStimulatorBuffType.QuantumTunnelling:
		case EStimulatorBuffType.RemoveAllBuffs:
		case EStimulatorBuffType.UnknownToxin:
		case EStimulatorBuffType.LethalToxin:
		case EStimulatorBuffType.LightBleeding:
		case EStimulatorBuffType.HeavyBleeding:
		case EStimulatorBuffType.Fracture:
		case EStimulatorBuffType.Contusion:
		case EStimulatorBuffType.HalloweenBuff:
		case EStimulatorBuffType.MisfireEffect:
		case EStimulatorBuffType.ZombieInfection:
			return false;
		case EStimulatorBuffType.RemoveNegativeEffects:
		case EStimulatorBuffType.RemoveAllBloodLosses:
		case EStimulatorBuffType.Antidote:
		case EStimulatorBuffType.FrostbiteBuff:
			return true;
		case EStimulatorBuffType.DamageModifier:
		case EStimulatorBuffType.BodyTemperature:
			return !value.Positive();
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
	}

	// Token: 0x0600C369 RID: 50025 RVA: 0x001F9260 File Offset: 0x001F7460
	public static IPlayerBuff[] ActiveBuffs(IPlayerBuff[] effects)
	{
		return effects.Where(new Func<IPlayerBuff, bool>(GClass3018.Class2254.class2254_0.method_4)).ToArray<IPlayerBuff>();
	}

	// Token: 0x0600C36A RID: 50026 RVA: 0x001F928C File Offset: 0x001F748C
	public static IPlayerBuff[] ActiveDebuffs(IPlayerBuff[] effects)
	{
		return effects.Where(new Func<IPlayerBuff, bool>(GClass3018.Class2254.class2254_0.method_5)).ToArray<IPlayerBuff>();
	}

	// Token: 0x02003083 RID: 12419
	[CompilerGenerated]
	[Serializable]
	public class Class2254
	{
		// Token: 0x06013D29 RID: 81193 RVA: 0x0024F2A5 File Offset: 0x0024D4A5
		public bool method_0(IPlayerBuff x)
		{
			return x.Active;
		}

		// Token: 0x06013D2A RID: 81194 RVA: 0x0024F2AD File Offset: 0x0024D4AD
		public GClass3055 method_1(IPlayerBuff x)
		{
			return new GClass3055(x);
		}

		// Token: 0x06013D2B RID: 81195 RVA: 0x0024F2B5 File Offset: 0x0024D4B5
		public bool method_2(IPlayerBuff x)
		{
			return x.Active;
		}

		// Token: 0x06013D2C RID: 81196 RVA: 0x0024F2BD File Offset: 0x0024D4BD
		public GClass3055 method_3(IPlayerBuff x)
		{
			return new GClass3055(x);
		}

		// Token: 0x06013D2D RID: 81197 RVA: 0x0024F2C5 File Offset: 0x0024D4C5
		public bool method_4(IPlayerBuff b)
		{
			return b.Settings.BuffType.IsBuff(b.Settings.Value);
		}

		// Token: 0x06013D2E RID: 81198 RVA: 0x0024F2E2 File Offset: 0x0024D4E2
		public bool method_5(IPlayerBuff b)
		{
			return !b.Settings.BuffType.IsBuff(b.Settings.Value);
		}

		// Token: 0x0401080B RID: 67595
		public static readonly GClass3018.Class2254 class2254_0 = new GClass3018.Class2254();

		// Token: 0x0401080C RID: 67596
		public static Func<IPlayerBuff, bool> func_0;

		// Token: 0x0401080D RID: 67597
		public static Func<IPlayerBuff, GClass3055> func_1;

		// Token: 0x0401080E RID: 67598
		public static Func<IPlayerBuff, bool> func_2;

		// Token: 0x0401080F RID: 67599
		public static Func<IPlayerBuff, GClass3055> func_3;

		// Token: 0x04010810 RID: 67600
		public static Func<IPlayerBuff, bool> func_4;

		// Token: 0x04010811 RID: 67601
		public static Func<IPlayerBuff, bool> func_5;
	}
}
