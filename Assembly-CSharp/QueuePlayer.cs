using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200079F RID: 1951
public class QueuePlayer : MonoBehaviour
{
	// Token: 0x06004128 RID: 16680 RVA: 0x0036F1D0 File Offset: 0x0036D3D0
	public void Awake()
	{
		this.list_0 = new List<AudioSource>(base.gameObject.GetComponentsInChildren<AudioSource>());
		this.list_0.ForEach(new Action<AudioSource>(QueuePlayer.Class567.class567_0.method_0));
		if (this.list_0.Count > 0)
		{
			this.audioSource_0 = this.list_0[0];
			this.Queue.ItemAdded += this.method_0;
			this.Queue.ItemRemoved += this.method_0;
			this.Queue.AllItemsRemoved += this.method_3;
			return;
		}
		base.enabled = false;
	}

	// Token: 0x06004129 RID: 16681 RVA: 0x001A2FEE File Offset: 0x001A11EE
	public void method_0(AudioClip _)
	{
		if (this.coroutine_0 == null && this.Queue.Count > 0)
		{
			this.coroutine_0 = base.StartCoroutine(this.method_1());
		}
	}

	// Token: 0x0600412A RID: 16682 RVA: 0x001A3018 File Offset: 0x001A1218
	public IEnumerator method_1()
	{
		QueuePlayer.Class568 @class = new QueuePlayer.Class568(0);
		@class.queuePlayer_0 = this;
		return @class;
	}

	// Token: 0x0600412B RID: 16683 RVA: 0x001A3027 File Offset: 0x001A1227
	public void Play(AudioClip clip)
	{
		this.Queue.Add(clip);
	}

	// Token: 0x0600412C RID: 16684 RVA: 0x0036F28C File Offset: 0x0036D48C
	public void method_2(AudioClip clip)
	{
		foreach (AudioSource audioSource in this.list_0)
		{
			audioSource.gameObject.SetActive(true);
			audioSource.clip = clip;
			audioSource.Play();
		}
	}

	// Token: 0x0600412E RID: 16686 RVA: 0x001A3053 File Offset: 0x001A1253
	[CompilerGenerated]
	public void method_3()
	{
		this.method_0(null);
	}

	// Token: 0x040034D3 RID: 13523
	private List<AudioSource> list_0;

	// Token: 0x040034D4 RID: 13524
	private AudioSource audioSource_0;

	// Token: 0x040034D5 RID: 13525
	public GClass1628<AudioClip> Queue = new GClass1628<AudioClip>();

	// Token: 0x040034D6 RID: 13526
	private Coroutine coroutine_0;

	// Token: 0x040034D7 RID: 13527
	public float QueueRefreshTime = 1f;

	// Token: 0x020024D3 RID: 9427
	[CompilerGenerated]
	[Serializable]
	public class Class567
	{
		// Token: 0x06011581 RID: 71041 RVA: 0x00234472 File Offset: 0x00232672
		public void method_0(AudioSource x)
		{
			x.playOnAwake = false;
		}

		// Token: 0x06011582 RID: 71042 RVA: 0x0023447B File Offset: 0x0023267B
		public bool method_1(AudioSource x)
		{
			return !x.isPlaying;
		}

		// Token: 0x06011583 RID: 71043 RVA: 0x00234486 File Offset: 0x00232686
		public void method_2(AudioSource x)
		{
			x.gameObject.SetActive(false);
		}

		// Token: 0x0400D9BC RID: 55740
		public static readonly QueuePlayer.Class567 class567_0 = new QueuePlayer.Class567();

		// Token: 0x0400D9BD RID: 55741
		public static Action<AudioSource> action_0;

		// Token: 0x0400D9BE RID: 55742
		public static Predicate<AudioSource> predicate_0;

		// Token: 0x0400D9BF RID: 55743
		public static Action<AudioSource> action_1;
	}
}
