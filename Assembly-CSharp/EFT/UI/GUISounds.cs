using System;
using System.Collections;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using DG.Tweening;
using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.Audio;

namespace EFT.UI
{
	// Token: 0x02001DFA RID: 7674
	public class GUISounds : MonoBehaviour
	{
		// Token: 0x17002832 RID: 10290
		// (get) Token: 0x0600EB20 RID: 60192 RVA: 0x00215288 File Offset: 0x00213488
		// (set) Token: 0x0600EB21 RID: 60193 RVA: 0x00215290 File Offset: 0x00213490
		public AudioMixer MasterMixer { get; set; }

		// Token: 0x17002833 RID: 10291
		// (get) Token: 0x0600EB22 RID: 60194 RVA: 0x00215299 File Offset: 0x00213499
		// (set) Token: 0x0600EB23 RID: 60195 RVA: 0x002152A1 File Offset: 0x002134A1
		public bool BackgroundMusicActive { get; set; }

		// Token: 0x17002834 RID: 10292
		// (get) Token: 0x0600EB24 RID: 60196 RVA: 0x002152AA File Offset: 0x002134AA
		// (set) Token: 0x0600EB25 RID: 60197 RVA: 0x002152B2 File Offset: 0x002134B2
		public bool HideoutSoundActive { get; set; }

