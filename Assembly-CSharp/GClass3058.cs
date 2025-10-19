using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using EFT.HealthSystem;
using EFT.InventoryLogic;

// Token: 0x02001870 RID: 6256
public abstract class GClass3058
{
	// Token: 0x0600C3F7 RID: 50167 RVA: 0x00547D74 File Offset: 0x00545F74
	public static Type ExtractEffectInterface(IEffect effect)
	{
		GClass3058.Class2265 @class = new GClass3058.Class2265();
		@class.effect = effect;
		return @class.effect.GetType().GetInterfaces().Where(new Func<Type, bool>(GClass3058.Class2263.class2263_0.method_0)).First(new Func<Type, bool>(@class.method_0));
	}

	// Token: 0x0600C3F8 RID: 50168 RVA: 0x00547DD4 File Offset: 0x00545FD4
	public static string EffectName(IEffect effect)
	{
		string result;
		if (!GClass3058.Dictionary_1.TryGetValue(effect.Type, out result))
		{
			return string.Empty;
		}
		return result;
	}

	// Token: 0x0600C3F9 RID: 50169 RVA: 0x00547DFC File Offset: 0x00545FFC
	public static GClass3056[] GetDisplayVariation(IEffect effect, bool exactTime)
	{
		GClass3058.Class2264 @class = new GClass3058.Class2264();
		@class.effect = effect;
		return new GClass3056[]
		{
			new GClass3056(@class.effect, exactTime, new List<GClass3054>
			{
				new GClass3055(GClass3058.EffectName(@class.effect), new Func<float>(@class.method_0), @class.effect.OverallDuration)
			})
		};
	}

	// Token: 0x0600C3FA RID: 50170 RVA: 0x001F9415 File Offset: 0x001F7615
	public static bool FromBodyPart(this IEffect effect, EBodyPart bodyPart)
	{
		return bodyPart == EBodyPart.Common || bodyPart == effect.BodyPart;
	}

	// Token: 0x0600C3FB RID: 50171 RVA: 0x001F9426 File Offset: 0x001F7626
	public static bool IsVital(this EBodyPart bodyPart)
	{
		return GClass3058.VitalBodyParts.Contains(bodyPart);
	}

	// Token: 0x0600C3FC RID: 50172 RVA: 0x001F9433 File Offset: 0x001F7633
	public static bool TryGetDamageEffectType(Type type, out EDamageEffectType effectType)
	{
		return GClass3058.Dictionary_0.TryGetValue(type, out effectType);
	}

	// Token: 0x04009AC1 RID: 39617
	public static readonly IReadOnlyList<EBodyPart> AllBodyParts = GClass866<EBodyPart>.Values;

	// Token: 0x04009AC2 RID: 39618
	public static readonly IReadOnlyList<EBodyPart> RealBodyParts = GClass3058.AllBodyParts.Where(new Func<EBodyPart, bool>(GClass3058.Class2263.class2263_0.method_2)).ToArray<EBodyPart>();

	// Token: 0x04009AC3 RID: 39619
	public static readonly IReadOnlyList<EBodyPart> VitalBodyParts = new EBodyPart[]
	{
		EBodyPart.Head,
		EBodyPart.Chest,
		EBodyPart.Stomach
	};

	// Token: 0x04009AC4 RID: 39620
	public static readonly IReadOnlyList<EDamageEffectType> DamageEffectTypes = GClass866<EDamageEffectType>.Values;

	// Token: 0x04009AC5 RID: 39621
	[NonSerialized]
	public static Dictionary<Type, EDamageEffectType> Dictionary_0 = new Dictionary<Type, EDamageEffectType>
	{
		{
			typeof(GInterface340),
			EDamageEffectType.HeavyBleeding
		},
		{
			typeof(GInterface342),
			EDamageEffectType.Fracture
		},
		{
			typeof(GInterface339),
			EDamageEffectType.LightBleeding
		},
		{
			typeof(GInterface352),
			EDamageEffectType.Contusion
		},
		{
			typeof(GInterface346),
			EDamageEffectType.Intoxication
		},
		{
			typeof(GInterface347),
			EDamageEffectType.LethalIntoxication
		},
		{
			typeof(GInterface345),
			EDamageEffectType.RadExposure
		},
		{
			typeof(GInterface357),
			EDamageEffectType.Pain
		}
	};

