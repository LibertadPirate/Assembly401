using System;
using System.Collections;
using Audio.Data;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.Weapons.Data;
using UnityEngine;
using UnityEngine.Audio;

// Token: 0x02000772 RID: 1906
public class WeaponSoundPlayer : BaseSoundPlayer
{
	// Token: 0x170009E6 RID: 2534
	// (get) Token: 0x06003F4C RID: 16204 RVA: 0x001A1A80 File Offset: 0x0019FC80
	// (set) Token: 0x06003F4D RID: 16205 RVA: 0x0036940C File Offset: 0x0036760C
	public override bool IsSilenced
	{
		get
		{
			return this._isSilenced;
		}
		set
		{
			this._isSilenced = value;
			if (this.BodySilenced == null)
			{
				this.BodySilenced = this.Body;
			}
			if (this.TailSilenced == null)
			{
				this.TailSilenced = this.Tail;
			}
			try
			{
				this._firingLoopLength = (this.IsSilenced ? this.BodySilenced.ClipLength : this.Body.ClipLength);
			}
			catch (Exception message)
			{
				Debug.LogError(message);
			}
		}
	}

	// Token: 0x170009E7 RID: 2535
	// (get) Token: 0x06003F4E RID: 16206 RVA: 0x001A1A88 File Offset: 0x0019FC88
	public bool IsAutoWeapon
	{
		get
		{
			return !this.Non_auto;
		}
	}

	// Token: 0x170009E8 RID: 2536
	// (get) Token: 0x06003F4F RID: 16207 RVA: 0x001A1A93 File Offset: 0x0019FC93
	public float BeatLn
	{
		get
		{
			return this._firingLoopLength / 16f;
		}
	}

	// Token: 0x170009E9 RID: 2537
	// (get) Token: 0x06003F50 RID: 16208 RVA: 0x001A1AA1 File Offset: 0x0019FCA1
	public bool IsOccludedToListener
	{
		get
		{
			return this._currentMixerGroup != Singleton<BetterAudio>.Instance.GunshotMixerGroup;
		}
	}

	// Token: 0x170009EA RID: 2538
	// (get) Token: 0x06003F51 RID: 16209 RVA: 0x001A1AB8 File Offset: 0x0019FCB8
	public float Distance
	{
		get
		{
			return CameraClass.Instance.Distance(base.WeaponPosition);
		}
	}

	// Token: 0x170009EB RID: 2539
	// (set) Token: 0x06003F52 RID: 16210 RVA: 0x001A1ACA File Offset: 0x0019FCCA
	public float ReleaseTime
	{
		set
		{
			this._releaseTime = (double)(value + 0.1f);
		}
	}

	// Token: 0x06003F53 RID: 16211 RVA: 0x00369494 File Offset: 0x00367694
	public override void Init(BifacialTransform weaponHierarchy)
	{
		base.Init(weaponHierarchy);
		if (this.IsAutoWeapon)
		{
			this.playersBridge.BreakLoop += this.OnBreakLoop;
			this.CompositeDisposable.AddDisposable(delegate()
			{
				this.playersBridge.BreakLoop -= this.OnBreakLoop;
			});
		}
		if (this.BodySilenced == null && this.Body == null)
		{
			return;
		}
		this._firingLoopLength = (this.IsSilenced ? this.BodySilenced.ClipLength : this.Body.ClipLength);
		this._currentMixerGroup = MonoBehaviourSingleton<BetterAudio>.Instance.GunshotMixerGroup;
		WeaponSounds asset = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/prefabs/shells/weaponsounds.bundle", null);
		ESoundWeaponType weaponType = GClass2579.GetWeaponType(this.playersBridge.Weapon);
		if (asset != null)
		{
			SoundBankWithSettings aimingSoundsBank;
			if (asset.AimingSounds.TryGetAimingBank(weaponType, out aimingSoundsBank))
			{
				this._aimingSoundsBank = aimingSoundsBank;
			}
			this._verticalMountSounds = asset.VerticalMountSounds;
			this.playersBridge.MovementContextAdapter.EnterMountedState += this.EnterMountedStateHandler;
			this.playersBridge.MovementContextAdapter.ExitMountedState += this.ExitMountedStateHandler;
		}
	}

