using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.HealthSystem;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BEB RID: 7147
	public class HandlerEffect : MonoBehaviour, GInterface457
	{
		// Token: 0x0600D8B9 RID: 55481 RVA: 0x00207876 File Offset: 0x00205A76
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x0600D8BA RID: 55482 RVA: 0x0057BF24 File Offset: 0x0057A124
		public void method_0(TriggerEvent triggerEvent)
		{
			if (string.IsNullOrEmpty(triggerEvent.OriginProfileId))
			{
				return;
			}
			TriggersModule triggersModule = Singleton<GameWorld>.Instance.TriggersModule;
			if (triggersModule == null)
			{
				return;
			}
			ActiveHealthController healthController;
			if (!triggersModule.TryGetHealthsController(triggerEvent.OriginProfileId, out healthController))
			{
				return;
			}
			if (!GClass856.IsTrue01(this._chance))
			{
				return;
			}
			foreach (HandlerEffect.IEffectApplier effectApplier in this._effects.Effects)
			{
				effectApplier.Apply(healthController);
			}
		}

		// Token: 0x17002526 RID: 9510
		// (get) Token: 0x0600D8BB RID: 55483 RVA: 0x00207894 File Offset: 0x00205A94
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				HandlerEffect.Class2576 @class = new HandlerEffect.Class2576(-2);
				@class.handlerEffect_0 = this;
				return @class;
			}
		}

		// Token: 0x17002527 RID: 9511
		// (get) Token: 0x0600D8BC RID: 55484 RVA: 0x002078A4 File Offset: 0x00205AA4
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002528 RID: 9512
		// (get) Token: 0x0600D8BD RID: 55485 RVA: 0x002078AD File Offset: 0x00205AAD
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002529 RID: 9513
		// (get) Token: 0x0600D8BE RID: 55486 RVA: 0x002078B0 File Offset: 0x00205AB0
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0600D8BF RID: 55487 RVA: 0x002078B8 File Offset: 0x00205AB8
		public bool TryRenameId(string oldId, string newId)
		{
			if (string.IsNullOrEmpty(oldId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(newId))
			{
				return false;
			}
			if (string.IsNullOrEmpty(this._triggerId))
			{
				return false;
			}
			if (!this._triggerId.Equals(oldId))
			{
				return false;
			}
			this._triggerId = newId;
			return true;
		}

		// Token: 0x0400A619 RID: 42521
		[SerializeField]
		[Range(0f, 1f)]
		private float _chance = 1f;

		// Token: 0x0400A61A RID: 42522
		[SerializeField]
		private string _triggerId;

		// Token: 0x0400A61B RID: 42523
		[SerializeField]
		private HandlerEffect.EffectsSet _effects;

		// Token: 0x020032A3 RID: 12963
		public interface IEffectApplier
		{
			// Token: 0x0601453A RID: 83258
			void Apply(ActiveHealthController healthController);
		}

		// Token: 0x020032A4 RID: 12964
		[Serializable]
		public struct PanicMassFireApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601453B RID: 83259 RVA: 0x00255085 File Offset: 0x00253285
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoEventEffect();
			}

			// Token: 0x04010FBE RID: 69566
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032A5 RID: 12965
		[Serializable]
		public struct HeavyBleedingApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601453C RID: 83260 RVA: 0x0025508D File Offset: 0x0025328D
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoBleed(true, this._bodyPart);
			}

			// Token: 0x04010FBF RID: 69567
			[SerializeField]
			public EBodyPart _bodyPart;
		}

		// Token: 0x020032A6 RID: 12966
		[Serializable]
		public struct LightBleedingApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601453D RID: 83261 RVA: 0x0025509C File Offset: 0x0025329C
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoBleed(false, this._bodyPart);
			}

			// Token: 0x04010FC0 RID: 69568
			[SerializeField]
			public EBodyPart _bodyPart;
		}

		// Token: 0x020032A7 RID: 12967
		[Serializable]
		public struct ChronicStaminaFatigueApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601453E RID: 83262 RVA: 0x002550AB File Offset: 0x002532AB
			public void Apply(ActiveHealthController healthController)
			{
				healthController.AddFatigue();
			}

			// Token: 0x04010FC1 RID: 69569
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032A8 RID: 12968
		[Serializable]
		public struct ContusionApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601453F RID: 83263 RVA: 0x002550B3 File Offset: 0x002532B3
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoContusion(this._applyTime, this._applyStrength);
			}

			// Token: 0x04010FC2 RID: 69570
			[SerializeField]
			public float _applyTime;

			// Token: 0x04010FC3 RID: 69571
			[SerializeField]
			public float _applyStrength;
		}

		// Token: 0x020032A9 RID: 12969
		[Serializable]
		public struct DisorientationApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014540 RID: 83264 RVA: 0x002550C7 File Offset: 0x002532C7
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoDisorientation(this._applyTime);
			}

			// Token: 0x04010FC4 RID: 69572
			[SerializeField]
			public float _applyTime;
		}

		// Token: 0x020032AA RID: 12970
		[Serializable]
		public struct EnduranceApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014541 RID: 83265 RVA: 0x002550D5 File Offset: 0x002532D5
			public void Apply(ActiveHealthController healthController)
			{
				healthController.SetEncumbered(true);
			}

			// Token: 0x04010FC5 RID: 69573
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032AB RID: 12971
		[Serializable]
		public struct FractureApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014542 RID: 83266 RVA: 0x002550DE File Offset: 0x002532DE
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoFracture(this._bodyPart);
			}

			// Token: 0x04010FC6 RID: 69574
			[SerializeField]
			public EBodyPart _bodyPart;
		}

		// Token: 0x020032AC RID: 12972
		[Serializable]
		public struct RestoreFullHealthsApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014543 RID: 83267 RVA: 0x002550EC File Offset: 0x002532EC
			public void Apply(ActiveHealthController healthController)
			{
				healthController.RestoreFullHealth();
			}

			// Token: 0x04010FC7 RID: 69575
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032AD RID: 12973
		[Serializable]
		public struct HealthBoostApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014544 RID: 83268 RVA: 0x002550F4 File Offset: 0x002532F4
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoPermanentHealthBoost(this._bodyPartHpPerSecond);
			}

			// Token: 0x04010FC8 RID: 69576
			[SerializeField]
			public float _bodyPartHpPerSecond;
		}

		// Token: 0x020032AE RID: 12974
		[Serializable]
		public struct ImmunityPreventedNegativeEffectApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014545 RID: 83269 RVA: 0x00255102 File Offset: 0x00253302
			public void Apply(ActiveHealthController healthController)
			{
				healthController.AddImmunityNotificationEffect();
			}

			// Token: 0x04010FC9 RID: 69577
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032AF RID: 12975
		[Serializable]
		public struct IntoxicationApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014546 RID: 83270 RVA: 0x0025510A File Offset: 0x0025330A
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoIntoxication();
			}

			// Token: 0x04010FCA RID: 69578
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032B0 RID: 12976
		[Serializable]
		public struct MisfireEffectHealth : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014547 RID: 83271 RVA: 0x00255113 File Offset: 0x00253313
			public void Apply(ActiveHealthController healthController)
			{
				healthController.AddMisfireEffect(new float?(this._workTime), true);
			}

			// Token: 0x04010FCB RID: 69579
			[SerializeField]
			public float _workTime;
		}

		// Token: 0x020032B1 RID: 12977
		[Serializable]
		public struct OverEncumberedApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014548 RID: 83272 RVA: 0x00255127 File Offset: 0x00253327
			public void Apply(ActiveHealthController healthController)
			{
				healthController.SetOverEncumbered(this._state);
			}

			// Token: 0x04010FCC RID: 69580
			[SerializeField]
			public bool _state;
		}

		// Token: 0x020032B2 RID: 12978
		[Serializable]
		public struct PainKillerApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x06014549 RID: 83273 RVA: 0x00255135 File Offset: 0x00253335
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoPainKiller();
			}

			// Token: 0x04010FCD RID: 69581
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032B3 RID: 12979
		[Serializable]
		public struct RadExposureApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601454A RID: 83274 RVA: 0x0025513D File Offset: 0x0025333D
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoRadExposure();
			}

			// Token: 0x04010FCE RID: 69582
			[SerializeField]
			public bool _;
		}

		// Token: 0x020032B4 RID: 12980
		[Serializable]
		public struct SandingScreenApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601454B RID: 83275 RVA: 0x00255145 File Offset: 0x00253345
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoSandingScreen(this._applyTime);
			}

			// Token: 0x04010FCF RID: 69583
			[SerializeField]
			public float _applyTime;
		}

		// Token: 0x020032B5 RID: 12981
		[Serializable]
		public struct AddStaminaZeroEffectApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601454C RID: 83276 RVA: 0x00255153 File Offset: 0x00253353
			public void Apply(ActiveHealthController healthController)
			{
				healthController.AddStaminaZeroffect(new float?(this._applyTime));
			}

			// Token: 0x04010FD0 RID: 69584
			[SerializeField]
			public float _applyTime;
		}

		// Token: 0x020032B6 RID: 12982
		[Serializable]
		public struct DoWoundApplier : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601454D RID: 83277 RVA: 0x00255166 File Offset: 0x00253366
			public void Apply(ActiveHealthController healthController)
			{
				healthController.DoWoundRelapse(this._value, this._bodyPart);
			}

			// Token: 0x04010FD1 RID: 69585
			[SerializeField]
			public float _value;

			// Token: 0x04010FD2 RID: 69586
			[SerializeField]
			public EBodyPart _bodyPart;
		}

		// Token: 0x020032B7 RID: 12983
		[Serializable]
		public struct RemoveAllEffects : HandlerEffect.IEffectApplier
		{
			// Token: 0x0601454E RID: 83278 RVA: 0x006EA708 File Offset: 0x006E8908
			public void Apply(ActiveHealthController healthController)
			{
				if (this._bodyParts == null)
				{
					return;
				}
				foreach (EBodyPart bodyPart in this._bodyParts)
				{
					healthController.RemoveNegativeEffects(bodyPart);
				}
			}

			// Token: 0x04010FD3 RID: 69587
			[SerializeField]
			public EBodyPart[] _bodyParts;
		}

		// Token: 0x020032B8 RID: 12984
		[Serializable]
		public struct EffectsSet
		{
			// Token: 0x170032CA RID: 13002
			// (get) Token: 0x0601454F RID: 83279 RVA: 0x0025517A File Offset: 0x0025337A
			public IEnumerable<HandlerEffect.IEffectApplier> Effects
			{
				get
				{
					HandlerEffect.EffectsSet.Class2575 @class = new HandlerEffect.EffectsSet.Class2575(-2);
					@class.effectsSet_1 = this;
					return @class;
				}
			}

			// Token: 0x04010FD4 RID: 69588
			public HandlerEffect.RemoveAllEffects[] RemoveAll;

			// Token: 0x04010FD5 RID: 69589
			public HandlerEffect.DoWoundApplier[] DoWound;

			// Token: 0x04010FD6 RID: 69590
			public HandlerEffect.AddStaminaZeroEffectApplier[] AddStamina;

			// Token: 0x04010FD7 RID: 69591
			public HandlerEffect.SandingScreenApplier[] Sanding;

			// Token: 0x04010FD8 RID: 69592
			public HandlerEffect.RadExposureApplier[] RadExposure;

			// Token: 0x04010FD9 RID: 69593
			public HandlerEffect.PainKillerApplier[] PainKiller;

			// Token: 0x04010FDA RID: 69594
			public HandlerEffect.OverEncumberedApplier[] OverEncumbered;

			// Token: 0x04010FDB RID: 69595
			public HandlerEffect.MisfireEffectHealth[] Misfire;

			// Token: 0x04010FDC RID: 69596
			public HandlerEffect.IntoxicationApplier[] Intoxication;

			// Token: 0x04010FDD RID: 69597
			public HandlerEffect.ImmunityPreventedNegativeEffectApplier[] ImmunityPrevented;

			// Token: 0x04010FDE RID: 69598
			public HandlerEffect.HealthBoostApplier[] HealthBoost;

			// Token: 0x04010FDF RID: 69599
			public HandlerEffect.RestoreFullHealthsApplier[] RestoreFullHealths;

			// Token: 0x04010FE0 RID: 69600
			public HandlerEffect.FractureApplier[] Fracture;

			// Token: 0x04010FE1 RID: 69601
			public HandlerEffect.EnduranceApplier[] Endurance;

			// Token: 0x04010FE2 RID: 69602
			public HandlerEffect.DisorientationApplier[] Disorientation;

			// Token: 0x04010FE3 RID: 69603
			public HandlerEffect.ContusionApplier[] Contusion;

			// Token: 0x04010FE4 RID: 69604
			public HandlerEffect.ChronicStaminaFatigueApplier[] ChronicStamina;

			// Token: 0x04010FE5 RID: 69605
			public HandlerEffect.LightBleedingApplier[] LightBleeding;

			// Token: 0x04010FE6 RID: 69606
			public HandlerEffect.HeavyBleedingApplier[] HeavyBleeding;

			// Token: 0x04010FE7 RID: 69607
			public HandlerEffect.PanicMassFireApplier[] PanicMassFire;
		}
	}
}
