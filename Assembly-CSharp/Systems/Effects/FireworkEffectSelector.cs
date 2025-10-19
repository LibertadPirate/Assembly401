using System;
using EFT.PrefabSettings;
using UnityEngine;

namespace Systems.Effects
{
	// Token: 0x02000996 RID: 2454
	public class FireworkEffectSelector : FlareShotEffectSelector
	{
		// Token: 0x06005078 RID: 20600 RVA: 0x001AD87A File Offset: 0x001ABA7A
		public override void SetFlareEffect(FlareColorType flareColorType, float lifetime)
		{
			this._flarePatronSound.Init(lifetime);
			this._fireworkParticleSystem.transform.parent = null;
			this._fireworkParticleSystem.Play();
		}

		// Token: 0x0400470E RID: 18190
		[SerializeField]
		private ParticleSystem _fireworkParticleSystem;
	}
}
