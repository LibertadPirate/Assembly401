using System;
using Audio.SpatialSystem;
using UnityEngine;

// Token: 0x02000A8C RID: 2700
public abstract class GClass1128 : GInterface85, IDisposable
{
	// Token: 0x060056BB RID: 22203 RVA: 0x001B223C File Offset: 0x001B043C
	public GClass1128(SpatialAudioSystem audioSystem)
	{
		this.SpatialAudioSystem_0 = audioSystem;
	}

	// Token: 0x060056BC RID: 22204 RVA: 0x001B224B File Offset: 0x001B044B
	public void ManualUpdate(SourceContainerClass sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
	{
		if (this.Bool_0)
		{
			return;
		}
		this.OnUpdate(sourceContainer, listenerPosition, forceUpdate);
	}

	// Token: 0x060056BD RID: 22205 RVA: 0x001B225F File Offset: 0x001B045F
	public void ManualLateUpdate()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.OnLateUpdate();
	}

	// Token: 0x060056BE RID: 22206
	public abstract float GetScore();

	// Token: 0x060056BF RID: 22207 RVA: 0x001B2270 File Offset: 0x001B0470
	public virtual float CalculateScore(Vector3 listenerPosition, SourceContainerClass sourceContainer)
	{
		return 0f;
	}

	// Token: 0x060056C0 RID: 22208 RVA: 0x001B2277 File Offset: 0x001B0477
	public void WarmUp()
	{
		this.OnWarmUp();
	}

	// Token: 0x060056C1 RID: 22209 RVA: 0x001B227F File Offset: 0x001B047F
	public virtual void OnWarmUp()
	{
	}

	// Token: 0x060056C2 RID: 22210 RVA: 0x001B2281 File Offset: 0x001B0481
	public virtual void OnUpdate(SourceContainerClass sourceContainer, Vector3 listenerPosition, bool forceUpdate = false)
	{
	}

	// Token: 0x060056C3 RID: 22211 RVA: 0x001B2283 File Offset: 0x001B0483
	public virtual void OnLateUpdate()
	{
	}

	// Token: 0x060056C4 RID: 22212 RVA: 0x001B2285 File Offset: 0x001B0485
	public void Dispose()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Bool_0 = true;
		this.OnDispose();
	}

	// Token: 0x060056C5 RID: 22213 RVA: 0x001B229D File Offset: 0x001B049D
	public void Reset()
	{
		this.Bool_0 = false;
		this.OnReset();
	}

	// Token: 0x060056C6 RID: 22214 RVA: 0x001B22AC File Offset: 0x001B04AC
	public virtual void OnReset()
	{
	}

	// Token: 0x060056C7 RID: 22215 RVA: 0x001B22AE File Offset: 0x001B04AE
	public virtual void OnDispose()
	{
	}

	// Token: 0x060056C8 RID: 22216 RVA: 0x003E071C File Offset: 0x003DE91C
	public ~GClass1128()
	{
		this.Dispose();
	}

	// Token: 0x04004C52 RID: 19538
	[NonSerialized]
	public const float Float_0 = 1f;

	// Token: 0x04004C53 RID: 19539
	[NonSerialized]
	public const float Float_1 = 0f;

	// Token: 0x04004C54 RID: 19540
	[NonSerialized]
	public SpatialAudioSystem SpatialAudioSystem_0;

	// Token: 0x04004C55 RID: 19541
	[NonSerialized]
	public bool Bool_0;
}
