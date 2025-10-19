using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000883 RID: 2179
public class TextureDecalsPainter : MonoBehaviour
{
	// Token: 0x060046C0 RID: 18112 RVA: 0x0038C4A8 File Offset: 0x0038A6A8
	public void Awake()
	{
		this.list_0 = new List<TextureDecalsPainter.GStruct67>();
		this.material_0 = new Material(this._drawInterceptionShader);
		this.material_1 = new Material(this._blitShader);
		this.renderTexture_0 = new RenderTexture((int)this._renderTexDimension, (int)this._renderTexDimension, (int)this._renderTexDepthSize)
		{
			name = "TextureDecalsPainter _renderTargetTex"
		};
		this.renderTexture_1 = new RenderTexture((int)this._renderTexDimension, (int)this._renderTexDimension, (int)this._renderTexDepthSize)
		{
			name = "TextureDecalsPainter _tmpTex"
		};
		this.commandBuffer_0 = new CommandBuffer
		{
			name = "TextureDecalsPainter Buffer"
		};
		this.gclass835_0 = new GClass835<RenderTexture>(128, new Func<RenderTexture>(this.method_0), null, new Action<RenderTexture>(this.method_1));
	}

	// Token: 0x060046C1 RID: 18113 RVA: 0x0038C574 File Offset: 0x0038A774
	public RenderTexture method_0()
	{
		RenderTexture renderTexture = new RenderTexture((int)this._renderTexDimension, (int)this._renderTexDimension, (int)this._renderTexDepthSize);
		renderTexture.name = "TextureDecalsPainter rendererDecalTex " + TextureDecalsPainter.int_1++.ToString();
		renderTexture.useMipMap = false;
		renderTexture.Create();
		return renderTexture;
	}

	// Token: 0x060046C2 RID: 18114 RVA: 0x001A6B28 File Offset: 0x001A4D28
	public void method_1(RenderTexture rendererDecalTex)
	{
		rendererDecalTex.Release();
		GClass972.SafeDestroy(rendererDecalTex);
	}

	// Token: 0x060046C3 RID: 18115 RVA: 0x0038C5CC File Offset: 0x0038A7CC
	public void Update()
	{
		if (this.list_0.Count == 0)
		{
			return;
		}
		int num = Mathf.Min(this.list_0.Count, TextureDecalsPainter.int_0);
		for (int i = 0; i < num; i++)
		{
			TextureDecalsPainter.GStruct67 gstruct = this.list_0[0];
			if (gstruct.HasToSetShaderVars)
			{
				this.method_2(gstruct.Point, -gstruct.Normal);
			}
			if (gstruct.HasToSetTexture)
			{
				this.material_0.SetTexture(TextureDecalsPainter.int_3, gstruct.Texture);
			}
			this.DrawDecal(gstruct.Renderer);
			this.list_0.Remove(gstruct);
		}
	}

	// Token: 0x060046C4 RID: 18116 RVA: 0x0038C66C File Offset: 0x0038A86C
	public void DrawDecal(Renderer objRenderer)
	{
		RenderTexture renderTexture;
		if (!this.dictionary_0.TryGetValue(objRenderer, out renderTexture))
		{
			renderTexture = this.gclass835_0.Withdraw();
			objRenderer.PreventMaterialChangeInEditor();
			Material material = objRenderer.material;
			material.SetTexture(TextureDecalsPainter.int_4, renderTexture);
			material.SetFloat(TextureDecalsPainter.int_5, 1f);
			this.dictionary_0.Add(objRenderer, renderTexture);
		}
		this.commandBuffer_0.Clear();
		this.commandBuffer_0.SetRenderTarget(this.renderTexture_0);
		this.commandBuffer_0.ClearRenderTarget(true, true, new Color(0f, 0f, 0f, 0f));
		this.commandBuffer_0.DrawRenderer(objRenderer, this.material_0);
		this.material_1.SetTexture(TextureDecalsPainter.int_6, renderTexture);
		this.commandBuffer_0.Blit(this.renderTexture_0, this.renderTexture_1, this.material_1);
		this.commandBuffer_0.Blit(this.renderTexture_1, renderTexture);
		Graphics.ExecuteCommandBuffer(this.commandBuffer_0);
	}

