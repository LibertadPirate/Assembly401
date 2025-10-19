using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.NextObservedPlayer;
using UnityEngine;

// Token: 0x0200075D RID: 1885
public class BaseSoundPlayer : MonoBehaviour, IActorEvents
{
	// Token: 0x170009CC RID: 2508
	// (get) Token: 0x06003E77 RID: 15991 RVA: 0x001A12F3 File Offset: 0x0019F4F3
	// (set) Token: 0x06003E78 RID: 15992 RVA: 0x001A12FB File Offset: 0x0019F4FB
	public virtual bool IsSilenced { get; set; }

	// Token: 0x170009CD RID: 2509
	// (get) Token: 0x06003E79 RID: 15993 RVA: 0x001A1304 File Offset: 0x0019F504
	public Vector3 WeaponPosition
	{
		get
		{
			if (!this.playersBridge.IsVisible)
			{
				return this.playersBridge.iPlayer.Position;
			}
			return this._weaponHierarchy.position;
		}
	}

	// Token: 0x170009CE RID: 2510
	// (get) Token: 0x06003E7A RID: 15994 RVA: 0x001A132F File Offset: 0x0019F52F
	public Transform WeaponTransform
	{
		get
		{
			if (!this.playersBridge.IsVisible)
			{
				return this.playersBridge.iPlayer.Transform.Original;
			}
			return this._weaponHierarchy.Original;
		}
	}

	// Token: 0x06003E7B RID: 15995 RVA: 0x001A135F File Offset: 0x0019F55F
	public void Init(IHandsController handsController, BifacialTransform weaponHierarchy, Player player)
	{
		this.playersBridge = new BaseSoundPlayer.PlayerBridge(player, handsController);
		this.Init(weaponHierarchy);
	}

	// Token: 0x06003E7C RID: 15996 RVA: 0x001A1375 File Offset: 0x0019F575
	public void Init(BifacialTransform weaponHierarchy, ObservedPlayerView player)
	{
		this.playersBridge = new BaseSoundPlayer.ObserverBridge(player);
		this.Init(weaponHierarchy);
	}

	// Token: 0x06003E7D RID: 15997 RVA: 0x00366938 File Offset: 0x00364B38
	public virtual void Init(BifacialTransform weaponHierarchy)
	{
		this._weaponHierarchy = weaponHierarchy;
		this._firearmsAnimator = this.playersBridge.FirearmsAnimator;
		this._firearmsAnimator.AddEventsConsumer(this);
		this.CompositeDisposable.AddDisposable(delegate()
		{
			this._firearmsAnimator.RemoveEventsConsumer(this);
		});
		this.PriorityCalculator = (this.playersBridge.UseSimplifiedSkeleton ? new GClass1180(192, 128, 96) : new GClass1180(64, 32, 0));
		this.ReleaseClipsSource();
	}

	// Token: 0x06003E7E RID: 15998 RVA: 0x003669B8 File Offset: 0x00364BB8
	public void SoundEventHandler(string soundName)
	{
		BaseSoundPlayer.SoundElement soundElement2 = this.AdditionalSounds.Find((BaseSoundPlayer.SoundElement soundElement) => soundElement.EventName == soundName || soundElement.EventName == "Snd" + soundName);
		if (soundElement2 != null)
		{
			this.PlayRandomClip(soundElement2);
		}
	}

	// Token: 0x06003E7F RID: 15999 RVA: 0x003669F4 File Offset: 0x00364BF4
	public void SoundAtPointEventHandler(string soundName)
	{
		BaseSoundPlayer.SoundElement soundElement = this.AdditionalSounds.Find((BaseSoundPlayer.SoundElement elem) => elem.EventName == soundName || elem.EventName == "Snd" + soundName);
		if (soundElement == null)
		{
			return;
		}
		if (soundElement.RandomSoundClip == null)
		{
			return;
		}
		this.PlayClip(soundElement.RandomSoundClip, soundElement.RollOff, soundElement.Volume);
	}

	// Token: 0x06003E80 RID: 16000 RVA: 0x00366A54 File Offset: 0x00364C54
	public void EventReceiver(string eventName)
	{
		BaseSoundPlayer.SoundElement soundElement3 = Array.Find<BaseSoundPlayer.SoundElement>(this.MainSounds, (BaseSoundPlayer.SoundElement soundElement) => soundElement.EventName == eventName);
		if (soundElement3 != null)
		{
			this.PlayRandomClip(soundElement3);
		}
		BaseSoundPlayer.SoundElement soundElement2 = this.AdditionalSounds.Find((BaseSoundPlayer.SoundElement soundElement) => soundElement.EventName == eventName);
		if (soundElement2 != null)
		{
			this.PlayRandomClip(soundElement2);
		}
	}

