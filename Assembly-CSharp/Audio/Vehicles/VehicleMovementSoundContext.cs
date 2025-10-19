using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.Vehicles.BTR;
using UnityEngine;
using UnityEngine.Audio;

namespace Audio.Vehicles
{
	// Token: 0x02000A51 RID: 2641
	public class VehicleMovementSoundContext : MonoBehaviour, GInterface75, IDisposable, GInterface218, GInterface77
	{
		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x0600550D RID: 21773 RVA: 0x001B0DDD File Offset: 0x001AEFDD
		// (set) Token: 0x0600550E RID: 21774 RVA: 0x001B0DE5 File Offset: 0x001AEFE5
		public EVehicleMovementStatus CurrentStatus { get; set; }

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600550F RID: 21775 RVA: 0x001B0DEE File Offset: 0x001AEFEE
		public float MaxAllowedVolume
		{
			get
			{
				return this.float_4 * this.OverallVolume;
			}
		}

		// Token: 0x06005510 RID: 21776 RVA: 0x003DB7D4 File Offset: 0x003D99D4
		public void Init()
		{
			this.SetBaseVolume(0f);
			this.method_1();
			this.float_12 = (this.float_11 = Time.realtimeSinceStartup);
		}

		// Token: 0x06005511 RID: 21777 RVA: 0x003DB808 File Offset: 0x003D9A08
		public void SetSpatialBlend(float spatialBlend)
		{
			this._lowEngineRpmLoopSource.spatialBlend = spatialBlend;
			this._highEngineRpmLoopSource.spatialBlend = spatialBlend;
			this._lowSpeedMovementLoopSource.spatialBlend = spatialBlend;
			this._highSpeedMovementLoopSource.spatialBlend = spatialBlend;
			this._accelerationSoundsSource.spatialBlend = spatialBlend;
			this._oneShotSoundsSource.spatialBlend = spatialBlend;
		}

		// Token: 0x06005512 RID: 21778 RVA: 0x001B0DFD File Offset: 0x001AEFFD
		public void SetBaseVolume(float volume)
		{
			this.float_4 = Mathf.Clamp01(volume);
		}

		// Token: 0x06005513 RID: 21779 RVA: 0x001B0E0B File Offset: 0x001AF00B
		public void SetMaxSpeed(float speed)
		{
			this.float_8 = speed;
		}

		// Token: 0x06005514 RID: 21780 RVA: 0x001B0E14 File Offset: 0x001AF014
		public void UpdateSpeed(float speed, float dt)
		{
			this.float_5 = Mathf.Clamp01(speed);
			this.method_0(dt);
			this.float_6 = this.float_5;
		}

		// Token: 0x06005515 RID: 21781 RVA: 0x001B0E35 File Offset: 0x001AF035
		public void UpdateRotation(float rotationAngle)
		{
			this.float_13 = rotationAngle;
		}

		// Token: 0x06005516 RID: 21782 RVA: 0x003DB860 File Offset: 0x003D9A60
		public void method_0(float dt)
		{
			this.float_9 += dt;
			float num = Mathf.Abs(this.float_5 - this.float_6);
			this.float_10 += num;
			if (this.float_9 <= 0.1f)
			{
				return;
			}
			this.float_7 = Mathf.Clamp01(this.float_10 / this.float_9);
			this.float_9 = 0f;
			this.float_10 = 0f;
		}

		// Token: 0x06005517 RID: 21783 RVA: 0x003DB8D8 File Offset: 0x003D9AD8
		public void method_1()
		{
			this.dictionary_0.Clear();
			this.class774_0 = new Class776(this);
			this.dictionary_0[this.class774_0.Status] = this.class774_0;
			this.class774_1 = new Class775(this);
			this.dictionary_0[this.class774_1.Status] = this.class774_1;
			this.class774_2 = new Class777(this);
			this.dictionary_0[this.class774_2.Status] = this.class774_2;
			this.class774_3 = new Class778(this);
			this.dictionary_0[this.class774_3.Status] = this.class774_3;
			this.class774_4 = this.class774_0;
		}

