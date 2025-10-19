using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000715 RID: 1813
public class AudioSourceCulling : MonoBehaviour
{
	// Token: 0x06003B9D RID: 15261 RVA: 0x0019F081 File Offset: 0x0019D281
	public void Awake()
	{
		this.transform_0 = base.transform;
		this.gclass1180_0 = new GClass1180(256, 160, 128);
	}

	// Token: 0x06003B9E RID: 15262 RVA: 0x0019F0A9 File Offset: 0x0019D2A9
	public void Start()
	{
		this.method_2();
		this.method_1();
	}

	// Token: 0x06003B9F RID: 15263 RVA: 0x0019F0B7 File Offset: 0x0019D2B7
	public void SetListenerTransform(Transform listenerTransform)
	{
		this.transform_0 = listenerTransform;
	}

	// Token: 0x06003BA0 RID: 15264 RVA: 0x0035F14C File Offset: 0x0035D34C
	public void Register(AudioSource audioSource, bool restartSource = false)
	{
		if (!this.hashSet_0.Add(audioSource.GetInstanceID()))
		{
			return;
		}
		this.list_0.Add(new AudioSourceCulling.AudioSourceData
		{
			InstanceID = audioSource.GetInstanceID(),
			AudioSource = audioSource,
			Transform = audioSource.transform,
			SqrCullDistance = audioSource.maxDistance * audioSource.maxDistance + 25f,
			CachedMaxDistance = audioSource.maxDistance,
			NeedRestart = restartSource
		});
		this.int_1 = Math.Min(this.list_0.Count, 10);
		if (!this.bool_0)
		{
			this.method_1();
		}
	}

	// Token: 0x06003BA1 RID: 15265 RVA: 0x0035F1F8 File Offset: 0x0035D3F8
	public void Remove(AudioSource audioSource)
	{
		int instanceID = audioSource.GetInstanceID();
		for (int i = 0; i < this.list_0.Count; i++)
		{
			if (this.list_0[i].InstanceID == instanceID)
			{
				this.list_0.RemoveAt(i);
				this.hashSet_0.Remove(instanceID);
				return;
			}
		}
	}

	// Token: 0x06003BA2 RID: 15266 RVA: 0x0019F0C0 File Offset: 0x0019D2C0
	public void CleanRegisteredAudioSources()
	{
		this.list_0.Clear();
		this.hashSet_0.Clear();
	}

	// Token: 0x06003BA3 RID: 15267 RVA: 0x0019F0D8 File Offset: 0x0019D2D8
	public void StopWork()
	{
		this.method_2();
	}

	// Token: 0x06003BA4 RID: 15268 RVA: 0x0035F254 File Offset: 0x0035D454
	public void EnableRestart(int sourceInstanceID, bool restartEnabled)
	{
		for (int i = 0; i < this.list_0.Count; i++)
		{
			AudioSourceCulling.AudioSourceData value = this.list_0[i];
			value.NeedRestart = restartEnabled;
			this.list_0[i] = value;
		}
	}

	// Token: 0x06003BA5 RID: 15269 RVA: 0x0019F0E0 File Offset: 0x0019D2E0
	public IEnumerator method_0()
	{
		AudioSourceCulling.Class509 @class = new AudioSourceCulling.Class509(0);
		@class.audioSourceCulling_0 = this;
		return @class;
	}

	// Token: 0x06003BA6 RID: 15270 RVA: 0x0019F0EF File Offset: 0x0019D2EF
	public void method_1()
	{
		this.bool_0 = true;
		this.coroutine_0 = base.StartCoroutine(this.method_0());
	}

	// Token: 0x06003BA7 RID: 15271 RVA: 0x0019F10A File Offset: 0x0019D30A
	public void method_2()
	{
		this.bool_0 = false;
		if (this.coroutine_0 == null)
		{
			return;
		}
		base.StopCoroutine(this.coroutine_0);
		this.coroutine_0 = null;
	}

	// Token: 0x06003BA8 RID: 15272 RVA: 0x0019F12F File Offset: 0x0019D32F
	public void OnDestroy()
	{
		this.method_2();
		this.CleanRegisteredAudioSources();
	}

	// Token: 0x04003125 RID: 12581
	private const int int_0 = 10;

	// Token: 0x04003126 RID: 12582
	private const float float_0 = 25f;

	// Token: 0x04003127 RID: 12583
	private int int_1;

	// Token: 0x04003128 RID: 12584
	private GClass1180 gclass1180_0;

	// Token: 0x04003129 RID: 12585
	private readonly List<AudioSourceCulling.AudioSourceData> list_0 = new List<AudioSourceCulling.AudioSourceData>();

	// Token: 0x0400312A RID: 12586
	private readonly HashSet<int> hashSet_0 = new HashSet<int>();

	// Token: 0x0400312B RID: 12587
	private Transform transform_0;

	// Token: 0x0400312C RID: 12588
	private Coroutine coroutine_0;

	// Token: 0x0400312D RID: 12589
	private bool bool_0;

	// Token: 0x0200246C RID: 9324
	[Serializable]
	public struct AudioSourceData
	{
		// Token: 0x060113FE RID: 70654 RVA: 0x006557E0 File Offset: 0x006539E0
		public void UpdateData()
		{
			float maxDistance = this.AudioSource.maxDistance;
			if (this.CachedMaxDistance > maxDistance || this.CachedMaxDistance < maxDistance)
			{
				float maxDistance2 = this.AudioSource.maxDistance;
				this.SqrCullDistance = maxDistance2 * maxDistance2 + 25f;
				this.CachedMaxDistance = maxDistance2;
			}
		}

		// Token: 0x0400D7C1 RID: 55233
		public int InstanceID;

		// Token: 0x0400D7C2 RID: 55234
		public AudioSource AudioSource;

		// Token: 0x0400D7C3 RID: 55235
		public Transform Transform;

		// Token: 0x0400D7C4 RID: 55236
		public float SqrCullDistance;

		// Token: 0x0400D7C5 RID: 55237
		public float CachedMaxDistance;

		// Token: 0x0400D7C6 RID: 55238
		public bool NeedRestart;
	}
}
