using System;
using UnityEngine;

// Token: 0x020008D2 RID: 2258
public class ParticlePoolItem : MonoBehaviour
{
	// Token: 0x06004934 RID: 18740 RVA: 0x0039E174 File Offset: 0x0039C374
	public void Awake()
	{
		this.particleSystem_0 = base.GetComponent<ParticleSystem>();
		if (this.particleSystem_0 == null)
		{
			base.enabled = false;
		}
		this.transform_0 = base.GetComponent<Transform>();
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			this.float_0 = Mathf.Max(this.float_0, particleSystem.main.startLifetime.constant + particleSystem.main.startDelay.constant);
		}
	}

	// Token: 0x06004935 RID: 18741 RVA: 0x001A88D0 File Offset: 0x001A6AD0
	public void Init(Action<ParticlePoolItem> callback)
	{
		this.action_0 = callback;
	}

	// Token: 0x06004936 RID: 18742 RVA: 0x001A88D9 File Offset: 0x001A6AD9
	public void UseItem(Vector3 position, Vector3 rotation)
	{
		this.float_1 = 0f;
		this.bool_0 = true;
		this.transform_0.position = position;
		this.particleSystem_0.Play(true);
	}

	// Token: 0x06004937 RID: 18743 RVA: 0x001A8905 File Offset: 0x001A6B05
	public void Stop()
	{
		this.bool_0 = false;
		this.particleSystem_0.Stop(true);
	}

	// Token: 0x06004938 RID: 18744 RVA: 0x0039E208 File Offset: 0x0039C408
	public void Update()
	{
		if (!this.bool_0)
		{
			return;
		}
		this.float_1 += Time.deltaTime;
		if (this.float_1 < this.float_0)
		{
			return;
		}
		this.bool_0 = false;
		this.particleSystem_0.Stop(true);
		this.action_0(this);
	}

	// Token: 0x04003ED1 RID: 16081
	private Action<ParticlePoolItem> action_0;

	// Token: 0x04003ED2 RID: 16082
	private ParticleSystem particleSystem_0;

	// Token: 0x04003ED3 RID: 16083
	private Transform transform_0;

	// Token: 0x04003ED4 RID: 16084
	private float float_0;

	// Token: 0x04003ED5 RID: 16085
	private float float_1;

	// Token: 0x04003ED6 RID: 16086
	private bool bool_0;
}