		// Token: 0x06005518 RID: 21784 RVA: 0x003DB99C File Offset: 0x003D9B9C
		public void method_2()
		{
			if (this.CurrentStatus != EVehicleMovementStatus.Started)
			{
				return;
			}
			this._accelerationSoundsSource.volume = this.MaxAllowedVolume;
			this._accelerationSoundsSource.PlayOneShot(this._soundContainer.EngineStartClip, this.MaxAllowedVolume * this.EngineVolume);
			this.method_8();
		}

		// Token: 0x06005519 RID: 21785 RVA: 0x003DB9F0 File Offset: 0x003D9BF0
		public void method_3()
		{
			if (this.CurrentStatus != EVehicleMovementStatus.Running)
			{
				return;
			}
			this._accelerationSoundsSource.volume = this.MaxAllowedVolume;
			this._accelerationSoundsSource.pitch = 1f;
			this._accelerationSoundsSource.PlayOneShot(this._soundContainer.EngineIdleAccelClip, this.MaxAllowedVolume * this.AccelerationVolume);
		}

		// Token: 0x0600551A RID: 21786 RVA: 0x003DBA4C File Offset: 0x003D9C4C
		public void method_4()
		{
			if (this.CurrentStatus != EVehicleMovementStatus.Running || Time.realtimeSinceStartup < this.float_11)
			{
				return;
			}
			if (this.float_7 >= 0.2f && this.float_7 <= 0.7f)
			{
				this._accelerationSoundsSource.volume = this.MaxAllowedVolume;
				this._accelerationSoundsSource.pitch = this._accelPitchCurve.Evaluate(this.float_7);
				float volumeScale = Mathf.Clamp01(this.MaxAllowedVolume * this.float_5) * this.AccelerationVolume;
				this._accelerationSoundsSource.PlayOneShot(this._soundContainer.EngineHighAccelClip, volumeScale);
				this.float_11 = Time.realtimeSinceStartup + this._soundContainer.EngineHighAccelClip.length + 1f;
				return;
			}
		}

		// Token: 0x0600551B RID: 21787 RVA: 0x003DBB18 File Offset: 0x003D9D18
		public void method_5()
		{
			float pitch = UnityEngine.Random.Range(this.vector2_1.x, this.vector2_1.y);
			float volumeScale = Mathf.InverseLerp(this.vector2_4.x, this.vector2_4.y, this.float_7);
			this._oneShotSoundsSource.volume = this.MaxAllowedVolume;
			this._oneShotSoundsSource.pitch = pitch;
			this._oneShotSoundsSource.PlayOneShot(this._soundContainer.MovementStopBreakClip, volumeScale);
		}

		// Token: 0x0600551C RID: 21788 RVA: 0x003DBB98 File Offset: 0x003D9D98
		public void method_6()
		{
		}

		// Token: 0x0600551D RID: 21789 RVA: 0x003DBBA8 File Offset: 0x003D9DA8
		public EVehicleMovementStatus method_7(EVehicleMovementStatus nextStatus)
		{
			Class774 @class;
			if (!this.dictionary_0.TryGetValue(nextStatus, out @class))
			{
				Debug.LogError("cant find sound engine state for required status");
				return this.CurrentStatus;
			}
			if (@class.IsCurrent)
			{
				return this.CurrentStatus;
			}
			this.class774_4.Exit();
			this.class774_4 = @class;
			this.CurrentStatus = this.class774_4.Status;
			return this.class774_4.Run();
		}

