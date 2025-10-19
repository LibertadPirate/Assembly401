using System;
using System.Collections.Generic;
using EFT.UI;
using JetBrains.Annotations;
using NLog;
using UnityEngine;

// Token: 0x02000824 RID: 2084
public class UISoundsWrapper : ScriptableObject
{
	// Token: 0x17000A6E RID: 2670
	// (get) Token: 0x060043EC RID: 17388 RVA: 0x001A4CD5 File Offset: 0x001A2ED5
	public UISoundsWrapper.UIClipSounds LoadSounds
	{
		get
		{
			return this._loadSounds;
		}
	}

	// Token: 0x17000A6F RID: 2671
	// (get) Token: 0x060043ED RID: 17389 RVA: 0x001A4CDD File Offset: 0x001A2EDD
	public UISoundsWrapper.UIClipSounds UnloadSounds
	{
		get
		{
			return this._unloadSounds;
		}
	}

	// Token: 0x060043EE RID: 17390 RVA: 0x001A4CE5 File Offset: 0x001A2EE5
	[CanBeNull]
	public AudioClip GetSocialNetworkClip(ESocialNetworkSoundType soundType)
	{
		if (!this.dictionary_1.ContainsKey(soundType))
		{
			UISoundsWrapper.class391_0.LogMissingSound(soundType);
			return null;
		}
		return this.dictionary_1[soundType];
	}

	// Token: 0x060043EF RID: 17391 RVA: 0x001A4D13 File Offset: 0x001A2F13
	[CanBeNull]
	public AudioClip GetUIClip(EUISoundType soundType)
	{
		if (!this.dictionary_0.ContainsKey(soundType))
		{
			UISoundsWrapper.class391_0.LogMissingSound(soundType);
			return null;
		}
		return this.dictionary_0[soundType];
	}

	// Token: 0x060043F0 RID: 17392 RVA: 0x001A4D41 File Offset: 0x001A2F41
	[CanBeNull]
	public AudioClip GetEndGameClip(EEndGameSoundType soundType)
	{
		if (!this.dictionary_2.ContainsKey(soundType))
		{
			UISoundsWrapper.class391_0.LogMissingSound(soundType);
			return null;
		}
		return this.dictionary_2[soundType];
	}

	// Token: 0x060043F1 RID: 17393 RVA: 0x0037B104 File Offset: 0x00379304
	public void OnEnable()
	{
		UISoundsWrapper.SoundElement<EUISoundType>[] uiaudioClips = this._UIAudioClips;
		UISoundsWrapper.smethod_0<EUISoundType>(uiaudioClips, this.dictionary_0);
		UISoundsWrapper.SoundElement<ESocialNetworkSoundType>[] socialNetworkAudioClips = this._socialNetworkAudioClips;
		UISoundsWrapper.smethod_0<ESocialNetworkSoundType>(socialNetworkAudioClips, this.dictionary_1);
		UISoundsWrapper.SoundElement<EEndGameSoundType>[] endGameAudioClips = this._endGameAudioClips;
		UISoundsWrapper.smethod_0<EEndGameSoundType>(endGameAudioClips, this.dictionary_2);
	}

	// Token: 0x060043F2 RID: 17394 RVA: 0x0037B14C File Offset: 0x0037934C
	public static void smethod_0<T>(UISoundsWrapper.SoundElement<T>[] clipList, Dictionary<T, AudioClip> clipsIndex)
	{
		clipsIndex.Clear();
		if (clipList == null)
		{
			return;
		}
		foreach (UISoundsWrapper.SoundElement<T> soundElement in clipList)
		{
			if (soundElement != null)
			{
				T tsoundType = soundElement.TSoundType;
				if (!clipsIndex.ContainsKey(tsoundType))
				{
					clipsIndex.Add(tsoundType, soundElement.TSound);
				}
			}
		}
	}

	// Token: 0x040037D0 RID: 14288
	[SerializeField]
	private UISoundsWrapper.UISound[] _UIAudioClips;

	// Token: 0x040037D1 RID: 14289
	[SerializeField]
	private UISoundsWrapper.SotialNetworkSound[] _socialNetworkAudioClips;

	// Token: 0x040037D2 RID: 14290
	[SerializeField]
	private UISoundsWrapper.EndGameSound[] _endGameAudioClips;

