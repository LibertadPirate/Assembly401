using System;
using Audio.SpatialSystem;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BF6 RID: 7158
	public class HandlerShoot : BaseTriggerHandler
	{
		// Token: 0x17002543 RID: 9539
		// (get) Token: 0x0600D924 RID: 55588 RVA: 0x00207E03 File Offset: 0x00206003
		public DamageData[] DamageData
		{
			get
			{
				return this._damageData;
			}
		}

		// Token: 0x17002544 RID: 9540
		// (get) Token: 0x0600D925 RID: 55589 RVA: 0x00207E0B File Offset: 0x0020600B
		public string ConfigurationId
		{
			get
			{
				return this._configurationId;
			}
		}

		// Token: 0x0600D926 RID: 55590 RVA: 0x0057CBD0 File Offset: 0x0057ADD0
		public void Start()
		{
			this._firearmsEffects.Init(this._origin);
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_1));
			DamageData[] damageData;
			if (!HandlerDamage.TryOverrideDamage(this._configurationId, out damageData))
			{
				return;
			}
			this._damageData = damageData;
		}

		// Token: 0x0600D927 RID: 55591 RVA: 0x00207E13 File Offset: 0x00206013
		public bool method_0()
		{
			return Singleton<GameWorld>.Instance is ClientLocalGameWorld;
		}

		// Token: 0x0600D928 RID: 55592 RVA: 0x00207E22 File Offset: 0x00206022
		public void method_1(TriggerEvent triggerEvent)
		{
			if (this.bool_0 && this._justOnce)
			{
				return;
			}
			this.bool_0 = true;
			this.method_3();
			if (!this.method_0())
			{
				return;
			}
			this.method_2(triggerEvent.OriginProfileId);
		}

		// Token: 0x0600D929 RID: 55593 RVA: 0x0057CC24 File Offset: 0x0057AE24
		public void method_2(string profileId)
		{
			if (string.IsNullOrEmpty(profileId))
			{
				return;
			}
			TriggersModule triggersModule = Singleton<GameWorld>.Instance.TriggersModule;
			if (triggersModule == null)
			{
				return;
			}
			triggersModule.ApplyDamage(profileId, this._damageData);
		}

		// Token: 0x0600D92A RID: 55594 RVA: 0x0057CC60 File Offset: 0x0057AE60
		public void method_3()
		{
			float num = CameraClass.Instance.SqrDistance(this._origin.position);
			float distance = Mathf.Sqrt(num);
			if (Singleton<Effects>.Instantiated && this._firearmsEffects != null)
			{
				this._firearmsEffects.StartFireEffects(true, num);
			}
			if (!Singleton<BetterAudio>.Instantiated)
			{
				return;
			}
			BetterSource betterSource = MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPointDistant(this._origin.position, this._shootSFX, distance, 1f, 1f, this._shootSFXEnvironment, EOcclusionTest.None, null, true);
			if (betterSource != null)
			{
				betterSource.EnableReverb = this._enabledReverb;
				if (MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
				{
					MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(base.gameObject, betterSource, EOcclusionTest.ContinuousPropagated, 30000f, default(Vector3), false);
				}
			}
		}

		// Token: 0x0400A655 RID: 42581
		[SerializeField]
		private string _configurationId;

		// Token: 0x0400A656 RID: 42582
		[SerializeField]
		private bool _justOnce;

		// Token: 0x0400A657 RID: 42583
		[SerializeField]
		private string _ammoTemplateId;

		// Token: 0x0400A658 RID: 42584
		[SerializeField]
		private Transform _origin;

		// Token: 0x0400A659 RID: 42585
		[SerializeField]
		private SoundBank _shootSFX;

		// Token: 0x0400A65A RID: 42586
		[SerializeField]
		private EnvironmentType _shootSFXEnvironment;

		// Token: 0x0400A65B RID: 42587
		[SerializeField]
		private bool _enabledReverb;

		// Token: 0x0400A65C RID: 42588
		[SerializeField]
		private DamageData[] _damageData;

		// Token: 0x0400A65D RID: 42589
		[SerializeField]
		private FirearmsEffects _firearmsEffects;

		// Token: 0x0400A65E RID: 42590
		private bool bool_0;
	}
}
