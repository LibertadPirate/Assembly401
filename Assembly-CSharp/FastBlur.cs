using System;
using UnityEngine;

// Token: 0x0200088D RID: 2189
[RequireComponent(typeof(Camera))]
public class FastBlur : MonoBehaviour
{
	// Token: 0x0600472B RID: 18219 RVA: 0x001A7028 File Offset: 0x001A5228
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x0600472C RID: 18220 RVA: 0x001A7036 File Offset: 0x001A5236
	public void Start()
	{
		this.animationCurve_0 = this._hitCurve;
	}

	// Token: 0x0600472D RID: 18221 RVA: 0x001A7044 File Offset: 0x001A5244
	public void Hit(float power)
	{
		if (this.bool_0)
		{
			return;
		}
		this.float_1 = 0f;
		this.float_0 = this._hitTime;
		this.animationCurve_0 = this._hitCurve;
		this.float_2 = power;
	}

	// Token: 0x0600472E RID: 18222 RVA: 0x001A7079 File Offset: 0x001A5279
	public void Die()
	{
		if (this.bool_0)
		{
			return;
		}
		this.float_1 = 0f;
		this.float_0 = this._deathTime;
		this.animationCurve_0 = this._deathCurve;
		this.bool_0 = true;
	}

	// Token: 0x0600472F RID: 18223 RVA: 0x001A70AE File Offset: 0x001A52AE
	public void Reset()
	{
		this.float_1 = 1f;
		this._value = 0f;
		this.bool_0 = false;
		this.animationCurve_0 = this._hitCurve;
	}

	// Token: 0x06004730 RID: 18224 RVA: 0x0038E6FC File Offset: 0x0038C8FC
	public void Update()
	{
		this.float_1 += Time.deltaTime;
		float num = Mathf.Clamp01(this.float_1 / this.float_0);
		this._value = this.animationCurve_0.Evaluate(num) * this.float_2;
		this._value = Mathf.Clamp01(this._value);
		if (num >= 1f)
		{
			base.enabled = false;
		}
	}

	// Token: 0x06004731 RID: 18225 RVA: 0x0038E768 File Offset: 0x0038C968
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		this.OnRenderImageImpl(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06004732 RID: 18226 RVA: 0x0038E7C0 File Offset: 0x0038C9C0
	public void OnRenderImageImpl(RenderTexture source, RenderTexture destanation)
	{
		if (Mathf.Abs(this._value) < Mathf.Epsilon)
		{
			GClass860.BlitOrCopy(source, destanation);
			return;
		}
		RenderTexture temporary = RenderTexture.GetTemporary((int)this._upsampleTexDimension, (int)this._upsampleTexDimension, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary((int)this._downsampleTexDimension, (int)this._downsampleTexDimension, 0);
		Graphics.Blit(source, temporary);
		for (int i = 0; i < this._blurCount; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		this._material.SetTexture(FastBlur.int_0, temporary);
		this._material.SetFloat(FastBlur.int_1, this._value);
		Graphics.Blit(source, destanation, this._material);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x04003BA4 RID: 15268
	[Header("Blur Setup")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _value;

	// Token: 0x04003BA5 RID: 15269
	[SerializeField]
	private Material _material;

	// Token: 0x04003BA6 RID: 15270
	[SerializeField]
	private FastBlur.Dimensions _upsampleTexDimension = FastBlur.Dimensions._512;

	// Token: 0x04003BA7 RID: 15271
	[SerializeField]
	private FastBlur.Dimensions _downsampleTexDimension = FastBlur.Dimensions._256;

	// Token: 0x04003BA8 RID: 15272
	[SerializeField]
	[Range(1f, 8f)]
	private int _blurCount = 4;

	// Token: 0x04003BA9 RID: 15273
	[Header("Hit")]
	[SerializeField]
	private float _hitTime = 0.5f;

	// Token: 0x04003BAA RID: 15274
	[SerializeField]
	private AnimationCurve _hitCurve;

	// Token: 0x04003BAB RID: 15275
	[Header("Death")]
	[SerializeField]
	private float _deathTime = 1.5f;

	// Token: 0x04003BAC RID: 15276
	[SerializeField]
	private AnimationCurve _deathCurve;

	// Token: 0x04003BAD RID: 15277
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x04003BAE RID: 15278
	private float float_0 = 1f;

	// Token: 0x04003BAF RID: 15279
	private float float_1 = 1f;

	// Token: 0x04003BB0 RID: 15280
	private AnimationCurve animationCurve_0;

	// Token: 0x04003BB1 RID: 15281
	private bool bool_0;

	// Token: 0x04003BB2 RID: 15282
	private float float_2;

	// Token: 0x04003BB3 RID: 15283
	private static readonly int int_0 = Shader.PropertyToID("_BlurTex");

	// Token: 0x04003BB4 RID: 15284
	private static readonly int int_1 = Shader.PropertyToID("_Value");

	// Token: 0x02002551 RID: 9553
	[Serializable]
	public enum Dimensions
	{
		// Token: 0x0400DBE8 RID: 56296
		_128 = 128,
		// Token: 0x0400DBE9 RID: 56297
		_256 = 256,
		// Token: 0x0400DBEA RID: 56298
		_512 = 512,
		// Token: 0x0400DBEB RID: 56299
		_1024 = 1024,
		// Token: 0x0400DBEC RID: 56300
		_2048 = 2048
	}
}
