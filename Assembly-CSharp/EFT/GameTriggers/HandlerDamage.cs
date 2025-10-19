using System;
using System.Collections;
using System.Collections.Generic;
using Comfort.Common;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BE9 RID: 7145
	public class HandlerDamage : MonoBehaviour, GInterface457
	{
		// Token: 0x1700251C RID: 9500
		// (get) Token: 0x0600D8A2 RID: 55458 RVA: 0x002077A4 File Offset: 0x002059A4
		public string ConfigurationId
		{
			get
			{
				return this._configurationId;
			}
		}

		// Token: 0x1700251D RID: 9501
		// (get) Token: 0x0600D8A3 RID: 55459 RVA: 0x002077AC File Offset: 0x002059AC
		public DamageData[] DamageData
		{
			get
			{
				return this._damage;
			}
		}

		// Token: 0x1700251E RID: 9502
		// (get) Token: 0x0600D8A4 RID: 55460 RVA: 0x002077B4 File Offset: 0x002059B4
		public IEnumerable<string> InputTriggerIds
		{
			get
			{
				yield return this._triggerIdStartDamage;
				yield return this._triggerIdFinishDamage;
				yield break;
			}
		}

		// Token: 0x0600D8A5 RID: 55461 RVA: 0x0057BD98 File Offset: 0x00579F98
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
			if (this._triggerIdStartDamage.Equals(oldId))
			{
				this._triggerIdStartDamage = newId;
				return true;
			}
			if (this._triggerIdFinishDamage.Equals(oldId))
			{
				this._triggerIdFinishDamage = newId;
				return true;
			}
			return false;
		}

		// Token: 0x1700251F RID: 9503
		// (get) Token: 0x0600D8A6 RID: 55462 RVA: 0x002077C4 File Offset: 0x002059C4
		public IEnumerable<string> OutputTriggerIds
		{
			get
			{
				yield break;
			}
		}

		// Token: 0x17002520 RID: 9504
		// (get) Token: 0x0600D8A7 RID: 55463 RVA: 0x002077CD File Offset: 0x002059CD
		public bool IsClientAuthority
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17002521 RID: 9505
		// (get) Token: 0x0600D8A8 RID: 55464 RVA: 0x002077D0 File Offset: 0x002059D0
		public GameObject GameObject
		{
			get
			{
				return base.gameObject;
			}
		}

		// Token: 0x0600D8A9 RID: 55465 RVA: 0x0057BDE8 File Offset: 0x00579FE8
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerIdStartDamage, new Action<TriggerEvent>(this.method_0));
			GClass3592.Instance.Subscribe(this._triggerIdFinishDamage, new Action<TriggerEvent>(this.method_1));
			DamageData[] damage;
			if (!HandlerDamage.TryOverrideDamage(this._configurationId, out damage))
			{
				return;
			}
			this._damage = damage;
		}

		// Token: 0x0600D8AA RID: 55466 RVA: 0x0057BE44 File Offset: 0x0057A044
		public static bool TryOverrideDamage(string configurationId, out DamageData[] damage)
		{
			damage = Array.Empty<DamageData>();
			if (string.IsNullOrEmpty(configurationId))
			{
				return false;
			}
			BackendConfigSettingsClass.GClass1742 triggers = Singleton<BackendConfigSettingsClass>.Instance.Triggers;
			if (triggers == null)
			{
				return false;
			}
			if (triggers.HandlerDamage == null)
			{
				return false;
			}
			DamageData[] array;
			if (!triggers.HandlerDamage.TryGetValue(configurationId, out array))
			{
				return false;
			}
			damage = array;
			return true;
		}

		// Token: 0x0600D8AB RID: 55467 RVA: 0x0057BE94 File Offset: 0x0057A094
		public void method_0(TriggerEvent triggerEvent)
		{
			TriggersModule triggersModule = Singleton<GameWorld>.Instance.TriggersModule;
			if (triggersModule == null)
			{
				return;
			}
			base.StartCoroutine(this.method_2(triggersModule, triggerEvent));
		}

		// Token: 0x0600D8AC RID: 55468 RVA: 0x002077D8 File Offset: 0x002059D8
		public void method_1(TriggerEvent triggerEvent)
		{
			base.StopAllCoroutines();
		}

		// Token: 0x0600D8AD RID: 55469 RVA: 0x002077E0 File Offset: 0x002059E0
		public IEnumerator method_2(TriggersModule triggersModule, TriggerEvent triggerEvent)
		{
			HandlerDamage.Class2569 @class = new HandlerDamage.Class2569(0);
			@class.handlerDamage_0 = this;
			@class.triggersModule = triggersModule;
			@class.triggerEvent = triggerEvent;
			return @class;
		}

		// Token: 0x0400A610 RID: 42512
		[SerializeField]
		protected string _triggerIdStartDamage;

		// Token: 0x0400A611 RID: 42513
		[SerializeField]
		protected string _triggerIdFinishDamage;

		// Token: 0x0400A612 RID: 42514
		[SerializeField]
		private DamageData[] _damage;

		// Token: 0x0400A613 RID: 42515
		[SerializeField]
		private int _damageCount = 1;

		// Token: 0x0400A614 RID: 42516
		[SerializeField]
		private float _damageSecondsInterval;

		// Token: 0x0400A615 RID: 42517
		[SerializeField]
		private string _configurationId;
	}
}
