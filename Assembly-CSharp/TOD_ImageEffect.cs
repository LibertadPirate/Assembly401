using System;
using UnityEngine;
using UnityEngine.Rendering.PostProcessing;

// Token: 0x020000AD RID: 173
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public abstract class TOD_ImageEffect : MonoBehaviour
{
	// Token: 0x17000150 RID: 336
	// (get) Token: 0x0600040E RID: 1038 RVA: 0x001782E6 File Offset: 0x001764E6
	// (set) Token: 0x0600040F RID: 1039 RVA: 0x001782EE File Offset: 0x001764EE
	public TOD_Sky Sky
	{
		get
		{
			return this.tod_Sky_0;
		}
		set
		{
			this.tod_Sky_0 = value;
		}
	}

	// Token: 0x06000410 RID: 1040 RVA: 0x002770C0 File Offset: 0x002752C0
	public Material CreateMaterial(Shader shader)
	{
		if (!shader)
		{
			Debug.Log("Missing shader in " + this.ToString());
			base.enabled = false;
			return null;
		}
		if (!shader.isSupported)
		{
			Debug.LogError(string.Concat(new string[]
			{
				"The shader ",
				shader.ToString(),
				" on effect ",
				this.ToString(),
				" is not supported on this platform!"
			}));
			base.enabled = false;
			return null;
		}
		return new Material(shader)
		{
			hideFlags = HideFlags.DontSave
		};
	}

	// Token: 0x06000411 RID: 1041 RVA: 0x0027714C File Offset: 0x0027534C
	public void Awake()
	{
		this.bool_0 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth);
		this.bool_1 = SystemInfo.SupportsRenderTextureFormat(RuntimeUtilities.defaultHDRRenderTextureFormat);
		if (!this.cam)
		{
			this.cam = base.GetComponent<Camera>();
		}
		if (!this.tod_Sky_0)
		{
			this.tod_Sky_0 = MonoBehaviourSingleton<TOD_Sky>.Instance;
		}
	}

	// Token: 0x06000412 RID: 1042 RVA: 0x002771A8 File Offset: 0x002753A8
	public bool CheckSupport(bool needDepth = false, bool needHdr = false)
	{
		if (!this.cam)
		{
			return false;
		}
		if (!this.tod_Sky_0 || !this.tod_Sky_0.Initialized)
		{
			return false;
		}
		if (!SystemInfo.supportsImageEffects)
		{
			Debug.LogWarning("The image effect " + this.ToString() + " has been disabled as it's not supported on the current platform.");
			base.enabled = false;
			return false;
		}
		if (needDepth && !this.bool_0)
		{
			Debug.LogWarning("The image effect " + this.ToString() + " has been disabled as it requires a depth texture.");
			base.enabled = false;
			return false;
		}
		if (needHdr && !this.bool_1)
		{
			Debug.LogWarning("The image effect " + this.ToString() + " has been disabled as it requires HDR.");
			base.enabled = false;
			return false;
		}
		if (needDepth)
		{
			this.cam.depthTextureMode |= DepthTextureMode.Depth;
		}
		if (needHdr)
		{
			this.cam.allowHDR = true;
		}
		return true;
	}

	// Token: 0x06000413 RID: 1043 RVA: 0x00277294 File Offset: 0x00275494
	public void DrawBorder(RenderTexture dest, Material material)
	{
		RenderTexture.active = dest;
		bool flag = true;
		GL.PushMatrix();
		GL.LoadOrtho();
		for (int i = 0; i < material.passCount; i++)
		{
			material.SetPass(i);
			float y;
			float y2;
			if (flag)
			{
				y = 1f;
				y2 = 0f;
			}
			else
			{
				y = 0f;
				y2 = 1f;
			}
			float x = 0f;
			float x2 = 0f + 1f / ((float)dest.width * 1f);
			float y3 = 0f;
			float y4 = 1f;
			GL.Begin(7);
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x2, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x2, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x, y4, 0.1f);
			float x3 = 1f - 1f / ((float)dest.width * 1f);
			x2 = 1f;
			y3 = 0f;
			y4 = 1f;
			GL.TexCoord2(0f, y);
			GL.Vertex3(x3, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x2, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x2, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x3, y4, 0.1f);
			float x4 = 0f;
			x2 = 1f;
			y3 = 0f;
			y4 = 0f + 1f / ((float)dest.height * 1f);
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x2, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x2, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x4, y4, 0.1f);
			float x5 = 0f;
			x2 = 1f;
			y3 = 1f - 1f / ((float)dest.height * 1f);
			y4 = 1f;
			GL.TexCoord2(0f, y);
			GL.Vertex3(0f, y3, 0.1f);
			GL.TexCoord2(1f, y);
			GL.Vertex3(x2, y3, 0.1f);
			GL.TexCoord2(1f, y2);
			GL.Vertex3(x2, y4, 0.1f);
			GL.TexCoord2(0f, y2);
			GL.Vertex3(x5, y4, 0.1f);
			GL.End();
		}
		GL.PopMatrix();
	}

	// Token: 0x06000414 RID: 1044 RVA: 0x0027753C File Offset: 0x0027573C
	public void CustomBlit(RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr = 0)
	{
		RenderTexture.active = dest;
		fxMaterial.SetTexture(TOD_ImageEffect.int_0, source);
		GL.PushMatrix();
		GL.LoadOrtho();
		fxMaterial.SetPass(passNr);
		GL.Begin(7);
		GL.MultiTexCoord2(0, 0f, 0f);
		GL.Vertex3(0f, 0f, 3f);
		GL.MultiTexCoord2(0, 1f, 0f);
		GL.Vertex3(1f, 0f, 2f);
		GL.MultiTexCoord2(0, 1f, 1f);
		GL.Vertex3(1f, 1f, 1f);
		GL.MultiTexCoord2(0, 0f, 1f);
		GL.Vertex3(0f, 1f, 0f);
		GL.End();
		GL.PopMatrix();
	}

	// Token: 0x06000415 RID: 1045 RVA: 0x001782F7 File Offset: 0x001764F7
	public TOD_ImageEffect()
	{
	}

	// Token: 0x04000381 RID: 897
	private static readonly int int_0 = Shader.PropertyToID("_MainTex");

	// Token: 0x04000382 RID: 898
	protected Camera cam;

	// Token: 0x04000383 RID: 899
	private TOD_Sky tod_Sky_0;

	// Token: 0x04000384 RID: 900
	private bool bool_0;

	// Token: 0x04000385 RID: 901
	private bool bool_1;
}