	// Token: 0x04009AC6 RID: 39622
	[NonSerialized]
	public static Dictionary<Type, string> Dictionary_1 = new Dictionary<Type, string>
	{
		{
			typeof(GInterface355),
			"ZombieInfection"
		},
		{
			typeof(GInterface358),
			"Painkiller"
		},
		{
			typeof(GInterface361),
			"Tremor"
		},
		{
			typeof(GInterface342),
			"BrokenBone"
		},
		{
			typeof(GInterface344),
			"Exhaustion"
		},
		{
			typeof(GInterface363),
			"TunnelVision"
		},
		{
			typeof(GInterface343),
			"Dehydration"
		},
		{
			typeof(GInterface352),
			"Contusion"
		},
		{
			typeof(GInterface362),
			"Wound"
		},
		{
			typeof(GInterface340),
			"HeavyBleeding"
		},
		{
			typeof(GInterface339),
			"LightBleeding"
		},
		{
			typeof(GInterface346),
			"Intoxication"
		},
		{
			typeof(GInterface347),
			"LethalToxin"
		},
		{
			typeof(GInterface357),
			"Pain"
		},
		{
			typeof(GInterface350),
			"Berserk"
		},
		{
			typeof(GInterface360),
			"Stun"
		},
		{
			typeof(GInterface366),
			"ChronicStaminaFatigue"
		},
		{
			typeof(GInterface364),
			"Encumbered"
		},
		{
			typeof(GInterface365),
			"OverEncumbered"
		},
		{
			typeof(GInterface367),
			"IImmunityPreventedNegativeEffect"
		},
		{
			typeof(GInterface368),
			"HalloweenBuff"
		},
		{
			typeof(GInterface369),
			"MisfireEffect"
		},
		{
			typeof(GInterface370),
			"StaminaZeroEffect"
		},
		{
			typeof(GInterface371),
			"PanicEffect"
		},
		{
			typeof(GInterface379),
			"MildMusclePain"
		},
		{
			typeof(GInterface380),
			"SevereMusclePain"
		},
		{
			typeof(GInterface372),
			"FrostbiteBuff"
		}
	};

	// Token: 0x020030A7 RID: 12455
	public abstract class GClass3059
	{
		// Token: 0x06013D5B RID: 81243 RVA: 0x0024F51D File Offset: 0x0024D71D
		public static byte Make(IEffect effect)
		{
			return GClass3058.GClass3059.Dictionary_0[effect.GetType().Name];
		}

		// Token: 0x06013D5C RID: 81244 RVA: 0x0024F534 File Offset: 0x0024D734
		public static string Resolve(byte effectType)
		{
			return GClass3058.GClass3059.Dictionary_1[effectType];
		}

		// Token: 0x04010876 RID: 67702
		[NonSerialized]
		public static Type[] Type_0 = typeof(ActiveHealthController).GetNestedTypes(BindingFlags.NonPublic).Where(new Func<Type, bool>(GClass3058.GClass3059.Class2260.class2260_0.method_0)).OrderBy(new Func<Type, string>(GClass3058.GClass3059.Class2260.class2260_0.method_1)).ToArray<Type>();

		// Token: 0x04010877 RID: 67703
		[NonSerialized]
		public static Dictionary<string, byte> Dictionary_0 = GClass3058.GClass3059.Type_0.ToDictionary(new Func<Type, string>(GClass3058.GClass3059.Class2260.class2260_0.method_2), new Func<Type, byte>(GClass3058.GClass3059.Class2260.class2260_0.method_3));

		// Token: 0x04010878 RID: 67704
		[NonSerialized]
		public static Dictionary<byte, string> Dictionary_1 = GClass3058.GClass3059.Dictionary_0.ToDictionary(new Func<KeyValuePair<string, byte>, byte>(GClass3058.GClass3059.Class2260.class2260_0.method_4), new Func<KeyValuePair<string, byte>, string>(GClass3058.GClass3059.Class2260.class2260_0.method_5));

		// Token: 0x02003AA1 RID: 15009
		[CompilerGenerated]
		[Serializable]
		public class Class2260
		{
			// Token: 0x0601615B RID: 90459 RVA: 0x0026973F File Offset: 0x0026793F
			public bool method_0(Type t)
			{
				return !t.IsAbstract && typeof(IEffect).IsAssignableFrom(t);
			}

			// Token: 0x0601615C RID: 90460 RVA: 0x0026975B File Offset: 0x0026795B
			public string method_1(Type t)
			{
				return t.Name;
			}

			// Token: 0x0601615D RID: 90461 RVA: 0x00269763 File Offset: 0x00267963
			public string method_2(Type t)
			{
				return t.Name;
			}

			// Token: 0x0601615E RID: 90462 RVA: 0x0026976B File Offset: 0x0026796B
			public byte method_3(Type t)
			{
				return (byte)Array.IndexOf<Type>(GClass3058.GClass3059.Type_0, t);
			}

			// Token: 0x0601615F RID: 90463 RVA: 0x00269779 File Offset: 0x00267979
			public byte method_4(KeyValuePair<string, byte> kv)
			{
				return kv.Value;
			}

			// Token: 0x06016160 RID: 90464 RVA: 0x00269782 File Offset: 0x00267982
			public string method_5(KeyValuePair<string, byte> kv)
			{
				return kv.Key;
			}

			// Token: 0x04012BB5 RID: 76725
			public static readonly GClass3058.GClass3059.Class2260 class2260_0 = new GClass3058.GClass3059.Class2260();
		}
	}

	// Token: 0x020030A8 RID: 12456
	public abstract class GClass3060<T> where T : IHealthController
	{
		// Token: 0x06013D5E RID: 81246 RVA: 0x0024F541 File Offset: 0x0024D741
		public static object Create(string effectType)
		{
			if (!GClass3058.GClass3060<T>.Dictionary_0.ContainsKey(effectType))
			{
				GClass3058.GClass3060<T>.Dictionary_0[effectType] = GClass3058.GClass3060<T>.smethod_0(effectType);
			}
			return GClass3058.GClass3060<T>.Dictionary_0[effectType]();
		}