	// Token: 0x060046C5 RID: 18117 RVA: 0x0038C778 File Offset: 0x0038A978
	public void method_2(Vector3 point, Vector3 normal)
	{
		Vector4 vector = normal.normalized;
		float num = Mathf.Abs(Vector3.Dot(vector, Vector3.up));
		Vector4 vector2 = Vector3.Cross(vector, (num > 0.999f) ? Vector3.right : Vector3.up).normalized;
		Vector4 value = Vector3.Cross(vector, vector2).normalized;
		float w = UnityEngine.Random.Range(this._decalSize.x, this._decalSize.y);
		vector2.w = w;
		vector.w = this._projectorHeight;
		value.w = w;
		this.material_0.SetVector(TextureDecalsPainter.int_7, vector2);
		this.material_0.SetVector(TextureDecalsPainter.int_8, vector);
		this.material_0.SetVector(TextureDecalsPainter.int_9, value);
		this.material_0.SetVector(TextureDecalsPainter.int_10, point);
	}

	// Token: 0x060046C6 RID: 18118 RVA: 0x001A6B36 File Offset: 0x001A4D36
	public Texture2D method_3(EDecalTextureType type)
	{
		switch (type)
		{
		case EDecalTextureType.Fabric:
			return this._backDecalTexture;
		case EDecalTextureType.Metal:
			return this._vestDecalTexture;
		case EDecalTextureType.Blood:
			return this._bloodDecalTexture;
		default:
			return this._backDecalTexture;
		}
	}

	// Token: 0x060046C7 RID: 18119 RVA: 0x0038C87C File Offset: 0x0038AA7C
	public void DrawDecal(List<BodyRendererDataStruct> renderers, Vector3 point, Vector3 normal)
	{
		int num = 0;
		foreach (BodyRendererDataStruct bodyRendererDataStruct in renderers)
		{
			Texture2D texture = this.method_3(bodyRendererDataStruct.DecalType);
			int num2 = 0;
			for (int i = 0; i < bodyRendererDataStruct.Renderers.Length; i++)
			{
				Renderer objRenderer = bodyRendererDataStruct.Renderers[i];
				if (this.method_5(objRenderer))
				{
					bool hasToSetShaderVars = num == 0;
					bool hasToSetTexture = num2 == 0;
					this.method_4(objRenderer, point, normal, texture, hasToSetShaderVars, hasToSetTexture);
					num++;
					num2++;
				}
			}
		}
	}

	// Token: 0x060046C8 RID: 18120 RVA: 0x0038C928 File Offset: 0x0038AB28
	public void method_4(Renderer objRenderer, Vector3 point, Vector3 normal, Texture2D texture, bool hasToSetShaderVars, bool hasToSetTexture)
	{
		TextureDecalsPainter.GStruct67 item = new TextureDecalsPainter.GStruct67
		{
			Renderer = objRenderer,
			Point = point,
			Normal = normal,
			Texture = texture,
			HasToSetShaderVars = hasToSetShaderVars,
			HasToSetTexture = hasToSetTexture
		};
		this.list_0.Add(item);
	}

	// Token: 0x060046C9 RID: 18121 RVA: 0x001A6B65 File Offset: 0x001A4D65
	public bool method_5(Renderer objRenderer)
	{
		return objRenderer.enabled && objRenderer.isVisible && objRenderer.gameObject.activeSelf && objRenderer.material.shader.name.Contains("_Decal");
	}

	// Token: 0x060046CA RID: 18122 RVA: 0x0038C980 File Offset: 0x0038AB80
	public void OnDestroy()
	{
		foreach (RenderTexture rendererDecalTex in this.dictionary_0.Values)
		{
			this.method_1(rendererDecalTex);
		}
		this.dictionary_0.Clear();
		this.gclass835_0.Dispose();
		if (this.renderTexture_0 != null)
		{
			this.renderTexture_0.Release();
			GClass972.SafeDestroy(this.renderTexture_0);
			this.renderTexture_0 = null;
		}
		if (this.renderTexture_1 != null)
		{
			this.renderTexture_1.Release();
			GClass972.SafeDestroy(this.renderTexture_1);
			this.renderTexture_1 = null;
		}
	}

