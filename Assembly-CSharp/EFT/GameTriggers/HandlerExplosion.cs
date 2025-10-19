using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

namespace EFT.GameTriggers
{
	// Token: 0x02001BED RID: 7149
	public class HandlerExplosion : BaseTriggerHandler
	{
		// Token: 0x0600D8C4 RID: 55492 RVA: 0x00207955 File Offset: 0x00205B55
		public void Start()
		{
			GClass3592.Instance.Subscribe(this._triggerId, new Action<TriggerEvent>(this.method_0));
		}

		// Token: 0x0600D8C5 RID: 55493 RVA: 0x0057BFB8 File Offset: 0x0057A1B8
		public void method_0(TriggerEvent triggerEvent)
		{
			if (this.bool_0)
			{
				return;
			}
			this.bool_0 = true;
			Singleton<GameWorld>.Instance.StartCoroutine(this.method_1(triggerEvent.OriginProfileId));
			if (!string.IsNullOrEmpty(this._mineSettings.FXName))
			{
				Singleton<Effects>.Instance.EmitGrenade(this._mineSettings.FXName, base.transform.position, Vector3.up, 1f);
			}
		}

		// Token: 0x0600D8C6 RID: 55494 RVA: 0x00207973 File Offset: 0x00205B73
		public IEnumerator method_1(string profileId)
		{
			HandlerExplosion.Class2579 @class = new HandlerExplosion.Class2579(0);
			@class.handlerExplosion_0 = this;
			@class.profileId = profileId;
			return @class;
		}

		// Token: 0x0600D8C7 RID: 55495 RVA: 0x0057C028 File Offset: 0x0057A228
		public DamageInfoStruct method_2(MineDirectional.MineSettings mineSettings)
		{
			return new DamageInfoStruct
			{
				DamageType = this._damageType,
				ArmorDamage = mineSettings.ArmorDamage,
				StaminaBurnRate = mineSettings.StaminaBurnRate,
				PenetrationPower = mineSettings.PenetrationPower,
				Direction = Vector3.zero,
				Player = null,
				IsForwardHit = true
			};
		}

		// Token: 0x0600D8CA RID: 55498 RVA: 0x002079B8 File Offset: 0x00205BB8
		[CompilerGenerated]
		public DamageInfoStruct method_3()
		{
			return this.method_2(this._mineSettings);
		}

		// Token: 0x0400A61E RID: 42526
		[SerializeField]
		private MineDirectional.MineSettings _mineSettings;

		// Token: 0x0400A61F RID: 42527
		[SerializeField]
		private EDamageType _damageType = EDamageType.Environment;

		// Token: 0x0400A620 RID: 42528
		private bool bool_0;

		// Token: 0x0400A621 RID: 42529
		private static Lazy<ISharedBallisticsCalculator> lazy_0 = new Lazy<ISharedBallisticsCalculator>(new Func<ISharedBallisticsCalculator>(HandlerExplosion.Class2578.class2578_0.method_0));

		// Token: 0x020032BB RID: 12987
		[CompilerGenerated]
		[Serializable]
		public class Class2578
		{
			// Token: 0x06014562 RID: 83298 RVA: 0x00255219 File Offset: 0x00253419
			public ISharedBallisticsCalculator method_0()
			{
				return Singleton<GInterface169>.Instance.CreateBallisticCalculator(0);
			}

			// Token: 0x04010FEF RID: 69615
			public static readonly HandlerExplosion.Class2578 class2578_0 = new HandlerExplosion.Class2578();
		}
	}
}