		// Token: 0x06013D5F RID: 81247 RVA: 0x006DCA78 File Offset: 0x006DAC78
		public static Func<object> smethod_0(string effectType)
		{
			GClass3058.GClass3060<T>.Class2262 @class = new GClass3058.GClass3060<T>.Class2262();
			@class.effectType = effectType;
			Type type = GClass3058.GClass3060<T>.Type_0.FirstOrDefault(new Func<Type, bool>(@class.method_0));
			@class.constructor = type.GetConstructor(Type.EmptyTypes);
			return new Func<object>(@class.method_1);
		}

		// Token: 0x04010879 RID: 67705
		[NonSerialized]
		public static Dictionary<string, Func<object>> Dictionary_0 = new Dictionary<string, Func<object>>();

		// Token: 0x0401087A RID: 67706
		[NonSerialized]
		public static Type[] Type_0 = typeof(T).GetNestedTypes(BindingFlags.NonPublic).Where(new Func<Type, bool>(GClass3058.GClass3060<T>.Class2261.class2261_0.method_0)).ToArray<Type>();

		// Token: 0x02003AA2 RID: 15010
		[CompilerGenerated]
		[Serializable]
		public class Class2261
		{
			// Token: 0x06016163 RID: 90467 RVA: 0x0026979F File Offset: 0x0026799F
			public bool method_0(Type t)
			{
				return !t.IsAbstract && typeof(IEffect).IsAssignableFrom(t);
			}

			// Token: 0x04012BB6 RID: 76726
			public static readonly GClass3058.GClass3060<THealthController>.Class2261 class2261_0 = new GClass3058.GClass3060<THealthController>.Class2261();
		}

		// Token: 0x02003AA3 RID: 15011
		[CompilerGenerated]
		public class Class2262
		{
			// Token: 0x06016165 RID: 90469 RVA: 0x002697C3 File Offset: 0x002679C3
			public bool method_0(Type t)
			{
				return t.Name == this.effectType;
			}

			// Token: 0x06016166 RID: 90470 RVA: 0x002697D6 File Offset: 0x002679D6
			public object method_1()
			{
				return this.constructor.Invoke(null);
			}

			// Token: 0x04012BB7 RID: 76727
			public string effectType;

			// Token: 0x04012BB8 RID: 76728
			public ConstructorInfo constructor;
		}
	}

	// Token: 0x020030A9 RID: 12457
	[CompilerGenerated]
	[Serializable]
	public class Class2263
	{
		// Token: 0x06013D63 RID: 81251 RVA: 0x0024F5C1 File Offset: 0x0024D7C1
		public bool method_0(Type type)
		{
			return typeof(IEffect).IsAssignableFrom(type);
		}

		// Token: 0x06013D64 RID: 81252 RVA: 0x0024F5D3 File Offset: 0x0024D7D3
		public bool method_1(Type type1)
		{
			return typeof(IEffect).IsAssignableFrom(type1);
		}

		// Token: 0x06013D65 RID: 81253 RVA: 0x0024F5E5 File Offset: 0x0024D7E5
		public bool method_2(EBodyPart bp)
		{
			return bp != EBodyPart.Common;
		}

		// Token: 0x0401087B RID: 67707
		public static readonly GClass3058.Class2263 class2263_0 = new GClass3058.Class2263();

		// Token: 0x0401087C RID: 67708
		public static Func<Type, bool> func_0;

		// Token: 0x0401087D RID: 67709
		public static Func<Type, bool> func_1;
	}

	// Token: 0x020030AA RID: 12458
	[CompilerGenerated]
	public class Class2264
	{
		// Token: 0x06013D67 RID: 81255 RVA: 0x0024F5F6 File Offset: 0x0024D7F6
		public float method_0()
		{
			return this.effect.WholeTime;
		}

		// Token: 0x0401087E RID: 67710
		public IEffect effect;
	}

	// Token: 0x020030AB RID: 12459
	[CompilerGenerated]
	public class Class2265
	{
		// Token: 0x06013D69 RID: 81257 RVA: 0x006DCAC8 File Offset: 0x006DACC8
		public bool method_0(Type type)
		{
			GClass3058.Class2266 @class = new GClass3058.Class2266();
			@class.type = type;
			return this.effect.GetType().GetInterfaces().Where(new Func<Type, bool>(GClass3058.Class2263.class2263_0.method_1)).All(new Func<Type, bool>(@class.method_0));
		}

		// Token: 0x0401087F RID: 67711
		public IEffect effect;
	}

	// Token: 0x020030AC RID: 12460
	[CompilerGenerated]
	public class Class2266
	{
		// Token: 0x06013D6B RID: 81259 RVA: 0x0024F613 File Offset: 0x0024D813
		public bool method_0(Type type2)
		{
			return !this.type.IsAssignableFrom(type2) || this.type == type2;
		}

		// Token: 0x04010880 RID: 67712
		public Type type;
	}
}
