using System;
using UnityEngine;

namespace Audio.AmbientSubsystem.AmbientSplineEmitter.SplineSoundEmitter
{
	// Token: 0x02000B8D RID: 2957
	[RequireComponent(typeof(BaseAmbientSoundPlayer))]
	public class SoundPlayerSplineTrigger : SplineTriggerAbstract
	{
		// Token: 0x06005CCA RID: 23754 RVA: 0x001B62CF File Offset: 0x001B44CF
		public override void OnAwake()
		{
			base.OnAwake();
			if (this._ambientSoundPlayer == null)
			{
				this._ambientSoundPlayer = base.GetComponent<BaseAmbientSoundPlayer>();
			}
		}

		// Token: 0x06005CCB RID: 23755 RVA: 0x001B62F1 File Offset: 0x001B44F1
		public override void OnTriggered()
		{
			this._ambientSoundPlayer.Play();
		}

		// Token: 0x040051FA RID: 20986
		[SerializeField]
		private BaseAmbientSoundPlayer _ambientSoundPlayer;
	}
}