	// Token: 0x06003F54 RID: 16212 RVA: 0x003695B8 File Offset: 0x003677B8
	public override void Update()
	{
		base.Update();
		if (this._queue == null)
		{
			return;
		}
		this._queue.Pose(base.WeaponPosition);
		if (!this._isFiring && AudioSettings.dspTime > this._releaseTime)
		{
			this.Release(0.0);
		}
		if (!this._isFiring && AudioSettings.dspTime < this._releaseTime)
		{
			double num = AudioSettings.dspTime - this._startFire;
			double num2 = this._startPlayingTime - AudioSettings.dspTime;
			this.SmoothResetPitch((float)(num / num2));
		}
	}

	// Token: 0x06003F55 RID: 16213 RVA: 0x001A1ADA File Offset: 0x0019FCDA
	public override void OnDisable()
	{
		if (this._isFiring)
		{
			this.StopFiringLoop();
		}
		this.Release((double)((float)(this._releaseTime - AudioSettings.dspTime)));
		this.UnsubscribeMountStateEvents();
		this.StopBehaviourTimer(ref this._mountCoroutine);
		base.OnDisable();
	}

	// Token: 0x06003F56 RID: 16214 RVA: 0x001A1B16 File Offset: 0x0019FD16
	public override void OnDestroy()
	{
		if (this._isFiring)
		{
			this.StopFiringLoop();
		}
		this.Release(this._releaseTime - AudioSettings.dspTime);
		this.UnsubscribeMountStateEvents();
		this.StopBehaviourTimer(ref this._mountCoroutine);
		base.OnDestroy();
	}

	// Token: 0x06003F57 RID: 16215 RVA: 0x00369644 File Offset: 0x00367844
	public void UnsubscribeMountStateEvents()
	{
		if (this.playersBridge == null)
		{
			return;
		}
		this.playersBridge.MovementContextAdapter.EnterMountedState -= this.EnterMountedStateHandler;
		this.playersBridge.MovementContextAdapter.ExitMountedState -= this.ExitMountedStateHandler;
	}

	// Token: 0x06003F58 RID: 16216 RVA: 0x001A1B50 File Offset: 0x0019FD50
	public void EnterMountedStateHandler(float timeToMount)
	{
		this.StopBehaviourTimer(ref this._mountCoroutine);
		this._mountCoroutine = this.StartBehaviourTimer(timeToMount, new Action(this.PlayMountSound));
	}

	// Token: 0x06003F59 RID: 16217 RVA: 0x001A1B77 File Offset: 0x0019FD77
	public void ExitMountedStateHandler(float timeToUnmount)
	{
		this.StopBehaviourTimer(ref this._mountCoroutine);
	}

