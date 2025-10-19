using System;
using Audio.AudioCulling;
using UnityEngine;

namespace Audio.RadioSystem
{
	// Token: 0x02000A65 RID: 2661
	public class ClientSpatialBroadcastPlayer : ClientBroadcastPlayer
	{
		// Token: 0x060055AC RID: 21932 RVA: 0x001B1609 File Offset: 0x001AF809
		public override void Initialize()
		{
			base.Initialize();
			this.method_2();
		}

		// Token: 0x060055AD RID: 21933 RVA: 0x003DD66C File Offset: 0x003DB86C
		public override void ChangeAudibleState(EAudibleState state)
		{
			base.ChangeAudibleState(state);
			if (base.CurrentAudibleState == state)
			{
				return;
			}
			MetaXRAudioSource[] array = this.metaXRAudioSource_0;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = (state == EAudibleState.Unmute);
			}
			MetaXRAudioSourceExperimentalFeatures[] array2 = this.metaXRAudioSourceExperimentalFeatures_0;
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i].enabled = (state == EAudibleState.Unmute);
			}
		}

		// Token: 0x060055AE RID: 21934 RVA: 0x001B1617 File Offset: 0x001AF817
		public override void SetupSource(AudioSource source)
		{
			source.spatialize = this._spatialize;
			base.SetupSource(source);
		}

		// Token: 0x060055AF RID: 21935 RVA: 0x003DD6CC File Offset: 0x003DB8CC
		public void method_2()
		{
			this.metaXRAudioSource_0 = base.GetComponentsInChildren<MetaXRAudioSource>();
			this.metaXRAudioSourceExperimentalFeatures_0 = base.GetComponentsInChildren<MetaXRAudioSourceExperimentalFeatures>();
			if (this.metaXRAudioSource_0.Length == 2)
			{
				if (this.metaXRAudioSourceExperimentalFeatures_0.Length == 2)
				{
					MetaXRAudioSource[] array = this.metaXRAudioSource_0;
					for (int i = 0; i < array.Length; i++)
					{
						array[i].EnableSpatialization = this._spatialize;
					}
					foreach (MetaXRAudioSourceExperimentalFeatures metaXRAudioSourceExperimentalFeatures in this.metaXRAudioSourceExperimentalFeatures_0)
					{
						metaXRAudioSourceExperimentalFeatures.HrtfIntensity = this._hrtfIntensity;
						metaXRAudioSourceExperimentalFeatures.DirectivityPattern = this._directivityPatternType;
						metaXRAudioSourceExperimentalFeatures.VolumetricRadius = this._volumetricRadius;
					}
					return;
				}
			}
			Debug.LogError("The number of spatial components does not match, the required number of components = 2");
		}

		// Token: 0x04004B8E RID: 19342
		[Header("Spatial Settings")]
		[Space]
		[SerializeField]
		private bool _spatialize = true;

		// Token: 0x04004B8F RID: 19343
		[SerializeField]
		private float _volumetricRadius = 1f;

		// Token: 0x04004B90 RID: 19344
		[SerializeField]
		private MetaXRAudioSourceExperimentalFeatures.DirectivityPatternType _directivityPatternType = MetaXRAudioSourceExperimentalFeatures.DirectivityPatternType.HumanVoice;

		// Token: 0x04004B91 RID: 19345
		[SerializeField]
		[Range(0f, 1f)]
		private float _hrtfIntensity;

		// Token: 0x04004B92 RID: 19346
		private MetaXRAudioSource[] metaXRAudioSource_0;

		// Token: 0x04004B93 RID: 19347
		private MetaXRAudioSourceExperimentalFeatures[] metaXRAudioSourceExperimentalFeatures_0;
	}
}