		// Token: 0x0600551E RID: 21790 RVA: 0x003DBC14 File Offset: 0x003D9E14
		public void method_8()
		{
			float delay = this._soundContainer.EngineStartClip.length / 2f;
			this.method_13(ref this._accelerationSoundsSource, this._soundContainer.EngineStartClip, false);
			this.method_13(ref this._oneShotSoundsSource, this._soundContainer.MovementStopBreakClip, false);
			this.method_13(ref this._lowSpeedMovementLoopSource, this._soundContainer.LowSpeedMovementLoopClip, true);
			this._lowSpeedMovementLoopSource.PlayDelayed(delay);
			this.method_13(ref this._highSpeedMovementLoopSource, this._soundContainer.HighSpeedMovementLoopClip, true);
			this._highSpeedMovementLoopSource.PlayDelayed(delay);
			this.method_13(ref this._lowEngineRpmLoopSource, this._soundContainer.LowRpmLoopClip, true);
			this._lowEngineRpmLoopSource.PlayDelayed(delay);
			this.method_13(ref this._highEngineRpmLoopSource, this._soundContainer.HighRpmLoopClip, true);
			this._highEngineRpmLoopSource.PlayDelayed(delay);
			this.method_14();
		}

		// Token: 0x0600551F RID: 21791 RVA: 0x003DBD00 File Offset: 0x003D9F00
		public void method_9()
		{
			if (this.CurrentStatus == EVehicleMovementStatus.Stopped)
			{
				return;
			}
			float num = this.method_10();
			float num2 = this._enginePitchCurve.Evaluate(this.float_5) * this._pitchMultiplier + num;
			num2 = Mathf.Clamp(num2, 1f, this._lowPitchMax);
			this._lowSpeedMovementLoopSource.pitch = (this._lowEngineRpmLoopSource.pitch = num2);
			this._highSpeedMovementLoopSource.pitch = (this._highEngineRpmLoopSource.pitch = num2 * this._highPitchMultiplier);
			float num3 = Mathf.InverseLerp(this.vector2_0.x, this.vector2_0.y, this.float_5 + num);
			float num4 = 1f - num3;
			num3 = this.method_12(num3);
			num4 = this.method_12(num4);
			float num5 = this._movementVolumeCurve.Evaluate(this.float_5);
			this._lowEngineRpmLoopSource.volume = num4 * this.MaxAllowedVolume * this.EngineVolume;
			this._highEngineRpmLoopSource.volume = num3 * this.MaxAllowedVolume * this.EngineVolume;
			this._lowSpeedMovementLoopSource.volume = num4 * num5 * this.MaxAllowedVolume * this.MovementVolume;
			this._highSpeedMovementLoopSource.volume = num3 * num5 * this.MaxAllowedVolume * this.MovementVolume;
		}

		// Token: 0x06005520 RID: 21792 RVA: 0x003DBE48 File Offset: 0x003DA048
		public float method_10()
		{
			if (this.CurrentStatus != EVehicleMovementStatus.Running)
			{
				return 0f;
			}
			float num = this.float_13;
			if (num <= 180f)
			{
				return Mathf.Lerp(0f, this._maxDownhillPitchFactor, num / 180f * this._slopeMultiplier);
			}
			return Mathf.Lerp(0f, this._maxUphillPitchFactor, (360f - num) / 180f * this._slopeMultiplier);
		}

		// Token: 0x06005521 RID: 21793 RVA: 0x003DBEB8 File Offset: 0x003DA0B8
		public void method_11()
		{
			this._lowEngineRpmLoopSource.Stop();
			this._highEngineRpmLoopSource.Stop();
			this._lowSpeedMovementLoopSource.Stop();
			this._highSpeedMovementLoopSource.Stop();
			this._accelerationSoundsSource.Stop();
			this._oneShotSoundsSource.Stop();
		}

		// Token: 0x06005522 RID: 21794 RVA: 0x001B0E3E File Offset: 0x001AF03E
		public float method_12(float value)
		{
			return 1f - (1f - value) * (1f - value);
		}

		// Token: 0x06005523 RID: 21795 RVA: 0x001B0E55 File Offset: 0x001AF055
		public void Update()
		{
			this.class774_4.Update();
		}

