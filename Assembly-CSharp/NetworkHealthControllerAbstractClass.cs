using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Comfort.Common;
using EFT;
using EFT.HealthSystem;
using EFT.InventoryLogic;
using UnityEngine;

// Token: 0x02001821 RID: 6177
public abstract class NetworkHealthControllerAbstractClass : GClass3009<NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass>
{
	// Token: 0x0600C2DA RID: 49882 RVA: 0x00545480 File Offset: 0x00543680
	public void HandleSyncPacket(NetworkHealthSyncPacketStruct packet)
	{
		try
		{
			switch (packet.SyncType)
			{
			case NetworkHealthSyncPacketStruct.ESyncType.AddEffect:
				this.method_14(packet.Data.AddEffect);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.RemoveEffect:
				this.method_15(packet.Data.RemoveEffect);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.EffectNextState:
				this.method_16(packet.Data.EffectNextState);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.EffectStateTime:
				this.method_17(packet.Data.EffectStateTime);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.EffectStrength:
				this.method_18(packet.Data.EffectStrength);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.EffectMedResource:
				this.method_19(packet.Data.EffectMedResource);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.EffectStimulatorBuff:
				this.method_20(packet.Data.EffectStimulatorBuff);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.IsAlive:
				this.method_22(packet.Data.IsAlive);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.BodyHealth:
				this.method_23(packet.Data.BodyHealth);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.Energy:
				this.method_24(packet.Data.Energy);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.Hydration:
				this.method_25(packet.Data.Hydration);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.Temperature:
				this.method_26(packet.Data.Temperature);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.DamageCoeff:
				this.method_28(packet.Data.DamageCoeff);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.ApplyDamage:
				this.method_30(packet.Data.ApplyDamage);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.DestroyedBodyPart:
				this.method_31(packet.Data.DestroyedBodyPart);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.HealthRates:
				this.method_32(packet.Data.HealthRates);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.HealerDone:
				this.method_33(packet.Data.HealerDone);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.BurnEyes:
				this.method_34(packet.Data.BurnEyes);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.Poison:
				this.method_27(packet.Data.Poison);
				break;
			case NetworkHealthSyncPacketStruct.ESyncType.StaminaCoeff:
				this.method_29(packet.Data.StaminaCoeff);
				break;
			default:
				throw new InvalidOperationException();
			}
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	// Token: 0x0600C2DB RID: 49883 RVA: 0x001F8F5A File Offset: 0x001F715A
	public void method_14(NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct data)
	{
		NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass.Create(this, data);
	}

	// Token: 0x0600C2DC RID: 49884 RVA: 0x005456B8 File Offset: 0x005438B8
	public void method_15(NetworkHealthSyncPacketStruct.GStruct399 data)
	{
		NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass = this.method_21(data.EffectId);
		if (networkBodyEffectsAbstractClass == null)
		{
			return;
		}
		networkBodyEffectsAbstractClass.NextState(0f, 0f);
	}

	// Token: 0x0600C2DD RID: 49885 RVA: 0x001F8F64 File Offset: 0x001F7164
	public void method_16(NetworkHealthSyncPacketStruct.GStruct400 data)
	{
		NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass = this.method_21(data.EffectId);
		if (networkBodyEffectsAbstractClass == null)
		{
			return;
		}
		networkBodyEffectsAbstractClass.NextState(0f, data.StateTime);
	}

	// Token: 0x0600C2DE RID: 49886 RVA: 0x001F8F87 File Offset: 0x001F7187
	public void method_17(NetworkHealthSyncPacketStruct.GStruct401 data)
	{
		NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass = this.method_21(data.EffectId);
		if (networkBodyEffectsAbstractClass == null)
		{
			return;
		}
		networkBodyEffectsAbstractClass.SetRemainingStateTime(data.RemainingStateTime);
	}

	// Token: 0x0600C2DF RID: 49887 RVA: 0x001F8FA5 File Offset: 0x001F71A5
	public void method_18(NetworkHealthSyncPacketStruct.GStruct402 data)
	{
		NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass = this.method_21(data.EffectId);
		if (networkBodyEffectsAbstractClass == null)
		{
			return;
		}
		networkBodyEffectsAbstractClass.SetStrength(data.Strength);
	}

	// Token: 0x0600C2E0 RID: 49888 RVA: 0x005456E8 File Offset: 0x005438E8
	public void method_19(NetworkHealthSyncPacketStruct.GStruct403 data)
	{
		NetworkHealthControllerAbstractClass.MedEffect medEffect = (NetworkHealthControllerAbstractClass.MedEffect)this.method_21(data.EffectId);
		if (medEffect != null)
		{
			medEffect.UpdateResource(data.Resource);
		}
	}

	// Token: 0x0600C2E1 RID: 49889 RVA: 0x00545718 File Offset: 0x00543918
	public void method_20(NetworkHealthSyncPacketStruct.GStruct404 data)
	{
		NetworkHealthControllerAbstractClass.Stimulator stimulator = (NetworkHealthControllerAbstractClass.Stimulator)this.method_21(data.EffectId);
		if (stimulator != null)
		{
			stimulator.SyncBuff(data.BuffIndex, data.BuffActivate, data.BuffValue, data.BuffDuration, data.BuffDelay);
		}
	}

	// Token: 0x0600C2E2 RID: 49890 RVA: 0x00545760 File Offset: 0x00543960
	public NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass method_21(int id)
	{
		foreach (NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass in base.IReadOnlyList_0)
		{
			if (networkBodyEffectsAbstractClass.Id == id)
			{
				return networkBodyEffectsAbstractClass;
			}
		}
		return null;
	}

	// Token: 0x0600C2E3 RID: 49891 RVA: 0x001F8FC3 File Offset: 0x001F71C3
	public void method_22(NetworkHealthSyncPacketStruct.GStruct405 data)
	{
		base.IsAlive = data.IsAlive;
		if (!base.IsAlive)
		{
			Action<EDamageType> action = this.action_18;
			if (action == null)
			{
				return;
			}
			action(data.DamageType);
		}
	}

	// Token: 0x0600C2E4 RID: 49892 RVA: 0x005457BC File Offset: 0x005439BC
	public void method_23(NetworkHealthSyncPacketStruct.GStruct406 data)
	{
		HealthValue health = base.Dictionary_0[data.BodyPart].Health;
		health.Current = data.Value;
		Action<EBodyPart, float, DamageInfoStruct> action = this.action_10;
		if (action == null)
		{
			return;
		}
		action(data.BodyPart, health.LastDiff, GClass3051.UndefinedDamage);
	}

	// Token: 0x0600C2E5 RID: 49893 RVA: 0x001F8FEF File Offset: 0x001F71EF
	public void method_24(NetworkHealthSyncPacketStruct.GStruct407 data)
	{
		this.HealthValue_0.Current = data.Value;
		Action<float> action = this.action_11;
		if (action == null)
		{
			return;
		}
		action(this.HealthValue_0.LastDiff);
	}

	// Token: 0x0600C2E6 RID: 49894 RVA: 0x001F901D File Offset: 0x001F721D
	public void method_25(NetworkHealthSyncPacketStruct.GStruct407 data)
	{
		this.HealthValue_1.Current = data.Value;
		Action<float> action = this.action_12;
		if (action == null)
		{
			return;
		}
		action(this.HealthValue_1.LastDiff);
	}

	// Token: 0x0600C2E7 RID: 49895 RVA: 0x001F904B File Offset: 0x001F724B
	public void method_26(NetworkHealthSyncPacketStruct.GStruct407 data)
	{
		this.HealthValue_2.Current = data.Value;
		Action<float> action = this.action_13;
		if (action == null)
		{
			return;
		}
		action(this.HealthValue_2.Current);
	}

	// Token: 0x0600C2E8 RID: 49896 RVA: 0x001F9079 File Offset: 0x001F7279
	public void method_27(NetworkHealthSyncPacketStruct.GStruct407 data)
	{
		this.HealthValue_3.Current = data.Value;
		Action<float> action = this.action_14;
		if (action == null)
		{
			return;
		}
		action(this.HealthValue_3.Current);
	}

	// Token: 0x0600C2E9 RID: 49897 RVA: 0x001F90A7 File Offset: 0x001F72A7
	public void method_28(NetworkHealthSyncPacketStruct.GStruct408 data)
	{
		base.DamageCoeff = data.DamageCoeff;
	}

	// Token: 0x0600C2EA RID: 49898 RVA: 0x001F90B5 File Offset: 0x001F72B5
	public void method_29(NetworkHealthSyncPacketStruct.GStruct409 data)
	{
		this.StaminaCoeff = data.StaminaCoeff;
	}

	// Token: 0x0600C2EB RID: 49899 RVA: 0x00545810 File Offset: 0x00543A10
	public void method_30(NetworkHealthSyncPacketStruct.GStruct410 data)
	{
		Action<EBodyPart, float, DamageInfoStruct> action = this.action_9;
		if (action == null)
		{
			return;
		}
		action(data.BodyPart, data.Damage, new DamageInfoStruct
		{
			DamageType = data.DamageType
		});
	}

	// Token: 0x0600C2EC RID: 49900 RVA: 0x00545850 File Offset: 0x00543A50
	public void method_31(NetworkHealthSyncPacketStruct.GStruct411 data)
	{
		base.Dictionary_0[data.BodyPart].IsDestroyed = data.IsDestroyed;
		if (data.IsDestroyed)
		{
			Action<EBodyPart, EDamageType> action = this.action_15;
			if (action == null)
			{
				return;
			}
			action(data.BodyPart, data.DamageType);
			return;
		}
		else
		{
			ValueStruct currentAndMaximum = base.Dictionary_0[data.BodyPart].Health.CurrentAndMaximum;
			base.Dictionary_0[data.BodyPart].Health = new HealthValue(base.Dictionary_0[data.BodyPart].Health.Current, data.HealthMaximum, 0f);
			Action<EBodyPart, ValueStruct> action2 = this.action_16;
			if (action2 == null)
			{
				return;
			}
			action2(data.BodyPart, currentAndMaximum);
			return;
		}
	}

	// Token: 0x0600C2ED RID: 49901 RVA: 0x00545914 File Offset: 0x00543B14
	public void method_32(NetworkHealthSyncPacketStruct.GStruct412 data)
	{
		this.Float_9 = data.HealRate;
		this.Float_10 = data.DamageRate;
		base.DamageMultiplier = data.DamageMultiplier;
		base.EnergyRate = data.Energy;
		base.HydrationRate = data.Hydration;
		base.TemperatureRate = data.Temperature;
	}

	// Token: 0x0600C2EE RID: 49902 RVA: 0x0054596C File Offset: 0x00543B6C
	public void method_33(NetworkHealthSyncPacketStruct.GStruct413 data)
	{
		NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass obj = (data.EffectId != -1) ? this.method_21(data.EffectId) : null;
		Action<IEffect> action = this.action_17;
		if (action == null)
		{
			return;
		}
		action(obj);
	}

	// Token: 0x0600C2EF RID: 49903 RVA: 0x001F90C3 File Offset: 0x001F72C3
	public void method_34(NetworkHealthSyncPacketStruct.GStruct414 data)
	{
		Action<Vector3, float, float> action = this.action_19;
		if (action == null)
		{
			return;
		}
		action(data.Position, data.DistanceStrength, data.NormalTime);
	}

	// Token: 0x0600C2F0 RID: 49904 RVA: 0x005459A4 File Offset: 0x00543BA4
	public NetworkHealthControllerAbstractClass(byte[] serializedState, InventoryController inventory, SkillManager skills)
	{
		this.InventoryController_0 = inventory;
		this.SkillManager_0 = skills;
		if (serializedState == null)
		{
			base.IsAlive = false;
			Dictionary<EHealthFactorType, BackendConfigSettingsClass.GClass1728.HealthFactorData> healthFactorsSettings = Singleton<BackendConfigSettingsClass>.Instance.Health.ProfileHealthSettings.HealthFactorsSettings;
			this.HealthValue_0 = healthFactorsSettings[EHealthFactorType.Energy].HealthValue;
			this.HealthValue_1 = healthFactorsSettings[EHealthFactorType.Hydration].HealthValue;
			this.HealthValue_2 = healthFactorsSettings[EHealthFactorType.Temperature].HealthValue;
			this.HealthValue_3 = healthFactorsSettings[EHealthFactorType.Poisoning].HealthValue;
			foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
			{
				base.method_2(bodyPart, new GClass3009<NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass>.BodyPartState
				{
					Health = new HealthValue(0f, 100f, 0f)
				});
			}
			return;
		}
		base.IsAlive = true;
		using (MemoryStream memoryStream = new MemoryStream(serializedState))
		{
			using (BinaryReader binaryReader = new BinaryReader(memoryStream))
			{
				this.HealthValue_0 = new HealthValue(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				this.HealthValue_1 = new HealthValue(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				this.HealthValue_2 = new HealthValue(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				this.HealthValue_3 = new HealthValue(binaryReader.ReadSingle(), binaryReader.ReadSingle(), binaryReader.ReadSingle());
				this.Float_9 = binaryReader.ReadSingle();
				this.Float_10 = binaryReader.ReadSingle();
				base.DamageMultiplier = binaryReader.ReadSingle();
				base.EnergyRate = binaryReader.ReadSingle();
				base.HydrationRate = binaryReader.ReadSingle();
				base.TemperatureRate = binaryReader.ReadSingle();
				base.DamageCoeff = binaryReader.ReadSingle();
				this.StaminaCoeff = binaryReader.ReadSingle();
				foreach (EBodyPart bodyPart2 in GClass3058.RealBodyParts)
				{
					base.method_2(bodyPart2, new GClass3009<NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass>.BodyPartState
					{
						IsDestroyed = binaryReader.ReadBoolean(),
						Health = new HealthValue(binaryReader.ReadSingle(), binaryReader.ReadSingle(), 0f)
					});
				}
				int num = (int)binaryReader.ReadInt16();
				for (int i = 0; i < num; i++)
				{
					try
					{
						NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass.Create(this, binaryReader);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
				binaryReader.ReadByte();
			}
		}
	}

	// Token: 0x17001F00 RID: 7936
	// (get) Token: 0x0600C2F1 RID: 49905
	public abstract Player Player { get; }

	// Token: 0x14000324 RID: 804
	// (add) Token: 0x0600C2F2 RID: 49906 RVA: 0x00545CA8 File Offset: 0x00543EA8
	// (remove) Token: 0x0600C2F3 RID: 49907 RVA: 0x00545CE0 File Offset: 0x00543EE0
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

	// Token: 0x14000325 RID: 805
	// (add) Token: 0x0600C2F4 RID: 49908 RVA: 0x00545D18 File Offset: 0x00543F18
	// (remove) Token: 0x0600C2F5 RID: 49909 RVA: 0x00545D50 File Offset: 0x00543F50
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

	// Token: 0x14000326 RID: 806
	// (add) Token: 0x0600C2F6 RID: 49910 RVA: 0x00545D88 File Offset: 0x00543F88
	// (remove) Token: 0x0600C2F7 RID: 49911 RVA: 0x00545DC0 File Offset: 0x00543FC0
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

	// Token: 0x14000327 RID: 807
	// (add) Token: 0x0600C2F8 RID: 49912 RVA: 0x00545DF8 File Offset: 0x00543FF8
	// (remove) Token: 0x0600C2F9 RID: 49913 RVA: 0x00545E30 File Offset: 0x00544030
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

	// Token: 0x14000328 RID: 808
	// (add) Token: 0x0600C2FA RID: 49914 RVA: 0x00545E68 File Offset: 0x00544068
	// (remove) Token: 0x0600C2FB RID: 49915 RVA: 0x00545EA0 File Offset: 0x005440A0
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

	// Token: 0x14000329 RID: 809
	// (add) Token: 0x0600C2FC RID: 49916 RVA: 0x00545ED8 File Offset: 0x005440D8
	// (remove) Token: 0x0600C2FD RID: 49917 RVA: 0x00545F10 File Offset: 0x00544110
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

	// Token: 0x1400032A RID: 810
	// (add) Token: 0x0600C2FE RID: 49918 RVA: 0x00545F48 File Offset: 0x00544148
	// (remove) Token: 0x0600C2FF RID: 49919 RVA: 0x00545F80 File Offset: 0x00544180
	public sealed override event Action<EBodyPart, float, DamageInfoStruct> ApplyDamageEvent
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

	// Token: 0x1400032B RID: 811
	// (add) Token: 0x0600C300 RID: 49920 RVA: 0x00545FB8 File Offset: 0x005441B8
	// (remove) Token: 0x0600C301 RID: 49921 RVA: 0x00545FF0 File Offset: 0x005441F0
	public sealed override event Action<EBodyPart, float, DamageInfoStruct> HealthChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_10;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, float, DamageInfoStruct> action = this.action_10;
			Action<EBodyPart, float, DamageInfoStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, float, DamageInfoStruct> value2 = (Action<EBodyPart, float, DamageInfoStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, float, DamageInfoStruct>>(ref this.action_10, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x1400032C RID: 812
	// (add) Token: 0x0600C302 RID: 49922 RVA: 0x00546028 File Offset: 0x00544228
	// (remove) Token: 0x0600C303 RID: 49923 RVA: 0x00546060 File Offset: 0x00544260
	public sealed override event Action<float> EnergyChangedEvent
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

	// Token: 0x1400032D RID: 813
	// (add) Token: 0x0600C304 RID: 49924 RVA: 0x00546098 File Offset: 0x00544298
	// (remove) Token: 0x0600C305 RID: 49925 RVA: 0x005460D0 File Offset: 0x005442D0
	public sealed override event Action<float> HydrationChangedEvent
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

	// Token: 0x1400032E RID: 814
	// (add) Token: 0x0600C306 RID: 49926 RVA: 0x00546108 File Offset: 0x00544308
	// (remove) Token: 0x0600C307 RID: 49927 RVA: 0x00546140 File Offset: 0x00544340
	public sealed override event Action<float> TemperatureChangedEvent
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

	// Token: 0x1400032F RID: 815
	// (add) Token: 0x0600C308 RID: 49928 RVA: 0x00546178 File Offset: 0x00544378
	// (remove) Token: 0x0600C309 RID: 49929 RVA: 0x005461B0 File Offset: 0x005443B0
	public sealed override event Action<float> PoisonChangedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = this.action_14;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_14, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = this.action_14;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<float>>(ref this.action_14, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000330 RID: 816
	// (add) Token: 0x0600C30A RID: 49930 RVA: 0x005461E8 File Offset: 0x005443E8
	// (remove) Token: 0x0600C30B RID: 49931 RVA: 0x00546220 File Offset: 0x00544420
	public sealed override event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, EDamageType> action = this.action_15;
			Action<EBodyPart, EDamageType> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, EDamageType> value2 = (Action<EBodyPart, EDamageType>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, EDamageType>>(ref this.action_15, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, EDamageType> action = this.action_15;
			Action<EBodyPart, EDamageType> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, EDamageType> value2 = (Action<EBodyPart, EDamageType>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, EDamageType>>(ref this.action_15, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000331 RID: 817
	// (add) Token: 0x0600C30C RID: 49932 RVA: 0x00546258 File Offset: 0x00544458
	// (remove) Token: 0x0600C30D RID: 49933 RVA: 0x00546290 File Offset: 0x00544490
	public sealed override event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent
	{
		[CompilerGenerated]
		add
		{
			Action<EBodyPart, ValueStruct> action = this.action_16;
			Action<EBodyPart, ValueStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, ValueStruct> value2 = (Action<EBodyPart, ValueStruct>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, ValueStruct>>(ref this.action_16, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<EBodyPart, ValueStruct> action = this.action_16;
			Action<EBodyPart, ValueStruct> action2;
			do
			{
				action2 = action;
				Action<EBodyPart, ValueStruct> value2 = (Action<EBodyPart, ValueStruct>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<EBodyPart, ValueStruct>>(ref this.action_16, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000332 RID: 818
	// (add) Token: 0x0600C30E RID: 49934 RVA: 0x005462C8 File Offset: 0x005444C8
	// (remove) Token: 0x0600C30F RID: 49935 RVA: 0x00546300 File Offset: 0x00544500
	public sealed override event Action<IEffect> HealerDoneEvent
	{
		[CompilerGenerated]
		add
		{
			Action<IEffect> action = this.action_17;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IEffect> action = this.action_17;
			Action<IEffect> action2;
			do
			{
				action2 = action;
				Action<IEffect> value2 = (Action<IEffect>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action<IEffect>>(ref this.action_17, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x14000333 RID: 819
	// (add) Token: 0x0600C310 RID: 49936 RVA: 0x00546338 File Offset: 0x00544538
	// (remove) Token: 0x0600C311 RID: 49937 RVA: 0x00546370 File Offset: 0x00544570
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

	// Token: 0x14000334 RID: 820
	// (add) Token: 0x0600C312 RID: 49938 RVA: 0x005463A8 File Offset: 0x005445A8
	// (remove) Token: 0x0600C313 RID: 49939 RVA: 0x005463E0 File Offset: 0x005445E0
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

	// Token: 0x0600C314 RID: 49940 RVA: 0x001F90E7 File Offset: 0x001F72E7
	public override void ManualEffectUpdate(NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass effect, float deltaTime)
	{
		effect.ManualUpdate(deltaTime);
	}

	// Token: 0x04009A15 RID: 39445
	[CompilerGenerated]
	private Action<IEffect> action_3;

	// Token: 0x04009A16 RID: 39446
	[CompilerGenerated]
	private Action<IEffect> action_4;

	// Token: 0x04009A17 RID: 39447
	[CompilerGenerated]
	private Action<IEffect> action_5;

	// Token: 0x04009A18 RID: 39448
	[CompilerGenerated]
	private Action<IEffect> action_6;

	// Token: 0x04009A19 RID: 39449
	[CompilerGenerated]
	private Action<IEffect> action_7;

	// Token: 0x04009A1A RID: 39450
	[CompilerGenerated]
	private Action<IEffect> action_8;

	// Token: 0x04009A1B RID: 39451
	[CompilerGenerated]
	private Action<EBodyPart, float, DamageInfoStruct> action_9;

	// Token: 0x04009A1C RID: 39452
	[CompilerGenerated]
	private Action<EBodyPart, float, DamageInfoStruct> action_10;

	// Token: 0x04009A1D RID: 39453
	[CompilerGenerated]
	private Action<float> action_11;

	// Token: 0x04009A1E RID: 39454
	[CompilerGenerated]
	private Action<float> action_12;

	// Token: 0x04009A1F RID: 39455
	[CompilerGenerated]
	private Action<float> action_13;

	// Token: 0x04009A20 RID: 39456
	[CompilerGenerated]
	private Action<float> action_14;

	// Token: 0x04009A21 RID: 39457
	[CompilerGenerated]
	private Action<EBodyPart, EDamageType> action_15;

	// Token: 0x04009A22 RID: 39458
	[CompilerGenerated]
	private Action<EBodyPart, ValueStruct> action_16;

	// Token: 0x04009A23 RID: 39459
	[CompilerGenerated]
	private Action<IEffect> action_17;

	// Token: 0x04009A24 RID: 39460
	[CompilerGenerated]
	private Action<EDamageType> action_18;

	// Token: 0x04009A25 RID: 39461
	[CompilerGenerated]
	private Action<Vector3, float, float> action_19;

	// Token: 0x02003027 RID: 12327
	protected class Berserk : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface350, IEffect, GInterface334
	{
	}

	// Token: 0x02003028 RID: 12328
	protected class HeavyBleeding : NetworkHealthControllerAbstractClass.Bleeding, GInterface340, GInterface341, GInterface333, GInterface326, IEffect, GInterface327
	{
	}

	// Token: 0x02003029 RID: 12329
	protected class LightBleeding : NetworkHealthControllerAbstractClass.Bleeding, GInterface339, GInterface341, GInterface333, GInterface326, IEffect, GInterface327
	{
	}

	// Token: 0x0200302A RID: 12330
	public abstract class Bleeding : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass
	{
		// Token: 0x170031B4 RID: 12724
		// (get) Token: 0x06013BF5 RID: 80885 RVA: 0x0024E6AC File Offset: 0x0024C8AC
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170031B5 RID: 12725
		// (get) Token: 0x06013BF6 RID: 80886 RVA: 0x0024E6B3 File Offset: 0x0024C8B3
		public float RemovePrice
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x06013BF7 RID: 80887 RVA: 0x0024E6BA File Offset: 0x0024C8BA
		public Bleeding()
		{
		}
	}

	// Token: 0x0200302B RID: 12331
	protected class BodyTemperature : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface351, IEffect, GInterface334
	{
	}

	// Token: 0x0200302C RID: 12332
	protected class ChronicStaminaFatigue : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface366, IEffect, GInterface329
	{
		// Token: 0x170031B6 RID: 12726
		// (get) Token: 0x06013BF9 RID: 80889 RVA: 0x0024E6CA File Offset: 0x0024C8CA
		public override GClass3056[] DisplayableVariations
		{
			get
			{
				return this.CustomVariation(this, true);
			}
		}

		// Token: 0x170031B7 RID: 12727
		// (get) Token: 0x06013BFA RID: 80890 RVA: 0x0024E6D4 File Offset: 0x0024C8D4
		public float Single_1
		{
			get
			{
				return base.GClass3019_0.ChronicStaminaFatigue.EnergyRate + base.Strength * base.GClass3019_0.ChronicStaminaFatigue.EnergyRatePerStack;
			}
		}

		// Token: 0x06013BFB RID: 80891 RVA: 0x0024E6FE File Offset: 0x0024C8FE
		public GClass3056[] CustomVariation(IEffect effect, bool exactTime)
		{
			this.Gclass3056_0 = new GClass3056(effect, exactTime, this.method_2());
			return new GClass3056[]
			{
				this.Gclass3056_0
			};
		}

		// Token: 0x06013BFC RID: 80892 RVA: 0x006DA95C File Offset: 0x006D8B5C
		public List<GClass3054> method_2()
		{
			this.List_0.Clear();
			this.List_0.Add(new GClass3055(GClass3058.EffectName(this), new Func<float>(this.method_4), this.OverallDuration));
			this.List_0.Add(new GClass3054(this.method_3()));
			return this.List_0;
		}

		// Token: 0x06013BFD RID: 80893 RVA: 0x006DA9B8 File Offset: 0x006D8BB8
		public string method_3()
		{
			return string.Format("EnergyExpensesUp {0}".Localized(null), string.Format(KeyComponent.RedColorFormat, (this.Single_1 * 60f).ToString("F2")));
		}

		// Token: 0x06013BFE RID: 80894 RVA: 0x0024E722 File Offset: 0x0024C922
		public override void SetStrength(float strength)
		{
			base.SetStrength(strength);
		}

		// Token: 0x06013C00 RID: 80896 RVA: 0x0024E73E File Offset: 0x0024C93E
		[CompilerGenerated]
		public float method_4()
		{
			return base.WholeTime;
		}

		// Token: 0x040107D0 RID: 67536
		[NonSerialized]
		public GClass3056 Gclass3056_0;

		// Token: 0x040107D1 RID: 67537
		[NonSerialized]
		public List<GClass3054> List_0 = new List<GClass3054>();
	}

	// Token: 0x0200302D RID: 12333
	protected class Contusion : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface352, IEffect, GInterface331
	{
	}

	// Token: 0x0200302E RID: 12334
	protected class DamageModifier : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface373, IEffect
	{
	}

	// Token: 0x0200302F RID: 12335
	protected class Dehydration : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface343, IEffect, GInterface333
	{
	}

	// Token: 0x02003030 RID: 12336
	protected class Disorientation : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface353, IEffect
	{
	}

	// Token: 0x02003031 RID: 12337
	protected class Encumbered : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface364, IEffect, GInterface329
	{
		// Token: 0x170031B8 RID: 12728
		// (get) Token: 0x06013C05 RID: 80901 RVA: 0x0024E766 File Offset: 0x0024C966
		public override GClass3056[] DisplayableVariations
		{
			get
			{
				return this.method_2(this, true);
			}
		}

		// Token: 0x06013C06 RID: 80902 RVA: 0x006DA9F8 File Offset: 0x006D8BF8
		public GClass3056[] method_2(IEffect effect, bool exactTime)
		{
			Action action_ = this.Action_0;
			if (action_ != null)
			{
				action_();
			}
			base.HealthController.Player.Physical.WeightRelatedValuesUpdated += this.method_3;
			this.Action_0 = new Action(this.method_4);
			this.UpdateDebuffs();
			this.Gclass3056_0 = new GClass3056(effect, exactTime, this.List_0);
			return new GClass3056[]
			{
				this.Gclass3056_0
			};
		}

		// Token: 0x06013C07 RID: 80903 RVA: 0x006DAA74 File Offset: 0x006D8C74
		public virtual void UpdateDebuffs()
		{
			this.List_0.Clear();
			float num = base.HealthController.Player.InventoryController.Inventory.TotalWeight;
			this.List_0.Add(new GClass3054(string.Format(KeyComponent.WhiteColorFormat, "OVERWEIGHT_EFFECT_OVERWEIGHT {0}".Localized(null))));
			if (num > base.HealthController.Player.Physical.BaseOverweightLimits.x)
			{
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_NOISE".Localized(null)));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_JUMP".Localized(null)));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_STAMINA".Localized(null)));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_FALL".Localized(null)));
			}
			if (num > base.HealthController.Player.Physical.SprintOverweightLimits.x || num > base.HealthController.Player.Physical.WalkSpeedOverweightLimits.x)
			{
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_MS".Localized(null)));
			}
			if (num > base.HealthController.Player.Physical.WalkOverweightLimits.x)
			{
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_WALK".Localized(null)));
			}
		}

		// Token: 0x06013C08 RID: 80904 RVA: 0x0024E770 File Offset: 0x0024C970
		public override void Removed()
		{
			Action action_ = this.Action_0;
			if (action_ != null)
			{
				action_();
			}
			base.Removed();
		}

		// Token: 0x06013C09 RID: 80905 RVA: 0x0024E789 File Offset: 0x0024C989
		public void method_3()
		{
			if (this.Gclass3056_0 != null)
			{
				this.UpdateDebuffs();
				this.Gclass3056_0.InvokeInternalBuffChange();
			}
		}

		// Token: 0x06013C0B RID: 80907 RVA: 0x0024E7B7 File Offset: 0x0024C9B7
		[CompilerGenerated]
		public void method_4()
		{
			base.HealthController.Player.Physical.WeightRelatedValuesUpdated -= this.method_3;
			this.Action_0 = null;
		}

		// Token: 0x040107D2 RID: 67538
		[NonSerialized]
		public List<GClass3054> List_0 = new List<GClass3054>();

		// Token: 0x040107D3 RID: 67539
		[NonSerialized]
		public Action Action_0;

		// Token: 0x040107D4 RID: 67540
		[NonSerialized]
		public GClass3056 Gclass3056_0;
	}

	// Token: 0x02003032 RID: 12338
	protected class Endurance : NetworkHealthControllerAbstractClass.Effect<GStruct392>, GInterface375, IEffect
	{
		// Token: 0x170031B9 RID: 12729
		// (get) Token: 0x06013C0C RID: 80908 RVA: 0x0024E7E1 File Offset: 0x0024C9E1
		public bool Absolute
		{
			get
			{
				return this.Store.Absolute;
			}
		}

		// Token: 0x06013C0D RID: 80909 RVA: 0x0024E7EE File Offset: 0x0024C9EE
		public override void Deserialize(BinaryReader reader)
		{
			this.Store.Absolute = reader.ReadBoolean();
		}

		// Token: 0x06013C0E RID: 80910 RVA: 0x0024E801 File Offset: 0x0024CA01
		public override void Started()
		{
			base.Started();
			base.HealthController.method_4();
		}

		// Token: 0x06013C0F RID: 80911 RVA: 0x0024E814 File Offset: 0x0024CA14
		public override void Residue()
		{
			base.Residue();
			base.HealthController.method_4();
		}
	}

	// Token: 0x02003033 RID: 12339
	protected class Exhaustion : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface344, IEffect, GInterface333
	{
	}

	// Token: 0x02003034 RID: 12340
	protected class Existence : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface348, IEffect, GInterface334
	{
	}

	// Token: 0x02003035 RID: 12341
	protected class Flash : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface354, IEffect
	{
	}

	// Token: 0x02003036 RID: 12342
	protected class Fracture : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface342, GInterface333, GInterface326, IEffect, GInterface327
	{
		// Token: 0x170031BA RID: 12730
		// (get) Token: 0x06013C14 RID: 80916 RVA: 0x0024E847 File Offset: 0x0024CA47
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170031BB RID: 12731
		// (get) Token: 0x06013C15 RID: 80917 RVA: 0x0024E84E File Offset: 0x0024CA4E
		public float RemovePrice
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}

	// Token: 0x02003037 RID: 12343
	protected class Frostbite : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface372, IEffect, GInterface329
	{
	}

	// Token: 0x02003038 RID: 12344
	protected class FullHealthRegenerationEffect : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface338, IEffect, GInterface333
	{
	}

	// Token: 0x02003039 RID: 12345
	protected class HalloweenBuff : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface368, IEffect
	{
	}

	// Token: 0x0200303A RID: 12346
	protected class HealthBoost : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface374, IEffect
	{
		// Token: 0x170031BC RID: 12732
		// (get) Token: 0x06013C1A RID: 80922 RVA: 0x0024E875 File Offset: 0x0024CA75
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}

	// Token: 0x0200303B RID: 12347
	protected class ImmunityPreventedNegativeEffect : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface367, IEffect, GInterface329
	{
	}

	// Token: 0x0200303C RID: 12348
	protected class Intoxication : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface346, GInterface333, GInterface335, GInterface326, IEffect, GInterface327
	{
		// Token: 0x170031BD RID: 12733
		// (get) Token: 0x06013C1D RID: 80925 RVA: 0x0024E88C File Offset: 0x0024CA8C
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170031BE RID: 12734
		// (get) Token: 0x06013C1E RID: 80926 RVA: 0x0024E893 File Offset: 0x0024CA93
		public float RemovePrice
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}

	// Token: 0x0200303D RID: 12349
	protected class LethalIntoxication : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface347, GInterface333, GInterface326, IEffect, GInterface327, GInterface329
	{
		// Token: 0x170031BF RID: 12735
		// (get) Token: 0x06013C20 RID: 80928 RVA: 0x0024E8A2 File Offset: 0x0024CAA2
		public override bool Critical
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170031C0 RID: 12736
		// (get) Token: 0x06013C21 RID: 80929 RVA: 0x0024E8A5 File Offset: 0x0024CAA5
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170031C1 RID: 12737
		// (get) Token: 0x06013C22 RID: 80930 RVA: 0x0024E8AC File Offset: 0x0024CAAC
		public float RemovePrice
		{
			get
			{
				throw new NotImplementedException();
			}
		}
	}

	// Token: 0x0200303E RID: 12350
	protected class LowEdgeHealth : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface356, IEffect
	{
	}

	// Token: 0x0200303F RID: 12351
	protected class MedEffect : NetworkHealthControllerAbstractClass.Effect<GStruct393>, GInterface376, IEffect, GInterface330, GInterface331, GInterface334
	{
		// Token: 0x170031C2 RID: 12738
		// (get) Token: 0x06013C25 RID: 80933 RVA: 0x0024E8C3 File Offset: 0x0024CAC3
		// (set) Token: 0x06013C26 RID: 80934 RVA: 0x0024E8CB File Offset: 0x0024CACB
		public Item MedItem { get; set; }

		// Token: 0x170031C3 RID: 12739
		// (get) Token: 0x06013C27 RID: 80935 RVA: 0x0024E8D4 File Offset: 0x0024CAD4
		public float Amount
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x170031C4 RID: 12740
		// (get) Token: 0x06013C28 RID: 80936 RVA: 0x0024E8DB File Offset: 0x0024CADB
		public bool NoMove
		{
			get
			{
				return this.method_3();
			}
		}

		// Token: 0x06013C29 RID: 80937 RVA: 0x0024E8E3 File Offset: 0x0024CAE3
		public override void Deserialize(BinaryReader reader)
		{
			this.Store.ItemId = reader.ReadString();
			this.Store.Amount = reader.ReadSingle();
		}

		// Token: 0x06013C2A RID: 80938 RVA: 0x006DABE8 File Offset: 0x006D8DE8
		public override void Added()
		{
			this.MedItem = base.HealthController.InventoryController_0.Inventory.GetPlayerItems(EPlayerItems.All).FirstOrDefault(new Func<Item, bool>(this.method_4));
			if (this.MedItem == null)
			{
				GStruct156<ValueTuple<Item, GameWorld.GStruct162>> gstruct = Singleton<GameWorld>.Instance.FindItemWithWorldData(this.Store.ItemId);
				this.MedItem = gstruct.Value.Item1;
			}
			this.HealthEffectsComponent_0 = this.MedItem.GetItemComponent<HealthEffectsComponent>();
			this.MedKitComponent_0 = this.MedItem.GetItemComponent<MedKitComponent>();
			this.FoodDrinkComponent_0 = this.MedItem.GetItemComponent<FoodDrinkComponent>();
			IItemOwner owner = this.MedItem.Parent.GetOwner();
			owner.RaiseEvent(new GEventArgs13(this.MedItem, CommandStatus.Begin, owner));
		}

		// Token: 0x06013C2B RID: 80939 RVA: 0x0024E907 File Offset: 0x0024CB07
		public override void Started()
		{
			base.HealthController.InventoryController_0.StopProcesses();
			base.HealthController.InventoryController_0.ActiveEventAdded += this.method_2;
			base.Started();
		}

		// Token: 0x06013C2C RID: 80940 RVA: 0x0024E93B File Offset: 0x0024CB3B
		public override void Residue()
		{
			base.HealthController.InventoryController_0.ActiveEventAdded -= this.method_2;
			base.Residue();
		}

		// Token: 0x06013C2D RID: 80941 RVA: 0x0024E95F File Offset: 0x0024CB5F
		public void method_2(GEventArgs1 eventArgs)
		{
			if (GClass3017.DoesEventStopMedEffect(eventArgs, base.HealthController.InventoryController_0.ItemInHands))
			{
				base.HealthController.CancelApplyingItem();
			}
		}

		// Token: 0x06013C2E RID: 80942 RVA: 0x006DACAC File Offset: 0x006D8EAC
		public void UpdateResource(float value)
		{
			if (!value.Negative())
			{
				if (this.MedKitComponent_0 != null)
				{
					this.MedKitComponent_0.HpResource = value;
					this.MedKitComponent_0.Item.RaiseRefreshEvent(false, true);
				}
				if (this.FoodDrinkComponent_0 != null)
				{
					this.FoodDrinkComponent_0.HpPercent = value;
					this.FoodDrinkComponent_0.Item.RaiseRefreshEvent(false, true);
					return;
				}
			}
			else
			{
				IItemOwner owner = this.MedItem.Parent.GetOwner();
				owner.RaiseEvent(new GEventArgs13(this.MedItem, CommandStatus.Succeed, owner));
				GClass3017.RemoveItem(this.MedItem);
				this.MedItem = null;
			}
		}

		// Token: 0x06013C2F RID: 80943 RVA: 0x006DAD48 File Offset: 0x006D8F48
		public override void Removed()
		{
			Item medItem = this.MedItem;
			IItemOwner itemOwner = (medItem != null) ? medItem.Parent.GetOwner() : null;
			if (itemOwner != null)
			{
				itemOwner.RaiseEvent(new GEventArgs13(this.MedItem, CommandStatus.Succeed, itemOwner));
			}
		}

		// Token: 0x06013C30 RID: 80944 RVA: 0x006DAD84 File Offset: 0x006D8F84
		public bool method_3()
		{
			return ((base.BodyPart == EBodyPart.LeftLeg || base.BodyPart == EBodyPart.RightLeg) && this.HealthEffectsComponent_0.AffectsAny(new EDamageEffectType[]
			{
				EDamageEffectType.Fracture
			}) && base.HealthController.FindActiveEffect<GInterface342>(base.BodyPart) != null) || this.HealthEffectsComponent_0.AffectsAny(new EDamageEffectType[]
			{
				EDamageEffectType.DestroyedPart
			});
		}

		// Token: 0x06013C32 RID: 80946 RVA: 0x0024E98C File Offset: 0x0024CB8C
		[CompilerGenerated]
		public bool method_4(Item i)
		{
			return i.Id == this.Store.ItemId;
		}

		// Token: 0x040107D5 RID: 67541
		[CompilerGenerated]
		[NonSerialized]
		public Item Item_0;

		// Token: 0x040107D6 RID: 67542
		[NonSerialized]
		public HealthEffectsComponent HealthEffectsComponent_0;

		// Token: 0x040107D7 RID: 67543
		[NonSerialized]
		public MedKitComponent MedKitComponent_0;

		// Token: 0x040107D8 RID: 67544
		[NonSerialized]
		public FoodDrinkComponent FoodDrinkComponent_0;
	}

	// Token: 0x02003040 RID: 12352
	protected class MisfireEffect : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface369, IEffect
	{
	}

	// Token: 0x02003041 RID: 12353
	protected class MildMusclePain : NetworkHealthControllerAbstractClass.MusclePain, GInterface379, GInterface378, GInterface333, IEffect, GInterface336
	{
	}

	// Token: 0x02003042 RID: 12354
	protected class SevereMusclePain : NetworkHealthControllerAbstractClass.MusclePain, GInterface380, GInterface378, GInterface333, IEffect, GInterface336
	{
	}

	// Token: 0x02003043 RID: 12355
	public abstract class MusclePain : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass
	{
		// Token: 0x06013C36 RID: 80950 RVA: 0x0024E9BC File Offset: 0x0024CBBC
		public MusclePain()
		{
		}
	}

	// Token: 0x02003044 RID: 12356
	protected class OverEncumbered : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface365, IEffect, GInterface329
	{
		// Token: 0x170031C5 RID: 12741
		// (get) Token: 0x06013C37 RID: 80951 RVA: 0x0024E9C4 File Offset: 0x0024CBC4
		public override GClass3056[] DisplayableVariations
		{
			get
			{
				return this.GetDisplayVariations(this, true);
			}
		}

		// Token: 0x06013C38 RID: 80952 RVA: 0x0024E9CE File Offset: 0x0024CBCE
		public GClass3056[] GetDisplayVariations(IEffect effect, bool exactTime)
		{
			this.UpdateDebuffs();
			this.Gclass3056_0 = new GClass3056(effect, exactTime, this.List_0);
			return new GClass3056[]
			{
				this.Gclass3056_0
			};
		}

		// Token: 0x06013C39 RID: 80953 RVA: 0x006DADEC File Offset: 0x006D8FEC
		public virtual void UpdateDebuffs()
		{
			this.List_0.Clear();
			this.List_0.Add(new GClass3054(string.Format(KeyComponent.WhiteColorFormat, "OVERWEIGHT_EFFECT_HUGE_OVERWEIGHT {0}".Localized(null))));
			this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_SPRINT".Localized(null)));
			this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_STANCE".Localized(null)));
			this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_PRONE".Localized(null)));
			this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_DRAIN".Localized(null)));
		}

		// Token: 0x040107D9 RID: 67545
		[NonSerialized]
		public List<GClass3054> List_0 = new List<GClass3054>();

		// Token: 0x040107DA RID: 67546
		[NonSerialized]
		public GClass3056 Gclass3056_0;
	}

	// Token: 0x02003045 RID: 12357
	protected class Pain : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface357, GInterface326, IEffect, GInterface337
	{
		// Token: 0x170031C6 RID: 12742
		// (get) Token: 0x06013C3B RID: 80955 RVA: 0x0024EA0B File Offset: 0x0024CC0B
		public int HealExperience
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x170031C7 RID: 12743
		// (get) Token: 0x06013C3C RID: 80956 RVA: 0x0024EA12 File Offset: 0x0024CC12
		public Type[] HiddenByTypes
		{
			get
			{
				return ActiveHealthController.PAIN_HIDDEN_BY;
			}
		}
	}

	// Token: 0x02003046 RID: 12358
	protected class PainKiller : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface358, IEffect, GInterface332, GInterface334, GInterface330
	{
		// Token: 0x170031C8 RID: 12744
		// (get) Token: 0x06013C3E RID: 80958 RVA: 0x0024EA21 File Offset: 0x0024CC21
		// (set) Token: 0x06013C3F RID: 80959 RVA: 0x0024EA29 File Offset: 0x0024CC29
		public string ItemTemplateId { get; set; }

		// Token: 0x06013C40 RID: 80960 RVA: 0x0024EA32 File Offset: 0x0024CC32
		public void UpdateWithSameOne(float strength)
		{
		}

		// Token: 0x06013C41 RID: 80961 RVA: 0x0024EA34 File Offset: 0x0024CC34
		public void StoreValues(string templateId, float duration)
		{
			this.ItemTemplateId = templateId;
		}

		// Token: 0x040107DB RID: 67547
		[CompilerGenerated]
		[NonSerialized]
		public string String_0;
	}

	// Token: 0x02003047 RID: 12359
	protected class PanicEffect : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface371, IEffect
	{
	}

	// Token: 0x02003048 RID: 12360
	protected class RadExposure : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface345, IEffect, GInterface333
	{
	}

	// Token: 0x02003049 RID: 12361
	protected class Regeneration : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface349, IEffect, GInterface334
	{
	}

	// Token: 0x0200304A RID: 12362
	protected class SandingScreen : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface359, IEffect
	{
	}

	// Token: 0x0200304B RID: 12363
	protected class ScavRegeneration : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface349, IEffect, GInterface334
	{
	}

	// Token: 0x0200304C RID: 12364
	protected class StaminaZero : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface370, IEffect, GInterface330
	{
		// Token: 0x06013C48 RID: 80968 RVA: 0x006DAE98 File Offset: 0x006D9098
		public override void Started()
		{
			base.Started();
			if (base.HealthController != null && base.HealthController.Player != null)
			{
				BasePhysicalClass physical = base.HealthController.Player.Physical;
				physical.Stamina.Current = 0f;
				physical.Stamina.InvokeChangedAction();
				physical.HandsStamina.Current = 0f;
				physical.HandsStamina.InvokeChangedAction();
			}
		}
	}

	// Token: 0x0200304D RID: 12365
	protected class Stimulator : NetworkHealthControllerAbstractClass.Effect<GStruct394>, GInterface377, IEffect, GInterface330, GInterface334, GInterface332
	{
		// Token: 0x170031C9 RID: 12745
		// (get) Token: 0x06013C4A RID: 80970 RVA: 0x0024EA75 File Offset: 0x0024CC75
		// (set) Token: 0x06013C4B RID: 80971 RVA: 0x0024EA7D File Offset: 0x0024CC7D
		public IPlayerBuff[] ActiveBuffs { get; set; }

		// Token: 0x170031CA RID: 12746
		// (get) Token: 0x06013C4C RID: 80972 RVA: 0x0024EA86 File Offset: 0x0024CC86
		public override GClass3056[] DisplayableVariations
		{
			get
			{
				return GClass3018.GetDisplayableVariations(this);
			}
		}

		// Token: 0x06013C4D RID: 80973 RVA: 0x006DAF0C File Offset: 0x006D910C
		public override void Deserialize(BinaryReader reader)
		{
			this.Store.BuffsName = reader.ReadString();
			GClass3019.GClass3044.GClass3045[] array = base.GClass3019_0.Stimulator.Buffs[this.Store.BuffsName];
			this.ActiveBuffs = new IPlayerBuff[array.Length];
			for (int i = 0; i < this.ActiveBuffs.Length; i++)
			{
				this.ActiveBuffs[i] = new NetworkHealthControllerAbstractClass.Stimulator.Class2246
				{
					Settings = base.GClass3019_0.Stimulator.GetPersonalBuffSettings(this.Store.BuffsName, i, base.HealthController.SkillManager_0, base.Strength),
					BodyPart = base.BodyPart
				};
			}
			int num = reader.ReadInt32();
			if (num > 0)
			{
				for (int j = 0; j < num; j++)
				{
					byte index = reader.ReadByte();
					float affectedValue = reader.ReadSingle();
					float duration = reader.ReadSingle();
					float delay = reader.ReadSingle();
					try
					{
						this.SyncBuff((int)index, true, affectedValue, duration, delay);
					}
					catch (Exception exception)
					{
						Debug.LogException(exception);
					}
				}
			}
		}

		// Token: 0x06013C4E RID: 80974 RVA: 0x006DB018 File Offset: 0x006D9218
		public override void Added()
		{
			if (this.ActiveBuffs != null)
			{
				return;
			}
			GClass3019.GClass3044.GClass3045[] array = base.GClass3019_0.Stimulator.Buffs[this.Store.BuffsName];
			this.ActiveBuffs = new IPlayerBuff[array.Length];
			for (int i = 0; i < this.ActiveBuffs.Length; i++)
			{
				this.ActiveBuffs[i] = new NetworkHealthControllerAbstractClass.Stimulator.Class2246
				{
					Settings = base.GClass3019_0.Stimulator.GetPersonalBuffSettings(this.Store.BuffsName, i, base.HealthController.SkillManager_0, base.Strength),
					BodyPart = base.BodyPart
				};
			}
		}

		// Token: 0x06013C4F RID: 80975 RVA: 0x006DB0BC File Offset: 0x006D92BC
		public void SyncBuff(int index, bool activate, float affectedValue, float duration, float delay)
		{
			NetworkHealthControllerAbstractClass.Stimulator.Class2247 @class = new NetworkHealthControllerAbstractClass.Stimulator.Class2247();
			@class.buff = (NetworkHealthControllerAbstractClass.Stimulator.Class2246)this.ActiveBuffs[index];
			bool active = @class.buff.Active;
			@class.buff.Active = activate;
			if (activate)
			{
				@class.buff.Value = affectedValue;
				@class.buff.Settings.Duration = duration;
				@class.buff.Settings.Delay = delay;
			}
			bool flag = active != @class.buff.Active;
			if (active != @class.buff.Active)
			{
				switch (@class.buff.Settings.BuffType)
				{
				case EStimulatorBuffType.SkillRate:
				{
					SkillClass skillClass = base.HealthController.SkillManager_0.Skills.FirstOrDefault(new Func<SkillClass, bool>(@class.method_0));
					if (skillClass != null)
					{
						skillClass.Buff += (activate ? Mathf.RoundToInt(@class.buff.Value) : (-Mathf.RoundToInt(@class.buff.Value)));
					}
					break;
				}
				case EStimulatorBuffType.MaxStamina:
					if (base.HealthController.Player != null)
					{
						base.HealthController.Player.Physical.CapacityBuff += (activate ? @class.buff.Value : (-@class.buff.Value));
					}
					break;
				case EStimulatorBuffType.StaminaRate:
					if (base.HealthController.Player != null)
					{
						base.HealthController.Player.Physical.RestoreRateBuff += (activate ? @class.buff.Value : (-@class.buff.Value));
					}
					break;
				}
			}
			base.HealthController.method_6(@class.buff, !flag);
		}

		// Token: 0x06013C50 RID: 80976 RVA: 0x006DB288 File Offset: 0x006D9488
		public override void AddWholeTime(float deltaTime)
		{
			base.AddWholeTime(deltaTime);
			IPlayerBuff[] activeBuffs = this.ActiveBuffs;
			for (int i = 0; i < activeBuffs.Length; i++)
			{
				activeBuffs[i].WholeTime = base.WholeTime;
			}
		}

		// Token: 0x170031CB RID: 12747
		// (get) Token: 0x06013C51 RID: 80977 RVA: 0x0024EA8E File Offset: 0x0024CC8E
		public string ItemTemplateId
		{
			get
			{
				return this.Store.ItemTemplateId;
			}
		}

		// Token: 0x06013C52 RID: 80978 RVA: 0x006DB2C0 File Offset: 0x006D94C0
		public void UpdateWithSameOne(float strength = 1f)
		{
			IPlayerBuff[] activeBuffs = this.ActiveBuffs;
			for (int i = 0; i < activeBuffs.Length; i++)
			{
				activeBuffs[i].IncreaseBySameBuff(0f, strength, base.HealthController.SkillManager_0);
			}
		}

		// Token: 0x040107DC RID: 67548
		[CompilerGenerated]
		[NonSerialized]
		public IPlayerBuff[] Ginterface325_0;

		// Token: 0x02003A97 RID: 14999
		public class Class2246 : IPlayerBuff, GInterface324
		{
			// Token: 0x1700357D RID: 13693
			// (get) Token: 0x06016129 RID: 90409 RVA: 0x002694FB File Offset: 0x002676FB
			// (set) Token: 0x0601612A RID: 90410 RVA: 0x00269503 File Offset: 0x00267703
			public bool Active { get; set; }

			// Token: 0x1700357E RID: 13694
			// (get) Token: 0x0601612B RID: 90411 RVA: 0x0026950C File Offset: 0x0026770C
			// (set) Token: 0x0601612C RID: 90412 RVA: 0x00269514 File Offset: 0x00267714
			public float Value { get; set; }

			// Token: 0x1700357F RID: 13695
			// (get) Token: 0x0601612D RID: 90413 RVA: 0x0026951D File Offset: 0x0026771D
			// (set) Token: 0x0601612E RID: 90414 RVA: 0x00269525 File Offset: 0x00267725
			public GClass3019.GClass3044.GClass3045 Settings { get; set; }

			// Token: 0x17003580 RID: 13696
			// (get) Token: 0x0601612F RID: 90415 RVA: 0x0026952E File Offset: 0x0026772E
			// (set) Token: 0x06016130 RID: 90416 RVA: 0x00269536 File Offset: 0x00267736
			public EBodyPart BodyPart { get; set; }

			// Token: 0x17003581 RID: 13697
			// (get) Token: 0x06016131 RID: 90417 RVA: 0x0026953F File Offset: 0x0026773F
			// (set) Token: 0x06016132 RID: 90418 RVA: 0x00269547 File Offset: 0x00267747
			public float WholeTime { get; set; }

			// Token: 0x06016133 RID: 90419 RVA: 0x00269550 File Offset: 0x00267750
			public void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skillManager)
			{
			}

			// Token: 0x17003582 RID: 13698
			// (get) Token: 0x06016134 RID: 90420 RVA: 0x00269552 File Offset: 0x00267752
			public Type BuffType
			{
				get
				{
					return this.Settings.BuffType();
				}
			}

			// Token: 0x17003583 RID: 13699
			// (get) Token: 0x06016135 RID: 90421 RVA: 0x0026955F File Offset: 0x0026775F
			public string BuffName
			{
				get
				{
					return this.Settings.BuffName();
				}
			}

			// Token: 0x04012B97 RID: 76695
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x04012B98 RID: 76696
			[CompilerGenerated]
			[NonSerialized]
			public float Float_0;

			// Token: 0x04012B99 RID: 76697
			[CompilerGenerated]
			[NonSerialized]
			public GClass3019.GClass3044.GClass3045 Gclass3045_0;

			// Token: 0x04012B9A RID: 76698
			[CompilerGenerated]
			[NonSerialized]
			public EBodyPart EbodyPart_0;

			// Token: 0x04012B9B RID: 76699
			[CompilerGenerated]
			[NonSerialized]
			public float Float_1;
		}

		// Token: 0x02003A98 RID: 15000
		[CompilerGenerated]
		public class Class2247
		{
			// Token: 0x06016138 RID: 90424 RVA: 0x0026957C File Offset: 0x0026777C
			public bool method_0(SkillClass s)
			{
				return s.Id.ToString() == this.buff.Settings.SkillName;
			}

			// Token: 0x04012B9C RID: 76700
			public NetworkHealthControllerAbstractClass.Stimulator.Class2246 buff;
		}
	}

	// Token: 0x0200304E RID: 12366
	protected class Stun : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface360, IEffect
	{
		// Token: 0x06013C54 RID: 80980 RVA: 0x006DB2FC File Offset: 0x006D94FC
		public override void CalculateCurrentStrength(float deltaTime = 0f)
		{
			if (this.State != EEffectState.Started)
			{
				base.CalculateCurrentStrength(deltaTime);
				return;
			}
			float num = base.BuildUpTime + 0.2f * base.WorkStateTime;
			if (base.Single_0 < num)
			{
				base.CalculateCurrentStrength(deltaTime);
				return;
			}
			base.CurrentStrength = base.Strength * Mathf.Clamp01(base.CurStateTimeLeft / (base.WorkStateTime - num));
		}
	}

	// Token: 0x0200304F RID: 12367
	protected class Tremor : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface361, IEffect, GInterface331
	{
	}

	// Token: 0x02003050 RID: 12368
	protected class TunnelVision : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface363, IEffect
	{
	}

	// Token: 0x02003051 RID: 12369
	protected class Wound : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface362, IEffect
	{
	}

	// Token: 0x02003052 RID: 12370
	protected class ZombieInfection : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass, GInterface355, IEffect
	{
	}

	// Token: 0x02003053 RID: 12371
	public abstract class Effect<TStore> : NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass where TStore : struct
	{
		// Token: 0x170031CC RID: 12748
		// (get) Token: 0x06013C5A RID: 80986 RVA: 0x0024EACB File Offset: 0x0024CCCB
		// (set) Token: 0x06013C5B RID: 80987 RVA: 0x0024EAD8 File Offset: 0x0024CCD8
		public override object StoreObj
		{
			get
			{
				return this.Store;
			}
			set
			{
				this.Store = (TStore)((object)value);
			}
		}

		// Token: 0x06013C5C RID: 80988 RVA: 0x0024EAE6 File Offset: 0x0024CCE6
		public Effect()
		{
		}

		// Token: 0x040107DD RID: 67549
		[NonSerialized]
		public TStore Store;
	}

	// Token: 0x02003054 RID: 12372
	public abstract class NetworkBodyEffectsAbstractClass : IEffect
	{
		// Token: 0x170031CD RID: 12749
		// (get) Token: 0x06013C5D RID: 80989 RVA: 0x0024EAEE File Offset: 0x0024CCEE
		// (set) Token: 0x06013C5E RID: 80990 RVA: 0x0024EAF6 File Offset: 0x0024CCF6
		public int Id { get; set; }

		// Token: 0x170031CE RID: 12750
		// (get) Token: 0x06013C5F RID: 80991 RVA: 0x0024EAFF File Offset: 0x0024CCFF
		// (set) Token: 0x06013C60 RID: 80992 RVA: 0x0024EB07 File Offset: 0x0024CD07
		public Type Type { get; set; }

		// Token: 0x170031CF RID: 12751
		// (get) Token: 0x06013C61 RID: 80993 RVA: 0x0024EB10 File Offset: 0x0024CD10
		// (set) Token: 0x06013C62 RID: 80994 RVA: 0x0024EB18 File Offset: 0x0024CD18
		public EBodyPart BodyPart { get; set; }

		// Token: 0x170031D0 RID: 12752
		// (get) Token: 0x06013C63 RID: 80995 RVA: 0x0024EB21 File Offset: 0x0024CD21
		// (set) Token: 0x06013C64 RID: 80996 RVA: 0x0024EB29 File Offset: 0x0024CD29
		public virtual EEffectState State { get; set; }

		// Token: 0x170031D1 RID: 12753
		// (get) Token: 0x06013C65 RID: 80997 RVA: 0x0024EB32 File Offset: 0x0024CD32
		public float CurStateTimeLeft
		{
			get
			{
				if (!float.IsPositiveInfinity(this.Float_7))
				{
					return this.Float_7 - this.Single_0;
				}
				return this.Float_7;
			}
		}

		// Token: 0x170031D2 RID: 12754
		// (get) Token: 0x06013C66 RID: 80998 RVA: 0x0024EB55 File Offset: 0x0024CD55
		// (set) Token: 0x06013C67 RID: 80999 RVA: 0x0024EB5D File Offset: 0x0024CD5D
		public float BuildUpTime { get; set; }

		// Token: 0x170031D3 RID: 12755
		// (get) Token: 0x06013C68 RID: 81000 RVA: 0x0024EB66 File Offset: 0x0024CD66
		// (set) Token: 0x06013C69 RID: 81001 RVA: 0x0024EB6E File Offset: 0x0024CD6E
		public float WorkStateTime { get; set; }

		// Token: 0x170031D4 RID: 12756
		// (get) Token: 0x06013C6A RID: 81002 RVA: 0x0024EB77 File Offset: 0x0024CD77
		// (set) Token: 0x06013C6B RID: 81003 RVA: 0x0024EB7F File Offset: 0x0024CD7F
		public float WholeTime { get; set; }

		// Token: 0x170031D5 RID: 12757
		// (get) Token: 0x06013C6C RID: 81004 RVA: 0x0024EB88 File Offset: 0x0024CD88
		// (set) Token: 0x06013C6D RID: 81005 RVA: 0x0024EB90 File Offset: 0x0024CD90
		public float CurrentStrength { get; set; }

		// Token: 0x170031D6 RID: 12758
		// (get) Token: 0x06013C6E RID: 81006 RVA: 0x0024EB99 File Offset: 0x0024CD99
		// (set) Token: 0x06013C6F RID: 81007 RVA: 0x0024EBA1 File Offset: 0x0024CDA1
		public float Strength { get; set; }

		// Token: 0x170031D7 RID: 12759
		// (get) Token: 0x06013C70 RID: 81008 RVA: 0x0024EBAA File Offset: 0x0024CDAA
		public float TimeLeft
		{
			get
			{
				if (this.Residual)
				{
					return this.Float_7 - this.Single_0;
				}
				return this.OverallDuration - this.WholeTime;
			}
		}

		// Token: 0x170031D8 RID: 12760
		// (get) Token: 0x06013C71 RID: 81009 RVA: 0x0024EBCF File Offset: 0x0024CDCF
		public virtual bool Critical
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170031D9 RID: 12761
		// (get) Token: 0x06013C72 RID: 81010 RVA: 0x0024EBD2 File Offset: 0x0024CDD2
		public virtual GClass3056[] DisplayableVariations
		{
			get
			{
				return GClass3058.GetDisplayVariation(this, true);
			}
		}

		// Token: 0x170031DA RID: 12762
		// (get) Token: 0x06013C73 RID: 81011 RVA: 0x0024EBDB File Offset: 0x0024CDDB
		public virtual float OverallDuration
		{
			get
			{
				return this.DelayTime + this.WorkStateTime + (this.Residual ? this.ResidueTime : 0f);
			}
		}

		// Token: 0x170031DB RID: 12763
		// (get) Token: 0x06013C74 RID: 81012 RVA: 0x0024EC00 File Offset: 0x0024CE00
		public virtual bool Existing
		{
			get
			{
				return this.State == EEffectState.Added || this.Active;
			}
		}

		// Token: 0x170031DC RID: 12764
		// (get) Token: 0x06013C75 RID: 81013 RVA: 0x0024EC13 File Offset: 0x0024CE13
		public virtual bool Active
		{
			get
			{
				return this.State == EEffectState.Started;
			}
		}

		// Token: 0x170031DD RID: 12765
		// (get) Token: 0x06013C76 RID: 81014 RVA: 0x0024EC1E File Offset: 0x0024CE1E
		public virtual bool Residual
		{
			get
			{
				return this.State == EEffectState.Residued;
			}
		}

		// Token: 0x170031DE RID: 12766
		// (get) Token: 0x06013C77 RID: 81015 RVA: 0x0024EC29 File Offset: 0x0024CE29
		// (set) Token: 0x06013C78 RID: 81016 RVA: 0x0024EC31 File Offset: 0x0024CE31
		public NetworkHealthControllerAbstractClass HealthController { get; set; }

		// Token: 0x170031DF RID: 12767
		// (get) Token: 0x06013C79 RID: 81017 RVA: 0x0024EC3A File Offset: 0x0024CE3A
		// (set) Token: 0x06013C7A RID: 81018 RVA: 0x0024EC3D File Offset: 0x0024CE3D
		public virtual object StoreObj
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170031E0 RID: 12768
		// (get) Token: 0x06013C7B RID: 81019 RVA: 0x0024EC3F File Offset: 0x0024CE3F
		public GClass3019 GClass3019_0
		{
			get
			{
				return Singleton<BackendConfigSettingsClass>.Instance.Health.Effects;
			}
		}

		// Token: 0x170031E1 RID: 12769
		// (get) Token: 0x06013C7C RID: 81020 RVA: 0x0024EC50 File Offset: 0x0024CE50
		// (set) Token: 0x06013C7D RID: 81021 RVA: 0x0024EC58 File Offset: 0x0024CE58
		public float Single_0 { get; set; }

		// Token: 0x170031E2 RID: 12770
		// (get) Token: 0x06013C7E RID: 81022 RVA: 0x0024EC61 File Offset: 0x0024CE61
		public float StateTime
		{
			get
			{
				return this.Float_7;
			}
		}

		// Token: 0x170031E3 RID: 12771
		// (get) Token: 0x06013C7F RID: 81023 RVA: 0x0024EC69 File Offset: 0x0024CE69
		// (set) Token: 0x06013C80 RID: 81024 RVA: 0x0024EC71 File Offset: 0x0024CE71
		public float DelayTime { get; set; }

		// Token: 0x170031E4 RID: 12772
		// (get) Token: 0x06013C81 RID: 81025 RVA: 0x0024EC7A File Offset: 0x0024CE7A
		// (set) Token: 0x06013C82 RID: 81026 RVA: 0x0024EC82 File Offset: 0x0024CE82
		public float ResidueTime { get; set; }

		// Token: 0x170031E5 RID: 12773
		// (get) Token: 0x06013C83 RID: 81027 RVA: 0x0024EC8B File Offset: 0x0024CE8B
		// (set) Token: 0x06013C84 RID: 81028 RVA: 0x0024EC93 File Offset: 0x0024CE93
		public bool WasPaused { get; set; }

		// Token: 0x06013C85 RID: 81029 RVA: 0x0024EC9C File Offset: 0x0024CE9C
		public virtual void Deserialize(BinaryReader reader)
		{
		}

		// Token: 0x06013C86 RID: 81030 RVA: 0x0024EC9E File Offset: 0x0024CE9E
		public virtual void Added()
		{
		}

		// Token: 0x06013C87 RID: 81031 RVA: 0x0024ECA0 File Offset: 0x0024CEA0
		public virtual void Started()
		{
		}

		// Token: 0x06013C88 RID: 81032 RVA: 0x0024ECA2 File Offset: 0x0024CEA2
		public virtual void Residue()
		{
		}

		// Token: 0x06013C89 RID: 81033 RVA: 0x0024ECA4 File Offset: 0x0024CEA4
		public virtual void Removed()
		{
		}

		// Token: 0x06013C8A RID: 81034 RVA: 0x006DB360 File Offset: 0x006D9560
		public static NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass Create(NetworkHealthControllerAbstractClass health, BinaryReader reader)
		{
			NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass = (NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass)GClass3058.GClass3060<NetworkHealthControllerAbstractClass>.Create(GClass3058.GClass3059.Resolve(reader.ReadByte()));
			networkBodyEffectsAbstractClass.Id = reader.ReadInt32();
			networkBodyEffectsAbstractClass.HealthController = health;
			networkBodyEffectsAbstractClass.Type = GClass3058.ExtractEffectInterface(networkBodyEffectsAbstractClass);
			networkBodyEffectsAbstractClass.BodyPart = (EBodyPart)reader.ReadByte();
			byte b = reader.ReadByte();
			float stateCurTime = reader.ReadSingle();
			float num = reader.ReadSingle();
			networkBodyEffectsAbstractClass.DelayTime = num;
			networkBodyEffectsAbstractClass.BuildUpTime = reader.ReadSingle();
			networkBodyEffectsAbstractClass.Float_6 = networkBodyEffectsAbstractClass.BuildUpTime;
			networkBodyEffectsAbstractClass.WorkStateTime = reader.ReadSingle();
			networkBodyEffectsAbstractClass.ResidueTime = reader.ReadSingle();
			networkBodyEffectsAbstractClass.Strength = reader.ReadSingle();
			networkBodyEffectsAbstractClass.Deserialize(reader);
			if (b >= 2)
			{
				networkBodyEffectsAbstractClass.NextState(0f, 0f);
			}
			if (b == 3)
			{
				networkBodyEffectsAbstractClass.NextState(0f, 0f);
			}
			networkBodyEffectsAbstractClass.NextState(stateCurTime, num);
			return networkBodyEffectsAbstractClass;
		}

		// Token: 0x06013C8B RID: 81035 RVA: 0x006DB43C File Offset: 0x006D963C
		public static NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass Create(NetworkHealthControllerAbstractClass health, NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct data)
		{
			NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass networkBodyEffectsAbstractClass = (NetworkHealthControllerAbstractClass.NetworkBodyEffectsAbstractClass)GClass3058.GClass3060<NetworkHealthControllerAbstractClass>.Create(GClass3058.GClass3059.Resolve(data.Type));
			networkBodyEffectsAbstractClass.Id = data.EffectId;
			networkBodyEffectsAbstractClass.HealthController = health;
			networkBodyEffectsAbstractClass.Type = GClass3058.ExtractEffectInterface(networkBodyEffectsAbstractClass);
			networkBodyEffectsAbstractClass.BodyPart = data.BodyPart;
			networkBodyEffectsAbstractClass.DelayTime = data.DelayTime;
			networkBodyEffectsAbstractClass.Float_7 = networkBodyEffectsAbstractClass.DelayTime;
			networkBodyEffectsAbstractClass.BuildUpTime = data.BuildUpTime;
			networkBodyEffectsAbstractClass.WorkStateTime = data.WorkTime;
			networkBodyEffectsAbstractClass.ResidueTime = data.ResidueTime;
			networkBodyEffectsAbstractClass.Strength = data.Strength;
			networkBodyEffectsAbstractClass.BodyPart = data.BodyPart;
			if (data.ExtraDataType == NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.MedEffect)
			{
				((NetworkHealthControllerAbstractClass.MedEffect)networkBodyEffectsAbstractClass).StoreObj = data.ExtraData.MedEffect;
			}
			else if (data.ExtraDataType == NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.Stimulator)
			{
				((NetworkHealthControllerAbstractClass.Stimulator)networkBodyEffectsAbstractClass).StoreObj = data.ExtraData.Stimulator;
			}
			networkBodyEffectsAbstractClass.NextState(0f, data.DelayTime);
			return networkBodyEffectsAbstractClass;
		}

		// Token: 0x06013C8C RID: 81036 RVA: 0x006DB53C File Offset: 0x006D973C
		public virtual void ForceRemove()
		{
			if (this.State == EEffectState.Added)
			{
				this.NextState(0f, 0f);
			}
			if (this.State == EEffectState.Started)
			{
				this.NextState(0f, 0f);
			}
			if (this.State == EEffectState.Residued)
			{
				this.NextState(0f, 0f);
			}
		}

		// Token: 0x06013C8D RID: 81037 RVA: 0x006DB594 File Offset: 0x006D9794
		public void SetEffectInfo(int id, IHealthController hController, Type type, EBodyPart bodyPart, float strength, float currentStrength, float delayTime, float stateTime, float workStateTime, float buildUpTime, float residueStateTime, EEffectState state)
		{
			this.Id = id;
			this.HealthController = (hController as NetworkHealthControllerAbstractClass);
			this.Type = type;
			this.BodyPart = bodyPart;
			this.Strength = strength;
			this.CurrentStrength = currentStrength;
			this.DelayTime = delayTime;
			this.Float_7 = stateTime;
			this.WorkStateTime = workStateTime;
			this.BuildUpTime = buildUpTime;
			this.ResidueTime = residueStateTime;
			this.State = state;
		}

		// Token: 0x06013C8E RID: 81038 RVA: 0x0024ECA6 File Offset: 0x0024CEA6
		public virtual void UnPauseEffect()
		{
			this.WasPaused = true;
			if (this.State == EEffectState.Added)
			{
				this.method_0();
				this.WasPaused = false;
				return;
			}
			if (this.State == EEffectState.Started)
			{
				this.method_0();
				this.method_1();
			}
			this.WasPaused = false;
		}

		// Token: 0x06013C8F RID: 81039 RVA: 0x006DB604 File Offset: 0x006D9804
		public void ManualUpdate(float deltaTime)
		{
			this.Single_0 += deltaTime;
			if (this.Single_0 > this.Float_7)
			{
				deltaTime = this.Single_0 - this.Float_7;
				this.Single_0 = this.Float_7;
			}
			this.AddWholeTime(deltaTime);
			this.CalculateCurrentStrength(deltaTime);
		}

		// Token: 0x06013C90 RID: 81040 RVA: 0x0024ECE2 File Offset: 0x0024CEE2
		public void Propagate()
		{
			Action<IEffect> action_ = this.HealthController.action_3;
			if (action_ == null)
			{
				return;
			}
			action_(this);
		}

		// Token: 0x06013C91 RID: 81041 RVA: 0x0024ECFA File Offset: 0x0024CEFA
		public virtual void AddWholeTime(float deltaTime)
		{
			this.WholeTime += deltaTime;
		}

		// Token: 0x06013C92 RID: 81042 RVA: 0x006DB658 File Offset: 0x006D9858
		public void NextState(float stateCurTime, float stateTime)
		{
			this.Single_0 = stateCurTime;
			this.Float_7 = stateTime;
			if (this.State == EEffectState.None)
			{
				this.State = EEffectState.Added;
				this.HealthController.AddEffectToList(this);
				this.Added();
				Action<IEffect> action_ = this.HealthController.action_7;
				if (action_ == null)
				{
					return;
				}
				action_(this);
				return;
			}
			else if (this.State == EEffectState.Added)
			{
				this.State = EEffectState.Started;
				this.Started();
				Action<IEffect> action_2 = this.HealthController.action_3;
				if (action_2 == null)
				{
					return;
				}
				action_2(this);
				return;
			}
			else
			{
				if (this.State != EEffectState.Started)
				{
					if (this.State == EEffectState.Residued)
					{
						this.State = EEffectState.Removed;
						this.HealthController.RemoveEffectFromList(this);
						this.Removed();
						Action<IEffect> action_3 = this.HealthController.action_6;
						if (action_3 == null)
						{
							return;
						}
						action_3(this);
					}
					return;
				}
				this.State = EEffectState.Residued;
				this.Residue();
				Action<IEffect> action_4 = this.HealthController.action_5;
				if (action_4 == null)
				{
					return;
				}
				action_4(this);
				return;
			}
		}

		// Token: 0x06013C93 RID: 81043 RVA: 0x006DB740 File Offset: 0x006D9940
		public void SetRemainingStateTime(float value)
		{
			float num = this.Single_0 + value;
			switch (this.State)
			{
			case EEffectState.Added:
				this.DelayTime = num;
				break;
			case EEffectState.Started:
				this.WorkStateTime = num;
				this.BuildUpTime = Math.Min(this.Single_0 + this.Float_6, this.WorkStateTime);
				break;
			case EEffectState.Residued:
				this.ResidueTime = num;
				break;
			}
			this.Float_7 = num;
			if (this.Single_0 > this.Float_7)
			{
				this.Single_0 = this.Float_7;
			}
			this.CalculateCurrentStrength(0f);
			Action<IEffect> action_ = this.HealthController.action_4;
			if (action_ == null)
			{
				return;
			}
			action_(this);
		}

		// Token: 0x06013C94 RID: 81044 RVA: 0x0024ED0A File Offset: 0x0024CF0A
		public virtual void SetStrength(float value)
		{
			this.Strength = value;
			this.CalculateCurrentStrength(0f);
			Action<IEffect> action_ = this.HealthController.action_4;
			if (action_ == null)
			{
				return;
			}
			action_(this);
		}

		// Token: 0x06013C95 RID: 81045 RVA: 0x006DB7EC File Offset: 0x006D99EC
		public virtual void CalculateCurrentStrength(float deltaTime = 0f)
		{
			switch (this.State)
			{
			case EEffectState.None:
			case EEffectState.Added:
			case EEffectState.Removed:
				this.CurrentStrength = 0f;
				break;
			case EEffectState.Started:
			{
				float num = this.Strength - this.CurrentStrength;
				float num2 = this.BuildUpTime - this.Single_0;
				if (!this.BuildUpTime.IsZero() && num2.Positive())
				{
					this.CurrentStrength += deltaTime * num / num2;
				}
				else
				{
					this.CurrentStrength = this.Strength;
				}
				break;
			}
			case EEffectState.Residued:
				if (this.CurStateTimeLeft.IsZero())
				{
					this.CurrentStrength = 0f;
				}
				else
				{
					this.CurrentStrength *= 1f - deltaTime / this.CurStateTimeLeft;
				}
				break;
			}
			this.CurrentStrength = Mathf.Clamp(this.CurrentStrength, 0f, this.Strength);
		}

		// Token: 0x06013C96 RID: 81046 RVA: 0x0024ED34 File Offset: 0x0024CF34
		public NetworkBodyEffectsAbstractClass()
		{
		}

		// Token: 0x06013C97 RID: 81047 RVA: 0x0024ED3C File Offset: 0x0024CF3C
		[CompilerGenerated]
		public void method_0()
		{
			this.Added();
			Action<IEffect> action_ = this.HealthController.action_7;
			if (action_ == null)
			{
				return;
			}
			action_(this);
		}

		// Token: 0x06013C98 RID: 81048 RVA: 0x0024ED5A File Offset: 0x0024CF5A
		[CompilerGenerated]
		public void method_1()
		{
			this.Started();
			Action<IEffect> action_ = this.HealthController.action_3;
			if (action_ == null)
			{
				return;
			}
			action_(this);
		}

		// Token: 0x040107DE RID: 67550
		[CompilerGenerated]
		[NonSerialized]
		public int Int_0;

		// Token: 0x040107DF RID: 67551
		[CompilerGenerated]
		[NonSerialized]
		public Type Type_0;

		// Token: 0x040107E0 RID: 67552
		[CompilerGenerated]
		[NonSerialized]
		public EBodyPart EbodyPart_0;

		// Token: 0x040107E1 RID: 67553
		[CompilerGenerated]
		[NonSerialized]
		public EEffectState EeffectState_0;

		// Token: 0x040107E2 RID: 67554
		[CompilerGenerated]
		[NonSerialized]
		public float Float_0;

		// Token: 0x040107E3 RID: 67555
		[CompilerGenerated]
		[NonSerialized]
		public float Float_1;

		// Token: 0x040107E4 RID: 67556
		[CompilerGenerated]
		[NonSerialized]
		public float Float_2;

		// Token: 0x040107E5 RID: 67557
		[CompilerGenerated]
		[NonSerialized]
		public float Float_3;

		// Token: 0x040107E6 RID: 67558
		[CompilerGenerated]
		[NonSerialized]
		public float Float_4;

		// Token: 0x040107E7 RID: 67559
		[CompilerGenerated]
		[NonSerialized]
		public NetworkHealthControllerAbstractClass NetworkHealthControllerAbstractClass;

		// Token: 0x040107E8 RID: 67560
		[CompilerGenerated]
		[NonSerialized]
		public float Float_5;

		// Token: 0x040107E9 RID: 67561
		[NonSerialized]
		public float Float_6;

		// Token: 0x040107EA RID: 67562
		[NonSerialized]
		public float Float_7;

		// Token: 0x040107EB RID: 67563
		[CompilerGenerated]
		[NonSerialized]
		public float Float_8;

		// Token: 0x040107EC RID: 67564
		[CompilerGenerated]
		[NonSerialized]
		public float Float_9;

		// Token: 0x040107ED RID: 67565
		[CompilerGenerated]
		[NonSerialized]
		public bool Bool_0;
	}
}
