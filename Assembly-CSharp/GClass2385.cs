using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02001312 RID: 4882
public abstract class GClass2385
{
	// Token: 0x06009CC0 RID: 40128 RVA: 0x001DFF42 File Offset: 0x001DE142
	public static void SafeDestroy(UnityEngine.Object obj)
	{
		if (obj != null)
		{
			UnityEngine.Object.Destroy(obj);
		}
	}

	// Token: 0x06009CC1 RID: 40129 RVA: 0x004D7A40 File Offset: 0x004D5C40
	public static Color EvaluateLightColor(Light light)
	{
		Color color = light.color.linear * light.intensity;
		if (light.useColorTemperature)
		{
			color *= Mathf.CorrelatedColorTemperatureToRGB(light.colorTemperature);
		}
		return color;
	}

	// Token: 0x06009CC2 RID: 40130 RVA: 0x001DFF53 File Offset: 0x001DE153
	public static void SetKeyword(CommandBuffer cmd, string keyword, bool state)
	{
		if (state)
		{
			cmd.EnableShaderKeyword(keyword);
			return;
		}
		cmd.DisableShaderKeyword(keyword);
	}

	// Token: 0x06009CC3 RID: 40131 RVA: 0x001DFF67 File Offset: 0x001DE167
	public static void SetKeyword(Material material, string keyword, bool state)
	{
		if (state)
		{
			material.EnableKeyword(keyword);
			return;
		}
		material.DisableKeyword(keyword);
	}

	// Token: 0x06009CC4 RID: 40132 RVA: 0x004D7A84 File Offset: 0x004D5C84
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, int mipLevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
	{
		GClass2385.SetRenderTarget(cmd, colorBuffer, depthBuffer, false, false, Color.clear, mipLevel, cubemapFace, depthSlice);
	}

	// Token: 0x06009CC5 RID: 40133 RVA: 0x001DFF7B File Offset: 0x001DE17B
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier rtId, int mipLevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
	{
		GClass2385.SetRenderTarget(cmd, rtId, false, false, Color.clear, mipLevel, cubemapFace, depthSlice);
	}

