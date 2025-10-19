using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.HealthSystem
{
	// Token: 0x0200181F RID: 6175
	public abstract class ActiveHealthController : GClass3009<ActiveHealthController.GClass3008>
	{
		// Token: 0x140002FF RID: 767
		// (add) Token: 0x0600C1E2 RID: 49634 RVA: 0x00541228 File Offset: 0x0053F428
		// (remove) Token: 0x0600C1E3 RID: 49635 RVA: 0x00541260 File Offset: 0x0053F460
		public sealed override event Action<IEffect> EffectStartedEvent;

		// Token: 0x14000300 RID: 768
		// (add) Token: 0x0600C1E4 RID: 49636 RVA: 0x00541298 File Offset: 0x0053F498
		// (remove) Token: 0x0600C1E5 RID: 49637 RVA: 0x005412D0 File Offset: 0x0053F4D0
		public sealed override event Action<IEffect> EffectUpdatedEvent;

		// Token: 0x14000301 RID: 769
		// (add) Token: 0x0600C1E6 RID: 49638 RVA: 0x00541308 File Offset: 0x0053F508
		// (remove) Token: 0x0600C1E7 RID: 49639 RVA: 0x00541340 File Offset: 0x0053F540
		public sealed override event Action<IEffect> EffectResidualEvent;

		// Token: 0x14000302 RID: 770
		// (add) Token: 0x0600C1E8 RID: 49640 RVA: 0x00541378 File Offset: 0x0053F578
		// (remove) Token: 0x0600C1E9 RID: 49641 RVA: 0x005413B0 File Offset: 0x0053F5B0
		public sealed override event Action<IEffect> EffectRemovedEvent;

		// Token: 0x14000303 RID: 771
		// (add) Token: 0x0600C1EA RID: 49642 RVA: 0x005413E8 File Offset: 0x0053F5E8
		// (remove) Token: 0x0600C1EB RID: 49643 RVA: 0x00541420 File Offset: 0x0053F620
		public sealed override event Action<IEffect> EffectAddedEvent;

		// Token: 0x14000304 RID: 772
		// (add) Token: 0x0600C1EC RID: 49644 RVA: 0x00541458 File Offset: 0x0053F658
		// (remove) Token: 0x0600C1ED RID: 49645 RVA: 0x00541490 File Offset: 0x0053F690
		public sealed override event Action<IEffect> EffectStatusUpdateEvent;

		// Token: 0x14000305 RID: 773
		// (add) Token: 0x0600C1EE RID: 49646 RVA: 0x005414C8 File Offset: 0x0053F6C8
		// (remove) Token: 0x0600C1EF RID: 49647 RVA: 0x00541500 File Offset: 0x0053F700
		public sealed override event Action<EBodyPart, float, DamageInfoStruct> ApplyDamageEvent;

		// Token: 0x14000306 RID: 774
		// (add) Token: 0x0600C1F0 RID: 49648 RVA: 0x00541538 File Offset: 0x0053F738
		// (remove) Token: 0x0600C1F1 RID: 49649 RVA: 0x00541570 File Offset: 0x0053F770
		public sealed override event Action<EBodyPart, float, DamageInfoStruct> HealthChangedEvent;

		// Token: 0x14000307 RID: 775
		// (add) Token: 0x0600C1F2 RID: 49650 RVA: 0x005415A8 File Offset: 0x0053F7A8
		// (remove) Token: 0x0600C1F3 RID: 49651 RVA: 0x005415E0 File Offset: 0x0053F7E0
		public sealed override event Action<float> EnergyChangedEvent;

		// Token: 0x14000308 RID: 776
		// (add) Token: 0x0600C1F4 RID: 49652 RVA: 0x00541618 File Offset: 0x0053F818
		// (remove) Token: 0x0600C1F5 RID: 49653 RVA: 0x00541650 File Offset: 0x0053F850
		public sealed override event Action<float> HydrationChangedEvent;

		// Token: 0x14000309 RID: 777
		// (add) Token: 0x0600C1F6 RID: 49654 RVA: 0x00541688 File Offset: 0x0053F888
		// (remove) Token: 0x0600C1F7 RID: 49655 RVA: 0x005416C0 File Offset: 0x0053F8C0
		public sealed override event Action<float> TemperatureChangedEvent;

		// Token: 0x1400030A RID: 778
		// (add) Token: 0x0600C1F8 RID: 49656 RVA: 0x005416F8 File Offset: 0x0053F8F8
		// (remove) Token: 0x0600C1F9 RID: 49657 RVA: 0x00541730 File Offset: 0x0053F930
		public sealed override event Action<float> PoisonChangedEvent;

		// Token: 0x1400030B RID: 779
		// (add) Token: 0x0600C1FA RID: 49658 RVA: 0x00541768 File Offset: 0x0053F968
		// (remove) Token: 0x0600C1FB RID: 49659 RVA: 0x005417A0 File Offset: 0x0053F9A0
		public sealed override event Action<EBodyPart, EDamageType> BodyPartDestroyedEvent;

		// Token: 0x1400030C RID: 780
		// (add) Token: 0x0600C1FC RID: 49660 RVA: 0x005417D8 File Offset: 0x0053F9D8
		// (remove) Token: 0x0600C1FD RID: 49661 RVA: 0x00541810 File Offset: 0x0053FA10
		public sealed override event Action<EBodyPart, ValueStruct> BodyPartRestoredEvent;

		// Token: 0x1400030D RID: 781
		// (add) Token: 0x0600C1FE RID: 49662 RVA: 0x00541848 File Offset: 0x0053FA48
		// (remove) Token: 0x0600C1FF RID: 49663 RVA: 0x00541880 File Offset: 0x0053FA80
		public sealed override event Action<IEffect> HealerDoneEvent;

		// Token: 0x1400030E RID: 782
		// (add) Token: 0x0600C200 RID: 49664 RVA: 0x005418B8 File Offset: 0x0053FAB8
		// (remove) Token: 0x0600C201 RID: 49665 RVA: 0x005418F0 File Offset: 0x0053FAF0
		public sealed override event Action<EDamageType> DiedEvent;

		// Token: 0x1400030F RID: 783
		// (add) Token: 0x0600C202 RID: 49666 RVA: 0x00541928 File Offset: 0x0053FB28
		// (remove) Token: 0x0600C203 RID: 49667 RVA: 0x00541960 File Offset: 0x0053FB60
		public sealed override event Action<Vector3, float, float> BurnEyesEvent;

		// Token: 0x14000310 RID: 784
		// (add) Token: 0x0600C204 RID: 49668 RVA: 0x00541998 File Offset: 0x0053FB98
		// (remove) Token: 0x0600C205 RID: 49669 RVA: 0x005419D0 File Offset: 0x0053FBD0
		public event Action<Player, IPlayer> OnApplyDamageByPlayer;

		// Token: 0x17001EE9 RID: 7913
		// (set) Token: 0x0600C206 RID: 49670 RVA: 0x001F8A08 File Offset: 0x001F6C08
		public override float FallSafeHeight
		{
			set
			{
				this.FallSafeHeight_1 = value;
			}
		}

		// Token: 0x0600C207 RID: 49671 RVA: 0x00541A08 File Offset: 0x0053FC08
		public ActiveHealthController(Player player, Profile.ProfileHealthClass profileHealth, InventoryController inventory, SkillManager skills)
		{
			this.Player = player;
			base.IsAlive = true;
			this.InventoryController_0 = inventory;
			this.SkillManager_0 = skills;
			this.HealthValue_0 = new HealthValue(profileHealth.Energy);
			this.HealthValue_1 = new HealthValue(profileHealth.Hydration);
			this.HealthValue_2 = new GClass3062(profileHealth.Temperature);
			this.HealthValue_3 = new HealthValue(profileHealth.Poison);
			base.UpdateTime = (profileHealth.UpdateTime ?? EFTDateTimeClass.UtcNowUnixInt);
			foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair in profileHealth.BodyParts)
			{
				EBodyPart ebodyPart;
				Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass;
				keyValuePair.Deconstruct(out ebodyPart, out profileBodyPartHealthClass);
				EBodyPart bodyPart = ebodyPart;
				Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass2 = profileBodyPartHealthClass;
				base.method_2(bodyPart, new GClass3009<ActiveHealthController.GClass3008>.BodyPartState
				{
					Health = new HealthValue(profileBodyPartHealthClass2.Health)
				});
			}
			foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair in profileHealth.BodyParts)
			{
				EBodyPart ebodyPart;
				Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass;
				keyValuePair.Deconstruct(out ebodyPart, out profileBodyPartHealthClass);
				EBodyPart bodyPart2 = ebodyPart;
				Profile.ProfileHealthClass.ProfileBodyPartHealthClass profileBodyPartHealthClass3 = profileBodyPartHealthClass;
				if (profileBodyPartHealthClass3.Effects != null)
				{
					foreach (KeyValuePair<string, Profile.ProfileHealthClass.GClass2206> keyValuePair2 in profileBodyPartHealthClass3.Effects)
					{
						string text;
						Profile.ProfileHealthClass.GClass2206 gclass;
						keyValuePair2.Deconstruct(out text, out gclass);
						string effectType = text;
						Profile.ProfileHealthClass.GClass2206 restoreInfo = gclass;
						ActiveHealthController.GClass3008.Create(this, effectType, bodyPart2, restoreInfo);
					}
				}
			}
		}

		// Token: 0x0600C208 RID: 49672 RVA: 0x00541BE0 File Offset: 0x0053FDE0
		public override void SetEncumbered(bool encumbered)
		{
			if (encumbered && this.EncumberedEffect == null)
			{
				this.EncumberedEffect = this.AddEffect<ActiveHealthController.Encumbered>(EBodyPart.Chest, null, null, null, null, null);
				return;
			}
			if (this.EncumberedEffect != null)
			{
				this.EncumberedEffect.ForceRemove();
				this.EncumberedEffect = null;
			}
		}

		// Token: 0x0600C209 RID: 49673 RVA: 0x00541C48 File Offset: 0x0053FE48
		public override void SetOverEncumbered(bool encumbered)
		{
			if (encumbered && this.OverEncumberedEffect == null)
			{
				this.OverEncumberedEffect = this.AddEffect<ActiveHealthController.OverEncumbered>(EBodyPart.Chest, null, null, null, null, null);
				return;
			}
			if (this.OverEncumberedEffect != null)
			{
				this.OverEncumberedEffect.ForceRemove();
				this.OverEncumberedEffect = null;
			}
		}

		// Token: 0x0600C20A RID: 49674 RVA: 0x00541CB0 File Offset: 0x0053FEB0
		public T method_14<T>(EBodyPart bodyPart, Item effectSourceItem, float? strength = null, float? delay = null, float? duration = null, float? residueTime = null, Action<T> initCallback = null) where T : ActiveHealthController.GClass3008, GInterface332, new()
		{
			ActiveHealthController.Class2227<T> @class = new ActiveHealthController.Class2227<T>();
			@class.effectSourceItem = effectSourceItem;
			T t = base.method_5<T>(bodyPart).Where(new Func<T, bool>(@class.method_0)).FirstOrDefault<T>();
			if (t != null)
			{
				if (initCallback != null)
				{
					initCallback(t);
				}
				t.UpdateWithSameOne(strength ?? 1f);
				return t;
			}
			return this.AddEffect<T>(bodyPart, delay, duration, residueTime, strength, initCallback);
		}

		// Token: 0x0600C20B RID: 49675 RVA: 0x00541D34 File Offset: 0x0053FF34
		public TEffect AddEffect<TEffect>(EBodyPart bodyPart, float? delayTime = null, float? workTime = null, float? residueTime = null, float? strength = null, Action<TEffect> initCallback = null) where TEffect : ActiveHealthController.GClass3008, new()
		{
			ActiveHealthController.Class2228<TEffect> @class = new ActiveHealthController.Class2228<TEffect>();
			@class.bodyPart = bodyPart;
			@class.initCallback = initCallback;
			if (!typeof(GInterface331).IsAssignableFrom(typeof(TEffect)) && !typeof(GInterface332).IsAssignableFrom(typeof(TEffect)))
			{
				TEffect teffect = base.FindExistingEffect<TEffect>(@class.bodyPart);
				if (teffect != null)
				{
					teffect.AddWorkTime(workTime, false);
					if (strength != null)
					{
						float? num = strength;
						float strength2 = teffect.Strength;
						if (num.GetValueOrDefault() > strength2 & num != null)
						{
							teffect.SetStrength(strength.Value);
						}
					}
					return teffect;
				}
			}
			TEffect[] array = base.IReadOnlyList_0.Where(new Func<ActiveHealthController.GClass3008, bool>(@class.method_0)).Cast<TEffect>().ToArray<TEffect>();
			for (int i = 0; i < array.Length; i++)
			{
				array[i].ForceRemove();
			}
			return ActiveHealthController.GClass3008.Create<TEffect>(this, @class.bodyPart, delayTime, workTime, residueTime, strength, new int?(base.UpdateTime), new Action<ActiveHealthController.GClass3008>(@class.method_1));
		}

		// Token: 0x0600C20C RID: 49676 RVA: 0x00541E60 File Offset: 0x00540060
		public void PauseAllEffects()
		{
			ActiveHealthController.Class2229 @class = new ActiveHealthController.Class2229();
			@class.activeHealthController_0 = this;
			@class.pausedEffects = new List<ActiveHealthController.GClass3008>();
			@class.pausedEffectsInfo = new List<PausedEffectsStruct>();
			for (int i = this.List_1.Count - 1; i >= 0; i--)
			{
				@class.pausedEffects.Add(this.List_1[i]);
				PausedEffectsStruct item = this.Gclass835_0.Withdraw();
				item.SaveInfo(this.List_1[i].Id, this.List_1[i].HealthController, this.List_1[i].Type, this.List_1[i].BodyPart, this.List_1[i].Strength, this.List_1[i].CurrentStrength, this.List_1[i].DelayTime, this.List_1[i].StateTime, this.List_1[i].WorkStateTime, this.List_1[i].BuildUpTime, this.List_1[i].ResidueStateTime, this.List_1[i].State);
				base.method_0(this.List_1[i]);
				this.List_1[i].PauseEffect();
				@class.pausedEffectsInfo.Add(item);
			}
			this.Action_2 = new Action(@class.method_0);
		}

		// Token: 0x0600C20D RID: 49677 RVA: 0x00541FE8 File Offset: 0x005401E8
		public void TryApplyStartupBuff()
		{
			string defaultStimulatorBuff = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.ProfileHealthSettings.DefaultStimulatorBuff;
			this.DoExternalBuff(defaultStimulatorBuff, 1f);
		}

		// Token: 0x0600C20E RID: 49678 RVA: 0x00542014 File Offset: 0x00540214
		public void TryDoExternalBuff(string buffName)
		{
			ActiveHealthController.Class2230 @class = new ActiveHealthController.Class2230();
			@class.buffName = buffName;
			if (base.FindActiveEffects<ActiveHealthController.Stimulator>(EBodyPart.Common).Select(new Func<ActiveHealthController.Stimulator, string>(ActiveHealthController.Class2225.class2225_0.method_0)).Any(new Func<string, bool>(@class.method_0)))
			{
				return;
			}
			this.DoExternalBuff(@class.buffName, 0f);
		}

		// Token: 0x0600C20F RID: 49679 RVA: 0x00542080 File Offset: 0x00540280
		public void DoExternalBuff(string buffName, float delay = 0f)
		{
			ActiveHealthController.Class2231 @class = new ActiveHealthController.Class2231();
			@class.buffName = buffName;
			if (!string.IsNullOrEmpty(@class.buffName) && GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.Stimulator.Buffs.ContainsKey(@class.buffName))
			{
				this.method_14<ActiveHealthController.Stimulator>(EBodyPart.Head, null, new float?(1f), new float?(delay), null, null, new Action<ActiveHealthController.Stimulator>(@class.method_0));
				return;
			}
		}

		// Token: 0x0600C210 RID: 49680 RVA: 0x00542100 File Offset: 0x00540300
		public void DoPainKiller()
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.AddEffect<ActiveHealthController.PainKiller>(EBodyPart.Head, null, null, null, null, null);
		}

		// Token: 0x0600C211 RID: 49681 RVA: 0x00542144 File Offset: 0x00540344
		public void DoScavRegeneration(float regenerationPerMin)
		{
			if (regenerationPerMin.Positive() && base.IsAlive)
			{
				EBodyPart bodyPart = EBodyPart.Head;
				float? strength = new float?(regenerationPerMin);
				this.AddEffect<ActiveHealthController.ScavRegeneration>(bodyPart, null, null, null, strength, null);
				return;
			}
		}

		// Token: 0x0600C212 RID: 49682 RVA: 0x00542190 File Offset: 0x00540390
		public void RestoreFullHealth()
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.AddEffect<ActiveHealthController.FullHealthRegenerationEffect>(EBodyPart.Head, null, new float?(0f), null, null, null);
		}

		// Token: 0x0600C213 RID: 49683 RVA: 0x001F8A11 File Offset: 0x001F6C11
		public T method_15<T>(EBodyPart bodyPart) where T : ActiveHealthController.GClass3008
		{
			T t = base.FindExistingEffect<T>(bodyPart);
			T t2 = t;
			if (t2 == null)
			{
				return t;
			}
			t2.ForceRemove();
			return t;
		}

		// Token: 0x0600C214 RID: 49684 RVA: 0x001F8A2A File Offset: 0x001F6C2A
		public T method_16<T>(EBodyPart bodyPart) where T : ActiveHealthController.GClass3008
		{
			T t = base.FindActiveEffect<T>(bodyPart);
			T t2 = t;
			if (t2 == null)
			{
				return t;
			}
			t2.ForceResidue();
			return t;
		}

		// Token: 0x0600C215 RID: 49685 RVA: 0x001F8A43 File Offset: 0x001F6C43
		public void RemoveNegativeEffects(EBodyPart bodyPart)
		{
			this.method_19(bodyPart, new Func<ActiveHealthController.GClass3008, bool>(ActiveHealthController.Class2225.class2225_0.method_1));
		}

		// Token: 0x0600C216 RID: 49686 RVA: 0x001F8A6B File Offset: 0x001F6C6B
		public void RemoveMedEffect()
		{
			this.method_19(EBodyPart.Common, new Func<ActiveHealthController.GClass3008, bool>(ActiveHealthController.Class2225.class2225_0.method_2));
		}

		// Token: 0x0600C217 RID: 49687 RVA: 0x001F8A93 File Offset: 0x001F6C93
		public void method_17(EBodyPart bodyPart)
		{
			this.method_19(bodyPart, new Func<ActiveHealthController.GClass3008, bool>(ActiveHealthController.Class2225.class2225_0.method_3));
		}

		// Token: 0x0600C218 RID: 49688 RVA: 0x001F8ABB File Offset: 0x001F6CBB
		public void method_18()
		{
			this.method_16<ActiveHealthController.Intoxication>(ActiveHealthController.Intoxication.DefaultBodyPart);
			this.method_16<ActiveHealthController.LethalIntoxication>(ActiveHealthController.LethalIntoxication.DefaultBodyPart);
		}

		// Token: 0x0600C219 RID: 49689 RVA: 0x005421D4 File Offset: 0x005403D4
		public void method_19(EBodyPart bodyPart, Func<ActiveHealthController.GClass3008, bool> predicate)
		{
			for (int i = base.IReadOnlyList_0.Count - 1; i >= 0; i--)
			{
				if (i < base.IReadOnlyList_0.Count)
				{
					ActiveHealthController.GClass3008 gclass = base.IReadOnlyList_0[i];
					if (gclass.FromBodyPart(bodyPart) && gclass.Existing && predicate(gclass))
					{
						gclass.ForceResidue();
					}
				}
			}
		}

		// Token: 0x0600C21A RID: 49690 RVA: 0x00542234 File Offset: 0x00540434
		public void SetDamageCoeff(float value)
		{
			base.DamageCoeff = value;
			foreach (GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState in base.Dictionary_0.Values)
			{
				bodyPartState.Health.DownMult = value;
			}
			this.method_41();
		}

		// Token: 0x0600C21B RID: 49691 RVA: 0x001F8AD5 File Offset: 0x001F6CD5
		public void SetStaminaCoeff(float value)
		{
			this.StaminaCoeff = value;
			this.method_42();
		}

		// Token: 0x0600C21C RID: 49692 RVA: 0x001F8AE4 File Offset: 0x001F6CE4
		public void method_20(float value)
		{
			base.DamageMultiplier *= value;
			this.method_45();
		}

		// Token: 0x0600C21D RID: 49693 RVA: 0x005422A0 File Offset: 0x005404A0
		public bool TryApplySideEffects(DamageInfoStruct damage, EBodyPart bodyPart, out SideEffectComponent sideEffectComponent)
		{
			ActiveHealthController.Class2232 @class = new ActiveHealthController.Class2232();
			@class.bodyPart = bodyPart;
			sideEffectComponent = null;
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return false;
			}
			@class.weapon = damage.Weapon;
			if (@class.weapon == null)
			{
				return false;
			}
			if (@class.weapon.TryGetItemComponent<SideEffectComponent>(out @class.sideEffect) && !@class.sideEffect.IsEmpty)
			{
				this.method_14<ActiveHealthController.Stimulator>(EBodyPart.Head, @class.weapon, null, null, null, null, new Action<ActiveHealthController.Stimulator>(@class.method_0));
				@class.sideEffect.Value -= 1f;
				@class.weapon.RaiseRefreshEvent(false, false);
				sideEffectComponent = @class.sideEffect;
				return true;
			}
			return false;
		}

		// Token: 0x0600C21E RID: 49694 RVA: 0x00542380 File Offset: 0x00540580
		public float ApplyDamage(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
		{
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return 0f;
			}
			if (this.Player.AIData.IsAI && this.Player.AIData.BotOwner.Settings.FileSettings.Mind.MUTUAL_IGNORE_FRIENDLY_FIRE && damageInfo.Player != null && damageInfo.Player.IsAI && damageInfo.Player.AIData.BotOwner.Settings.FileSettings.Mind.MUTUAL_IGNORE_FRIENDLY_FIRE)
			{
				return 0f;
			}
			if (base.DamageMultiplier > 1f || bodyPart != EBodyPart.Head || !damageInfo.DamageType.IsEnemyDamage())
			{
				damage *= base.DamageMultiplier;
			}
			if (damageInfo.DamageType.IsEnvironmental())
			{
				damage *= GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.ProfileHealthSettings.BodyPartsSettings[bodyPart].EnvironmentDamageMultiplier;
			}
			EDamageType damageType = damageInfo.DamageType;
			GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[bodyPart];
			float num = bodyPartState.Health.Current;
			float current = base.GetBodyPartHealth(EBodyPart.Common, false).Current;
			this.ChangeHealth(bodyPart, -damage, damageInfo);
			this.method_43(bodyPart, damage, damageInfo);
			Action<EBodyPart, float, DamageInfoStruct> applyDamageEvent = this.ApplyDamageEvent;
			if (applyDamageEvent != null)
			{
				applyDamageEvent(bodyPart, damage, damageInfo);
			}
			if (damageInfo.DamageType.IsEnemyDamage())
			{
				Action<Player, IPlayer> onApplyDamageByPlayer = this.OnApplyDamageByPlayer;
				if (onApplyDamageByPlayer != null)
				{
					Player player = this.Player;
					IPlayerOwner player2 = damageInfo.Player;
					onApplyDamageByPlayer(player, (player2 != null) ? player2.iPlayer : null);
				}
			}
			if (!bodyPartState.IsDestroyed && bodyPartState.Health.AtMinimum)
			{
				this.DestroyBodyPart(bodyPart, damageType);
			}
			if (bodyPartState.IsDestroyed)
			{
				this.method_24(bodyPart, damageType);
			}
			if (!damageType.IsSelfInflicted())
			{
				float num2 = Mathf.Max(0f, damage - num);
				if (num2 > 0f)
				{
					float num3 = 0f;
					foreach (KeyValuePair<EBodyPart, GClass3009<ActiveHealthController.GClass3008>.BodyPartState> keyValuePair in base.Dictionary_0)
					{
						EBodyPart ebodyPart;
						GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState2;
						keyValuePair.Deconstruct(out ebodyPart, out bodyPartState2);
						EBodyPart ebodyPart2 = ebodyPart;
						GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState3 = bodyPartState2;
						if (ebodyPart2 != bodyPart && !bodyPartState3.IsDestroyed)
						{
							num3 += base.GetBodyPartHealth(ebodyPart2, false).Maximum;
						}
					}
					float num4 = num2 * Singleton<BackendConfigSettingsClass>.Instance.OverDamageFactor[bodyPart];
					DamageInfoStruct overDamage = damageInfo.GetOverDamage(bodyPart);
					foreach (KeyValuePair<EBodyPart, GClass3009<ActiveHealthController.GClass3008>.BodyPartState> keyValuePair in base.Dictionary_0)
					{
						EBodyPart ebodyPart;
						GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState2;
						keyValuePair.Deconstruct(out ebodyPart, out bodyPartState2);
						EBodyPart ebodyPart3 = ebodyPart;
						GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState4 = bodyPartState2;
						if (ebodyPart3 != bodyPart && !bodyPartState4.IsDestroyed)
						{
							float overDamageReceivedMultiplier = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.ProfileHealthSettings.BodyPartsSettings[ebodyPart3].OverDamageReceivedMultiplier;
							this.ChangeHealth(ebodyPart3, Mathf.Min(-num4 * bodyPartState4.Health.Maximum / num3 * overDamageReceivedMultiplier, 0f), overDamage);
							if (bodyPartState4.Health.AtMinimum)
							{
								this.DestroyBodyPart(ebodyPart3, damageType);
							}
						}
					}
				}
				if (damage >= 1f && damageType != EDamageType.Barbed)
				{
					this.method_27(bodyPart, 0f, 0f, Mathf.Clamp(15f * damage / bodyPartState.Health.Maximum, 1f, 10f), new float?(Mathf.Clamp(damage / bodyPartState.Health.Maximum * 2f, 0.33f, 2f)));
				}
				if (damageType == EDamageType.Btr)
				{
					this.DoStun(12f, 1f);
				}
				GClass3019 effects = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects;
				float num5 = damage / bodyPartState.Health.Maximum;
				bool flag = false;
				if (!this.method_23() && !damageInfo.BleedBlock)
				{
					float cap = 1f + this.SkillManager_0.VitalityBuffBleedChanceRed;
					BackendConfigSettingsClass.SeasonActivity seasonActivityConfig = Singleton<BackendConfigSettingsClass>.Instance.SeasonActivityConfig;
					BackendConfigSettingsClass.SeasonActivity.InfectionHalloween infectionHalloween = (seasonActivityConfig != null) ? seasonActivityConfig.InfectionHalloweenConfig : null;
					float num6 = (!damageInfo.HaveOwner || !damageInfo.Player.IsZombie || infectionHalloween == null || !infectionHalloween.Enabled) ? 1f : infectionHalloween.ZombieBleedMul;
					if ((damageType.IsWeaponInduced() || damageType == EDamageType.GrenadeFragment) && effects.HeavyBleeding.Probability.Try(num5 * num6, cap, damageInfo.HeavyBleedingDelta))
					{
						flag = true;
						this.DoBleed<ActiveHealthController.HeavyBleeding>(bodyPart);
					}
					else if (base.FindExistingEffect<GInterface340>(bodyPart) == null && effects.LightBleeding.Probability.Try(num5 * num6, cap, damageInfo.LightBleedingDelta))
					{
						flag = true;
						this.DoBleed<ActiveHealthController.LightBleeding>(bodyPart);
					}
				}
				if (flag)
				{
					this.method_21(damageType, damageInfo, bodyPart);
				}
				if ((damageType == EDamageType.Fall) ? effects.Fracture.FallingProbability.Try(num5, 1f + this.SkillManager_0.HealthBreakChanceRed, 0f) : effects.Fracture.BulletHitProbability.Try(num5, 1f + this.SkillManager_0.HealthBreakChanceRed, 0f))
				{
					this.DoFracture(bodyPart);
				}
			}
			ValueStruct bodyPartHealth = base.GetBodyPartHealth(EBodyPart.Common, false);
			if (bodyPartHealth.AtMinimum)
			{
				this.Kill(damageType);
			}
			else if (bodyPartHealth.Current <= GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.LowEdgeHealth.StartCommonHealth)
			{
				this.AddEffect<ActiveHealthController.LowEdgeHealth>(EBodyPart.Head, null, null, null, null, null);
			}
			float current2 = base.GetBodyPartHealth(EBodyPart.Common, false).Current;
			return current - current2;
		}

		// Token: 0x0600C21F RID: 49695 RVA: 0x001F8AFA File Offset: 0x001F6CFA
		public void method_21(EDamageType damageType, DamageInfoStruct damageInfo, EBodyPart bodyPart)
		{
			if (!damageInfo.HaveOwner || !damageInfo.Player.IsZombie)
			{
				return;
			}
			if (damageType != EDamageType.Melee)
			{
				return;
			}
			this.DoZombieInfection(bodyPart);
		}

		// Token: 0x0600C220 RID: 49696 RVA: 0x00542930 File Offset: 0x00540B30
		public bool method_22(EStimulatorBuffType buffType)
		{
			ActiveHealthController.Class2233 @class = new ActiveHealthController.Class2233();
			@class.buffType = buffType;
			return base.FindActiveEffects<ActiveHealthController.Stimulator>(EBodyPart.Common).Any(new Func<ActiveHealthController.Stimulator, bool>(@class.method_0));
		}

		// Token: 0x0600C221 RID: 49697 RVA: 0x001F8B26 File Offset: 0x001F6D26
		public bool method_23()
		{
			return this.method_22(EStimulatorBuffType.RemoveAllBloodLosses);
		}

		// Token: 0x0600C222 RID: 49698 RVA: 0x001F8B30 File Offset: 0x001F6D30
		public override string[] ActiveBuffsNames()
		{
			return base.FindActiveEffects<ActiveHealthController.Stimulator>(EBodyPart.Common).Select(new Func<ActiveHealthController.Stimulator, string>(ActiveHealthController.Class2225.class2225_0.method_4)).ToArray<string>();
		}

		// Token: 0x0600C223 RID: 49699 RVA: 0x00542964 File Offset: 0x00540B64
		public void DestroyBodyPart(EBodyPart bodyPart, EDamageType damageType)
		{
			GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[bodyPart];
			if (!bodyPartState.IsDestroyed)
			{
				bodyPartState.IsDestroyed = true;
				this.method_44(bodyPart, damageType);
				Action<EBodyPart, EDamageType> bodyPartDestroyedEvent = this.BodyPartDestroyedEvent;
				if (bodyPartDestroyedEvent != null)
				{
					bodyPartDestroyedEvent(bodyPart, damageType);
				}
			}
			this.method_24(bodyPart, damageType);
		}

		// Token: 0x0600C224 RID: 49700 RVA: 0x001F8B62 File Offset: 0x001F6D62
		public void method_24(EBodyPart bodyPart, EDamageType damageType)
		{
			if (damageType.IsBleeding())
			{
				return;
			}
			if (bodyPart == EBodyPart.Head || bodyPart == EBodyPart.Chest)
			{
				this.Kill(damageType);
			}
		}

		// Token: 0x0600C225 RID: 49701 RVA: 0x001F8B7B File Offset: 0x001F6D7B
		public void Heal(EBodyPart bodyPart, float value)
		{
		}

		// Token: 0x0600C226 RID: 49702 RVA: 0x005429B0 File Offset: 0x00540BB0
		public bool RestoreBodyPart(EBodyPart bodyPart, float healthPenalty)
		{
			if (bodyPart != EBodyPart.Head)
			{
				if (bodyPart != EBodyPart.Chest)
				{
					GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[bodyPart];
					if (!bodyPartState.IsDestroyed)
					{
						return false;
					}
					HealthValue health = bodyPartState.Health;
					bodyPartState.IsDestroyed = false;
					healthPenalty += (1f - healthPenalty) * this.SkillManager_0.SurgeryReducePenalty;
					bodyPartState.Health = new HealthValue(1f, Mathf.Max(1f, Mathf.Ceil(bodyPartState.Health.Maximum * healthPenalty)), 0f);
					this.method_44(bodyPart, EDamageType.Medicine);
					this.method_36(bodyPart);
					Action<EBodyPart, ValueStruct> bodyPartRestoredEvent = this.BodyPartRestoredEvent;
					if (bodyPartRestoredEvent != null)
					{
						bodyPartRestoredEvent(bodyPart, health.CurrentAndMaximum);
					}
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600C227 RID: 49703 RVA: 0x00542A70 File Offset: 0x00540C70
		public bool FullRestoreBodyPart(EBodyPart bodyPart)
		{
			GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[bodyPart];
			bodyPartState.IsDestroyed = false;
			this.method_17(bodyPart);
			bodyPartState.Health = new HealthValue(bodyPartState.Health.Maximum, bodyPartState.Health.Maximum, 0f);
			this.method_44(bodyPart, EDamageType.Undefined);
			this.method_36(bodyPart);
			return true;
		}

		// Token: 0x0600C228 RID: 49704 RVA: 0x001F8B7D File Offset: 0x001F6D7D
		public void Kill(EDamageType damageType)
		{
			if (!base.IsAlive)
			{
				return;
			}
			base.IsAlive = false;
			this.method_35(damageType);
			Action<EDamageType> diedEvent = this.DiedEvent;
			if (diedEvent == null)
			{
				return;
			}
			diedEvent(damageType);
		}

		// Token: 0x0600C229 RID: 49705 RVA: 0x00542AD0 File Offset: 0x00540CD0
		public void ChangeHealth(EBodyPart bodyPart, float value, DamageInfoStruct damageInfo)
		{
			if (!base.IsAlive)
			{
				return;
			}
			GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[bodyPart];
			if (bodyPartState.IsDestroyed)
			{
				return;
			}
			bodyPartState.Health.Current += value;
			float lastDiff = bodyPartState.Health.LastDiff;
			if (lastDiff.IsZero())
			{
				return;
			}
			this.method_36(bodyPart);
			Action<EBodyPart, float, DamageInfoStruct> healthChangedEvent = this.HealthChangedEvent;
			if (healthChangedEvent != null)
			{
				healthChangedEvent(bodyPart, lastDiff, damageInfo);
			}
			if (lastDiff.Positive() && Singleton<BotEventHandler>.Instantiated)
			{
				Singleton<BotEventHandler>.Instance.PlayerHealing(this.Player);
			}
		}

		// Token: 0x0600C22A RID: 49706 RVA: 0x00542B60 File Offset: 0x00540D60
		public void ChangeEnergy(float value)
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.HealthValue_0.Current += value;
			float lastDiff = this.HealthValue_0.LastDiff;
			if (lastDiff.IsZero())
			{
				return;
			}
			this.method_37();
			Action<float> energyChangedEvent = this.EnergyChangedEvent;
			if (energyChangedEvent != null)
			{
				energyChangedEvent(lastDiff);
			}
			if (this.HealthValue_0.AtMinimum && !base.Boolean_0)
			{
				this.AddEffect<ActiveHealthController.Exhaustion>(EBodyPart.Head, null, null, null, null, null);
			}
		}

		// Token: 0x0600C22B RID: 49707 RVA: 0x00542BF8 File Offset: 0x00540DF8
		public void ChangeHydration(float value)
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.HealthValue_1.Current += value;
			float lastDiff = this.HealthValue_1.LastDiff;
			if (lastDiff.IsZero())
			{
				return;
			}
			this.method_38();
			Action<float> hydrationChangedEvent = this.HydrationChangedEvent;
			if (hydrationChangedEvent != null)
			{
				hydrationChangedEvent(lastDiff);
			}
			if (this.HealthValue_1.AtMinimum && !base.Boolean_0)
			{
				this.AddEffect<ActiveHealthController.Dehydration>(EBodyPart.Stomach, null, null, null, null, null);
			}
		}

		// Token: 0x0600C22C RID: 49708 RVA: 0x00542C90 File Offset: 0x00540E90
		public void method_25(float value)
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.HealthValue_2.Current += value;
			if (this.HealthValue_2.LastDiff.IsZero())
			{
				return;
			}
			this.method_39();
			Action<float> temperatureChangedEvent = this.TemperatureChangedEvent;
			if (temperatureChangedEvent == null)
			{
				return;
			}
			temperatureChangedEvent(this.HealthValue_2.Current);
		}

		// Token: 0x0600C22D RID: 49709 RVA: 0x00542CF0 File Offset: 0x00540EF0
		public void method_26(float value)
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.HealthValue_3.Current += value;
			if (this.HealthValue_3.LastDiff.IsZero())
			{
				return;
			}
			this.method_40();
			Action<float> poisonChangedEvent = this.PoisonChangedEvent;
			if (poisonChangedEvent == null)
			{
				return;
			}
			poisonChangedEvent(this.HealthValue_3.Current);
		}

		// Token: 0x0600C22E RID: 49710 RVA: 0x00542D50 File Offset: 0x00540F50
		public void DoEventEffect()
		{
			this.AddEffect<ActiveHealthController.MisfireEffect>(EBodyPart.Head, new float?(0f), null, null, null, null);
			this.AddEffect<ActiveHealthController.PanicEffect>(EBodyPart.Head, new float?(0f), null, null, null, null);
		}

		// Token: 0x0600C22F RID: 49711 RVA: 0x00542DBC File Offset: 0x00540FBC
		public void AddMisfireEffect(float? workTime = null, bool reapply = true)
		{
			if (reapply)
			{
				this.method_15<ActiveHealthController.MisfireEffect>(EBodyPart.Head);
			}
			this.AddEffect<ActiveHealthController.MisfireEffect>(EBodyPart.Head, new float?(0f), workTime, null, null, null);
		}

		// Token: 0x0600C230 RID: 49712 RVA: 0x00542DFC File Offset: 0x00540FFC
		public void AddStaminaZeroffect(float? workTime = null)
		{
			this.AddEffect<ActiveHealthController.StaminaZero>(EBodyPart.Head, new float?(0f), workTime, null, null, null);
		}

		// Token: 0x0600C231 RID: 49713 RVA: 0x001F8BA7 File Offset: 0x001F6DA7
		public void RemoveMisfireEffect()
		{
			this.method_15<ActiveHealthController.MisfireEffect>(EBodyPart.Head);
		}

		// Token: 0x0600C232 RID: 49714 RVA: 0x001F8BB1 File Offset: 0x001F6DB1
		public void method_27(EBodyPart bodyPart, float delayTime, float workTime, float residueTime, float? strength = null)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				this.AddEffect<ActiveHealthController.Pain>(bodyPart, new float?(delayTime), new float?(workTime), new float?(residueTime), strength, null);
				return;
			}
		}

		// Token: 0x0600C233 RID: 49715 RVA: 0x001F8BE7 File Offset: 0x001F6DE7
		public void DoBleed(bool isHeavy, EBodyPart bodyPart)
		{
			if (isHeavy)
			{
				this.DoBleed<ActiveHealthController.HeavyBleeding>(bodyPart);
				return;
			}
			this.DoBleed<ActiveHealthController.LightBleeding>(bodyPart);
		}

		// Token: 0x0600C234 RID: 49716 RVA: 0x00542E30 File Offset: 0x00541030
		public void DoBleed<TBleedType>(EBodyPart bodyPart) where TBleedType : ActiveHealthController.Bleeding, new()
		{
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return;
			}
			if (base.FindExistingEffect<TBleedType>(bodyPart) != null)
			{
				return;
			}
			this.method_15<ActiveHealthController.Bleeding>(bodyPart);
			this.method_15<ActiveHealthController.Wound>(bodyPart);
			this.AddEffect<TBleedType>(bodyPart, null, null, null, null, null);
		}

		// Token: 0x0600C235 RID: 49717 RVA: 0x00542EA0 File Offset: 0x005410A0
		public ActiveHealthController.GClass3008 DoIntoxication()
		{
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return null;
			}
			if (this.method_22(EStimulatorBuffType.Antidote))
			{
				return null;
			}
			if (this.SkillManager_0.ImmunityAvoidPoisonChance.Roll())
			{
				return null;
			}
			return this.AddEffect<ActiveHealthController.Intoxication>(ActiveHealthController.Intoxication.DefaultBodyPart, null, null, null, null, null);
		}

		// Token: 0x0600C236 RID: 49718 RVA: 0x00542F14 File Offset: 0x00541114
		public ActiveHealthController.GClass3008 DoLethalIntoxication(float delay, float duration)
		{
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return null;
			}
			if (this.method_22(EStimulatorBuffType.Antidote))
			{
				return null;
			}
			if (this.SkillManager_0.ImmunityAvoidPoisonChance.Roll())
			{
				return null;
			}
			return this.AddEffect<ActiveHealthController.LethalIntoxication>(ActiveHealthController.LethalIntoxication.DefaultBodyPart, new float?(delay), new float?(duration), null, null, null);
		}

		// Token: 0x0600C237 RID: 49719 RVA: 0x00542F84 File Offset: 0x00541184
		public void DoRadExposure()
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				this.AddEffect<ActiveHealthController.RadExposure>(EBodyPart.Stomach, null, null, null, null, null);
				return;
			}
		}

		// Token: 0x0600C238 RID: 49720 RVA: 0x00542FD4 File Offset: 0x005411D4
		public void DoStun(float maxTime, float normalizedStrength)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				float value = ActiveHealthController.Stun.StunBuildUpTime + maxTime * normalizedStrength * this.Player.BlindnessDuration;
				this.AddEffect<ActiveHealthController.Stun>(EBodyPart.Head, new float?(0f), new float?(value), null, new float?(normalizedStrength), null);
				return;
			}
		}

		// Token: 0x0600C239 RID: 49721 RVA: 0x00543038 File Offset: 0x00541238
		public void DoPermanentHealthBoost(float bodyPartHpPerSecond)
		{
			if (!base.IsAlive)
			{
				return;
			}
			this.AddEffect<ActiveHealthController.HealthBoost>(EBodyPart.Head, null, null, null, new float?(bodyPartHpPerSecond), null);
		}

		// Token: 0x0600C23A RID: 49722 RVA: 0x00543078 File Offset: 0x00541278
		public void DoFracture(EBodyPart bodyPart)
		{
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return;
			}
			if (bodyPart != EBodyPart.LeftArm && bodyPart != EBodyPart.RightArm && bodyPart != EBodyPart.LeftLeg && bodyPart != EBodyPart.RightLeg)
			{
				return;
			}
			if (base.Dictionary_0[bodyPart].IsDestroyed)
			{
				return;
			}
			this.AddEffect<ActiveHealthController.Fracture>(bodyPart, new float?(0f), null, null, null, null);
		}

		// Token: 0x0600C23B RID: 49723 RVA: 0x005430F0 File Offset: 0x005412F0
		public override void AddFatigue()
		{
			ActiveHealthController.ChronicStaminaFatigue chronicStaminaFatigue = base.FindActiveEffect<ActiveHealthController.ChronicStaminaFatigue>(EBodyPart.Chest);
			EBodyPart bodyPart = EBodyPart.Chest;
			float? strength = new float?((chronicStaminaFatigue != null) ? (chronicStaminaFatigue.Strength + 1f) : 1f);
			float? workTime = new float?(GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.ChronicStaminaFatigue.WorkingTime);
			this.AddEffect<ActiveHealthController.ChronicStaminaFatigue>(bodyPart, null, workTime, null, strength, null);
		}

		// Token: 0x0600C23C RID: 49724 RVA: 0x0054315C File Offset: 0x0054135C
		public override void AddImmunityNotificationEffect()
		{
			this.AddEffect<ActiveHealthController.ImmunityPreventedNegativeEffect>(EBodyPart.Chest, null, null, null, null, null);
		}

		// Token: 0x0600C23D RID: 49725 RVA: 0x00543198 File Offset: 0x00541398
		public void DoSandingScreen(float applyTime)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				EBodyPart bodyPart = EBodyPart.Head;
				float? workTime = new float?(applyTime);
				this.AddEffect<ActiveHealthController.SandingScreen>(bodyPart, null, workTime, null, null, null);
				return;
			}
		}

		// Token: 0x0600C23E RID: 49726 RVA: 0x005431E8 File Offset: 0x005413E8
		public void DoDisorientation(float applyTime)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				EBodyPart bodyPart = EBodyPart.Head;
				float? workTime = new float?(applyTime);
				this.AddEffect<ActiveHealthController.Disorientation>(bodyPart, null, workTime, null, null, null);
				return;
			}
		}

		// Token: 0x0600C23F RID: 49727 RVA: 0x00543238 File Offset: 0x00541438
		public void DoContusion(float applyTime, float strength)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				this.AddEffect<ActiveHealthController.Contusion>(EBodyPart.Head, new float?(0.1f), new float?(applyTime), new float?(applyTime / 2f), new float?(strength), null);
				return;
			}
		}

		// Token: 0x0600C240 RID: 49728 RVA: 0x00543288 File Offset: 0x00541488
		public void BluntContusion(EBodyPart bodyPartType, float absorbed)
		{
			if (base.IsAlive && bodyPartType == EBodyPart.Head && absorbed >= 10f)
			{
				float num = absorbed / 2f;
				this.AddEffect<ActiveHealthController.Contusion>(EBodyPart.Head, new float?(0.1f), new float?(num / 2f), new float?(num / 2f), new float?(0.5f), null);
				return;
			}
		}

		// Token: 0x0600C241 RID: 49729 RVA: 0x005432E8 File Offset: 0x005414E8
		public void DoShootOnArmor(float damage)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				this.method_27(EBodyPart.Head, 0.5f, 0.2f, 0.5f, null);
				return;
			}
		}

		// Token: 0x0600C242 RID: 49730 RVA: 0x0054332C File Offset: 0x0054152C
		public void DoWoundRelapse(float relapseValue, EBodyPart bodyPart)
		{
			if (base.IsAlive && base.DamageCoeff > 0f)
			{
				foreach (ActiveHealthController.Wound wound in base.FindActiveEffects<ActiveHealthController.Wound>(bodyPart).ToList<ActiveHealthController.Wound>())
				{
					wound.BuildUp(relapseValue);
				}
				return;
			}
		}

		// Token: 0x0600C243 RID: 49731 RVA: 0x0054339C File Offset: 0x0054159C
		public void DoBurnEyes(Vector3 position, float distanceStrength, float normalTime, float maxTime)
		{
			if (!base.IsAlive || base.DamageCoeff <= 0f)
			{
				return;
			}
			distanceStrength *= this.Player.BlindnessDuration;
			float value = ActiveHealthController.Stun.StunBuildUpTime + maxTime * distanceStrength * this.Player.BlindnessDuration;
			this.AddEffect<ActiveHealthController.Flash>(EBodyPart.Head, new float?(0f), new float?(value), null, new float?(normalTime), null);
			this.method_47(position, distanceStrength, normalTime);
			Action<Vector3, float, float> burnEyesEvent = this.BurnEyesEvent;
			if (burnEyesEvent == null)
			{
				return;
			}
			burnEyesEvent(position, distanceStrength, normalTime);
		}

		// Token: 0x0600C244 RID: 49732 RVA: 0x001F8BFB File Offset: 0x001F6DFB
		public void DoZombieInfection(EBodyPart bodyPart)
		{
			if (!base.IsAlive)
			{
				return;
			}
			if (base.FindExistingEffect<ActiveHealthController.ZombieInfection>(EBodyPart.Common) != null)
			{
				return;
			}
			this.DoExternalBuff("BuffsZombieInfection", 0f);
		}

		// Token: 0x0600C245 RID: 49733 RVA: 0x0054342C File Offset: 0x0054162C
		public IEffect DoMedEffect(Item item, EBodyPart bodyPart, float? amount = null)
		{
			EBodyPart? ebodyPart;
			if (!this.TryGetBodyPartToApply(item, bodyPart, out ebodyPart) || ebodyPart == null)
			{
				return null;
			}
			EBodyPart value = ebodyPart.Value;
			float value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.StartDelay;
			if (!(item is DrinkItemClass))
			{
				if (!(item is FoodItemClass))
				{
					if (!(item is DrugsItemClass))
					{
						if (!(item is MedKitItemClass))
						{
							if (!(item is MedicalItemClass))
							{
								if (item is StimulatorItemClass)
								{
									value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.StimulatorStartDelay;
								}
							}
							else
							{
								value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.MedicalStartDelay;
							}
						}
						else
						{
							value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.MedKitStartDelay;
						}
					}
					else
					{
						value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.DrugsStartDelay;
					}
				}
				else
				{
					value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.FoodStartDelay;
				}
			}
			else
			{
				value2 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.MedEffect.DrinkStartDelay;
			}
			ActiveHealthController.Class2226 @class = new ActiveHealthController.Class2226();
			@class.<meds>5__2 = (item as MedsItemClass);
			if (@class.<meds>5__2 != null)
			{
				float num = @class.<meds>5__2.HealthEffectsComponent.UseTimeFor(value);
				GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[value];
				float num2 = 1f;
				if (bodyPartState.Health.Maximum - bodyPartState.Health.Current < 10f)
				{
					num2 += 0.2f;
				}
				num /= num2;
				if (bodyPartState.IsDestroyed && @class.<meds>5__2.HealthEffectsComponent.AffectsAny(new EDamageEffectType[]
				{
					EDamageEffectType.DestroyedPart
				}))
				{
					num /= 1f + this.SkillManager_0.SurgerySpeed.Value;
				}
				return this.AddEffect<ActiveHealthController.MedEffect>(value, new float?(value2), new float?(num), null, null, new Action<ActiveHealthController.MedEffect>(@class.method_0));
			}
			@class.<foodDrink>5__3 = (item as FoodDrinkItemClass);
			if (@class.<foodDrink>5__3 == null)
			{
				throw new ArgumentException("Item is neither Meds nor Food.");
			}
			@class.actualAmount = (amount ?? (@class.<foodDrink>5__3.FoodDrinkComponent.HpPercent / @class.<foodDrink>5__3.FoodDrinkComponent.MaxResource));
			return this.AddEffect<ActiveHealthController.MedEffect>(value, new float?(value2), new float?(@class.<foodDrink>5__3.HealthEffectsComponent.UseTime * @class.actualAmount), null, null, new Action<ActiveHealthController.MedEffect>(@class.method_1));
		}

		// Token: 0x0600C246 RID: 49734 RVA: 0x005436C0 File Offset: 0x005418C0
		public virtual float HandleFall(float height)
		{
			if (!base.IsAlive)
			{
				return 0f;
			}
			float num = height - this.FallSafeHeight_1;
			if (!num.Positive())
			{
				return 0f;
			}
			float num2 = num * Mathf.Sqrt(num) * GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Falling.DamagePerMeter * this.Player.Physical.FallDamageMultiplier;
			this.ApplyDamage(EBodyPart.LeftLeg, num2, GClass3051.FallDamage);
			this.ApplyDamage(EBodyPart.RightLeg, num2, GClass3051.FallDamage);
			return num2;
		}

		// Token: 0x0600C247 RID: 49735 RVA: 0x0054373C File Offset: 0x0054193C
		public override Profile.ProfileHealthClass Store(Profile.ProfileHealthClass health = null)
		{
			health = base.Store(health);
			foreach (ActiveHealthController.GClass3008 gclass in base.IReadOnlyList_0)
			{
				if (gclass is GInterface333 && gclass.State != EEffectState.Residued)
				{
					if (health.BodyParts[gclass.BodyPart].Effects == null)
					{
						health.BodyParts[gclass.BodyPart].Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>();
					}
					health.BodyParts[gclass.BodyPart].Effects.Add(gclass.GetType().Name, gclass.Store());
				}
			}
			return health;
		}

		// Token: 0x0600C248 RID: 49736 RVA: 0x00543800 File Offset: 0x00541A00
		public Profile.ProfileHealthClass Store(BackendConfigSettingsClass.TransitSettingsClass transitSettings, Profile.ProfileHealthClass health = null)
		{
			health = base.Store(health);
			if (transitSettings.PercentageOfMissingEnergyRestore > 0 && health.Energy.Current < health.Energy.Maximum)
			{
				float num = health.Energy.Maximum - health.Energy.Current;
				health.Energy.Current = Mathf.Clamp(health.Energy.Current + num * ((float)transitSettings.PercentageOfMissingEnergyRestore / 100f), health.Energy.Minimum, health.Energy.Maximum);
			}
			if (transitSettings.PercentageOfMissingWaterRestore > 0 && health.Hydration.Current < health.Hydration.Maximum)
			{
				float num2 = health.Hydration.Maximum - health.Hydration.Current;
				health.Hydration.Current = Mathf.Clamp(health.Hydration.Current + num2 * ((float)transitSettings.PercentageOfMissingWaterRestore / 100f), health.Hydration.Minimum, health.Hydration.Maximum);
			}
			if (transitSettings.PercentageOfMissingHealthRestore > 0)
			{
				float num3 = (float)transitSettings.PercentageOfMissingHealthRestore / 100f;
				foreach (KeyValuePair<EBodyPart, Profile.ProfileHealthClass.ProfileBodyPartHealthClass> keyValuePair in health.BodyParts)
				{
					if ((transitSettings.RestoreHealthOnDestroyedParts || !base.IsBodyPartDestroyed(keyValuePair.Key)) && keyValuePair.Value.Health.Current < keyValuePair.Value.Health.Maximum)
					{
						float num4 = keyValuePair.Value.Health.Maximum - keyValuePair.Value.Health.Current;
						keyValuePair.Value.Health.Current = Mathf.Clamp(keyValuePair.Value.Health.Current + num4 * num3, keyValuePair.Value.Health.Minimum, keyValuePair.Value.Health.Maximum);
					}
				}
			}
			foreach (ActiveHealthController.GClass3008 gclass in base.IReadOnlyList_0)
			{
				if (gclass is GInterface333 && gclass.State != EEffectState.Residued && (!transitSettings.ClearAllPlayerEffectsOnTransit || gclass is ActiveHealthController.MusclePain))
				{
					if (health.BodyParts[gclass.BodyPart].Effects == null)
					{
						health.BodyParts[gclass.BodyPart].Effects = new Dictionary<string, Profile.ProfileHealthClass.GClass2206>();
					}
					health.BodyParts[gclass.BodyPart].Effects.Add(gclass.GetType().Name, gclass.Store());
				}
			}
			return health;
		}

		// Token: 0x0600C249 RID: 49737 RVA: 0x001F8C20 File Offset: 0x001F6E20
		public override void ManualUpdate(float deltaTime)
		{
			base.ManualUpdate(deltaTime);
		}

		// Token: 0x0600C24A RID: 49738 RVA: 0x001F8C29 File Offset: 0x001F6E29
		public override void ManualEffectUpdate(ActiveHealthController.GClass3008 effect, float deltaTime)
		{
			effect.ManualUpdate(deltaTime);
		}

		// Token: 0x17001EEA RID: 7914
		// (get) Token: 0x0600C24B RID: 49739 RVA: 0x001F8C32 File Offset: 0x001F6E32
		public virtual bool _sendNetworkSyncPackets
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600C24C RID: 49740 RVA: 0x001F8C35 File Offset: 0x001F6E35
		public virtual void SendNetworkSyncPacket(NetworkHealthSyncPacketStruct packet)
		{
		}

		// Token: 0x0600C24D RID: 49741 RVA: 0x00543AEC File Offset: 0x00541CEC
		public void method_28(ActiveHealthController.GClass3008 effect)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.AddEffect;
			packet.Data.AddEffect.EffectId = effect.Id;
			packet.Data.AddEffect.Type = GClass3058.GClass3059.Make(effect);
			packet.Data.AddEffect.BodyPart = effect.BodyPart;
			packet.Data.AddEffect.DelayTime = effect.DelayTime;
			packet.Data.AddEffect.BuildUpTime = effect.BuildUpTime;
			packet.Data.AddEffect.WorkTime = effect.WorkStateTime;
			packet.Data.AddEffect.ResidueTime = effect.ResidueStateTime;
			packet.Data.AddEffect.Strength = effect.Strength;
			ActiveHealthController.MedEffect medEffect = effect as ActiveHealthController.MedEffect;
			if (medEffect != null)
			{
				packet.Data.AddEffect.ExtraDataType = NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.MedEffect;
				medEffect.NetworkSync(out packet.Data.AddEffect.ExtraData.MedEffect);
			}
			else
			{
				ActiveHealthController.Stimulator stimulator = effect as ActiveHealthController.Stimulator;
				if (stimulator != null)
				{
					packet.Data.AddEffect.ExtraDataType = NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.Stimulator;
					stimulator.NetworkSync(out packet.Data.AddEffect.ExtraData.Stimulator);
				}
				else
				{
					packet.Data.AddEffect.ExtraDataType = NetworkHealthSyncPacketStruct.NetworkHealthExtraDataTypeStruct.EExtraDataType.None;
				}
			}
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C24E RID: 49742 RVA: 0x00543C58 File Offset: 0x00541E58
		public void method_29(ActiveHealthController.GClass3008 effect)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.RemoveEffect;
			packet.Data.RemoveEffect.EffectId = effect.Id;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C24F RID: 49743 RVA: 0x00543C9C File Offset: 0x00541E9C
		public void method_30(ActiveHealthController.GClass3008 effect)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.EffectNextState;
			packet.Data.EffectNextState.EffectId = effect.Id;
			packet.Data.EffectNextState.StateTime = effect.CurStateTimeLeft;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C250 RID: 49744 RVA: 0x00543CF8 File Offset: 0x00541EF8
		public void method_31(ActiveHealthController.GClass3008 effect)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.EffectStateTime;
			packet.Data.EffectStateTime.EffectId = effect.Id;
			packet.Data.EffectStateTime.RemainingStateTime = effect.CurStateTimeLeft;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C251 RID: 49745 RVA: 0x00543D54 File Offset: 0x00541F54
		public void method_32(ActiveHealthController.GClass3008 effect)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.EffectStrength;
			packet.Data.EffectStrength.EffectId = effect.Id;
			packet.Data.EffectStrength.Strength = effect.Strength;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C252 RID: 49746 RVA: 0x00543DB0 File Offset: 0x00541FB0
		public void method_33(ActiveHealthController.GClass3008 effect, float resource)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.EffectMedResource;
			packet.Data.EffectMedResource.EffectId = effect.Id;
			packet.Data.EffectMedResource.Resource = resource;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C253 RID: 49747 RVA: 0x00543E08 File Offset: 0x00542008
		public void method_34(ActiveHealthController.GClass3008 effect, int buffIndex, bool buffActivate, float buffValue, float buffDuration, float buffDelay)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.EffectStimulatorBuff;
			packet.Data.EffectStimulatorBuff.EffectId = effect.Id;
			packet.Data.EffectStimulatorBuff.BuffIndex = buffIndex;
			packet.Data.EffectStimulatorBuff.BuffActivate = buffActivate;
			packet.Data.EffectStimulatorBuff.BuffValue = buffValue;
			packet.Data.EffectStimulatorBuff.BuffDuration = buffDuration;
			packet.Data.EffectStimulatorBuff.BuffDelay = buffDelay;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C254 RID: 49748 RVA: 0x00543EAC File Offset: 0x005420AC
		public void method_35(EDamageType damageType)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.IsAlive;
			packet.Data.IsAlive.IsAlive = base.IsAlive;
			packet.Data.IsAlive.DamageType = damageType;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C255 RID: 49749 RVA: 0x00543F04 File Offset: 0x00542104
		public void method_36(EBodyPart bodyPart)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.BodyHealth;
			packet.Data.BodyHealth.BodyPart = bodyPart;
			packet.Data.BodyHealth.Value = base.Dictionary_0[bodyPart].Health.Current;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C256 RID: 49750 RVA: 0x00543F6C File Offset: 0x0054216C
		public void method_37()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.Energy;
			packet.Data.Energy.Value = this.HealthValue_0.Current;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C257 RID: 49751 RVA: 0x00543FB8 File Offset: 0x005421B8
		public void method_38()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.Hydration;
			packet.Data.Hydration.Value = this.HealthValue_1.Current;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C258 RID: 49752 RVA: 0x00544004 File Offset: 0x00542204
		public void method_39()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.Temperature;
			packet.Data.Temperature.Value = this.HealthValue_2.Current;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C259 RID: 49753 RVA: 0x00544050 File Offset: 0x00542250
		public void method_40()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.Poison;
			packet.Data.Poison.Value = this.HealthValue_3.Current;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C25A RID: 49754 RVA: 0x0054409C File Offset: 0x0054229C
		public void method_41()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.DamageCoeff;
			packet.Data.DamageCoeff.DamageCoeff = base.DamageCoeff;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C25B RID: 49755 RVA: 0x005440E4 File Offset: 0x005422E4
		public void method_42()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.StaminaCoeff;
			packet.Data.StaminaCoeff.StaminaCoeff = this.StaminaCoeff;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C25C RID: 49756 RVA: 0x0054412C File Offset: 0x0054232C
		public void method_43(EBodyPart bodyPart, float damage, DamageInfoStruct damageInfo)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.ApplyDamage;
			packet.Data.ApplyDamage.BodyPart = bodyPart;
			packet.Data.ApplyDamage.Damage = damage;
			packet.Data.ApplyDamage.DamageType = damageInfo.DamageType;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C25D RID: 49757 RVA: 0x00544198 File Offset: 0x00542398
		public void method_44(EBodyPart bodyPart, EDamageType damageType)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct networkHealthSyncPacketStruct = default(NetworkHealthSyncPacketStruct);
			networkHealthSyncPacketStruct.SyncType = NetworkHealthSyncPacketStruct.ESyncType.DestroyedBodyPart;
			networkHealthSyncPacketStruct.Data.DestroyedBodyPart.BodyPart = bodyPart;
			networkHealthSyncPacketStruct.Data.DestroyedBodyPart.IsDestroyed = base.Dictionary_0[bodyPart].IsDestroyed;
			if (networkHealthSyncPacketStruct.Data.DestroyedBodyPart.IsDestroyed)
			{
				networkHealthSyncPacketStruct.Data.DestroyedBodyPart.DamageType = damageType;
			}
			else
			{
				networkHealthSyncPacketStruct.Data.DestroyedBodyPart.HealthMaximum = base.Dictionary_0[bodyPart].Health.Maximum;
			}
			this.SendNetworkSyncPacket(networkHealthSyncPacketStruct);
		}

		// Token: 0x0600C25E RID: 49758 RVA: 0x00544248 File Offset: 0x00542448
		public void method_45()
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.HealthRates;
			packet.Data.HealthRates.HealRate = this.Float_9;
			packet.Data.HealthRates.DamageRate = this.Float_10;
			packet.Data.HealthRates.DamageMultiplier = base.DamageMultiplier;
			packet.Data.HealthRates.Energy = base.EnergyRate;
			packet.Data.HealthRates.Hydration = base.HydrationRate;
			packet.Data.HealthRates.Temperature = base.TemperatureRate;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C25F RID: 49759 RVA: 0x00544300 File Offset: 0x00542500
		public void method_46(ActiveHealthController.GClass3008 effect)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.HealerDone;
			packet.Data.HealerDone.EffectId = ((effect != null) ? effect.Id : -1);
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C260 RID: 49760 RVA: 0x0054434C File Offset: 0x0054254C
		public void method_47(Vector3 position, float distanceStrength, float normalTime)
		{
			if (!this._sendNetworkSyncPackets)
			{
				return;
			}
			NetworkHealthSyncPacketStruct packet = default(NetworkHealthSyncPacketStruct);
			packet.SyncType = NetworkHealthSyncPacketStruct.ESyncType.BurnEyes;
			packet.Data.BurnEyes.Position = position;
			packet.Data.BurnEyes.DistanceStrength = distanceStrength;
			packet.Data.BurnEyes.NormalTime = normalTime;
			this.SendNetworkSyncPacket(packet);
		}

		// Token: 0x0600C261 RID: 49761 RVA: 0x005443B0 File Offset: 0x005425B0
		public byte[] SerializeState()
		{
			byte[] result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				using (BinaryWriter binaryWriter = new BinaryWriter(memoryStream))
				{
					binaryWriter.Write(this.HealthValue_0.Current);
					binaryWriter.Write(this.HealthValue_0.Maximum);
					binaryWriter.Write(this.HealthValue_0.Minimum);
					binaryWriter.Write(this.HealthValue_1.Current);
					binaryWriter.Write(this.HealthValue_1.Maximum);
					binaryWriter.Write(this.HealthValue_1.Minimum);
					binaryWriter.Write(this.HealthValue_2.Current);
					binaryWriter.Write(this.HealthValue_2.Maximum);
					binaryWriter.Write(this.HealthValue_2.Minimum);
					binaryWriter.Write(this.HealthValue_3.Current);
					binaryWriter.Write(this.HealthValue_3.Maximum);
					binaryWriter.Write(this.HealthValue_3.Minimum);
					binaryWriter.Write(this.Float_9);
					binaryWriter.Write(this.Float_10);
					binaryWriter.Write(base.DamageMultiplier);
					binaryWriter.Write(base.EnergyRate);
					binaryWriter.Write(base.HydrationRate);
					binaryWriter.Write(base.TemperatureRate);
					binaryWriter.Write(base.DamageCoeff);
					binaryWriter.Write(this.StaminaCoeff);
					foreach (EBodyPart key in GClass3058.RealBodyParts)
					{
						GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.Dictionary_0[key];
						binaryWriter.Write(bodyPartState.IsDestroyed);
						binaryWriter.Write(bodyPartState.Health.Current);
						binaryWriter.Write(bodyPartState.Health.Maximum);
					}
					binaryWriter.Write((short)base.IReadOnlyList_0.Count);
					foreach (ActiveHealthController.GClass3008 gclass in base.IReadOnlyList_0)
					{
						gclass.SerializeState(binaryWriter);
					}
					binaryWriter.Write(42);
					result = memoryStream.ToArray();
				}
			}
			return result;
		}

		// Token: 0x040099DB RID: 39387
		[NonSerialized]
		public Player Player;

		// Token: 0x040099EE RID: 39406
		[NonSerialized]
		public ActiveHealthController.GClass3008 EncumberedEffect;

		// Token: 0x040099EF RID: 39407
		[NonSerialized]
		public ActiveHealthController.GClass3008 OverEncumberedEffect;

		// Token: 0x040099F0 RID: 39408
		[NonSerialized]
		public float FallSafeHeight_1 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Falling.SafeHeight;

		// Token: 0x040099F1 RID: 39409
		[NonSerialized]
		public int EffectIdCounter;

		// Token: 0x040099F2 RID: 39410
		public const int SMALL_HP_DELTA = 10;

		// Token: 0x040099F3 RID: 39411
		public const float HEAL_SPEEDUP_MULTIPLIER = 0.2f;

		// Token: 0x040099F4 RID: 39412
		public static readonly Type[] PAIN_HIDDEN_BY = new Type[]
		{
			typeof(GInterface358)
		};

		// Token: 0x02002FE3 RID: 12259
		public abstract class Effect<TStore> : ActiveHealthController.GClass3008 where TStore : struct
		{
			// Token: 0x06013A76 RID: 80502 RVA: 0x0024D4D3 File Offset: 0x0024B6D3
			public void NetworkSync(out TStore data)
			{
				data = this.Store;
			}

			// Token: 0x06013A77 RID: 80503 RVA: 0x0024D4E1 File Offset: 0x0024B6E1
			public Effect()
			{
			}

			// Token: 0x04010744 RID: 67396
			[NonSerialized]
			public new TStore Store;
		}

		// Token: 0x02002FE4 RID: 12260
		public abstract class GClass3008 : IEffect
		{
			// Token: 0x17003144 RID: 12612
			// (get) Token: 0x06013A78 RID: 80504 RVA: 0x0024D4E9 File Offset: 0x0024B6E9
			// (set) Token: 0x06013A79 RID: 80505 RVA: 0x0024D4F1 File Offset: 0x0024B6F1
			public int Id { get; set; }

			// Token: 0x17003145 RID: 12613
			// (get) Token: 0x06013A7A RID: 80506 RVA: 0x0024D4FA File Offset: 0x0024B6FA
			// (set) Token: 0x06013A7B RID: 80507 RVA: 0x0024D502 File Offset: 0x0024B702
			public Type Type { get; set; }

			// Token: 0x17003146 RID: 12614
			// (get) Token: 0x06013A7C RID: 80508 RVA: 0x0024D50B File Offset: 0x0024B70B
			// (set) Token: 0x06013A7D RID: 80509 RVA: 0x0024D513 File Offset: 0x0024B713
			public EBodyPart BodyPart { get; set; }

			// Token: 0x17003147 RID: 12615
			// (get) Token: 0x06013A7E RID: 80510 RVA: 0x0024D51C File Offset: 0x0024B71C
			// (set) Token: 0x06013A7F RID: 80511 RVA: 0x0024D524 File Offset: 0x0024B724
			public EEffectState State { get; set; }

			// Token: 0x17003148 RID: 12616
			// (get) Token: 0x06013A80 RID: 80512 RVA: 0x0024D52D File Offset: 0x0024B72D
			// (set) Token: 0x06013A81 RID: 80513 RVA: 0x0024D535 File Offset: 0x0024B735
			public float CurrentStrength { get; set; }

			// Token: 0x17003149 RID: 12617
			// (get) Token: 0x06013A82 RID: 80514 RVA: 0x0024D53E File Offset: 0x0024B73E
			// (set) Token: 0x06013A83 RID: 80515 RVA: 0x0024D546 File Offset: 0x0024B746
			public float Strength { get; set; }

			// Token: 0x1700314A RID: 12618
			// (get) Token: 0x06013A84 RID: 80516 RVA: 0x0024D54F File Offset: 0x0024B74F
			public float TimeLeft
			{
				get
				{
					if (this.Residual)
					{
						return this.Float_12 - this.Single_0;
					}
					return this.OverallDuration - this.WholeTime;
				}
			}

			// Token: 0x1700314B RID: 12619
			// (get) Token: 0x06013A85 RID: 80517 RVA: 0x0024D574 File Offset: 0x0024B774
			public virtual GClass3056[] DisplayableVariations
			{
				get
				{
					return GClass3058.GetDisplayVariation(this, true);
				}
			}

			// Token: 0x1700314C RID: 12620
			// (get) Token: 0x06013A86 RID: 80518 RVA: 0x0024D57D File Offset: 0x0024B77D
			public virtual float OverallDuration
			{
				get
				{
					return this.DelayTime + this.WorkStateTime + (this.Residual ? this.ResidueStateTime : 0f);
				}
			}

			// Token: 0x1700314D RID: 12621
			// (get) Token: 0x06013A87 RID: 80519 RVA: 0x0024D5A2 File Offset: 0x0024B7A2
			public virtual bool Existing
			{
				get
				{
					return this.State == EEffectState.Added || this.Active;
				}
			}

			// Token: 0x1700314E RID: 12622
			// (get) Token: 0x06013A88 RID: 80520 RVA: 0x0024D5B5 File Offset: 0x0024B7B5
			public virtual bool Active
			{
				get
				{
					return this.State == EEffectState.Started;
				}
			}

			// Token: 0x1700314F RID: 12623
			// (get) Token: 0x06013A89 RID: 80521 RVA: 0x0024D5C0 File Offset: 0x0024B7C0
			public virtual bool Residual
			{
				get
				{
					return this.State == EEffectState.Residued;
				}
			}

			// Token: 0x17003150 RID: 12624
			// (get) Token: 0x06013A8A RID: 80522 RVA: 0x0024D5CB File Offset: 0x0024B7CB
			public virtual bool Critical
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17003151 RID: 12625
			// (get) Token: 0x06013A8B RID: 80523 RVA: 0x0024D5CE File Offset: 0x0024B7CE
			public float CurStateTimeLeft
			{
				get
				{
					if (!float.IsPositiveInfinity(this.Float_12))
					{
						return this.Float_12 - this.Single_0;
					}
					return this.Float_12;
				}
			}

			// Token: 0x17003152 RID: 12626
			// (get) Token: 0x06013A8C RID: 80524 RVA: 0x0024D5F1 File Offset: 0x0024B7F1
			// (set) Token: 0x06013A8D RID: 80525 RVA: 0x0024D5F9 File Offset: 0x0024B7F9
			public float DelayTime { get; set; }

			// Token: 0x17003153 RID: 12627
			// (get) Token: 0x06013A8E RID: 80526 RVA: 0x0024D602 File Offset: 0x0024B802
			// (set) Token: 0x06013A8F RID: 80527 RVA: 0x0024D60A File Offset: 0x0024B80A
			public float BuildUpTime { get; set; }

			// Token: 0x17003154 RID: 12628
			// (get) Token: 0x06013A90 RID: 80528 RVA: 0x0024D613 File Offset: 0x0024B813
			// (set) Token: 0x06013A91 RID: 80529 RVA: 0x0024D61B File Offset: 0x0024B81B
			public float WorkStateTime { get; set; }

			// Token: 0x17003155 RID: 12629
			// (get) Token: 0x06013A92 RID: 80530 RVA: 0x0024D624 File Offset: 0x0024B824
			// (set) Token: 0x06013A93 RID: 80531 RVA: 0x0024D62C File Offset: 0x0024B82C
			public float ResidueStateTime { get; set; }

			// Token: 0x17003156 RID: 12630
			// (get) Token: 0x06013A94 RID: 80532 RVA: 0x0024D635 File Offset: 0x0024B835
			// (set) Token: 0x06013A95 RID: 80533 RVA: 0x0024D63D File Offset: 0x0024B83D
			public float WholeTime { get; set; }

			// Token: 0x17003157 RID: 12631
			// (get) Token: 0x06013A96 RID: 80534 RVA: 0x0024D646 File Offset: 0x0024B846
			// (set) Token: 0x06013A97 RID: 80535 RVA: 0x0024D64E File Offset: 0x0024B84E
			public bool ForceRemoved { get; set; }

			// Token: 0x17003158 RID: 12632
			// (get) Token: 0x06013A98 RID: 80536 RVA: 0x0024D657 File Offset: 0x0024B857
			// (set) Token: 0x06013A99 RID: 80537 RVA: 0x0024D65F File Offset: 0x0024B85F
			public float Single_0 { get; set; }

			// Token: 0x17003159 RID: 12633
			// (get) Token: 0x06013A9A RID: 80538 RVA: 0x0024D668 File Offset: 0x0024B868
			// (set) Token: 0x06013A9B RID: 80539 RVA: 0x0024D670 File Offset: 0x0024B870
			public bool WasPaused { get; set; }

			// Token: 0x1700315A RID: 12634
			// (get) Token: 0x06013A9C RID: 80540 RVA: 0x0024D679 File Offset: 0x0024B879
			// (set) Token: 0x06013A9D RID: 80541 RVA: 0x0024D681 File Offset: 0x0024B881
			public ActiveHealthController HealthController { get; set; }

			// Token: 0x1700315B RID: 12635
			// (get) Token: 0x06013A9E RID: 80542 RVA: 0x0024D68A File Offset: 0x0024B88A
			public float StateTime
			{
				get
				{
					return this.Float_12;
				}
			}

			// Token: 0x1700315C RID: 12636
			// (get) Token: 0x06013A9F RID: 80543 RVA: 0x0024D692 File Offset: 0x0024B892
			public static GClass3019 GClass3019_0
			{
				get
				{
					return Singleton<BackendConfigSettingsClass>.Instance.Health.Effects;
				}
			}

			// Token: 0x1700315D RID: 12637
			// (get) Token: 0x06013AA0 RID: 80544 RVA: 0x0024D6A3 File Offset: 0x0024B8A3
			public virtual float DefaultDelayTime
			{
				get
				{
					return 0f;
				}
			}

			// Token: 0x1700315E RID: 12638
			// (get) Token: 0x06013AA1 RID: 80545 RVA: 0x0024D6AA File Offset: 0x0024B8AA
			public virtual float DefaultBuildUpTime
			{
				get
				{
					return 1f;
				}
			}

			// Token: 0x1700315F RID: 12639
			// (get) Token: 0x06013AA2 RID: 80546 RVA: 0x0024D6B1 File Offset: 0x0024B8B1
			public virtual float DefaultWorkTime
			{
				get
				{
					return float.PositiveInfinity;
				}
			}

			// Token: 0x17003160 RID: 12640
			// (get) Token: 0x06013AA3 RID: 80547 RVA: 0x0024D6B8 File Offset: 0x0024B8B8
			public virtual float DefaultResidueTime
			{
				get
				{
					return 0f;
				}
			}

			// Token: 0x17003161 RID: 12641
			// (get) Token: 0x06013AA4 RID: 80548 RVA: 0x0024D6BF File Offset: 0x0024B8BF
			// (set) Token: 0x06013AA5 RID: 80549 RVA: 0x0024D6C7 File Offset: 0x0024B8C7
			public int UpdateTime { get; set; }

			// Token: 0x06013AA6 RID: 80550 RVA: 0x0024D6D0 File Offset: 0x0024B8D0
			public virtual void Serialize(BinaryWriter writer)
			{
			}

			// Token: 0x06013AA7 RID: 80551 RVA: 0x0024D6D2 File Offset: 0x0024B8D2
			public virtual void Restored()
			{
			}

			// Token: 0x06013AA8 RID: 80552 RVA: 0x0024D6D4 File Offset: 0x0024B8D4
			public virtual void Added()
			{
			}

			// Token: 0x06013AA9 RID: 80553 RVA: 0x0024D6D6 File Offset: 0x0024B8D6
			public virtual void Started()
			{
			}

			// Token: 0x06013AAA RID: 80554 RVA: 0x0024D6D8 File Offset: 0x0024B8D8
			public virtual void Residue()
			{
			}

			// Token: 0x06013AAB RID: 80555 RVA: 0x0024D6DA File Offset: 0x0024B8DA
			public virtual void RegularUpdate(float deltaTime)
			{
			}

			// Token: 0x06013AAC RID: 80556 RVA: 0x0024D6DC File Offset: 0x0024B8DC
			public virtual void ResidualUpdate(float deltaTime)
			{
			}

			// Token: 0x06013AAD RID: 80557 RVA: 0x0024D6DE File Offset: 0x0024B8DE
			public virtual void Removed()
			{
			}

			// Token: 0x06013AAE RID: 80558 RVA: 0x006D6094 File Offset: 0x006D4294
			public static TEffect Create<TEffect>(ActiveHealthController health, EBodyPart bodyPart, float? delayTime, float? workTime, float? residueTime, float? strength, int? updateTime, Action<ActiveHealthController.GClass3008> initCallback) where TEffect : ActiveHealthController.GClass3008, new()
			{
				TEffect teffect = Activator.CreateInstance<TEffect>();
				teffect.Init(health, bodyPart, delayTime, workTime, residueTime, strength ?? 1f, updateTime);
				if (teffect is GInterface330)
				{
					initCallback(teffect);
				}
				teffect.method_0();
				return teffect;
			}

			// Token: 0x06013AAF RID: 80559 RVA: 0x006D60FC File Offset: 0x006D42FC
			public static ActiveHealthController.GClass3008 Create(ActiveHealthController health, string effectType, EBodyPart bodyPart, Profile.ProfileHealthClass.GClass2206 restoreInfo)
			{
				ActiveHealthController.GClass3008 gclass = (ActiveHealthController.GClass3008)GClass3058.GClass3060<ActiveHealthController>.Create(effectType);
				gclass.Init(health, bodyPart, new float?(0f), (restoreInfo.Time > 0f) ? new float?(restoreInfo.Time) : null, null, 1f, null);
				gclass.Restored();
				gclass.method_0();
				return gclass;
			}

			// Token: 0x06013AB0 RID: 80560 RVA: 0x006D616C File Offset: 0x006D436C
			public virtual void Init(ActiveHealthController health, EBodyPart bodyPart, float? delayTime, float? workTime, float? residueTime, float strength, int? updateTime)
			{
				int num = health.EffectIdCounter + 1;
				health.EffectIdCounter = num;
				this.Id = num;
				this.HealthController = health;
				this.Type = GClass3058.ExtractEffectInterface(this);
				this.BodyPart = bodyPart;
				this.Strength = strength;
				this.CurrentStrength = 0f;
				this.DelayTime = (delayTime ?? this.DefaultDelayTime);
				this.Float_12 = this.DelayTime;
				this.WorkStateTime = (workTime ?? this.DefaultWorkTime);
				this.BuildUpTime = Math.Min(this.DefaultBuildUpTime, this.WorkStateTime);
				this.ResidueStateTime = (residueTime ?? this.DefaultResidueTime);
				this.UpdateTime = (updateTime ?? EFTDateTimeClass.UtcNowUnixInt);
			}

			// Token: 0x06013AB1 RID: 80561 RVA: 0x006D6264 File Offset: 0x006D4464
			public void SetEffectInfo(int id, IHealthController hController, Type type, EBodyPart bodyPart, float strength, float currentStrength, float delayTime, float stateTime, float workStateTime, float buildUpTime, float residueStateTime, int updateTime, EEffectState state)
			{
				this.Id = id;
				this.HealthController = (hController as ActiveHealthController);
				this.Type = type;
				this.BodyPart = bodyPart;
				this.Strength = strength;
				this.CurrentStrength = currentStrength;
				this.DelayTime = delayTime;
				this.Float_12 = stateTime;
				this.WorkStateTime = workStateTime;
				this.BuildUpTime = buildUpTime;
				this.ResidueStateTime = residueStateTime;
				this.UpdateTime = updateTime;
				this.State = state;
			}

			// Token: 0x06013AB2 RID: 80562 RVA: 0x0024D6E0 File Offset: 0x0024B8E0
			public void PauseEffect()
			{
				this.State = EEffectState.Paused;
			}

			// Token: 0x06013AB3 RID: 80563 RVA: 0x006D62DC File Offset: 0x006D44DC
			public void ManualUpdate(float deltaTime)
			{
				if (this.State == EEffectState.Paused)
				{
					return;
				}
				if (this.State == EEffectState.Removed)
				{
					return;
				}
				if (this.Single_0 + deltaTime >= this.Float_12)
				{
					deltaTime = this.Float_12 - this.Single_0;
					this.Single_0 = this.Float_12;
				}
				else
				{
					this.Single_0 += deltaTime;
				}
				this.AddWholeTime(deltaTime);
				if (this.State == EEffectState.Added)
				{
					if (this.Single_0 >= this.Float_12)
					{
						this.method_0();
					}
				}
				else if (this.State == EEffectState.Started)
				{
					if (deltaTime > 0f)
					{
						this.RegularUpdate(deltaTime);
					}
					if (this.State == EEffectState.Started && this.Single_0 >= this.Float_12)
					{
						this.method_0();
					}
				}
				else if (this.State == EEffectState.Residued)
				{
					if (deltaTime > 0f)
					{
						this.ResidualUpdate(deltaTime);
					}
					if (this.State == EEffectState.Residued && this.Single_0 >= this.Float_12)
					{
						this.method_0();
					}
				}
				this.CalculateCurrentStrength(deltaTime);
			}

			// Token: 0x06013AB4 RID: 80564 RVA: 0x0024D6E9 File Offset: 0x0024B8E9
			public void Propagate()
			{
				Action<IEffect> effectStartedEvent = this.HealthController.EffectStartedEvent;
				if (effectStartedEvent == null)
				{
					return;
				}
				effectStartedEvent(this);
			}

			// Token: 0x06013AB5 RID: 80565 RVA: 0x0024D701 File Offset: 0x0024B901
			public virtual void AddWholeTime(float deltaTime)
			{
				this.WholeTime += deltaTime;
			}

			// Token: 0x06013AB6 RID: 80566 RVA: 0x0024D711 File Offset: 0x0024B911
			public virtual void ForceResidue()
			{
				this.ForceRemoved = true;
				if (this.State == EEffectState.Added)
				{
					this.method_0();
				}
				if (this.State == EEffectState.Started)
				{
					this.method_0();
				}
			}

			// Token: 0x06013AB7 RID: 80567 RVA: 0x0024D738 File Offset: 0x0024B938
			public virtual void ForceRemove()
			{
				this.ForceResidue();
				if (this.State == EEffectState.Residued)
				{
					this.method_0();
				}
			}

			// Token: 0x06013AB8 RID: 80568 RVA: 0x0024D74F File Offset: 0x0024B94F
			public virtual void UnPauseEffect()
			{
				if (this.State == EEffectState.Added)
				{
					this.method_3();
					return;
				}
				if (this.State == EEffectState.Started)
				{
					this.method_3();
					this.method_4();
				}
			}

			// Token: 0x06013AB9 RID: 80569 RVA: 0x006D63D4 File Offset: 0x006D45D4
			public void method_0()
			{
				this.Single_0 = 0f;
				if (this.State == EEffectState.None)
				{
					this.State = EEffectState.Added;
					this.HealthController.AddEffectToList(this);
					this.HealthController.method_28(this);
					this.Added();
					Action<IEffect> effectAddedEvent = this.HealthController.EffectAddedEvent;
					if (effectAddedEvent != null)
					{
						effectAddedEvent(this);
					}
					if (this.DelayTime.ZeroOrNegative())
					{
						this.method_0();
						return;
					}
				}
				else if (this.State == EEffectState.Added)
				{
					this.State = EEffectState.Started;
					this.Float_12 = this.WorkStateTime;
					this.HealthController.method_30(this);
					this.Started();
					this.Propagate();
					if (Math.Abs(this.WorkStateTime) < 1E-45f)
					{
						this.method_0();
						return;
					}
				}
				else if (this.State == EEffectState.Started)
				{
					this.SetHealthRatesPerSecond(0f, 0f, 0f, 0f);
					this.State = EEffectState.Residued;
					this.Float_12 = this.ResidueStateTime;
					this.HealthController.method_30(this);
					this.Residue();
					Action<IEffect> effectResidualEvent = this.HealthController.EffectResidualEvent;
					if (effectResidualEvent != null)
					{
						effectResidualEvent(this);
					}
					if (Math.Abs(this.ResidueStateTime) < 1E-45f)
					{
						this.method_0();
						return;
					}
				}
				else if (this.State == EEffectState.Residued)
				{
					this.State = EEffectState.Removed;
					this.Float_12 = 0f;
					this.HealthController.RemoveEffectFromList(this);
					this.HealthController.method_29(this);
					this.Removed();
					Action<IEffect> effectRemovedEvent = this.HealthController.EffectRemovedEvent;
					if (effectRemovedEvent != null)
					{
						effectRemovedEvent(this);
					}
					this.method_2();
				}
			}

			// Token: 0x06013ABA RID: 80570 RVA: 0x006D6568 File Offset: 0x006D4768
			public void AddWorkTime(float? time, bool reset)
			{
				if (this.State > EEffectState.Started)
				{
					return;
				}
				if (time == null)
				{
					time = new float?(this.DefaultWorkTime);
				}
				if (this.State >= EEffectState.Started && !float.IsPositiveInfinity(time.Value))
				{
					this.WorkStateTime = (reset ? this.Single_0 : this.WorkStateTime) + time.Value;
					this.BuildUpTime = Math.Min(this.Single_0 + this.DefaultBuildUpTime, this.WorkStateTime);
				}
				else
				{
					this.WorkStateTime = Math.Max(time.Value, this.WorkStateTime);
				}
				this.CalculateCurrentStrength(0f);
				if (this.State == EEffectState.Started && !(this.Float_12 - this.WorkStateTime).IsZero())
				{
					this.Float_12 = this.WorkStateTime;
					this.HealthController.method_31(this);
				}
				Action<IEffect> effectUpdatedEvent = this.HealthController.EffectUpdatedEvent;
				if (effectUpdatedEvent == null)
				{
					return;
				}
				effectUpdatedEvent(this);
			}

			// Token: 0x06013ABB RID: 80571 RVA: 0x006D665C File Offset: 0x006D485C
			public virtual void SetResidueTime(float time)
			{
				if (this.State < EEffectState.Residued)
				{
					this.ResidueStateTime = Math.Min(time, this.ResidueStateTime);
				}
				else if (this.Single_0 + time < this.ResidueStateTime)
				{
					this.ResidueStateTime = this.Single_0 + time;
					this.Float_12 = this.ResidueStateTime;
					this.CalculateCurrentStrength(0f);
					this.HealthController.method_31(this);
				}
				Action<IEffect> effectUpdatedEvent = this.HealthController.EffectUpdatedEvent;
				if (effectUpdatedEvent == null)
				{
					return;
				}
				effectUpdatedEvent(this);
			}

			// Token: 0x06013ABC RID: 80572 RVA: 0x006D66E0 File Offset: 0x006D48E0
			public virtual void SetStrength(float strength)
			{
				if ((strength - this.Strength).IsZero())
				{
					return;
				}
				this.Strength = strength;
				this.CalculateCurrentStrength(0f);
				Action<IEffect> effectUpdatedEvent = this.HealthController.EffectUpdatedEvent;
				if (effectUpdatedEvent != null)
				{
					effectUpdatedEvent(this);
				}
				this.HealthController.method_32(this);
			}

			// Token: 0x06013ABD RID: 80573 RVA: 0x006D6734 File Offset: 0x006D4934
			public void method_1<T>(EBodyPart bodyPart, float? delayTime = null, float? workTime = null, float? residueTime = null, float? strength = null) where T : ActiveHealthController.GClass3008, new()
			{
				T t = this.HealthController.FindExistingEffect<T>(bodyPart);
				this.Gclass3008_0 = this.HealthController.AddEffect<T>(bodyPart, delayTime, workTime, residueTime, strength, null);
				if (this.Gclass3008_0 == t)
				{
					this.Gclass3008_0 = null;
				}
			}

			// Token: 0x06013ABE RID: 80574 RVA: 0x006D6784 File Offset: 0x006D4984
			public void method_2()
			{
				if (this.Gclass3008_0 == null)
				{
					return;
				}
				EEffectState state = this.Gclass3008_0.State;
				if (state != EEffectState.Added)
				{
					if (state == EEffectState.Started)
					{
						this.Gclass3008_0.AddWorkTime(new float?(0f), true);
					}
				}
				else
				{
					this.Gclass3008_0.ForceRemove();
				}
				this.Gclass3008_0 = null;
			}

			// Token: 0x06013ABF RID: 80575 RVA: 0x006D67DC File Offset: 0x006D49DC
			public virtual void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
			{
				health *= 60f;
				energy *= 60f;
				hydration *= 60f;
				temperature *= 60f;
				if (this.Float_8.ApproxEquals(health) && this.Float_9.ApproxEquals(energy) && this.Float_10.ApproxEquals(hydration) && this.Float_11.ApproxEquals(temperature))
				{
					return;
				}
				this.HealthController.method_3(this.Float_8, health);
				this.Float_8 = health;
				this.HealthController.EnergyRate -= this.Float_9;
				this.HealthController.HydrationRate -= this.Float_10;
				this.HealthController.TemperatureRate -= this.Float_11;
				this.Float_9 = energy;
				this.Float_10 = hydration;
				this.Float_11 = temperature;
				this.HealthController.EnergyRate += this.Float_9;
				this.HealthController.HydrationRate += this.Float_10;
				this.HealthController.TemperatureRate += this.Float_11;
				this.HealthController.method_45();
			}

			// Token: 0x06013AC0 RID: 80576 RVA: 0x006D691C File Offset: 0x006D4B1C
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
				this.CurrentStrength = ((this.Strength > 0f) ? Mathf.Clamp(this.CurrentStrength, 0f, this.Strength) : Mathf.Clamp(this.CurrentStrength, this.Strength, 0f));
			}

			// Token: 0x06013AC1 RID: 80577 RVA: 0x0024D776 File Offset: 0x0024B976
			public virtual Profile.ProfileHealthClass.GClass2206 Store()
			{
				return new Profile.ProfileHealthClass.GClass2206
				{
					Time = -1f
				};
			}

			// Token: 0x06013AC2 RID: 80578 RVA: 0x006D6A28 File Offset: 0x006D4C28
			public void SerializeState(BinaryWriter writer)
			{
				writer.Write(GClass3058.GClass3059.Make(this));
				writer.Write(this.Id);
				writer.Write((byte)this.BodyPart);
				writer.Write((byte)this.State);
				writer.Write(this.Single_0);
				writer.Write(this.DelayTime);
				writer.Write(this.BuildUpTime);
				writer.Write(this.WorkStateTime);
				writer.Write(this.ResidueStateTime);
				writer.Write(this.Strength);
				this.Serialize(writer);
			}

			// Token: 0x06013AC3 RID: 80579 RVA: 0x0024D788 File Offset: 0x0024B988
			public GClass3008()
			{
			}

			// Token: 0x06013AC4 RID: 80580 RVA: 0x0024D790 File Offset: 0x0024B990
			[CompilerGenerated]
			public void method_3()
			{
				this.HealthController.method_28(this);
				this.Added();
				Action<IEffect> effectAddedEvent = this.HealthController.EffectAddedEvent;
				if (effectAddedEvent == null)
				{
					return;
				}
				effectAddedEvent(this);
			}

			// Token: 0x06013AC5 RID: 80581 RVA: 0x0024D7BA File Offset: 0x0024B9BA
			[CompilerGenerated]
			public void method_4()
			{
				this.HealthController.method_30(this);
				this.Started();
				this.Propagate();
			}

			// Token: 0x04010745 RID: 67397
			[CompilerGenerated]
			[NonSerialized]
			public int Int_0;

			// Token: 0x04010746 RID: 67398
			[CompilerGenerated]
			[NonSerialized]
			public Type Type_0;

			// Token: 0x04010747 RID: 67399
			[CompilerGenerated]
			[NonSerialized]
			public EBodyPart EbodyPart_0;

			// Token: 0x04010748 RID: 67400
			[CompilerGenerated]
			[NonSerialized]
			public EEffectState EeffectState_0;

			// Token: 0x04010749 RID: 67401
			[CompilerGenerated]
			[NonSerialized]
			public float Float_0;

			// Token: 0x0401074A RID: 67402
			[CompilerGenerated]
			[NonSerialized]
			public float Float_1;

			// Token: 0x0401074B RID: 67403
			[CompilerGenerated]
			[NonSerialized]
			public float Float_2;

			// Token: 0x0401074C RID: 67404
			[CompilerGenerated]
			[NonSerialized]
			public float Float_3;

			// Token: 0x0401074D RID: 67405
			[CompilerGenerated]
			[NonSerialized]
			public float Float_4;

			// Token: 0x0401074E RID: 67406
			[CompilerGenerated]
			[NonSerialized]
			public float Float_5;

			// Token: 0x0401074F RID: 67407
			[CompilerGenerated]
			[NonSerialized]
			public float Float_6;

			// Token: 0x04010750 RID: 67408
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_0;

			// Token: 0x04010751 RID: 67409
			[CompilerGenerated]
			[NonSerialized]
			public float Float_7;

			// Token: 0x04010752 RID: 67410
			[CompilerGenerated]
			[NonSerialized]
			public bool Bool_1;

			// Token: 0x04010753 RID: 67411
			[CompilerGenerated]
			[NonSerialized]
			public ActiveHealthController ActiveHealthController_0;

			// Token: 0x04010754 RID: 67412
			[CompilerGenerated]
			[NonSerialized]
			public int Int_1;

			// Token: 0x04010755 RID: 67413
			[NonSerialized]
			public ActiveHealthController.GClass3008 Gclass3008_0;

			// Token: 0x04010756 RID: 67414
			[NonSerialized]
			public float Float_8;

			// Token: 0x04010757 RID: 67415
			[NonSerialized]
			public float Float_9;

			// Token: 0x04010758 RID: 67416
			[NonSerialized]
			public float Float_10;

			// Token: 0x04010759 RID: 67417
			[NonSerialized]
			public float Float_11;

			// Token: 0x0401075A RID: 67418
			[NonSerialized]
			public float Float_12;

			// Token: 0x0401075B RID: 67419
			[NonSerialized]
			public float Float_13;

			// Token: 0x0401075C RID: 67420
			[NonSerialized]
			public float Float_14;
		}

		// Token: 0x02002FE5 RID: 12261
		protected class Berserk : ActiveHealthController.GClass3008, GInterface350, IEffect, GInterface334
		{
			// Token: 0x17003162 RID: 12642
			// (get) Token: 0x06013AC6 RID: 80582 RVA: 0x0024D7D4 File Offset: 0x0024B9D4
			public override float DefaultDelayTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Berserk.DefaultDelay;
				}
			}

			// Token: 0x17003163 RID: 12643
			// (get) Token: 0x06013AC7 RID: 80583 RVA: 0x0024D7E5 File Offset: 0x0024B9E5
			public override float DefaultWorkTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Berserk.WorkingTime;
				}
			}

			// Token: 0x17003164 RID: 12644
			// (get) Token: 0x06013AC8 RID: 80584 RVA: 0x0024D7F6 File Offset: 0x0024B9F6
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Berserk.DefaultResidueTime;
				}
			}
		}

		// Token: 0x02002FE6 RID: 12262
		protected class LightBleeding : ActiveHealthController.Bleeding, GInterface339, GInterface341, GInterface333, GInterface326, IEffect, GInterface327
		{
			// Token: 0x17003165 RID: 12645
			// (get) Token: 0x06013ACA RID: 80586 RVA: 0x0024D80F File Offset: 0x0024BA0F
			public override GClass3019.GClass3022 Settings
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.LightBleeding;
				}
			}

			// Token: 0x17003166 RID: 12646
			// (get) Token: 0x06013ACB RID: 80587 RVA: 0x0024D81B File Offset: 0x0024BA1B
			public override DamageInfoStruct DamageInfo
			{
				get
				{
					return GClass3051.LightBleedingDamage;
				}
			}
		}

		// Token: 0x02002FE7 RID: 12263
		protected class HeavyBleeding : ActiveHealthController.Bleeding, GInterface340, GInterface341, GInterface333, GInterface326, IEffect, GInterface327
		{
			// Token: 0x17003167 RID: 12647
			// (get) Token: 0x06013ACD RID: 80589 RVA: 0x0024D82A File Offset: 0x0024BA2A
			public override GClass3019.GClass3022 Settings
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.HeavyBleeding;
				}
			}

			// Token: 0x17003168 RID: 12648
			// (get) Token: 0x06013ACE RID: 80590 RVA: 0x0024D836 File Offset: 0x0024BA36
			public override DamageInfoStruct DamageInfo
			{
				get
				{
					return GClass3051.HeavyBleedingDamage;
				}
			}

			// Token: 0x06013ACF RID: 80591 RVA: 0x006D6AB8 File Offset: 0x006D4CB8
			public override void Removed()
			{
				base.HealthController.AddEffect<ActiveHealthController.Wound>(base.BodyPart, null, null, null, null, null);
			}
		}

		// Token: 0x02002FE8 RID: 12264
		public abstract class Bleeding : ActiveHealthController.GClass3008
		{
			// Token: 0x17003169 RID: 12649
			// (get) Token: 0x06013AD1 RID: 80593
			public abstract GClass3019.GClass3022 Settings { get; }

			// Token: 0x1700316A RID: 12650
			// (get) Token: 0x06013AD2 RID: 80594 RVA: 0x0024D845 File Offset: 0x0024BA45
			public float DamageEnergy
			{
				get
				{
					return this.Settings.DamageEnergy;
				}
			}

			// Token: 0x1700316B RID: 12651
			// (get) Token: 0x06013AD3 RID: 80595 RVA: 0x0024D852 File Offset: 0x0024BA52
			public float EnergyLoopTime
			{
				get
				{
					return this.Settings.EnergyLoopTime;
				}
			}

			// Token: 0x1700316C RID: 12652
			// (get) Token: 0x06013AD4 RID: 80596
			public abstract DamageInfoStruct DamageInfo { get; }

			// Token: 0x1700316D RID: 12653
			// (get) Token: 0x06013AD5 RID: 80597 RVA: 0x0024D85F File Offset: 0x0024BA5F
			public override float DefaultDelayTime
			{
				get
				{
					return this.Settings.DefaultDelay;
				}
			}

			// Token: 0x1700316E RID: 12654
			// (get) Token: 0x06013AD6 RID: 80598 RVA: 0x0024D86C File Offset: 0x0024BA6C
			public override float DefaultResidueTime
			{
				get
				{
					return this.Settings.DefaultResidueTime;
				}
			}

			// Token: 0x1700316F RID: 12655
			// (get) Token: 0x06013AD7 RID: 80599 RVA: 0x0024D879 File Offset: 0x0024BA79
			public override float DefaultWorkTime
			{
				get
				{
					if (base.HealthController.SkillManager_0.VitalityBuffBleedStop && this.Settings.EliteVitalityDuration.Positive())
					{
						return this.Settings.EliteVitalityDuration;
					}
					return float.PositiveInfinity;
				}
			}

			// Token: 0x17003170 RID: 12656
			// (get) Token: 0x06013AD8 RID: 80600 RVA: 0x0024D8B5 File Offset: 0x0024BAB5
			public int HealExperience
			{
				get
				{
					return this.Settings.HealExperience;
				}
			}

			// Token: 0x17003171 RID: 12657
			// (get) Token: 0x06013AD9 RID: 80601 RVA: 0x0024D8C2 File Offset: 0x0024BAC2
			public float RemovePrice
			{
				get
				{
					return this.Settings.RemovePrice;
				}
			}

			// Token: 0x06013ADA RID: 80602 RVA: 0x006D6AFC File Offset: 0x006D4CFC
			public virtual void ResetParameters(bool hasDehydration)
			{
				float value = (!hasDehydration || !this.Settings.LifeTimeDehydrated.Positive()) ? this.DefaultWorkTime : Math.Min(this.Settings.LifeTimeDehydrated, this.DefaultWorkTime);
				base.AddWorkTime(new float?(value), true);
				this.Float_15 = (hasDehydration ? this.Settings.DamageHealthDehydrated : this.Settings.DamageHealth);
				this.Float_16 = (hasDehydration ? this.Settings.HealthLoopTimeDehydrated : this.Settings.HealthLoopTime);
				this.SetHealthRatesPerSecond(-this.Float_15 * (float)GClass3058.RealBodyParts.Count / this.Float_16, -this.DamageEnergy / this.EnergyLoopTime, 0f, 0f);
				if (this.Float_17 > this.Float_16)
				{
					this.Float_17 = this.Float_16;
				}
				if (this.Float_18 > this.EnergyLoopTime)
				{
					this.Float_18 = this.EnergyLoopTime;
				}
			}

			// Token: 0x06013ADB RID: 80603 RVA: 0x006D6BF8 File Offset: 0x006D4DF8
			public override void Started()
			{
				ActiveHealthController.Dehydration dehydration = base.HealthController.FindActiveEffect<ActiveHealthController.Dehydration>(EBodyPart.Common);
				this.ResetParameters(dehydration != null);
			}

			// Token: 0x06013ADC RID: 80604 RVA: 0x006D6C1C File Offset: 0x006D4E1C
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_17 += deltaTime;
				if (this.Float_17 >= this.Float_16)
				{
					this.Float_17 -= this.Float_16;
					this.method_5();
				}
				this.Float_18 += deltaTime;
				if (this.Float_18 >= this.Settings.EnergyLoopTime)
				{
					this.Float_18 -= this.Settings.EnergyLoopTime;
					this.method_6();
				}
			}

			// Token: 0x06013ADD RID: 80605 RVA: 0x0024D8CF File Offset: 0x0024BACF
			public override void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
			{
				base.SetHealthRatesPerSecond(health, energy, hydration, temperature);
				this.Float_19 = health;
				this.Float_20 = energy;
			}

			// Token: 0x06013ADE RID: 80606 RVA: 0x006D6CA0 File Offset: 0x006D4EA0
			public void method_5()
			{
				if (base.HealthController.FindActiveEffect<ActiveHealthController.Berserk>(EBodyPart.Common) != null)
				{
					return;
				}
				float num = 0f;
				foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
				{
					num -= base.HealthController.ApplyDamage(bodyPart, this.Float_15, this.DamageInfo);
				}
				num /= this.Float_16;
				if (Math.Abs(this.Float_19 - num) >= 1E-45f)
				{
					this.SetHealthRatesPerSecond(num / base.HealthController.DamageMultiplier, this.Float_20, 0f, 0f);
				}
			}

			// Token: 0x06013ADF RID: 80607 RVA: 0x006D6D58 File Offset: 0x006D4F58
			public void method_6()
			{
				base.HealthController.ChangeEnergy(-this.Settings.DamageEnergy);
				if (base.HealthController.Energy.AtMinimum)
				{
					base.HealthController.AddEffect<ActiveHealthController.Exhaustion>(EBodyPart.Head, null, null, null, null, null);
				}
			}

			// Token: 0x06013AE0 RID: 80608 RVA: 0x0024D8EA File Offset: 0x0024BAEA
			public Bleeding()
			{
			}

			// Token: 0x0401075D RID: 67421
			[NonSerialized]
			public float Float_15;

			// Token: 0x0401075E RID: 67422
			[NonSerialized]
			public float Float_16;

			// Token: 0x0401075F RID: 67423
			[NonSerialized]
			public float Float_17;

			// Token: 0x04010760 RID: 67424
			[NonSerialized]
			public float Float_18;

			// Token: 0x04010761 RID: 67425
			[NonSerialized]
			public float Float_19;

			// Token: 0x04010762 RID: 67426
			[NonSerialized]
			public float Float_20;
		}

		// Token: 0x02002FE9 RID: 12265
		protected class BodyTemperature : ActiveHealthController.GClass3008, GInterface351, IEffect, GInterface334
		{
			// Token: 0x17003172 RID: 12658
			// (get) Token: 0x06013AE1 RID: 80609 RVA: 0x0024D8F2 File Offset: 0x0024BAF2
			public override float DefaultBuildUpTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.BodyTemperature.DefaultBuildUpTime;
				}
			}

			// Token: 0x17003173 RID: 12659
			// (get) Token: 0x06013AE2 RID: 80610 RVA: 0x0024D903 File Offset: 0x0024BB03
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.BodyTemperature.DefaultResidueTime;
				}
			}

			// Token: 0x06013AE3 RID: 80611 RVA: 0x0024D914 File Offset: 0x0024BB14
			public override void Started()
			{
				this.Float_17 = ActiveHealthController.GClass3008.GClass3019_0.BodyTemperature.LoopTime;
				this.SetHealthRatesPerSecond(0f, 0f, 0f, base.Strength / this.DefaultBuildUpTime);
			}

			// Token: 0x06013AE4 RID: 80612 RVA: 0x0024D94D File Offset: 0x0024BB4D
			public override void Residue()
			{
				this.SetHealthRatesPerSecond(0f, 0f, 0f, -base.Strength / this.DefaultResidueTime);
			}

			// Token: 0x06013AE5 RID: 80613 RVA: 0x0024D972 File Offset: 0x0024BB72
			public override void Removed()
			{
				this.SetHealthRatesPerSecond(0f, 0f, 0f, 0f);
				this.RegularUpdate(0f);
			}

			// Token: 0x06013AE6 RID: 80614 RVA: 0x0024D999 File Offset: 0x0024BB99
			public override void ResidualUpdate(float deltaTime)
			{
				this.RegularUpdate(deltaTime);
			}

			// Token: 0x06013AE7 RID: 80615 RVA: 0x006D6DC4 File Offset: 0x006D4FC4
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_16 += deltaTime;
				if (this.Float_16 < this.Float_17 && base.CurStateTimeLeft.Positive())
				{
					return;
				}
				this.Float_16 -= this.Float_17;
				float value = base.CurrentStrength - this.Float_15;
				if (value.IsZero())
				{
					return;
				}
				base.HealthController.method_25(value);
				this.Float_15 = base.CurrentStrength;
				if (base.CurrentStrength.ApproxEquals(base.Strength))
				{
					this.SetHealthRatesPerSecond(0f, 0f, 0f, 0f);
				}
			}

			// Token: 0x04010763 RID: 67427
			[NonSerialized]
			public float Float_15;

			// Token: 0x04010764 RID: 67428
			[NonSerialized]
			public float Float_16;

			// Token: 0x04010765 RID: 67429
			[NonSerialized]
			public float Float_17;
		}

		// Token: 0x02002FEA RID: 12266
		protected class ChronicStaminaFatigue : ActiveHealthController.GClass3008, GInterface366, IEffect, GInterface329
		{
			// Token: 0x17003174 RID: 12660
			// (get) Token: 0x06013AE9 RID: 80617 RVA: 0x0024D9AA File Offset: 0x0024BBAA
			public override GClass3056[] DisplayableVariations
			{
				get
				{
					return this.CustomVariation(this, true);
				}
			}

			// Token: 0x17003175 RID: 12661
			// (get) Token: 0x06013AEA RID: 80618 RVA: 0x0024D9B4 File Offset: 0x0024BBB4
			public float Single_1
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.ChronicStaminaFatigue.EnergyRate + base.Strength * ActiveHealthController.GClass3008.GClass3019_0.ChronicStaminaFatigue.EnergyRatePerStack;
				}
			}

			// Token: 0x06013AEB RID: 80619 RVA: 0x0024D9DC File Offset: 0x0024BBDC
			public GClass3056[] CustomVariation(IEffect effect, bool exactTime)
			{
				this.Gclass3056_0 = new GClass3056(effect, exactTime, this.method_5());
				return new GClass3056[]
				{
					this.Gclass3056_0
				};
			}

			// Token: 0x06013AEC RID: 80620 RVA: 0x006D6E6C File Offset: 0x006D506C
			public List<GClass3054> method_5()
			{
				this.List_0.Clear();
				this.List_0.Add(new GClass3055(GClass3058.EffectName(this), new Func<float>(this.method_7), this.OverallDuration));
				this.List_0.Add(new GClass3054(this.method_6()));
				return this.List_0;
			}

			// Token: 0x06013AED RID: 80621 RVA: 0x006D6EC8 File Offset: 0x006D50C8
			public string method_6()
			{
				return string.Format("EnergyExpensesUp {0}".Localized(null), string.Format(KeyComponent.RedColorFormat, (this.Single_1 * 60f).ToString("F2")));
			}

			// Token: 0x06013AEE RID: 80622 RVA: 0x006D6F08 File Offset: 0x006D5108
			public override void Started()
			{
				base.SetStrength(1f);
				this.SetHealthRatesPerSecond(0f, -this.Single_1, 0f, 0f);
				this.Float_15 = Time.time + ActiveHealthController.GClass3008.GClass3019_0.ChronicStaminaFatigue.TicksEvery;
			}

			// Token: 0x06013AEF RID: 80623 RVA: 0x006D6F58 File Offset: 0x006D5158
			public override void RegularUpdate(float deltaTime)
			{
				if (Time.time > this.Float_15)
				{
					base.HealthController.ChangeEnergy(-this.Single_1 * ActiveHealthController.GClass3008.GClass3019_0.ChronicStaminaFatigue.TicksEvery);
					this.Float_15 = Time.time + ActiveHealthController.GClass3008.GClass3019_0.ChronicStaminaFatigue.TicksEvery;
				}
			}

			// Token: 0x06013AF0 RID: 80624 RVA: 0x0024DA00 File Offset: 0x0024BC00
			public override void SetStrength(float strength)
			{
				base.SetStrength(strength);
				this.SetHealthRatesPerSecond(0f, -this.Single_1, 0f, 0f);
			}

			// Token: 0x06013AF2 RID: 80626 RVA: 0x0024DA43 File Offset: 0x0024BC43
			[CompilerGenerated]
			public float method_7()
			{
				return base.WholeTime;
			}

			// Token: 0x04010766 RID: 67430
			[NonSerialized]
			public float Float_15 = float.MaxValue;

			// Token: 0x04010767 RID: 67431
			[NonSerialized]
			public GClass3056 Gclass3056_0;

			// Token: 0x04010768 RID: 67432
			[NonSerialized]
			public List<GClass3054> List_0 = new List<GClass3054>();
		}

		// Token: 0x02002FEB RID: 12267
		protected class Contusion : ActiveHealthController.GClass3008, GInterface352, IEffect, GInterface331
		{
			// Token: 0x06013AF3 RID: 80627 RVA: 0x0024DA4B File Offset: 0x0024BC4B
			public override void ForceResidue()
			{
				this.SetResidueTime(2f);
				base.ForceResidue();
			}

			// Token: 0x04010769 RID: 67433
			[NonSerialized]
			public const float Float_15 = 2f;
		}

		// Token: 0x02002FEC RID: 12268
		protected class DamageModifier : ActiveHealthController.GClass3008, GInterface373, IEffect
		{
			// Token: 0x17003176 RID: 12662
			// (get) Token: 0x06013AF5 RID: 80629 RVA: 0x0024DA66 File Offset: 0x0024BC66
			public float Single_1
			{
				get
				{
					return 1f + base.Strength;
				}
			}

			// Token: 0x06013AF6 RID: 80630 RVA: 0x0024DA74 File Offset: 0x0024BC74
			public override void Started()
			{
				base.HealthController.method_20(this.Single_1);
				base.Started();
			}

			// Token: 0x06013AF7 RID: 80631 RVA: 0x0024DA8D File Offset: 0x0024BC8D
			public override void Residue()
			{
				base.Residue();
				base.HealthController.method_20(1f / this.Single_1);
			}
		}

		// Token: 0x02002FED RID: 12269
		protected class Dehydration : ActiveHealthController.GClass3008, GInterface343, IEffect, GInterface333
		{
			// Token: 0x17003177 RID: 12663
			// (get) Token: 0x06013AF9 RID: 80633 RVA: 0x0024DAB4 File Offset: 0x0024BCB4
			public override float DefaultDelayTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Dehydration.DefaultDelay;
				}
			}

			// Token: 0x17003178 RID: 12664
			// (get) Token: 0x06013AFA RID: 80634 RVA: 0x0024DAC5 File Offset: 0x0024BCC5
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Dehydration.DefaultResidueTime;
				}
			}

			// Token: 0x17003179 RID: 12665
			// (get) Token: 0x06013AFB RID: 80635 RVA: 0x0024DAD6 File Offset: 0x0024BCD6
			public float Single_1
			{
				get
				{
					if (!base.HealthController.SkillManager_0.MetabolismEliteBuffNoDyhydration)
					{
						return ActiveHealthController.GClass3008.GClass3019_0.Dehydration.DamageOnStrongDehydration;
					}
					return 0f;
				}
			}

			// Token: 0x06013AFC RID: 80636 RVA: 0x006D6FB0 File Offset: 0x006D51B0
			public override void Added()
			{
				base.method_1<ActiveHealthController.Pain>(EBodyPart.Head, new float?(10f), null, null, null);
			}

			// Token: 0x06013AFD RID: 80637 RVA: 0x006D6FEC File Offset: 0x006D51EC
			public override void Started()
			{
				foreach (ActiveHealthController.Bleeding bleeding in base.HealthController.FindActiveEffects<ActiveHealthController.Bleeding>(EBodyPart.Common))
				{
					bleeding.ResetParameters(true);
				}
				float strongDehydrationLoopTime = ActiveHealthController.GClass3008.GClass3019_0.Dehydration.StrongDehydrationLoopTime;
				this.Float_15 = this.Single_1;
				this.SetHealthRatesPerSecond(-this.Float_15 * (float)GClass3058.RealBodyParts.Count / strongDehydrationLoopTime, 0f, 0f, 0f);
			}

			// Token: 0x06013AFE RID: 80638 RVA: 0x006D7084 File Offset: 0x006D5284
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_16 += deltaTime;
				if (this.Float_16 >= ActiveHealthController.GClass3008.GClass3019_0.Dehydration.StrongDehydrationLoopTime)
				{
					if (base.HealthController.Hydration.Current > 0f)
					{
						this.ForceResidue();
						return;
					}
					this.Float_16 -= ActiveHealthController.GClass3008.GClass3019_0.Dehydration.StrongDehydrationLoopTime;
					float single_ = this.Single_1;
					if (!single_.Equals(this.Float_15))
					{
						this.SetHealthRatesPerSecond(-single_ * (float)GClass3058.RealBodyParts.Count / ActiveHealthController.GClass3008.GClass3019_0.Dehydration.StrongDehydrationLoopTime, 0f, 0f, 0f);
					}
					foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
					{
						base.HealthController.ApplyDamage(bodyPart, single_, GClass3051.DehydrationDamage);
					}
					this.Float_15 = single_;
				}
			}

			// Token: 0x06013AFF RID: 80639 RVA: 0x006D7190 File Offset: 0x006D5390
			public override void Residue()
			{
				foreach (ActiveHealthController.Bleeding bleeding in base.HealthController.FindActiveEffects<ActiveHealthController.Bleeding>(EBodyPart.Common))
				{
					bleeding.ResetParameters(false);
				}
			}

			// Token: 0x0401076A RID: 67434
			[NonSerialized]
			public float Float_15;

			// Token: 0x0401076B RID: 67435
			[NonSerialized]
			public float Float_16;
		}

		// Token: 0x02002FEE RID: 12270
		protected class Disorientation : ActiveHealthController.GClass3008, GInterface353, IEffect
		{
			// Token: 0x06013B01 RID: 80641 RVA: 0x0024DB0C File Offset: 0x0024BD0C
			public override void ResidualUpdate(float deltaTime)
			{
				if (base.HealthController.FindActiveEffect<ActiveHealthController.Contusion>(EBodyPart.Common) == null && base.HealthController.FindActiveEffect<ActiveHealthController.Dehydration>(EBodyPart.Common) == null)
				{
					this.ForceRemove();
				}
			}
		}

		// Token: 0x02002FEF RID: 12271
		protected class Encumbered : ActiveHealthController.GClass3008, GInterface364, IEffect, GInterface329
		{
			// Token: 0x1700317A RID: 12666
			// (get) Token: 0x06013B03 RID: 80643 RVA: 0x0024DB38 File Offset: 0x0024BD38
			public override GClass3056[] DisplayableVariations
			{
				get
				{
					return this.method_5(this, true);
				}
			}

			// Token: 0x06013B04 RID: 80644 RVA: 0x006D71E4 File Offset: 0x006D53E4
			public GClass3056[] method_5(IEffect effect, bool exactTime)
			{
				Action action_ = this.Action_0;
				if (action_ != null)
				{
					action_();
				}
				base.HealthController.Player.Physical.WeightRelatedValuesUpdated += this.method_6;
				this.Action_0 = new Action(this.method_7);
				this.UpdateDebuffs();
				this.Gclass3056_0 = new GClass3056(effect, exactTime, this.List_0);
				return new GClass3056[]
				{
					this.Gclass3056_0
				};
			}

			// Token: 0x06013B05 RID: 80645 RVA: 0x006D7260 File Offset: 0x006D5460
			public void UpdateDebuffs()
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

			// Token: 0x06013B06 RID: 80646 RVA: 0x0024DB42 File Offset: 0x0024BD42
			public override void Removed()
			{
				Action action_ = this.Action_0;
				if (action_ != null)
				{
					action_();
				}
				base.Removed();
			}

			// Token: 0x06013B07 RID: 80647 RVA: 0x0024DB5B File Offset: 0x0024BD5B
			public void method_6()
			{
				if (this.Gclass3056_0 != null)
				{
					this.UpdateDebuffs();
					this.Gclass3056_0.InvokeInternalBuffChange();
				}
			}

			// Token: 0x06013B09 RID: 80649 RVA: 0x0024DB89 File Offset: 0x0024BD89
			[CompilerGenerated]
			public void method_7()
			{
				base.HealthController.Player.Physical.WeightRelatedValuesUpdated -= this.method_6;
				this.Action_0 = null;
			}

			// Token: 0x0401076C RID: 67436
			[NonSerialized]
			public List<GClass3054> List_0 = new List<GClass3054>();

			// Token: 0x0401076D RID: 67437
			[NonSerialized]
			public Action Action_0;

			// Token: 0x0401076E RID: 67438
			[NonSerialized]
			public GClass3056 Gclass3056_0;
		}

		// Token: 0x02002FF0 RID: 12272
		protected class Endurance : ActiveHealthController.Effect<GStruct392>, GInterface375, IEffect
		{
			// Token: 0x1700317B RID: 12667
			// (get) Token: 0x06013B0A RID: 80650 RVA: 0x0024DBB3 File Offset: 0x0024BDB3
			public bool Absolute
			{
				get
				{
					return this.Store.Absolute;
				}
			}

			// Token: 0x06013B0B RID: 80651 RVA: 0x0024DBC0 File Offset: 0x0024BDC0
			public void Init(bool absolute)
			{
				this.Store.Absolute = absolute;
			}

			// Token: 0x06013B0C RID: 80652 RVA: 0x0024DBCE File Offset: 0x0024BDCE
			public override void Serialize(BinaryWriter writer)
			{
				writer.Write(this.Store.Absolute);
			}

			// Token: 0x06013B0D RID: 80653 RVA: 0x0024DBE1 File Offset: 0x0024BDE1
			public override void Started()
			{
				base.Started();
				base.HealthController.method_4();
			}

			// Token: 0x06013B0E RID: 80654 RVA: 0x0024DBF4 File Offset: 0x0024BDF4
			public override void Residue()
			{
				base.Residue();
				base.HealthController.method_4();
			}
		}

		// Token: 0x02002FF1 RID: 12273
		protected class Exhaustion : ActiveHealthController.GClass3008, GInterface344, IEffect, GInterface333
		{
			// Token: 0x1700317C RID: 12668
			// (get) Token: 0x06013B10 RID: 80656 RVA: 0x0024DC0F File Offset: 0x0024BE0F
			public override float DefaultDelayTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.DefaultDelay;
				}
			}

			// Token: 0x1700317D RID: 12669
			// (get) Token: 0x06013B11 RID: 80657 RVA: 0x0024DC20 File Offset: 0x0024BE20
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.DefaultResidueTime;
				}
			}

			// Token: 0x1700317E RID: 12670
			// (get) Token: 0x06013B12 RID: 80658 RVA: 0x0024DC31 File Offset: 0x0024BE31
			public float Single_1
			{
				get
				{
					if (!base.HealthController.SkillManager_0.MetabolismEliteBuffNoDyhydration)
					{
						return ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.Damage;
					}
					return 0f;
				}
			}

			// Token: 0x06013B13 RID: 80659 RVA: 0x006D73D4 File Offset: 0x006D55D4
			public override void Started()
			{
				this.SetHealthRatesPerSecond(-this.Single_1 * (float)GClass3058.RealBodyParts.Count / ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.DamageLoopTime, 0f, 0f, 0f);
				this.Float_15 = this.Single_1;
			}

			// Token: 0x06013B14 RID: 80660 RVA: 0x006D7428 File Offset: 0x006D5628
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_16 += deltaTime;
				if (this.Float_16 >= ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.DamageLoopTime)
				{
					float single_ = this.Single_1;
					this.Float_16 -= ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.DamageLoopTime;
					if (!single_.Equals(this.Float_15))
					{
						this.SetHealthRatesPerSecond(-single_ * (float)GClass3058.RealBodyParts.Count / ActiveHealthController.GClass3008.GClass3019_0.Exhaustion.DamageLoopTime, 0f, 0f, 0f);
					}
					foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
					{
						base.HealthController.ApplyDamage(bodyPart, single_, GClass3051.ExhaustionDamage);
					}
					this.Float_15 = single_;
				}
				if (!base.HealthController.Energy.AtMinimum)
				{
					this.ForceResidue();
				}
			}

			// Token: 0x0401076F RID: 67439
			[NonSerialized]
			public float Float_15;

			// Token: 0x04010770 RID: 67440
			[NonSerialized]
			public float Float_16;
		}

		// Token: 0x02002FF2 RID: 12274
		protected class Existence : ActiveHealthController.GClass3008, GInterface348, IEffect, GInterface334
		{
			// Token: 0x06013B16 RID: 80662 RVA: 0x006D7530 File Offset: 0x006D5730
			public override void Started()
			{
				this.Float_16 = ActiveHealthController.GClass3008.GClass3019_0.Existence.EnergyLoopTime;
				this.Float_18 = ActiveHealthController.GClass3008.GClass3019_0.Existence.HydrationLoopTime;
				this.Bool_2 = base.HealthController.IsBodyPartDestroyed(EBodyPart.Stomach);
				if (this.Bool_2)
				{
					this.Float_16 /= ActiveHealthController.GClass3008.GClass3019_0.Existence.DestroyedStomachEnergyTimeFactor;
					this.Float_18 /= ActiveHealthController.GClass3008.GClass3019_0.Existence.DestroyedStomachHydrationTimeFactor;
				}
				this.SetHealthRatesPerSecond(0f, -this.method_5(), -this.method_6(), 0f);
			}

			// Token: 0x06013B17 RID: 80663 RVA: 0x006D75D8 File Offset: 0x006D57D8
			public override void RegularUpdate(float deltaTime)
			{
				bool isDestroyed = base.HealthController.Dictionary_0[EBodyPart.Stomach].IsDestroyed;
				if (this.Bool_2 != isDestroyed)
				{
					this.Bool_2 = isDestroyed;
					this.Float_16 = ActiveHealthController.GClass3008.GClass3019_0.Existence.EnergyLoopTime;
					this.Float_18 = ActiveHealthController.GClass3008.GClass3019_0.Existence.HydrationLoopTime;
					if (this.Bool_2)
					{
						this.Float_16 /= ActiveHealthController.GClass3008.GClass3019_0.Existence.DestroyedStomachEnergyTimeFactor;
						this.Float_18 /= ActiveHealthController.GClass3008.GClass3019_0.Existence.DestroyedStomachHydrationTimeFactor;
					}
					this.SetHealthRatesPerSecond(0f, -this.method_5(), -this.method_6(), 0f);
				}
				this.Float_15 += deltaTime;
				if (this.Float_15 >= this.Float_16 && !base.HealthController.Boolean_0)
				{
					this.Float_15 -= this.Float_16;
					base.HealthController.ChangeEnergy(-this.method_5() * this.Float_16);
				}
				this.Float_17 += deltaTime;
				if (this.Float_17 >= this.Float_18 && !base.HealthController.Boolean_0)
				{
					this.Float_17 -= this.Float_18;
					base.HealthController.ChangeHydration(-this.method_6() * this.Float_18);
				}
			}

			// Token: 0x06013B18 RID: 80664 RVA: 0x006D7744 File Offset: 0x006D5944
			public float method_5()
			{
				float num = 1f - base.HealthController.SkillManager_0.HealthEnergy;
				return ActiveHealthController.GClass3008.GClass3019_0.Existence.EnergyDamage * num / this.Float_16;
			}

			// Token: 0x06013B19 RID: 80665 RVA: 0x006D7788 File Offset: 0x006D5988
			public float method_6()
			{
				float num = 1f - base.HealthController.SkillManager_0.HealthHydration;
				return ActiveHealthController.GClass3008.GClass3019_0.Existence.HydrationDamage * num / this.Float_18;
			}

			// Token: 0x04010771 RID: 67441
			[NonSerialized]
			public float Float_15;

			// Token: 0x04010772 RID: 67442
			[NonSerialized]
			public float Float_16;

			// Token: 0x04010773 RID: 67443
			[NonSerialized]
			public float Float_17;

			// Token: 0x04010774 RID: 67444
			[NonSerialized]
			public float Float_18;

			// Token: 0x04010775 RID: 67445
			[NonSerialized]
			public bool Bool_2;
		}

		// Token: 0x02002FF3 RID: 12275
		protected class Flash : ActiveHealthController.GClass3008, GInterface354, IEffect
		{
		}

		// Token: 0x02002FF4 RID: 12276
		protected class Fracture : ActiveHealthController.GClass3008, GInterface342, GInterface333, GInterface326, IEffect, GInterface327
		{
			// Token: 0x1700317F RID: 12671
			// (get) Token: 0x06013B1C RID: 80668 RVA: 0x0024DC77 File Offset: 0x0024BE77
			public GClass3019.GClass3023 FractureSettings
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Fracture;
				}
			}

			// Token: 0x17003180 RID: 12672
			// (get) Token: 0x06013B1D RID: 80669 RVA: 0x0024DC83 File Offset: 0x0024BE83
			public override float DefaultDelayTime
			{
				get
				{
					return this.FractureSettings.DefaultDelay;
				}
			}

			// Token: 0x17003181 RID: 12673
			// (get) Token: 0x06013B1E RID: 80670 RVA: 0x0024DC90 File Offset: 0x0024BE90
			public override float DefaultResidueTime
			{
				get
				{
					return this.FractureSettings.DefaultResidueTime;
				}
			}

			// Token: 0x17003182 RID: 12674
			// (get) Token: 0x06013B1F RID: 80671 RVA: 0x0024DC9D File Offset: 0x0024BE9D
			public int HealExperience
			{
				get
				{
					return this.FractureSettings.HealExperience;
				}
			}

			// Token: 0x17003183 RID: 12675
			// (get) Token: 0x06013B20 RID: 80672 RVA: 0x0024DCAA File Offset: 0x0024BEAA
			public float RemovePrice
			{
				get
				{
					return this.FractureSettings.RemovePrice;
				}
			}

			// Token: 0x06013B21 RID: 80673 RVA: 0x006D77CC File Offset: 0x006D59CC
			public override void Started()
			{
				base.method_1<ActiveHealthController.Pain>(base.BodyPart, new float?(1f), null, null, null);
			}
		}

		// Token: 0x02002FF5 RID: 12277
		protected class Frostbite : ActiveHealthController.GClass3008, GInterface372, IEffect, GInterface329
		{
		}

		// Token: 0x02002FF6 RID: 12278
		protected class FullHealthRegenerationEffect : ActiveHealthController.GClass3008, GInterface338, IEffect, GInterface333
		{
			// Token: 0x06013B24 RID: 80676 RVA: 0x006D780C File Offset: 0x006D5A0C
			public override void Started()
			{
				base.HealthController.FullRestoreBodyPart(EBodyPart.Chest);
				base.HealthController.FullRestoreBodyPart(EBodyPart.LeftArm);
				base.HealthController.FullRestoreBodyPart(EBodyPart.LeftLeg);
				base.HealthController.FullRestoreBodyPart(EBodyPart.RightArm);
				base.HealthController.FullRestoreBodyPart(EBodyPart.RightLeg);
				base.HealthController.FullRestoreBodyPart(EBodyPart.Stomach);
				base.HealthController.FullRestoreBodyPart(EBodyPart.Head);
				base.Started();
			}
		}

		// Token: 0x02002FF7 RID: 12279
		protected class HalloweenBuff : ActiveHealthController.GClass3008, GInterface368, IEffect
		{
		}

		// Token: 0x02002FF8 RID: 12280
		protected class HealthBoost : ActiveHealthController.GClass3008, GInterface374, IEffect
		{
			// Token: 0x06013B27 RID: 80679 RVA: 0x006D787C File Offset: 0x006D5A7C
			public override void Started()
			{
				this.Float_15 = base.Strength * (float)GClass3058.RealBodyParts.Count;
				this.Float_16 = GClass3009<ActiveHealthController.GClass3008>.GClass1728_0.Effects.HealthBoost.LoopTime;
				this.SetHealthRatesPerSecond(this.Float_15, 0f, 0f, 0f);
			}

			// Token: 0x06013B28 RID: 80680 RVA: 0x006D78D8 File Offset: 0x006D5AD8
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_17 += deltaTime;
				if (this.Float_17 < this.Float_16 && base.CurStateTimeLeft.Positive())
				{
					return;
				}
				this.Float_17 -= this.Float_16;
				foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
				{
					if (!base.HealthController.GetBodyPartHealth(bodyPart, false).AtMaximum && !base.HealthController.IsBodyPartDestroyed(bodyPart))
					{
						base.HealthController.ChangeHealth(bodyPart, this.Float_16 * base.Strength, GClass3051.Existence);
					}
				}
			}

			// Token: 0x04010776 RID: 67446
			[NonSerialized]
			public float Float_15;

			// Token: 0x04010777 RID: 67447
			[NonSerialized]
			public float Float_16;

			// Token: 0x04010778 RID: 67448
			[NonSerialized]
			public float Float_17;
		}

		// Token: 0x02002FF9 RID: 12281
		protected class ImmunityPreventedNegativeEffect : ActiveHealthController.GClass3008, GInterface367, IEffect, GInterface329
		{
			// Token: 0x17003184 RID: 12676
			// (get) Token: 0x06013B2A RID: 80682 RVA: 0x0024DCDF File Offset: 0x0024BEDF
			public override float DefaultResidueTime
			{
				get
				{
					return 8f;
				}
			}

			// Token: 0x17003185 RID: 12677
			// (get) Token: 0x06013B2B RID: 80683 RVA: 0x0024DCE6 File Offset: 0x0024BEE6
			public override float DefaultWorkTime
			{
				get
				{
					return 2f;
				}
			}
		}

		// Token: 0x02002FFA RID: 12282
		protected class Intoxication : ActiveHealthController.GClass3008, GInterface346, GInterface333, GInterface335, GInterface326, IEffect, GInterface327
		{
			// Token: 0x17003186 RID: 12678
			// (get) Token: 0x06013B2D RID: 80685 RVA: 0x0024DCF5 File Offset: 0x0024BEF5
			public static EBodyPart DefaultBodyPart
			{
				get
				{
					return EBodyPart.Stomach;
				}
			}

			// Token: 0x17003187 RID: 12679
			// (get) Token: 0x06013B2E RID: 80686 RVA: 0x0024DCF8 File Offset: 0x0024BEF8
			public GClass3019.GClass3030 Settings
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Intoxication;
				}
			}

			// Token: 0x17003188 RID: 12680
			// (get) Token: 0x06013B2F RID: 80687 RVA: 0x0024DD04 File Offset: 0x0024BF04
			public DamageInfoStruct DamageInfo
			{
				get
				{
					return GClass3051.PoisonDamage;
				}
			}

			// Token: 0x17003189 RID: 12681
			// (get) Token: 0x06013B30 RID: 80688 RVA: 0x0024DD0B File Offset: 0x0024BF0B
			public override float DefaultDelayTime
			{
				get
				{
					return this.Settings.DefaultDelay;
				}
			}

			// Token: 0x1700318A RID: 12682
			// (get) Token: 0x06013B31 RID: 80689 RVA: 0x0024DD18 File Offset: 0x0024BF18
			public override float DefaultResidueTime
			{
				get
				{
					return this.Settings.DefaultResidueTime;
				}
			}

			// Token: 0x1700318B RID: 12683
			// (get) Token: 0x06013B32 RID: 80690 RVA: 0x0024DD25 File Offset: 0x0024BF25
			public override float DefaultWorkTime
			{
				get
				{
					return float.PositiveInfinity;
				}
			}

			// Token: 0x1700318C RID: 12684
			// (get) Token: 0x06013B33 RID: 80691 RVA: 0x0024DD2C File Offset: 0x0024BF2C
			public int HealExperience
			{
				get
				{
					return this.Settings.HealExperience;
				}
			}

			// Token: 0x1700318D RID: 12685
			// (get) Token: 0x06013B34 RID: 80692 RVA: 0x0024DD39 File Offset: 0x0024BF39
			public float RemovePrice
			{
				get
				{
					return this.Settings.RemovePrice;
				}
			}

			// Token: 0x06013B35 RID: 80693 RVA: 0x006D79A0 File Offset: 0x006D5BA0
			public override void Started()
			{
				this.Float_15 = this.Settings.DamageHealth;
				SkillManager skillManager_ = base.HealthController.SkillManager_0;
				if (skillManager_ != null)
				{
					skillManager_.ImmunityPoisonBuff.Apply(ref this.Float_15);
				}
				this.Float_16 = this.Settings.HealthLoopTime;
				this.SetHealthRatesPerSecond(-this.Float_15 * (float)GClass3058.RealBodyParts.Count / this.Float_16, 0f, 0f, 0f);
				base.method_1<ActiveHealthController.Pain>(base.BodyPart, new float?(1f), null, null, null);
			}

			// Token: 0x06013B36 RID: 80694 RVA: 0x0024DD46 File Offset: 0x0024BF46
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_17 += deltaTime;
				if (this.Float_17 < this.Float_16)
				{
					return;
				}
				this.Float_17 -= this.Float_16;
				this.method_5();
			}

			// Token: 0x06013B37 RID: 80695 RVA: 0x0024DD7E File Offset: 0x0024BF7E
			public override void SetHealthRatesPerSecond(float health, float energy, float hydration, float temperature)
			{
				base.SetHealthRatesPerSecond(health, energy, hydration, temperature);
				this.Float_18 = health;
			}

			// Token: 0x06013B38 RID: 80696 RVA: 0x006D7A50 File Offset: 0x006D5C50
			public void method_5()
			{
				float num = 0f;
				foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
				{
					num -= base.HealthController.ApplyDamage(bodyPart, this.Float_15, this.DamageInfo);
				}
				num /= this.Float_16;
				if (!this.Float_18.ApproxEquals(num))
				{
					this.SetHealthRatesPerSecond(num / base.HealthController.DamageMultiplier, 0f, 0f, 0f);
				}
			}

			// Token: 0x04010779 RID: 67449
			[NonSerialized]
			public float Float_15;

			// Token: 0x0401077A RID: 67450
			[NonSerialized]
			public float Float_16;

			// Token: 0x0401077B RID: 67451
			[NonSerialized]
			public float Float_17;

			// Token: 0x0401077C RID: 67452
			[NonSerialized]
			public float Float_18;
		}

		// Token: 0x02002FFB RID: 12283
		protected class LethalIntoxication : ActiveHealthController.GClass3008, GInterface347, GInterface333, GInterface326, IEffect, GInterface327, GInterface329
		{
			// Token: 0x1700318E RID: 12686
			// (get) Token: 0x06013B3A RID: 80698 RVA: 0x0024DD9A File Offset: 0x0024BF9A
			public static EBodyPart DefaultBodyPart
			{
				get
				{
					return EBodyPart.Stomach;
				}
			}

			// Token: 0x1700318F RID: 12687
			// (get) Token: 0x06013B3B RID: 80699 RVA: 0x0024DD9D File Offset: 0x0024BF9D
			public override bool Critical
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17003190 RID: 12688
			// (get) Token: 0x06013B3C RID: 80700 RVA: 0x0024DDA0 File Offset: 0x0024BFA0
			public DamageInfoStruct DamageInfoStruct
			{
				get
				{
					return GClass3051.LethalPoisonDamage;
				}
			}

			// Token: 0x17003191 RID: 12689
			// (get) Token: 0x06013B3D RID: 80701 RVA: 0x0024DDA7 File Offset: 0x0024BFA7
			public GClass3019.GClass3031 GClass3031_0
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.LethalIntoxication;
				}
			}

			// Token: 0x17003192 RID: 12690
			// (get) Token: 0x06013B3E RID: 80702 RVA: 0x0024DDB3 File Offset: 0x0024BFB3
			public override float DefaultDelayTime
			{
				get
				{
					return this.GClass3031_0.DefaultDelay;
				}
			}

			// Token: 0x17003193 RID: 12691
			// (get) Token: 0x06013B3F RID: 80703 RVA: 0x0024DDC0 File Offset: 0x0024BFC0
			public override float DefaultResidueTime
			{
				get
				{
					return this.GClass3031_0.DefaultResidueTime;
				}
			}

			// Token: 0x17003194 RID: 12692
			// (get) Token: 0x06013B40 RID: 80704 RVA: 0x0024DDCD File Offset: 0x0024BFCD
			public int HealExperience
			{
				get
				{
					return this.GClass3031_0.HealExperience;
				}
			}

			// Token: 0x17003195 RID: 12693
			// (get) Token: 0x06013B41 RID: 80705 RVA: 0x0024DDDA File Offset: 0x0024BFDA
			public float RemovePrice
			{
				get
				{
					return this.GClass3031_0.RemovePrice;
				}
			}

			// Token: 0x06013B42 RID: 80706 RVA: 0x0024DDE7 File Offset: 0x0024BFE7
			public override void Started()
			{
				base.Started();
				base.HealthController.method_26(100f);
			}

			// Token: 0x06013B43 RID: 80707 RVA: 0x006D7AF0 File Offset: 0x006D5CF0
			public override void Removed()
			{
				base.HealthController.method_26(-100f);
				if (base.ForceRemoved)
				{
					return;
				}
				base.HealthController.ApplyDamage(ActiveHealthController.LethalIntoxication.DefaultBodyPart, 1f, this.DamageInfoStruct);
				base.HealthController.Kill(EDamageType.LethalToxin);
			}
		}

		// Token: 0x02002FFC RID: 12284
		protected class LowEdgeHealth : ActiveHealthController.GClass3008, GInterface356, IEffect
		{
			// Token: 0x17003196 RID: 12694
			// (get) Token: 0x06013B45 RID: 80709 RVA: 0x0024DE07 File Offset: 0x0024C007
			public override float DefaultDelayTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.LowEdgeHealth.DefaultDelay;
				}
			}

			// Token: 0x17003197 RID: 12695
			// (get) Token: 0x06013B46 RID: 80710 RVA: 0x0024DE18 File Offset: 0x0024C018
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.LowEdgeHealth.DefaultResidueTime;
				}
			}

			// Token: 0x06013B47 RID: 80711 RVA: 0x006D7B44 File Offset: 0x006D5D44
			public override void Started()
			{
				if (base.HealthController.SkillManager_0.StressBerserk)
				{
					EBodyPart bodyPart = EBodyPart.Head;
					float? strength = new float?(2f);
					base.method_1<ActiveHealthController.Berserk>(bodyPart, null, null, null, strength);
				}
			}

			// Token: 0x06013B48 RID: 80712 RVA: 0x0024DE29 File Offset: 0x0024C029
			public override void RegularUpdate(float deltaTime)
			{
				if (base.HealthController.GetBodyPartHealth(EBodyPart.Common, false).Current >= ActiveHealthController.GClass3008.GClass3019_0.LowEdgeHealth.StartCommonHealth)
				{
					this.ForceResidue();
				}
			}
		}

		// Token: 0x02002FFD RID: 12285
		protected class MedEffect : ActiveHealthController.Effect<GStruct393>, GInterface376, IEffect, GInterface330, GInterface331, GInterface334
		{
			// Token: 0x17003198 RID: 12696
			// (get) Token: 0x06013B4A RID: 80714 RVA: 0x0024DE5C File Offset: 0x0024C05C
			// (set) Token: 0x06013B4B RID: 80715 RVA: 0x0024DE64 File Offset: 0x0024C064
			public Item MedItem { get; set; }

			// Token: 0x17003199 RID: 12697
			// (get) Token: 0x06013B4C RID: 80716 RVA: 0x0024DE6D File Offset: 0x0024C06D
			// (set) Token: 0x06013B4D RID: 80717 RVA: 0x0024DE75 File Offset: 0x0024C075
			public float Amount { get; set; }

			// Token: 0x1700319A RID: 12698
			// (get) Token: 0x06013B4E RID: 80718 RVA: 0x0024DE7E File Offset: 0x0024C07E
			public bool NoMove
			{
				get
				{
					return this.method_6();
				}
			}

			// Token: 0x06013B4F RID: 80719 RVA: 0x0024DE86 File Offset: 0x0024C086
			public void Init(Item item, float amount)
			{
				this.Store.ItemId = item.Id;
				this.Store.Amount = amount;
				this.MedItem = item;
			}

			// Token: 0x06013B50 RID: 80720 RVA: 0x0024DEAC File Offset: 0x0024C0AC
			public override void Serialize(BinaryWriter writer)
			{
				writer.Write(this.Store.ItemId);
				writer.Write(this.Store.Amount);
			}

			// Token: 0x06013B51 RID: 80721 RVA: 0x0024DED0 File Offset: 0x0024C0D0
			public override void Restored()
			{
				this.MedItem = base.HealthController.InventoryController_0.Inventory.GetPlayerItems(EPlayerItems.All).FirstOrDefault(new Func<Item, bool>(this.method_7));
			}

			// Token: 0x06013B52 RID: 80722 RVA: 0x006D7B98 File Offset: 0x006D5D98
			public override void Added()
			{
				this.HealthEffectsComponent_0 = this.MedItem.GetItemComponent<HealthEffectsComponent>();
				this.MedKitComponent_0 = this.MedItem.GetItemComponent<MedKitComponent>();
				this.FoodDrinkComponent_0 = this.MedItem.GetItemComponent<FoodDrinkComponent>();
				this.Amount = this.Store.Amount;
				IItemOwner owner = this.MedItem.Parent.GetOwner();
				owner.RaiseEvent(new GEventArgs13(this.MedItem, CommandStatus.Begin, owner));
			}

			// Token: 0x06013B53 RID: 80723 RVA: 0x006D7C10 File Offset: 0x006D5E10
			public override void Started()
			{
				base.HealthController.InventoryController_0.ActiveEventAdded += this.method_5;
				base.HealthController.InventoryController_0.StopProcesses();
				if (this.MedKitComponent_0 != null)
				{
					this.Float_16 = this.MedKitComponent_0.HpResourceRate * this.Amount;
				}
				GClass1444 gclass;
				if (this.HealthEffectsComponent_0.HealthEffects.TryGetValue(EHealthFactorType.Energy, out gclass))
				{
					this.Float_17 = gclass.CutPiece(this.Amount).Value;
				}
				GClass1444 gclass2;
				if (this.HealthEffectsComponent_0.HealthEffects.TryGetValue(EHealthFactorType.Hydration, out gclass2))
				{
					this.Float_18 = gclass2.CutPiece(this.Amount).Value;
				}
				if (this.FoodDrinkComponent_0 != null)
				{
					if (this.Float_17 > 0f)
					{
						base.HealthController.SkillManager_0.MetabolismRatioPlus.Apply(ref this.Float_17);
					}
					else if (this.Float_17 < 0f)
					{
						base.HealthController.SkillManager_0.ImmunityMiscEffects.Apply(ref this.Float_17);
					}
					if (this.Float_18 > 0f)
					{
						base.HealthController.SkillManager_0.MetabolismRatioPlus.Apply(ref this.Float_18);
					}
					else if (this.Float_18 < 0f)
					{
						base.HealthController.SkillManager_0.ImmunityMiscEffects.Apply(ref this.Float_18);
					}
				}
				this.SetHealthRatesPerSecond(this.Float_16 / base.WorkStateTime, this.Float_17 / base.WorkStateTime, this.Float_18 / base.WorkStateTime, 0f);
			}

			// Token: 0x06013B54 RID: 80724 RVA: 0x0024DF00 File Offset: 0x0024C100
			public void method_5(GEventArgs1 eventArgs)
			{
				if (GClass3017.DoesEventStopMedEffect(eventArgs, base.HealthController.InventoryController_0.ItemInHands))
				{
					this.ForceResidue();
				}
			}

			// Token: 0x06013B55 RID: 80725 RVA: 0x006D7DA4 File Offset: 0x006D5FA4
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_19 += deltaTime;
				if (this.Float_19 < ActiveHealthController.GClass3008.GClass3019_0.MedEffect.LoopTime && base.CurStateTimeLeft > 0f)
				{
					return;
				}
				float num = (this.Float_19 >= ActiveHealthController.GClass3008.GClass3019_0.MedEffect.LoopTime) ? ActiveHealthController.GClass3008.GClass3019_0.MedEffect.LoopTime : this.Float_19;
				this.Float_19 -= num;
				if (this.FoodDrinkComponent_0 != null)
				{
					float num2 = this.FoodDrinkComponent_0.MaxResource * this.Amount * num / base.WorkStateTime;
					if (this.FoodDrinkComponent_0.HpPercent > 0f)
					{
						this.FoodDrinkComponent_0.HpPercent = Mathf.Max(0f, this.FoodDrinkComponent_0.HpPercent - num2);
						this.FoodDrinkComponent_0.Item.RaiseRefreshEvent(false, true);
						base.HealthController.method_33(this, this.FoodDrinkComponent_0.HpPercent);
					}
				}
				if (!this.Float_16.IsZero())
				{
					float num3 = this.Float_16 * num / base.WorkStateTime;
					GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState = base.HealthController.Dictionary_0[base.BodyPart];
					num3 = Mathf.Min(num3, bodyPartState.Health.Maximum - bodyPartState.Health.Current);
					if (this.MedKitComponent_0 != null)
					{
						num3 = Mathf.Min(num3, this.MedKitComponent_0.HpResource);
					}
					if (!num3.IsZero() && !bodyPartState.IsDestroyed)
					{
						base.HealthController.ChangeHealth(base.BodyPart, num3, GClass3051.MedKitUse);
						if (this.MedKitComponent_0 != null)
						{
							this.MedKitComponent_0.HpResource -= num3;
							this.MedKitComponent_0.Item.RaiseRefreshEvent(false, true);
							base.HealthController.method_33(this, this.MedKitComponent_0.HpResource);
						}
					}
				}
				if (!this.Float_17.IsZero())
				{
					float num4 = Mathf.Min(this.Float_17 * num / base.WorkStateTime, base.HealthController.Energy.Maximum - base.HealthController.Energy.Current);
					if (!num4.IsZero())
					{
						base.HealthController.ChangeEnergy(num4);
						this.Float_13 += num4;
					}
				}
				if (!this.Float_18.IsZero())
				{
					float num5 = Mathf.Min(this.Float_18 * num / base.WorkStateTime, base.HealthController.Hydration.Maximum - base.HealthController.Hydration.Current);
					if (!num5.IsZero())
					{
						base.HealthController.ChangeHydration(num5);
						this.Float_14 += num5;
					}
				}
			}

			// Token: 0x06013B56 RID: 80726 RVA: 0x006D8050 File Offset: 0x006D6250
			public override void Residue()
			{
				base.HealthController.InventoryController_0.ActiveEventAdded -= this.method_5;
				if (!this.Bool_2)
				{
					foreach (EDamageEffectType key in GClass3058.DamageEffectTypes)
					{
						ActiveHealthController.MedEffect.Class2221 @class = new ActiveHealthController.MedEffect.Class2221();
						@class.medEffect_0 = this;
						if (this.HealthEffectsComponent_0.DamageEffects.TryGetValue(key, out @class.damageEffect) && (this.MedKitComponent_0 == null || this.MedKitComponent_0.HpResource >= (float)@class.damageEffect.Cost))
						{
							ActiveHealthController.GClass3008 gclass = null;
							ActiveHealthController.GClass3008 gclass2 = null;
							bool flag = false;
							switch (key)
							{
							case EDamageEffectType.HeavyBleeding:
								gclass2 = base.HealthController.method_16<ActiveHealthController.HeavyBleeding>(base.BodyPart);
								break;
							case EDamageEffectType.LightBleeding:
								gclass2 = base.HealthController.method_16<ActiveHealthController.LightBleeding>(base.BodyPart);
								break;
							case EDamageEffectType.Fracture:
								gclass2 = base.HealthController.method_16<ActiveHealthController.Fracture>(base.BodyPart);
								break;
							case EDamageEffectType.Contusion:
								gclass2 = base.HealthController.method_16<ActiveHealthController.Contusion>(EBodyPart.Head);
								break;
							case EDamageEffectType.Intoxication:
								gclass2 = base.HealthController.method_16<ActiveHealthController.Intoxication>(ActiveHealthController.Intoxication.DefaultBodyPart);
								break;
							case EDamageEffectType.LethalIntoxication:
								gclass2 = base.HealthController.method_16<ActiveHealthController.LethalIntoxication>(ActiveHealthController.LethalIntoxication.DefaultBodyPart);
								break;
							case EDamageEffectType.RadExposure:
								gclass2 = base.HealthController.method_16<ActiveHealthController.RadExposure>(EBodyPart.Stomach);
								break;
							case EDamageEffectType.Pain:
								gclass = base.HealthController.method_14<ActiveHealthController.PainKiller>(EBodyPart.Head, this.MedItem, new float?(this.Amount), new float?(@class.damageEffect.Delay), new float?(base.HealthController.SkillManager_0.ImmunityPainKiller.Apply(@class.damageEffect.Duration * this.Amount)), new float?(@class.damageEffect.FadeOut), new Action<ActiveHealthController.PainKiller>(@class.method_0));
								break;
							case EDamageEffectType.DestroyedPart:
								flag = base.HealthController.RestoreBodyPart(base.BodyPart, (float)UnityEngine.Random.Range(@class.damageEffect.HealthPenaltyMin, @class.damageEffect.HealthPenaltyMax) / 100f);
								break;
							}
							if (gclass != null || gclass2 != null || flag)
							{
								if (this.MedKitComponent_0 != null)
								{
									this.MedKitComponent_0.HpResource -= (float)@class.damageEffect.Cost;
								}
								if (gclass != null)
								{
									base.HealthController.method_46(gclass);
									Action<IEffect> healerDoneEvent = base.HealthController.HealerDoneEvent;
									if (healerDoneEvent != null)
									{
										healerDoneEvent(gclass);
									}
								}
								if (gclass2 != null || flag)
								{
									base.HealthController.method_46(gclass2);
									Action<IEffect> healerDoneEvent2 = base.HealthController.HealerDoneEvent;
									if (healerDoneEvent2 != null)
									{
										healerDoneEvent2(gclass2);
									}
								}
							}
						}
					}
					if (!string.IsNullOrEmpty(this.HealthEffectsComponent_0.StimulatorBuffs))
					{
						base.HealthController.method_14<ActiveHealthController.Stimulator>(EBodyPart.Head, this.MedItem, new float?(this.Amount), null, null, null, new Action<ActiveHealthController.Stimulator>(this.method_8));
					}
					if (this.MedKitComponent_0 != null && this.MedKitComponent_0.HpResourceRate.IsZero())
					{
						this.MedKitComponent_0.HpResource = Mathf.Round(this.MedKitComponent_0.HpResource - 1f);
						this.MedKitComponent_0.Item.RaiseRefreshEvent(false, true);
						base.HealthController.method_33(this, this.MedKitComponent_0.HpResource);
					}
				}
				else
				{
					float num = base.WholeTime - base.DelayTime;
					float itemRemoveAfterInterruptionTime = Singleton<BackendConfigSettingsClass>.Instance.ItemsSettings.ItemRemoveAfterInterruptionTime;
					if (this.MedKitComponent_0 != null && num > itemRemoveAfterInterruptionTime && this.MedKitComponent_0.HpResourceRate.IsZero())
					{
						this.MedKitComponent_0.HpResource = Mathf.Round(this.MedKitComponent_0.HpResource - 1f);
					}
					if (this.MedKitComponent_0 == null && this.FoodDrinkComponent_0 == null && num > itemRemoveAfterInterruptionTime)
					{
						this.Bool_2 = false;
					}
					if (num < itemRemoveAfterInterruptionTime)
					{
						base.HealthController.ChangeEnergy((this.Float_13 > 0f) ? (-this.Float_13) : Mathf.Abs(this.Float_13));
						base.HealthController.ChangeHydration((this.Float_14 > 0f) ? (-this.Float_14) : Mathf.Abs(this.Float_14));
					}
				}
				if (this.MedKitComponent_0 != null)
				{
					this.MedKitComponent_0.HpResource = Mathf.Floor(this.MedKitComponent_0.HpResource);
					this.MedKitComponent_0.Item.RaiseRefreshEvent(false, true);
					base.HealthController.method_33(this, this.MedKitComponent_0.HpResource);
				}
				if (this.FoodDrinkComponent_0 != null)
				{
					this.FoodDrinkComponent_0.HpPercent = Mathf.Floor(this.FoodDrinkComponent_0.HpPercent);
					this.FoodDrinkComponent_0.Item.RaiseRefreshEvent(false, true);
					base.HealthController.method_33(this, this.FoodDrinkComponent_0.HpPercent);
				}
				IItemOwner owner = this.MedItem.Parent.GetOwner();
				owner.RaiseEvent(new GEventArgs13(this.MedItem, CommandStatus.Succeed, owner));
				if (((this.MedKitComponent_0 != null && this.MedKitComponent_0.HpResource <= 0f) || (this.FoodDrinkComponent_0 != null && this.FoodDrinkComponent_0.HpPercent <= 0f) || (this.MedKitComponent_0 == null && this.FoodDrinkComponent_0 == null && !this.Bool_2)) && GClass3017.RemoveItem(this.MedItem))
				{
					base.HealthController.method_33(this, -1f);
				}
			}

			// Token: 0x06013B57 RID: 80727 RVA: 0x0024DF20 File Offset: 0x0024C120
			public override void ForceResidue()
			{
				this.Bool_2 = true;
				base.ForceResidue();
			}

			// Token: 0x06013B58 RID: 80728 RVA: 0x0024DF2F File Offset: 0x0024C12F
			public override void ForceRemove()
			{
				this.Bool_2 = true;
				base.ForceRemove();
			}

			// Token: 0x06013B59 RID: 80729 RVA: 0x006D85F4 File Offset: 0x006D67F4
			public bool method_6()
			{
				return ((base.BodyPart == EBodyPart.LeftLeg || base.BodyPart == EBodyPart.RightLeg) && this.HealthEffectsComponent_0.AffectsAny(new EDamageEffectType[]
				{
					EDamageEffectType.Fracture
				}) && base.HealthController.FindActiveEffect<GInterface342>(base.BodyPart) != null) || this.HealthEffectsComponent_0.AffectsAny(new EDamageEffectType[]
				{
					EDamageEffectType.DestroyedPart
				});
			}

			// Token: 0x06013B5B RID: 80731 RVA: 0x0024DF46 File Offset: 0x0024C146
			[CompilerGenerated]
			public bool method_7(Item i)
			{
				return i.Id == this.Store.ItemId;
			}

			// Token: 0x06013B5C RID: 80732 RVA: 0x0024DF5E File Offset: 0x0024C15E
			[CompilerGenerated]
			public void method_8(ActiveHealthController.Stimulator e)
			{
				e.StoreValues(this.HealthEffectsComponent_0.StimulatorBuffs, this.MedItem.TemplateId, EBodyPart.Head);
			}

			// Token: 0x0401077D RID: 67453
			[CompilerGenerated]
			[NonSerialized]
			public Item Item_0;

			// Token: 0x0401077E RID: 67454
			[CompilerGenerated]
			[NonSerialized]
			public float Float_15;

			// Token: 0x0401077F RID: 67455
			[NonSerialized]
			public HealthEffectsComponent HealthEffectsComponent_0;

			// Token: 0x04010780 RID: 67456
			[NonSerialized]
			public MedKitComponent MedKitComponent_0;

			// Token: 0x04010781 RID: 67457
			[NonSerialized]
			public FoodDrinkComponent FoodDrinkComponent_0;

			// Token: 0x04010782 RID: 67458
			[NonSerialized]
			public float Float_16;

			// Token: 0x04010783 RID: 67459
			[NonSerialized]
			public float Float_17;

			// Token: 0x04010784 RID: 67460
			[NonSerialized]
			public float Float_18;

			// Token: 0x04010785 RID: 67461
			[NonSerialized]
			public float Float_19;

			// Token: 0x04010786 RID: 67462
			[NonSerialized]
			public bool Bool_2;

			// Token: 0x02003A90 RID: 14992
			[CompilerGenerated]
			public class Class2221
			{
				// Token: 0x06016107 RID: 90375 RVA: 0x0026937B File Offset: 0x0026757B
				public void method_0(ActiveHealthController.PainKiller x)
				{
					x.StoreValues(this.medEffect_0.MedItem.TemplateId, this.damageEffect.Duration);
				}

				// Token: 0x04012B7A RID: 76666
				public GClass1443 damageEffect;

				// Token: 0x04012B7B RID: 76667
				public ActiveHealthController.MedEffect medEffect_0;
			}
		}

		// Token: 0x02002FFE RID: 12286
		protected class MisfireEffect : ActiveHealthController.GClass3008, GInterface369, IEffect
		{
		}

		// Token: 0x02002FFF RID: 12287
		protected class MildMusclePain : ActiveHealthController.MusclePain, GInterface379, GInterface378, GInterface333, IEffect, GInterface336
		{
		}

		// Token: 0x02003000 RID: 12288
		protected class SevereMusclePain : ActiveHealthController.MusclePain, GInterface380, GInterface378, GInterface333, IEffect, GInterface336
		{
		}

		// Token: 0x02003001 RID: 12289
		public abstract class MusclePain : ActiveHealthController.GClass3008
		{
			// Token: 0x06013B60 RID: 80736 RVA: 0x0024DF9A File Offset: 0x0024C19A
			public override Profile.ProfileHealthClass.GClass2206 Store()
			{
				Profile.ProfileHealthClass.GClass2206 gclass = base.Store();
				gclass.Time = base.TimeLeft;
				return gclass;
			}

			// Token: 0x06013B61 RID: 80737 RVA: 0x0024DFAE File Offset: 0x0024C1AE
			public MusclePain()
			{
			}
		}

		// Token: 0x02003002 RID: 12290
		protected class OverEncumbered : ActiveHealthController.GClass3008, GInterface365, IEffect, GInterface329
		{
			// Token: 0x1700319B RID: 12699
			// (get) Token: 0x06013B62 RID: 80738 RVA: 0x0024DFB6 File Offset: 0x0024C1B6
			public override GClass3056[] DisplayableVariations
			{
				get
				{
					return this.GetDisplayVariations(this, true);
				}
			}

			// Token: 0x06013B63 RID: 80739 RVA: 0x0024DFC0 File Offset: 0x0024C1C0
			public GClass3056[] GetDisplayVariations(IEffect effect, bool exactTime)
			{
				this.UpdateDebuffs();
				this.Gclass3056_0 = new GClass3056(effect, exactTime, this.List_0);
				return new GClass3056[]
				{
					this.Gclass3056_0
				};
			}

			// Token: 0x06013B64 RID: 80740 RVA: 0x006D865C File Offset: 0x006D685C
			public virtual void UpdateDebuffs()
			{
				this.List_0.Clear();
				this.List_0.Add(new GClass3054(string.Format(KeyComponent.WhiteColorFormat, "OVERWEIGHT_EFFECT_HUGE_OVERWEIGHT {0}".Localized(null))));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_SPRINT".Localized(null)));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_STANCE".Localized(null)));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_PRONE".Localized(null)));
				this.List_0.Add(new GClass3054("OVERWEIGHT_EFFECT_DRAIN".Localized(null)));
			}

			// Token: 0x04010787 RID: 67463
			[NonSerialized]
			public List<GClass3054> List_0 = new List<GClass3054>();

			// Token: 0x04010788 RID: 67464
			[NonSerialized]
			public GClass3056 Gclass3056_0;
		}

		// Token: 0x02003003 RID: 12291
		protected class Pain : ActiveHealthController.GClass3008, GInterface357, GInterface326, IEffect, GInterface337
		{
			// Token: 0x1700319C RID: 12700
			// (get) Token: 0x06013B66 RID: 80742 RVA: 0x0024DFFD File Offset: 0x0024C1FD
			public static float DefaultResidue
			{
				get
				{
					return 15f;
				}
			}

			// Token: 0x1700319D RID: 12701
			// (get) Token: 0x06013B67 RID: 80743 RVA: 0x0024E004 File Offset: 0x0024C204
			public override float DefaultBuildUpTime
			{
				get
				{
					return 0.1f;
				}
			}

			// Token: 0x1700319E RID: 12702
			// (get) Token: 0x06013B68 RID: 80744 RVA: 0x0024E00B File Offset: 0x0024C20B
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.Pain.DefaultResidue;
				}
			}

			// Token: 0x1700319F RID: 12703
			// (get) Token: 0x06013B69 RID: 80745 RVA: 0x0024E012 File Offset: 0x0024C212
			public int HealExperience
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Pain.HealExperience;
				}
			}

			// Token: 0x170031A0 RID: 12704
			// (get) Token: 0x06013B6A RID: 80746 RVA: 0x0024E023 File Offset: 0x0024C223
			public Type[] HiddenByTypes
			{
				get
				{
					return ActiveHealthController.PAIN_HIDDEN_BY;
				}
			}

			// Token: 0x06013B6B RID: 80747 RVA: 0x006D8708 File Offset: 0x006D6908
			public override void Init(ActiveHealthController health, EBodyPart bodyPart, float? delayTime, float? workTime, float? residueTime, float strength, int? updateTime)
			{
				float num = Mathf.Max(1f - health.SkillManager_0.StressPain, 0.01f);
				if (workTime != null && !float.IsPositiveInfinity(workTime.Value))
				{
					workTime *= num;
				}
				residueTime *= num;
				strength *= num;
				base.Init(health, bodyPart, delayTime, workTime, residueTime, strength, updateTime);
			}

			// Token: 0x06013B6C RID: 80748 RVA: 0x0024E02A File Offset: 0x0024C22A
			public override void Started()
			{
				this.Nullable_0 = new float?(0f);
			}

			// Token: 0x06013B6D RID: 80749 RVA: 0x006D87BC File Offset: 0x006D69BC
			public override void RegularUpdate(float deltaTime)
			{
				if (this.Nullable_0 != null)
				{
					this.Nullable_0 += deltaTime;
					float? nullable_ = this.Nullable_0;
					float tremorDelay = ActiveHealthController.GClass3008.GClass3019_0.Pain.TremorDelay;
					if (nullable_.GetValueOrDefault() >= tremorDelay & nullable_ != null)
					{
						this.Nullable_0 = null;
						base.method_1<ActiveHealthController.Tremor>(EBodyPart.Head, null, null, null, null);
					}
				}
			}

			// Token: 0x06013B6E RID: 80750 RVA: 0x0024E03C File Offset: 0x0024C23C
			public override void ForceResidue()
			{
				this.SetResidueTime(2f);
				base.ForceResidue();
			}

			// Token: 0x04010789 RID: 67465
			[NonSerialized]
			public const float Float_15 = 2f;

			// Token: 0x0401078A RID: 67466
			[NonSerialized]
			public float? Nullable_0;
		}

		// Token: 0x02003004 RID: 12292
		protected class PainKiller : ActiveHealthController.GClass3008, GInterface358, IEffect, GInterface332, GInterface334, GInterface330
		{
			// Token: 0x170031A1 RID: 12705
			// (get) Token: 0x06013B70 RID: 80752 RVA: 0x0024E057 File Offset: 0x0024C257
			// (set) Token: 0x06013B71 RID: 80753 RVA: 0x0024E05F File Offset: 0x0024C25F
			public string ItemTemplateId { get; set; }

			// Token: 0x170031A2 RID: 12706
			// (get) Token: 0x06013B72 RID: 80754 RVA: 0x0024E068 File Offset: 0x0024C268
			// (set) Token: 0x06013B73 RID: 80755 RVA: 0x0024E070 File Offset: 0x0024C270
			public float MaxDuration { get; set; }

			// Token: 0x06013B74 RID: 80756 RVA: 0x006D8870 File Offset: 0x006D6A70
			public void UpdateWithSameOne(float strength)
			{
				float num = this.MaxDuration * strength;
				base.AddWorkTime(new float?(Mathf.Clamp(base.TimeLeft + num, 0f, this.MaxDuration)), true);
			}

			// Token: 0x06013B75 RID: 80757 RVA: 0x0024E079 File Offset: 0x0024C279
			public void StoreValues(string templateId, float duration)
			{
				this.ItemTemplateId = templateId;
				this.MaxDuration = duration;
			}

			// Token: 0x0401078B RID: 67467
			[CompilerGenerated]
			[NonSerialized]
			public string String_0;

			// Token: 0x0401078C RID: 67468
			[CompilerGenerated]
			[NonSerialized]
			public float Float_15;
		}

		// Token: 0x02003005 RID: 12293
		protected class PanicEffect : ActiveHealthController.GClass3008, GInterface371, IEffect
		{
		}

		// Token: 0x02003006 RID: 12294
		protected class RadExposure : ActiveHealthController.GClass3008, GInterface345, IEffect, GInterface333
		{
			// Token: 0x06013B78 RID: 80760 RVA: 0x0024E099 File Offset: 0x0024C299
			public override void Started()
			{
				this.SetHealthRatesPerSecond(-ActiveHealthController.GClass3008.GClass3019_0.RadExposure.Damage / ActiveHealthController.GClass3008.GClass3019_0.RadExposure.DamageLoopTime, 0f, 0f, 0f);
			}

			// Token: 0x06013B79 RID: 80761 RVA: 0x006D88AC File Offset: 0x006D6AAC
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_15 += deltaTime;
				if (this.Float_15 >= ActiveHealthController.GClass3008.GClass3019_0.RadExposure.DamageLoopTime)
				{
					this.Float_15 -= ActiveHealthController.GClass3008.GClass3019_0.RadExposure.DamageLoopTime;
					float damage = ActiveHealthController.GClass3008.GClass3019_0.RadExposure.Damage;
					foreach (EBodyPart bodyPart in GClass3058.RealBodyParts)
					{
						base.HealthController.ApplyDamage(bodyPart, damage, GClass3051.RadiationDamage);
					}
				}
			}

			// Token: 0x0401078D RID: 67469
			[NonSerialized]
			public float Float_15;
		}

		// Token: 0x02003007 RID: 12295
		protected class Regeneration : ActiveHealthController.GClass3008, GInterface349, IEffect, GInterface334
		{
		}

		// Token: 0x02003008 RID: 12296
		protected class SandingScreen : ActiveHealthController.GClass3008, GInterface359, IEffect
		{
		}

		// Token: 0x02003009 RID: 12297
		protected class ScavRegeneration : ActiveHealthController.GClass3008, GInterface349, IEffect, GInterface334
		{
			// Token: 0x06013B7D RID: 80765 RVA: 0x006D8958 File Offset: 0x006D6B58
			public override void Started()
			{
				IEnumerable<EBodyPart> ienumerable_;
				if (base.BodyPart == EBodyPart.Head)
				{
					IEnumerable<EBodyPart> keys = base.HealthController.Dictionary_0.Keys;
					ienumerable_ = keys;
				}
				else
				{
					ienumerable_ = base.BodyPart.ToEnumerable<EBodyPart>();
				}
				this.Ienumerable_0 = ienumerable_;
				float num = base.Strength / 60f;
				this.Float_16 = num * 3f;
				this.SetHealthRatesPerSecond(num * (float)this.Ienumerable_0.Count<EBodyPart>(), 0f, 0f, 0f);
			}

			// Token: 0x06013B7E RID: 80766 RVA: 0x006D89D0 File Offset: 0x006D6BD0
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_17 += deltaTime;
				if (this.Float_17 < 3f)
				{
					return;
				}
				this.Float_17 -= 3f;
				foreach (EBodyPart ebodyPart in this.Ienumerable_0)
				{
					GClass3009<ActiveHealthController.GClass3008>.BodyPartState bodyPartState;
					if (base.HealthController.Dictionary_0.TryGetValue(ebodyPart, out bodyPartState) && bodyPartState.IsDestroyed)
					{
						base.HealthController.RestoreBodyPart(ebodyPart, 1f);
					}
					base.HealthController.ChangeHealth(ebodyPart, this.Float_16, GClass3051.Existence);
				}
			}

			// Token: 0x0401078E RID: 67470
			[NonSerialized]
			public const float Float_15 = 3f;

			// Token: 0x0401078F RID: 67471
			[NonSerialized]
			public float Float_16;

			// Token: 0x04010790 RID: 67472
			[NonSerialized]
			public float Float_17;

			// Token: 0x04010791 RID: 67473
			[NonSerialized]
			public IEnumerable<EBodyPart> Ienumerable_0;
		}

		// Token: 0x0200300A RID: 12298
		protected class StaminaZero : ActiveHealthController.GClass3008, GInterface370, IEffect, GInterface330
		{
			// Token: 0x06013B80 RID: 80768 RVA: 0x006D8A8C File Offset: 0x006D6C8C
			public override void Started()
			{
				base.Started();
				if (base.HealthController != null && !(base.HealthController.Player == null))
				{
					BasePhysicalClass physical = base.HealthController.Player.Physical;
					physical.Stamina.Current = 0f;
					physical.Stamina.InvokeChangedAction();
					physical.HandsStamina.Current = 0f;
					physical.HandsStamina.InvokeChangedAction();
					return;
				}
			}
		}

		// Token: 0x0200300B RID: 12299
		protected class Stimulator : ActiveHealthController.Effect<GStruct394>, GInterface377, IEffect, GInterface330, GInterface334, GInterface332
		{
			// Token: 0x170031A3 RID: 12707
			// (get) Token: 0x06013B82 RID: 80770 RVA: 0x0024E0F8 File Offset: 0x0024C2F8
			public override GClass3056[] DisplayableVariations
			{
				get
				{
					return GClass3018.GetDisplayableVariations(this);
				}
			}

			// Token: 0x170031A4 RID: 12708
			// (get) Token: 0x06013B83 RID: 80771 RVA: 0x0024E100 File Offset: 0x0024C300
			// (set) Token: 0x06013B84 RID: 80772 RVA: 0x0024E108 File Offset: 0x0024C308
			public IPlayerBuff[] ActiveBuffs { get; set; }

			// Token: 0x170031A5 RID: 12709
			// (get) Token: 0x06013B85 RID: 80773 RVA: 0x0024E111 File Offset: 0x0024C311
			public string ItemTemplateId
			{
				get
				{
					return this.Store.ItemTemplateId;
				}
			}

			// Token: 0x170031A6 RID: 12710
			// (get) Token: 0x06013B86 RID: 80774 RVA: 0x0024E11E File Offset: 0x0024C31E
			public string Name
			{
				get
				{
					return this.Store.BuffsName;
				}
			}

			// Token: 0x06013B87 RID: 80775 RVA: 0x0024E12B File Offset: 0x0024C32B
			public bool method_5(ActiveHealthController.Stimulator.Class2222 buff)
			{
				return buff.Settings.AppliesTo.IsNullOrEmpty<EBodyPart>() || buff.Settings.AppliesTo.Contains(this.Store.LastAppliedTo);
			}

			// Token: 0x170031A7 RID: 12711
			// (get) Token: 0x06013B88 RID: 80776 RVA: 0x0024E15C File Offset: 0x0024C35C
			public ActiveHealthController.Stimulator.Class2222[] Class2222_0
			{
				get
				{
					return Array.ConvertAll<IPlayerBuff, ActiveHealthController.Stimulator.Class2222>(this.ActiveBuffs, new Converter<IPlayerBuff, ActiveHealthController.Stimulator.Class2222>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_0));
				}
			}

			// Token: 0x06013B89 RID: 80777 RVA: 0x006D8B00 File Offset: 0x006D6D00
			public void UpdateWithSameOne(float strength = 1f)
			{
				for (int i = 0; i < this.ActiveBuffs.Length; i++)
				{
					IPlayerBuff playerBuff = this.ActiveBuffs[i];
					playerBuff.IncreaseBySameBuff(this.Float_15, strength, base.HealthController.SkillManager_0);
					base.HealthController.method_6(playerBuff, true);
					if (playerBuff.Active)
					{
						base.HealthController.method_34(this, i, playerBuff.Active, playerBuff.Value, playerBuff.Settings.Duration, playerBuff.Settings.Delay);
					}
				}
			}

			// Token: 0x06013B8A RID: 80778 RVA: 0x0024E188 File Offset: 0x0024C388
			public void StoreValues(string buffsName, string templateId, EBodyPart appliedTo)
			{
				this.Store.BuffsName = buffsName;
				this.Store.ItemTemplateId = templateId;
				this.Store.LastAppliedTo = appliedTo;
			}

			// Token: 0x06013B8B RID: 80779 RVA: 0x006D8B88 File Offset: 0x006D6D88
			public override void Serialize(BinaryWriter writer)
			{
				writer.Write(this.Store.BuffsName);
				writer.Write(this.ActiveBuffs.Count(new Func<IPlayerBuff, bool>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_1)));
				for (int i = 0; i < this.ActiveBuffs.Length; i++)
				{
					if (this.ActiveBuffs[i].Active)
					{
						writer.Write((byte)i);
						writer.Write(this.ActiveBuffs[i].Value);
						writer.Write(this.ActiveBuffs[i].Settings.Duration);
						writer.Write(this.ActiveBuffs[i].Settings.Delay);
					}
				}
			}

			// Token: 0x06013B8C RID: 80780 RVA: 0x006D8C44 File Offset: 0x006D6E44
			public override void Added()
			{
				GClass3019.GClass3044.GClass3045[] array = ActiveHealthController.GClass3008.GClass3019_0.Stimulator.Buffs[this.Store.BuffsName];
				this.ActiveBuffs = new IPlayerBuff[array.Length];
				for (int i = 0; i < this.ActiveBuffs.Length; i++)
				{
					this.ActiveBuffs[i] = new ActiveHealthController.Stimulator.Class2222
					{
						OriginalSettings = array[i],
						Settings = ActiveHealthController.GClass3008.GClass3019_0.Stimulator.GetPersonalBuffSettings(this.Store.BuffsName, i, base.HealthController.SkillManager_0, base.Strength),
						BodyPart = base.BodyPart
					};
				}
			}

			// Token: 0x06013B8D RID: 80781 RVA: 0x006D8CE8 File Offset: 0x006D6EE8
			public override void Started()
			{
				foreach (ActiveHealthController.Stimulator.Class2222 @class in this.Class2222_0)
				{
					if (base.State == EEffectState.Started && Math.Abs(@class.Settings.Delay) < 1E-45f)
					{
						this.method_6(@class, true);
					}
				}
			}

			// Token: 0x06013B8E RID: 80782 RVA: 0x006D8D38 File Offset: 0x006D6F38
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_15 += deltaTime;
				this.Float_16 += deltaTime;
				foreach (ActiveHealthController.Stimulator.Class2222 @class in this.Class2222_0)
				{
					if (base.State == EEffectState.Started && !@class.Active && !@class.Processed && this.Float_15 >= @class.Settings.Delay)
					{
						this.method_6(@class, true);
					}
				}
				foreach (ActiveHealthController.Stimulator.Class2222 class2 in this.Class2222_0)
				{
					if (base.State == EEffectState.Started && class2.Active && this.Float_15 >= class2.Settings.Delay + class2.Settings.Duration)
					{
						this.method_6(class2, false);
					}
				}
				if (this.Float_16 >= ActiveHealthController.GClass3008.GClass3019_0.Stimulator.BuffLoopTime)
				{
					this.Float_16 -= ActiveHealthController.GClass3008.GClass3019_0.Stimulator.BuffLoopTime;
					foreach (ActiveHealthController.Stimulator.Class2222 class3 in this.Class2222_0)
					{
						if (base.State == EEffectState.Started && class3.Active)
						{
							this.method_7(class3, ActiveHealthController.GClass3008.GClass3019_0.Stimulator.BuffLoopTime);
						}
					}
				}
				if (base.State == EEffectState.Started)
				{
					if (this.Class2222_0.All(new Func<ActiveHealthController.Stimulator.Class2222, bool>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_2)))
					{
						this.ForceResidue();
					}
				}
			}

			// Token: 0x06013B8F RID: 80783 RVA: 0x006D8EB0 File Offset: 0x006D70B0
			public override void Residue()
			{
				foreach (ActiveHealthController.Stimulator.Class2222 @class in this.Class2222_0)
				{
					if (@class.Active)
					{
						this.method_6(@class, false);
					}
				}
			}

			// Token: 0x06013B90 RID: 80784 RVA: 0x0024E1AE File Offset: 0x0024C3AE
			public override void Removed()
			{
			}

			// Token: 0x06013B91 RID: 80785 RVA: 0x006D8EE8 File Offset: 0x006D70E8
			public void method_6(ActiveHealthController.Stimulator.Class2222 buff, bool activate)
			{
				ActiveHealthController.Stimulator.Class2224 @class = new ActiveHealthController.Stimulator.Class2224();
				@class.buff = buff;
				@class.stimulator_0 = this;
				if (activate)
				{
					if (UnityEngine.Random.value >= @class.buff.Settings.Chance)
					{
						@class.buff.Processed = true;
						return;
					}
					if (!@class.buff.Settings.IsBuff && base.HealthController.SkillManager_0.ImmunityAvoidMiscEffectsChance.Roll())
					{
						@class.buff.Processed = true;
						return;
					}
					@class.buff.Active = true;
				}
				else
				{
					@class.buff.Active = false;
					@class.buff.Processed = true;
				}
				switch (@class.buff.Settings.BuffType)
				{
				case EStimulatorBuffType.HealthRate:
					if (activate)
					{
						@class.buff.ValueObj = ActiveHealthController.Stimulator.smethod_0(@class.buff.Settings, base.HealthController.GetBodyPartHealth(base.BodyPart, false).Maximum, null);
					}
					this.method_8();
					goto IL_CBA;
				case EStimulatorBuffType.EnergyRate:
					if (activate)
					{
						@class.buff.ValueObj = ActiveHealthController.Stimulator.smethod_0(@class.buff.Settings, base.HealthController.Energy.Maximum, null);
					}
					this.method_8();
					goto IL_CBA;
				case EStimulatorBuffType.HydrationRate:
					if (activate)
					{
						@class.buff.ValueObj = ActiveHealthController.Stimulator.smethod_0(@class.buff.Settings, base.HealthController.Hydration.Maximum, null);
					}
					this.method_8();
					goto IL_CBA;
				case EStimulatorBuffType.SkillRate:
				{
					SkillClass skillClass = base.HealthController.SkillManager_0.Skills.FirstOrDefault(new Func<SkillClass, bool>(@class.method_0));
					if (skillClass != null)
					{
						if (activate)
						{
							float f = ActiveHealthController.Stimulator.smethod_0(@class.buff.Settings, (float)skillClass.Level, new Vector2?(new Vector2((float)(-(float)skillClass.Level), (float)(60 - skillClass.Level))));
							@class.buff.ValueObj = (float)Mathf.CeilToInt(f);
						}
						int num = Mathf.RoundToInt(@class.buff.Value);
						int num2 = activate ? num : (-num);
						skillClass.Buff += num2;
						goto IL_CBA;
					}
					base.HealthController.HealControllerLogger_0.LogError("Cant find skill {0} for skillRate buff", new object[]
					{
						@class.buff.Settings.SkillName
					});
					goto IL_CBA;
				}
				case EStimulatorBuffType.MaxStamina:
					if (base.HealthController.Player != null)
					{
						if (activate)
						{
							@class.buff.ValueObj = ActiveHealthController.Stimulator.smethod_0(@class.buff.Settings, base.HealthController.Player.Physical.StaminaCapacity, null);
						}
						base.HealthController.Player.Physical.CapacityBuff += (activate ? @class.buff.Value : (-@class.buff.Value));
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.StaminaRate:
					if (base.HealthController.Player != null)
					{
						if (activate)
						{
							@class.buff.ValueObj = ActiveHealthController.Stimulator.smethod_0(@class.buff.Settings, base.HealthController.Player.Physical.StaminaRestoreRate, null);
						}
						base.HealthController.Player.Physical.RestoreRateBuff += (activate ? @class.buff.Value : (-@class.buff.Value));
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.StomachBloodloss:
					if (!@class.buff.Settings.Value.Negative())
					{
						if (activate)
						{
							if (base.HealthController.FindExistingEffect<GInterface341>(EBodyPart.Stomach) == null)
							{
								ActiveHealthController.Stimulator.Class2222 buff2 = @class.buff;
								ActiveHealthController healthController = base.HealthController;
								EBodyPart bodyPart = EBodyPart.Stomach;
								float? num3 = null;
								float? delayTime = num3;
								num3 = null;
								float? workTime = num3;
								num3 = null;
								float? residueTime = num3;
								num3 = null;
								buff2.ValueObj = healthController.AddEffect<ActiveHealthController.LightBleeding>(bodyPart, delayTime, workTime, residueTime, num3, null);
								goto IL_CBA;
							}
							goto IL_CBA;
						}
						else
						{
							ActiveHealthController.GClass3008 gclass = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
							if (gclass == null)
							{
								goto IL_CBA;
							}
							gclass.ForceResidue();
							goto IL_CBA;
						}
					}
					else
					{
						if (activate)
						{
							base.HealthController.method_16<ActiveHealthController.Bleeding>(EBodyPart.Stomach);
							goto IL_CBA;
						}
						goto IL_CBA;
					}
					break;
				case EStimulatorBuffType.ContusionBlur:
				case EStimulatorBuffType.ContusionWiggle:
					if (activate && this.method_5(@class.buff))
					{
						@class.buff.ValueObj = (@class.buff.Settings.Value.IsZero() ? 1f : Mathf.Clamp(@class.buff.Settings.Value, 0f, 1f));
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.Pain:
				{
					if (activate)
					{
						ActiveHealthController.Stimulator.Class2222 buff3 = @class.buff;
						ActiveHealthController healthController2 = base.HealthController;
						EBodyPart bodyPart2 = base.BodyPart;
						float? delayTime2 = new float?(0f);
						float? num3 = null;
						float? workTime2 = num3;
						num3 = null;
						float? residueTime2 = num3;
						num3 = null;
						buff3.ValueObj = healthController2.AddEffect<ActiveHealthController.Pain>(bodyPart2, delayTime2, workTime2, residueTime2, num3, null);
						goto IL_CBA;
					}
					ActiveHealthController.GClass3008 gclass2 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
					if (gclass2 == null)
					{
						goto IL_CBA;
					}
					gclass2.ForceResidue();
					goto IL_CBA;
				}
				case EStimulatorBuffType.HandsTremor:
					if (!@class.buff.Settings.Value.Negative())
					{
						if (activate)
						{
							ActiveHealthController.Stimulator.Class2222 buff4 = @class.buff;
							ActiveHealthController.Tremor[] array = new ActiveHealthController.Tremor[1];
							int num4 = 0;
							ActiveHealthController healthController3 = base.HealthController;
							EBodyPart bodyPart3 = EBodyPart.Head;
							float? num3 = null;
							float? delayTime3 = num3;
							num3 = null;
							float? workTime3 = num3;
							num3 = null;
							float? residueTime3 = num3;
							num3 = null;
							array[num4] = healthController3.AddEffect<ActiveHealthController.Tremor>(bodyPart3, delayTime3, workTime3, residueTime3, num3, null);
							buff4.ValueObj = array;
							goto IL_CBA;
						}
						ActiveHealthController.GClass3008[] array2 = (ActiveHealthController.GClass3008[])@class.buff.ValueObj;
						if (array2 == null)
						{
							goto IL_CBA;
						}
						ActiveHealthController.GClass3008 gclass3 = array2[0];
						if (gclass3 == null)
						{
							goto IL_CBA;
						}
						gclass3.ForceResidue();
						goto IL_CBA;
					}
					else
					{
						if (activate)
						{
							base.HealthController.method_16<ActiveHealthController.Tremor>(EBodyPart.Head);
							goto IL_CBA;
						}
						goto IL_CBA;
					}
					break;
				case EStimulatorBuffType.QuantumTunnelling:
					if (!@class.buff.Settings.Value.Negative())
					{
						if (activate)
						{
							ActiveHealthController.Stimulator.Class2222 buff5 = @class.buff;
							ActiveHealthController healthController4 = base.HealthController;
							EBodyPart bodyPart4 = EBodyPart.Head;
							float? num3 = null;
							float? delayTime4 = num3;
							num3 = null;
							float? workTime4 = num3;
							num3 = null;
							float? residueTime4 = num3;
							num3 = null;
							buff5.ValueObj = healthController4.AddEffect<ActiveHealthController.TunnelVision>(bodyPart4, delayTime4, workTime4, residueTime4, num3, null);
							goto IL_CBA;
						}
						ActiveHealthController.GClass3008 gclass4 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
						if (gclass4 == null)
						{
							goto IL_CBA;
						}
						gclass4.ForceResidue();
						goto IL_CBA;
					}
					else
					{
						if (activate)
						{
							base.HealthController.method_16<ActiveHealthController.TunnelVision>(EBodyPart.Head);
							goto IL_CBA;
						}
						goto IL_CBA;
					}
					break;
				case EStimulatorBuffType.RemoveNegativeEffects:
					if (activate)
					{
						base.HealthController.RemoveNegativeEffects(EBodyPart.Common);
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.RemoveAllBuffs:
				{
					if (!activate)
					{
						goto IL_CBA;
					}
					IEnumerable<ActiveHealthController.GClass3008> ireadOnlyList_ = base.HealthController.IReadOnlyList_0;
					Func<ActiveHealthController.GClass3008, bool> predicate;
					if ((predicate = @class.func_0) == null)
					{
						predicate = (@class.func_0 = new Func<ActiveHealthController.GClass3008, bool>(@class.method_1));
					}
					using (IEnumerator<ActiveHealthController.GClass3008> enumerator = ireadOnlyList_.Where(predicate).GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							ActiveHealthController.GClass3008 gclass5 = enumerator.Current;
							gclass5.ForceResidue();
						}
						goto IL_CBA;
					}
					break;
				}
				case EStimulatorBuffType.RemoveAllBloodLosses:
					break;
				case EStimulatorBuffType.DamageModifier:
				{
					if (activate)
					{
						float value = Mathf.Clamp(@class.buff.Settings.Value, -0.99f, float.PositiveInfinity);
						ActiveHealthController.Stimulator.Class2222 buff6 = @class.buff;
						ActiveHealthController healthController5 = base.HealthController;
						EBodyPart bodyPart5 = base.BodyPart;
						float? num3 = new float?(value);
						buff6.ValueObj = healthController5.AddEffect<ActiveHealthController.DamageModifier>(bodyPart5, null, null, null, num3, null);
						goto IL_CBA;
					}
					ActiveHealthController.GClass3008 gclass6 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
					if (gclass6 == null)
					{
						goto IL_CBA;
					}
					gclass6.ForceResidue();
					goto IL_CBA;
				}
				case EStimulatorBuffType.WeightLimit:
				{
					if (activate)
					{
						ActiveHealthController.Stimulator.Class2222 buff7 = @class.buff;
						ActiveHealthController healthController6 = base.HealthController;
						EBodyPart bodyPart6 = base.BodyPart;
						float? num3 = new float?(@class.buff.Settings.Value);
						buff7.ValueObj = healthController6.AddEffect<ActiveHealthController.Endurance>(bodyPart6, null, null, null, num3, null);
						goto IL_CBA;
					}
					ActiveHealthController.GClass3008 gclass7 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
					if (gclass7 == null)
					{
						goto IL_CBA;
					}
					gclass7.ForceResidue();
					goto IL_CBA;
				}
				case EStimulatorBuffType.UnknownToxin:
					if (activate)
					{
						@class.buff.ValueObj = base.HealthController.DoIntoxication();
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.LethalToxin:
					if (activate)
					{
						GClass3019.GClass3044.GClass3045 originalSettings = @class.buff.OriginalSettings;
						@class.buff.ValueObj = base.HealthController.DoLethalIntoxication(originalSettings.Delay, originalSettings.Duration);
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.Antidote:
					if (activate)
					{
						base.HealthController.method_18();
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.BodyTemperature:
				{
					if (activate)
					{
						ActiveHealthController.Stimulator.Class2222 buff8 = @class.buff;
						ActiveHealthController healthController7 = base.HealthController;
						EBodyPart bodyPart7 = EBodyPart.Head;
						float? num3 = new float?(@class.buff.Settings.Value);
						buff8.ValueObj = healthController7.AddEffect<ActiveHealthController.BodyTemperature>(bodyPart7, null, null, null, num3, null);
						goto IL_CBA;
					}
					ActiveHealthController.GClass3008 gclass8 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
					if (gclass8 == null)
					{
						goto IL_CBA;
					}
					gclass8.ForceResidue();
					goto IL_CBA;
				}
				case EStimulatorBuffType.LightBleeding:
					if (activate)
					{
						base.HealthController.DoBleed<ActiveHealthController.LightBleeding>(this.Store.LastAppliedTo);
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.HeavyBleeding:
					if (activate)
					{
						base.HealthController.DoBleed<ActiveHealthController.HeavyBleeding>(this.Store.LastAppliedTo);
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.Fracture:
					if (activate)
					{
						base.HealthController.DoFracture(this.Store.LastAppliedTo);
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.Contusion:
					if (activate)
					{
						if (this.method_5(@class.buff))
						{
							base.HealthController.DoContusion(@class.buff.Settings.Duration, @class.buff.Settings.Value);
						}
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.HalloweenBuff:
					if (!@class.buff.Settings.Value.Negative())
					{
						if (activate)
						{
							ActiveHealthController.Stimulator.Class2222 buff9 = @class.buff;
							ActiveHealthController healthController8 = base.HealthController;
							EBodyPart bodyPart8 = EBodyPart.Head;
							float? num3 = null;
							float? delayTime5 = num3;
							num3 = null;
							float? workTime5 = num3;
							num3 = null;
							float? residueTime5 = num3;
							num3 = null;
							buff9.ValueObj = healthController8.AddEffect<ActiveHealthController.HalloweenBuff>(bodyPart8, delayTime5, workTime5, residueTime5, num3, null);
							goto IL_CBA;
						}
						ActiveHealthController.GClass3008 gclass9 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
						if (gclass9 == null)
						{
							goto IL_CBA;
						}
						gclass9.ForceResidue();
						goto IL_CBA;
					}
					else
					{
						if (activate)
						{
							base.HealthController.method_16<ActiveHealthController.HalloweenBuff>(EBodyPart.Head);
							goto IL_CBA;
						}
						goto IL_CBA;
					}
					break;
				case EStimulatorBuffType.MisfireEffect:
					if (!@class.buff.Settings.Value.Negative())
					{
						if (activate)
						{
							ActiveHealthController.Stimulator.Class2222 buff10 = @class.buff;
							ActiveHealthController healthController9 = base.HealthController;
							EBodyPart bodyPart9 = EBodyPart.Head;
							float? num3 = null;
							float? delayTime6 = num3;
							num3 = null;
							float? workTime6 = num3;
							num3 = null;
							float? residueTime6 = num3;
							num3 = null;
							buff10.ValueObj = healthController9.AddEffect<ActiveHealthController.MisfireEffect>(bodyPart9, delayTime6, workTime6, residueTime6, num3, null);
							goto IL_CBA;
						}
						ActiveHealthController.GClass3008 gclass10 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
						if (gclass10 == null)
						{
							goto IL_CBA;
						}
						gclass10.ForceResidue();
						goto IL_CBA;
					}
					else
					{
						if (activate)
						{
							base.HealthController.method_16<ActiveHealthController.MisfireEffect>(EBodyPart.Head);
							goto IL_CBA;
						}
						goto IL_CBA;
					}
					break;
				case EStimulatorBuffType.ZombieInfection:
					if (activate)
					{
						ActiveHealthController healthController10 = base.HealthController;
						EBodyPart bodyPart10 = EBodyPart.Head;
						float? num3 = null;
						float? delayTime7 = num3;
						num3 = null;
						float? workTime7 = num3;
						num3 = null;
						float? residueTime7 = num3;
						num3 = null;
						healthController10.AddEffect<ActiveHealthController.ZombieInfection>(bodyPart10, delayTime7, workTime7, residueTime7, num3, null);
						@class.buff.Active = false;
						@class.buff.Processed = true;
						goto IL_CBA;
					}
					goto IL_CBA;
				case EStimulatorBuffType.FrostbiteBuff:
					if (!@class.buff.Settings.Value.Negative())
					{
						if (activate)
						{
							ActiveHealthController.Stimulator.Class2222 buff11 = @class.buff;
							ActiveHealthController healthController11 = base.HealthController;
							EBodyPart bodyPart11 = EBodyPart.Head;
							float? num3 = null;
							float? delayTime8 = num3;
							num3 = null;
							float? workTime8 = num3;
							num3 = null;
							float? residueTime8 = num3;
							num3 = null;
							buff11.ValueObj = healthController11.AddEffect<ActiveHealthController.Frostbite>(bodyPart11, delayTime8, workTime8, residueTime8, num3, null);
							goto IL_CBA;
						}
						ActiveHealthController.GClass3008 gclass11 = (ActiveHealthController.GClass3008)@class.buff.ValueObj;
						if (gclass11 == null)
						{
							goto IL_CBA;
						}
						gclass11.ForceResidue();
						goto IL_CBA;
					}
					else
					{
						if (activate)
						{
							base.HealthController.method_16<ActiveHealthController.Frostbite>(EBodyPart.Head);
							goto IL_CBA;
						}
						goto IL_CBA;
					}
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
				if (activate)
				{
					base.HealthController.method_17(EBodyPart.Common);
				}
				IL_CBA:
				int buffIndex = Array.IndexOf<IPlayerBuff>(this.ActiveBuffs, @class.buff);
				base.HealthController.method_34(this, buffIndex, @class.buff.Active, @class.buff.Value, @class.buff.Settings.Duration, @class.buff.Settings.Delay);
				base.HealthController.method_6(@class.buff, false);
				if (activate && @class.buff.Settings.BuffType == EStimulatorBuffType.RemoveAllBuffs)
				{
					this.ForceResidue();
				}
			}

			// Token: 0x06013B92 RID: 80786 RVA: 0x006D9C44 File Offset: 0x006D7E44
			public void method_7(IPlayerBuff buff, float deltaTime)
			{
				switch (buff.Settings.BuffType)
				{
				case EStimulatorBuffType.HealthRate:
					if (buff.Value > 0f)
					{
						using (IEnumerator<EBodyPart> enumerator = GClass3058.RealBodyParts.Randomize<EBodyPart>().GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								EBodyPart bodyPart = enumerator.Current;
								if (!base.HealthController.GetBodyPartHealth(bodyPart, false).AtMaximum && !base.HealthController.IsBodyPartDestroyed(bodyPart))
								{
									base.HealthController.ChangeHealth(bodyPart, buff.Value * deltaTime, GClass3051.StimulatorUse);
									break;
								}
							}
							return;
						}
					}
					if (buff.Value >= 0f)
					{
						return;
					}
					using (IEnumerator<EBodyPart> enumerator = GClass3058.RealBodyParts.Randomize<EBodyPart>().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							EBodyPart bodyPart2 = enumerator.Current;
							if (!base.HealthController.IsBodyPartDestroyed(bodyPart2))
							{
								if (!base.HealthController.GetBodyPartHealth(bodyPart2, false).AtMinimum)
								{
									base.HealthController.ChangeHealth(bodyPart2, buff.Value * deltaTime, GClass3051.StimulatorUse);
								}
								if (base.HealthController.GetBodyPartHealth(bodyPart2, false).AtMinimum)
								{
									base.HealthController.DestroyBodyPart(bodyPart2, EDamageType.Stimulator);
									break;
								}
								IL_142:
								return;
							}
						}
						goto IL_142;
					}
					break;
				case EStimulatorBuffType.EnergyRate:
					break;
				case EStimulatorBuffType.HydrationRate:
					base.HealthController.ChangeHydration(buff.Value * deltaTime);
					return;
				default:
					return;
				}
				base.HealthController.ChangeEnergy(buff.Value * deltaTime);
			}

			// Token: 0x06013B93 RID: 80787 RVA: 0x006D9DE4 File Offset: 0x006D7FE4
			public static float smethod_0(GClass3019.GClass3044.GClass3045 buffSettings, float refValue, Vector2? limits = null)
			{
				float num = buffSettings.AbsoluteValue ? buffSettings.Value : ((buffSettings.Value + 1f) * refValue);
				if (limits != null)
				{
					num = Mathf.Clamp(num, limits.Value.x, limits.Value.y);
				}
				return num;
			}

			// Token: 0x06013B94 RID: 80788 RVA: 0x006D9E3C File Offset: 0x006D803C
			public void method_8()
			{
				this.SetHealthRatesPerSecond(this.ActiveBuffs.Where(new Func<IPlayerBuff, bool>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_3)).Sum(new Func<IPlayerBuff, float>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_4)), this.ActiveBuffs.Where(new Func<IPlayerBuff, bool>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_5)).Sum(new Func<IPlayerBuff, float>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_6)), this.ActiveBuffs.Where(new Func<IPlayerBuff, bool>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_7)).Sum(new Func<IPlayerBuff, float>(ActiveHealthController.Stimulator.Class2223.class2223_0.method_8)), 0f);
			}

			// Token: 0x06013B95 RID: 80789 RVA: 0x006D9F40 File Offset: 0x006D8140
			public override void AddWholeTime(float deltaTime)
			{
				base.AddWholeTime(deltaTime);
				IPlayerBuff[] activeBuffs = this.ActiveBuffs;
				for (int i = 0; i < activeBuffs.Length; i++)
				{
					activeBuffs[i].WholeTime = base.WholeTime;
				}
			}

			// Token: 0x04010792 RID: 67474
			[CompilerGenerated]
			[NonSerialized]
			public IPlayerBuff[] Ginterface325_0;

			// Token: 0x04010793 RID: 67475
			[NonSerialized]
			public float Float_15;

			// Token: 0x04010794 RID: 67476
			[NonSerialized]
			public float Float_16;

			// Token: 0x02003A91 RID: 14993
			public class Class2222 : IPlayerBuff, GInterface324
			{
				// Token: 0x17003576 RID: 13686
				// (get) Token: 0x06016108 RID: 90376 RVA: 0x002693A3 File Offset: 0x002675A3
				// (set) Token: 0x06016109 RID: 90377 RVA: 0x002693AB File Offset: 0x002675AB
				public bool Active { get; set; }

				// Token: 0x17003577 RID: 13687
				// (get) Token: 0x0601610A RID: 90378 RVA: 0x007381AC File Offset: 0x007363AC
				public float Value
				{
					get
					{
						return (this.ValueObj as float?).GetValueOrDefault();
					}
				}

				// Token: 0x17003578 RID: 13688
				// (get) Token: 0x0601610B RID: 90379 RVA: 0x002693B4 File Offset: 0x002675B4
				// (set) Token: 0x0601610C RID: 90380 RVA: 0x002693BC File Offset: 0x002675BC
				public GClass3019.GClass3044.GClass3045 Settings { get; set; }

				// Token: 0x17003579 RID: 13689
				// (get) Token: 0x0601610D RID: 90381 RVA: 0x002693C5 File Offset: 0x002675C5
				// (set) Token: 0x0601610E RID: 90382 RVA: 0x002693CD File Offset: 0x002675CD
				public EBodyPart BodyPart { get; set; }

				// Token: 0x1700357A RID: 13690
				// (get) Token: 0x0601610F RID: 90383 RVA: 0x002693D6 File Offset: 0x002675D6
				public Type BuffType
				{
					get
					{
						return this.Settings.BuffType();
					}
				}

				// Token: 0x1700357B RID: 13691
				// (get) Token: 0x06016110 RID: 90384 RVA: 0x002693E3 File Offset: 0x002675E3
				public string BuffName
				{
					get
					{
						return this.Settings.BuffName();
					}
				}

				// Token: 0x1700357C RID: 13692
				// (get) Token: 0x06016111 RID: 90385 RVA: 0x002693F0 File Offset: 0x002675F0
				// (set) Token: 0x06016112 RID: 90386 RVA: 0x002693F8 File Offset: 0x002675F8
				public float WholeTime { get; set; }

				// Token: 0x06016113 RID: 90387 RVA: 0x007381D4 File Offset: 0x007363D4
				public void IncreaseBySameBuff(float curStimulatorTime, float strength, SkillManager skillManager)
				{
					bool isBuff = this.Settings.IsBuff;
					float num = Mathf.Clamp(this.Settings.Delay + this.Settings.Duration - this.WholeTime, 0f, this.Settings.Duration);
					float num2 = this.OriginalSettings.Duration * strength;
					if (!isBuff)
					{
						skillManager.MetabolismMiscDebuffTime.Apply(ref num2);
					}
					if (this.Active)
					{
						this.Settings.Delay = curStimulatorTime;
						this.Settings.Duration = this.method_0(num2 + num, isBuff, skillManager);
						return;
					}
					if (this.Processed)
					{
						this.Processed = false;
						this.Settings.Duration = this.method_0(num2, isBuff, skillManager);
						this.Settings.Delay = curStimulatorTime + this.OriginalSettings.Delay;
					}
				}

				// Token: 0x06016114 RID: 90388 RVA: 0x007382A8 File Offset: 0x007364A8
				public float method_0(float duration, bool isBuff, SkillManager skillManager)
				{
					float duration2 = this.OriginalSettings.Duration;
					return Mathf.Clamp(duration, 0f, isBuff ? duration2 : skillManager.MetabolismMiscDebuffTime.Apply(duration2));
				}

				// Token: 0x06016115 RID: 90389 RVA: 0x007382E0 File Offset: 0x007364E0
				public override string ToString()
				{
					return string.Format("{0} (act:<color={5}>{1}</color>, proc:{2}) value:{3}, dur:{4}, delay {6}", new object[]
					{
						this.BuffName,
						this.Active,
						this.Processed,
						this.Value,
						this.Settings.Duration,
						this.Active ? "green" : "red",
						this.Settings.Delay
					});
				}

				// Token: 0x04012B7C RID: 76668
				[CompilerGenerated]
				[NonSerialized]
				public bool Bool_0;

				// Token: 0x04012B7D RID: 76669
				public GClass3019.GClass3044.GClass3045 OriginalSettings;

				// Token: 0x04012B7E RID: 76670
				[CompilerGenerated]
				[NonSerialized]
				public GClass3019.GClass3044.GClass3045 Gclass3045_0;

				// Token: 0x04012B7F RID: 76671
				[CompilerGenerated]
				[NonSerialized]
				public EBodyPart EbodyPart_0;

				// Token: 0x04012B80 RID: 76672
				public bool Processed;

				// Token: 0x04012B81 RID: 76673
				public object ValueObj;

				// Token: 0x04012B82 RID: 76674
				[CompilerGenerated]
				[NonSerialized]
				public float Float_0;
			}

			// Token: 0x02003A92 RID: 14994
			[CompilerGenerated]
			[Serializable]
			public class Class2223
			{
				// Token: 0x06016119 RID: 90393 RVA: 0x0026941D File Offset: 0x0026761D
				public ActiveHealthController.Stimulator.Class2222 method_0(IPlayerBuff x)
				{
					return (ActiveHealthController.Stimulator.Class2222)x;
				}

				// Token: 0x0601611A RID: 90394 RVA: 0x00269425 File Offset: 0x00267625
				public bool method_1(IPlayerBuff b)
				{
					return b.Active;
				}

				// Token: 0x0601611B RID: 90395 RVA: 0x0026942D File Offset: 0x0026762D
				public bool method_2(ActiveHealthController.Stimulator.Class2222 b)
				{
					return b.Processed;
				}

				// Token: 0x0601611C RID: 90396 RVA: 0x00269435 File Offset: 0x00267635
				public bool method_3(IPlayerBuff b)
				{
					return b.Active && b.Settings.BuffType == EStimulatorBuffType.HealthRate;
				}

				// Token: 0x0601611D RID: 90397 RVA: 0x0026944F File Offset: 0x0026764F
				public float method_4(IPlayerBuff b)
				{
					return b.Value;
				}

				// Token: 0x0601611E RID: 90398 RVA: 0x00269457 File Offset: 0x00267657
				public bool method_5(IPlayerBuff b)
				{
					return b.Active && b.Settings.BuffType == EStimulatorBuffType.EnergyRate;
				}

				// Token: 0x0601611F RID: 90399 RVA: 0x00269471 File Offset: 0x00267671
				public float method_6(IPlayerBuff b)
				{
					return b.Value;
				}

				// Token: 0x06016120 RID: 90400 RVA: 0x00269479 File Offset: 0x00267679
				public bool method_7(IPlayerBuff b)
				{
					return b.Active && b.Settings.BuffType == EStimulatorBuffType.HydrationRate;
				}

				// Token: 0x06016121 RID: 90401 RVA: 0x00269493 File Offset: 0x00267693
				public float method_8(IPlayerBuff b)
				{
					return b.Value;
				}

				// Token: 0x04012B83 RID: 76675
				public static readonly ActiveHealthController.Stimulator.Class2223 class2223_0 = new ActiveHealthController.Stimulator.Class2223();

				// Token: 0x04012B84 RID: 76676
				public static Converter<IPlayerBuff, ActiveHealthController.Stimulator.Class2222> converter_0;

				// Token: 0x04012B85 RID: 76677
				public static Func<IPlayerBuff, bool> func_0;

				// Token: 0x04012B86 RID: 76678
				public static Func<ActiveHealthController.Stimulator.Class2222, bool> func_1;

				// Token: 0x04012B87 RID: 76679
				public static Func<IPlayerBuff, bool> func_2;

				// Token: 0x04012B88 RID: 76680
				public static Func<IPlayerBuff, float> func_3;

				// Token: 0x04012B89 RID: 76681
				public static Func<IPlayerBuff, bool> func_4;

				// Token: 0x04012B8A RID: 76682
				public static Func<IPlayerBuff, float> func_5;

				// Token: 0x04012B8B RID: 76683
				public static Func<IPlayerBuff, bool> func_6;

				// Token: 0x04012B8C RID: 76684
				public static Func<IPlayerBuff, float> func_7;
			}

			// Token: 0x02003A93 RID: 14995
			[CompilerGenerated]
			public class Class2224
			{
				// Token: 0x06016123 RID: 90403 RVA: 0x002694A3 File Offset: 0x002676A3
				public bool method_0(SkillClass s)
				{
					return s.Id.ToString() == this.buff.Settings.SkillName;
				}

				// Token: 0x06016124 RID: 90404 RVA: 0x002694CB File Offset: 0x002676CB
				public bool method_1(ActiveHealthController.GClass3008 effect)
				{
					return effect != this.stimulator_0 && effect is GInterface377;
				}

				// Token: 0x04012B8D RID: 76685
				public ActiveHealthController.Stimulator.Class2222 buff;

				// Token: 0x04012B8E RID: 76686
				public ActiveHealthController.Stimulator stimulator_0;

				// Token: 0x04012B8F RID: 76687
				public Func<ActiveHealthController.GClass3008, bool> func_0;
			}
		}

		// Token: 0x0200300C RID: 12300
		protected class Stun : ActiveHealthController.GClass3008, GInterface360, IEffect
		{
			// Token: 0x170031A8 RID: 12712
			// (get) Token: 0x06013B97 RID: 80791 RVA: 0x0024E1B8 File Offset: 0x0024C3B8
			public static float StunBuildUpTime
			{
				get
				{
					return 0.2f;
				}
			}

			// Token: 0x170031A9 RID: 12713
			// (get) Token: 0x06013B98 RID: 80792 RVA: 0x0024E1BF File Offset: 0x0024C3BF
			public override float DefaultBuildUpTime
			{
				get
				{
					return ActiveHealthController.Stun.StunBuildUpTime;
				}
			}

			// Token: 0x170031AA RID: 12714
			// (get) Token: 0x06013B99 RID: 80793 RVA: 0x0024E1C6 File Offset: 0x0024C3C6
			public override float DefaultResidueTime
			{
				get
				{
					return 2f;
				}
			}

			// Token: 0x06013B9A RID: 80794 RVA: 0x006D9F78 File Offset: 0x006D8178
			public override void CalculateCurrentStrength(float deltaTime = 0f)
			{
				if (base.State != EEffectState.Started)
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

		// Token: 0x0200300D RID: 12301
		protected class Tremor : ActiveHealthController.GClass3008, GInterface361, IEffect, GInterface331
		{
			// Token: 0x170031AB RID: 12715
			// (get) Token: 0x06013B9C RID: 80796 RVA: 0x0024E1D5 File Offset: 0x0024C3D5
			public override float DefaultDelayTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Tremor.DefaultDelay;
				}
			}

			// Token: 0x170031AC RID: 12716
			// (get) Token: 0x06013B9D RID: 80797 RVA: 0x0024E1E6 File Offset: 0x0024C3E6
			public override float DefaultResidueTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Tremor.DefaultResidueTime;
				}
			}
		}

		// Token: 0x0200300E RID: 12302
		protected class TunnelVision : ActiveHealthController.GClass3008, GInterface363, IEffect
		{
			// Token: 0x170031AD RID: 12717
			// (get) Token: 0x06013B9F RID: 80799 RVA: 0x0024E1FF File Offset: 0x0024C3FF
			public override float DefaultBuildUpTime
			{
				get
				{
					return 2f;
				}
			}

			// Token: 0x170031AE RID: 12718
			// (get) Token: 0x06013BA0 RID: 80800 RVA: 0x0024E206 File Offset: 0x0024C406
			public override float DefaultResidueTime
			{
				get
				{
					return 2f;
				}
			}
		}

		// Token: 0x0200300F RID: 12303
		protected class Wound : ActiveHealthController.GClass3008, GInterface362, IEffect
		{
			// Token: 0x170031AF RID: 12719
			// (get) Token: 0x06013BA2 RID: 80802 RVA: 0x0024E215 File Offset: 0x0024C415
			public override float DefaultWorkTime
			{
				get
				{
					return ActiveHealthController.GClass3008.GClass3019_0.Wound.WorkingTime;
				}
			}

			// Token: 0x06013BA3 RID: 80803 RVA: 0x0024E226 File Offset: 0x0024C426
			public override void Added()
			{
				this.Float_15 = UnityEngine.Random.Range(ActiveHealthController.GClass3008.GClass3019_0.Wound.ThresholdMin, ActiveHealthController.GClass3008.GClass3019_0.Wound.ThresholdMax);
			}

			// Token: 0x06013BA4 RID: 80804 RVA: 0x006D9FDC File Offset: 0x006D81DC
			public void BuildUp(float value)
			{
				this.Float_16 += value;
				if (this.Float_16 > this.Float_15 && !base.HealthController.method_23() && base.HealthController.FindExistingEffect<GInterface341>(base.BodyPart) == null)
				{
					base.HealthController.DoBleed<ActiveHealthController.LightBleeding>(base.BodyPart);
				}
			}

			// Token: 0x04010795 RID: 67477
			[NonSerialized]
			public float Float_15;

			// Token: 0x04010796 RID: 67478
			[NonSerialized]
			public float Float_16;
		}

		// Token: 0x02003010 RID: 12304
		protected class ZombieInfection : ActiveHealthController.GClass3008, GInterface355, IEffect
		{
			// Token: 0x06013BA6 RID: 80806 RVA: 0x0024E259 File Offset: 0x0024C459
			public override void Started()
			{
				this.Float_17 = Singleton<BackendConfigSettingsClass>.Instance.Health.Effects.ZombieInfection.Dehydration;
				this.SetHealthRatesPerSecond(0f, 0f, this.Float_17, 0f);
			}

			// Token: 0x06013BA7 RID: 80807 RVA: 0x006DA038 File Offset: 0x006D8238
			public override void RegularUpdate(float deltaTime)
			{
				this.Float_16 += deltaTime;
				if (this.Float_16 >= 3f && !base.HealthController.Boolean_0)
				{
					this.Float_16 -= 3f;
					base.HealthController.ChangeHydration(this.Float_17 * 3f);
				}
			}

			// Token: 0x04010797 RID: 67479
			public const string BUFF_NAME = "BuffsZombieInfection";

			// Token: 0x04010798 RID: 67480
			[NonSerialized]
			public const float Float_15 = 3f;

			// Token: 0x04010799 RID: 67481
			[NonSerialized]
			public float Float_16;

			// Token: 0x0401079A RID: 67482
			[NonSerialized]
			public float Float_17;
		}

		// Token: 0x02003011 RID: 12305
		[CompilerGenerated]
		[Serializable]
		public class Class2225
		{
			// Token: 0x06013BAB RID: 80811 RVA: 0x0024E2B1 File Offset: 0x0024C4B1
			public string method_0(ActiveHealthController.Stimulator stimulator)
			{
				return stimulator.Name;
			}

			// Token: 0x06013BAC RID: 80812 RVA: 0x0024E2B9 File Offset: 0x0024C4B9
			public bool method_1(ActiveHealthController.GClass3008 effect)
			{
				return !(effect is GInterface334) && !(effect is GInterface335);
			}

			// Token: 0x06013BAD RID: 80813 RVA: 0x0024E2D1 File Offset: 0x0024C4D1
			public bool method_2(ActiveHealthController.GClass3008 effect)
			{
				return effect is ActiveHealthController.MedEffect;
			}

			// Token: 0x06013BAE RID: 80814 RVA: 0x0024E2DC File Offset: 0x0024C4DC
			public bool method_3(ActiveHealthController.GClass3008 effect)
			{
				return effect is ActiveHealthController.Bleeding;
			}

			// Token: 0x06013BAF RID: 80815 RVA: 0x0024E2E7 File Offset: 0x0024C4E7
			public string method_4(ActiveHealthController.Stimulator stimulator)
			{
				return stimulator.Name;
			}

			// Token: 0x0401079B RID: 67483
			public static readonly ActiveHealthController.Class2225 class2225_0 = new ActiveHealthController.Class2225();

			// Token: 0x0401079C RID: 67484
			public static Func<ActiveHealthController.Stimulator, string> func_0;

			// Token: 0x0401079D RID: 67485
			public static Func<ActiveHealthController.GClass3008, bool> func_1;

			// Token: 0x0401079E RID: 67486
			public static Func<ActiveHealthController.GClass3008, bool> func_2;

			// Token: 0x0401079F RID: 67487
			public static Func<ActiveHealthController.GClass3008, bool> func_3;

			// Token: 0x040107A0 RID: 67488
			public static Func<ActiveHealthController.Stimulator, string> func_4;
		}

		// Token: 0x02003012 RID: 12306
		[CompilerGenerated]
		public class Class2226
		{
			// Token: 0x06013BB1 RID: 80817 RVA: 0x0024E2F7 File Offset: 0x0024C4F7
			public void method_0(ActiveHealthController.MedEffect e)
			{
				e.Init(this.<meds>5__2, 1f);
			}

			// Token: 0x06013BB2 RID: 80818 RVA: 0x0024E30A File Offset: 0x0024C50A
			public void method_1(ActiveHealthController.MedEffect e)
			{
				e.Init(this.<foodDrink>5__3, this.actualAmount);
			}

			// Token: 0x040107A1 RID: 67489
			public MedsItemClass <meds>5__2;

			// Token: 0x040107A2 RID: 67490
			public FoodDrinkItemClass <foodDrink>5__3;

			// Token: 0x040107A3 RID: 67491
			public float actualAmount;
		}

		// Token: 0x02003013 RID: 12307
		[CompilerGenerated]
		public class Class2227<T> where T : ActiveHealthController.GClass3008, GInterface332, new()
		{
			// Token: 0x06013BB4 RID: 80820 RVA: 0x0024E326 File Offset: 0x0024C526
			public bool method_0(T e)
			{
				return this.effectSourceItem != null && e.ItemTemplateId == this.effectSourceItem.StringTemplateId;
			}

			// Token: 0x040107A4 RID: 67492
			public Item effectSourceItem;
		}

		// Token: 0x02003014 RID: 12308
		[CompilerGenerated]
		public class Class2228<T> where T : ActiveHealthController.GClass3008, new()
		{
			// Token: 0x06013BB6 RID: 80822 RVA: 0x0024E355 File Offset: 0x0024C555
			public bool method_0(ActiveHealthController.GClass3008 e)
			{
				return e is T && e.BodyPart == this.bodyPart && e.State == EEffectState.Residued;
			}

			// Token: 0x06013BB7 RID: 80823 RVA: 0x0024E378 File Offset: 0x0024C578
			public void method_1(ActiveHealthController.GClass3008 e)
			{
				Action<T> action = this.initCallback;
				if (action == null)
				{
					return;
				}
				action((T)((object)e));
			}

			// Token: 0x040107A5 RID: 67493
			public EBodyPart bodyPart;

			// Token: 0x040107A6 RID: 67494
			public Action<T> initCallback;
		}

		// Token: 0x02003015 RID: 12309
		[CompilerGenerated]
		public class Class2229
		{
			// Token: 0x06013BB9 RID: 80825 RVA: 0x006DA098 File Offset: 0x006D8298
			public void method_0()
			{
				for (int i = this.pausedEffects.Count - 1; i >= 0; i--)
				{
					this.pausedEffects[i].SetEffectInfo(this.pausedEffectsInfo[i].ID, this.pausedEffectsInfo[i].HealthController as ActiveHealthController, this.pausedEffectsInfo[i].Type, this.pausedEffectsInfo[i].BodyPart, this.pausedEffectsInfo[i].Strength, this.pausedEffectsInfo[i].CurrentStrength, this.pausedEffectsInfo[i].DelayTime, this.pausedEffectsInfo[i].StateTime, this.pausedEffectsInfo[i].WorkStateTime, this.pausedEffectsInfo[i].BuildUpTime, this.pausedEffectsInfo[i].ResidueStateTime, this.pausedEffectsInfo[i].UpdateTime, this.pausedEffectsInfo[i].State);
					this.activeHealthController_0.method_1(this.pausedEffects[i]);
					this.activeHealthController_0.Gclass835_0.Return(this.pausedEffectsInfo[i]);
				}
			}

			// Token: 0x040107A7 RID: 67495
			public List<ActiveHealthController.GClass3008> pausedEffects;

			// Token: 0x040107A8 RID: 67496
			public List<PausedEffectsStruct> pausedEffectsInfo;

			// Token: 0x040107A9 RID: 67497
			public ActiveHealthController activeHealthController_0;
		}

		// Token: 0x02003016 RID: 12310
		[CompilerGenerated]
		public class Class2230
		{
			// Token: 0x06013BBB RID: 80827 RVA: 0x0024E3A0 File Offset: 0x0024C5A0
			public bool method_0(string buff)
			{
				return buff.Equals(this.buffName);
			}

			// Token: 0x040107AA RID: 67498
			public string buffName;
		}

		// Token: 0x02003017 RID: 12311
		[CompilerGenerated]
		public class Class2231
		{
			// Token: 0x06013BBD RID: 80829 RVA: 0x0024E3B6 File Offset: 0x0024C5B6
			public void method_0(ActiveHealthController.Stimulator e)
			{
				e.StoreValues(this.buffName, string.Empty, EBodyPart.Head);
			}

			// Token: 0x040107AB RID: 67499
			public string buffName;
		}

		// Token: 0x02003018 RID: 12312
		[CompilerGenerated]
		public class Class2232
		{
			// Token: 0x06013BBF RID: 80831 RVA: 0x0024E3D2 File Offset: 0x0024C5D2
			public void method_0(ActiveHealthController.Stimulator e)
			{
				e.StoreValues(this.sideEffect.StimulatorBuffs, this.weapon.TemplateId, this.bodyPart);
			}

			// Token: 0x040107AC RID: 67500
			public SideEffectComponent sideEffect;

			// Token: 0x040107AD RID: 67501
			public Item weapon;

			// Token: 0x040107AE RID: 67502
			public EBodyPart bodyPart;
		}

		// Token: 0x02003019 RID: 12313
		[CompilerGenerated]
		public class Class2233
		{
			// Token: 0x06013BC1 RID: 80833 RVA: 0x006DA1EC File Offset: 0x006D83EC
			public bool method_0(ActiveHealthController.Stimulator s)
			{
				IEnumerable<IPlayerBuff> activeBuffs = s.ActiveBuffs;
				Func<IPlayerBuff, bool> predicate;
				if ((predicate = this.func_0) == null)
				{
					predicate = (this.func_0 = new Func<IPlayerBuff, bool>(this.method_1));
				}
				return activeBuffs.Any(predicate);
			}

			// Token: 0x06013BC2 RID: 80834 RVA: 0x0024E403 File Offset: 0x0024C603
			public bool method_1(IPlayerBuff b)
			{
				return b.Active && b.Settings.BuffType == this.buffType;
			}

			// Token: 0x040107AF RID: 67503
			public EStimulatorBuffType buffType;

			// Token: 0x040107B0 RID: 67504
			public Func<IPlayerBuff, bool> func_0;
		}
	}
}
