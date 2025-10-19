using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter
{
	// Token: 0x02000B7C RID: 2940
	public class AmbientSplineEmitterController : MonoBehaviour
	{
		// Token: 0x06005C4A RID: 23626 RVA: 0x003F2C30 File Offset: 0x003F0E30
		public void Tick()
		{
			if (!this.bool_0)
			{
				return;
			}
			GInterface109[] array = this.ginterface109_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Tick();
			}
		}

		// Token: 0x06005C4B RID: 23627 RVA: 0x003F2C64 File Offset: 0x003F0E64
		public void LateTick()
		{
			if (!this.bool_0)
			{
				return;
			}
			GInterface109[] array = this.ginterface109_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].LateTick(Time.deltaTime);
			}
		}

		// Token: 0x06005C4C RID: 23628 RVA: 0x003F2C9C File Offset: 0x003F0E9C
		public void Init(Transform target)
		{
			this.ginterface109_0 = base.GetComponentsInChildren<GInterface109>();
			GInterface109[] array = this.ginterface109_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].Init(target);
			}
			this.bool_0 = true;
		}

		// Token: 0x04005193 RID: 20883
		private GInterface109[] ginterface109_0 = Array.Empty<GInterface109>();

		// Token: 0x04005194 RID: 20884
		private bool bool_0;
	}
}
