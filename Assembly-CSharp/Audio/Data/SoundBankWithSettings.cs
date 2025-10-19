using System;
using System.Collections.Generic;
using UnityEngine;

namespace Audio.Data
{
	// Token: 0x02000B03 RID: 2819
	[CreateAssetMenu(menuName = "Scriptable objects/Audio/SoundBankWithSettings", fileName = "SoundBankWithSettings")]
	[Serializable]
	public class SoundBankWithSettings : ScriptableObject
	{
		// Token: 0x060059BE RID: 22974 RVA: 0x001B3F2F File Offset: 0x001B212F
		public bool TryGetRandomClip(out AudioClip clip, bool ignoreExcluded = false)
		{
			clip = null;
			if (this.Clips.Count == 0)
			{
				return false;
			}
			clip = (ignoreExcluded ? this.method_0() : this.method_1());
			return clip != null;
		}

		// Token: 0x060059BF RID: 22975 RVA: 0x003ED600 File Offset: 0x003EB800
		public AudioClip method_0()
		{
			int index = UnityEngine.Random.Range(0, this.Clips.Count - 1);
			return this.Clips[index];
		}

		// Token: 0x060059C0 RID: 22976 RVA: 0x003ED630 File Offset: 0x003EB830
		public AudioClip method_1()
		{
			if (this._includedClips.Count == 0)
			{
				this.method_2();
			}
			int index = UnityEngine.Random.Range(0, this._includedClips.Count - 1);
			AudioClip audioClip = this._includedClips[index];
			this._includedClips.Remove(audioClip);
			this._excludedClips.Add(audioClip);
			return audioClip;
		}

		// Token: 0x060059C1 RID: 22977 RVA: 0x001B3F5E File Offset: 0x001B215E
		public void method_2()
		{
			this._excludedClips.Clear();
			this._includedClips.AddRange(this.Clips);
		}

		// Token: 0x04004F9A RID: 20378
		[SerializeField]
		private List<AudioClip> Clips = new List<AudioClip>();

		// Token: 0x04004F9B RID: 20379
		[Range(0f, 5f)]
		public int Importance;

		// Token: 0x04004F9C RID: 20380
		[Range(0f, 1f)]
		public float BaseVolume = 1f;

		// Token: 0x04004F9D RID: 20381
		[Range(0f, 1000f)]
		public float Rolloff = 100f;

		// Token: 0x04004F9E RID: 20382
		private List<AudioClip> _excludedClips = new List<AudioClip>();

		// Token: 0x04004F9F RID: 20383
		private List<AudioClip> _includedClips = new List<AudioClip>();
	}
}
