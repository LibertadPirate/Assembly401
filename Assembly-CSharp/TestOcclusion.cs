using System;
using System.Collections;
using Comfort.Common;
using EFT;
using UnityEngine;

// Token: 0x02000724 RID: 1828
public class TestOcclusion : MonoBehaviour
{
	// Token: 0x06003C3A RID: 15418 RVA: 0x0019F71E File Offset: 0x0019D91E
	public void Start()
	{
		this.EnvironmentSource = Singleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Speech, true, true);
		if (this.EnvironmentSource == null)
		{
			Debug.LogError("cant take source");
			return;
		}
		base.StartCoroutine(this.method_1());
	}

	// Token: 0x06003C3B RID: 15419 RVA: 0x0019F753 File Offset: 0x0019D953
	public IEnumerator method_0()
	{
		TestOcclusion.Class517 @class = new TestOcclusion.Class517(0);
		@class.testOcclusion_0 = this;
		return @class;
	}

	// Token: 0x06003C3C RID: 15420 RVA: 0x0019F762 File Offset: 0x0019D962
	public IEnumerator method_1()
	{
		TestOcclusion.Class518 @class = new TestOcclusion.Class518(0);
		@class.testOcclusion_0 = this;
		return @class;
	}

	// Token: 0x06003C3D RID: 15421 RVA: 0x00361A58 File Offset: 0x0035FC58
	public void method_2(TaggedClip clip, bool looped = false)
	{
		float volume = clip.Volume;
		this.float_0 = 1f;
		if (this.EnvironmentSource.source1.isPlaying)
		{
			return;
		}
		this.EnvironmentSource.transform.parent = base.gameObject.transform;
		this.EnvironmentSource.transform.position = base.gameObject.transform.position;
		this.audioClip_0 = clip.Clip;
		this.EnvironmentSource.gameObject.SetActive(true);
		this.EnvironmentSource.SetRolloff(70f);
		this.EnvironmentSource.source1.clip = clip.Clip;
		this.EnvironmentSource.source1.loop = looped;
		Vector3 position = this.EnvironmentSource.source1.transform.position;
		float volume2 = this.EnvironmentSource.source1.volume * volume;
		this.EnvironmentSource.source1.outputAudioMixerGroup = Singleton<BetterAudio>.Instance.VeryStandartMixerGroup;
		this.EnvironmentSource.Play(clip.Clip, null, 1f, volume2, false, true);
	}

	// Token: 0x040031B5 RID: 12725
	public SoundBank TestSoundBank;

	// Token: 0x040031B6 RID: 12726
	public TagBank VoiceSoundBank;

	// Token: 0x040031B7 RID: 12727
	public BetterSource EnvironmentSource;

	// Token: 0x040031B8 RID: 12728
	public BetterAudio.AudioSourceGroupType SourceType = BetterAudio.AudioSourceGroupType.Character;

	// Token: 0x040031B9 RID: 12729
	private float float_0 = 1f;

	// Token: 0x040031BA RID: 12730
	private AudioClip audioClip_0;
}
