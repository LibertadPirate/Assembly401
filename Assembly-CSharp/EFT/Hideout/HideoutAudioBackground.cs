using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013AB RID: 5035
	public class HideoutAudioBackground : MonoBehaviour
	{
		// Token: 0x0600A0EB RID: 41195 RVA: 0x001E3105 File Offset: 0x001E1305
		public void Update()
		{
			if (base.gameObject.activeInHierarchy && !(this.float_3 - this._masterVolume).IsZero())
			{
				this.float_3 = this._masterVolume;
				this.method_1();
				return;
			}
		}

		// Token: 0x0600A0EC RID: 41196 RVA: 0x001E313B File Offset: 0x001E133B
		public void OnEnable()
		{
			this.method_1();
		}

		// Token: 0x0600A0ED RID: 41197 RVA: 0x001E3143 File Offset: 0x001E1343
		public void Play()
		{
			this.bool_0 = true;
			this.method_1();
		}

		// Token: 0x0600A0EE RID: 41198 RVA: 0x004E2AE0 File Offset: 0x004E0CE0
		public void InitArea(AreaData areaData)
		{
			HideoutAudioBackground.Class1893 @class = new HideoutAudioBackground.Class1893();
			@class.hideoutAudioBackground_0 = this;
			@class.areaData = areaData;
			if (!@class.areaData.Enabled)
			{
				return;
			}
			EAreaType type = @class.areaData.Template.Type;
			if (this.dictionary_0.ContainsKey(type))
			{
				return;
			}
			float num = 0f;
			Dictionary<int, Stage> stages = @class.areaData.Template.Stages;
			foreach (KeyValuePair<int, Stage> keyValuePair in stages)
			{
				int num2;
				Stage stage;
				keyValuePair.Deconstruct(out num2, out stage);
				Stage stage2 = stage;
				num += stage2.HideoutProgress;
			}
			this.dictionary_0.Add(type, 0f);
			this.float_1 += num;
			this.float_2 += stages[0].HideoutProgress;
			this.list_0.Add(@class.areaData.LevelUpdated.Subscribe(new Action<bool>(@class.method_0)));
			this.method_0(@class.areaData);
		}

		// Token: 0x0600A0EF RID: 41199 RVA: 0x004E2C08 File Offset: 0x004E0E08
		public void method_0(AreaData areaData)
		{
			if (!areaData.Enabled)
			{
				return;
			}
			float num = 0f;
			Dictionary<int, Stage> stages = areaData.Template.Stages;
			for (int i = 0; i <= areaData.CurrentLevel; i++)
			{
				num += stages[i].HideoutProgress;
			}
			this.float_0 -= this.dictionary_0[areaData.Template.Type];
			this.dictionary_0[areaData.Template.Type] = num;
			this.float_0 += num;
		}

		// Token: 0x0600A0F0 RID: 41200 RVA: 0x004E2C98 File Offset: 0x004E0E98
		public void method_1()
		{
			if (this.float_0 > this.float_2 && this._hollowAudioSource.clip != this._hollowAmbiance)
			{
				this._hollowAudioSource.clip = this._hollowAmbiance;
			}
			float num = this.float_0 / this.float_1;
			float volume = (1f - num) * this._masterVolume;
			num *= this._masterVolume;
			this._hollowAudioSource.volume = volume;
			if (!this._hollowAudioSource.isPlaying && this.bool_0)
			{
				this._hollowAudioSource.Play();
			}
			foreach (AudioSource audioSource in this._inhabitedAudioSources)
			{
				if (!(audioSource == null))
				{
					audioSource.volume = num;
					if (!audioSource.isPlaying && this.bool_0)
					{
						audioSource.Play();
					}
				}
			}
		}

		// Token: 0x0600A0F1 RID: 41201 RVA: 0x004E2D94 File Offset: 0x004E0F94
		public void OnDestroy()
		{
			foreach (Action action in this.list_0)
			{
				action();
			}
		}

		// Token: 0x04008345 RID: 33605
		[SerializeField]
		private AudioSource _hollowAudioSource;

		// Token: 0x04008346 RID: 33606
		[SerializeField]
		private List<AudioSource> _inhabitedAudioSources;

		// Token: 0x04008347 RID: 33607
		[SerializeField]
		private AudioClip _hollowAmbiance;

		// Token: 0x04008348 RID: 33608
		[SerializeField]
		[Range(0f, 1f)]
		private float _masterVolume = 1f;

		// Token: 0x04008349 RID: 33609
		private float float_0;

		// Token: 0x0400834A RID: 33610
		private float float_1;

		// Token: 0x0400834B RID: 33611
		private float float_2;

		// Token: 0x0400834C RID: 33612
		private float float_3 = 1f;

		// Token: 0x0400834D RID: 33613
		private readonly Dictionary<EAreaType, float> dictionary_0 = new Dictionary<EAreaType, float>();

		// Token: 0x0400834E RID: 33614
		private readonly List<Action> list_0 = new List<Action>();

		// Token: 0x0400834F RID: 33615
		private bool bool_0;

		// Token: 0x02002D50 RID: 11600
		[CompilerGenerated]
		public class Class1893
		{
			// Token: 0x06013344 RID: 78660 RVA: 0x00248783 File Offset: 0x00246983
			public void method_0(bool silent)
			{
				this.hideoutAudioBackground_0.method_0(this.areaData);
				this.hideoutAudioBackground_0.method_1();
			}

			// Token: 0x0400FD4B RID: 64843
			public HideoutAudioBackground hideoutAudioBackground_0;

			// Token: 0x0400FD4C RID: 64844
			public AreaData areaData;
		}
	}
}
