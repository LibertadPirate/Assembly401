using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;

// Token: 0x0200072B RID: 1835
public class SonicBulletSoundPlayer : BulletSoundPlayer
{
	// Token: 0x06003CD6 RID: 15574 RVA: 0x0019FDC5 File Offset: 0x0019DFC5
	public void Awake()
	{
		GClass897.OnShoot += this.FireBullet;
	}

	// Token: 0x06003CD7 RID: 15575 RVA: 0x0019FDD8 File Offset: 0x0019DFD8
	public void OnDestroy()
	{
		GClass897.OnShoot -= this.FireBullet;
	}

	// Token: 0x06003CD8 RID: 15576 RVA: 0x00362DF4 File Offset: 0x00360FF4
	public void FireBullet(SonicBulletSoundPlayer.GClass898 sonicInfo)
	{
		if (sonicInfo.IsOccluded)
		{
			return;
		}
		if (sonicInfo.Ammo.InitialSpeed < this.float_0)
		{
			return;
		}
		Vector3 shotPosition = sonicInfo.ShotPosition;
		Vector3 end = shotPosition + sonicInfo.ShotDirection * 1000f;
		Vector3 lhs = GClass897.CalculateNormalFromPoint(shotPosition, end, sonicInfo.Camera.transform.position);
		if (lhs == Vector3.zero)
		{
			return;
		}
		float num = CameraClass.Instance.Distance(shotPosition);
		if (num < this._minDistance)
		{
			return;
		}
		int rollOff = this.method_1(sonicInfo, num);
		float magnitude = lhs.magnitude;
		float num2 = num * 0.125f;
		if (magnitude > num2)
		{
			return;
		}
		SonicBulletSoundPlayer.SonicType sonicType = sonicInfo.Ammo.SonicType;
		SonicBulletSoundPlayer.SonicAudio sonicAudio = this.method_0(sonicType);
		float time = magnitude / num2;
		float volume = this._soundCurve.Evaluate(time);
		SonicBulletSoundPlayer.Class522 @object = this.gclass944_0.GetObject();
		@object.Initialize(this.gclass944_0, shotPosition, sonicAudio.Clip, num, rollOff, volume);
		double dspTime = AudioSettings.dspTime;
		Singleton<BetterAudio>.Instance.AddToAudioSourceQueue(@object, dspTime + (double)sonicInfo.Delay);
	}

	// Token: 0x06003CD9 RID: 15577 RVA: 0x00362F0C File Offset: 0x0036110C
	public SonicBulletSoundPlayer.SonicAudio method_0(SonicBulletSoundPlayer.SonicType type)
	{
		SonicBulletSoundPlayer.Class523 @class = new SonicBulletSoundPlayer.Class523();
		@class.type = type;
		return this._sources.First(new Func<SonicBulletSoundPlayer.SonicAudio, bool>(@class.method_0));
	}

	// Token: 0x06003CDA RID: 15578 RVA: 0x00362F40 File Offset: 0x00361140
	public int method_1(SonicBulletSoundPlayer.GClass898 sonicInfo, float distance)
	{
		float t = distance / sonicInfo.Rolloff;
		return (int)Mathf.Lerp(2000f, sonicInfo.Rolloff, t);
	}

	// Token: 0x040031F7 RID: 12791
	private readonly float float_0 = 340.29f;

	// Token: 0x040031F8 RID: 12792
	[SerializeField]
	private List<SonicBulletSoundPlayer.SonicAudio> _sources;

	// Token: 0x040031F9 RID: 12793
	[SerializeField]
	private AnimationCurve _soundCurve;

	// Token: 0x040031FA RID: 12794
	[SerializeField]
	private float _minDistance = 1.5f;

	// Token: 0x040031FB RID: 12795
	private readonly GClass944<SonicBulletSoundPlayer.Class522> gclass944_0 = new GClass944<SonicBulletSoundPlayer.Class522>(5, 2);

