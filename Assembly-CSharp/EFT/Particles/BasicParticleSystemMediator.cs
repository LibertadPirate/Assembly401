using System;
using UnityEngine;

namespace EFT.Particles
{
	// Token: 0x020012FE RID: 4862
	public class BasicParticleSystemMediator : MonoBehaviour
	{
		// Token: 0x06009C76 RID: 40054 RVA: 0x004D68C4 File Offset: 0x004D4AC4
		public void Emit(Vector3 position, Quaternion rotation)
		{
			if (this._particleSystems.Length == 0)
			{
				return;
			}
			ParticleSystem particleSystem = this._particleSystems[this.int_0];
			particleSystem.transform.position = position;
			particleSystem.transform.rotation = rotation;
			particleSystem.Play(true);
			this.int_0 = (this.int_0 + 1) % this._particleSystems.Length;
		}

		// Token: 0x04007EE2 RID: 32482
		[SerializeField]
		private ParticleSystem[] _particleSystems;

		// Token: 0x04007EE3 RID: 32483
		private int int_0;
	}
}
