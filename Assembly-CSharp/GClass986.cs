using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000926 RID: 2342
public class GClass986
{
	// Token: 0x17000B28 RID: 2856
	// (get) Token: 0x06004BEE RID: 19438 RVA: 0x001AA5AB File Offset: 0x001A87AB
	// (set) Token: 0x06004BEF RID: 19439 RVA: 0x001AA5B3 File Offset: 0x001A87B3
	public float Intensity { get; set; }

	// Token: 0x06004BF0 RID: 19440 RVA: 0x003AF758 File Offset: 0x003AD958
	public GClass986(AnimationCurve scaleCurve, RenderTexture dropsTexture, int dropsAmount, float rainDropsDelay, Vector2 dropsScale, float dropLifetime, float dropLifetimeWithoutGlass, int maxDropsAtOnce, Camera targetCamera, Material dropMaterial, float offGlassScaleMultiplier)
	{
		this.UpdateValues(scaleCurve, dropsTexture, dropsAmount, rainDropsDelay, dropsScale, dropLifetime, dropLifetimeWithoutGlass, maxDropsAtOnce, targetCamera, dropMaterial, offGlassScaleMultiplier);
	}

	// Token: 0x06004BF1 RID: 19441 RVA: 0x003AF814 File Offset: 0x003ADA14
	public void UpdateValues(AnimationCurve scaleCurve, RenderTexture dropsTexture, int dropsAmount, float rainDropsDelay, Vector2 dropsScale, float dropLifetime, float dropLifetimeWithoutGlass, int maxDropsAtOnce, Camera targetCamera, Material dropMaterial, float offGlassScaleMultiplier)
	{
		this.RenderTexture_0 = dropsTexture;
		this.Float_1 = rainDropsDelay;
		this.Vector2_0 = dropsScale;
		this.Float_2 = dropLifetime;
		this.Float_3 = dropLifetimeWithoutGlass;
		this.Int_0 = maxDropsAtOnce;
		this.Camera_0 = targetCamera;
		this.Transform_0 = this.Camera_0.transform;
		this.Material_0 = dropMaterial;
		this.Float_7 = offGlassScaleMultiplier;
		this.Queue_0.Clear();
		for (int i = 0; i < dropsAmount; i++)
		{
			GClass987 item = new GClass987(scaleCurve, new Action<GClass987>(this.method_2), this.Material_0, this.Camera_0.aspect);
			this.Queue_0.Enqueue(item);
		}
		this.method_0(1000f);
		this.Clear();
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x003AF8D4 File Offset: 0x003ADAD4
	public void Update(float dt)
	{
		bool isCameraUnderRain = RainController.IsCameraUnderRain;
		if (this.Intensity > 0.15f && isCameraUnderRain)
		{
			float num = Mathf.Clamp01((Vector3.Dot(this.Transform_0.forward, Vector3.up) + 1f) * 0.5f * 1.2f);
			this.Float_6 += dt * UnityEngine.Random.Range(0.7f, 3f) * num;
			if (this.Float_6 > this.Float_1)
			{
				int num2 = Mathf.CeilToInt((float)UnityEngine.Random.Range(1, this.Int_0) * num * this.Intensity);
				for (int i = 0; i < num2; i++)
				{
					if (this.Queue_0.Count > 0 && num > 0.2f)
					{
						this.method_1(num);
					}
				}
				this.Float_6 = 0f;
			}
		}
		if (this.List_0.Count == 0)
		{
			return;
		}
		this.method_0(dt);
	}

	// Token: 0x06004BF3 RID: 19443 RVA: 0x001AA5BC File Offset: 0x001A87BC
	public void Clear()
	{
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.RenderTexture_0);
		GL.Clear(true, true, Color.black);
		Graphics.SetRenderTarget(active);
	}

