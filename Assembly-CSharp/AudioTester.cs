using System;
using EFT;
using UnityEngine;

// Token: 0x02000716 RID: 1814
public class AudioTester : MonoBehaviour
{
	// Token: 0x06003BAA RID: 15274 RVA: 0x0035F29C File Offset: 0x0035D49C
	public void Update()
	{
		if (!this.Talking)
		{
			return;
		}
		if (Time.time < this.float_0 + this.Freq)
		{
			return;
		}
		if (!this.JustTest)
		{
			if (this.Phrases != null)
			{
				TaggedClip taggedClip = this.Phrases.Clips[UnityEngine.Random.Range(0, this.Phrases.Clips.Length)];
				int num = 0;
				while ((float)num < this.Times)
				{
					MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, taggedClip.Clip, CameraClass.Instance.Distance(base.transform.position), BetterAudio.AudioSourceGroupType.Speech, taggedClip.Falloff, taggedClip.Volume, this.EOcclusionTest, null, false);
					num++;
				}
			}
			else if (this.SoundBank != null)
			{
				int num2 = 0;
				while ((float)num2 < this.Times)
				{
					MonoBehaviourSingleton<BetterAudio>.Instance.PlayAtPoint(base.transform.position, this.SoundBank, CameraClass.Instance.Distance(base.transform.position), 1f, -1f, EnvironmentType.Outdoor, this.EOcclusionTest, true, false);
					num2++;
				}
			}
		}
		this.float_0 = Time.time;
	}

	// Token: 0x0400312E RID: 12590
	private Coroutine coroutine_0;

	// Token: 0x0400312F RID: 12591
	public SoundBank SoundBank;

	// Token: 0x04003130 RID: 12592
	public TagBank Phrases;

	// Token: 0x04003131 RID: 12593
	public EOcclusionTest EOcclusionTest = EOcclusionTest.Regular;

	// Token: 0x04003132 RID: 12594
	public bool JustTest;

	// Token: 0x04003133 RID: 12595
	public bool Talking;

	// Token: 0x04003134 RID: 12596
	private float float_0;

	// Token: 0x04003135 RID: 12597
	public float Freq = 3f;

	// Token: 0x04003136 RID: 12598
	public float Times = 1f;
}
