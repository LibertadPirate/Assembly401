using System;
using UnityEngine;

// Token: 0x0200088F RID: 2191
[RequireComponent(typeof(Camera))]
public class InventoryBlur : MonoBehaviour
{
	// Token: 0x06004739 RID: 18233 RVA: 0x001A714F File Offset: 0x001A534F
	public void Awake()
	{
		this._value = 0f;
		this.bool_0 = false;
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x0600473A RID: 18234 RVA: 0x001A716F File Offset: 0x001A536F
	public void Enable(float time = 0.5f)
	{
		this.bool_0 = true;
		this.float_0 = time;
	}

	// Token: 0x0600473B RID: 18235 RVA: 0x001A717F File Offset: 0x001A537F
	public void Disable()
	{
		this.bool_0 = false;
	}

	// Token: 0x0600473C RID: 18236 RVA: 0x0038E970 File Offset: 0x0038CB70
	public void Update()
	{
		if (this.bool_0)
		{
			this._value = Mathf.Clamp01(this._value + Time.deltaTime / this.float_0);
			return;
		}
		this._value = Mathf.Clamp01(this._value - Time.deltaTime / this.float_0);
		if (this._value < Mathf.Epsilon)
		{
			this._value = 0f;
			base.enabled = false;
		}
	}

	// Token: 0x0600473D RID: 18237 RVA: 0x0038E9E4 File Offset: 0x0038CBE4
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		if (this._value < Mathf.Epsilon)
		{
			if (this.ssaapropagator_0 != null)
			{
				this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
			}
			Graphics.Blit(source, destination);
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
		this._material.SetTexture(InventoryBlur.int_0, temporary);
		this._material.SetFloat(InventoryBlur.int_1, this._value);
		Graphics.Blit(source, destination, this._material);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x04003BB7 RID: 15287
	[Header("Blur Setup")]
	[SerializeField]
	[Range(0f, 1f)]
	private float _value;

	// Token: 0x04003BB8 RID: 15288
	[SerializeField]
	private Material _material;

	// Token: 0x04003BB9 RID: 15289
	[SerializeField]
	private InventoryBlur.Dimensions _upsampleTexDimension = InventoryBlur.Dimensions._512;

	// Token: 0x04003BBA RID: 15290
	[SerializeField]
	private InventoryBlur.Dimensions _downsampleTexDimension = InventoryBlur.Dimensions._256;

	// Token: 0x04003BBB RID: 15291
	[SerializeField]
	[Range(1f, 8f)]
	private int _blurCount = 4;

	// Token: 0x04003BBC RID: 15292
	private float float_0;

	// Token: 0x04003BBD RID: 15293
	private bool bool_0;

	// Token: 0x04003BBE RID: 15294
	private static readonly int int_0 = Shader.PropertyToID("_BlurTex");

	// Token: 0x04003BBF RID: 15295
	private static readonly int int_1 = Shader.PropertyToID("_Value");

	// Token: 0x04003BC0 RID: 15296
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x02002552 RID: 9554
	[Serializable]
	public enum Dimensions
	{
		// Token: 0x0400DBEE RID: 56302
		_128 = 128,
		// Token: 0x0400DBEF RID: 56303
		_256 = 256,
		// Token: 0x0400DBF0 RID: 56304
		_512 = 512,
		// Token: 0x0400DBF1 RID: 56305
		_1024 = 1024,
		// Token: 0x0400DBF2 RID: 56306
		_2048 = 2048
	}
}