		// Token: 0x06005524 RID: 21796 RVA: 0x003DBF08 File Offset: 0x003DA108
		public void method_13(ref AudioSource source, AudioClip clip, bool loop = true)
		{
			source.outputAudioMixerGroup = this._mixerGroup;
			source.clip = clip;
			source.volume = 0f;
			source.loop = loop;
			source.time = UnityEngine.Random.Range(0f, clip.length);
			source.minDistance = this._minRolloffDistance;
			source.maxDistance = this._maxRolloffDistance;
			source.rolloffMode = AudioRolloffMode.Custom;
			source.SetCustomCurve(AudioSourceCurveType.CustomRolloff, this._rolloffCurve);
			source.dopplerLevel = 0f;
		}

		// Token: 0x06005525 RID: 21797 RVA: 0x003DBF94 File Offset: 0x003DA194
		public void method_14()
		{
			this._highEngineRpmLoopSource.dopplerLevel = this._dopplerLevel;
			this._lowEngineRpmLoopSource.dopplerLevel = this._dopplerLevel;
			this._lowSpeedMovementLoopSource.dopplerLevel = this._dopplerLevel;
			this._highSpeedMovementLoopSource.dopplerLevel = this._dopplerLevel;
		}

		// Token: 0x06005526 RID: 21798 RVA: 0x001B0E62 File Offset: 0x001AF062
		public void OnDestroy()
		{
			this.Dispose();
		}

		// Token: 0x06005527 RID: 21799 RVA: 0x001B0E6A File Offset: 0x001AF06A
		public void Dispose()
		{
			this.method_7(EVehicleMovementStatus.Stopped);
		}

		// Token: 0x04004AF5 RID: 19189
		private const float float_0 = 0.2f;

		// Token: 0x04004AF6 RID: 19190
		private const float float_1 = 0.7f;

		// Token: 0x04004AF7 RID: 19191
		private const float float_2 = 1f;

		// Token: 0x04004AF8 RID: 19192
		private const float float_3 = 0.1f;

		// Token: 0x04004AF9 RID: 19193
		[Header("Audio Settings")]
		[Range(0f, 1f)]
		public float OverallVolume = 1f;

		// Token: 0x04004AFA RID: 19194
		[Range(0f, 1f)]
		public float EngineVolume = 1f;

		// Token: 0x04004AFB RID: 19195
		[Range(0f, 1f)]
		public float MovementVolume = 1f;

		// Token: 0x04004AFC RID: 19196
		[Range(0f, 1f)]
		public float AccelerationVolume = 1f;

		// Token: 0x04004AFD RID: 19197
		[Range(0f, 1f)]
		public float ImpactVolume = 1f;

		// Token: 0x04004AFE RID: 19198
		[Space]
		[SerializeField]
		private float _pitchMultiplier = 1f;

		// Token: 0x04004AFF RID: 19199
		[SerializeField]
		private float _lowPitchMax = 6f;

		// Token: 0x04004B00 RID: 19200
		[SerializeField]
		private float _highPitchMultiplier = 0.25f;

		// Token: 0x04004B01 RID: 19201
		[SerializeField]
		private float _minRolloffDistance = 5f;

		// Token: 0x04004B02 RID: 19202
		[SerializeField]
		private float _maxRolloffDistance = 500f;

		// Token: 0x04004B03 RID: 19203
		[SerializeField]
		private float _dopplerLevel = 1f;

		// Token: 0x04004B04 RID: 19204
		[SerializeField]
		private float _slopeMultiplier = 10f;

		// Token: 0x04004B05 RID: 19205
		[SerializeField]
		private float _maxUphillPitchFactor = 0.4f;

		// Token: 0x04004B06 RID: 19206
		[SerializeField]
		private float _maxDownhillPitchFactor = -0.4f;

		// Token: 0x04004B07 RID: 19207
		[Space]
		[SerializeField]
		private AudioMixerGroup _mixerGroup;