	// Token: 0x040037D3 RID: 14291
	[SerializeField]
	private UISoundsWrapper.UIClipSounds _loadSounds;

	// Token: 0x040037D4 RID: 14292
	[SerializeField]
	private UISoundsWrapper.UIClipSounds _unloadSounds;

	// Token: 0x040037D5 RID: 14293
	[SerializeField]
	public AudioClip _karmaPositiveSound;

	// Token: 0x040037D6 RID: 14294
	[SerializeField]
	public AudioClip _karmaNegativeSound;

	// Token: 0x040037D7 RID: 14295
	private static readonly UISoundsWrapper.Class391 class391_0 = new UISoundsWrapper.Class391();

	// Token: 0x040037D8 RID: 14296
	private readonly Dictionary<EUISoundType, AudioClip> dictionary_0 = new Dictionary<EUISoundType, AudioClip>(GClass866<EUISoundType>.EqualityComparer);

	// Token: 0x040037D9 RID: 14297
	private readonly Dictionary<ESocialNetworkSoundType, AudioClip> dictionary_1 = new Dictionary<ESocialNetworkSoundType, AudioClip>(GClass866<ESocialNetworkSoundType>.EqualityComparer);

	// Token: 0x040037DA RID: 14298
	private readonly Dictionary<EEndGameSoundType, AudioClip> dictionary_2 = new Dictionary<EEndGameSoundType, AudioClip>(GClass866<EEndGameSoundType>.EqualityComparer);

	// Token: 0x0200250F RID: 9487
	[Serializable]
	public class UISound : UISoundsWrapper.SoundElement<EUISoundType>
	{
	}

	// Token: 0x02002510 RID: 9488
	[Serializable]
	public class SotialNetworkSound : UISoundsWrapper.SoundElement<ESocialNetworkSoundType>
	{
	}

	// Token: 0x02002511 RID: 9489
	[Serializable]
	public class EndGameSound : UISoundsWrapper.SoundElement<EEndGameSoundType>
	{
	}

	// Token: 0x02002512 RID: 9490
	[Serializable]
	public abstract class SoundElement<TSoundTypeEnum>
	{
		// Token: 0x17002D9B RID: 11675
		// (get) Token: 0x0601162F RID: 71215 RVA: 0x00234A80 File Offset: 0x00232C80
		public TSoundTypeEnum TSoundType
		{
			get
			{
				return this._soundType;
			}
		}

		// Token: 0x17002D9C RID: 11676
		// (get) Token: 0x06011630 RID: 71216 RVA: 0x00234A88 File Offset: 0x00232C88
		public AudioClip TSound
		{
			get
			{
				return this._sound;
			}
		}

		// Token: 0x06011631 RID: 71217 RVA: 0x00234A90 File Offset: 0x00232C90
		public SoundElement()
		{
		}

		// Token: 0x0400DADF RID: 56031
		[SerializeField]
		public TSoundTypeEnum _soundType;

		// Token: 0x0400DAE0 RID: 56032
		[SerializeField]
		public AudioClip _sound;
	}

	// Token: 0x02002513 RID: 9491
	[Serializable]
	public class UIClipSounds
	{
		// Token: 0x06011632 RID: 71218 RVA: 0x00234A98 File Offset: 0x00232C98
		public AudioClip GetRandomClip()
		{
			AudioClip[] audioClips = this._audioClips;
			if (audioClips == null)
			{
				return null;
			}
			return audioClips[UnityEngine.Random.Range(0, this._audioClips.Length - 1)];
		}

		// Token: 0x0400DAE1 RID: 56033
		[SerializeField]
		public AudioClip[] _audioClips;
	}

	// Token: 0x02002514 RID: 9492
	public class Class391 : LoggerClass
	{
		// Token: 0x06011634 RID: 71220 RVA: 0x00234ABF File Offset: 0x00232CBF
		public Class391() : base(LogManager.GetLogger("ui_sounds"), LoggerMode.Add, false)
		{
		}

		// Token: 0x06011635 RID: 71221 RVA: 0x00234AD3 File Offset: 0x00232CD3
		public void LogMissingSound(Enum soundType)
		{
			base.LogError("Required AudioClip \"{0}\" has not been loaded. Check the list of AudioClips in \"Assets/Resources/Audio/UISounds\".", new object[]
			{
				soundType
			});
		}
	}
}
