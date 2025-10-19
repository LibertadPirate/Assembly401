using System;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B1F RID: 2847
	public class AmbientSoundPlayer : BaseRandomAmbientSoundPlayer
	{
		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x06005A58 RID: 23128 RVA: 0x001B472E File Offset: 0x001B292E
		// (set) Token: 0x06005A59 RID: 23129 RVA: 0x001B4736 File Offset: 0x001B2936
		public override SoundBank CurrentBank
		{
			get
			{
				return this._ambientBank;
			}
			set
			{
				this._ambientBank = value;
			}
		}

		// Token: 0x04005005 RID: 20485
		[SerializeField]
		private SoundBank _ambientBank;
	}
}