	// Token: 0x060046CB RID: 18123 RVA: 0x001A6BA0 File Offset: 0x001A4DA0
	public void Clear()
	{
		this.list_0.Clear();
	}

	// Token: 0x04003B2E RID: 15150
	[Header("Render textures settings")]
	[SerializeField]
	private PowOfTwoDimensions _renderTexDimension = PowOfTwoDimensions._256;

	// Token: 0x04003B2F RID: 15151
	[SerializeField]
	private DepthSize _renderTexDepthSize;

	// Token: 0x04003B30 RID: 15152
	[Header("Shaders")]
	[SerializeField]
	private Shader _drawInterceptionShader;

	// Token: 0x04003B31 RID: 15153
	[SerializeField]
	private Shader _blitShader;

	// Token: 0x04003B32 RID: 15154
	[Header("Textures")]
	[SerializeField]
	private Texture2D _bloodDecalTexture;

	// Token: 0x04003B33 RID: 15155
	[SerializeField]
	private Texture2D _vestDecalTexture;

	// Token: 0x04003B34 RID: 15156
	[SerializeField]
	private Texture2D _backDecalTexture;

	// Token: 0x04003B35 RID: 15157
	[Header("Decal settings")]
	[SerializeField]
	private float _projectorHeight = 0.2f;

	// Token: 0x04003B36 RID: 15158
	[SerializeField]
	[GAttribute6(0f, 0.5f, -1f)]
	private Vector2 _decalSize = new Vector2(0.1f, 0.17f);

	// Token: 0x04003B37 RID: 15159
	private Material material_0;

	// Token: 0x04003B38 RID: 15160
	private Material material_1;

	// Token: 0x04003B39 RID: 15161
	private RenderTexture renderTexture_0;

	// Token: 0x04003B3A RID: 15162
	private RenderTexture renderTexture_1;

	// Token: 0x04003B3B RID: 15163
	private CommandBuffer commandBuffer_0;

	// Token: 0x04003B3C RID: 15164
	private Dictionary<Renderer, RenderTexture> dictionary_0 = new Dictionary<Renderer, RenderTexture>(20);

	// Token: 0x04003B3D RID: 15165
	private List<TextureDecalsPainter.GStruct67> list_0 = new List<TextureDecalsPainter.GStruct67>(20);

	// Token: 0x04003B3E RID: 15166
	private static readonly int int_0 = 20;

	// Token: 0x04003B3F RID: 15167
	private static int int_1 = 0;

	// Token: 0x04003B40 RID: 15168
	private const int int_2 = 128;

	// Token: 0x04003B41 RID: 15169
	private GClass835<RenderTexture> gclass835_0;

	// Token: 0x04003B42 RID: 15170
	private static readonly int int_3 = Shader.PropertyToID("_Decal");

	// Token: 0x04003B43 RID: 15171
	private static readonly int int_4 = Shader.PropertyToID("_DecalsTex");

	// Token: 0x04003B44 RID: 15172
	private static readonly int int_5 = Shader.PropertyToID("_DecalPower");

	// Token: 0x04003B45 RID: 15173
	private static readonly int int_6 = Shader.PropertyToID("_ObjectDecalTexture");

	// Token: 0x04003B46 RID: 15174
	private static readonly int int_7 = Shader.PropertyToID("_Right");

	// Token: 0x04003B47 RID: 15175
	private static readonly int int_8 = Shader.PropertyToID("_Up");

	// Token: 0x04003B48 RID: 15176
	private static readonly int int_9 = Shader.PropertyToID("_Fwd");

	// Token: 0x04003B49 RID: 15177
	private static readonly int int_10 = Shader.PropertyToID("_Point");

	// Token: 0x0200254D RID: 9549
	public struct GStruct67
	{
		// Token: 0x0400DBD4 RID: 56276
		public Renderer Renderer;

		// Token: 0x0400DBD5 RID: 56277
		public Vector3 Point;

		// Token: 0x0400DBD6 RID: 56278
		public Vector3 Normal;

		// Token: 0x0400DBD7 RID: 56279
		public Texture2D Texture;

		// Token: 0x0400DBD8 RID: 56280
		public bool HasToSetShaderVars;

		// Token: 0x0400DBD9 RID: 56281
		public bool HasToSetTexture;
	}
}
