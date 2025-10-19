using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020006F7 RID: 1783
public class Class500
{
	// Token: 0x06003AAD RID: 15021 RVA: 0x00354244 File Offset: 0x00352444
	public void RebuildMeshIfNeeded(int width, int height, float spriteRelativeScaleX, float spriteRelativeScaleY, ref Mesh[] meshes)
	{
		if (this.Int_0 == width && this.Int_1 == height && this.Float_0 == spriteRelativeScaleX && this.Float_1 == spriteRelativeScaleY && meshes != null)
		{
			return;
		}
		if (meshes != null)
		{
			Mesh[] array = meshes;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array[i], true);
			}
		}
		meshes = null;
		this.BuildMeshes(width, height, spriteRelativeScaleX, spriteRelativeScaleY, ref meshes);
	}

	// Token: 0x06003AAE RID: 15022 RVA: 0x003542B0 File Offset: 0x003524B0
	public void BuildMeshes(int width, int height, float spriteRelativeScaleX, float spriteRelativeScaleY, ref Mesh[] meshes)
	{
		int num = 10833;
		int num2 = width * height;
		int num3 = Mathf.CeilToInt(1f * (float)num2 / 10833f);
		meshes = new Mesh[num3];
		int num4 = num2;
		this.Int_0 = width;
		this.Int_1 = height;
		this.Float_0 = spriteRelativeScaleX;
		this.Float_1 = spriteRelativeScaleY;
		int num5 = 0;
		for (int i = 0; i < num3; i++)
		{
			Mesh mesh = new Mesh();
			mesh.hideFlags = HideFlags.HideAndDontSave;
			int num6 = num4;
			if (num4 > num)
			{
				num6 = num;
			}
			num4 -= num6;
			Vector3[] vertices = new Vector3[num6 * 4];
			int[] triangles = new int[num6 * 6];
			Vector2[] array = new Vector2[num6 * 4];
			Vector2[] array2 = new Vector2[num6 * 4];
			Vector3[] normals = new Vector3[num6 * 4];
			Color[] colors = new Color[num6 * 4];
			float num7 = this.Float_0 * (float)width;
			float num8 = this.Float_1 * (float)height;
			for (int j = 0; j < num6; j++)
			{
				int num9 = num5 % width;
				int num10 = (num5 - num9) / width;
				this.SetupSprite(j, num9, num10, vertices, triangles, array, array2, normals, colors, new Vector2((float)num9 / (float)width, 1f - (float)num10 / (float)height), num7 * 0.5f, num8 * 0.5f);
				num5++;
			}
			mesh.vertices = vertices;
			mesh.triangles = triangles;
			mesh.colors = colors;
			mesh.uv = array;
			mesh.uv2 = array2;
			mesh.normals = normals;
			mesh.RecalculateBounds();
			mesh.UploadMeshData(true);
			meshes[i] = mesh;
		}
	}

	// Token: 0x06003AAF RID: 15023 RVA: 0x00354448 File Offset: 0x00352648
	public void Clear(ref Mesh[] meshes)
	{
		if (meshes != null)
		{
			Mesh[] array = meshes;
			for (int i = 0; i < array.Length; i++)
			{
				UnityEngine.Object.DestroyImmediate(array[i], true);
			}
		}
		meshes = null;
	}

	// Token: 0x06003AB0 RID: 15024 RVA: 0x0019E669 File Offset: 0x0019C869
	public void SetTexture(Texture2D texture)
	{
		this.Texture2D_0 = texture;
		this.Material_0.SetTexture(Class500.Int_2, this.Texture2D_0);
	}

	// Token: 0x06003AB1 RID: 15025 RVA: 0x0019E688 File Offset: 0x0019C888
	public void SetMaterial(Material flareMaterial)
	{
		this.Material_0 = flareMaterial;
	}

	// Token: 0x06003AB2 RID: 15026 RVA: 0x00354478 File Offset: 0x00352678
	public void RenderFlare(CommandBuffer _cmdBuf, RenderTexture brightPixels, RenderTexture destination, float intensity, ref Mesh[] meshes)
	{
		RenderTexture active = RenderTexture.active;
		if (_cmdBuf != null)
		{
			_cmdBuf.SetRenderTarget(destination);
			_cmdBuf.ClearRenderTarget(true, true, Color.black);
		}
		else
		{
			RenderTexture.active = destination;
			GL.Clear(true, true, Color.black);
		}
		Matrix4x4 value = Matrix4x4.Ortho(0f, (float)this.Int_0, 0f, (float)this.Int_1, -1f, 1f);
		this.Material_0.SetMatrix(Class500.Int_3, value);
		this.Material_0.SetTexture(Class500.Int_4, brightPixels);
		this.Material_0.SetFloat(Class500.Int_5, intensity);
		if (this.Material_0.SetPass(0))
		{
			for (int i = 0; i < meshes.Length; i++)
			{
				if (_cmdBuf != null)
				{
					_cmdBuf.DrawMesh(meshes[i], Matrix4x4.identity, this.Material_0);
				}
				else
				{
					Graphics.DrawMeshNow(meshes[i], Matrix4x4.identity);
				}
			}
		}
		else
		{
			Debug.LogError("Can't render flare mesh");
		}
		RenderTexture.active = active;
		if (_cmdBuf != null)
		{
			_cmdBuf.SetRenderTarget(active);
		}
	}

	// Token: 0x06003AB3 RID: 15027 RVA: 0x00354580 File Offset: 0x00352780
	public void SetupSprite(int idx, int x, int y, Vector3[] vertices, int[] triangles, Vector2[] uv0, Vector2[] uv1, Vector3[] normals, Color[] colors, Vector2 targetPixelUV, float halfWidth, float halfHeight)
	{
		int num = idx * 4;
		int num2 = idx * 6;
		triangles[num2] = num;
		triangles[num2 + 1] = num + 2;
		triangles[num2 + 2] = num + 1;
		triangles[num2 + 3] = num + 2;
		triangles[num2 + 4] = num + 3;
		triangles[num2 + 5] = num + 1;
		vertices[num] = new Vector3(-halfWidth + (float)x, -halfHeight + (float)y, 0f);
		vertices[num + 1] = new Vector3(halfWidth + (float)x, -halfHeight + (float)y, 0f);
		vertices[num + 2] = new Vector3(-halfWidth + (float)x, halfHeight + (float)y, 0f);
		vertices[num + 3] = new Vector3(halfWidth + (float)x, halfHeight + (float)y, 0f);
		colors[num] = new Color(-halfWidth / (float)this.Int_0 + targetPixelUV.x, -halfHeight * -1f / (float)this.Int_1 + targetPixelUV.y, 0f, 0f);
		colors[num + 1] = new Color(halfWidth / (float)this.Int_0 + targetPixelUV.x, -halfHeight * -1f / (float)this.Int_1 + targetPixelUV.y, 0f, 0f);
		colors[num + 2] = new Color(-halfWidth / (float)this.Int_0 + targetPixelUV.x, halfHeight * -1f / (float)this.Int_1 + targetPixelUV.y, 0f, 0f);
		colors[num + 3] = new Color(halfWidth / (float)this.Int_0 + targetPixelUV.x, halfHeight * -1f / (float)this.Int_1 + targetPixelUV.y, 0f, 0f);
		normals[num] = -Vector3.forward;
		normals[num + 1] = -Vector3.forward;
		normals[num + 2] = -Vector3.forward;
		normals[num + 3] = -Vector3.forward;
		uv0[num] = new Vector2(0f, 0f);
		uv0[num + 1] = new Vector2(1f, 0f);
		uv0[num + 2] = new Vector2(0f, 1f);
		uv0[num + 3] = new Vector2(1f, 1f);
		uv1[num] = targetPixelUV;
		uv1[num + 1] = targetPixelUV;
		uv1[num + 2] = targetPixelUV;
		uv1[num + 3] = targetPixelUV;
	}

	// Token: 0x04002EE0 RID: 12000
	[NonSerialized]
	public Texture2D Texture2D_0;

	// Token: 0x04002EE1 RID: 12001
	[NonSerialized]
	public Material Material_0;

	// Token: 0x04002EE2 RID: 12002
	[NonSerialized]
	public int Int_0;

	// Token: 0x04002EE3 RID: 12003
	[NonSerialized]
	public int Int_1;

	// Token: 0x04002EE4 RID: 12004
	[NonSerialized]
	public float Float_0;

	// Token: 0x04002EE5 RID: 12005
	[NonSerialized]
	public float Float_1;

	// Token: 0x04002EE6 RID: 12006
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_MainTex");

	// Token: 0x04002EE7 RID: 12007
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_FlareProj");

	// Token: 0x04002EE8 RID: 12008
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_BrightTexture");

	// Token: 0x04002EE9 RID: 12009
	[NonSerialized]
	public static int Int_5 = Shader.PropertyToID("_Intensity");
}
