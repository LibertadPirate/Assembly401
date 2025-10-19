using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000868 RID: 2152
public class GClass958
{
	// Token: 0x17000A8B RID: 2699
	// (get) Token: 0x06004590 RID: 17808 RVA: 0x001A5EA2 File Offset: 0x001A40A2
	// (set) Token: 0x06004591 RID: 17809 RVA: 0x001A5EAA File Offset: 0x001A40AA
	public int Int32_0
	{
		get
		{
			return this.Int_0;
		}
		set
		{
			this.Int_0 = Mathf.Min(value, 64);
		}
	}

	// Token: 0x06004592 RID: 17810 RVA: 0x003847D4 File Offset: 0x003829D4
	public GClass958(float aspect, int renderTextureDimension, Material dropMaterial, Vector2 dropLifetimeDistribution, float offGlassLifetimeMultiplier)
	{
		this.Vector2_0 = dropLifetimeDistribution;
		this.DropPlacer = new GClass957();
		this.RenderTexture_0 = new RenderTexture(Mathf.CeilToInt(Mathf.Pow(2f, (float)renderTextureDimension)), Mathf.CeilToInt(Mathf.Pow(2f, (float)renderTextureDimension)), 0)
		{
			name = "BloodDropsController _dropsTex"
		};
		this.Float_0 = offGlassLifetimeMultiplier;
		for (int i = 0; i < 64; i++)
		{
			this.Queue_1.Enqueue(new GClass956(dropMaterial, aspect));
		}
	}

	// Token: 0x06004593 RID: 17811 RVA: 0x00384890 File Offset: 0x00382A90
	public void CaptureBloodShot(Vector3 direction)
	{
		foreach (GClass956 item in this.DropPlacer.GetDropsPositions(direction, this.Queue_1))
		{
			this.Queue_0.Enqueue(item);
		}
	}

	// Token: 0x06004594 RID: 17812 RVA: 0x003848F8 File Offset: 0x00382AF8
	public void CaptureBloodShotBleeding(Vector3 direction, bool isArterial)
	{
		foreach (GClass956 item in this.DropPlacer.GetDropsPositionsBleeding(direction, this.Queue_1, isArterial))
		{
			this.Queue_0.Enqueue(item);
		}
	}

	// Token: 0x06004595 RID: 17813 RVA: 0x00384960 File Offset: 0x00382B60
	public void Update()
	{
		if (this.Queue_0.Count == 0)
		{
			return;
		}
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.RenderTexture_0);
		GL.Clear(true, true, Color.black);
		int num = 1;
		if (this.Queue_0.Peek().DropNumber == 0 && this.Queue_0.Count >= this.Int32_0)
		{
			num = UnityEngine.Random.Range(1, this.Int32_0);
		}
		for (int i = 0; i < num; i++)
		{
			GClass956 gclass = this.Queue_0.Dequeue();
			gclass.SetLifetime(UnityEngine.Random.Range(this.Vector2_0.x, this.Vector2_0.y) * this.Float_1);
			gclass.Draw();
			this.Queue_1.Enqueue(gclass);
		}
		Graphics.SetRenderTarget(active);
		Action<RenderTexture> onImageRendered = this.OnImageRendered;
		if (onImageRendered == null)
		{
			return;
		}
		onImageRendered(this.RenderTexture_0);
	}

	// Token: 0x06004596 RID: 17814 RVA: 0x001A5EBA File Offset: 0x001A40BA
	public void ChangeGlassState(bool hasGlasses)
	{
		this.Float_1 = (hasGlasses ? 1f : this.Float_0);
	}

	// Token: 0x06004597 RID: 17815 RVA: 0x001A5ED2 File Offset: 0x001A40D2
	public void Destroy()
	{
		if (this.RenderTexture_0 != null)
		{
			UnityEngine.Object.Destroy(this.RenderTexture_0);
		}
	}

	// Token: 0x040039AB RID: 14763
	[NonSerialized]
	public int Int_0 = 1;

	// Token: 0x040039AC RID: 14764
	[NonSerialized]
	public int Int_1;

	// Token: 0x040039AD RID: 14765
	[NonSerialized]
	public const int Int_2 = 64;

	// Token: 0x040039AE RID: 14766
	[NonSerialized]
	public Vector2 Vector2_0;

	// Token: 0x040039AF RID: 14767
	[NonSerialized]
	public Queue<GClass956> Queue_0 = new Queue<GClass956>();

	// Token: 0x040039B0 RID: 14768
	[NonSerialized]
	public Queue<GClass956> Queue_1 = new Queue<GClass956>();

	// Token: 0x040039B1 RID: 14769
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x040039B2 RID: 14770
	public GClass957 DropPlacer;

	// Token: 0x040039B3 RID: 14771
	public Action<RenderTexture> OnImageRendered;

	// Token: 0x040039B4 RID: 14772
	[NonSerialized]
	public float Float_0 = 1f;

	// Token: 0x040039B5 RID: 14773
	[NonSerialized]
	public float Float_1 = 1f;
}
