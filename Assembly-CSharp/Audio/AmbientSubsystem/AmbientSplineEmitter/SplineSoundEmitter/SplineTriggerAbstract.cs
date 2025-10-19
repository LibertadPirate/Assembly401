using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter
{
	// Token: 0x02000B8E RID: 2958
	public abstract class SplineTriggerAbstract : MonoBehaviour
	{
		// Token: 0x06005CCD RID: 23757 RVA: 0x001B6306 File Offset: 0x001B4506
		public void Awake()
		{
			this.OnAwake();
		}

		// Token: 0x06005CCE RID: 23758 RVA: 0x001B630E File Offset: 0x001B450E
		public virtual void OnAwake()
		{
		}

		// Token: 0x06005CCF RID: 23759 RVA: 0x003F466C File Offset: 0x003F286C
		public void PushTrigger()
		{
			if (this._triggerOnce && this.bool_0)
			{
				return;
			}
			if (Time.realtimeSinceStartup < this.float_0)
			{
				return;
			}
			if (UnityEngine.Random.Range(0, 100) > this._triggerChance)
			{
				return;
			}
			this.OnTriggered();
			this.float_0 = Time.realtimeSinceStartup + this._cooldown;
			if (this._triggerOnce)
			{
				this.bool_0 = true;
			}
		}

		// Token: 0x06005CD0 RID: 23760
		public abstract void OnTriggered();

		// Token: 0x06005CD1 RID: 23761 RVA: 0x001B6310 File Offset: 0x001B4510
		public SplineTriggerAbstract()
		{
		}

		// Token: 0x040051FB RID: 20987
		[Range(0f, 100f)]
		[SerializeField]
		protected int _triggerChance = 100;

		// Token: 0x040051FC RID: 20988
		[Range(0f, 600f)]
		[SerializeField]
		protected float _cooldown = 1f;

		// Token: 0x040051FD RID: 20989
		[SerializeField]
		private bool _triggerOnce;

		// Token: 0x040051FE RID: 20990
		private float float_0;

		// Token: 0x040051FF RID: 20991
		private bool bool_0;
	}
}
