using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02001820 RID: 6176
public abstract class GClass3009<T> : IHealthController, GInterface381 where T : IEffect
{
	// Token: 0x14000311 RID: 785
	// (add) Token: 0x0600C263 RID: 49763
	// (remove) Token: 0x0600C264 RID: 49764
	public abstract event Action<IEffect> EffectStartedEvent;

	// Token: 0x14000312 RID: 786
	// (add) Token: 0x0600C265 RID: 49765
	// (remove) Token: 0x0600C266 RID: 49766
	public abstract event Action<IEffect> EffectUpdatedEvent;

	// Token: 0x14000313 RID: 787
	// (add) Token: 0x0600C267 RID: 49767
	// (remove) Token: 0x0600C268 RID: 49768
	public abstract event Action<IEffect> EffectResidualEvent;

	// Token: 0x14000314 RID: 788
	// (add) Token: 0x0600C269 RID: 49769
	// (remove) Token: 0x0600C26A RID: 49770
	public abstract event Action<IEffect> EffectRemovedEvent;

	// Token: 0x14000315 RID: 789
	// (add) Token: 0x0600C26B RID: 49771
	// (remove) Token: 0x0600C26C RID: 49772
	public abstract event Action<IEffect> EffectAddedEvent;

	// Token: 0x14000316 RID: 790
	// (add) Token: 0x0600C26D RID: 49773
	// (remove) Token: 0x0600C26E RID: 49774
	public abstract event Action<IEffect> EffectStatusUpdateEvent;

	// Token: 0x14000317 RID: 791
	// (add) Token: 0x0600C26F RID: 49775
	// (remove) Token: 0x0600C270 RID: 49776
	public abstract event Action<EBodyPart, float, DamageInfoStruct> ApplyDamageEvent;

	// Token: 0x14000318 RID: 792
	// (add) Token: 0x0600C271 RID: 49777
	// (remove) Token: 0x0600C272 RID: 49778
	public abstract event Action<EBodyPart, float, DamageInfoStruct> HealthChangedEvent;

	// Token: 0x14000319 RID: 793
	// (add) Token: 0x0600C273 RID: 49779
	// (remove) Token: 0x0600C274 RID: 49780
	public abstract event Action<float> EnergyChangedEvent;

	// Token: 0x1400031A RID: 794
	// (add) Token: 0x0600C275 RID: 49781
	// (remove) Token: 0x0600C276 RID: 49782
	public abstract event Action<float> HydrationChangedEvent;

	// Token: 0x1400031B RID: 795
	// (add) Token: 0x0600C277 RID: 49783
	// (remove) Token: 0x0600C278 RID: 49784
	public abstract event Action<float> TemperatureChangedEvent;

	// Token: 0x1400031C RID: 796
	// (add) Token: 0x0600C279 RID: 49785
	// (remove) Token: 0x0600C27A RID: 49786
	public abstract event Action<float> PoisonChangedEvent;

	// Token: 0x1400031D RID: 797
	// (add) Token: 0x0600C27B RID: 49787
	// (remove) Token: 0x0600C27C RID: 49788
	public abstract event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent;

	// Token: 0x1400031E RID: 798
	// (add) Token: 0x0600C27D RID: 49789
	// (remove) Token: 0x0600C27E RID: 49790
	public abstract event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent;

	// Token: 0x1400031F RID: 799
	// (add) Token: 0x0600C27F RID: 49791
	// (remove) Token: 0x0600C280 RID: 49792
	public abstract event Action<IEffect> HealerDoneEvent;

	// Token: 0x14000320 RID: 800
	// (add) Token: 0x0600C281 RID: 49793
	// (remove) Token: 0x0600C282 RID: 49794
	public abstract event Action<EDamageType> DiedEvent;

	// Token: 0x14000321 RID: 801
	// (add) Token: 0x0600C283 RID: 49795
	// (remove) Token: 0x0600C284 RID: 49796
	public abstract event Action<Vector3, float, float> BurnEyesEvent;