		// Token: 0x0600EB26 RID: 60198 RVA: 0x005BCA14 File Offset: 0x005BAC14
		public Task method_0(AudioSource audioSource)
		{
			GUISounds.Struct1044 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.guisounds_0 = this;
			@struct.audioSource = audioSource;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GUISounds.Struct1044>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EB27 RID: 60199 RVA: 0x005BCA60 File Offset: 0x005BAC60
		public void method_1()
		{
			GClass1857.WaitForAllBundles(Singleton<IEasyAssets>.Instance.Retain(new string[]
			{
				"assets/content/audio/itemsounds/itemsounds.bundle"
			}, null, default(CancellationToken)), new Action(this.method_14), default(CancellationToken), null);
		}

		// Token: 0x0600EB28 RID: 60200 RVA: 0x005BCAAC File Offset: 0x005BACAC
		public void PlayKarmaSound(bool isPositive)
		{
			AudioClip audioClip = isPositive ? this.uisoundsWrapper_0._karmaPositiveSound : this.uisoundsWrapper_0._karmaNegativeSound;
			if (audioClip == null)
			{
				return;
			}
			this.PlaySound(audioClip, false, false, 1f);
		}

		// Token: 0x0600EB29 RID: 60201 RVA: 0x005BCAF0 File Offset: 0x005BACF0
		public void PlaySound(AudioClip clip, bool single = false, bool commonUiSound = false, float volume = 1f)
		{
			AudioMixerGroup outputAudioMixerGroup = this.audioMixerGroup_0;
			if (commonUiSound)
			{
				outputAudioMixerGroup = this.method_12();
				volume = this.method_13();
			}
			if (single)
			{
				this.audioSource_4.Stop();
				this.audioSource_4.outputAudioMixerGroup = outputAudioMixerGroup;
				this.audioSource_4.PlayOneShot(clip, volume);
				return;
			}
			if (commonUiSound)
			{
				this.audioSource_1.outputAudioMixerGroup = outputAudioMixerGroup;
				this.audioSource_1.PlayOneShot(clip, volume);
				return;
			}
			this.audioSource_0.outputAudioMixerGroup = this.audioMixerGroup_0;
			this.audioSource_0.PlayOneShot(clip);
		}

		// Token: 0x0600EB2A RID: 60202 RVA: 0x005BCB7C File Offset: 0x005BAD7C
		public Task ForcePlaySound(AudioClip clip)
		{
			GUISounds.Struct1043 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.guisounds_0 = this;
			@struct.clip = clip;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GUISounds.Struct1043>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EB2B RID: 60203 RVA: 0x005BCBC8 File Offset: 0x005BADC8
		public void PlayItemSound(string soundGroup, EInventorySoundType soundType, bool single = false)
		{
			AudioClip itemClip = this.GetItemClip(soundGroup, soundType);
			if (itemClip == null)
			{
				Debug.LogWarning("Could not find sound: " + soundGroup + "_" + soundType.ToString());
				return;
			}
			this.PlaySound(itemClip, single, true, 1f);
		}

		// Token: 0x0600EB2C RID: 60204 RVA: 0x005BCC18 File Offset: 0x005BAE18
		public bool PlayItemSound(EModClass itemClass)
		{
			EUISoundType soundType;
			switch (itemClass)
			{
			case EModClass.None:
				return false;
			case EModClass.Master:
				soundType = EUISoundType.MenuInstallModVital;
				goto IL_2B;
			case EModClass.Gear:
				soundType = EUISoundType.MenuInstallModGear;
				goto IL_2B;
			}
			soundType = EUISoundType.MenuInstallModFunc;
			IL_2B:
			this.PlayUISound(soundType);
			return true;
		}

		// Token: 0x0600EB2D RID: 60205 RVA: 0x005BCC58 File Offset: 0x005BAE58
		public void method_2(ExitStatus exitStatus)
		{
			this.PlayEndGameSound((exitStatus == ExitStatus.Killed || exitStatus == ExitStatus.MissingInAction || exitStatus == ExitStatus.Left) ? EEndGameSoundType.ArenaLose : EEndGameSoundType.ArenaWin);
		}

		// Token: 0x0600EB2E RID: 60206 RVA: 0x005BCC84 File Offset: 0x005BAE84
		public void method_3()
		{
			int num;
			do
			{
				num = UnityEngine.Random.Range(0, this.audioClip_0.Length);
			}
			while (this.int_0 == num);
			this.int_0 = num;
			AudioClip audioClip = this.audioClip_0[this.int_0];
			this.method_7();
			this.audioSource_3.clip = audioClip;
			this.audioSource_3.Play();
			this.coroutine_0 = StaticManager.Instance.WaitSeconds(audioClip.length, new Action(this.method_3));
		}

		// Token: 0x0600EB2F RID: 60207 RVA: 0x005BCD00 File Offset: 0x005BAF00
		public void method_4(float delay = 1f, Action callback = null)
		{
			GUISounds.Class2844 @class = new GUISounds.Class2844();
			@class.guisounds_0 = this;
			@class.callback = callback;
			this.StopBehaviourTimer(ref this.ienumerator_0);
			this.ienumerator_0 = this.StartBehaviourTimer(delay, new Action(@class.method_0));
		}

		// Token: 0x0600EB30 RID: 60208 RVA: 0x002152BB File Offset: 0x002134BB
		public void method_5()
		{
			if (!this.audioSource_3.isPlaying && !(this.audioSource_3.clip == null))
			{
				this.audioSource_3.Play();
				return;
			}
		}

		// Token: 0x0600EB31 RID: 60209 RVA: 0x002152E9 File Offset: 0x002134E9
		public void method_6()
		{
			if (!this.audioSource_3.isPlaying)
			{
				return;
			}
			this.audioSource_3.Pause();
		}

		// Token: 0x0600EB32 RID: 60210 RVA: 0x00215304 File Offset: 0x00213504
		public void method_7()
		{
			this.BackgroundMusicActive = false;
			this.method_8();
			this.audioSource_3.Stop();
			this.audioSource_3.clip = null;
		}

		// Token: 0x0600EB33 RID: 60211 RVA: 0x005BCD48 File Offset: 0x005BAF48
		public void StopMenuBackgroundMusicWithDelay(float transitionTime = 1f, Action callback = null)
		{
			GUISounds.Class2845 @class = new GUISounds.Class2845();
			@class.guisounds_0 = this;
			@class.callback = callback;
			this.method_8();
			this.coroutine_0 = StaticManager.Instance.WaitSeconds(transitionTime, new Action(@class.method_0));
		}

		// Token: 0x0600EB34 RID: 60212 RVA: 0x0021532A File Offset: 0x0021352A
		public void method_8()
		{
			if (this.coroutine_0 == null)
			{
				return;
			}
			StaticManager.Instance.StopCoroutine(this.coroutine_0);
			this.coroutine_0 = null;
		}

		// Token: 0x0600EB35 RID: 60213 RVA: 0x0021534C File Offset: 0x0021354C
		public void method_9(bool isActive)
		{
			this.BackgroundMusicActive = isActive;
			this.audioSource_3.DOFade((float)(isActive ? 1 : 0), 2f);
		}

		// Token: 0x0600EB36 RID: 60214 RVA: 0x005BCD8C File Offset: 0x005BAF8C
		public Task method_10(bool isActive, CancellationToken token)
		{
			GUISounds.Struct1042 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.guisounds_0 = this;
			@struct.isActive = isActive;
			@struct.token = token;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<GUISounds.Struct1042>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600EB37 RID: 60215 RVA: 0x005BCDE0 File Offset: 0x005BAFE0
		public void method_11(bool active)
		{
			this.HideoutSoundActive = active;
			int num = (!active) ? -80 : Singleton<SharedGameSettingsClass>.Instance.Sound.Settings.HideoutVolumeValue;
			int num2 = (!active) ? -80 : 0;
			this.MasterMixer.DOKill(false);
			this.MasterMixer.DOSetFloat("InGame", (float)num2, 1f);
			this.MasterMixer.DOKill(true);
			this.MasterMixer.DOSetFloat("HideoutVolume", (float)num, 1f);
		}

		// Token: 0x0600EB38 RID: 60216 RVA: 0x005BCE64 File Offset: 0x005BB064
		public void SetHideoutLowPassFilter(bool active, float transitionDuration = 1f, bool forced = false)
		{
			float endValue = active ? 22000f : 0f;
			this.MasterMixer.DOKill(!forced);
			this.MasterMixer.DOSetFloat("HideoutLowPass", endValue, transitionDuration);
		}

		// Token: 0x0600EB39 RID: 60217 RVA: 0x0021536E File Offset: 0x0021356E
		[CanBeNull]
		public AudioClip GetItemClip(string soundGroup, EInventorySoundType soundType)
		{
			if (!(this.itemSounds_0 == null))
			{
				return this.itemSounds_0.GetClip(soundGroup, soundType);
			}
			return null;
		}

		// Token: 0x0600EB3A RID: 60218 RVA: 0x005BCEA4 File Offset: 0x005BB0A4
		[CanBeNull]
		public AudioClip GetLootingClip(string fileName)
		{
			GUISounds.Class2846 @class = new GUISounds.Class2846();
			@class.fileName = fileName;
			if (!(this.itemSounds_0 == null))
			{
				return this.itemSounds_0.LootingClips.FirstOrDefault(new Func<AudioClip, bool>(@class.method_0));
			}
			return null;
		}

		// Token: 0x0600EB3B RID: 60219 RVA: 0x005BCEEC File Offset: 0x005BB0EC
		public void PlayUILoadSound()
		{
			AudioClip randomClip = this.uisoundsWrapper_0.LoadSounds.GetRandomClip();
			if (randomClip != null)
			{
				this.PlaySound(randomClip, false, true, 1f);
			}
		}

		// Token: 0x0600EB3C RID: 60220 RVA: 0x005BCF24 File Offset: 0x005BB124
		public void PlayUIUnloadSound()
		{
			AudioClip randomClip = this.uisoundsWrapper_0.UnloadSounds.GetRandomClip();
			if (randomClip != null)
			{
				this.PlaySound(randomClip, false, true, 1f);
			}
		}

		// Token: 0x0600EB3D RID: 60221 RVA: 0x005BCF5C File Offset: 0x005BB15C
		public void PlayUISound(EUISoundType soundType)
		{
			AudioClip uiclip = this.uisoundsWrapper_0.GetUIClip(soundType);
			if (uiclip != null)
			{
				this.PlaySound(uiclip, false, false, 1f);
			}
		}

		// Token: 0x0600EB3E RID: 60222 RVA: 0x005BCF90 File Offset: 0x005BB190
		public void PlayChatSound(ESocialNetworkSoundType soundType)
		{
			AudioClip socialNetworkClip = this.uisoundsWrapper_0.GetSocialNetworkClip(soundType);
			if (socialNetworkClip != null)
			{
				this.audioSource_2.PlayOneShot(socialNetworkClip);
			}
		}

		// Token: 0x0600EB3F RID: 60223 RVA: 0x005BCFC0 File Offset: 0x005BB1C0
		public void PlayEndGameSound(EEndGameSoundType soundType)
		{
			AudioClip endGameClip = this.uisoundsWrapper_0.GetEndGameClip(soundType);
			if (endGameClip != null)
			{
				this.PlaySound(endGameClip, false, false, 1f);
			}
		}

		// Token: 0x0600EB40 RID: 60224 RVA: 0x005BCFF4 File Offset: 0x005BB1F4
		public void PlayNotificationSound()
		{
			AudioClip audioClip = CacheResourcesPopAbstractClass.Pop<AudioClip>("Audio/Interface Sounds/notification_exp");
			if (audioClip == null)
			{
				return;
			}
			this.audioSource_0.outputAudioMixerGroup = this.audioMixerGroup_0;
			this.audioSource_0.PlayOneShot(audioClip);
		}

		// Token: 0x0600EB41 RID: 60225 RVA: 0x0021538D File Offset: 0x0021358D
		public AudioMixerGroup method_12()
		{
			if (Singleton<AbstractGame>.Instantiated && Singleton<AbstractGame>.Instance.InRaid)
			{
				return this.audioMixerGroup_1;
			}
			return this.audioMixerGroup_0;
		}

		// Token: 0x0600EB42 RID: 60226 RVA: 0x002153AF File Offset: 0x002135AF
		public float method_13()
		{
			if (Singleton<AbstractGame>.Instantiated && Singleton<AbstractGame>.Instance.InRaid)
			{
				return 0.15f;
			}
			return 1f;
		}

		// Token: 0x0600EB44 RID: 60228 RVA: 0x002153D7 File Offset: 0x002135D7
		[CompilerGenerated]
		public void method_14()
		{
			this.itemSounds_0 = Singleton<IEasyAssets>.Instance.GetAsset("assets/content/audio/itemsounds/itemsounds.bundle", null);
		}

		// Token: 0x0400B30C RID: 45836
		private const float float_0 = 2f;

		// Token: 0x0400B30D RID: 45837
		private const float float_1 = 0.15f;

		// Token: 0x0400B30E RID: 45838
		private AudioSource audioSource_0;

		// Token: 0x0400B30F RID: 45839
		private AudioSource audioSource_1;

		// Token: 0x0400B310 RID: 45840
		private AudioSource audioSource_2;

		// Token: 0x0400B311 RID: 45841
		private AudioSource audioSource_3;

		// Token: 0x0400B312 RID: 45842
		private AudioSource audioSource_4;

		// Token: 0x0400B313 RID: 45843
		private AudioMixer audioMixer_0;

		// Token: 0x0400B314 RID: 45844
		private Coroutine coroutine_0;

		// Token: 0x0400B315 RID: 45845
		private IEnumerator ienumerator_0;

		// Token: 0x0400B316 RID: 45846
		private const string string_0 = "Audio/Music/";

		// Token: 0x0400B317 RID: 45847
		private AudioClip[] audioClip_0;

		// Token: 0x0400B318 RID: 45848
		private int int_0;

		// Token: 0x0400B319 RID: 45849
		private ItemSounds itemSounds_0;

		// Token: 0x0400B31A RID: 45850
		private UISoundsWrapper uisoundsWrapper_0;

		// Token: 0x0400B31B RID: 45851
		private CancellationTokenSource cancellationTokenSource_0;

		// Token: 0x0400B31C RID: 45852
		private AudioMixerGroup audioMixerGroup_0;

		// Token: 0x0400B31D RID: 45853
		private AudioMixerGroup audioMixerGroup_1;

		// Token: 0x0400B31E RID: 45854
		[CompilerGenerated]
		private AudioMixer audioMixer_1;

		// Token: 0x0400B31F RID: 45855
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400B320 RID: 45856
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x02003476 RID: 13430
		[CompilerGenerated]
		public class Class2844
		{
			// Token: 0x06014BA2 RID: 84898 RVA: 0x00258F3D File Offset: 0x0025713D
			public void method_0()
			{
				this.guisounds_0.method_3();
				Action action = this.callback;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x040116AF RID: 71343
			public GUISounds guisounds_0;

			// Token: 0x040116B0 RID: 71344
			public Action callback;
		}

		// Token: 0x02003477 RID: 13431
		[CompilerGenerated]
		public class Class2845
		{
			// Token: 0x06014BA4 RID: 84900 RVA: 0x00258F62 File Offset: 0x00257162
			public void method_0()
			{
				this.guisounds_0.method_7();
				Action action = this.callback;
				if (action == null)
				{
					return;
				}
				action();
			}

			// Token: 0x040116B1 RID: 71345
			public GUISounds guisounds_0;

			// Token: 0x040116B2 RID: 71346
			public Action callback;
		}

		// Token: 0x02003478 RID: 13432
		[CompilerGenerated]
		public class Class2846
		{
			// Token: 0x06014BA6 RID: 84902 RVA: 0x00258F87 File Offset: 0x00257187
			public bool method_0(AudioClip x)
			{
				return x.name == this.fileName;
			}

			// Token: 0x040116B3 RID: 71347
			public string fileName;
		}
	}
}