	// Token: 0x06003E81 RID: 16001 RVA: 0x001A138A File Offset: 0x0019F58A
	public void PlayRandomClip(BaseSoundPlayer.SoundElement soundElement)
	{
		if (soundElement == null)
		{
			return;
		}
		this.PlayClip(soundElement.RandomSoundClip, soundElement.RollOff, soundElement.Volume);
	}

	// Token: 0x06003E82 RID: 16002 RVA: 0x00366AB4 File Offset: 0x00364CB4
	public void PlayClip(AudioClip clip, int rolloff, float volume)
	{
		if (clip == null)
		{
			return;
		}
		bool stereo;
		float num = (stereo = this.playersBridge.PointOfView.IsFirstPerson()) ? 0f : CameraClass.Instance.SqrDistance(this.WeaponPosition);
		int num2 = rolloff * rolloff;
		if (num > (float)num2)
		{
			return;
		}
		int priority = this.PriorityCalculator.CalculatePriority(num, (float)num2);
		if (this._isClipSourceReleased)
		{
			this.SetupClipSource(clip);
		}
		this.PlayClipInternal(clip, rolloff, volume, priority, stereo);
	}

	// Token: 0x06003E83 RID: 16003 RVA: 0x00366B2C File Offset: 0x00364D2C
	public void PlayClipInternal(AudioClip clip, int rolloff, float volume, int priority, bool stereo)
	{
		if (!stereo && MonoBehaviourSingleton<SpatialAudioSystem>.Instantiated)
		{
			MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.playersBridge.iPlayer, this._clipsSource, false);
		}
		if (this._clipsSource.OcclusionVolumeFactor <= 0f)
		{
			return;
		}
		this._clipsSource.SetRolloff((float)rolloff);
		this._clipsSource.SetPriority(priority);
		this._clipsSource.Play(clip, null, 1f, volume, stereo, true);
		this._isClipSourceStartPlaying = true;
		this._clipSourceReleaseTime = Math.Max(AudioSettings.dspTime, this._clipSourceReleaseTime) + (double)clip.length + 1.0;
	}

	// Token: 0x06003E84 RID: 16004 RVA: 0x00366BD4 File Offset: 0x00364DD4
	public void SetupClipSource(AudioClip clip)
	{
		this._clipsSource = Singleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Weaponry, true, true);
		this._clipsSource.StartTrackingPosition(this.WeaponTransform, default(Vector3));
		this._isClipSourceReleased = false;
	}

	// Token: 0x06003E85 RID: 16005 RVA: 0x001A13A8 File Offset: 0x0019F5A8
	public virtual void Update()
	{
		if (this._isClipSourceStartPlaying && !this._isClipSourceReleased && this._clipsSource.PlayBackState == BetterSource.EPlayBackState.Stopped && AudioSettings.dspTime > this._clipSourceReleaseTime)
		{
			this.ReleaseClipsSource();
		}
	}

	// Token: 0x06003E86 RID: 16006 RVA: 0x00366C18 File Offset: 0x00364E18
	public virtual void OnDestroy()
	{
		this.CompositeDisposable.Dispose();
		this._firearmsAnimator = null;
		BaseSoundPlayer.IObserverToPlayerBridge observerToPlayerBridge = this.playersBridge;
		if (observerToPlayerBridge != null)
		{
			observerToPlayerBridge.Dispose();
		}
		this.playersBridge = null;
		if (this._clipsSource != null && this._clipsSource.source1 != null)
		{
			this.ReleaseClipsSource();
			return;
		}
		this._clipsSource = null;
		this._isClipSourceReleased = true;
		this._isClipSourceStartPlaying = false;
	}

	// Token: 0x06003E87 RID: 16007 RVA: 0x001A13DB File Offset: 0x0019F5DB
	public virtual void OnDisable()
	{
		this.ReleaseClipSourceDelayed();
	}

	// Token: 0x06003E88 RID: 16008 RVA: 0x00366C8C File Offset: 0x00364E8C
	public void ReleaseClipSourceDelayed()
	{
		if (!this._isClipSourceReleased && MonoBehaviourSingleton<BetterAudio>.Instantiated)
		{
			MonoBehaviourSingleton<BetterAudio>.Instance.AddToAudioSourceQueue(this._clipsSource, this._clipSourceReleaseTime);
			this._clipsSource.StopTrackingPosition();
			this._clipsSource = null;
			this._isClipSourceReleased = true;
			this._isClipSourceStartPlaying = false;
		}
	}

	// Token: 0x06003E89 RID: 16009 RVA: 0x001A13E3 File Offset: 0x0019F5E3
	public void ReleaseClipsSource()
	{
		if (this._isClipSourceReleased)
		{
			return;
		}
		this._clipsSource.Release();
		this._clipsSource = null;
		this._isClipSourceReleased = true;
		this._isClipSourceStartPlaying = false;
	}

	// Token: 0x06003E8A RID: 16010 RVA: 0x001A140E File Offset: 0x0019F60E
	public void OnUseProp(bool boolParam)
	{
		this.PlayRandomClip(boolParam ? this.playersBridge.PropIn : this.playersBridge.PropOut);
	}

	// Token: 0x06003E8B RID: 16011 RVA: 0x001A1431 File Offset: 0x0019F631
	public void OnAddAmmoInChamber()
	{
	}

	// Token: 0x06003E8C RID: 16012 RVA: 0x001A1433 File Offset: 0x0019F633
	public void OnAddAmmoInMag()
	{
	}

	// Token: 0x06003E8D RID: 16013 RVA: 0x001A1435 File Offset: 0x0019F635
	public void OnArm()
	{
	}

	// Token: 0x06003E8E RID: 16014 RVA: 0x001A1437 File Offset: 0x0019F637
	public void OnCook()
	{
	}

	// Token: 0x06003E8F RID: 16015 RVA: 0x001A1439 File Offset: 0x0019F639
	public void OnDelAmmoChamber()
	{
	}

	// Token: 0x06003E90 RID: 16016 RVA: 0x001A143B File Offset: 0x0019F63B
	public void OnDelAmmoFromMag()
	{
	}

	// Token: 0x06003E91 RID: 16017 RVA: 0x001A143D File Offset: 0x0019F63D
	public void OnDisarm()
	{
	}

	// Token: 0x06003E92 RID: 16018 RVA: 0x001A143F File Offset: 0x0019F63F
	public void OnFireEnd()
	{
	}

	// Token: 0x06003E93 RID: 16019 RVA: 0x001A1441 File Offset: 0x0019F641
	public void OnFiringBullet()
	{
	}

	// Token: 0x06003E94 RID: 16020 RVA: 0x001A1443 File Offset: 0x0019F643
	public void OnFoldOff()
	{
	}

	// Token: 0x06003E95 RID: 16021 RVA: 0x001A1445 File Offset: 0x0019F645
	public void OnFoldOn()
	{
	}

	// Token: 0x06003E96 RID: 16022 RVA: 0x001A1447 File Offset: 0x0019F647
	public void OnIdleStart()
	{
	}

	// Token: 0x06003E97 RID: 16023 RVA: 0x001A1449 File Offset: 0x0019F649
	public void OnMalfunctionOff()
	{
	}

	// Token: 0x06003E98 RID: 16024 RVA: 0x001A144B File Offset: 0x0019F64B
	public void OnMagHide()
	{
	}

	// Token: 0x06003E99 RID: 16025 RVA: 0x001A144D File Offset: 0x0019F64D
	public void OnMagIn()
	{
	}

	// Token: 0x06003E9A RID: 16026 RVA: 0x001A144F File Offset: 0x0019F64F
	public void OnMagOut()
	{
	}

	// Token: 0x06003E9B RID: 16027 RVA: 0x001A1451 File Offset: 0x0019F651
	public void OnMagShow()
	{
	}

	// Token: 0x06003E9C RID: 16028 RVA: 0x001A1453 File Offset: 0x0019F653
	public void OnMessageName()
	{
	}

	// Token: 0x06003E9D RID: 16029 RVA: 0x001A1455 File Offset: 0x0019F655
	public void OnModChanged()
	{
	}

	// Token: 0x06003E9E RID: 16030 RVA: 0x001A1457 File Offset: 0x0019F657
	public void OnOffBoltCatch()
	{
	}

	// Token: 0x06003E9F RID: 16031 RVA: 0x001A1459 File Offset: 0x0019F659
	public void OnOnBoltCatch()
	{
	}

	// Token: 0x06003EA0 RID: 16032 RVA: 0x001A145B File Offset: 0x0019F65B
	public void OnPutMagToRig()
	{
	}

	// Token: 0x06003EA1 RID: 16033 RVA: 0x001A145D File Offset: 0x0019F65D
	public void OnRemoveShell()
	{
	}

	// Token: 0x06003EA2 RID: 16034 RVA: 0x001A145F File Offset: 0x0019F65F
	public void OnReplaceSecondMag()
	{
	}

	// Token: 0x06003EA3 RID: 16035 RVA: 0x001A1461 File Offset: 0x0019F661
	public void OnShellEject()
	{
	}

	// Token: 0x06003EA4 RID: 16036 RVA: 0x001A1463 File Offset: 0x0019F663
	public void OnShowAmmo(bool BoolParam)
	{
	}

	// Token: 0x06003EA5 RID: 16037 RVA: 0x001A1465 File Offset: 0x0019F665
	public void OnSliderOut()
	{
	}

	// Token: 0x06003EA6 RID: 16038 RVA: 0x001A1467 File Offset: 0x0019F667
	public void OnSound(string StringParam)
	{
		this.SoundEventHandler(StringParam);
	}

	// Token: 0x06003EA7 RID: 16039 RVA: 0x001A1470 File Offset: 0x0019F670
	public void OnSoundAtPoint(string StringParam)
	{
		this.SoundAtPointEventHandler(StringParam);
	}

	// Token: 0x06003EA8 RID: 16040 RVA: 0x001A1479 File Offset: 0x0019F679
	public void OnStartUtilityOperation()
	{
	}

	// Token: 0x06003EA9 RID: 16041 RVA: 0x001A147B File Offset: 0x0019F67B
	public void OnThirdAction(int IntParam)
	{
	}

	// Token: 0x06003EAA RID: 16042 RVA: 0x001A147D File Offset: 0x0019F67D
	public void OnUseSecondMagForReload()
	{
	}

	// Token: 0x06003EAB RID: 16043 RVA: 0x001A147F File Offset: 0x0019F67F
	public void OnWeapIn()
	{
	}

	// Token: 0x06003EAC RID: 16044 RVA: 0x001A1481 File Offset: 0x0019F681
	public void OnWeapOut()
	{
	}

	// Token: 0x06003EAD RID: 16045 RVA: 0x001A1483 File Offset: 0x0019F683
	public void OnBackpackDrop()
	{
	}

	// Token: 0x06003EAE RID: 16046 RVA: 0x001A1485 File Offset: 0x0019F685
	public void OnComboPlanning()
	{
	}

	// Token: 0x06003EAF RID: 16047 RVA: 0x001A1487 File Offset: 0x0019F687
	public void OnLauncherAppeared()
	{
	}

	// Token: 0x06003EB0 RID: 16048 RVA: 0x001A1489 File Offset: 0x0019F689
	public void OnLauncherDisappeared()
	{
	}

	// Token: 0x06003EB1 RID: 16049 RVA: 0x001A148B File Offset: 0x0019F68B
	public void OnShowMag()
	{
	}

	// Token: 0x06003EB2 RID: 16050 RVA: 0x001A148D File Offset: 0x0019F68D
	public void OnCurrentAnimStateEnded()
	{
	}

	// Token: 0x06003EB3 RID: 16051 RVA: 0x001A148F File Offset: 0x0019F68F
	public void OnSetActiveObject(int objectID)
	{
	}

	// Token: 0x06003EB4 RID: 16052 RVA: 0x001A1491 File Offset: 0x0019F691
	public void OnDeactivateObject(int objectID)
	{
	}

	// Token: 0x06003EB5 RID: 16053 RVA: 0x001A1493 File Offset: 0x0019F693
	public void ReloadTest()
	{
	}

	// Token: 0x06003EB6 RID: 16054 RVA: 0x001A1495 File Offset: 0x0019F695
	public void BipodOpen()
	{
	}

	// Token: 0x06003EB7 RID: 16055 RVA: 0x001A1497 File Offset: 0x0019F697
	public void BipodClose()
	{
	}

	// Token: 0x06003EB8 RID: 16056 RVA: 0x001A1499 File Offset: 0x0019F699
	public void OutUse()
	{
	}

	// Token: 0x06003EB9 RID: 16057 RVA: 0x001A149B File Offset: 0x0019F69B
	public void AimReady()
	{
	}

	// Token: 0x06003EBA RID: 16058 RVA: 0x001A149D File Offset: 0x0019F69D
	public void IdleReady()
	{
	}

	// Token: 0x06003EBB RID: 16059 RVA: 0x001A149F File Offset: 0x0019F69F
	public void DropWeapon()
	{
	}

	// Token: 0x040032DB RID: 13019
	private const double CLIP_SOURCE_RELEASE_DELAY = 1.0;

	// Token: 0x040032DC RID: 13020
	protected BaseSoundPlayer.IObserverToPlayerBridge playersBridge;

	// Token: 0x040032DD RID: 13021
	private BetterSource _clipsSource;

	// Token: 0x040032DE RID: 13022
	protected BifacialTransform _weaponHierarchy;

	// Token: 0x040032DF RID: 13023
	private bool _isClipSourceReleased = true;

	// Token: 0x040032E0 RID: 13024
	private bool _isClipSourceStartPlaying;

	// Token: 0x040032E1 RID: 13025
	private double _clipSourceReleaseTime;

	// Token: 0x040032E2 RID: 13026
	protected GClass1180 PriorityCalculator;

	// Token: 0x040032E3 RID: 13027
	[SerializeField]
	public List<BaseSoundPlayer.SoundElement> AdditionalSounds = new List<BaseSoundPlayer.SoundElement>();

	// Token: 0x040032E4 RID: 13028
	[SerializeField]
	public BaseSoundPlayer.SoundElement[] MainSounds = new BaseSoundPlayer.SoundElement[]
	{
		new BaseSoundPlayer.SoundElement
		{
			EventName = "ShellEject"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "AddAmmoInChamber"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "OnBoltCatch"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "OffBoltCatch"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "SetFiremode1"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "SetFiremode0"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "MagOut"
		},
		new BaseSoundPlayer.SoundElement
		{
			EventName = "MagIn"
		}
	};

	// Token: 0x040032E5 RID: 13029
	protected readonly CompositeDisposableClass CompositeDisposable = new CompositeDisposableClass();

	// Token: 0x040032E6 RID: 13030
	private FirearmsAnimator _firearmsAnimator;

	// Token: 0x0200249E RID: 9374
	[Serializable]
	public class SoundElement
	{
		// Token: 0x17002D5B RID: 11611
		// (get) Token: 0x060114B2 RID: 70834 RVA: 0x00233B73 File Offset: 0x00231D73
		public AudioClip RandomSoundClip
		{
			get
			{
				if (this.SoundClips != null && this.SoundClips.Length != 0)
				{
					return this.SoundClips[UnityEngine.Random.Range(0, this.SoundClips.Length)];
				}
				return null;
			}
		}

		// Token: 0x0400D8AE RID: 55470
		public string EventName = "";

		// Token: 0x0400D8AF RID: 55471
		public int RollOff = 30;

		// Token: 0x0400D8B0 RID: 55472
		public float Volume = 1f;

		// Token: 0x0400D8B1 RID: 55473
		public AudioClip[] SoundClips;
	}

	// Token: 0x0200249F RID: 9375
	public interface IObserverToPlayerBridge : IDisposable
	{
		// Token: 0x17002D5C RID: 11612
		// (get) Token: 0x060114B4 RID: 70836
		IPlayer iPlayer { get; }

		// Token: 0x17002D5D RID: 11613
		// (get) Token: 0x060114B5 RID: 70837
		EPointOfView PointOfView { get; }

		// Token: 0x17002D5E RID: 11614
		// (get) Token: 0x060114B6 RID: 70838
		BaseSoundPlayer.SoundElement PropIn { get; }

		// Token: 0x17002D5F RID: 11615
		// (get) Token: 0x060114B7 RID: 70839
		BaseSoundPlayer.SoundElement PropOut { get; }

		// Token: 0x1400047F RID: 1151
		// (add) Token: 0x060114B8 RID: 70840
		// (remove) Token: 0x060114B9 RID: 70841
		event Action BreakLoop;

		// Token: 0x17002D60 RID: 11616
		// (get) Token: 0x060114BA RID: 70842
		EnvironmentType Environment { get; }

		// Token: 0x17002D61 RID: 11617
		// (get) Token: 0x060114BB RID: 70843
		bool isWeaponTriggerPressed { get; }

		// Token: 0x17002D62 RID: 11618
		// (get) Token: 0x060114BC RID: 70844
		FirearmsAnimator FirearmsAnimator { get; }

		// Token: 0x17002D63 RID: 11619
		// (get) Token: 0x060114BD RID: 70845
		IWeapon Weapon { get; }

		// Token: 0x17002D64 RID: 11620
		// (get) Token: 0x060114BE RID: 70846
		float VolumeMultByWeaponErgonomic { get; }

		// Token: 0x17002D65 RID: 11621
		// (get) Token: 0x060114BF RID: 70847
		GClass2582 MovementContextAdapter { get; }

		// Token: 0x17002D66 RID: 11622
		// (get) Token: 0x060114C0 RID: 70848
		bool UseSimplifiedSkeleton { get; }

		// Token: 0x17002D67 RID: 11623
		// (get) Token: 0x060114C1 RID: 70849
		bool IsVisible { get; }
	}

	// Token: 0x020024A0 RID: 9376
	public class ObserverBridge : BaseSoundPlayer.IObserverToPlayerBridge, IDisposable
	{
		// Token: 0x17002D68 RID: 11624
		// (get) Token: 0x060114C2 RID: 70850 RVA: 0x00233BC3 File Offset: 0x00231DC3
		public IPlayer iPlayer
		{
			get
			{
				return this.ObservedPlayer;
			}
		}

		// Token: 0x17002D69 RID: 11625
		// (get) Token: 0x060114C3 RID: 70851 RVA: 0x00233BCB File Offset: 0x00231DCB
		public EPointOfView PointOfView
		{
			get
			{
				return EPointOfView.ThirdPerson;
			}
		}

		// Token: 0x17002D6A RID: 11626
		// (get) Token: 0x060114C4 RID: 70852 RVA: 0x00233BCE File Offset: 0x00231DCE
		public BaseSoundPlayer.SoundElement PropIn
		{
			get
			{
				return this.ObservedPlayer.ObservedPlayerController.AudioController.PropIn;
			}
		}

		// Token: 0x17002D6B RID: 11627
		// (get) Token: 0x060114C5 RID: 70853 RVA: 0x00233BE5 File Offset: 0x00231DE5
		public BaseSoundPlayer.SoundElement PropOut
		{
			get
			{
				return this.ObservedPlayer.ObservedPlayerController.AudioController.PropOut;
			}
		}

		// Token: 0x14000480 RID: 1152
		// (add) Token: 0x060114C6 RID: 70854 RVA: 0x00658024 File Offset: 0x00656224
		// (remove) Token: 0x060114C7 RID: 70855 RVA: 0x0065805C File Offset: 0x0065625C
		public event Action BreakLoop;

		// Token: 0x17002D6C RID: 11628
		// (get) Token: 0x060114C8 RID: 70856 RVA: 0x00233BFC File Offset: 0x00231DFC
		public EnvironmentType Environment
		{
			get
			{
				return this.ObservedPlayer.ObservedPlayerController.AudioController.Environment;
			}
		}

		// Token: 0x17002D6D RID: 11629
		// (get) Token: 0x060114C9 RID: 70857 RVA: 0x00233C13 File Offset: 0x00231E13
		public bool isWeaponTriggerPressed
		{
			get
			{
				return this.ObservedPlayer.ObservedPlayerController.HandsController.IsWeaponTriggerPressing;
			}
		}

		// Token: 0x17002D6E RID: 11630
		// (get) Token: 0x060114CA RID: 70858 RVA: 0x00233C2A File Offset: 0x00231E2A
		public FirearmsAnimator FirearmsAnimator
		{
			get
			{
				return this.ObservedPlayer.FirearmsAnimator;
			}
		}

		// Token: 0x17002D6F RID: 11631
		// (get) Token: 0x060114CB RID: 70859 RVA: 0x00233C37 File Offset: 0x00231E37
		public IWeapon Weapon { get; }

		// Token: 0x17002D70 RID: 11632
		// (get) Token: 0x060114CC RID: 70860 RVA: 0x00233C3F File Offset: 0x00231E3F
		public float VolumeMultByWeaponErgonomic
		{
			get
			{
				return this.ObservedPlayer.ObservedPlayerController.AudioController.CalculateAimingVolume();
			}
		}

		// Token: 0x17002D71 RID: 11633
		// (get) Token: 0x060114CD RID: 70861 RVA: 0x00233C56 File Offset: 0x00231E56
		public GClass2582 MovementContextAdapter { get; }

		// Token: 0x17002D72 RID: 11634
		// (get) Token: 0x060114CE RID: 70862 RVA: 0x00233C5E File Offset: 0x00231E5E
		public bool UseSimplifiedSkeleton
		{
			get
			{
				return this.ObservedPlayer.UsedSimplifiedSkeleton;
			}
		}

		// Token: 0x17002D73 RID: 11635
		// (get) Token: 0x060114CF RID: 70863 RVA: 0x00233C6B File Offset: 0x00231E6B
		public bool IsVisible
		{
			get
			{
				return this.ObservedPlayer.IsVisible;
			}
		}

		// Token: 0x060114D0 RID: 70864 RVA: 0x00658094 File Offset: 0x00656294
		public ObserverBridge(ObservedPlayerView player)
		{
			this.ObservedPlayer = player;
			this.BreakLoop = null;
			this.HandsController = this.ObservedPlayer.ObservedPlayerController.HandsController;
			this.HandsController.BreakLoop += this.CallBreakLoop;
			this.Weapon = this.HandsController.Weapon;
			GClass2981 stateContext = player.ObservedPlayerController.StateContext;
			this.MovementContextAdapter = new GClass2584(stateContext);
		}

		// Token: 0x060114D1 RID: 70865 RVA: 0x00233C78 File Offset: 0x00231E78
		public void CallBreakLoop()
		{
			Action breakLoop = this.BreakLoop;
			if (breakLoop == null)
			{
				return;
			}
			breakLoop();
		}

		// Token: 0x060114D2 RID: 70866 RVA: 0x00233C8A File Offset: 0x00231E8A
		public void Dispose()
		{
			GClass2582 movementContextAdapter = this.MovementContextAdapter;
			if (movementContextAdapter != null)
			{
				movementContextAdapter.Dispose();
			}
			if (this.HandsController != null)
			{
				this.HandsController.BreakLoop -= this.CallBreakLoop;
			}
			this.BreakLoop = null;
		}

		// Token: 0x0400D8B5 RID: 55477
		[NonSerialized]
		public ObservedPlayerView ObservedPlayer;

		// Token: 0x0400D8B6 RID: 55478
		[NonSerialized]
		public HandsControllerClass HandsController;
	}

	// Token: 0x020024A1 RID: 9377
	public class PlayerBridge : BaseSoundPlayer.IObserverToPlayerBridge, IDisposable
	{
		// Token: 0x17002D74 RID: 11636
		// (get) Token: 0x060114D3 RID: 70867 RVA: 0x00233CC3 File Offset: 0x00231EC3
		public IPlayer iPlayer
		{
			get
			{
				return this.Player;
			}
		}

		// Token: 0x17002D75 RID: 11637
		// (get) Token: 0x060114D4 RID: 70868 RVA: 0x00233CCB File Offset: 0x00231ECB
		public EPointOfView PointOfView
		{
			get
			{
				return this.Player.PointOfView;
			}
		}

		// Token: 0x17002D76 RID: 11638
		// (get) Token: 0x060114D5 RID: 70869 RVA: 0x00233CD8 File Offset: 0x00231ED8
		public BaseSoundPlayer.SoundElement PropIn
		{
			get
			{
				return this.Player.PropIn;
			}
		}

		// Token: 0x17002D77 RID: 11639
		// (get) Token: 0x060114D6 RID: 70870 RVA: 0x00233CE5 File Offset: 0x00231EE5
		public BaseSoundPlayer.SoundElement PropOut
		{
			get
			{
				return this.Player.PropOut;
			}
		}

		// Token: 0x14000481 RID: 1153
		// (add) Token: 0x060114D7 RID: 70871 RVA: 0x0065810C File Offset: 0x0065630C
		// (remove) Token: 0x060114D8 RID: 70872 RVA: 0x00658144 File Offset: 0x00656344
		public event Action BreakLoop;

		// Token: 0x17002D78 RID: 11640
		// (get) Token: 0x060114D9 RID: 70873 RVA: 0x00233CF2 File Offset: 0x00231EF2
		public EnvironmentType Environment
		{
			get
			{
				return this.Player.Environment;
			}
		}

		// Token: 0x17002D79 RID: 11641
		// (get) Token: 0x060114DA RID: 70874 RVA: 0x00233CFF File Offset: 0x00231EFF
		public bool isWeaponTriggerPressed
		{
			get
			{
				return this.Firearm.IsTriggerPressed;
			}
		}

		// Token: 0x17002D7A RID: 11642
		// (get) Token: 0x060114DB RID: 70875 RVA: 0x00233D0C File Offset: 0x00231F0C
		public FirearmsAnimator FirearmsAnimator
		{
			get
			{
				return this.HandsController.FirearmsAnimator;
			}
		}

		// Token: 0x17002D7B RID: 11643
		// (get) Token: 0x060114DC RID: 70876 RVA: 0x00233D19 File Offset: 0x00231F19
		public IWeapon Weapon { get; }

		// Token: 0x17002D7C RID: 11644
		// (get) Token: 0x060114DD RID: 70877 RVA: 0x00233D21 File Offset: 0x00231F21
		public float VolumeMultByWeaponErgonomic
		{
			get
			{
				return this.Firearm.CalculateAimingSoundVolume();
			}
		}

		// Token: 0x17002D7D RID: 11645
		// (get) Token: 0x060114DE RID: 70878 RVA: 0x00233D2E File Offset: 0x00231F2E
		public GClass2582 MovementContextAdapter { get; }

		// Token: 0x17002D7E RID: 11646
		// (get) Token: 0x060114DF RID: 70879 RVA: 0x00233D36 File Offset: 0x00231F36
		public bool UseSimplifiedSkeleton
		{
			get
			{
				return this.Player.UsedSimplifiedSkeleton;
			}
		}

		// Token: 0x17002D7F RID: 11647
		// (get) Token: 0x060114E0 RID: 70880 RVA: 0x00233D43 File Offset: 0x00231F43
		public bool IsVisible
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060114E1 RID: 70881 RVA: 0x0065817C File Offset: 0x0065637C
		public PlayerBridge(Player player, IHandsController handsController)
		{
			this.Player = player;
			this.HandsController = handsController;
			this.BreakLoop = null;
			this.Firearm = null;
			Player.FirearmController firearmController = this.HandsController as Player.FirearmController;
			if (firearmController != null)
			{
				this.Weapon = firearmController.Weapon;
				this.Firearm = firearmController;
				this.Firearm.BreakLoop += this.CallBreakLoop;
			}
			this.MovementContextAdapter = new GClass2583(player.MovementContext);
		}

		// Token: 0x060114E2 RID: 70882 RVA: 0x00233D46 File Offset: 0x00231F46
		public void CallBreakLoop()
		{
			Action breakLoop = this.BreakLoop;
			if (breakLoop == null)
			{
				return;
			}
			breakLoop();
		}

		// Token: 0x060114E3 RID: 70883 RVA: 0x00233D58 File Offset: 0x00231F58
		public void Dispose()
		{
			GClass2582 movementContextAdapter = this.MovementContextAdapter;
			if (movementContextAdapter != null)
			{
				movementContextAdapter.Dispose();
			}
			if (this.Firearm != null)
			{
				this.Firearm.BreakLoop -= this.CallBreakLoop;
			}
			this.BreakLoop = null;
		}

		// Token: 0x0400D8BA RID: 55482
		[NonSerialized]
		public Player Player;

		// Token: 0x0400D8BB RID: 55483
		[NonSerialized]
		public IHandsController HandsController;

		// Token: 0x0400D8BC RID: 55484
		[NonSerialized]
		public Player.FirearmController Firearm;
	}

	// Token: 0x020024A2 RID: 9378
	[CompilerGenerated]
	public class Class540
	{
		// Token: 0x060114E5 RID: 70885 RVA: 0x00233D9F File Offset: 0x00231F9F
		public bool <SoundEventHandler>b__0(BaseSoundPlayer.SoundElement soundElement)
		{
			return soundElement.EventName == this.soundName || soundElement.EventName == "Snd" + this.soundName;
		}

		// Token: 0x0400D8BD RID: 55485
		public string soundName;
	}

	// Token: 0x020024A3 RID: 9379
	[CompilerGenerated]
	public class Class541
	{
		// Token: 0x060114E7 RID: 70887 RVA: 0x00233DD9 File Offset: 0x00231FD9
		public bool <SoundAtPointEventHandler>b__0(BaseSoundPlayer.SoundElement elem)
		{
			return elem.EventName == this.soundName || elem.EventName == "Snd" + this.soundName;
		}

		// Token: 0x0400D8BE RID: 55486
		public string soundName;
	}

	// Token: 0x020024A4 RID: 9380
	[CompilerGenerated]
	public class Class542
	{
		// Token: 0x060114E9 RID: 70889 RVA: 0x00233E13 File Offset: 0x00232013
		public bool <EventReceiver>b__0(BaseSoundPlayer.SoundElement soundElement)
		{
			return soundElement.EventName == this.eventName;
		}

		// Token: 0x060114EA RID: 70890 RVA: 0x00233E26 File Offset: 0x00232026
		public bool <EventReceiver>b__1(BaseSoundPlayer.SoundElement soundElement)
		{
			return soundElement.EventName == this.eventName;
		}

		// Token: 0x0400D8BF RID: 55487
		public string eventName;
	}
}
