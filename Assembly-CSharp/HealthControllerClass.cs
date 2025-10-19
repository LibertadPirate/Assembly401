using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine;

// Token: 0x02001822 RID: 6178
public class HealthControllerClass : GClass3009<HealthControllerClass.GClass3015>
{
	// Token: 0x0600C315 RID: 49941 RVA: 0x00546418 File Offset: 0x00544618
	public static void CalculateRegenBaseRatesPerSecond(out float health, out float energy, out float hydration)
	{
		float num = GClass3058.RealBodyParts.Sum(new Func<EBodyPart, float>(HealthControllerClass.Class2253.class2253_0.method_0));
		health = num / 60f;
		energy = HealthControllerClass.GClass3019_0.Regeneration.Energy / 60f;
		hydration = HealthControllerClass.GClass3019_0.Regeneration.Hydration / 60f;
	}

	// Token: 0x0600C316 RID: 49942 RVA: 0x00546488 File Offset: 0x00544688
	public static void CalculateRegenRatesPerSecond(out float health, out float energy, out float hydration)
	{
		float num;
		float num2;
		float num3;
		HealthControllerClass.CalculateRegenBaseRatesPerSecond(out num, out num2, out num3);
		health = HealthControllerClass.smethod_1(EBonusType.HealthRegeneration, (double)num);
		energy = HealthControllerClass.smethod_1(EBonusType.EnergyRegeneration, (double)num2);
		hydration = HealthControllerClass.smethod_1(EBonusType.HydrationRegeneration, (double)num3);
	}

	// Token: 0x0600C317 RID: 49943 RVA: 0x001F90F0 File Offset: 0x001F72F0
	public static float smethod_1(EBonusType bonusType, double value)
	{
		return (float)Singleton<BonusController>.Instance.Calculate(bonusType, value);
	}

