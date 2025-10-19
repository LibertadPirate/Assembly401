using System;
using Audio.Vehicles.BTR;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles
{
	// Token: 0x02000A4D RID: 2637
	public class SoundSuspensionController : MonoBehaviour, GInterface76
	{
		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x060054F7 RID: 21751 RVA: 0x001B0D01 File Offset: 0x001AEF01
		public float PlayingTimeThresholdSeconds
		{
			get
			{
				return this._playingTimeThreshold;
			}
		}

		// Token: 0x060054F8 RID: 21752 RVA: 0x003DB588 File Offset: 0x003D9788
		public void Awake()
		{
			SoundSuspensionImpactSoundPlayer[] impactSoundPlayers = this._impactSoundPlayers;
			for (int i = 0; i < impactSoundPlayers.Length; i++)
			{
				impactSoundPlayers[i].Init(this);
			}
			if (MonoBehaviourSingleton<BetterAudio>.Instantiated)
			{
				this.audioMixerGroup_0 = MonoBehaviourSingleton<BetterAudio>.Instance.VehicleOutMixer;
			}
		}

		// Token: 0x060054F9 RID: 21753 RVA: 0x001B0D09 File Offset: 0x001AEF09
		public void SetEnvironment(EnvironmentType environment)
		{
			this.environmentType_0 = environment;
			this.audioMixerGroup_0 = this.method_0();
		}

		// Token: 0x060054FA RID: 21754 RVA: 0x003DB5CC File Offset: 0x003D97CC
		public AudioClip GetImpactClip()
		{
			if (this.environmentType_0 != EnvironmentType.Indoor)
			{
				return this._outdoorSoundContainer.SuspensionImpactClips[UnityEngine.Random.Range(0, this._outdoorSoundContainer.SuspensionImpactClips.Length - 1)];
			}
			return this._indoorSoundContainer.SuspensionImpactClips[UnityEngine.Random.Range(0, this._indoorSoundContainer.SuspensionImpactClips.Length - 1)];
		}

		// Token: 0x060054FB RID: 21755 RVA: 0x001B0D1E File Offset: 0x001AEF1E
		public float CalculateVolume(float forceMagnitude)
		{
			return Mathf.Clamp01(forceMagnitude / 10000f) * this._volumeMult;
		}

		// Token: 0x060054FC RID: 21756 RVA: 0x001B0D33 File Offset: 0x001AEF33
		public float GetRandomPitch()
		{
			return UnityEngine.Random.Range(this._randomPitchRange.x, this._randomPitchRange.y);
		}

		// Token: 0x060054FD RID: 21757 RVA: 0x001B0D50 File Offset: 0x001AEF50
		public bool IsOutOfRange(Vector3 position, int sqrRolloff)
		{
			return !CameraClass.Exist || CameraClass.Instance.SqrDistance(position) > (float)sqrRolloff;
		}

		// Token: 0x060054FE RID: 21758 RVA: 0x003DB628 File Offset: 0x003D9828
		public void UpdateImpactPlayers()
		{
			SoundSuspensionImpactSoundPlayer[] impactSoundPlayers = this._impactSoundPlayers;
			for (int i = 0; i < impactSoundPlayers.Length; i++)
			{
				impactSoundPlayers[i].TryPlayImpactSound(this.audioMixerGroup_0);
			}
		}

		// Token: 0x060054FF RID: 21759 RVA: 0x001B0D6A File Offset: 0x001AEF6A
		public AudioMixerGroup method_0()
		{
			if (this.environmentType_0 != EnvironmentType.Outdoor)
			{
				return MonoBehaviourSingleton<BetterAudio>.Instance.VehicleInMixer;
			}
			return MonoBehaviourSingleton<BetterAudio>.Instance.VehicleOutMixer;
		}

		// Token: 0x04004AE0 RID: 19168
		private const float float_0 = 10000f;

		// Token: 0x04004AE1 RID: 19169
		[SerializeField]
		private float _volumeMult = 0.9f;

		// Token: 0x04004AE2 RID: 19170
		[SerializeField]
		private float _playingTimeThreshold = 0.1f;

		// Token: 0x04004AE3 RID: 19171
		[SerializeField]
		private SoundSuspensionImpactSoundPlayer[] _impactSoundPlayers;

		// Token: 0x04004AE4 RID: 19172
		[SerializeField]
		private VehicleMovementSoundContainer _indoorSoundContainer;

		// Token: 0x04004AE5 RID: 19173
		[SerializeField]
		private VehicleMovementSoundContainer _outdoorSoundContainer;

		// Token: 0x04004AE6 RID: 19174
		[SerializeField]
		private Vector2 _randomPitchRange = new Vector2(0.8f, 1.1f);

		// Token: 0x04004AE7 RID: 19175
		private EnvironmentType environmentType_0;

		// Token: 0x04004AE8 RID: 19176
		private AudioMixerGroup audioMixerGroup_0;
	}
}
