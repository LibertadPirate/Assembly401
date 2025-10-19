using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace EFT.Vaulting
{
	// Token: 0x02001608 RID: 5640
	[Serializable]
	public class VaultingSoundSet
	{
		// Token: 0x0600B28E RID: 45710 RVA: 0x00519844 File Offset: 0x00517A44
		public bool TryGetSoundElement(EVaultingSoundState soundState, out VaultingSoundSet.VaultingSoundElement element)
		{
			element = null;
			foreach (VaultingSoundSet.VaultingSoundElement vaultingSoundElement in this.VaultingBanks)
			{
				if (vaultingSoundElement.SoundState == soundState)
				{
					element = vaultingSoundElement;
					return true;
				}
			}
			return false;
		}

		// Token: 0x04009004 RID: 36868
		[SerializeField]
		public List<VaultingSoundSet.VaultingSoundElement> VaultingBanks = new List<VaultingSoundSet.VaultingSoundElement>
		{
			new VaultingSoundSet.VaultingSoundElement
			{
				SoundState = EVaultingSoundState.Start,
				SoundBank = null,
				VolumeRange = new VolumeRange()
			},
			new VaultingSoundSet.VaultingSoundElement
			{
				SoundState = EVaultingSoundState.Grab,
				SoundBank = null,
				VolumeRange = new VolumeRange()
			},
			new VaultingSoundSet.VaultingSoundElement
			{
				SoundState = EVaultingSoundState.Slide,
				SoundBank = null,
				VolumeRange = new VolumeRange()
			},
			new VaultingSoundSet.VaultingSoundElement
			{
				SoundState = EVaultingSoundState.End,
				SoundBank = null,
				VolumeRange = new VolumeRange()
			}
		};

		// Token: 0x02002F32 RID: 12082
		[Serializable]
		public class VaultingSoundElement
		{
			// Token: 0x040104A9 RID: 66729
			[FormerlySerializedAs("SoundStateType")]
			public EVaultingSoundState SoundState;

			// Token: 0x040104AA RID: 66730
			public SoundBank SoundBank;

			// Token: 0x040104AB RID: 66731
			public VolumeRange VolumeRange = new VolumeRange();
		}
	}
}