	// Token: 0x17001F01 RID: 7937
	// (get) Token: 0x0600C318 RID: 49944 RVA: 0x001F90FF File Offset: 0x001F72FF
	public static GClass3019 GClass3019_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Health.Effects;
		}
	}

	// Token: 0x14000335 RID: 821
	// (add) Token: 0x0600C319 RID: 49945 RVA: 0x005464C0 File Offset: 0x005446C0
	// (remove) Token: 0x0600C31A RID: 49946 RVA: 0x005464F8 File Offset: 0x005446F8
	public sealed override event Action<IEffect> EffectStartedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_3;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_3;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_3, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000336 RID: 822
	// (add) Token: 0x0600C31B RID: 49947 RVA: 0x00546530 File Offset: 0x00544730
	// (remove) Token: 0x0600C31C RID: 49948 RVA: 0x00546568 File Offset: 0x00544768
	public sealed override event Action<IEffect> EffectUpdatedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_4;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_4;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_4, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000337 RID: 823
	// (add) Token: 0x0600C31D RID: 49949 RVA: 0x005465A0 File Offset: 0x005447A0
	// (remove) Token: 0x0600C31E RID: 49950 RVA: 0x005465D8 File Offset: 0x005447D8
	public sealed override event Action<IEffect> EffectResidualEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_5;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_5;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_5, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000338 RID: 824
	// (add) Token: 0x0600C31F RID: 49951 RVA: 0x00546610 File Offset: 0x00544810
	// (remove) Token: 0x0600C320 RID: 49952 RVA: 0x00546648 File Offset: 0x00544848
	public sealed override event Action<IEffect> EffectRemovedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_6;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_6;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_6, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000339 RID: 825
	// (add) Token: 0x0600C321 RID: 49953 RVA: 0x00546680 File Offset: 0x00544880
	// (remove) Token: 0x0600C322 RID: 49954 RVA: 0x005466B8 File Offset: 0x005448B8
	public sealed override event Action<IEffect> EffectAddedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_7;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_7;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_7, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400033A RID: 826
	// (add) Token: 0x0600C323 RID: 49955 RVA: 0x005466F0 File Offset: 0x005448F0
	// (remove) Token: 0x0600C324 RID: 49956 RVA: 0x00546728 File Offset: 0x00544928
	public sealed override event Action<IEffect> EffectStatusUpdateEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_8;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_8;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_8, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400033B RID: 827
	// (add) Token: 0x0600C325 RID: 49957 RVA: 0x00546760 File Offset: 0x00544960
	// (remove) Token: 0x0600C326 RID: 49958 RVA: 0x00546798 File Offset: 0x00544998
	public sealed override event Action<EBodyPart, float, DamageInfoStruct> HealthChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_9;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_9;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_9, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400033C RID: 828
	// (add) Token: 0x0600C327 RID: 49959 RVA: 0x005467D0 File Offset: 0x005449D0
	// (remove) Token: 0x0600C328 RID: 49960 RVA: 0x00546808 File Offset: 0x00544A08
	public sealed override event Action<float> EnergyChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_10;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_10;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400033D RID: 829
	// (add) Token: 0x0600C329 RID: 49961 RVA: 0x00546840 File Offset: 0x00544A40
	// (remove) Token: 0x0600C32A RID: 49962 RVA: 0x00546878 File Offset: 0x00544A78
	public sealed override event Action<float> HydrationChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_11;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_11;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_11, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400033E RID: 830
	// (add) Token: 0x0600C32B RID: 49963 RVA: 0x005468B0 File Offset: 0x00544AB0
	// (remove) Token: 0x0600C32C RID: 49964 RVA: 0x005468E8 File Offset: 0x00544AE8
	public sealed override event Action<float> TemperatureChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_12;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_12, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_12;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_12, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400033F RID: 831
	// (add) Token: 0x0600C32D RID: 49965 RVA: 0x00546920 File Offset: 0x00544B20
	// (remove) Token: 0x0600C32E RID: 49966 RVA: 0x00546958 File Offset: 0x00544B58
	public sealed override event Action<float> PoisonChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_13;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_13, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_13;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_13, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000340 RID: 832
	// (add) Token: 0x0600C32F RID: 49967 RVA: 0x00546990 File Offset: 0x00544B90
	// (remove) Token: 0x0600C330 RID: 49968 RVA: 0x005469C8 File Offset: 0x00544BC8
	public sealed override event Action<IEffect> HealerDoneEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_14;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_14, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_14;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_14, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000341 RID: 833
	// (add) Token: 0x0600C331 RID: 49969 RVA: 0x00546A00 File Offset: 0x00544C00
	// (remove) Token: 0x0600C332 RID: 49970 RVA: 0x00546A38 File Offset: 0x00544C38
	public sealed override event Action<EBodyPart, float, DamageInfoStruct> ApplyDamageEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_15;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_15, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_15;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_15, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000342 RID: 834
	// (add) Token: 0x0600C333 RID: 49971 RVA: 0x00546A70 File Offset: 0x00544C70
	// (remove) Token: 0x0600C334 RID: 49972 RVA: 0x00546AA8 File Offset: 0x00544CA8
	public sealed override event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, EDamageType> action = this.action_16;
			Action<EBodyPart, EDamageType> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, EDamageType> value2 = (Action<EBodyPart, EDamageType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, EDamageType>>(ref this.action_16, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, EDamageType> action = this.action_16;
			Action<EBodyPart, EDamageType> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, EDamageType> value2 = (Action<EBodyPart, EDamageType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, EDamageType>>(ref this.action_16, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000343 RID: 835
	// (add) Token: 0x0600C335 RID: 49973 RVA: 0x00546AE0 File Offset: 0x00544CE0
	// (remove) Token: 0x0600C336 RID: 49974 RVA: 0x00546B18 File Offset: 0x00544D18
	public sealed override event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, ValueStruct> action = this.action_17;
			Action<EBodyPart, ValueStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, ValueStruct> value2 = (Action<EBodyPart, ValueStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, ValueStruct>>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, ValueStruct> action = this.action_17;
			Action<EBodyPart, ValueStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, ValueStruct> value2 = (Action<EBodyPart, ValueStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, ValueStruct>>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000344 RID: 836
	// (add) Token: 0x0600C337 RID: 49975 RVA: 0x00546B50 File Offset: 0x00544D50
	// (remove) Token: 0x0600C338 RID: 49976 RVA: 0x00546B88 File Offset: 0x00544D88
	public sealed override event Action<EDamageType> DiedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EDamageType> action = this.action_18;
			Action<EDamageType> action2;
			do
			{
				action2 = action;
				Action<EDamageType> value2 = (Action<EDamageType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EDamageType>>(ref this.action_18, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EDamageType> action = this.action_18;
			Action<EDamageType> action2;
			do
			{
				action2 = action;
				Action<EDamageType> value2 = (Action<EDamageType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EDamageType>>(ref this.action_18, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000345 RID: 837
	// (add) Token: 0x0600C339 RID: 49977 RVA: 0x00546BC0 File Offset: 0x00544DC0
	// (remove) Token: 0x0600C33A RID: 49978 RVA: 0x00546BF8 File Offset: 0x00544DF8
	public sealed override event Action<Vector3, float, float> BurnEyesEvent
	{
		[CompilerGenerated]
		add
		{
			Action<Vector3, float, float> action = this.action_19;
			Action<Vector3, float, float> action2;
			do
			{
				action2 = action;
				Action<Vector3, float, float> value2 = (Action<Vector3, float, float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3, float, float>>(ref this.action_19, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<Vector3, float, float> action = this.action_19;
			Action<Vector3, float, float> action2;
			do
			{
				action2 = action;
				Action<Vector3, float, float> value2 = (Action<Vector3, float, float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<Vector3, float, float>>(ref this.action_19, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600C33B RID: 49979 RVA: 0x00546C30 File Offset: 0x00544E30
	public HealthControllerClass(Profile.ProfileHealthClass profileHealth, InventoryController inventory, SkillManager skills, bool regeneration = true)
	{
		base.IsAlive = true;
		this.InventoryController_0 = inventory;
		this.SkillManager_0 = skills;
		this.HealthValue_0 = new HealthValue(profileHealth.Energy);
		this.HealthValue_1 = new HealthValue(profileHealth.Hydration);
		this.HealthValue_2 = new GClass3062(profileHealth.Temperature);
		this.HealthValue_3 = new GClass3062(profileHealth.Poison);
		base.UpdateTime = (profileHealth.UpdateTime ?? EFTDateTimeClass.UtcNowUnixInt);
		foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair in profileHealth.BodyParts)
		{
			EBodyPart ebodyPart;
			Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass;
			keyValuePair.Deconstruct(out ebodyPart, out profileBodyPartHealthClass);
			EBodyPart bodyPart = ebodyPart;
			Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass2 = profileBodyPartHealthClass;
			base.method_2(bodyPart, new GClass3009<HealthControllerClass.GClass3015>.BodyPartState
			{
				Health = new HealthValue(profileBodyPartHealthClass2.Health)
			});
		}
		foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair2 in profileHealth.BodyParts)
		{
			if (keyValuePair2.Value.Effects != null)
			{
				foreach (KeyValuePair<string, Profile.ProfileHealthClass.GClass2206> keyValuePair3 in keyValuePair2.Value.Effects)
				{
					HealthControllerClass.GClass3015.Create(this, keyValuePair3.Key, keyValuePair2.Key, keyValuePair3.Value, new int?(base.UpdateTime));
				}
			}
		}
		if (regeneration)
		{
			this.Regeneration_0 = HealthControllerClass.GClass3015.Create<HealthControllerClass.Regeneration>(this, EBodyPart.Head, new Profile.ProfileHealthClass.GClass2206(), new int?(base.UpdateTime));
		}
	}

	// Token: 0x0600C33C RID: 49980 RVA: 0x001F9110 File Offset: 0x001F7310
	public void RecalculateRegeneration()
	{
		this.Regeneration_0.RecalculateRates();
	}

	// Token: 0x0600C33D RID: 49981 RVA: 0x001F911D File Offset: 0x001F731D
	public void ApplyRegenerationImmediately()
	{
		this.Regeneration_0.ForceUpdate();
	}

	// Token: 0x0600C33E RID: 49982 RVA: 0x001F912A File Offset: 0x001F732A
	public float GetOverallHealthRegenTime()
	{
		return this.Regeneration_0.GetOverallHealthRegenTime();
	}

	// Token: 0x0600C33F RID: 49983 RVA: 0x00546E08 File Offset: 0x00545008
	public void ChangeHealth(EBodyPart bodyPart, float value, DamageInfoStruct damageInfo)
	{
		HealthValue health = base.Dictionary_0[bodyPart].Health;
		health.Current += value;
		float lastDiff = health.LastDiff;
		if (!lastDiff.IsZero())
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_9;
			if (action == null)
			{
				return;
			}
			action(bodyPart, lastDiff, damageInfo);
		}
	}

	// Token: 0x0600C340 RID: 49984 RVA: 0x00546E58 File Offset: 0x00545058
	public void ChangeEnergy(float value)
	{
		this.HealthValue_0.Current += value;
		float lastDiff = this.HealthValue_0.LastDiff;
		if (!lastDiff.IsZero())
		{
			Action<float> action = this.action_10;
			if (action == null)
			{
				return;
			}
			action(lastDiff);
		}
	}

	// Token: 0x0600C341 RID: 49985 RVA: 0x00546EA0 File Offset: 0x005450A0
	public void ChangeHydration(float value)
	{
		this.HealthValue_1.Current += value;
		float lastDiff = this.HealthValue_1.LastDiff;
		if (!lastDiff.IsZero())
		{
			Action<float> action = this.action_11;
			if (action == null)
			{
				return;
			}
			action(lastDiff);
		}
	}

	// Token: 0x0600C342 RID: 49986 RVA: 0x00546EE8 File Offset: 0x005450E8
	public void DoFracture(EBodyPart bodyPart, float duration = -1f)
	{
		if (bodyPart != EBodyPart.LeftArm && bodyPart != EBodyPart.RightArm && bodyPart != EBodyPart.LeftLeg && bodyPart != EBodyPart.RightLeg)
		{
			return;
		}
		Profile.ProfileHealthClass.GClass2206 restoreInfo = new Profile.ProfileHealthClass.GClass2206
		{
			Time = duration
		};
		HealthControllerClass.GClass3015.Create(this, "Fracture", bodyPart, restoreInfo, new int?(base.UpdateTime));
	}

	// Token: 0x0600C343 RID: 49987 RVA: 0x00546F2C File Offset: 0x0054512C
	public void method_14(float value)
	{
		this.HealthValue_2.Current += value;
		if (!this.HealthValue_2.LastDiff.IsZero())
		{
			Action<float> action = this.action_12;
			if (action == null)
			{
				return;
			}
			action(this.HealthValue_2.Current);
		}
	}

	// Token: 0x0600C344 RID: 49988 RVA: 0x00546F7C File Offset: 0x0054517C
	public void method_15(float value)
	{
		this.HealthValue_3.Current += value;
		if (!this.HealthValue_3.LastDiff.IsZero())
		{
			Action<float> action = this.action_13;
			if (action == null)
			{
				return;
			}
			action(this.HealthValue_3.Current);
		}
	}

	// Token: 0x0600C345 RID: 49989 RVA: 0x001F9137 File Offset: 0x001F7337
	public override bool CanApplyItem(Item item, EBodyPart bodyPart)
	{
		return !(item is DrugsItemClass) && !(item is StimulatorItemClass) && base.CanApplyItem(item, bodyPart);
	}

	// Token: 0x0600C346 RID: 49990 RVA: 0x001F9153 File Offset: 0x001F7353
	public override bool TryGetBodyPartToApply(Item item, EBodyPart bodyPart, out EBodyPart? damagedBodyPart)
	{
		if (!(item is DrugsItemClass) && !(item is StimulatorItemClass))
		{
			return base.TryGetBodyPartToApply(item, bodyPart, out damagedBodyPart);
		}
		damagedBodyPart = null;
		return false;
	}

	// Token: 0x0600C347 RID: 49991 RVA: 0x00546FCC File Offset: 0x005451CC
	public override bool ApplyItem(Item item, GStruct382<EBodyPart> bodyParts, float? amount = null)
	{
		if (bodyParts.Length == 0)
		{
			return false;
		}
		EBodyPart? ebodyPart;
		if (!this.TryGetBodyPartToApply(item, bodyParts[0], out ebodyPart))
		{
			return false;
		}
		FoodDrinkItemClass foodDrinkItemClass = item as FoodDrinkItemClass;
		float amount2 = 1f;
		if (foodDrinkItemClass != null)
		{
			amount2 = (amount ?? (foodDrinkItemClass.FoodDrinkComponent.HpPercent / foodDrinkItemClass.FoodDrinkComponent.MaxResource));
		}
		HealthControllerClass.GClass3016<GStruct393>.Create<HealthControllerClass.MedEffect>(this, ebodyPart.Value, new Profile.ProfileHealthClass.GClass2206(), new int?(base.UpdateTime), new GStruct393
		{
			ItemId = item.Id,
			Amount = amount2
		});
		Profile profile = this.InventoryController_0.Profile as Profile;
		if (profile != null)
		{
			profile.Health = this.Store(null);
		}
		if (!GClass2340.InRaid)
		{
			Singleton<GUISounds>.Instance.PlayItemSound(item.ItemSound, EInventorySoundType.offline_use, true);
		}
		return true;
	}

	// Token: 0x0600C348 RID: 49992 RVA: 0x001F9177 File Offset: 0x001F7377
	public override bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null)
	{
		return this.ApplyItem(item, new GStruct382<EBodyPart>(bodyPart), amount);
	}

	// Token: 0x0600C349 RID: 49993 RVA: 0x005470B0 File Offset: 0x005452B0
	public void ApplyTreatment(GInterface492 healthObserver)
	{
		GClass3847 gclass = healthObserver as GClass3847;
		if (gclass == null)
		{
			GClass3846 gclass2 = healthObserver as GClass3846;
			if (gclass2 == null)
			{
				GClass3850 gclass3 = healthObserver as GClass3850;
				if (gclass3 == null)
				{
					throw new ArgumentOutOfRangeException();
				}
				using (List<GInterface327>.Enumerator enumerator = gclass3.Effects.ToList<GInterface327>().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GInterface327 ginterface = enumerator.Current;
						((HealthControllerClass.GClass3015)ginterface).Remove();
					}
					return;
				}
			}
			EHealthFactorType factorType = healthObserver.FactorType;
			if (factorType == EHealthFactorType.Hydration)
			{
				this.ChangeHydration(gclass2.ValueToHeal);
				return;
			}
			if (factorType == EHealthFactorType.Energy)
			{
				this.ChangeEnergy(gclass2.ValueToHeal);
				return;
			}
			throw new ArgumentOutOfRangeException();
		}
		else
		{
			foreach (KeyValuePair<EBodyPart, float> keyValuePair in gclass.ValuesToHeal.ToDictionary(new Func<KeyValuePair<EBodyPart, float>, EBodyPart>(HealthControllerClass.Class2253.class2253_0.method_1), new Func<KeyValuePair<EBodyPart, float>, float>(HealthControllerClass.Class2253.class2253_0.method_2)))
			{
				EBodyPart ebodyPart;
				float num;
				keyValuePair.Deconstruct(out ebodyPart, out num);
				EBodyPart bodyPart = ebodyPart;
				float value = num;
				this.ChangeHealth(bodyPart, value, GClass3051.Existence);
			}
		}
	}

	// Token: 0x0600C34A RID: 49994 RVA: 0x001F9187 File Offset: 0x001F7387
	public override void CancelApplyingItem()
	{
		throw new InvalidOperationException();
	}

	// Token: 0x0600C34B RID: 49995 RVA: 0x001F918E File Offset: 0x001F738E
	public override void ManualEffectUpdate(HealthControllerClass.GClass3015 effect, float deltaTime)
	{
		effect.ManualUpdate(deltaTime);
	}

	// Token: 0x0600C34C RID: 49996 RVA: 0x0054720C File Offset: 0x0054540C
	public override Profile.ProfileHealthClass Store(Profile.ProfileHealthClass health = null)
	{
		health = base.Store(health);
		foreach (HealthControllerClass.GClass3015 gclass in base.IReadOnlyList_0)
		{
			if (gclass is GInterface333 && gclass.State != EEffectState.Residued)
			{
				Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass = health.BodyParts[gclass.BodyPart];
				if (profileBodyPartHealthClass.Effects == null)
				{
					profileBodyPartHealthClass.Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>();
				}
				profileBodyPartHealthClass.Effects.Add(gclass.GetType().Name, gclass.Store());
			}
		}
		return health;
	}

	// Token: 0x0600C34D RID: 49997 RVA: 0x005472B4 File Offset: 0x005454B4
	public void CreateMusclePainEffect(float duration)
	{
		HealthControllerClass.MusclePain musclePain = base.FindActiveEffect<HealthControllerClass.MusclePain>(EBodyPart.Common);
		if (!(musclePain is HealthControllerClass.MildMusclePain) && !(musclePain is HealthControllerClass.SevereMusclePain))
		{
			this.method_16<HealthControllerClass.MildMusclePain>(duration);
			return;
		}
		this.method_16<HealthControllerClass.SevereMusclePain>(duration);
	}

	// Token: 0x0600C34E RID: 49998 RVA: 0x005472E8 File Offset: 0x005454E8
	public void method_16<T>(float duration) where T : HealthControllerClass.MusclePain, new()
	{
		HealthControllerClass.MildMusclePain mildMusclePain = base.FindActiveEffect<HealthControllerClass.MildMusclePain>(EBodyPart.Common);
		if (mildMusclePain != null)
		{
			mildMusclePain.Remove();
		}
		HealthControllerClass.SevereMusclePain severeMusclePain = base.FindActiveEffect<HealthControllerClass.SevereMusclePain>(EBodyPart.Common);
		if (severeMusclePain != null)
		{
			severeMusclePain.Remove();
		}
		Profile.ProfileHealthClass.GClass2206 restoreInfo = new Profile.ProfileHealthClass.GClass2206
		{
			Time = duration
		};
		HealthControllerClass.GClass3015.Create<T>(this, EBodyPart.Chest, restoreInfo, new int?(base.UpdateTime));
	}

	// Token: 0x0600C34F RID: 49999 RVA: 0x001F9197 File Offset: 0x001F7397
	public bool HasMildMusclePainEffect()
	{
		return base.FindActiveEffect<HealthControllerClass.MildMusclePain>(EBodyPart.Common) != null;
	}

	// Token: 0x0600C350 RID: 50000 RVA: 0x001F91A3 File Offset: 0x001F73A3
	public bool HasSevereMusclePainEffect()
	{
		return base.FindActiveEffect<HealthControllerClass.SevereMusclePain>(EBodyPart.Common) != null;
	}

	// Token: 0x0600C351 RID: 50001 RVA: 0x001F91AF File Offset: 0x001F73AF
	public GClass3019.GClass3050 GetMildMusclePainSettings()
	{
		return GClass3009<HealthControllerClass.GClass3015>.GClass1728_0.Effects.MildMusclePain;
	}

	// Token: 0x0600C352 RID: 50002 RVA: 0x001F91C0 File Offset: 0x001F73C0
	public GClass3019.GClass3050 GetSevereMusclePainSettings()
	{
		return GClass3009<HealthControllerClass.GClass3015>.GClass1728_0.Effects.SevereMusclePain;
	}

	// Token: 0x04009A26 RID: 39462
	[CompilerGenerated]
	private Action<IEffect> action_3;

	// Token: 0x04009A27 RID: 39463
	[CompilerGenerated]
	private Action<IEffect> action_4;

	// Token: 0x04009A28 RID: 39464
	[CompilerGenerated]
	private Action<IEffect> action_5;

	// Token: 0x04009A29 RID: 39465
	[CompilerGenerated]
	private Action<IEffect> action_6;

	// Token: 0x04009A2A RID: 39466
	[CompilerGenerated]
	private Action<IEffect> action_7;

	// Token: 0x04009A2B RID: 39467
	[CompilerGenerated]
	private Action<IEffect> action_8;

	// Token: 0x04009A2C RID: 39468
	[CompilerGenerated]
	private Action<EBodyPart, float, DamageInfoStruct> action_9;

	// Token: 0x04009A2D RID: 39469
	[CompilerGenerated]
	private Action<float> action_10;

	// Token: 0x04009A2E RID: 39470
	[CompilerGenerated]
	private Action<float> action_11;

	// Token: 0x04009A2F RID: 39471
	[CompilerGenerated]
	private Action<float> action_12;

	// Token: 0x04009A30 RID: 39472
	[CompilerGenerated]
	private Action<float> action_13;

	// Token: 0x04009A31 RID: 39473
	[CompilerGenerated]
	private Action<IEffect> action_14;

	// Token: 0x04009A32 RID: 39474
	[CompilerGenerated]
	private Action<EBodyPart, float, DamageInfoStruct> action_15;

	// Token: 0x04009A33 RID: 39475
	[CompilerGenerated]
	private Action<EBodyPart, EDamageType> action_16;

	// Token: 0x04009A34 RID: 39476
	[CompilerGenerated]
	private Action<EBodyPart, ValueStruct> action_17;

	// Token: 0x04009A35 RID: 39477
	[CompilerGenerated]
	private Action<EDamageType> action_18;

	// Token: 0x04009A36 RID: 39478
	[CompilerGenerated]
	private Action<Vector3, float, float> action_19;

	// Token: 0x04009A37 RID: 39479
	[NonSerialized]
	public HealthControllerClass.Regeneration Regeneration_0;

	// Token: 0x04009A38 RID: 39480
	public static readonly List<Type> TreatableEffectTypes = new List<Type>
	{
		typeof(HealthControllerClass.Intoxication),
		typeof(HealthControllerClass.LightBleeding),
		typeof(HealthControllerClass.HeavyBleeding),
		typeof(HealthControllerClass.Fracture)
	};

	// Token: 0x02003055 RID: 12373
	protected class Berserk : HealthControllerClass.GClass3015, GInterface350, IEffect, GInterface334
	{
	}

	// Token: 0x02003056 RID: 12374
	protected class HeavyBleeding : HealthControllerClass.Bleeding, GInterface340, GInterface341, GInterface333, GInterface326, IEffect, GInterface327
	{
		// Token: 0x170031E6 RID: 12774
		// (get) Token: 0x06013C9A RID: 81050 RVA: 0x0024ED80 File Offset: 0x0024CF80
		public override GClass3019.GClass3022 BleedingSettings
		{
			get
			{
				return GClass3009<HealthControllerClass.GClass3015>.GClass1728_0.Effects.HeavyBleeding;
			}
		}
	}

	// Token: 0x02003057 RID: 12375
	protected class LightBleeding : HealthControllerClass.Bleeding, GInterface339, GInterface341, GInterface333, GInterface326, IEffect, GInterface327
	{
		// Token: 0x170031E7 RID: 12775
		// (get) Token: 0x06013C9C RID: 81052 RVA: 0x0024ED99 File Offset: 0x0024CF99
		public override GClass3019.GClass3022 BleedingSettings
		{
			get
			{
				return GClass3009<HealthControllerClass.GClass3015>.GClass1728_0.Effects.LightBleeding;
			}
		}
	}

	// Token: 0x02003058 RID: 12376
	public abstract class Bleeding : HealthControllerClass.GClass3015
	{
		// Token: 0x170031E8 RID: 12776
		// (get) Token: 0x06013C9E RID: 81054
		public abstract GClass3019.GClass3022 BleedingSettings { get; }

		// Token: 0x170031E9 RID: 12777
		// (get) Token: 0x06013C9F RID: 81055 RVA: 0x0024EDB2 File Offset: 0x0024CFB2
		public int HealExperience
		{
			get
			{
				return this.BleedingSettings.HealExperience;
			}
		}

		// Token: 0x170031EA RID: 12778
		// (get) Token: 0x06013CA0 RID: 81056 RVA: 0x0024EDBF File Offset: 0x0024CFBF
		public float RemovePrice
		{
			get
			{
				return this.BleedingSettings.RemovePrice;
			}
		}

		// Token: 0x06013CA1 RID: 81057 RVA: 0x0024EDCC File Offset: 0x0024CFCC
		public Bleeding()
		{
		}
	}

	// Token: 0x02003059 RID: 12377
	protected class BodyTemperature : HealthControllerClass.GClass3015, GInterface351, IEffect, GInterface334
	{
	}

	// Token: 0x0200305A RID: 12378
	protected class ChronicStaminaFatigue : HealthControllerClass.GClass3015, GInterface366, IEffect, GInterface329
	{
	}

	// Token: 0x0200305B RID: 12379
	protected class Contusion : HealthControllerClass.GClass3015, GInterface352, IEffect, GInterface331
	{
	}

	// Token: 0x0200305C RID: 12380
	protected class DamageModifier : HealthControllerClass.GClass3015, GInterface373, IEffect
	{
	}

	// Token: 0x0200305D RID: 12381
	protected class Dehydration : HealthControllerClass.GClass3015, GInterface343, IEffect, GInterface333
	{
	}

	// Token: 0x0200305E RID: 12382
	protected class Disorientation : HealthControllerClass.GClass3015, GInterface353, IEffect
	{
	}

	// Token: 0x0200305F RID: 12383
	protected class Encumbered : HealthControllerClass.GClass3015, GInterface364, IEffect, GInterface329
	{
	}

	// Token: 0x02003060 RID: 12384
	protected class Endurance : HealthControllerClass.GClass3016<GStruct392>, GInterface375, IEffect
	{
		// Token: 0x170031EB RID: 12779
		// (get) Token: 0x06013CA9 RID: 81065 RVA: 0x0024EE0C File Offset: 0x0024D00C
		public bool Absolute
		{
			get
			{
				return this.Gparam_0.Absolute;
			}
		}

		// Token: 0x06013CAA RID: 81066 RVA: 0x0024EE19 File Offset: 0x0024D019
		public override void Started()
		{
			base.Started();
			base.HealthControllerClass.method_4();
		}

		// Token: 0x06013CAB RID: 81067 RVA: 0x0024EE2C File Offset: 0x0024D02C
		public override void Removed()
		{
			base.Removed();
			base.HealthControllerClass.method_4();
		}
	}

	// Token: 0x02003061 RID: 12385
	protected class Exhaustion : HealthControllerClass.GClass3015, GInterface344, IEffect, GInterface333
	{
	}

	// Token: 0x02003062 RID: 12386
	protected class Existence : HealthControllerClass.GClass3015, GInterface348, IEffect, GInterface334
	{
	}

	// Token: 0x02003063 RID: 12387
	protected class Flash : HealthControllerClass.GClass3015, GInterface354, IEffect
	{
	}

	// Token: 0x02003064 RID: 12388
	protected class Fracture : HealthControllerClass.GClass3015, GInterface342, GInterface333, GInterface326, IEffect, GInterface327
	{
		// Token: 0x170031EC RID: 12780
		// (get) Token: 0x06013CB0 RID: 81072 RVA: 0x0024EE5F File Offset: 0x0024D05F
		public int HealExperience
		{
			get
			{
				return GClass3009<HealthControllerClass.GClass3015>.GClass1728_0.Effects.Fracture.HealExperience;
			}
		}

		// Token: 0x170031ED RID: 12781
		// (get) Token: 0x06013CB1 RID: 81073 RVA: 0x0024EE75 File Offset: 0x0024D075
		public float RemovePrice
		{
			get
			{
				return GClass3009<HealthControllerClass.GClass3015>.GClass1728_0.Effects.Fracture.RemovePrice;
			}
		}
	}

	// Token: 0x02003065 RID: 12389
	protected class Frostbite : HealthControllerClass.GClass3015, GInterface372, IEffect, GInterface329
	{
	}

	// Token: 0x02003066 RID: 12390
	protected class FullHealthRegenerationEffect : HealthControllerClass.GClass3015, GInterface338, IEffect, GInterface333
	{
	}

	// Token: 0x02003067 RID: 12391
	protected class HalloweenBuff : HealthControllerClass.GClass3015, GInterface368, IEffect
	{
	}

	// Token: 0x02003068 RID: 12392
	protected class HealthBoost : HealthControllerClass.GClass3015, GInterface374, IEffect
	{
		// Token: 0x170031EE RID: 12782
		// (get) Token: 0x06013CB6 RID: 81078 RVA: 0x0024EEAB File Offset: 0x0024D0AB
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}

	// Token: 0x02003069 RID: 12393
	protected class ImmunityPreventedNegativeEffect : HealthControllerClass.GClass3015, GInterface367, IEffect, GInterface329
	{
	}

	// Token: 0x0200306A RID: 12394
	protected class Intoxication : HealthControllerClass.GClass3015, GInterface346, GInterface333, GInterface335, GInterface326, IEffect, GInterface327
	{
		// Token: 0x170031EF RID: 12783
		// (get) Token: 0x06013CB9 RID: 81081 RVA: 0x0024EEC2 File Offset: 0x0024D0C2
		public int HealExperience
		{
			get
			{
				return HealthControllerClass.GClass3019_0.Intoxication.HealExperience;
			}
		}

		// Token: 0x170031F0 RID: 12784
		// (get) Token: 0x06013CBA RID: 81082 RVA: 0x0024EED3 File Offset: 0x0024D0D3
		public float RemovePrice
		{
			get
			{
				return HealthControllerClass.GClass3019_0.Intoxication.RemovePrice;
			}
		}
	}

	// Token: 0x0200306B RID: 12395
	protected class LethalIntoxication : HealthControllerClass.GClass3015, GInterface347, GInterface333, GInterface326, IEffect, GInterface327, GInterface329
	{
		// Token: 0x170031F1 RID: 12785
		// (get) Token: 0x06013CBC RID: 81084 RVA: 0x0024EEEC File Offset: 0x0024D0EC
		public override bool Critical
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170031F2 RID: 12786
		// (get) Token: 0x06013CBD RID: 81085 RVA: 0x0024EEEF File Offset: 0x0024D0EF
		public int HealExperience
		{
			get
			{
				return HealthControllerClass.GClass3019_0.LethalIntoxication.HealExperience;
			}
		}

		// Token: 0x170031F3 RID: 12787
		// (get) Token: 0x06013CBE RID: 81086 RVA: 0x0024EF00 File Offset: 0x0024D100
		public float RemovePrice
		{
			get
			{
				return HealthControllerClass.GClass3019_0.LethalIntoxication.RemovePrice;
			}
		}
	}

	// Token: 0x0200306C RID: 12396
	protected class LowEdgeHealth : HealthControllerClass.GClass3015, GInterface356, IEffect
	{
	}

	// Token: 0x0200306D RID: 12397
	protected class MedEffect : HealthControllerClass.GClass3016<GStruct393>, GInterface376, IEffect, GInterface330, GInterface331, GInterface334
	{
		// Token: 0x170031F4 RID: 12788
		// (get) Token: 0x06013CC1 RID: 81089 RVA: 0x0024EF21 File Offset: 0x0024D121
		// (set) Token: 0x06013CC2 RID: 81090 RVA: 0x0024EF29 File Offset: 0x0024D129
		public Item MedItem { get; set; }

		// Token: 0x170031F5 RID: 12789
		// (get) Token: 0x06013CC3 RID: 81091 RVA: 0x0024EF32 File Offset: 0x0024D132
		public float Amount
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170031F6 RID: 12790
		// (get) Token: 0x06013CC4 RID: 81092 RVA: 0x0024EF39 File Offset: 0x0024D139
		public bool NoMove
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06013CC5 RID: 81093 RVA: 0x006DB8D0 File Offset: 0x006D9AD0
		public override void Added()
		{
			this.MedItem = base.HealthControllerClass.InventoryController_0.Inventory.GetPlayerItems(EPlayerItems.All).FirstOrDefault(new Func<Item, bool>(this.method_1));
			this.Float_7 = this.Gparam_0.Amount;
			this.HealthEffectsComponent_0 = this.MedItem.GetItemComponent<HealthEffectsComponent>();
			this.MedKitComponent_0 = this.MedItem.GetItemComponent<MedKitComponent>();
			this.FoodDrinkComponent_0 = this.MedItem.GetItemComponent<FoodDrinkComponent>();
		}

		// Token: 0x06013CC6 RID: 81094 RVA: 0x006DB950 File Offset: 0x006D9B50
		public override void Started()
		{
			int num = 0;
			foreach (EDamageEffectType key in GClass3058.DamageEffectTypes)
			{
				GClass1443 gclass;
				if (this.HealthEffectsComponent_0.DamageEffects.TryGetValue(key, out gclass) && (this.MedKitComponent_0 == null || this.MedKitComponent_0.HpResource >= (float)gclass.Cost))
				{
					HealthControllerClass.GClass3015 gclass2 = null;
					switch (key)
					{
					case EDamageEffectType.HeavyBleeding:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.HeavyBleeding>(base.BodyPart);
						break;
					case EDamageEffectType.LightBleeding:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.LightBleeding>(base.BodyPart);
						break;
					case EDamageEffectType.Fracture:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.Fracture>(base.BodyPart);
						break;
					case EDamageEffectType.Contusion:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.Contusion>(EBodyPart.Common);
						break;
					case EDamageEffectType.Intoxication:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.Intoxication>(EBodyPart.Common);
						break;
					case EDamageEffectType.LethalIntoxication:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.LethalIntoxication>(EBodyPart.Common);
						break;
					case EDamageEffectType.RadExposure:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.RadExposure>(EBodyPart.Common);
						break;
					case EDamageEffectType.Pain:
						gclass2 = base.HealthControllerClass.FindActiveEffect<HealthControllerClass.Pain>(EBodyPart.Common);
						break;
					}
					if (gclass2 != null)
					{
						gclass2.Remove();
						int num2 = (this.MedItem is MedKitItemClass) ? gclass.Cost : 1;
						num += num2;
						if (this.MedKitComponent_0 != null)
						{
							this.MedKitComponent_0.HpResource -= (float)num2;
						}
						Action<IEffect> action_ = base.HealthControllerClass.action_14;
						if (action_ != null)
						{
							action_(gclass2);
						}
					}
				}
			}
			float num3 = 0f;
			float num4 = 0f;
			float num5 = 0f;
			if (this.MedKitComponent_0 != null)
			{
				num3 = this.MedKitComponent_0.HpResourceRate * this.Float_7;
			}
			GClass1444 gclass3;
			if (this.HealthEffectsComponent_0.HealthEffects.TryGetValue(EHealthFactorType.Energy, out gclass3))
			{
				num4 = gclass3.CutPiece(this.Float_7).Value;
			}
			GClass1444 gclass4;
			if (this.HealthEffectsComponent_0.HealthEffects.TryGetValue(EHealthFactorType.Hydration, out gclass4))
			{
				num5 = gclass4.CutPiece(this.Float_7).Value;
			}
			float num6 = (this.FoodDrinkComponent_0 != null) ? base.HealthControllerClass.SkillManager_0.MetabolismRatioPlus.Apply(1f) : 1f;
			num4 *= num6;
			num5 *= num6;
			HealthValue health = base.HealthControllerClass.Dictionary_0[base.BodyPart].Health;
			num3 = Mathf.Min(num3, health.Maximum - health.Current);
			if (this.MedKitComponent_0 != null)
			{
				num3 = Mathf.Min(num3, this.MedKitComponent_0.HpResource);
			}
			if (num4 > 0f)
			{
				base.HealthControllerClass.SkillManager_0.MetabolismRatioPlus.Apply(ref num4);
			}
			else if (num4 < 0f)
			{
				base.HealthControllerClass.SkillManager_0.ImmunityMiscEffects.Apply(ref num4);
			}
			if (num5 > 0f)
			{
				base.HealthControllerClass.SkillManager_0.MetabolismRatioPlus.Apply(ref num5);
			}
			else if (num5 < 0f)
			{
				base.HealthControllerClass.SkillManager_0.ImmunityMiscEffects.Apply(ref num5);
			}
			num3 = ((num3 > 0f) ? Mathf.Ceil(num3) : Mathf.Floor(num3));
			num4 = ((num4 > 0f) ? Mathf.Ceil(num4) : Mathf.Floor(num4));
			num5 = ((num5 > 0f) ? Mathf.Ceil(num5) : Mathf.Floor(num5));
			if (Math.Abs(num3) > 0f)
			{
				base.HealthControllerClass.ChangeHealth(base.BodyPart, num3, GClass3051.MedKitUse);
			}
			if (Math.Abs(num4) > 0f)
			{
				float current = base.HealthControllerClass.Energy.Current;
				base.HealthControllerClass.ChangeEnergy(num4);
				base.HealthControllerClass.SkillManager_0.EnergyChanged.Complete(base.HealthControllerClass.Energy.Current - current, 1f);
			}
			if (Math.Abs(num5) > 0f)
			{
				float current2 = base.HealthControllerClass.Hydration.Current;
				base.HealthControllerClass.ChangeHydration(num5);
				base.HealthControllerClass.SkillManager_0.HydrationChanged.Complete(base.HealthControllerClass.Hydration.Current - current2, 1f);
			}
			GClass3387 gclass5 = base.HealthControllerClass.InventoryController_0 as GClass3387;
			if (gclass5 != null)
			{
				if (this.MedItem is MedsItemClass)
				{
					gclass5.Heal(this.MedItem, base.BodyPart, Mathf.RoundToInt(num3 + (float)num));
				}
				else
				{
					if (!(this.MedItem is FoodDrinkItemClass))
					{
						throw new InvalidOperationException();
					}
					gclass5.Eat(this.MedItem, Mathf.RoundToInt(this.FoodDrinkComponent_0.MaxResource * this.Float_7));
				}
			}
			if (this.MedKitComponent_0 != null)
			{
				this.MedKitComponent_0.HpResource -= num3;
			}
			if (this.FoodDrinkComponent_0 != null)
			{
				this.FoodDrinkComponent_0.HpPercent = Mathf.Max(0f, this.FoodDrinkComponent_0.HpPercent - Mathf.Round(this.FoodDrinkComponent_0.MaxResource * this.Float_7));
			}
			if ((this.MedKitComponent_0 != null && this.MedKitComponent_0.HpResource <= 0f) || (this.FoodDrinkComponent_0 != null && this.FoodDrinkComponent_0.HpPercent <= 0f) || (this.MedKitComponent_0 == null && this.FoodDrinkComponent_0 == null))
			{
				GClass3017.RemoveItem(this.MedItem);
				return;
			}
			this.MedItem.RaiseRefreshEvent(false, true);
		}

		// Token: 0x06013CC7 RID: 81095 RVA: 0x0024EF3C File Offset: 0x0024D13C
		public override void RegularUpdate(float deltaTime)
		{
			base.Remove();
		}

		// Token: 0x06013CC9 RID: 81097 RVA: 0x0024EF4C File Offset: 0x0024D14C
		[CompilerGenerated]
		public bool method_1(Item i)
		{
			return i.Id == this.Gparam_0.ItemId;
		}

		// Token: 0x040107EE RID: 67566
		[CompilerGenerated]
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040107EF RID: 67567
		[NonSerialized]
		public HealthEffectsComponent HealthEffectsComponent_0;

		// Token: 0x040107F0 RID: 67568
		[NonSerialized]
		public MedKitComponent MedKitComponent_0;

		// Token: 0x040107F1 RID: 67569
		[NonSerialized]
		public FoodDrinkComponent FoodDrinkComponent_0;

		// Token: 0x040107F2 RID: 67570
		[NonSerialized]
		public float Float_7;
	}

	// Token: 0x0200306E RID: 12398
	protected class MisfireEffect : HealthControllerClass.GClass3015, GInterface369, IEffect
	{
	}

	// Token: 0x0200306F RID: 12399
	protected class MildMusclePain : HealthControllerClass.MusclePain, GInterface379, GInterface378, GInterface333, IEffect, GInterface336
	{
		// Token: 0x170031F7 RID: 12791
		// (get) Token: 0x06013CCB RID: 81099 RVA: 0x0024EF6C File Offset: 0x0024D16C
		public override GClass3019.GClass3050 Settings
		{
			get
			{
				return HealthControllerClass.GClass3019_0.MildMusclePain;
			}
		}
	}

	// Token: 0x02003070 RID: 12400
	protected class SevereMusclePain : HealthControllerClass.MusclePain, GInterface380, GInterface378, GInterface333, IEffect, GInterface336
	{
		// Token: 0x170031F8 RID: 12792
		// (get) Token: 0x06013CCD RID: 81101 RVA: 0x0024EF80 File Offset: 0x0024D180
		public override GClass3019.GClass3050 Settings
		{
			get
			{
				return HealthControllerClass.GClass3019_0.SevereMusclePain;
			}
		}
	}

	// Token: 0x02003071 RID: 12401
	public abstract class MusclePain : HealthControllerClass.GClass3015
	{
		// Token: 0x170031F9 RID: 12793
		// (get) Token: 0x06013CCF RID: 81103
		public abstract GClass3019.GClass3050 Settings { get; }

		// Token: 0x170031FA RID: 12794
		// (get) Token: 0x06013CD0 RID: 81104 RVA: 0x0024EF94 File Offset: 0x0024D194
		public float GymEffectivity
		{
			get
			{
				return this.Settings.GymEffectivity;
			}
		}

		// Token: 0x170031FB RID: 12795
		// (get) Token: 0x06013CD1 RID: 81105 RVA: 0x0024EFA1 File Offset: 0x0024D1A1
		public float TraumaChance
		{
			get
			{
				return this.Settings.TraumaChance;
			}
		}

		// Token: 0x06013CD2 RID: 81106 RVA: 0x0024EFAE File Offset: 0x0024D1AE
		public override Profile.ProfileHealthClass.GClass2206 Store()
		{
			Profile.ProfileHealthClass.GClass2206 gclass = base.Store();
			gclass.Time = base.TimeLeft;
			return gclass;
		}

		// Token: 0x06013CD3 RID: 81107 RVA: 0x0024EFC2 File Offset: 0x0024D1C2
		public MusclePain()
		{
		}
	}

	// Token: 0x02003072 RID: 12402
	protected class OverEncumbered : HealthControllerClass.GClass3015, GInterface365, IEffect, GInterface329
	{
	}

	// Token: 0x02003073 RID: 12403
	protected class Pain : HealthControllerClass.GClass3015, GInterface357, GInterface326, IEffect, GInterface337
	{
		// Token: 0x170031FC RID: 12796
		// (get) Token: 0x06013CD5 RID: 81109 RVA: 0x0024EFD2 File Offset: 0x0024D1D2
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170031FD RID: 12797
		// (get) Token: 0x06013CD6 RID: 81110 RVA: 0x0024EFD9 File Offset: 0x0024D1D9
		public Type[] HiddenByTypes
		{
			get
			{
				return ActiveHealthController.PAIN_HIDDEN_BY;
			}
		}
	}

	// Token: 0x02003074 RID: 12404
	protected class PainKiller : HealthControllerClass.GClass3015, GInterface358, IEffect, GInterface332, GInterface334, GInterface330
	{
		// Token: 0x170031FE RID: 12798
		// (get) Token: 0x06013CD8 RID: 81112 RVA: 0x0024EFE8 File Offset: 0x0024D1E8
		// (set) Token: 0x06013CD9 RID: 81113 RVA: 0x0024EFF0 File Offset: 0x0024D1F0
		public string ItemTemplateId { get; set; }

		// Token: 0x06013CDA RID: 81114 RVA: 0x0024EFF9 File Offset: 0x0024D1F9
		public void UpdateWithSameOne(float strength)
		{
		}

		// Token: 0x06013CDB RID: 81115 RVA: 0x0024EFFB File Offset: 0x0024D1FB
		public void StoreValues(string templateId, float duration)
		{
			this.ItemTemplateId = templateId;
		}

		// Token: 0x040107F3 RID: 67571
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;
	}

	// Token: 0x02003075 RID: 12405
	protected class PanicEffect : HealthControllerClass.GClass3015, GInterface371, IEffect
	{
	}

	// Token: 0x02003076 RID: 12406
	protected class RadExposure : HealthControllerClass.GClass3015, GInterface345, IEffect, GInterface333
	{
	}

	// Token: 0x02003077 RID: 12407
	protected class Regeneration : HealthControllerClass.GClass3015, GInterface349, IEffect, GInterface334
	{
		// Token: 0x06013CDF RID: 81119 RVA: 0x006DBED0 File Offset: 0x006DA0D0
		public void RecalculateRates()
		{
			float health;
			float energy;
			float hydration;
			HealthControllerClass.CalculateRegenRatesPerSecond(out health, out energy, out hydration);
			base.method_0(health, energy, hydration, 0f);
		}

		// Token: 0x06013CE0 RID: 81120 RVA: 0x006DBEF8 File Offset: 0x006DA0F8
		public float GetOverallHealthRegenTime()
		{
			float num = 0f;
			foreach (KeyValuePair<EBodyPart, GClass3009<HealthControllerClass.GClass3015>.BodyPartState> keyValuePair in base.HealthControllerClass.Dictionary_0)
			{
				EBodyPart ebodyPart;
				GClass3009<HealthControllerClass.GClass3015>.BodyPartState bodyPartState;
				keyValuePair.Deconstruct(out ebodyPart, out bodyPartState);
				EBodyPart bodyPart = ebodyPart;
				HealthValue health = bodyPartState.Health;
				if (!health.AtMaximum)
				{
					float healthToHeal = health.Maximum - health.Current;
					float num2 = this.method_1(bodyPart, healthToHeal);
					if (float.IsPositiveInfinity(num2))
					{
						return num2;
					}
					num = Math.Max(num, num2);
				}
			}
			return num;
		}

		// Token: 0x06013CE1 RID: 81121 RVA: 0x006DBFA8 File Offset: 0x006DA1A8
		public void ForceUpdate()
		{
			float float_ = this.Float_7;
			this.Float_7 = this.Float_10;
			this.RegularUpdate(0f);
			this.Float_7 = float_;
		}

		// Token: 0x06013CE2 RID: 81122 RVA: 0x006DBFDC File Offset: 0x006DA1DC
		public override void Started()
		{
			float num;
			HealthControllerClass.CalculateRegenBaseRatesPerSecond(out num, out this.Float_9, out this.Float_8);
			this.Float_8 *= this.Float_7;
			this.Float_9 *= this.Float_7;
			this.Float_10 = (float)(EFTDateTimeClass.UtcNowUnixInt - base.Int32_0);
			this.RecalculateRates();
		}

		// Token: 0x06013CE3 RID: 81123 RVA: 0x006DC03C File Offset: 0x006DA23C
		public override void RegularUpdate(float deltaTime)
		{
			this.Float_10 += deltaTime;
			if (this.Float_10 < this.Float_7)
			{
				return;
			}
			this.Float_10 -= this.Float_7;
			if (base.HealthControllerClass.Dictionary_0.Values.All(new Func<GClass3009<HealthControllerClass.GClass3015>.BodyPartState, bool>(HealthControllerClass.Regeneration.Class2248.class2248_0.method_0)) && base.HealthControllerClass.HealthValue_0.AtMaximum && base.HealthControllerClass.HealthValue_1.AtMaximum)
			{
				return;
			}
			float num = this.Float_9;
			float num2 = this.Float_8;
			num = HealthControllerClass.smethod_1(EBonusType.EnergyRegeneration, (double)num);
			num2 = HealthControllerClass.smethod_1(EBonusType.HydrationRegeneration, (double)num2);
			foreach (KeyValuePair<EBodyPart, GClass3009<HealthControllerClass.GClass3015>.BodyPartState> keyValuePair in base.HealthControllerClass.Dictionary_0)
			{
				EBodyPart ebodyPart;
				GClass3009<HealthControllerClass.GClass3015>.BodyPartState bodyPartState;
				keyValuePair.Deconstruct(out ebodyPart, out bodyPartState);
				EBodyPart ebodyPart2 = ebodyPart;
				GClass3009<HealthControllerClass.GClass3015>.BodyPartState bodyPartState2 = bodyPartState;
				float num3;
				float num4;
				float num5;
				this.method_4(ebodyPart2, out num3, out num4, out num5);
				num *= num5;
				num2 *= num4;
				if (!bodyPartState2.Health.AtMaximum)
				{
					float num6 = this.method_3(ebodyPart2);
					if (!num6.IsZero())
					{
						num6 *= num3;
						if (ebodyPart2 != EBodyPart.Head)
						{
							float num7;
							float num8;
							float num9;
							this.method_4(EBodyPart.Head, out num7, out num8, out num9);
							num6 *= num7;
						}
						base.HealthControllerClass.ChangeHealth(ebodyPart2, num6, GClass3051.Existence);
					}
				}
			}
			base.HealthControllerClass.ChangeEnergy(num);
			base.HealthControllerClass.ChangeHydration(num2);
		}

		// Token: 0x06013CE4 RID: 81124 RVA: 0x006DC1CC File Offset: 0x006DA3CC
		public float method_1(EBodyPart bodyPart, float healthToHeal)
		{
			List<ValueTuple<float, float>> list = this.method_2(EHealthFactorType.Health, bodyPart);
			float num = this.method_3(bodyPart) / this.Float_7;
			float num2 = 0f;
			if (bodyPart != EBodyPart.Head)
			{
				list.AddRange(this.method_2(EHealthFactorType.Health, EBodyPart.Head));
			}
			if (list.Any(new Func<ValueTuple<float, float>, bool>(HealthControllerClass.Regeneration.Class2248.class2248_0.method_1)))
			{
				return float.PositiveInfinity;
			}
			while (healthToHeal.Positive())
			{
				HealthControllerClass.Regeneration.Class2251 @class = new HealthControllerClass.Regeneration.Class2251();
				float num3;
				if (list.Count <= 0)
				{
					float positiveInfinity = float.PositiveInfinity;
					num3 = 1f;
					@class.shortestTime = positiveInfinity;
				}
				else
				{
					ValueTuple<float, float> valueTuple = list.Aggregate(new Func<ValueTuple<float, float>, ValueTuple<float, float>, ValueTuple<float, float>>(HealthControllerClass.Regeneration.Class2248.class2248_0.method_2));
					num3 = valueTuple.Item1;
					@class.shortestTime = valueTuple.Item2;
				}
				if (list.Count > 0)
				{
					list.RemoveAll(new Predicate<ValueTuple<float, float>>(@class.method_0));
				}
				if (num3.IsZero())
				{
					num2 += @class.shortestTime;
				}
				else
				{
					float num4 = num3 * num;
					float val = healthToHeal / num4;
					float num5 = @class.shortestTime * num4;
					healthToHeal -= num5;
					num2 += Math.Min(@class.shortestTime, val);
				}
			}
			return num2;
		}

		// Token: 0x06013CE5 RID: 81125 RVA: 0x006DC308 File Offset: 0x006DA508
		[return: TupleElementNames(new string[]
		{
			"Influence",
			"Time"
		})]
		public List<ValueTuple<float, float>> method_2(EHealthFactorType healthFactor, EBodyPart bodyPart)
		{
			HealthControllerClass.Regeneration.Class2249 @class = new HealthControllerClass.Regeneration.Class2249();
			@class.bodyPart = bodyPart;
			List<ValueTuple<float, float>> list = new List<ValueTuple<float, float>>();
			IEnumerable<HealthControllerClass.GClass3015> enumerable = base.HealthControllerClass.IReadOnlyList_0.Where(new Func<HealthControllerClass.GClass3015, bool>(@class.method_0));
			if (healthFactor - EHealthFactorType.Health > 2)
			{
				return list;
			}
			foreach (HealthControllerClass.GClass3015 gclass in enumerable)
			{
				GClass3019.GClass3033.GClass3035 gclass2;
				if (HealthControllerClass.GClass3019_0.Regeneration.Influences.TryGetValue(gclass.GetType().Name, out gclass2))
				{
					float num;
					switch (healthFactor)
					{
					case EHealthFactorType.Health:
						num = gclass2.HealthSlowDownPercentage;
						break;
					case EHealthFactorType.Hydration:
						num = gclass2.HydrationSlowDownPercentage;
						break;
					case EHealthFactorType.Energy:
						num = gclass2.EnergySlowDownPercentage;
						break;
					default:
						throw new NotImplementedException();
					}
					num = 1f - num / 100f;
					float timeLeft = gclass.TimeLeft;
					list.Add(new ValueTuple<float, float>(num, timeLeft));
				}
			}
			return list;
		}

		// Token: 0x06013CE6 RID: 81126 RVA: 0x006DC414 File Offset: 0x006DA614
		public float method_3(EBodyPart bodyPart)
		{
			GClass3019.GClass3033.GClass3034 gclass;
			HealthControllerClass.GClass3019_0.Regeneration.BodyHealth.TryGetValue(bodyPart, out gclass);
			float? num = (gclass != null) ? new float?(gclass.Value) : null;
			float float_ = this.Float_7;
			float num2 = ((num != null) ? new float?(num.GetValueOrDefault() * float_ / 60f) : null).GetValueOrDefault();
			if (num2.Positive())
			{
				num2 = HealthControllerClass.smethod_1(EBonusType.HealthRegeneration, (double)num2);
			}
			return num2;
		}

		// Token: 0x06013CE7 RID: 81127 RVA: 0x006DC4A0 File Offset: 0x006DA6A0
		public void method_4(EBodyPart bodyPart, out float healthInfluence, out float hydrationInfluence, out float energyInfluence)
		{
			HealthControllerClass.Regeneration.Class2250 @class = new HealthControllerClass.Regeneration.Class2250();
			@class.bodyPart = bodyPart;
			healthInfluence = 1f;
			hydrationInfluence = 1f;
			energyInfluence = 1f;
			foreach (HealthControllerClass.GClass3015 gclass in base.HealthControllerClass.IReadOnlyList_0.Where(new Func<HealthControllerClass.GClass3015, bool>(@class.method_0)))
			{
				GClass3019.GClass3033.GClass3035 gclass2;
				if (HealthControllerClass.GClass3019_0.Regeneration.Influences.TryGetValue(gclass.GetType().Name, out gclass2))
				{
					healthInfluence *= 1f - gclass2.HealthSlowDownPercentage / 100f;
					hydrationInfluence *= 1f - gclass2.EnergySlowDownPercentage / 100f;
					energyInfluence *= 1f - gclass2.HydrationSlowDownPercentage / 100f;
				}
			}
		}

		// Token: 0x040107F4 RID: 67572
		[NonSerialized]
		public float Float_7 = HealthControllerClass.GClass3019_0.Regeneration.LoopTime;

		// Token: 0x040107F5 RID: 67573
		[NonSerialized]
		public float Float_8;

		// Token: 0x040107F6 RID: 67574
		[NonSerialized]
		public float Float_9;

		// Token: 0x040107F7 RID: 67575
		[NonSerialized]
		public float Float_10;

		// Token: 0x02003A99 RID: 15001
		[CompilerGenerated]
		[Serializable]
		public class Class2248
		{
			// Token: 0x0601613B RID: 90427 RVA: 0x002695B8 File Offset: 0x002677B8
			public bool method_0(GClass3009<HealthControllerClass.GClass3015>.BodyPartState s)
			{
				return s.Health.AtMaximum;
			}

			// Token: 0x0601613C RID: 90428 RVA: 0x002695C5 File Offset: 0x002677C5
			public bool method_1([TupleElementNames(new string[]
			{
				"Influence",
				"Time"
			})] ValueTuple<float, float> influence)
			{
				return influence.Item2.Negative() && influence.Item1.IsZero();
			}

			// Token: 0x0601613D RID: 90429 RVA: 0x002695E1 File Offset: 0x002677E1
			[return: TupleElementNames(new string[]
			{
				"Influence",
				"Time"
			})]
			public ValueTuple<float, float> method_2([TupleElementNames(new string[]
			{
				"Influence",
				"Time"
			})] ValueTuple<float, float> influence1, [TupleElementNames(new string[]
			{
				"Influence",
				"Time"
			})] ValueTuple<float, float> influence2)
			{
				return new ValueTuple<float, float>(influence1.Item1 * influence2.Item1, Math.Min(influence1.Item2, influence2.Item2));
			}

			// Token: 0x04012B9D RID: 76701
			public static readonly HealthControllerClass.Regeneration.Class2248 class2248_0 = new HealthControllerClass.Regeneration.Class2248();

			// Token: 0x04012B9E RID: 76702
			public static Func<GClass3009<HealthControllerClass.GClass3015>.BodyPartState, bool> func_0;

			// Token: 0x04012B9F RID: 76703
			[TupleElementNames(new string[]
			{
				"Influence",
				"Time"
			})]
			public static Func<ValueTuple<float, float>, bool> func_1;

			// Token: 0x04012BA0 RID: 76704
			[TupleElementNames(new string[]
			{
				"Influence",
				"Time",
				"Influence",
				"Time",
				"Influence",
				"Time"
			})]
			public static Func<ValueTuple<float, float>, ValueTuple<float, float>, ValueTuple<float, float>> func_2;
		}

		// Token: 0x02003A9A RID: 15002
		[CompilerGenerated]
		public class Class2249
		{
			// Token: 0x0601613F RID: 90431 RVA: 0x0026960E File Offset: 0x0026780E
			public bool method_0(HealthControllerClass.GClass3015 e)
			{
				return e.Active && e.BodyPart == this.bodyPart;
			}

			// Token: 0x04012BA1 RID: 76705
			public EBodyPart bodyPart;
		}

		// Token: 0x02003A9B RID: 15003
		[CompilerGenerated]
		public class Class2250
		{
			// Token: 0x06016141 RID: 90433 RVA: 0x00269630 File Offset: 0x00267830
			public bool method_0(HealthControllerClass.GClass3015 e)
			{
				return e.Active && e.BodyPart == this.bodyPart;
			}

			// Token: 0x04012BA2 RID: 76706
			public EBodyPart bodyPart;
		}

		// Token: 0x02003A9C RID: 15004
		[CompilerGenerated]
		public class Class2251
		{
			// Token: 0x06016143 RID: 90435 RVA: 0x00269652 File Offset: 0x00267852
			public bool method_0([TupleElementNames(new string[]
			{
				"Influence",
				"Time"
			})] ValueTuple<float, float> influence)
			{
				return influence.Item2.Equals(this.shortestTime) || (influence.Item2 - this.shortestTime).IsZero();
			}

			// Token: 0x04012BA3 RID: 76707
			public float shortestTime;
		}
	}

	// Token: 0x02003078 RID: 12408
	protected class SandingScreen : HealthControllerClass.GClass3015, GInterface359, IEffect
	{
	}

	// Token: 0x02003079 RID: 12409
	protected class ScavRegeneration : HealthControllerClass.GClass3015, GInterface349, IEffect, GInterface334
	{
	}

	// Token: 0x0200307A RID: 12410
	protected class Stimulator : HealthControllerClass.GClass3016<GStruct394>, GInterface377, IEffect, GInterface330, GInterface334, GInterface332
	{
		// Token: 0x170031FF RID: 12799
		// (get) Token: 0x06013CEB RID: 81131 RVA: 0x0024F049 File Offset: 0x0024D249
		// (set) Token: 0x06013CEC RID: 81132 RVA: 0x0024F051 File Offset: 0x0024D251
		public IPlayerBuff[] ActiveBuffs { get; set; }

		// Token: 0x17003200 RID: 12800
		// (get) Token: 0x06013CED RID: 81133 RVA: 0x0024F05A File Offset: 0x0024D25A
		public override GClass3056[] DisplayableVariations
		{
			get
			{
				return GClass3018.GetDisplayableVariations(this);
			}
		}

		// Token: 0x06013CEE RID: 81134 RVA: 0x006DC58C File Offset: 0x006DA78C
		public override void Added()
		{
			GClass3019.GClass3044.GClass3045[] array = HealthControllerClass.GClass3019_0.Stimulator.Buffs[this.Gparam_0.BuffsName];
			this.ActiveBuffs = new IPlayerBuff[array.Length];
			for (int i = 0; i < this.ActiveBuffs.Length; i++)
			{
				this.ActiveBuffs[i] = new HealthControllerClass.Stimulator.Class2252
				{
					Settings = HealthControllerClass.GClass3019_0.Stimulator.GetPersonalBuffSettings(this.Gparam_0.BuffsName, i, base.HealthControllerClass.SkillManager_0, base.Strength),
					BodyPart = base.BodyPart
				};
			}
		}

		// Token: 0x06013CEF RID: 81135 RVA: 0x006DC628 File Offset: 0x006DA828
		public override void AddWholeTime(float deltaTime)
		{
			base.AddWholeTime(deltaTime);
			IPlayerBuff[] activeBuffs = this.ActiveBuffs;
			for (int i = 0; i < activeBuffs.Length; i++)
			{
				activeBuffs[i].WholeTime = base.WholeTime;
			}
		}

		// Token: 0x17003201 RID: 12801
		// (get) Token: 0x06013CF0 RID: 81136 RVA: 0x0024F062 File Offset: 0x0024D262
		public string ItemTemplateId
		{
			get
			{
				return this.Gparam_0.ItemTemplateId;
			}
		}

		// Token: 0x06013CF1 RID: 81137 RVA: 0x006DC660 File Offset: 0x006DA860
		public void UpdateWithSameOne(float strength = 1f)
		{
			IPlayerBuff[] activeBuffs = this.ActiveBuffs;
			for (int i = 0; i < activeBuffs.Length; i++)
			{
				activeBuffs[i].IncreaseBySameBuff(0f, strength, base.HealthControllerClass.SkillManager_0);
			}
		}

		// Token: 0x040107F8 RID: 67576
		[CompilerGenerated]
		[NonSerialized]
		public IPlayerBuff[] Ginterface325_0;

		// Token: 0x02003A9D RID: 15005
		public class Class2252 : IPlayerBuff, GInterface324
		{
			// Token: 0x17003584 RID: 13700
			// (get) Token: 0x06016144 RID: 90436 RVA: 0x0026967C File Offset: 0x0026787C
			public bool Active
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17003585 RID: 13701
			// (get) Token: 0x06016145 RID: 90437 RVA: 0x0026967F File Offset: 0x0026787F
			public float Value
			{
				get
				{
					return 0f;
				}
			}

			// Token: 0x17003586 RID: 13702
			// (get) Token: 0x06016146 RID: 90438 RVA: 0x00269686 File Offset: 0x00267886
			// (set) Token: 0x06016147 RID: 90439 RVA: 0x0026968E File Offset: 0x0026788E
			public GClass3019.GClass3044.GClass3045 Settings { get; set; }

			// Token: 0x17003587 RID: 13703
			// (get) Token: 0x06016148 RID: 90440 RVA: 0x00269697 File Offset: 0x00267897
			// (set) Token: 0x06016149 RID: 90441 RVA: 0x0026969F File Offset: 0x0026789F
			public EBodyPart BodyPart { get; set; }

			// Token: 0x17003588 RID: 13704
			// (get) Token: 0x0601614A RID: 90442 RVA: 0x002696A8 File Offset: 0x002678A8
			// (set) Token: 0x0601614B RID: 90443 RVA: 0x002696B0 File Offset: 0x002678B0
			public float WholeTime { get; set; }

			// Token: 0x0601614C RID: 90444 RVA: 0x002696B9 File Offset: 0x002678B9
			public void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skillManager)
			{
			}

			// Token: 0x17003589 RID: 13705
			// (get) Token: 0x0601614D RID: 90445 RVA: 0x002696BB File Offset: 0x002678BB
			public Type BuffType
			{
				get
				{
					return this.Settings.BuffType();
				}
			}

			// Token: 0x1700358A RID: 13706
			// (get) Token: 0x0601614E RID: 90446 RVA: 0x002696C8 File Offset: 0x002678C8
			public string BuffName
			{
				get
				{
					return this.Settings.BuffName();
				}
			}

			// Token: 0x04012BA4 RID: 76708
			[CompilerGenerated]
			[NonSerialized]
			public GClass3019.GClass3044.GClass3045 Gclass3045_0;

			// Token: 0x04012BA5 RID: 76709
			[CompilerGenerated]
			[NonSerialized]
			public EBodyPart EbodyPart_0;

			// Token: 0x04012BA6 RID: 76710
			[CompilerGenerated]
			[NonSerialized]
			public float Float_0;
		}
	}

	// Token: 0x0200307B RID: 12411
	protected class Stun : HealthControllerClass.GClass3015, GInterface360, IEffect
	{
	}

	// Token: 0x0200307C RID: 12412
	protected class Tremor : HealthControllerClass.GClass3015, GInterface361, IEffect, GInterface331
	{
	}

	// Token: 0x0200307D RID: 12413
	protected class TunnelVision : HealthControllerClass.GClass3015, GInterface363, IEffect
	{
	}

	// Token: 0x0200307E RID: 12414
	protected class Wound : HealthControllerClass.GClass3015, GInterface362, IEffect
	{
	}

	// Token: 0x0200307F RID: 12415
	protected class ZombieInfection : HealthControllerClass.GClass3015, GInterface355, IEffect
	{
	}

	// Token: 0x02003080 RID: 12416
	public abstract class GClass3016<T> : HealthControllerClass.GClass3015 where T : struct
	{
		// Token: 0x06013CF8 RID: 81144 RVA: 0x0024F09F File Offset: 0x0024D29F
		public static TEffect Create<TEffect>(HealthControllerClass health, EBodyPart bodyPart, Profile.ProfileHealthClass.GClass2206 restoreInfo, int? updateTime, T store) where TEffect : HealthControllerClass.GClass3016<T>, new()
		{
			TEffect teffect = Activator.CreateInstance<TEffect>();
			teffect.Gparam_0 = store;
			HealthControllerClass.GClass3015.smethod_0(teffect, health, bodyPart, restoreInfo ?? new Profile.ProfileHealthClass.GClass2206(), updateTime);
			return teffect;
		}

		// Token: 0x06013CF9 RID: 81145 RVA: 0x0024F0CB File Offset: 0x0024D2CB
		public GClass3016()
		{
		}

		// Token: 0x040107F9 RID: 67577
		[NonSerialized]
		public T Gparam_0;
	}

	// Token: 0x02003081 RID: 12417
	public abstract class GClass3015 : IEffect
	{
		// Token: 0x17003202 RID: 12802
		// (get) Token: 0x06013CFA RID: 81146 RVA: 0x0024F0D3 File Offset: 0x0024D2D3
		// (set) Token: 0x06013CFB RID: 81147 RVA: 0x0024F0DB File Offset: 0x0024D2DB
		public Type Type { get; set; }

		// Token: 0x17003203 RID: 12803
		// (get) Token: 0x06013CFC RID: 81148 RVA: 0x0024F0E4 File Offset: 0x0024D2E4
		// (set) Token: 0x06013CFD RID: 81149 RVA: 0x0024F0EC File Offset: 0x0024D2EC
		public EBodyPart BodyPart { get; set; }

		// Token: 0x17003204 RID: 12804
		// (get) Token: 0x06013CFE RID: 81150 RVA: 0x0024F0F5 File Offset: 0x0024D2F5
		// (set) Token: 0x06013CFF RID: 81151 RVA: 0x0024F0FD File Offset: 0x0024D2FD
		public EEffectState State { get; set; }

		// Token: 0x17003205 RID: 12805
		// (get) Token: 0x06013D00 RID: 81152 RVA: 0x0024F106 File Offset: 0x0024D306
		public float CurStateTimeLeft
		{
			get
			{
				return this.Float_2;
			}
		}

		// Token: 0x17003206 RID: 12806
		// (get) Token: 0x06013D01 RID: 81153 RVA: 0x0024F10E File Offset: 0x0024D30E
		public float WorkStateTime
		{
			get
			{
				return this.Float_2;
			}
		}

		// Token: 0x17003207 RID: 12807
		// (get) Token: 0x06013D02 RID: 81154 RVA: 0x0024F116 File Offset: 0x0024D316
		// (set) Token: 0x06013D03 RID: 81155 RVA: 0x0024F11E File Offset: 0x0024D31E
		public float WholeTime { get; set; }

		// Token: 0x17003208 RID: 12808
		// (get) Token: 0x06013D04 RID: 81156 RVA: 0x0024F127 File Offset: 0x0024D327
		public float CurrentStrength
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x17003209 RID: 12809
		// (get) Token: 0x06013D05 RID: 81157 RVA: 0x0024F12E File Offset: 0x0024D32E
		// (set) Token: 0x06013D06 RID: 81158 RVA: 0x0024F136 File Offset: 0x0024D336
		public float Strength { get; set; }

		// Token: 0x1700320A RID: 12810
		// (get) Token: 0x06013D07 RID: 81159 RVA: 0x0024F13F File Offset: 0x0024D33F
		public float TimeLeft
		{
			get
			{
				return this.OverallDuration - this.WholeTime;
			}
		}

		// Token: 0x1700320B RID: 12811
		// (get) Token: 0x06013D08 RID: 81160 RVA: 0x0024F14E File Offset: 0x0024D34E
		public virtual bool Critical
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700320C RID: 12812
		// (get) Token: 0x06013D09 RID: 81161 RVA: 0x0024F151 File Offset: 0x0024D351
		// (set) Token: 0x06013D0A RID: 81162 RVA: 0x0024F159 File Offset: 0x0024D359
		public bool WasPaused { get; set; }

		// Token: 0x1700320D RID: 12813
		// (get) Token: 0x06013D0B RID: 81163 RVA: 0x0024F162 File Offset: 0x0024D362
		public virtual GClass3056[] DisplayableVariations
		{
			get
			{
				return GClass3058.GetDisplayVariation(this, false);
			}
		}

		// Token: 0x1700320E RID: 12814
		// (get) Token: 0x06013D0C RID: 81164 RVA: 0x0024F16B File Offset: 0x0024D36B
		public virtual float OverallDuration
		{
			get
			{
				return this.Float_2;
			}
		}

		// Token: 0x1700320F RID: 12815
		// (get) Token: 0x06013D0D RID: 81165 RVA: 0x0024F173 File Offset: 0x0024D373
		// (set) Token: 0x06013D0E RID: 81166 RVA: 0x0024F17B File Offset: 0x0024D37B
		public int Int32_0 { get; set; }

		// Token: 0x17003210 RID: 12816
		// (get) Token: 0x06013D0F RID: 81167 RVA: 0x0024F184 File Offset: 0x0024D384
		// (set) Token: 0x06013D10 RID: 81168 RVA: 0x0024F18C File Offset: 0x0024D38C
		public HealthControllerClass HealthControllerClass { get; set; }

		// Token: 0x17003211 RID: 12817
		// (get) Token: 0x06013D11 RID: 81169 RVA: 0x0024F195 File Offset: 0x0024D395
		public virtual bool Existing
		{
			get
			{
				return this.State == EEffectState.Added || this.Active;
			}
		}

		// Token: 0x17003212 RID: 12818
		// (get) Token: 0x06013D12 RID: 81170 RVA: 0x0024F1A8 File Offset: 0x0024D3A8
		public virtual bool Active
		{
			get
			{
				return this.State == EEffectState.Started;
			}
		}

		// Token: 0x17003213 RID: 12819
		// (get) Token: 0x06013D13 RID: 81171 RVA: 0x0024F1B3 File Offset: 0x0024D3B3
		public virtual bool Residual
		{
			get
			{
				return this.State == EEffectState.Residued;
			}
		}

		// Token: 0x06013D14 RID: 81172 RVA: 0x0024F1BE File Offset: 0x0024D3BE
		public virtual void Added()
		{
		}

		// Token: 0x06013D15 RID: 81173 RVA: 0x0024F1C0 File Offset: 0x0024D3C0
		public virtual void Started()
		{
		}

		// Token: 0x06013D16 RID: 81174 RVA: 0x0024F1C2 File Offset: 0x0024D3C2
		public virtual void RegularUpdate(float deltaTime)
		{
		}

		// Token: 0x06013D17 RID: 81175 RVA: 0x0024F1C4 File Offset: 0x0024D3C4
		public virtual void Removed()
		{
		}

		// Token: 0x06013D18 RID: 81176 RVA: 0x0024F1C6 File Offset: 0x0024D3C6
		public static TEffect Create<TEffect>(HealthControllerClass health, EBodyPart bodyPart, Profile.ProfileHealthClass.GClass2206 restoreInfo, int? updateTime) where TEffect : HealthControllerClass.GClass3015, new()
		{
			TEffect teffect = Activator.CreateInstance<TEffect>();
			HealthControllerClass.GClass3015.smethod_0(teffect, health, bodyPart, restoreInfo ?? new Profile.ProfileHealthClass.GClass2206(), updateTime);
			return teffect;
		}

		// Token: 0x06013D19 RID: 81177 RVA: 0x0024F1E5 File Offset: 0x0024D3E5
		public static HealthControllerClass.GClass3015 Create(HealthControllerClass health, string effectType, EBodyPart bodyPart, Profile.ProfileHealthClass.GClass2206 restoreInfo, int? updateTime)
		{
			HealthControllerClass.GClass3015 gclass = (HealthControllerClass.GClass3015)GClass3058.GClass3060<HealthControllerClass>.Create(effectType);
			HealthControllerClass.GClass3015.smethod_0(gclass, health, bodyPart, restoreInfo, updateTime);
			return gclass;
		}

		// Token: 0x06013D1A RID: 81178 RVA: 0x006DC69C File Offset: 0x006DA89C
		public static void smethod_0(HealthControllerClass.GClass3015 effect, HealthControllerClass health, EBodyPart bodyPart, Profile.ProfileHealthClass.GClass2206 restoreInfo, int? updateTime)
		{
			effect.HealthControllerClass = health;
			effect.Type = GClass3058.ExtractEffectInterface(effect);
			effect.BodyPart = bodyPart;
			effect.Strength = 1f;
			effect.Int32_0 = (updateTime ?? EFTDateTimeClass.UtcNowUnixInt);
			effect.Float_2 = (restoreInfo.Time.Negative() ? float.PositiveInfinity : restoreInfo.Time);
			health.AddEffectToList(effect);
			effect.State = EEffectState.Added;
			effect.Added();
			Action<IEffect> action_ = health.action_7;
			if (action_ != null)
			{
				action_(effect);
			}
			effect.State = EEffectState.Started;
			effect.Started();
			Action<IEffect> action_2 = health.action_3;
			if (action_2 != null)
			{
				action_2(effect);
			}
			effect.ManualUpdate(float.Epsilon);
		}

		// Token: 0x06013D1B RID: 81179 RVA: 0x0024F1FD File Offset: 0x0024D3FD
		public void ManualUpdate(float deltaTime)
		{
			this.AddWholeTime(deltaTime);
			if (deltaTime.Positive())
			{
				this.RegularUpdate(deltaTime);
			}
			if (this.WholeTime >= this.WorkStateTime)
			{
				this.Remove();
			}
		}

		// Token: 0x06013D1C RID: 81180 RVA: 0x0024F229 File Offset: 0x0024D429
		public void Propagate()
		{
			Action<IEffect> action_ = this.HealthControllerClass.action_3;
			if (action_ == null)
			{
				return;
			}
			action_(this);
		}

		// Token: 0x06013D1D RID: 81181 RVA: 0x0024F241 File Offset: 0x0024D441
		public virtual void AddWholeTime(float deltaTime)
		{
			this.WholeTime += deltaTime;
		}

		// Token: 0x06013D1E RID: 81182 RVA: 0x006DC760 File Offset: 0x006DA960
		public void Remove()
		{
			this.method_0(0f, 0f, 0f, 0f);
			this.State = EEffectState.Residued;
			Action<IEffect> action_ = this.HealthControllerClass.action_5;
			if (action_ != null)
			{
				action_(this);
			}
			this.HealthControllerClass.RemoveEffectFromList(this);
			this.State = EEffectState.Removed;
			this.Removed();
			Action<IEffect> action_2 = this.HealthControllerClass.action_6;
			if (action_2 == null)
			{
				return;
			}
			action_2(this);
		}

		// Token: 0x06013D1F RID: 81183 RVA: 0x006DC7D8 File Offset: 0x006DA9D8
		public void method_0(float health, float energy, float hydration, float temperature)
		{
			health *= 60f;
			energy *= 60f;
			hydration *= 60f;
			if (health.ApproxEquals(this.Float_3) && energy.ApproxEquals(this.Float_4) && hydration.ApproxEquals(this.Float_5) && hydration.ApproxEquals(this.Float_6))
			{
				return;
			}
			this.HealthControllerClass.method_3(this.Float_3, health);
			this.Float_3 = health;
			this.HealthControllerClass.EnergyRate -= this.Float_4;
			this.HealthControllerClass.HydrationRate -= this.Float_5;
			this.HealthControllerClass.TemperatureRate -= this.Float_6;
			this.Float_4 = energy;
			this.Float_5 = hydration;
			this.Float_6 = temperature;
			this.HealthControllerClass.EnergyRate += this.Float_4;
			this.HealthControllerClass.HydrationRate += this.Float_5;
			this.HealthControllerClass.TemperatureRate += this.Float_6;
		}

		// Token: 0x06013D20 RID: 81184 RVA: 0x0024F251 File Offset: 0x0024D451
		public virtual Profile.ProfileHealthClass.GClass2206 Store()
		{
			return new Profile.ProfileHealthClass.GClass2206
			{
				Time = -1f
			};
		}

		// Token: 0x06013D21 RID: 81185 RVA: 0x0024F263 File Offset: 0x0024D463
		public GClass3015()
		{
		}

		// Token: 0x040107FA RID: 67578
		[CompilerGenerated]
		[NonSerialized]
		public Type Type_0;

		// Token: 0x040107FB RID: 67579
		[CompilerGenerated]
		[NonSerialized]
		public EBodyPart EbodyPart_0;

		// Token: 0x040107FC RID: 67580
		[CompilerGenerated]
		[NonSerialized]
		public EEffectState EeffectState_0;

		// Token: 0x040107FD RID: 67581
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x040107FE RID: 67582
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;

		// Token: 0x040107FF RID: 67583
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x04010800 RID: 67584
		[NonSerialized]
		public float Float_2;

		// Token: 0x04010801 RID: 67585
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;

		// Token: 0x04010802 RID: 67586
		[CompilerGenerated]
		[NonSerialized]
		public HealthControllerClass HealthControllerClass_1;

		// Token: 0x04010803 RID: 67587
		[NonSerialized]
		public float Float_3;

		// Token: 0x04010804 RID: 67588
		[NonSerialized]
		public float Float_4;

		// Token: 0x04010805 RID: 67589
		[NonSerialized]
		public float Float_5;

		// Token: 0x04010806 RID: 67590
		[NonSerialized]
		public float Float_6;
	}

	// Token: 0x02003082 RID: 12418
	[CompilerGenerated]
	[Serializable]
	public class Class2253
	{
		// Token: 0x06013D24 RID: 81188 RVA: 0x006DC900 File Offset: 0x006DAB00
		public float method_0(EBodyPart bodyPart)
		{
			GClass3019.GClass3033.GClass3034 gclass;
			HealthControllerClass.GClass3019_0.Regeneration.BodyHealth.TryGetValue(bodyPart, out gclass);
			if (gclass == null)
			{
				return 0f;
			}
			return gclass.Value;
		}

		// Token: 0x06013D25 RID: 81189 RVA: 0x0024F27F File Offset: 0x0024D47F
		public EBodyPart method_1(KeyValuePair<EBodyPart, float> kp)
		{
			return kp.Key;
		}

		// Token: 0x06013D26 RID: 81190 RVA: 0x0024F288 File Offset: 0x0024D488
		public float method_2(KeyValuePair<EBodyPart, float> kp)
		{
			return kp.Value;
		}

		// Token: 0x04010807 RID: 67591
		public static readonly HealthControllerClass.Class2253 class2253_0 = new HealthControllerClass.Class2253();

		// Token: 0x04010808 RID: 67592
		public static Func<EBodyPart, float> func_0;

		// Token: 0x04010809 RID: 67593
		public static Func<KeyValuePair<EBodyPart, float>, EBodyPart> func_1;

		// Token: 0x0401080A RID: 67594
		public static Func<KeyValuePair<EBodyPart, float>, float> func_2;
	}
}