	// Token: 0x06003F5A RID: 16218 RVA: 0x00369694 File Offset: 0x00367894
	public void PlayMountSound()
	{
		if (!MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			return;
		}
		AudioClip clip = this._verticalMountSounds.PickSingleClip(0);
		bool flag = this.playersBridge.PointOfView.IsFirstPerson();
		float volume = this._verticalMountSounds.RandomVolume * this.playersBridge.VolumeMultByWeaponErgonomic;
		BetterSource betterSource;
		if (!MonoBehaviourSingleton<BetterAudio>.Instance.TryPlayAtPoint(out betterSource, base.WeaponPosition, clip, BetterAudio.AudioSourceGroupType.Weaponry, (int)this._verticalMountSounds.Rolloff, volume, EOcclusionTest.None, null, !flag, true, true, true))
		{
			return;
		}
		int priority = this.PriorityCalculator.CalculatePriority(this.Distance, this._verticalMountSounds.Rolloff);
		betterSource.SetPriority(priority);
		if (!flag && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.playersBridge.iPlayer, betterSource, false);
		}
	}

	// Token: 0x06003F5B RID: 16219 RVA: 0x001A1B85 File Offset: 0x0019FD85
	public void Release(double timeLeftToPlay = 0.0)
	{
		if (this._queue != null && Singleton<BetterAudio>.Instantiated)
		{
			Singleton<BetterAudio>.Instance.ReleaseQueueDelayed(this._queue, timeLeftToPlay);
			this._queue = null;
			this.StopSoundCoroutine();
			return;
		}
	}

	// Token: 0x06003F5C RID: 16220 RVA: 0x00369754 File Offset: 0x00367954
	public void UpdateMixerGroup()
	{
		if (this.playersBridge.PointOfView == EPointOfView.FirstPerson || this._queue == null)
		{
			return;
		}
		SourceContainerClass sourceContainerClass;
		if (!MonoBehaviourSingleton<SpatialAudioSystem>.Instance.TryGetPlayerAudioContainer(this.playersBridge.iPlayer.Id, out sourceContainerClass))
		{
			return;
		}
		AudioMixerGroup gunshotOcclusionMixerGroup = GClass2579.GetGunshotOcclusionMixerGroup(sourceContainerClass.OcclusionEffect);
		if (this._currentMixerGroup == gunshotOcclusionMixerGroup)
		{
			return;
		}
		this._currentMixerGroup = gunshotOcclusionMixerGroup;
		this._queue.SetMixerGroup(this._currentMixerGroup);
	}

	// Token: 0x06003F5D RID: 16221 RVA: 0x003697CC File Offset: 0x003679CC
	public void UpdatePitch(float pitch)
	{
		if (this._queue == null)
		{
			return;
		}
		pitch = Mathf.Clamp(pitch, 0.965f, 1.045f);
		if (Mathf.Abs(pitch - this._prevPitchMult) > Mathf.Epsilon)
		{
			this._pitch = pitch;
			this._prevPitchMult = pitch;
			this._queue.SetPitch(this._pitch);
		}
	}

	// Token: 0x06003F5E RID: 16222 RVA: 0x00369828 File Offset: 0x00367A28
	public void FireBullet(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, float pitchMult, bool malfunctioned = false, bool multiShot = false, bool burstOf2Start = false)
	{
		SoundBank soundBank;
		if (multiShot)
		{
			soundBank = (this.IsSilenced ? this.DoubletSilenced : this.Doublet);
		}
		else
		{
			soundBank = (this.IsSilenced ? this.BodySilenced : this.Body);
		}
		if (soundBank == null)
		{
			return;
		}
		if (this._isFiring)
		{
			if (this._queue != null)
			{
				if (this.IsAutoWeapon)
				{
					this.Balance(soundBank);
				}
				this.UpdateMixerGroup();
				this.UpdatePitch(pitchMult);
			}
			return;
		}
		float distance = this.Distance;
		this._prevDistance = this.Distance;
		if (this._queue == null)
		{
			this._queue = Singleton<BetterAudio>.Instance.BorrowWeaponAudioQueue(BetterAudio.AudioSourceGroupType.Gunshots);
			if (this._queue == null)
			{
				return;
			}
			this._queue.Pose(base.WeaponPosition);
			this._queue.SetRolloff(soundBank.Rolloff);
			this._queue.SetMixerGroup(MonoBehaviourSingleton<BetterAudio>.Instance.GunshotMixerGroup);
			this.RegisterSourceForOcclusionProcess();
		}
		if (this._queue.AudioSources[0].OcclusionVolumeFactor <= 0f)
		{
			return;
		}
		this._queue.SetMixerGroup(this._currentMixerGroup);
		this._queue.EnableStereo(this.playersBridge.PointOfView == EPointOfView.FirstPerson);
		if (this.IsAutoWeapon)
		{
			this._isFiring = true;
		}
		AudioClip audioClip = null;
		AudioClip audioClip2 = null;
		soundBank.PickClipsByDistance(ref audioClip, ref audioClip2, ref this._balance, (int)this.playersBridge.Environment, distance);
		this._pitch = pitchMult;
		this._prevPitchMult = pitchMult;
		float num = Mathf.Max((audioClip != null) ? audioClip.length : 0f, (audioClip2 != null) ? audioClip2.length : 0f);
		this._delay = distance / 340.29f;
		this._startFire = AudioSettings.dspTime;
		this._releaseTime = this._startFire + (double)num + 1.0;
		this._occlusionReleaseTime = num / this._pitch / 6f;
		this.Balance(soundBank);
		this.EnableSourceOcclusion(true);
		this.UpdateMixerGroup();
		float sonicDelay = this._delay;
		this._queue.Enqueue(audioClip, audioClip2, this._balance, this._startFire + (double)this._delay, this.Non_auto ? (num / this._pitch) : 0f, soundBank.BaseVolume, this._pitch);
		if (!this.IsAutoWeapon)
		{
			this.ReleaseOcclusion(this._occlusionReleaseTime);
		}
		if ((!this.playersBridge.isWeaponTriggerPressed || malfunctioned || burstOf2Start) && this.IsAutoWeapon)
		{
			this.UpdatePitch(pitchMult);
			SoundBank soundBank2 = this.IsSilenced ? this.TailSilenced : this.Tail;
			AudioClip audioClip3 = null;
			AudioClip audioClip4 = null;
			soundBank2.PickClipsByDistance(ref audioClip3, ref audioClip4, ref this._balance, (int)this.playersBridge.Environment, distance);
			float num2 = Mathf.Max((audioClip3 != null) ? audioClip3.length : 0f, (audioClip4 != null) ? audioClip4.length : 0f);
			float num3 = burstOf2Start ? (this.BeatLn * 2f) : this.BeatLn;
			sonicDelay = this._delay + num3 / this._pitch;
			this._startPlayingTime = this._startFire + (double)this._delay + (double)(num3 / this._pitch);
			this._queue.Enqueue(audioClip3, audioClip4, this._balance, this._startPlayingTime, num2 / this._pitch, soundBank2.BaseVolume, this._pitch);
			this._isFiring = false;
			this._releaseTime = this._startPlayingTime + (double)(num2 / this._pitch);
			this._occlusionReleaseTime = this._delay + num3 / this._pitch;
			this.ReleaseOcclusion(this._occlusionReleaseTime);
		}
		this.FireSonicSound(sonicDelay, soundBank.Rolloff, ammo, shotPosition, shotDirection);
	}

	// Token: 0x06003F5F RID: 16223 RVA: 0x001A1BB5 File Offset: 0x0019FDB5
	public void ReleaseOcclusion(float endTime = 0f)
	{
		this.StopSoundCoroutine();
		this._releaseOcclusionCoroutine = base.StartCoroutine(this.ReleaseOcclusionCoroutine(endTime));
	}

	// Token: 0x06003F60 RID: 16224 RVA: 0x001A1BD0 File Offset: 0x0019FDD0
	public IEnumerator ReleaseOcclusionCoroutine(float endTime = 0f)
	{
		WeaponSoundPlayer.<ReleaseOcclusionCoroutine>d__57 <ReleaseOcclusionCoroutine>d__ = new WeaponSoundPlayer.<ReleaseOcclusionCoroutine>d__57(0);
		<ReleaseOcclusionCoroutine>d__.weaponSoundPlayer_0 = this;
		<ReleaseOcclusionCoroutine>d__.endTime = endTime;
		return <ReleaseOcclusionCoroutine>d__;
	}

	// Token: 0x06003F61 RID: 16225 RVA: 0x00369BF0 File Offset: 0x00367DF0
	public void SmoothResetPitch(float time)
	{
		float pitch = Mathf.Lerp(this._pitch, 1f, time);
		this.UpdatePitch(pitch);
	}

	// Token: 0x06003F62 RID: 16226 RVA: 0x001A1BE6 File Offset: 0x0019FDE6
	public void StopSoundCoroutine()
	{
		if (this._releaseOcclusionCoroutine == null)
		{
			return;
		}
		base.StopCoroutine(this._releaseOcclusionCoroutine);
		this._releaseOcclusionCoroutine = null;
	}

	// Token: 0x06003F63 RID: 16227 RVA: 0x00369C18 File Offset: 0x00367E18
	public void EnableSourceOcclusion(bool enabledOcclusion)
	{
		if (this.playersBridge.PointOfView == EPointOfView.FirstPerson)
		{
			return;
		}
		GClass890 queue = this._queue;
		if (queue != null)
		{
			BetterSource betterSource = queue.AudioSources[0];
			if (betterSource != null)
			{
				betterSource.IncludeInOcclusionProcess(enabledOcclusion);
			}
		}
		GClass890 queue2 = this._queue;
		if (queue2 == null)
		{
			return;
		}
		BetterSource betterSource2 = queue2.AudioSources[1];
		if (betterSource2 == null)
		{
			return;
		}
		betterSource2.IncludeInOcclusionProcess(enabledOcclusion);
	}

	// Token: 0x06003F64 RID: 16228 RVA: 0x00369C70 File Offset: 0x00367E70
	public void RegisterSourceForOcclusionProcess()
	{
		if (this.playersBridge.PointOfView != EPointOfView.FirstPerson && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			this.EnableSourceOcclusion(true);
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.playersBridge.iPlayer, this._queue.AudioSources[0], false);
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.playersBridge.iPlayer, this._queue.AudioSources[1], false);
			return;
		}
	}

	// Token: 0x06003F65 RID: 16229 RVA: 0x00369CE4 File Offset: 0x00367EE4
	public void Balance(SoundBank bank)
	{
		if (this._queue == null || this.Body == null)
		{
			return;
		}
		float distance = this.Distance;
		if (Mathf.Abs(distance - this._prevDistance) < Mathf.Epsilon)
		{
			return;
		}
		this._prevDistance = distance;
		BetterSource[] audioSources = this._queue.AudioSources;
		for (int i = 0; i < audioSources.Length; i++)
		{
			bank.method_1(audioSources[i], distance);
		}
		int priority = this.PriorityCalculator.CalculatePriority(distance, bank.Rolloff);
		this._queue.SetPriority(priority);
	}

	// Token: 0x06003F66 RID: 16230 RVA: 0x001A1C04 File Offset: 0x0019FE04
	public void OnBreakLoop()
	{
		if (base.gameObject.activeSelf && this._isFiring)
		{
			this.StopFiringLoop();
		}
	}

	// Token: 0x06003F67 RID: 16231 RVA: 0x00369D68 File Offset: 0x00367F68
	public void StopFiringLoop()
	{
		int num = (int)((AudioSettings.dspTime - this._startFire) / (double)this.BeatLn) + 1;
		this._startPlayingTime = this._startFire + (double)this._delay + (double)((float)num * this.BeatLn / this._pitch);
		AudioClip audioClip = null;
		AudioClip audioClip2 = null;
		SoundBank soundBank = this.IsSilenced ? this.TailSilenced : this.Tail;
		soundBank.PickClipsByDistance(ref audioClip, ref audioClip2, ref this._balance, (int)this.playersBridge.Environment, this.Distance);
		float num2 = Mathf.Max((audioClip != null) ? audioClip.length : 0f, (audioClip2 != null) ? audioClip2.length : 0f);
		GClass890 queue = this._queue;
		if (queue != null)
		{
			queue.Enqueue(audioClip, audioClip2, this._balance, this._startPlayingTime, num2 / this._pitch, soundBank.BaseVolume, this._pitch);
		}
		this._isFiring = false;
		this._occlusionReleaseTime = this._delay + (float)num * this.BeatLn / this._pitch;
		this._releaseTime = this._startPlayingTime + (double)(num2 / this._pitch);
		this.ReleaseOcclusion(this._occlusionReleaseTime);
	}

	// Token: 0x06003F68 RID: 16232 RVA: 0x00369EA0 File Offset: 0x003680A0
	public void FireSonicSound(float sonicDelay, float rolloff, AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection)
	{
		if (CameraClass.Instance.Camera == null)
		{
			return;
		}
		if (this.playersBridge.PointOfView.IsFirstPerson())
		{
			return;
		}
		if (ammo.ProjectileCount != 1)
		{
			return;
		}
		GClass897.Shoot(new SonicBulletSoundPlayer.GClass898(ammo, shotPosition, shotDirection, CameraClass.Instance.Camera, rolloff, sonicDelay, this.IsOccludedToListener));
	}

	// Token: 0x06003F69 RID: 16233 RVA: 0x00369F00 File Offset: 0x00368100
	public void PlayAimingSound(float volume)
	{
		if (this._aimingSoundsBank == null)
		{
			return;
		}
		AudioClip clip;
		if (this._aimingSoundsBank.TryGetRandomClip(out clip, false))
		{
			base.PlayClip(clip, (int)this._aimingSoundsBank.Rolloff, volume * this._aimingSoundsBank.BaseVolume);
		}
	}

	// Token: 0x04003387 RID: 13191
	private const float SOUND_SPEED = 340.29f;

	// Token: 0x04003388 RID: 13192
	private const float IMPACT_DIVIDER = 6f;

	// Token: 0x04003389 RID: 13193
	private const float ORIGINAL_PITCH = 1f;

	// Token: 0x0400338A RID: 13194
	private const float MAX_ALLOWED_PITCH = 1.045f;

	// Token: 0x0400338B RID: 13195
	private const float MIN_ALLOWED_PITCH = 0.965f;

	// Token: 0x0400338C RID: 13196
	public SoundBank Body;

	// Token: 0x0400338D RID: 13197
	public SoundBank Tail;

	// Token: 0x0400338E RID: 13198
	public SoundBank Doublet;

	// Token: 0x0400338F RID: 13199
	public SoundBank BodySilenced;

	// Token: 0x04003390 RID: 13200
	public SoundBank TailSilenced;

	// Token: 0x04003391 RID: 13201
	public SoundBank DoubletSilenced;

	// Token: 0x04003392 RID: 13202
	private bool _isSilenced;

	// Token: 0x04003393 RID: 13203
	private float _prevDistance;

	// Token: 0x04003394 RID: 13204
	private GClass890 _queue;

	// Token: 0x04003395 RID: 13205
	private bool _isFiring;

	// Token: 0x04003396 RID: 13206
	private float _firingLoopLength;

	// Token: 0x04003397 RID: 13207
	private const int BEATS = 16;

	// Token: 0x04003398 RID: 13208
	public bool Non_auto;

	// Token: 0x04003399 RID: 13209
	private double _releaseTime;

	// Token: 0x0400339A RID: 13210
	private float _occlusionReleaseTime;

	// Token: 0x0400339B RID: 13211
	private double _startPlayingTime;

	// Token: 0x0400339C RID: 13212
	private float _pitch = 1f;

	// Token: 0x0400339D RID: 13213
	private float _balance = 1f;

	// Token: 0x0400339E RID: 13214
	private double _startFire;

	// Token: 0x0400339F RID: 13215
	private float _delay;

	// Token: 0x040033A0 RID: 13216
	private AudioMixerGroup _currentMixerGroup;

	// Token: 0x040033A1 RID: 13217
	private float _prevPitchMult;

	// Token: 0x040033A2 RID: 13218
	private Coroutine _releaseOcclusionCoroutine;

	// Token: 0x040033A3 RID: 13219
	private SoundBankWithSettings _aimingSoundsBank;

	// Token: 0x040033A4 RID: 13220
	private SoundBank _verticalMountSounds;

	// Token: 0x040033A5 RID: 13221
	private IEnumerator _mountCoroutine;
}
