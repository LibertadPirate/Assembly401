using System;
using UnityEngine;

// Token: 0x02000717 RID: 1815
public class GClass885
{
	// Token: 0x06003BAC RID: 15276 RVA: 0x0019F180 File Offset: 0x0019D380
	public GClass885()
	{
		this.method_0();
	}

	// Token: 0x06003BAD RID: 15277 RVA: 0x0035F3CC File Offset: 0x0035D5CC
	public void ProcessPlayPrewarmSound(BetterSource source, float distanceToListener)
	{
		this.Float_2 += Time.deltaTime;
		if (this.Float_2 >= 5f && Mathf.Abs(distanceToListener - this.Float_3) >= 1f)
		{
			this.Float_2 = 0f;
			this.Float_3 = distanceToListener;
			if (source.gameObject.activeSelf && source.PlayBackState != BetterSource.EPlayBackState.Playing && GClass2313.IsInRange(source.Position, 100f))
			{
				this.PlayPrewarmSound(source);
			}
			return;
		}
	}

	// Token: 0x06003BAE RID: 15278 RVA: 0x0019F18E File Offset: 0x0019D38E
	public void PlayPrewarmSound(BetterSource source)
	{
		source.Play(this.AudioClip_0, null, 1f, 1f, false, true);
	}

	// Token: 0x06003BAF RID: 15279 RVA: 0x0019F1A9 File Offset: 0x0019D3A9
	public void PlayPrewarmSound(AudioSource source)
	{
		source.PlayOneShot(this.AudioClip_0);
	}

	// Token: 0x06003BB0 RID: 15280 RVA: 0x0019F1B7 File Offset: 0x0019D3B7
	public void method_0()
	{
		this.AudioClip_0 = CacheResourcesPopAbstractClass.Pop<AudioClip>("Audio/prewarm_sound");
	}

	// Token: 0x04003137 RID: 12599
	[NonSerialized]
	public const float Float_0 = 5f;

	// Token: 0x04003138 RID: 12600
	[NonSerialized]
	public const string String_0 = "Audio/prewarm_sound";

	// Token: 0x04003139 RID: 12601
	[NonSerialized]
	public const float Float_1 = 100f;

	// Token: 0x0400313A RID: 12602
	[NonSerialized]
	public AudioClip AudioClip_0;

	// Token: 0x0400313B RID: 12603
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400313C RID: 12604
	[NonSerialized]
	public float Float_3;
}