	// Token: 0x02002483 RID: 9347
	public class Class522 : GClass952.GInterface48
	{
		// Token: 0x06011460 RID: 70752 RVA: 0x0023379C File Offset: 0x0023199C
		public void Initialize(GClass944<SonicBulletSoundPlayer.Class522> pool, Vector3 start, AudioClip clip, float distance, int rollOff, float volume)
		{
			this.Gclass944_0 = pool;
			this.Vector3_0 = start;
			this.AudioClip_0 = clip;
			this.Float_0 = distance;
			this.Int_0 = rollOff;
			this.Float_1 = volume;
		}

		// Token: 0x06011461 RID: 70753 RVA: 0x00657128 File Offset: 0x00655328
		public void Release()
		{
			Singleton<BetterAudio>.Instance.PlayAtPoint(this.Vector3_0, this.AudioClip_0, this.Float_0, BetterAudio.AudioSourceGroupType.Weaponry, this.Int_0, this.Float_1, EOcclusionTest.None, null, false);
			this.AudioClip_0 = null;
			this.Gclass944_0.PutObject(this);
		}

		// Token: 0x0400D835 RID: 55349
		[NonSerialized]
		public GClass944<SonicBulletSoundPlayer.Class522> Gclass944_0;

		// Token: 0x0400D836 RID: 55350
		[NonSerialized]
		public Vector3 Vector3_0;

		// Token: 0x0400D837 RID: 55351
		[NonSerialized]
		public AudioClip AudioClip_0;

		// Token: 0x0400D838 RID: 55352
		[NonSerialized]
		public float Float_0;

		// Token: 0x0400D839 RID: 55353
		[NonSerialized]
		public int Int_0;

		// Token: 0x0400D83A RID: 55354
		[NonSerialized]
		public float Float_1;
	}

	// Token: 0x02002484 RID: 9348
	public enum SonicType
	{
		// Token: 0x0400D83C RID: 55356
		Sonic9,
		// Token: 0x0400D83D RID: 55357
		Sonic545,
		// Token: 0x0400D83E RID: 55358
		Sonic762,
		// Token: 0x0400D83F RID: 55359
		SonicShotgun
	}

	// Token: 0x02002485 RID: 9349
	public class GClass898
	{
		// Token: 0x06011463 RID: 70755 RVA: 0x002337D3 File Offset: 0x002319D3
		public GClass898(AmmoItemClass ammo, Vector3 shotPosition, Vector3 shotDirection, Camera camera, float rolloff, float delay, bool isOccluded)
		{
			this.Ammo = ammo;
			this.ShotPosition = shotPosition;
			this.ShotDirection = shotDirection;
			this.Camera = camera;
			this.Rolloff = rolloff;
			this.Delay = delay;
			this.IsOccluded = isOccluded;
		}

		// Token: 0x0400D840 RID: 55360
		public AmmoItemClass Ammo;

		// Token: 0x0400D841 RID: 55361
		public Vector3 ShotPosition;

		// Token: 0x0400D842 RID: 55362
		public Vector3 ShotDirection;

		// Token: 0x0400D843 RID: 55363
		public Camera Camera;

		// Token: 0x0400D844 RID: 55364
		public float Rolloff;

		// Token: 0x0400D845 RID: 55365
		public float Delay;

		// Token: 0x0400D846 RID: 55366
		public bool IsOccluded;
	}

	// Token: 0x02002486 RID: 9350
	[Serializable]
	public class SonicAudio
	{
		// Token: 0x0400D847 RID: 55367
		public SonicBulletSoundPlayer.SonicType Type;

		// Token: 0x0400D848 RID: 55368
		public AudioClip Clip;
	}

	// Token: 0x02002487 RID: 9351
	[CompilerGenerated]
	public class Class523
	{
		// Token: 0x06011466 RID: 70758 RVA: 0x00233820 File Offset: 0x00231A20
		public bool method_0(SonicBulletSoundPlayer.SonicAudio x)
		{
			return x.Type == this.type;
		}

		// Token: 0x0400D849 RID: 55369
		public SonicBulletSoundPlayer.SonicType type;
	}
}
