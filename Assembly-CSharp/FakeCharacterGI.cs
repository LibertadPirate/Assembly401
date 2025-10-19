using System;
using UnityEngine;

// Token: 0x0200088C RID: 2188
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class FakeCharacterGI : MonoBehaviour
{
	// Token: 0x06004724 RID: 18212 RVA: 0x001A7004 File Offset: 0x001A5204
	public void Awake()
	{
		this.camera_0 = base.GetComponent<Camera>();
		this.method_1();
	}

	// Token: 0x06004725 RID: 18213 RVA: 0x001A7018 File Offset: 0x001A5218
	public void OnValidate()
	{
		this.method_1();
	}

	// Token: 0x06004726 RID: 18214 RVA: 0x0038E590 File Offset: 0x0038C790
	[ImageEffectOpaque]
	public void OnRenderImage(RenderTexture src, RenderTexture dest)
	{
		Matrix4x4 cameraToWorldMatrix = this.camera_0.cameraToWorldMatrix;
		this.method_0().SetMatrix(FakeCharacterGI.int_0, cameraToWorldMatrix);
		Graphics.Blit(src, dest, this.method_0());
	}

	// Token: 0x06004727 RID: 18215 RVA: 0x0038E5C8 File Offset: 0x0038C7C8
	public Material method_0()
	{
		if (this.material_0 != null)
		{
			return this.material_0;
		}
		return this.material_0 = new Material(this.FakeCharacterGIShader);
	}

	// Token: 0x06004728 RID: 18216 RVA: 0x0038E600 File Offset: 0x0038C800
	public void method_1()
	{
		Material material = this.method_0();
		material.SetColor(FakeCharacterGI.int_1, this.GIColor);
		material.SetVector(FakeCharacterGI.int_2, this.GIDirection);
		material.SetFloat(FakeCharacterGI.int_3, this.GIPower);
		material.SetColor(FakeCharacterGI.int_4, this.SkylightColor);
		material.SetVector(FakeCharacterGI.int_5, this.SkylightDirection);
		material.SetFloat(FakeCharacterGI.int_6, this.SkylightPower);
	}

	// Token: 0x04003B94 RID: 15252
	public Shader FakeCharacterGIShader;

	// Token: 0x04003B95 RID: 15253
	public Color GIColor;

	// Token: 0x04003B96 RID: 15254
	public Vector3 GIDirection;

	// Token: 0x04003B97 RID: 15255
	public float GIPower;

	// Token: 0x04003B98 RID: 15256
	public Color SkylightColor;

	// Token: 0x04003B99 RID: 15257
	public Vector3 SkylightDirection;

	// Token: 0x04003B9A RID: 15258
	public float SkylightPower;

	// Token: 0x04003B9B RID: 15259
	private Material material_0;

	// Token: 0x04003B9C RID: 15260
	private Camera camera_0;

	// Token: 0x04003B9D RID: 15261
	private static readonly int int_0 = Shader.PropertyToID("_InverseView");

	// Token: 0x04003B9E RID: 15262
	private static readonly int int_1 = Shader.PropertyToID("_GIColor");

	// Token: 0x04003B9F RID: 15263
	private static readonly int int_2 = Shader.PropertyToID("_GIDirection");

	// Token: 0x04003BA0 RID: 15264
	private static readonly int int_3 = Shader.PropertyToID("_GIPower");

	// Token: 0x04003BA1 RID: 15265
	private static readonly int int_4 = Shader.PropertyToID("_SkylightColor");

	// Token: 0x04003BA2 RID: 15266
	private static readonly int int_5 = Shader.PropertyToID("_SkylightDirection");

	// Token: 0x04003BA3 RID: 15267
	private static readonly int int_6 = Shader.PropertyToID("_SkylightPower");
}