	// Token: 0x06004BF4 RID: 19444 RVA: 0x003AF9BC File Offset: 0x003ADBBC
	public void method_0(float dt)
	{
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.RenderTexture_0);
		GL.Clear(true, true, Color.black);
		foreach (GClass987 gclass in this.List_0)
		{
			gclass.UpdateDrop(dt);
			gclass.Draw();
		}
		RenderTexture.active = active;
		foreach (GClass987 item in this.List_1)
		{
			this.List_0.Remove(item);
		}
		this.List_1.Clear();
	}

	// Token: 0x06004BF5 RID: 19445 RVA: 0x003AFA8C File Offset: 0x003ADC8C
	public void method_1(float amount)
	{
		GClass987 gclass = this.Queue_0.Dequeue();
		Vector3 localPosition = new Vector3(UnityEngine.Random.Range(-1f, 1f), amount * UnityEngine.Random.Range(-2f, 0f) + 1f, 5f);
		if (!this.Bool_0)
		{
			gclass.Lifetime = this.Float_9 * UnityEngine.Random.Range(0.3f, 1f) * Mathf.Max(amount, 0.5f);
		}
		else
		{
			gclass.Lifetime = this.Float_9 * UnityEngine.Random.Range(0.3f, 1f) * Mathf.Max(1f - amount, 0.5f);
		}
		gclass.Scale = this.Vector2_0 * this.Float_8;
		gclass.Use(amount, this.Intensity, localPosition);
		this.List_0.Add(gclass);
	}

	// Token: 0x06004BF6 RID: 19446 RVA: 0x001AA5DF File Offset: 0x001A87DF
	public void method_2(GClass987 drop)
	{
		this.Queue_0.Enqueue(drop);
		this.List_1.Add(drop);
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x001AA5F9 File Offset: 0x001A87F9
	public void ChangeGlassState(bool hasGlasses)
	{
		this.Float_8 = (hasGlasses ? 1f : this.Float_7);
		this.Float_9 = (hasGlasses ? this.Float_2 : this.Float_3);
	}

	// Token: 0x0400430C RID: 17164
	[CompilerGenerated]
	[NonSerialized]
	public float Float_0;

	// Token: 0x0400430D RID: 17165
	[NonSerialized]
	public RenderTexture RenderTexture_0;

	// Token: 0x0400430E RID: 17166
	[NonSerialized]
	public float Float_1 = 1f;

	// Token: 0x0400430F RID: 17167
	[NonSerialized]
	public Vector2 Vector2_0 = new Vector2(0.01f, 0.4f);

	// Token: 0x04004310 RID: 17168
	[NonSerialized]
	public float Float_2 = 10f;

	// Token: 0x04004311 RID: 17169
	[NonSerialized]
	public float Float_3 = 10f;

	// Token: 0x04004312 RID: 17170
	[NonSerialized]
	public int Int_0 = 20;

	// Token: 0x04004313 RID: 17171
	[NonSerialized]
	public const float Float_4 = 1.2f;

	// Token: 0x04004314 RID: 17172
	[NonSerialized]
	public bool Bool_0 = true;

	// Token: 0x04004315 RID: 17173
	[NonSerialized]
	public Queue<GClass987> Queue_0 = new Queue<GClass987>();

	// Token: 0x04004316 RID: 17174
	[NonSerialized]
	public List<GClass987> List_0 = new List<GClass987>();

	// Token: 0x04004317 RID: 17175
	[NonSerialized]
	public List<GClass987> List_1 = new List<GClass987>();

	// Token: 0x04004318 RID: 17176
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04004319 RID: 17177
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x0400431A RID: 17178
	[NonSerialized]
	public Material Material_0;

	// Token: 0x0400431B RID: 17179
	[NonSerialized]
	public const float Float_5 = 0.15f;

	// Token: 0x0400431C RID: 17180
	[NonSerialized]
	public float Float_6;

	// Token: 0x0400431D RID: 17181
	[NonSerialized]
	public bool Bool_1 = true;

	// Token: 0x0400431E RID: 17182
	[NonSerialized]
	public float Float_7 = 1f;

	// Token: 0x0400431F RID: 17183
	[NonSerialized]
	public float Float_8 = 1f;

	// Token: 0x04004320 RID: 17184
	[NonSerialized]
	public float Float_9 = 1f;
}
