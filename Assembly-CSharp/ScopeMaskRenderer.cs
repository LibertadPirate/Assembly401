using System;
using System.Collections.Generic;
using EFT.CameraControl;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020008DF RID: 2271
[ExecuteInEditMode]
public class ScopeMaskRenderer : MonoBehaviour
{
	// Token: 0x17000ADF RID: 2783
	// (get) Token: 0x06004988 RID: 18824 RVA: 0x001A8C43 File Offset: 0x001A6E43
	public OpticSight OpticSight_0
	{
		get
		{
			return CameraClass.Instance.OpticCameraManager.CurrentOpticSight;
		}
	}

	// Token: 0x06004989 RID: 18825 RVA: 0x003A0728 File Offset: 0x0039E928
	public void Awake()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		CollimatorSight.OnCollimatorEnabled += this.method_0;
		CollimatorSight.OnCollimatorDisabled += this.method_1;
		CollimatorSight.OnCollimatorUpdated += this.method_2;
		this.method_3();
	}

	// Token: 0x0600498A RID: 18826 RVA: 0x003A0790 File Offset: 0x0039E990
	public void OnDestroy()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_4));
		CollimatorSight.OnCollimatorEnabled -= this.method_0;
		CollimatorSight.OnCollimatorDisabled -= this.method_1;
		CollimatorSight.OnCollimatorUpdated -= this.method_2;
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
	}

	// Token: 0x0600498B RID: 18827 RVA: 0x001A8C54 File Offset: 0x001A6E54
	public void method_0(CollimatorSight collimatorSight)
	{
		this.hashSet_0.Add(collimatorSight);
	}

	// Token: 0x0600498C RID: 18828 RVA: 0x001A8C63 File Offset: 0x001A6E63
	public void method_1(CollimatorSight collimatorSight)
	{
		this.hashSet_0.Remove(collimatorSight);
	}

	// Token: 0x0600498D RID: 18829 RVA: 0x001A8C72 File Offset: 0x001A6E72
	public void method_2(CollimatorSight collimatorSight)
	{
		if (!collimatorSight.isActiveAndEnabled)
		{
			return;
		}
		this.collimatorSight_0 = collimatorSight;
	}

	// Token: 0x0600498E RID: 18830 RVA: 0x003A080C File Offset: 0x0039EA0C
	public void method_3()
	{
		this.hashSet_0 = new HashSet<CollimatorSight>();
		if (this.shader_0 == null)
		{
			this.shader_0 = GClass872.Find("Hidden/ScopeMask");
		}
		if (this.material_0 == null)
		{
			this.material_0 = new Material(this.shader_0);
			this.material_0.SetColor(ScopeMaskRenderer.int_1, ScopeMaskRenderer.color_0);
		}
		if (this.material_1 == null)
		{
			this.material_1 = new Material(this.shader_0);
			this.material_1.SetColor(ScopeMaskRenderer.int_1, ScopeMaskRenderer.color_1);
		}
		if (this.shader_1 == null)
		{
			this.shader_1 = GClass872.Find("CW FX/Collimator");
		}
		if (this.material_2 == null)
		{
			this.material_2 = new Material(this.shader_1);
		}
		Shader.SetGlobalTexture(ScopeMaskRenderer.int_0, Texture2D.blackTexture);
	}

	// Token: 0x0600498F RID: 18831 RVA: 0x003A08F8 File Offset: 0x0039EAF8
	public void method_4(Camera currentCamera)
	{
		if (currentCamera == null)
		{
			return;
		}
		if (CameraClass.Instance.Camera != currentCamera)
		{
			return;
		}
		CommandBuffer commandBuffer;
		if (this.gclass1001_0.UpdateOnPreCullRender(out commandBuffer))
		{
			commandBuffer.Clear();
			this.method_5(commandBuffer, currentCamera, this.gclass1001_0.GetSSAAComponent());
		}
	}

	// Token: 0x06004990 RID: 18832 RVA: 0x001A8C84 File Offset: 0x001A6E84
	public void method_5(CommandBuffer buffer, Camera currentCamera, SSAA ssaa)
	{
		this.method_6(currentCamera, ssaa);
		this.method_7(buffer);
		this.method_9(buffer, currentCamera);
		this.method_10(buffer);
		this.method_8(buffer);
		Shader.SetGlobalTexture(ScopeMaskRenderer.int_0, this.renderTexture_0);
	}

	// Token: 0x06004991 RID: 18833 RVA: 0x003A094C File Offset: 0x0039EB4C
	public void method_6(Camera currentCamera, SSAA ssaa)
	{
		int num = ssaa ? ssaa.GetInputWidth() : currentCamera.pixelWidth;
		if (num == 0)
		{
			num = currentCamera.pixelWidth;
		}
		int num2 = ssaa ? ssaa.GetInputHeight() : currentCamera.pixelHeight;
		if (num2 == 0)
		{
			num2 = currentCamera.pixelHeight;
		}
		if (this.renderTexture_0 == null)
		{
			this.method_11(currentCamera, num, num2);
		}
		if (this.renderTexture_0.width != num || this.renderTexture_0.height != num2)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
			this.method_11(currentCamera, num, num2);
		}
	}

	// Token: 0x06004992 RID: 18834 RVA: 0x001A8CBB File Offset: 0x001A6EBB
	public void method_7(CommandBuffer buffer)
	{
		buffer.SetRenderTarget(this.renderTexture_0, BuiltinRenderTextureType.CameraTarget);
		buffer.ClearRenderTarget(false, true, Color.black);
	}

	// Token: 0x06004993 RID: 18835 RVA: 0x003A09E4 File Offset: 0x0039EBE4
	public void method_8(CommandBuffer buffer)
	{
		this.material_0.SetColor(ScopeMaskRenderer.int_1, ScopeMaskRenderer.color_0);
		OpticSight opticSight_ = this.OpticSight_0;
		Renderer renderer = (opticSight_ != null) ? opticSight_.LensRenderer : null;
		if (renderer != null)
		{
			buffer.DrawRenderer(renderer, this.material_0, 0, 0);
		}
	}

	// Token: 0x06004994 RID: 18836 RVA: 0x003A0A34 File Offset: 0x0039EC34
	public void method_9(CommandBuffer buffer, Camera currentCamera)
	{
		this.material_1.SetColor(ScopeMaskRenderer.int_1, ScopeMaskRenderer.color_1);
		Vector3 position = currentCamera.transform.position;
		foreach (CollimatorSight collimatorSight in this.hashSet_0)
		{
			Vector3 position2 = collimatorSight.CollimatorMeshRenderer.transform.position;
			if (Vector3.SqrMagnitude(position - position2) <= ScopeMaskRenderer.float_0)
			{
				buffer.DrawRenderer(collimatorSight.CollimatorMeshRenderer, this.material_1);
			}
		}
	}

	// Token: 0x06004995 RID: 18837 RVA: 0x003A0AD8 File Offset: 0x0039ECD8
	public void method_10(CommandBuffer buffer)
	{
		if (this.collimatorSight_0 != null)
		{
			this.material_2.CopyPropertiesFromMaterial(this.collimatorSight_0.CollimatorMaterial);
			this.material_2.SetColor(ScopeMaskRenderer.int_1, ScopeMaskRenderer.color_2);
			buffer.DrawRenderer(this.collimatorSight_0.CollimatorMeshRenderer, this.material_2);
		}
	}

	// Token: 0x06004996 RID: 18838 RVA: 0x001A8CE1 File Offset: 0x001A6EE1
	public void method_11(Camera currentCamera, int width, int height)
	{
		this.renderTexture_0 = new RenderTexture(width, height, 0, RenderTextureFormat.ARGB32)
		{
			name = "ScopeMask _maskTexture " + currentCamera.name
		};
	}

	// Token: 0x04003F5F RID: 16223
	private readonly GClass1001 gclass1001_0 = new GClass1001("Scope Mask", CameraEvent.BeforeGBuffer);

	// Token: 0x04003F60 RID: 16224
	private Shader shader_0;

	// Token: 0x04003F61 RID: 16225
	private Material material_0;

	// Token: 0x04003F62 RID: 16226
	private Material material_1;

	// Token: 0x04003F63 RID: 16227
	private Shader shader_1;

	// Token: 0x04003F64 RID: 16228
	private Material material_2;

	// Token: 0x04003F65 RID: 16229
	private RenderTexture renderTexture_0;

	// Token: 0x04003F66 RID: 16230
	private CollimatorSight collimatorSight_0;

	// Token: 0x04003F67 RID: 16231
	private HashSet<CollimatorSight> hashSet_0 = new HashSet<CollimatorSight>();

	// Token: 0x04003F68 RID: 16232
	private static readonly Color color_0 = Color.red;

	// Token: 0x04003F69 RID: 16233
	private static readonly Color color_1 = Color.blue;

	// Token: 0x04003F6A RID: 16234
	private static readonly Color color_2 = Color.green;

	// Token: 0x04003F6B RID: 16235
	private static readonly float float_0 = 9f;

	// Token: 0x04003F6C RID: 16236
	private static readonly int int_0 = Shader.PropertyToID("_ScopeMask");

	// Token: 0x04003F6D RID: 16237
	private static readonly int int_1 = Shader.PropertyToID("_Color");
}
