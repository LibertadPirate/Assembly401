using System;
using Audio.Data;
using UnityEngine;

namespace EFT.Tripwire
{
	// Token: 0x02001522 RID: 5410
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/TripwireSoundStorage", fileName = "TripwireSoundStorage")]
	[Serializable]
	public class TripwireSoundStorageSO : ScriptableObject
	{
		// Token: 0x17001A29 RID: 6697
		// (get) Token: 0x0600AC1D RID: 44061 RVA: 0x001EA661 File Offset: 0x001E8861
		public float FuzeDelaySeconds
		{
			get
			{
				return this._fuzeDelaySec;
			}
		}

		// Token: 0x0600AC1E RID: 44062 RVA: 0x001EA669 File Offset: 0x001E8869
		public IAudioClipContainer GetDefuseLoopSound()
		{
			return this._tripwireGrenadeDefuseLoop;
		}

		// Token: 0x0600AC1F RID: 44063 RVA: 0x001EA671 File Offset: 0x001E8871
		public IAudioClipContainer GetDefuseEndSound()
		{
			return this._tripwireGrenadeDefuseEnd;
		}

		// Token: 0x0600AC20 RID: 44064 RVA: 0x001EA679 File Offset: 0x001E8879
		public IAudioClipContainer GetGrenadePinSound()
		{
			return this._tripwireGrenadePin;
		}

		// Token: 0x0600AC21 RID: 44065 RVA: 0x001EA681 File Offset: 0x001E8881
		public IAudioClipContainer GetFuzeSound()
		{
			return this._grenadeFuze;
		}

		// Token: 0x0600AC22 RID: 44066 RVA: 0x001EA689 File Offset: 0x001E8889
		public IAudioClipContainer GetDefuseCollisionSound()
		{
			return this._defuseGrenadeCollisionSound;
		}

		// Token: 0x0600AC23 RID: 44067 RVA: 0x00502224 File Offset: 0x00500424
		public bool TryGetPlantSound(BaseBallistic.ESurfaceSound materialType, out IAudioClipContainer clipContainer)
		{
			clipContainer = null;
			AudioMultipleClipContainer audioMultipleClipContainer;
			if (!this._plantingSounds.TryGetValue(materialType, out audioMultipleClipContainer))
			{
				Debug.LogError(string.Format("sound with type: {0} not found!", materialType));
				return false;
			}
			clipContainer = audioMultipleClipContainer;
			return true;
		}

		// Token: 0x04008A65 RID: 35429
		[SerializeField]
		private SurfaceSoundContainers _plantingSounds;

		// Token: 0x04008A66 RID: 35430
		[Header("Tripwire Interactions")]
		[Space]
		[SerializeField]
		private AudioSingleClipContainer _tripwireGrenadeDefuseLoop;

		// Token: 0x04008A67 RID: 35431
		[SerializeField]
		private AudioSingleClipContainer _tripwireGrenadeDefuseEnd;

		// Token: 0x04008A68 RID: 35432
		[SerializeField]
		private AudioSingleClipContainer _tripwireGrenadePin;

		// Token: 0x04008A69 RID: 35433
		[SerializeField]
		private AudioMultipleClipContainer _defuseGrenadeCollisionSound;

		// Token: 0x04008A6A RID: 35434
		[Header("Fuze Settings")]
		[Space]
		[SerializeField]
		private AudioMultipleClipContainer _grenadeFuze;

		// Token: 0x04008A6B RID: 35435
		[SerializeField]
		[Range(0f, 5f)]
		private float _fuzeDelaySec;
	}
}