	// Token: 0x06009CC6 RID: 40134 RVA: 0x004D7AA8 File Offset: 0x004D5CA8
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] rtColor, RenderTargetIdentifier rtDepth, int mipLevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
	{
		GClass2385.SetRenderTarget(cmd, rtColor, rtDepth, false, false, Color.clear, mipLevel, cubemapFace, depthSlice);
	}

	// Token: 0x06009CC7 RID: 40135 RVA: 0x001DFF8F File Offset: 0x001DE18F
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier rtId, bool isClearDepth, bool isClearColor, Color clearColor, int mipLevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
	{
		depthSlice = GClass2385.smethod_0(depthSlice, cubemapFace);
		cmd.SetRenderTarget(rtId, mipLevel, cubemapFace, depthSlice);
		GClass2385.ClearRenderTarget(cmd, isClearDepth, isClearColor, clearColor);
	}

	// Token: 0x06009CC8 RID: 40136 RVA: 0x001DFFB5 File Offset: 0x001DE1B5
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier colorBuffer, RenderTargetIdentifier depthBuffer, bool isClearDepth, bool isClearColor, Color clearColor, int miplevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
	{
		depthSlice = GClass2385.smethod_0(depthSlice, cubemapFace);
		cmd.SetRenderTarget(colorBuffer, depthBuffer, miplevel, cubemapFace, depthSlice);
		GClass2385.ClearRenderTarget(cmd, isClearDepth, isClearColor, clearColor);
	}

	// Token: 0x06009CC9 RID: 40137 RVA: 0x001DFFDD File Offset: 0x001DE1DD
	public static void SetRenderTarget(CommandBuffer cmd, RenderTargetIdentifier[] rtColor, RenderTargetIdentifier rtDepth, bool isClearDepth, bool isClearColor, Color clearColor, int mipLevel = 0, CubemapFace cubemapFace = CubemapFace.Unknown, int depthSlice = -1)
	{
		depthSlice = GClass2385.smethod_0(depthSlice, cubemapFace);
		cmd.SetRenderTarget(rtColor, rtDepth, mipLevel, cubemapFace, depthSlice);
		GClass2385.ClearRenderTarget(cmd, isClearDepth, isClearColor, clearColor);
	}

	// Token: 0x06009CCA RID: 40138 RVA: 0x001E0005 File Offset: 0x001DE205
	public static void ClearRenderTarget(CommandBuffer cmd, bool isClearDepth, bool isClearColor, Color clearColor)
	{
		if (isClearColor || isClearDepth)
		{
			cmd.ClearRenderTarget(isClearDepth, isClearColor, clearColor, 1f);
		}
	}

	// Token: 0x06009CCB RID: 40139 RVA: 0x001E001A File Offset: 0x001DE21A
	public static int smethod_0(int depthSlice, CubemapFace cubemapFace)
	{
		if (depthSlice == -1 && cubemapFace != CubemapFace.Unknown)
		{
			depthSlice = 0;
		}
		return depthSlice;
	}

	// Token: 0x06009CCC RID: 40140 RVA: 0x001E002A File Offset: 0x001DE22A
	public static void DrawFullScreen(CommandBuffer cmd, Material material, MaterialPropertyBlock block, int pass)
	{
		cmd.DrawProcedural(Matrix4x4.identity, material, pass, MeshTopology.Triangles, 3, 1, block);
	}

	// Token: 0x06009CCD RID: 40141 RVA: 0x001E003D File Offset: 0x001DE23D
	public static void SetKeyword(ComputeShader computeShader, string keyword, bool state)
	{
		computeShader.SetBool(keyword, state);
	}

	// Token: 0x06009CCE RID: 40142 RVA: 0x001E0047 File Offset: 0x001DE247
	public static Material CreateEngineMaterial(Shader shader)
	{
		return new Material(shader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	// Token: 0x06009CCF RID: 40143 RVA: 0x001E0057 File Offset: 0x001DE257
	public static float ProjectionMatrixAspect(in Matrix4x4 matrix)
	{
		return -matrix.m11 / matrix.m00;
	}

	// Token: 0x06009CD0 RID: 40144 RVA: 0x004D7ACC File Offset: 0x004D5CCC
	public static Matrix4x4 ComputePixelCoordToWorldSpaceViewDirectionMatrix(Matrix4x4 proj, Matrix4x4 view, Camera camera, Vector4 resolution, float aspect = -1f)
	{
		float verticalFoV = camera.GetGateFittedFieldOfView() * 0.017453292f;
		if (!camera.usePhysicalProperties)
		{
			verticalFoV = Mathf.Atan(-1f / proj[1, 1]) * 2f;
		}
		Vector2 gateFittedLensShift = camera.GetGateFittedLensShift();
		return GClass2385.smethod_1(verticalFoV, gateFittedLensShift, resolution, view, false, aspect, camera.orthographic);
	}

	// Token: 0x06009CD1 RID: 40145 RVA: 0x004D7B24 File Offset: 0x004D5D24
	public static Matrix4x4 smethod_1(float verticalFoV, Vector2 lensShift, Vector4 screenSize, Matrix4x4 worldToViewMatrix, bool renderToCubemap, float aspectRatio = -1f, bool isOrthographic = false)
	{
		Matrix4x4 rhs;
		if (isOrthographic)
		{
			rhs = new Matrix4x4(new Vector4(-2f * screenSize.z, 0f, 0f, 0f), new Vector4(0f, -2f * screenSize.w, 0f, 0f), new Vector4(1f, 1f, -1f, 0f), new Vector4(0f, 0f, 0f, 0f));
		}
		else
		{
			aspectRatio = ((aspectRatio < 0f) ? (screenSize.x * screenSize.w) : aspectRatio);
			float num = Mathf.Tan(0.5f * verticalFoV);
			float num2 = (1f - 2f * lensShift.y) * num;
			float num3 = -2f * screenSize.w * num;
			float x = (1f - 2f * lensShift.x) * num * aspectRatio;
			float x2 = -2f * screenSize.z * num * aspectRatio;
			if (renderToCubemap)
			{
				num3 = -num3;
				num2 = -num2;
			}
			rhs = new Matrix4x4(new Vector4(x2, 0f, 0f, 0f), new Vector4(0f, num3, 0f, 0f), new Vector4(x, num2, -1f, 0f), new Vector4(0f, 0f, 0f, 1f));
		}
		Vector4 column = new Vector4(0f, 0f, 0f, 1f);
		worldToViewMatrix.SetColumn(3, column);
		worldToViewMatrix.SetRow(2, -worldToViewMatrix.GetRow(2));
		return Matrix4x4.Transpose(worldToViewMatrix.transpose * rhs);
	}

	// Token: 0x06009CD2 RID: 40146 RVA: 0x004D7CE4 File Offset: 0x004D5EE4
	public static float ConvertEv100ToExposure(float ev100)
	{
		float num = GClass2385.Single_0 * Mathf.Pow(2f, ev100);
		return 1f / num;
	}

	// Token: 0x17001744 RID: 5956
	// (get) Token: 0x06009CD3 RID: 40147 RVA: 0x001E0067 File Offset: 0x001DE267
	public static float Single_0
	{
		get
		{
			return 1.2f;
		}
	}

	// Token: 0x04007F58 RID: 32600
	[NonSerialized]
	public const float Float_0 = 0.65f;

	// Token: 0x02002CBD RID: 11453
	public class GClass2386<T> : IDisposable where T : new()
	{
		// Token: 0x060131B8 RID: 78264 RVA: 0x006B3158 File Offset: 0x006B1358
		public GClass2386(Action<T> onGet = null, Action<T> onRelease = null, int initialCapacity = 10)
		{
			this.Stack_0 = new Stack<T>(initialCapacity);
			this.Action_0 = onGet;
			this.Action_1 = onRelease;
			for (int i = 0; i < initialCapacity; i++)
			{
				this.Stack_0.Push(Activator.CreateInstance<T>());
			}
		}

		// Token: 0x060131B9 RID: 78265 RVA: 0x006B31A4 File Offset: 0x006B13A4
		public T Get()
		{
			T t = (this.Stack_0.Count > 0) ? this.Stack_0.Pop() : Activator.CreateInstance<T>();
			Action<T> action_ = this.Action_0;
			if (action_ != null)
			{
				action_(t);
			}
			return t;
		}

		// Token: 0x060131BA RID: 78266 RVA: 0x002479BC File Offset: 0x00245BBC
		public void Release(T obj)
		{
			Action<T> action_ = this.Action_1;
			if (action_ != null)
			{
				action_(obj);
			}
			this.Stack_0.Push(obj);
		}

		// Token: 0x060131BB RID: 78267 RVA: 0x006B31E8 File Offset: 0x006B13E8
		public void Dispose()
		{
			foreach (T obj in this.Stack_0)
			{
				Action<T> action_ = this.Action_1;
				if (action_ != null)
				{
					action_(obj);
				}
			}
			this.Stack_0.Clear();
		}

		// Token: 0x0400FB78 RID: 64376
		[NonSerialized]
		public Stack<T> Stack_0;

		// Token: 0x0400FB79 RID: 64377
		[NonSerialized]
		public Action<T> Action_0;

		// Token: 0x0400FB7A RID: 64378
		[NonSerialized]
		public Action<T> Action_1;
	}
}