		// Token: 0x04004B08 RID: 19208
		[Space]
		[SerializeField]
		private AnimationCurve _enginePitchCurve = new AnimationCurve();

		// Token: 0x04004B09 RID: 19209
		[SerializeField]
		private AnimationCurve _movementVolumeCurve = new AnimationCurve();

		// Token: 0x04004B0A RID: 19210
		[SerializeField]
		private AnimationCurve _accelPitchCurve = new AnimationCurve();

		// Token: 0x04004B0B RID: 19211
		[SerializeField]
		private AnimationCurve _rolloffCurve = new AnimationCurve();

		// Token: 0x04004B0C RID: 19212
		[Space]
		[SerializeField]
		private VehicleMovementSoundContainer _soundContainer;

		// Token: 0x04004B0D RID: 19213
		[Space]
		[Header("Vehicle Audio Source")]
		[SerializeField]
		private AudioSource _lowEngineRpmLoopSource;

		// Token: 0x04004B0E RID: 19214
		[SerializeField]
		private AudioSource _highEngineRpmLoopSource;

		// Token: 0x04004B0F RID: 19215
		[SerializeField]
		private AudioSource _lowSpeedMovementLoopSource;

		// Token: 0x04004B10 RID: 19216
		[SerializeField]
		private AudioSource _highSpeedMovementLoopSource;

		// Token: 0x04004B11 RID: 19217
		[SerializeField]
		private AudioSource _accelerationSoundsSource;

		// Token: 0x04004B12 RID: 19218
		[SerializeField]
		private AudioSource _oneShotSoundsSource;

		// Token: 0x04004B13 RID: 19219
		private Class774 class774_0;

		// Token: 0x04004B14 RID: 19220
		private Class774 class774_1;

		// Token: 0x04004B15 RID: 19221
		private Class774 class774_2;

		// Token: 0x04004B16 RID: 19222
		private Class774 class774_3;

		// Token: 0x04004B17 RID: 19223
		private Class774 class774_4;

		// Token: 0x04004B18 RID: 19224
		private readonly Dictionary<EVehicleMovementStatus, Class774> dictionary_0 = new Dictionary<EVehicleMovementStatus, Class774>();

		// Token: 0x04004B19 RID: 19225
		private float float_4;

		// Token: 0x04004B1A RID: 19226
		private float float_5;

		// Token: 0x04004B1B RID: 19227
		private float float_6;

		// Token: 0x04004B1C RID: 19228
		private float float_7;

		// Token: 0x04004B1D RID: 19229
		private float float_8 = 20f;

		// Token: 0x04004B1E RID: 19230
		private float float_9;

		// Token: 0x04004B1F RID: 19231
		private float float_10;

		// Token: 0x04004B20 RID: 19232
		private float float_11;

		// Token: 0x04004B21 RID: 19233
		private float float_12;

		// Token: 0x04004B22 RID: 19234
		private readonly Vector2 vector2_0 = new Vector2(0.2f, 0.8f);

		// Token: 0x04004B23 RID: 19235
		private readonly Vector2 vector2_1 = new Vector2(0.9f, 1.1f);

		// Token: 0x04004B24 RID: 19236
		private readonly Vector2 vector2_2 = new Vector2(0.5f, 5f);

		// Token: 0x04004B25 RID: 19237
		private readonly Vector2 vector2_3 = new Vector2(0.2f, 1f);

		// Token: 0x04004B26 RID: 19238
		private readonly Vector2 vector2_4 = new Vector2(0.5f, 1f);

		// Token: 0x04004B27 RID: 19239
		private float float_13;

		// Token: 0x04004B28 RID: 19240
		private float float_14;

		// Token: 0x04004B29 RID: 19241
		private float float_15;

		// Token: 0x04004B2A RID: 19242
		[CompilerGenerated]
		private EVehicleMovementStatus evehicleMovementStatus_0;
	}
}
