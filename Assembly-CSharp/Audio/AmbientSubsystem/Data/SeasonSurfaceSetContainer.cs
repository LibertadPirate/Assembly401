using System;
using Audio.Data;
using EFT;
using UnityEngine;

namespace Audio.AmbientSubsystem.Data
{
	// Token: 0x02000B78 RID: 2936
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/SeasonSurfaceSetContainer", fileName = "SeasonSurfaceSetContainer")]
	[Serializable]
	public class SeasonSurfaceSetContainer : SoundContainerBase<ESeasonStatus, SurfaceSet>
	{
		// Token: 0x06005C44 RID: 23620 RVA: 0x001B5DD7 File Offset: 0x001B3FD7
		public override bool TryGetContent(ESeasonStatus soundType, out SurfaceSet set)
		{
			return this.SeasonPlayerMovementSounds.TryGetValue(soundType, out set);
		}

		// Token: 0x04005191 RID: 20881
		[SerializeField]
		private SeasonSurfaceSetContainer.SeasonMovementSounds SeasonPlayerMovementSounds;

		// Token: 0x020026D7 RID: 9943
		[Serializable]
		public class SeasonMovementSounds : SerializableEnumDictionary<ESeasonStatus, SurfaceSet>
		{
		}
	}
}
