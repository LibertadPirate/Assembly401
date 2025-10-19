using System;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000927 RID: 2343
public class GClass987
{
	// Token: 0x17000B29 RID: 2857
	// (get) Token: 0x06004BF8 RID: 19448 RVA: 0x001AA628 File Offset: 0x001A8828
	// (set) Token: 0x06004BF9 RID: 19449 RVA: 0x001AA630 File Offset: 0x001A8830
	public Vector3 CurrentScale { get; set; }

	// Token: 0x17000B2A RID: 2858
	// (get) Token: 0x06004BFA RID: 19450 RVA: 0x001AA639 File Offset: 0x001A8839
	// (set) Token: 0x06004BFB RID: 19451 RVA: 0x001AA641 File Offset: 0x001A8841
	public Vector3 CurrentPosition { get; set; }

	// Token: 0x17000B2B RID: 2859
	// (get) Token: 0x06004BFC RID: 19452 RVA: 0x001AA64A File Offset: 0x001A884A
	// (set) Token: 0x06004BFD RID: 19453 RVA: 0x001AA651 File Offset: 0x001A8851
	public static bool IsDropsShouldMove { get; set; }

	// Token: 0x06004BFE RID: 19454 RVA: 0x001AA659 File Offset: 0x001A8859
	public GClass987(AnimationCurve scaleCurve, Action<GClass987> callback, Material dropMateral, float aspect)
	{
		this.ScaleCurve = scaleCurve;
		this.Action_0 = callback;
		this.Material_0 = dropMateral;
		this.Float_3 = 1f / aspect;
	}

	// Token: 0x06004BFF RID: 19455 RVA: 0x003AFB68 File Offset: 0x003ADD68
	public void Use(float amount, float intensity, Vector3 localPosition)
	{
		this._isActive = true;
		this.Float_0 = 0f;
		this._initialScale = UnityEngine.Random.Range(this.Scale.x, this.Scale.y);
		this.Bool_0 = (GClass987.IsDropsShouldMove && UnityEngine.Random.Range(0.1f, 1f) < 0.35f);
		this.Float_1 = amount;
		this.Float_2 = intensity;
		this.CurrentPosition = localPosition;
	}

	// Token: 0x06004C00 RID: 19456 RVA: 0x003AFBE4 File Offset: 0x003ADDE4
	public void UpdateDrop(float dt)
	{
		if (!this._isActive)
		{
			return;
		}
		Vector2 vector = Vector2.one * this.ScaleCurve.Evaluate(this.Float_0) * this._initialScale * this.Float_1 * this.Float_2 * 0.5f;
		this.CurrentScale = new Vector3(vector.x * this.Float_3, vector.y, 1f);
		this.Float_0 += dt / this.Lifetime;
		if (this.Bool_0 && this.Float_0 > 0.55f)
		{
			this.CurrentPosition += Vector3.up * (-Time.deltaTime / UnityEngine.Random.Range(2f, 5f));
			this.CurrentScale = new Vector3(this.CurrentScale.x * 0.75f, this.CurrentScale.y, 1f);
		}
		if (this.Float_0 > 1f && this.Action_0 != null && this._isActive)
		{
			this._isActive = false;
			this.Action_0(this);
		}
	}

	// Token: 0x06004C01 RID: 19457 RVA: 0x003AFD1C File Offset: 0x003ADF1C
	public void Draw()
	{
		this.Material_0.SetPass(0);
		float x = this.CurrentPosition.x - this.CurrentScale.x;
		float x2 = this.CurrentPosition.x + this.CurrentScale.x;
		float y = -this.CurrentPosition.y - this.CurrentScale.y;
		float y2 = -this.CurrentPosition.y + this.CurrentScale.y;
		GL.Begin(7);
		this.Material_0.SetPass(0);
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(x, y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(x2, y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(x2, y2, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(x, y2, 0f);
		GL.End();
	}

	// Token: 0x04004321 RID: 17185
	public AnimationCurve ScaleCurve;

	// Token: 0x04004322 RID: 17186
	public float Lifetime = 1f;

	// Token: 0x04004323 RID: 17187
	[NonSerialized]
	public float Float_0;

	// Token: 0x04004324 RID: 17188
	[NonSerialized]
	public Action<GClass987> Action_0;

	// Token: 0x04004325 RID: 17189
	public static float _maxScale = 0.9f;

	// Token: 0x04004326 RID: 17190
	public float _initialScale;

	// Token: 0x04004327 RID: 17191
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04004328 RID: 17192
	public bool _isActive;

	// Token: 0x04004329 RID: 17193
	public Vector2 Scale;

	// Token: 0x0400432A RID: 17194
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400432B RID: 17195
	[NonSerialized]
	public float Float_1;

	// Token: 0x0400432C RID: 17196
	[NonSerialized]
	public float Float_2;

	// Token: 0x0400432D RID: 17197
	[NonSerialized]
	public Material Material_0;

	// Token: 0x0400432E RID: 17198
	[NonSerialized]
	public float Float_3;

	// Token: 0x0400432F RID: 17199
	[CompilerGenerated]
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04004330 RID: 17200
	[CompilerGenerated]
	[NonSerialized]
	public static bool Bool_1;
}
