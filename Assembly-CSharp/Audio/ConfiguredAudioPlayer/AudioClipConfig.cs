using System;
using UnityEngine;

namespace Audio.ConfiguredAudioPlayer
{
	// Token: 0x02000B05 RID: 2821
	[Serializable]
	public class AudioClipConfig : IEquatable<AudioClipConfig>
	{
		// Token: 0x060059C4 RID: 22980 RVA: 0x003ED68C File Offset: 0x003EB88C
		public bool Equals(AudioClipConfig other)
		{
			return !(other == null) && (this.clip == other.clip && Mathf.Approximately(this.volume, other.volume) && Mathf.Approximately(this.pitch, other.pitch) && this.loop == other.loop && Mathf.Approximately(this.fadeInTime, other.fadeInTime)) && Mathf.Approximately(this.fadeOutTime, other.fadeOutTime);
		}

		// Token: 0x060059C5 RID: 22981 RVA: 0x001B3FC3 File Offset: 0x001B21C3
		public override bool Equals(object obj)
		{
			return this.Equals(obj as AudioClipConfig);
		}

		// Token: 0x060059C6 RID: 22982 RVA: 0x003ED714 File Offset: 0x003EB914
		public override int GetHashCode()
		{
			return (((((391 + ((this.clip != null) ? this.clip.GetHashCode() : 0)) * 23 + this.volume.GetHashCode()) * 23 + this.pitch.GetHashCode()) * 23 + this.loop.GetHashCode()) * 23 + this.fadeInTime.GetHashCode()) * 23 + this.fadeOutTime.GetHashCode();
		}

		// Token: 0x060059C7 RID: 22983 RVA: 0x001B3FD1 File Offset: 0x001B21D1
		public static bool operator ==(AudioClipConfig a, AudioClipConfig b)
		{
			return a == b || (a != null && b != null && a.Equals(b));
		}

		// Token: 0x060059C8 RID: 22984 RVA: 0x001B3FE8 File Offset: 0x001B21E8
		public static bool operator !=(AudioClipConfig a, AudioClipConfig b)
		{
			return !(a == b);
		}

		// Token: 0x04004FA0 RID: 20384
		public AudioClip clip;

		// Token: 0x04004FA1 RID: 20385
		public float volume = 1f;

		// Token: 0x04004FA2 RID: 20386
		public float pitch = 1f;

		// Token: 0x04004FA3 RID: 20387
		public bool loop;

		// Token: 0x04004FA4 RID: 20388
		public float fadeInTime;

		// Token: 0x04004FA5 RID: 20389
		public float fadeOutTime;
	}
}
