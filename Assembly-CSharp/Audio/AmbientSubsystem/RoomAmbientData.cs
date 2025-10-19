using System;
using Audio.AmbientSubsystem.Data;
using UnityEngine;

namespace Audio.AmbientSubsystem
{
	// Token: 0x02000B38 RID: 2872
	[Serializable]
	public class RoomAmbientData
	{
		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x06005B1E RID: 23326 RVA: 0x001B5055 File Offset: 0x001B3255
		public int RoomToneClipHash
		{
			get
			{
				if (!(this.RoomTone == null))
				{
					return this.RoomTone.GetHashCode();
				}
				return -1;
			}
		}

		// Token: 0x06005B1F RID: 23327 RVA: 0x003EFD00 File Offset: 0x003EDF00
		public int GetPrecipitationClip(ESeasonStatus season, RainController.ERainIntensity rainIntensity, out AudioClip clip)
		{
			clip = null;
			AudioClipByRainIntensity audioClipByRainIntensity;
			if (this.SeasonSoundPreset == null || !this.SeasonSoundPreset.TryGetContent(season, out audioClipByRainIntensity))
			{
				return -1;
			}
			if (!audioClipByRainIntensity.TryGetValue(rainIntensity, out clip))
			{
				return -1;
			}
			return clip.GetHashCode();
		}

		// Token: 0x04005069 RID: 20585
		[Header("Room Tone Settings")]
		public float FadeInSeconds = 0.25f;

		// Token: 0x0400506A RID: 20586
		public float FadeOutSeconds = 0.5f;

		// Token: 0x0400506B RID: 20587
		[Range(0f, 1f)]
		public float RoomToneVolume = 1f;

		// Token: 0x0400506C RID: 20588
		public AudioClip RoomTone;

		// Token: 0x0400506D RID: 20589
		[Header("Room Outdoor Settings")]
		[Range(0f, 1f)]
		public float OutdoorAmbientVolume = 0.1f;

		// Token: 0x0400506E RID: 20590
		[Range(20f, 22000f)]
		public float OutdoorAmbientHighCutFreq = 0.5f;

		// Token: 0x0400506F RID: 20591
		[Header("Precipitation Settings")]
		public SeasonClipsContentPreset SeasonSoundPreset;

		// Token: 0x04005070 RID: 20592
		public bool UseVolumeRange;

		// Token: 0x04005071 RID: 20593
		[Range(0f, 1f)]
		public float PrecipitationVolume = 1f;

		// Token: 0x04005072 RID: 20594
		[Tooltip("From Floor To Ceiling (RANGE 0-1)")]
		public Vector2 PrecipitationVolumeRange = new Vector2(1f, 1f);

		// Token: 0x04005073 RID: 20595
		[Header("Reverb Settings")]
		[GAttribute17]
		public string ReverbPreset = string.Empty;

		// Token: 0x04005074 RID: 20596
		[Range(0f, 1f)]
		public float ReverbSendVolume = 1f;
	}
}