	// Token: 0x14000322 RID: 802
	// (add) Token: 0x0600C285 RID: 49797 RVA: 0x00544630 File Offset: 0x00542830
	// (remove) Token: 0x0600C286 RID: 49798 RVA: 0x00544668 File Offset: 0x00542868
	public event Action<IPlayerBuff> StimulatorBuffEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IPlayerBuff> action = this.Action_0;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPlayerBuff> action = this.Action_0;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.Action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000323 RID: 803
	// (add) Token: 0x0600C287 RID: 49799 RVA: 0x005446A0 File Offset: 0x005428A0
	// (remove) Token: 0x0600C288 RID: 49800 RVA: 0x005446D8 File Offset: 0x005428D8
	public event Action<IPlayerBuff> StimulatorBuffActivationEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IPlayerBuff> action = this.Action_1;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IPlayerBuff> action = this.Action_1;
			Action<IPlayerBuff> action2;
			do
			{
				action2 = action;
				Action<IPlayerBuff> value2 = (Action<IPlayerBuff>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IPlayerBuff>>(ref this.Action_1, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x17001EEB RID: 7915
	// (get) Token: 0x0600C289 RID: 49801 RVA: 0x001F8C51 File Offset: 0x001F6E51
	// (set) Token: 0x0600C28A RID: 49802 RVA: 0x001F8C59 File Offset: 0x001F6E59
	public virtual float FallSafeHeight { get; set; }

	// Token: 0x17001EEC RID: 7916
	// (get) Token: 0x0600C28B RID: 49803 RVA: 0x001F8C62 File Offset: 0x001F6E62
	// (set) Token: 0x0600C28C RID: 49804 RVA: 0x001F8C6A File Offset: 0x001F6E6A
	public bool IsAlive { get; set; }

	// Token: 0x17001EED RID: 7917
	// (get) Token: 0x0600C28D RID: 49805 RVA: 0x001F8C73 File Offset: 0x001F6E73
	public ValueStruct Energy
	{
		get
		{
			return this.HealthValue_0.CurrentAndMaximum;
		}
	}

	// Token: 0x17001EEE RID: 7918
	// (get) Token: 0x0600C28E RID: 49806 RVA: 0x001F8C80 File Offset: 0x001F6E80
	public ValueStruct Hydration
	{
		get
		{
			return this.HealthValue_1.CurrentAndMaximum;
		}
	}

	// Token: 0x17001EEF RID: 7919
	// (get) Token: 0x0600C28F RID: 49807 RVA: 0x001F8C8D File Offset: 0x001F6E8D
	public ValueStruct Temperature
	{
		get
		{
			return this.HealthValue_2.CurrentAndMaximum;
		}
	}

	// Token: 0x17001EF0 RID: 7920
	// (get) Token: 0x0600C290 RID: 49808 RVA: 0x001F8C9A File Offset: 0x001F6E9A
	public ValueStruct Poison
	{
		get
		{
			return this.HealthValue_3.CurrentAndMaximum;
		}
	}

	// Token: 0x17001EF1 RID: 7921
	// (get) Token: 0x0600C291 RID: 49809 RVA: 0x001F8CA7 File Offset: 0x001F6EA7
	// (set) Token: 0x0600C292 RID: 49810 RVA: 0x001F8CAF File Offset: 0x001F6EAF
	public bool Boolean_0 { get; set; }

	// Token: 0x17001EF2 RID: 7922
	// (get) Token: 0x0600C293 RID: 49811 RVA: 0x001F8CB8 File Offset: 0x001F6EB8
	// (set) Token: 0x0600C294 RID: 49812 RVA: 0x001F8CCE File Offset: 0x001F6ECE
	public float EnergyRate
	{
		get
		{
			if (!this.Boolean_0)
			{
				return this.Float_1;
			}
			return 0f;
		}
		set
		{
			this.Float_1 = value;
		}
	}

	// Token: 0x17001EF3 RID: 7923
	// (get) Token: 0x0600C295 RID: 49813 RVA: 0x001F8CD7 File Offset: 0x001F6ED7
	// (set) Token: 0x0600C296 RID: 49814 RVA: 0x001F8CED File Offset: 0x001F6EED
	public float HydrationRate
	{
		get
		{
			if (!this.Boolean_0)
			{
				return this.Float_2;
			}
			return 0f;
		}
		set
		{
			this.Float_2 = value;
		}
	}

	// Token: 0x17001EF4 RID: 7924
	// (get) Token: 0x0600C297 RID: 49815 RVA: 0x001F8CF6 File Offset: 0x001F6EF6
	// (set) Token: 0x0600C298 RID: 49816 RVA: 0x001F8CFE File Offset: 0x001F6EFE
	public float TemperatureRate { get; set; }

	// Token: 0x17001EF5 RID: 7925
	// (get) Token: 0x0600C299 RID: 49817 RVA: 0x001F8D07 File Offset: 0x001F6F07
	// (set) Token: 0x0600C29A RID: 49818 RVA: 0x001F8D0F File Offset: 0x001F6F0F
	public float DamageCoeff { get; set; } = 1f;

	// Token: 0x17001EF6 RID: 7926
	// (get) Token: 0x0600C29B RID: 49819 RVA: 0x001F8D18 File Offset: 0x001F6F18
	// (set) Token: 0x0600C29C RID: 49820 RVA: 0x001F8D1F File Offset: 0x001F6F1F
	public virtual float StaminaCoeff
	{
		get
		{
			return 1f;
		}
		set
		{
			this.Float_5 = value;
		}
	}

	// Token: 0x17001EF7 RID: 7927
	// (get) Token: 0x0600C29D RID: 49821 RVA: 0x001F8D28 File Offset: 0x001F6F28
	// (set) Token: 0x0600C29E RID: 49822 RVA: 0x001F8D30 File Offset: 0x001F6F30
	public float DamageMultiplier { get; set; } = 1f;

	// Token: 0x17001EF8 RID: 7928
	// (get) Token: 0x0600C29F RID: 49823 RVA: 0x001F8D39 File Offset: 0x001F6F39
	// (set) Token: 0x0600C2A0 RID: 49824 RVA: 0x001F8D41 File Offset: 0x001F6F41
	public int UpdateTime { get; set; }

	// Token: 0x0600C2A1 RID: 49825 RVA: 0x001F8D4A File Offset: 0x001F6F4A
	public void UnpauseAllEffects()
	{
		if (this.Action_2 == null)
		{
			return;
		}
		this.Action_2();
		this.Action_2 = null;
	}

	// Token: 0x17001EF9 RID: 7929
	// (get) Token: 0x0600C2A2 RID: 49826 RVA: 0x001F8D67 File Offset: 0x001F6F67
	// (set) Token: 0x0600C2A3 RID: 49827 RVA: 0x001F8D6F File Offset: 0x001F6F6F
	public float CarryingWeightAbsoluteModifier { get; set; }

	// Token: 0x17001EFA RID: 7930
	// (get) Token: 0x0600C2A4 RID: 49828 RVA: 0x001F8D78 File Offset: 0x001F6F78
	// (set) Token: 0x0600C2A5 RID: 49829 RVA: 0x001F8D80 File Offset: 0x001F6F80
	public float CarryingWeightRelativeModifier { get; set; } = 1f;

	// Token: 0x17001EFB RID: 7931
	// (get) Token: 0x0600C2A6 RID: 49830 RVA: 0x001F8D89 File Offset: 0x001F6F89
	public float HealthRate
	{
		get
		{
			return this.Float_9 + this.Float_10 * this.DamageMultiplier;
		}
	}

	// Token: 0x17001EFC RID: 7932
	// (get) Token: 0x0600C2A7 RID: 49831 RVA: 0x001F8D9F File Offset: 0x001F6F9F
	public static BackendConfigSettingsClass.GClass1728 GClass1728_0
	{
		get
		{
			return Singleton<BackendConfigSettingsClass>.Instance.Health;
		}
	}

	// Token: 0x17001EFD RID: 7933
	// (get) Token: 0x0600C2A8 RID: 49832 RVA: 0x001F8DAB File Offset: 0x001F6FAB
	public IReadOnlyList<T> IReadOnlyList_0
	{
		get
		{
			return this.List_1;
		}
	}

	// Token: 0x17001EFE RID: 7934
	// (get) Token: 0x0600C2A9 RID: 49833 RVA: 0x001F8DB3 File Offset: 0x001F6FB3
	public Dictionary<EBodyPart, GClass3009<T>.BodyPartState> Dictionary_0
	{
		get
		{
			return this.Dictionary_0_1;
		}
	}

	// Token: 0x0600C2AA RID: 49834 RVA: 0x001F8DBB File Offset: 0x001F6FBB
	public virtual bool RemoveEffectFromList(T effect)
	{
		bool flag = this.List_1.Remove(effect);
		if (flag)
		{
			this.Dictionary_1[effect.BodyPart].RemoveEffect(effect);
		}
		return flag;
	}

	// Token: 0x0600C2AB RID: 49835 RVA: 0x001F8DEA File Offset: 0x001F6FEA
	public void method_0(T effect)
	{
		this.Dictionary_1[effect.BodyPart].RemoveEffect(effect);
	}

	// Token: 0x0600C2AC RID: 49836 RVA: 0x001F8E0A File Offset: 0x001F700A
	public void method_1(T effect)
	{
		this.Dictionary_1[effect.BodyPart].AddEffect(effect);
	}

	// Token: 0x0600C2AD RID: 49837 RVA: 0x00544710 File Offset: 0x00542910
	public void method_2(EBodyPart bodyPart, GClass3009<T>.BodyPartState bodyState)
	{
		this.Dictionary_0_1.Add(bodyPart, bodyState);
		GClass3009<T>.Class2234 @class = new GClass3009<T>.Class2234(bodyPart, this.Dictionary_0[bodyPart]);
		this.Dictionary_1.Add(bodyPart, @class);
		this.List_0.Add(@class);
	}

	// Token: 0x0600C2AE RID: 49838 RVA: 0x001F8E2A File Offset: 0x001F702A
	public virtual void AddEffectToList(T effect)
	{
		this.List_1.Add(effect);
		this.Dictionary_1[effect.BodyPart].AddEffect(effect);
	}

	// Token: 0x0600C2AF RID: 49839 RVA: 0x001F8E56 File Offset: 0x001F7056
	public unsafe void method_3(float oldDelta, float newDelta)
	{
		*this.method_13(oldDelta) -= oldDelta;
		*this.method_13(newDelta) += newDelta;
	}

	// Token: 0x0600C2B0 RID: 49840 RVA: 0x00544758 File Offset: 0x00542958
	public void method_4()
	{
		this.CarryingWeightAbsoluteModifier = 0f;
		this.CarryingWeightRelativeModifier = 1f;
		foreach (GInterface375 ginterface in this.FindActiveEffects<GInterface375>(EBodyPart.Common))
		{
			if (ginterface.Absolute)
			{
				this.CarryingWeightAbsoluteModifier += ginterface.Strength;
			}
			else
			{
				this.CarryingWeightRelativeModifier *= 1f + ginterface.Strength;
			}
		}
	}

	// Token: 0x0600C2B1 RID: 49841 RVA: 0x005447EC File Offset: 0x005429EC
	public ValueStruct GetBodyPartHealth(EBodyPart bodyPart, bool rounded = false)
	{
		ValueStruct valueStruct;
		if (bodyPart == EBodyPart.Common)
		{
			float num = 0f;
			float num2 = 0f;
			foreach (GClass3009<T>.BodyPartState bodyPartState in this.Dictionary_0.Values)
			{
				num += bodyPartState.Health.Current;
				num2 += bodyPartState.Health.Maximum;
			}
			if (rounded)
			{
				num = (float)Math.Round((double)num);
			}
			valueStruct = new ValueStruct
			{
				Current = num,
				Maximum = num2
			};
		}
		else
		{
			valueStruct = this.Dictionary_0[bodyPart].Health.CurrentAndMaximum;
			if (rounded)
			{
				float current = valueStruct.Current;
				valueStruct.Current = ((valueStruct.Maximum / current < 2f) ? GClass869.Floor(current, 0) : GClass869.Ceil(current, 0));
			}
		}
		return valueStruct;
	}

	// Token: 0x0600C2B2 RID: 49842 RVA: 0x005448EC File Offset: 0x00542AEC
	public bool IsBodyPartBroken(EBodyPart bodyPart)
	{
		GClass3009<T>.Class2237 @class = new GClass3009<T>.Class2237();
		@class.bodyPart = bodyPart;
		return this.IReadOnlyList_0.Any(new Func<T, bool>(@class.method_0));
	}

	// Token: 0x0600C2B3 RID: 49843 RVA: 0x001F8E70 File Offset: 0x001F7070
	public bool IsBodyPartDestroyed(EBodyPart bodyPart)
	{
		return this.Dictionary_0[bodyPart].IsDestroyed;
	}

	// Token: 0x0600C2B4 RID: 49844 RVA: 0x00544920 File Offset: 0x00542B20
	public void GetBodyPartsInCriticalCondition(float threshold, out int all, out int vital)
	{
		all = 0;
		vital = 0;
		foreach (KeyValuePair<EBodyPart, GClass3009<T>.BodyPartState> keyValuePair in this.Dictionary_0)
		{
			EBodyPart key = keyValuePair.Key;
			if (keyValuePair.Value.Health.Normalized < threshold)
			{
				all++;
				if (key.IsVital())
				{
					vital++;
				}
			}
		}
	}

	// Token: 0x0600C2B5 RID: 49845 RVA: 0x001F8E83 File Offset: 0x001F7083
	public virtual void SetEncumbered(bool encumbered)
	{
	}

	// Token: 0x0600C2B6 RID: 49846 RVA: 0x001F8E85 File Offset: 0x001F7085
	public virtual void SetOverEncumbered(bool encumbered)
	{
	}

	// Token: 0x0600C2B7 RID: 49847 RVA: 0x001F8E87 File Offset: 0x001F7087
	public virtual void AddFatigue()
	{
	}

	// Token: 0x0600C2B8 RID: 49848 RVA: 0x001F8E89 File Offset: 0x001F7089
	public virtual void AddImmunityNotificationEffect()
	{
	}

	// Token: 0x0600C2B9 RID: 49849 RVA: 0x001F8E8B File Offset: 0x001F708B
	public TEffect FindExistingEffect<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect
	{
		return this.method_5<TEffect>(bodyPart).FirstOrDefault<TEffect>();
	}

	// Token: 0x0600C2BA RID: 49850 RVA: 0x005449A4 File Offset: 0x00542BA4
	public IEnumerable<U> method_5<U>(EBodyPart bodyPart = EBodyPart.Common) where U : IEffect
	{
		GClass3009<T>.Class2238<U> @class = new GClass3009<T>.Class2238<U>();
		@class.bodyPart = bodyPart;
		return this.IReadOnlyList_0.OfType<U>().Where(new Func<U, bool>(@class.method_0));
	}

	// Token: 0x0600C2BB RID: 49851 RVA: 0x001F8E99 File Offset: 0x001F7099
	public TEffect FindActiveEffect<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect
	{
		return this.FindActiveEffects<TEffect>(bodyPart).FirstOrDefault<TEffect>();
	}

	// Token: 0x0600C2BC RID: 49852 RVA: 0x005449DC File Offset: 0x00542BDC
	public IEnumerable<TEffect> FindActiveEffects<TEffect>(EBodyPart bodyPart = EBodyPart.Common) where TEffect : IEffect
	{
		GClass3009<T>.Class2239<TEffect> @class = new GClass3009<T>.Class2239<TEffect>();
		@class.bodyPart = bodyPart;
		return this.IReadOnlyList_0.OfType<TEffect>().Where(new Func<TEffect, bool>(@class.method_0));
	}

	// Token: 0x0600C2BD RID: 49853 RVA: 0x00544A14 File Offset: 0x00542C14
	public IEnumerable<IEffect> GetAllActiveEffects(EBodyPart bodyPart = EBodyPart.Common)
	{
		GClass3009<T>.Class2240 @class = new GClass3009<T>.Class2240();
		@class.bodyPart = bodyPart;
		return this.IReadOnlyList_0.OfType<IEffect>().Where(new Func<IEffect, bool>(@class.method_0));
	}

	// Token: 0x0600C2BE RID: 49854 RVA: 0x00544A4C File Offset: 0x00542C4C
	public IEnumerable<IEffect> GetAllEffects(EBodyPart bodyPart = EBodyPart.Common)
	{
		GClass3009<T>.Class2241 @class = new GClass3009<T>.Class2241();
		@class.bodyPart = bodyPart;
		return this.IReadOnlyList_0.OfType<IEffect>().Where(new Func<IEffect, bool>(@class.method_0));
	}

	// Token: 0x0600C2BF RID: 49855 RVA: 0x001F8EA7 File Offset: 0x001F70A7
	public IEnumerable<IEffect> GetAllEffects()
	{
		return this.IReadOnlyList_0.OfType<IEffect>();
	}

	// Token: 0x0600C2C0 RID: 49856 RVA: 0x00544A84 File Offset: 0x00542C84
	public IEnumerable<IEffect> GetAllResidualEffects(EBodyPart bodyPart = EBodyPart.Common)
	{
		GClass3009<T>.Class2242 @class = new GClass3009<T>.Class2242();
		@class.bodyPart = bodyPart;
		return this.IReadOnlyList_0.OfType<IEffect>().Where(new Func<IEffect, bool>(@class.method_0));
	}

	// Token: 0x17001EFF RID: 7935
	// (get) Token: 0x0600C2C1 RID: 49857 RVA: 0x00544ABC File Offset: 0x00542CBC
	public HealthEffects BodyPartEffects
	{
		get
		{
			this.Dictionary_2.Clear();
			foreach (EBodyPart key in GClass3058.AllBodyParts)
			{
				Dictionary<string, float> dictionary = new Dictionary<string, float>();
				foreach (T t in this.IReadOnlyList_0)
				{
					string name = t.GetType().Name;
					float a;
					if (dictionary.TryGetValue(name, out a))
					{
						dictionary[name] = Mathf.Max(a, t.WholeTime);
					}
					else
					{
						dictionary.Add(name, t.WholeTime);
					}
				}
				this.Dictionary_2.Add(key, dictionary);
			}
			return new HealthEffects
			{
				Effects = this.Dictionary_2,
				Energy = this.Energy.Current,
				Hydration = this.Hydration.Current
			};
		}
	}

	// Token: 0x0600C2C2 RID: 49858 RVA: 0x001F8EB4 File Offset: 0x001F70B4
	public bool IsItemForHealing(Item item)
	{
		return item is MedsItemClass || item is FoodDrinkItemClass;
	}

	// Token: 0x0600C2C3 RID: 49859
	public abstract bool ApplyItem(Item item, GStruct382<EBodyPart> bodyPart, float? amount = null);

	// Token: 0x0600C2C4 RID: 49860
	public abstract bool ApplyItem(Item item, EBodyPart bodyPart, float? amount = null);

	// Token: 0x0600C2C5 RID: 49861
	public abstract void CancelApplyingItem();

	// Token: 0x0600C2C6 RID: 49862
	public abstract void ManualEffectUpdate(T effect, float deltaTime);

	// Token: 0x0600C2C7 RID: 49863 RVA: 0x00544BE4 File Offset: 0x00542DE4
	public virtual void ManualUpdate(float deltaTime)
	{
		int count = this.IReadOnlyList_0.Count;
		if (count == 0)
		{
			return;
		}
		while (this.List_2.Count < count)
		{
			this.List_2.Add(default(T));
		}
		for (int i = 0; i < count; i++)
		{
			this.List_2[i] = this.IReadOnlyList_0[i];
		}
		int count2 = this.List_2.Count;
		for (int j = count; j < count2; j++)
		{
			this.List_2[j] = default(T);
		}
		for (int k = 0; k < count; k++)
		{
			T effect = this.List_2[k];
			if (effect.State != EEffectState.Removed && effect.State != EEffectState.None)
			{
				try
				{
					this.ManualEffectUpdate(effect, deltaTime);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		for (int l = 0; l < count; l++)
		{
			this.List_2[l] = default(T);
		}
	}

	// Token: 0x0600C2C8 RID: 49864 RVA: 0x001F8EC9 File Offset: 0x001F70C9
	public void method_6(IPlayerBuff buff, bool isUpdateCall = true)
	{
		Action<IPlayerBuff> action_ = this.Action_0;
		if (action_ != null)
		{
			action_(buff);
		}
		if (!isUpdateCall)
		{
			Action<IPlayerBuff> action_2 = this.Action_1;
			if (action_2 == null)
			{
				return;
			}
			action_2(buff);
		}
	}

	// Token: 0x0600C2C9 RID: 49865 RVA: 0x00544D00 File Offset: 0x00542F00
	public void PropagateAllEffects()
	{
		foreach (IEffect effect in this.GetAllActiveEffects(EBodyPart.Common))
		{
			effect.Propagate();
		}
	}

	// Token: 0x0600C2CA RID: 49866 RVA: 0x00544D4C File Offset: 0x00542F4C
	public virtual Profile.ProfileHealthClass Store(Profile.ProfileHealthClass health = null)
	{
		Profile.ProfileHealthClass profileHealthClass;
		if ((profileHealthClass = health) == null)
		{
			Profile.ProfileHealthClass profileHealthClass2 = new Profile.ProfileHealthClass();
			profileHealthClass2.BodyParts = GClass866<EBodyPart>.GetDictWith<Profile.ProfileHealthClass.ProfileBodyPartHealthClass>();
			profileHealthClass2.Energy = new Profile.ProfileHealthClass.ValueInfo
			{
				Current = this.HealthValue_0.Current,
				Minimum = this.HealthValue_0.Minimum,
				Maximum = this.HealthValue_0.Maximum
			};
			profileHealthClass2.Hydration = new Profile.ProfileHealthClass.ValueInfo
			{
				Current = this.HealthValue_1.Current,
				Minimum = this.HealthValue_1.Minimum,
				Maximum = this.HealthValue_1.Maximum
			};
			profileHealthClass2.Temperature = new Profile.ProfileHealthClass.ValueInfo
			{
				Current = this.HealthValue_2.Current,
				Minimum = this.HealthValue_2.Minimum,
				Maximum = this.HealthValue_2.Maximum
			};
			profileHealthClass = profileHealthClass2;
			profileHealthClass2.Poison = new Profile.ProfileHealthClass.ValueInfo
			{
				Current = this.HealthValue_3.Current,
				Minimum = this.HealthValue_3.Minimum,
				Maximum = this.HealthValue_3.Maximum
			};
		}
		health = profileHealthClass;
		foreach (KeyValuePair<EBodyPart, GClass3009<T>.BodyPartState> keyValuePair in this.Dictionary_0)
		{
			EBodyPart ebodyPart;
			GClass3009<T>.BodyPartState bodyPartState;
			keyValuePair.Deconstruct(out ebodyPart, out bodyPartState);
			EBodyPart key = ebodyPart;
			GClass3009<T>.BodyPartState bodyPartState2 = bodyPartState;
			Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass;
			if (!health.BodyParts.TryGetValue(key, out profileBodyPartHealthClass))
			{
				profileBodyPartHealthClass = new Profile.ProfileHealthClass.ProfileBodyPartHealthClass();
				health.BodyParts.Add(key, profileBodyPartHealthClass);
			}
			profileBodyPartHealthClass.Health = new Profile.ProfileHealthClass.ValueInfo
			{
				Current = bodyPartState2.Health.Current,
				Maximum = bodyPartState2.Health.Maximum
			};
			if (profileBodyPartHealthClass.Effects == null)
			{
				profileBodyPartHealthClass.Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>();
			}
			else
			{
				profileBodyPartHealthClass.Effects.Clear();
			}
		}
		return health;
	}

	// Token: 0x0600C2CB RID: 49867 RVA: 0x001F8EF1 File Offset: 0x001F70F1
	public virtual string[] ActiveBuffsNames()
	{
		return Array.Empty<string>();
	}

	// Token: 0x0600C2CC RID: 49868 RVA: 0x00544F3C File Offset: 0x0054313C
	public IResult HasPartsToApply(Item item)
	{
		IResult result = this.method_12(item);
		if (result.Failed)
		{
			return result;
		}
		HealthEffectsComponent itemComponent = item.GetItemComponent<HealthEffectsComponent>();
		if (item is DrugsItemClass || !string.IsNullOrEmpty((itemComponent != null) ? itemComponent.StimulatorBuffs : null))
		{
			return SuccessfulResult.New;
		}
		FoodDrinkComponent foodDrinkComponent;
		if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent))
		{
			if (foodDrinkComponent.HpPercent <= 0f)
			{
				return new FailedResult("Health/ItemResourceDepleted", 0);
			}
			return SuccessfulResult.New;
		}
		else
		{
			MedKitComponent itemComponent2 = item.GetItemComponent<MedKitComponent>();
			if (!this.method_8(itemComponent, itemComponent2, EBodyPart.Common))
			{
				return new FailedResult("Inventory/IncompatibleItem", 0);
			}
			return SuccessfulResult.New;
		}
	}

	// Token: 0x0600C2CD RID: 49869 RVA: 0x00544FD8 File Offset: 0x005431D8
	public virtual bool CanApplyItem(Item item, EBodyPart bodyPart)
	{
		EBodyPart? ebodyPart;
		return this.method_7(item, bodyPart, true, out ebodyPart);
	}

	// Token: 0x0600C2CE RID: 49870 RVA: 0x001F8EF8 File Offset: 0x001F70F8
	public virtual bool TryGetBodyPartToApply(Item item, EBodyPart bodyPart, out EBodyPart? damagedBodyPart)
	{
		return this.method_7(item, bodyPart, false, out damagedBodyPart);
	}

	// Token: 0x0600C2CF RID: 49871 RVA: 0x00544FF0 File Offset: 0x005431F0
	public GStruct382<EBodyPart> BodyPartsPriority(Item item, bool continuousHealEnabled)
	{
		MedKitComponent itemComponent = item.GetItemComponent<MedKitComponent>();
		HealthEffectsComponent itemComponent2 = item.GetItemComponent<HealthEffectsComponent>();
		bool flag;
		if (!(flag = (itemComponent != null && !itemComponent.BodyPartPriority.IsNullOrEmpty<EBodyPart>())) && !continuousHealEnabled)
		{
			return new GStruct382<EBodyPart>(EBodyPart.Common);
		}
		GStruct382<EBodyPart> result = default(GStruct382<EBodyPart>);
		foreach (EBodyPart item2 in this.method_10(itemComponent2, itemComponent))
		{
			result.Add(item2);
		}
		if (result.Length == 0)
		{
			return new GStruct382<EBodyPart>(EBodyPart.Common);
		}
		bool flag2 = item is MedKitItemClass;
		if (flag && !flag2)
		{
			if (!itemComponent.BodyPartPriority.Contains(result[0]))
			{
				return new GStruct382<EBodyPart>(EBodyPart.Common);
			}
			return new GStruct382<EBodyPart>(result[0]);
		}
		else
		{
			if (!continuousHealEnabled)
			{
				return new GStruct382<EBodyPart>(EBodyPart.Common);
			}
			if (!flag2)
			{
				return new GStruct382<EBodyPart>(EBodyPart.Common);
			}
			return result;
		}
	}

	// Token: 0x0600C2D0 RID: 49872 RVA: 0x005450E4 File Offset: 0x005432E4
	public bool method_7(Item item, EBodyPart bodyPart, bool fastSearch, out EBodyPart? damagedBodyPart)
	{
		if (this.method_12(item).Failed)
		{
			return GClass3009<T>.smethod_0(null, out damagedBodyPart);
		}
		FoodDrinkComponent foodDrinkComponent;
		if (item.TryGetItemComponent<FoodDrinkComponent>(out foodDrinkComponent) && foodDrinkComponent.HpPercent.Positive() && (bodyPart == EBodyPart.Common || bodyPart == EBodyPart.Head))
		{
			return GClass3009<T>.smethod_0(new EBodyPart?(EBodyPart.Head), out damagedBodyPart);
		}
		if (item is DrugsItemClass && bodyPart != EBodyPart.Common)
		{
			return GClass3009<T>.smethod_0(new EBodyPart?(bodyPart), out damagedBodyPart);
		}
		MedKitComponent itemComponent = item.GetItemComponent<MedKitComponent>();
		HealthEffectsComponent itemComponent2 = item.GetItemComponent<HealthEffectsComponent>();
		if (fastSearch)
		{
			damagedBodyPart = (this.method_8(itemComponent2, itemComponent, bodyPart) ? new EBodyPart?(bodyPart) : null);
		}
		else
		{
			damagedBodyPart = this.method_9(itemComponent2, itemComponent, bodyPart);
		}
		if (item is DrugsItemClass)
		{
			return GClass3009<T>.smethod_0(new EBodyPart?(damagedBodyPart.GetValueOrDefault()), out damagedBodyPart);
		}
		if (!string.IsNullOrEmpty((itemComponent2 != null) ? itemComponent2.StimulatorBuffs : null))
		{
			return GClass3009<T>.smethod_0(new EBodyPart?(EBodyPart.Head), out damagedBodyPart);
		}
		return damagedBodyPart != null;
	}

	// Token: 0x0600C2D1 RID: 49873 RVA: 0x005451E0 File Offset: 0x005433E0
	public bool method_8(HealthEffectsComponent healthEffects, MedKitComponent medKit, EBodyPart bodyPart)
	{
		GClass3009<T>.Class2243 @class = new GClass3009<T>.Class2243();
		@class.healthEffects = healthEffects;
		@class.medKit = medKit;
		if (bodyPart == EBodyPart.Common)
		{
			return this.List_0.Any(new Func<GClass3009<T>.Class2234, bool>(@class.method_0));
		}
		return this.Dictionary_1[bodyPart].CanApply(@class.healthEffects, @class.medKit);
	}

	// Token: 0x0600C2D2 RID: 49874 RVA: 0x0054523C File Offset: 0x0054343C
	public EBodyPart? method_9(HealthEffectsComponent healthEffects, MedKitComponent medKit, EBodyPart bodyPart)
	{
		foreach (GClass3009<T>.Class2234 @class in this.List_0)
		{
			if (bodyPart != EBodyPart.Common)
			{
				if (@class.BodyPart != bodyPart)
				{
					@class.ResetCache();
					continue;
				}
			}
			@class.UpdateCache(healthEffects, medKit);
		}
		this.List_0.Sort();
		IEnumerable<GClass3009<T>.Class2234> source;
		if (medKit != null)
		{
			source = this.method_11(this.List_0, medKit.BodyPartPriority);
		}
		else
		{
			IEnumerable<GClass3009<T>.Class2234> list_ = this.List_0;
			source = list_;
		}
		GClass3009<T>.Class2234 class2 = source.FirstOrDefault(new Func<GClass3009<T>.Class2234, bool>(GClass3009<T>.Class2236.class2236_0.method_0));
		if (class2 == null)
		{
			return null;
		}
		return new EBodyPart?(class2.BodyPart);
	}

	// Token: 0x0600C2D3 RID: 49875 RVA: 0x001F8F04 File Offset: 0x001F7104
	public IEnumerable<EBodyPart> method_10(HealthEffectsComponent healthEffects, [CanBeNull] MedKitComponent medKit)
	{
		GClass3009<T>.Class2245 @class = new GClass3009<T>.Class2245(-2);
		@class.gclass3009_0 = this;
		@class.healthEffectsComponent_1 = healthEffects;
		@class.medKitComponent_1 = medKit;
		return @class;
	}

	// Token: 0x0600C2D4 RID: 49876 RVA: 0x00545310 File Offset: 0x00543510
	public IEnumerable<GClass3009<T>.Class2234> method_11(IEnumerable<GClass3009<T>.Class2234> originList, EBodyPart[] priorityOrder)
	{
		GClass3009<T>.Class2244 @class = new GClass3009<T>.Class2244();
		@class.priorityOrder = priorityOrder;
		if (@class.priorityOrder.IsNullOrEmpty<EBodyPart>())
		{
			return originList;
		}
		@class.defaultPriority = @class.priorityOrder.Length;
		return originList.OrderBy(new Func<GClass3009<T>.Class2234, int>(@class.method_0)).ToList<GClass3009<T>.Class2234>();
	}

	// Token: 0x0600C2D5 RID: 49877 RVA: 0x00545360 File Offset: 0x00543560
	public IResult method_12(Item item)
	{
		if (!this.IsAlive)
		{
			return new FailedResult("Health/PlayerIsDead", 0);
		}
		if (this.FindExistingEffect<GInterface376>(EBodyPart.Common) != null || item.GetItemComponent<HealthEffectsComponent>() == null)
		{
			return new FailedResult("Inventory/IncompatibleItem", 0);
		}
		if (!this.InventoryController_0.HasAnyHandsAction())
		{
			return SuccessfulResult.New;
		}
		return new FailedResult("Inventory/PlayerIsBusy", 0);
	}

	// Token: 0x0600C2D6 RID: 49878 RVA: 0x001F8F22 File Offset: 0x001F7122
	public void DisableMetabolism()
	{
		if (this.Boolean_0)
		{
			return;
		}
		this.Boolean_0 = true;
	}

	// Token: 0x0600C2D7 RID: 49879 RVA: 0x005453C0 File Offset: 0x005435C0
	public GClass3009()
	{
	}

	// Token: 0x0600C2D8 RID: 49880 RVA: 0x001F8F34 File Offset: 0x001F7134
	[CompilerGenerated]
	public ref float method_13(float value)
	{
		if (value.Positive())
		{
			return ref this.Float_9;
		}
		return ref this.Float_10;
	}

	// Token: 0x0600C2D9 RID: 49881 RVA: 0x001F8F4B File Offset: 0x001F714B
	[CompilerGenerated]
	public static bool smethod_0(EBodyPart? part, out EBodyPart? result)
	{
		result = part;
		return result != null;
	}

	// Token: 0x040099F5 RID: 39413
	[NonSerialized]
	public const string String_0 = "Inventory/IncompatibleItem";

	// Token: 0x040099F6 RID: 39414
	[CompilerGenerated]
	[NonSerialized]
	public Action<IPlayerBuff> Action_0;

	// Token: 0x040099F7 RID: 39415
	[CompilerGenerated]
	[NonSerialized]
	public Action<IPlayerBuff> Action_1;

	// Token: 0x040099F8 RID: 39416
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x040099F9 RID: 39417
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x040099FA RID: 39418
	[CompilerGenerated]
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x040099FB RID: 39419
	[NonSerialized]
	public float Float_1;

	// Token: 0x040099FC RID: 39420
	[NonSerialized]
	public float Float_2;

	// Token: 0x040099FD RID: 39421
	[CompilerGenerated]
	[NonSerialized]
	public float Float_3;

	// Token: 0x040099FE RID: 39422
	[CompilerGenerated]
	[NonSerialized]
	public float Float_4;

	// Token: 0x040099FF RID: 39423
	[NonSerialized]
	public float Float_5 = 1f;

	// Token: 0x04009A00 RID: 39424
	[CompilerGenerated]
	[NonSerialized]
	public float Float_6;

	// Token: 0x04009A01 RID: 39425
	[CompilerGenerated]
	[NonSerialized]
	public int Int_0;

	// Token: 0x04009A02 RID: 39426
	[NonSerialized]
	public Action Action_2;

	// Token: 0x04009A03 RID: 39427
	[NonSerialized]
	public GClass835<PausedEffectsStruct> Gclass835_0 = new GClass835<PausedEffectsStruct>(5, new Func<PausedEffectsStruct>(GClass3009<T>.Class2236.class2236_0.method_1), null, null);

	// Token: 0x04009A04 RID: 39428
	[CompilerGenerated]
	[NonSerialized]
	public float Float_7;

	// Token: 0x04009A05 RID: 39429
	[CompilerGenerated]
	[NonSerialized]
	public float Float_8;

	// Token: 0x04009A06 RID: 39430
	[NonSerialized]
	public GClass3009<T>.HealControllerLogger HealControllerLogger_0 = new GClass3009<T>.HealControllerLogger();

	// Token: 0x04009A07 RID: 39431
	[NonSerialized]
	public HealthValue HealthValue_0;

	// Token: 0x04009A08 RID: 39432
	[NonSerialized]
	public HealthValue HealthValue_1;

	// Token: 0x04009A09 RID: 39433
	[NonSerialized]
	public HealthValue HealthValue_2;

	// Token: 0x04009A0A RID: 39434
	[NonSerialized]
	public HealthValue HealthValue_3;

	// Token: 0x04009A0B RID: 39435
	[NonSerialized]
	public InventoryController InventoryController_0;

	// Token: 0x04009A0C RID: 39436
	[NonSerialized]
	public SkillManager SkillManager_0;

	// Token: 0x04009A0D RID: 39437
	[NonSerialized]
	public float Float_9;

	// Token: 0x04009A0E RID: 39438
	[NonSerialized]
	public float Float_10;

	// Token: 0x04009A0F RID: 39439
	[NonSerialized]
	public Dictionary<EBodyPart, GClass3009<T>.BodyPartState> Dictionary_0_1 = GClass866<EBodyPart>.GetDictWith<GClass3009<T>.BodyPartState>();

	// Token: 0x04009A10 RID: 39440
	[NonSerialized]
	public Dictionary<EBodyPart, GClass3009<T>.Class2234> Dictionary_1 = GClass866<EBodyPart>.GetDictWith<GClass3009<T>.Class2234>();

	// Token: 0x04009A11 RID: 39441
	[NonSerialized]
	public Dictionary<EBodyPart, Dictionary<string, float>> Dictionary_2 = GClass866<EBodyPart>.GetDictWith<Dictionary<string, float>>();

	// Token: 0x04009A12 RID: 39442
	[NonSerialized]
	public List<GClass3009<T>.Class2234> List_0 = new List<GClass3009<T>.Class2234>(GClass866<EBodyPart>.Count);

	// Token: 0x04009A13 RID: 39443
	[NonSerialized]
	public List<T> List_1 = new List<T>();

	// Token: 0x04009A14 RID: 39444
	[NonSerialized]
	public List<T> List_2 = new List<T>(10);

	// Token: 0x0200301A RID: 12314
	public class BodyPartState
	{
		// Token: 0x040107B1 RID: 67505
		public bool IsDestroyed;

		// Token: 0x040107B2 RID: 67506
		public HealthValue Health;
	}

	// Token: 0x0200301B RID: 12315
	public class Class2234 : IComparable<GClass3009<T>.Class2234>
	{
		// Token: 0x170031B0 RID: 12720
		// (get) Token: 0x06013BC4 RID: 80836 RVA: 0x0024E42A File Offset: 0x0024C62A
		// (set) Token: 0x06013BC5 RID: 80837 RVA: 0x0024E432 File Offset: 0x0024C632
		public bool CanBeHealed { get; set; }

		// Token: 0x170031B1 RID: 12721
		// (get) Token: 0x06013BC6 RID: 80838 RVA: 0x0024E43B File Offset: 0x0024C63B
		public bool Boolean_0
		{
			get
			{
				return this.List_1.Any<EDamageEffectType>();
			}
		}

		// Token: 0x06013BC7 RID: 80839 RVA: 0x006DA224 File Offset: 0x006D8424
		public Class2234(EBodyPart bodyPart, GClass3009<T>.BodyPartState bodyState)
		{
			this.BodyPart = bodyPart;
			this.BodyPartState_0 = bodyState;
		}

		// Token: 0x06013BC8 RID: 80840 RVA: 0x0024E448 File Offset: 0x0024C648
		public void AddEffect(T effect)
		{
			this.List_0.Add(effect);
		}

		// Token: 0x06013BC9 RID: 80841 RVA: 0x0024E456 File Offset: 0x0024C656
		public void RemoveEffect(T effect)
		{
			this.List_0.Remove(effect);
		}

		// Token: 0x06013BCA RID: 80842 RVA: 0x006DA2AC File Offset: 0x006D84AC
		public bool CanApply(HealthEffectsComponent healthEffects, [CanBeNull] MedKitComponent medKit)
		{
			GClass3009<T>.Class2234.Struct885 @struct;
			@struct.healthEffects = healthEffects;
			@struct.medKit = medKit;
			if (!this.BodyPartState_0.IsDestroyed)
			{
				if (!this.BodyPartState_0.Health.AtMaximum && @struct.medKit != null && @struct.medKit.HpResourceRate.Positive() && @struct.medKit.HpResource.Positive())
				{
					return true;
				}
			}
			else if (this.BodyPart != EBodyPart.Chest && this.BodyPart != EBodyPart.Head && GClass3009<T>.Class2234.smethod_0(EDamageEffectType.DestroyedPart, ref @struct))
			{
				return true;
			}
			foreach (T t in this.List_0)
			{
				EDamageEffectType effectType;
				if (t.Active && GClass3058.TryGetDamageEffectType(t.Type, out effectType) && GClass3009<T>.Class2234.smethod_0(effectType, ref @struct))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06013BCB RID: 80843 RVA: 0x0024E465 File Offset: 0x0024C665
		public void ResetCache()
		{
			this.CanBeHealed = false;
			this.List_1.Clear();
		}

		// Token: 0x06013BCC RID: 80844 RVA: 0x006DA3AC File Offset: 0x006D85AC
		public void UpdateCache(HealthEffectsComponent healthEffects, [CanBeNull] MedKitComponent medKit)
		{
			GClass3009<T>.Class2234.Struct886 @struct;
			@struct.healthEffects = healthEffects;
			@struct.class2234_0 = this;
			this.ResetCache();
			foreach (T t in this.List_0)
			{
				EDamageEffectType effectType;
				if (t.Active && GClass3058.TryGetDamageEffectType(t.Type, out effectType))
				{
					this.method_0(effectType, ref @struct);
				}
			}
			if (this.BodyPartState_0.IsDestroyed && this.BodyPart != EBodyPart.Chest && this.BodyPart != EBodyPart.Head)
			{
				this.method_0(EDamageEffectType.DestroyedPart, ref @struct);
			}
			this.List_1.Sort();
			if (medKit == null)
			{
				this.CanBeHealed = this.Boolean_0;
				return;
			}
			bool flag = false;
			float num = medKit.HpResource;
			if (!this.BodyPartState_0.IsDestroyed && !this.BodyPartState_0.Health.AtMaximum && medKit.HpResourceRate.Positive() && num.Positive())
			{
				flag = true;
				num -= Mathf.Min(this.BodyPartState_0.Health.Maximum - this.BodyPartState_0.Health.Current, medKit.HpResourceRate);
			}
			int i = 0;
			while (i < this.List_1.Count)
			{
				int cost = this.Dictionary_0[this.List_1[i]].Cost;
				if (num < (float)cost)
				{
					this.List_1.RemoveAt(i);
				}
				else
				{
					num -= (float)cost;
					i++;
				}
			}
			this.CanBeHealed = (flag || this.Boolean_0);
		}

		// Token: 0x06013BCD RID: 80845 RVA: 0x006DA550 File Offset: 0x006D8750
		public int CompareTo(GClass3009<T>.Class2234 another)
		{
			if (this == another)
			{
				return 0;
			}
			if (another == null)
			{
				return 1;
			}
			if (this.CanBeHealed != another.CanBeHealed)
			{
				return -this.CanBeHealed.CompareTo(another.CanBeHealed);
			}
			bool boolean_ = this.Boolean_0;
			bool boolean_2 = another.Boolean_0;
			if (boolean_ != boolean_2)
			{
				return -boolean_.CompareTo(boolean_2);
			}
			if (boolean_)
			{
				int count = this.List_1.Count;
				int count2 = another.List_1.Count;
				int num = Math.Min(count, count2);
				for (int i = 0; i < num; i++)
				{
					int num2 = (int)this.List_1[i];
					EDamageEffectType value = another.List_1[i];
					int num3 = num2;
					int num4 = num3.CompareTo((int)value);
					if (num4 != 0)
					{
						return num4;
					}
				}
				if (count != count2)
				{
					return -count.CompareTo(count2);
				}
				if (this.BodyPartState_0.IsDestroyed != another.BodyPartState_0.IsDestroyed)
				{
					return this.BodyPartState_0.IsDestroyed.CompareTo(another.BodyPartState_0.IsDestroyed);
				}
			}
			float normalized = this.BodyPartState_0.Health.Normalized;
			float normalized2 = another.BodyPartState_0.Health.Normalized;
			if (Math.Abs(normalized - normalized2) >= 0.05f)
			{
				return normalized.CompareTo(normalized2);
			}
			return ((int)this.BodyPart).CompareTo((int)another.BodyPart);
		}

		// Token: 0x06013BCE RID: 80846 RVA: 0x006DA6AC File Offset: 0x006D88AC
		[CompilerGenerated]
		public static bool smethod_0(EDamageEffectType effectType, ref GClass3009<T>.Class2234.Struct885 struct885_0)
		{
			GClass1443 gclass;
			return struct885_0.healthEffects.DamageEffects.TryGetValue(effectType, out gclass) && (struct885_0.medKit == null || (float)gclass.Cost <= struct885_0.medKit.HpResource);
		}

		// Token: 0x06013BCF RID: 80847 RVA: 0x006DA6F4 File Offset: 0x006D88F4
		[CompilerGenerated]
		public void method_0(EDamageEffectType effectType, ref GClass3009<T>.Class2234.Struct886 struct886_0)
		{
			GClass1443 value;
			if (struct886_0.healthEffects.DamageEffects.TryGetValue(effectType, out value))
			{
				this.List_1.Add(effectType);
				this.Dictionary_0[effectType] = value;
			}
		}

		// Token: 0x040107B3 RID: 67507
		[NonSerialized]
		public const float Float_0 = 0.05f;

		// Token: 0x040107B4 RID: 67508
		public readonly EBodyPart BodyPart;

		// Token: 0x040107B5 RID: 67509
		[NonSerialized]
		public GClass3009<T>.BodyPartState BodyPartState_0;

		// Token: 0x040107B6 RID: 67510
		[NonSerialized]
		public List<T> List_0 = new List<T>();

		// Token: 0x040107B7 RID: 67511
		[NonSerialized]
		public List<EDamageEffectType> List_1 = new List<EDamageEffectType>();

		// Token: 0x040107B8 RID: 67512
		[NonSerialized]
		public Dictionary<EDamageEffectType, GClass1443> Dictionary_0 = GClass3058.DamageEffectTypes.ToDictionary(new Func<EDamageEffectType, EDamageEffectType>(GClass3009<T>.Class2234.Class2235.class2235_0.method_0), new Func<EDamageEffectType, GClass1443>(GClass3009<T>.Class2234.Class2235.class2235_0.method_1));

		// Token: 0x040107B9 RID: 67513
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;

		// Token: 0x02003A94 RID: 14996
		[CompilerGenerated]
		[Serializable]
		public class Class2235
		{
			// Token: 0x06016127 RID: 90407 RVA: 0x002694F5 File Offset: 0x002676F5
			public EDamageEffectType method_0(EDamageEffectType effectType)
			{
				return effectType;
			}

			// Token: 0x06016128 RID: 90408 RVA: 0x002694F8 File Offset: 0x002676F8
			public GClass1443 method_1(EDamageEffectType _)
			{
				return null;
			}

			// Token: 0x04012B90 RID: 76688
			public static readonly GClass3009<TEffectType>.Class2234.Class2235 class2235_0 = new GClass3009<TEffectType>.Class2234.Class2235();

			// Token: 0x04012B91 RID: 76689
			public static Func<EDamageEffectType, EDamageEffectType> func_0;

			// Token: 0x04012B92 RID: 76690
			public static Func<EDamageEffectType, GClass1443> func_1;
		}

		// Token: 0x02003A95 RID: 14997
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct885
		{
			// Token: 0x04012B93 RID: 76691
			public HealthEffectsComponent healthEffects;

			// Token: 0x04012B94 RID: 76692
			public MedKitComponent medKit;
		}

		// Token: 0x02003A96 RID: 14998
		[CompilerGenerated]
		[StructLayout(LayoutKind.Auto)]
		public struct Struct886
		{
			// Token: 0x04012B95 RID: 76693
			public HealthEffectsComponent healthEffects;

			// Token: 0x04012B96 RID: 76694
			public GClass3009<T>.Class2234 class2234_0;
		}
	}

	// Token: 0x0200301C RID: 12316
	public class HealControllerLogger : LoggerClass
	{
		// Token: 0x06013BD0 RID: 80848 RVA: 0x0024E479 File Offset: 0x0024C679
		public HealControllerLogger() : base("health-system", LoggerMode.Add, false)
		{
		}

		// Token: 0x06013BD1 RID: 80849 RVA: 0x0024E488 File Offset: 0x0024C688
		public void LogAddEffectToEffectsCollection(IEffect effect)
		{
			base.LogDebug("Add to effects collection '[{0}]'", new object[]
			{
				(effect != null) ? effect.ToString() : "NULL"
			});
		}

		// Token: 0x06013BD2 RID: 80850 RVA: 0x0024E4AE File Offset: 0x0024C6AE
		public void LogRemoveEffectFromEffectsCollection(IEffect effect)
		{
			base.LogDebug("Remove from effects collection'[{0}]'", new object[]
			{
				(effect != null) ? effect.ToString() : "NULL"
			});
		}

		// Token: 0x06013BD3 RID: 80851 RVA: 0x0024E4D4 File Offset: 0x0024C6D4
		public void LogEffectAdded(IEffect effect)
		{
			base.LogDebug("Effect::Added'[{0}]'", new object[]
			{
				(effect != null) ? effect.ToString() : "NULL"
			});
		}

		// Token: 0x06013BD4 RID: 80852 RVA: 0x0024E4FA File Offset: 0x0024C6FA
		public void LogActivateBuff(IPlayerBuff buff)
		{
			base.LogDebug("Activate buff {0}", new object[]
			{
				buff
			});
		}
	}

	// Token: 0x0200301D RID: 12317
	[CompilerGenerated]
	[Serializable]
	public class Class2236
	{
		// Token: 0x06013BD7 RID: 80855 RVA: 0x0024E525 File Offset: 0x0024C725
		public bool method_0(GClass3009<TEffectType>.Class2234 bodyPartHelper)
		{
			return bodyPartHelper.CanBeHealed;
		}

		// Token: 0x06013BD8 RID: 80856 RVA: 0x006DA730 File Offset: 0x006D8930
		public PausedEffectsStruct method_1()
		{
			return default(PausedEffectsStruct);
		}

		// Token: 0x040107BA RID: 67514
		public static readonly GClass3009<TEffectType>.Class2236 class2236_0 = new GClass3009<TEffectType>.Class2236();

		// Token: 0x040107BB RID: 67515
		public static Func<GClass3009<TEffectType>.Class2234, bool> func_0;

		// Token: 0x040107BC RID: 67516
		public static Func<PausedEffectsStruct> func_1;
	}

	// Token: 0x0200301E RID: 12318
	[CompilerGenerated]
	public class Class2237
	{
		// Token: 0x06013BDA RID: 80858 RVA: 0x0024E535 File Offset: 0x0024C735
		public bool method_0(T e)
		{
			return e is GInterface342 && e.BodyPart == this.bodyPart && e.Active;
		}

		// Token: 0x040107BD RID: 67517
		public EBodyPart bodyPart;
	}

	// Token: 0x0200301F RID: 12319
	[CompilerGenerated]
	public class Class2238<U> where U : IEffect
	{
		// Token: 0x06013BDC RID: 80860 RVA: 0x0024E570 File Offset: 0x0024C770
		public bool method_0(U e)
		{
			return e.FromBodyPart(this.bodyPart) && e.Existing;
		}

		// Token: 0x040107BE RID: 67518
		public EBodyPart bodyPart;
	}

	// Token: 0x02003020 RID: 12320
	[CompilerGenerated]
	public class Class2239<U> where U : IEffect
	{
		// Token: 0x06013BDE RID: 80862 RVA: 0x0024E59C File Offset: 0x0024C79C
		public bool method_0(U e)
		{
			return e.FromBodyPart(this.bodyPart) && e.Active;
		}

		// Token: 0x040107BF RID: 67519
		public EBodyPart bodyPart;
	}

	// Token: 0x02003021 RID: 12321
	[CompilerGenerated]
	public class Class2240
	{
		// Token: 0x06013BE0 RID: 80864 RVA: 0x0024E5C8 File Offset: 0x0024C7C8
		public bool method_0(IEffect e)
		{
			return e.FromBodyPart(this.bodyPart) && e.Active;
		}

		// Token: 0x040107C0 RID: 67520
		public EBodyPart bodyPart;
	}

	// Token: 0x02003022 RID: 12322
	[CompilerGenerated]
	public class Class2241
	{
		// Token: 0x06013BE2 RID: 80866 RVA: 0x0024E5E8 File Offset: 0x0024C7E8
		public bool method_0(IEffect e)
		{
			return e.FromBodyPart(this.bodyPart);
		}

		// Token: 0x040107C1 RID: 67521
		public EBodyPart bodyPart;
	}

	// Token: 0x02003023 RID: 12323
	[CompilerGenerated]
	public class Class2242
	{
		// Token: 0x06013BE4 RID: 80868 RVA: 0x0024E5FE File Offset: 0x0024C7FE
		public bool method_0(IEffect e)
		{
			return e.FromBodyPart(this.bodyPart) && e.Residual;
		}

		// Token: 0x040107C2 RID: 67522
		public EBodyPart bodyPart;
	}

	// Token: 0x02003024 RID: 12324
	[CompilerGenerated]
	public class Class2243
	{
		// Token: 0x06013BE6 RID: 80870 RVA: 0x0024E61E File Offset: 0x0024C81E
		public bool method_0(GClass3009<T>.Class2234 partHelper)
		{
			return partHelper.CanApply(this.healthEffects, this.medKit);
		}

		// Token: 0x040107C3 RID: 67523
		public HealthEffectsComponent healthEffects;

		// Token: 0x040107C4 RID: 67524
		public MedKitComponent medKit;
	}

	// Token: 0x02003025 RID: 12325
	[CompilerGenerated]
	public class Class2244
	{
		// Token: 0x06013BE8 RID: 80872 RVA: 0x006DA748 File Offset: 0x006D8948
		public int method_0(GClass3009<T>.Class2234 originObject)
		{
			int num = Array.IndexOf<EBodyPart>(this.priorityOrder, originObject.BodyPart);
			if (num < 0)
			{
				return this.defaultPriority;
			}
			return num;
		}

		// Token: 0x040107C5 RID: 67525
		public EBodyPart[] priorityOrder;

		// Token: 0x040107C6 RID: 67526
		public int defaultPriority;
	}
}
