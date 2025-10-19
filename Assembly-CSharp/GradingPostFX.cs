using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000893 RID: 2195
[ExecuteInEditMode]
public class GradingPostFX : MonoBehaviour
{
	// Token: 0x140000E5 RID: 229
	// (add) Token: 0x06004769 RID: 18281 RVA: 0x00391BC0 File Offset: 0x0038FDC0
	// (remove) Token: 0x0600476A RID: 18282 RVA: 0x00391BF8 File Offset: 0x0038FDF8
	public event Action OnAfterDestroy
	{
		[CompilerGenerated]
		add
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = this.action_0;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange<Action>(ref this.action_0, value2, action2);
			}
			while (action != action2);
		}
	}

	// Token: 0x0600476B RID: 18283 RVA: 0x00391C30 File Offset: 0x0038FE30
	public void Awake()
	{
		this.camera_0 = base.GetComponent<Camera>();
		this.ssaa_0 = base.GetComponent<SSAA>();
		this.cc_Sharpen_0 = this.camera_0.GetComponent<CC_Sharpen>();
		this.method_9(this.method_0(), this.method_1());
		this.method_8();
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x0600476C RID: 18284 RVA: 0x001A7305 File Offset: 0x001A5505
	public void OnDestroy()
	{
		this.method_10();
		Action action = this.action_0;
		if (action == null)
		{
			return;
		}
		action();
	}

	// Token: 0x0600476D RID: 18285 RVA: 0x00391C8C File Offset: 0x0038FE8C
	public int method_0()
	{
		int num = this.camera_0 ? this.camera_0.pixelWidth : Screen.width;
		if (this.ssaa_0 != null)
		{
			num = ((this.ssaa_0.GetOutputWidth() > 0) ? this.ssaa_0.GetOutputWidth() : num);
		}
		return num;
	}

	// Token: 0x0600476E RID: 18286 RVA: 0x00391CE8 File Offset: 0x0038FEE8
	public int method_1()
	{
		int num = this.camera_0 ? this.camera_0.pixelHeight : Screen.height;
		if (this.ssaa_0 != null)
		{
			num = ((this.ssaa_0.GetOutputHeight() > 0) ? this.ssaa_0.GetOutputHeight() : num);
		}
		return num;
	}

	// Token: 0x0600476F RID: 18287 RVA: 0x00391D44 File Offset: 0x0038FF44
	public virtual void Update()
	{
		int num = this.method_0();
		int num2 = this.method_1();
		if (this.ssaa_0 != null)
		{
			num = this.ssaa_0.GetOutputWidth();
			num2 = this.ssaa_0.GetOutputHeight();
		}
		if (this.renderTexture_1 == null || this.renderTexture_1.width != num || this.renderTexture_1.height != num2)
		{
			this.method_9(num, num2);
		}
	}

	// Token: 0x06004770 RID: 18288 RVA: 0x00391DB8 File Offset: 0x0038FFB8
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		Graphics.Blit(source, this.renderTexture_1);
		this.method_2();
		this.method_5();
		if (this.float_5 > 0f)
		{
			this.method_6();
		}
		if (this.float_0 > 0f)
		{
			this.method_4();
		}
		if (this.filter_0 != CC_Vintage.Filter.None)
		{
			this.method_7();
		}
		if (this.colorBlindMode_0 != GradingPostFX.ColorBlindMode.None)
		{
			this.method_3();
		}
		Graphics.Blit(this.renderTexture_1, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06004771 RID: 18289 RVA: 0x001A731D File Offset: 0x001A551D
	public void UpdateClarityStrength(float coef)
	{
		this.float_0 = Mathf.Lerp(this.vector2_0.x, this.vector2_0.y, coef);
		this.material_0.SetFloat(GradingPostFX.int_2, this.float_0);
	}

	// Token: 0x06004772 RID: 18290 RVA: 0x001A7357 File Offset: 0x001A5557
	public void UpdateTechnicolorBrightness(float coef)
	{
		this.float_1 = Mathf.Lerp(this.vector2_1.x, this.vector2_1.y, coef);
		this.material_0.SetFloat(GradingPostFX.int_3, this.float_1);
	}

	// Token: 0x06004773 RID: 18291 RVA: 0x001A7391 File Offset: 0x001A5591
	public void UpdateTechnicolorSaturation(float coef)
	{
		this.float_2 = Mathf.Lerp(this.vector2_2.x, this.vector2_2.y, coef);
		this.material_0.SetFloat(GradingPostFX.int_4, this.float_2);
	}

	// Token: 0x06004774 RID: 18292 RVA: 0x001A73CB File Offset: 0x001A55CB
	public void UpdateColourfullness(float coef)
	{
		this.float_3 = Mathf.Lerp(this.vector2_4.x, this.vector2_4.y, coef);
		this.material_0.SetFloat(GradingPostFX.int_5, this.float_3);
	}

	// Token: 0x06004775 RID: 18293 RVA: 0x001A7405 File Offset: 0x001A5605
	public void UpdateLumaSharpenStrength(float coef)
	{
		this.float_4 = Mathf.Lerp(this.vector2_5.x, this.vector2_5.y, coef);
		this.material_0.SetFloat(GradingPostFX.int_6, this.float_4);
	}

	// Token: 0x06004776 RID: 18294 RVA: 0x001A743F File Offset: 0x001A563F
	public void UpdateAdaptiveSharpenStrength(float coef)
	{
		this.float_5 = Mathf.Lerp(this.vector2_6.x, this.vector2_6.y, coef);
		this.material_0.SetFloat(GradingPostFX.int_7, this.float_5);
	}

	// Token: 0x06004777 RID: 18295 RVA: 0x00391E70 File Offset: 0x00390070
	public void SetColorBlindMode(GradingPostFX.ColorBlindMode colorBlindMode)
	{
		this.colorBlindMode_0 = colorBlindMode;
		this.method_11(this.method_12(this.colorBlindMode_0));
		this.material_0.SetTexture(GradingPostFX.int_9, this.texture3D_0);
		if (this.texture3D_0 != null)
		{
			int width = this.texture3D_0.width;
			this.material_0.SetFloat(GradingPostFX.int_10, (float)(width - 1) / (1f * (float)width));
			this.material_0.SetFloat(GradingPostFX.int_11, 1f / (2f * (float)width));
		}
	}

	// Token: 0x06004778 RID: 18296 RVA: 0x001A7479 File Offset: 0x001A5679
	public void UpdateColorBlindAmount(float coef)
	{
		this.float_6 = coef;
		this.material_0.SetFloat(GradingPostFX.int_12, this.float_6);
	}

	// Token: 0x06004779 RID: 18297 RVA: 0x00391F04 File Offset: 0x00390104
	public void SetFilter(CC_Vintage.Filter filter)
	{
		this.filter_0 = filter;
		if (this.filter_0 == CC_Vintage.Filter.None)
		{
			this.texture2D_0 = null;
		}
		else
		{
			this.texture2D_0 = GClass861.Load<Texture2D>("Instagram/" + filter.ToString());
		}
		this.material_0.SetTexture(GradingPostFX.int_13, this.texture2D_0);
	}

	// Token: 0x0600477A RID: 18298 RVA: 0x001A7498 File Offset: 0x001A5698
	public void UpdateFilterAmount(float coef)
	{
		this.float_7 = coef;
		this.material_0.SetFloat(GradingPostFX.int_14, this.float_7);
	}

	// Token: 0x0600477B RID: 18299 RVA: 0x00391F64 File Offset: 0x00390164
	public void method_2()
	{
		if (this.cc_Sharpen_0 == null)
		{
			return;
		}
		float t = Mathf.Clamp01(this.cc_Sharpen_0.WeatherDesaturate);
		float value = Mathf.Lerp(this.vector2_3.x, this.vector2_3.y, t);
		this.material_0.SetFloat(GradingPostFX.int_8, value);
	}

	// Token: 0x0600477C RID: 18300 RVA: 0x001A74B7 File Offset: 0x001A56B7
	public void method_3()
	{
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_0, this.material_0, 7);
		Graphics.CopyTexture(this.renderTexture_0, this.renderTexture_1);
	}

	// Token: 0x0600477D RID: 18301 RVA: 0x00391FC0 File Offset: 0x003901C0
	public void method_4()
	{
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_2, this.material_0, 1);
		DebugGraphics.Blit(this.renderTexture_2, this.renderTexture_3, this.material_0, 2);
		DebugGraphics.Blit(this.renderTexture_3, this.renderTexture_4, this.material_0, 3);
		this.material_0.SetTexture(GradingPostFX.int_0, this.renderTexture_4);
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_0, this.material_0, 4);
		Graphics.CopyTexture(this.renderTexture_0, this.renderTexture_1);
	}

	// Token: 0x0600477E RID: 18302 RVA: 0x001A74E2 File Offset: 0x001A56E2
	public void method_5()
	{
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_0, this.material_0, 0);
		Graphics.CopyTexture(this.renderTexture_0, this.renderTexture_1);
	}

	// Token: 0x0600477F RID: 18303 RVA: 0x00392054 File Offset: 0x00390254
	public void method_6()
	{
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_5, this.material_0, 5);
		this.material_0.SetTexture(GradingPostFX.int_1, this.renderTexture_5);
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_0, this.material_0, 6);
		Graphics.CopyTexture(this.renderTexture_0, this.renderTexture_1);
	}

	// Token: 0x06004780 RID: 18304 RVA: 0x001A750D File Offset: 0x001A570D
	public void method_7()
	{
		DebugGraphics.Blit(this.renderTexture_1, this.renderTexture_0, this.material_0, 8);
		Graphics.CopyTexture(this.renderTexture_0, this.renderTexture_1);
	}

	// Token: 0x06004781 RID: 18305 RVA: 0x001A7538 File Offset: 0x001A5738
	public void method_8()
	{
		this.material_0 = new Material(this._shader);
	}

	// Token: 0x06004782 RID: 18306 RVA: 0x003920B8 File Offset: 0x003902B8
	public void method_9(int cameraWidth, int cameraHeight)
	{
		int width = (int)((float)cameraWidth * 0.5f);
		int height = (int)((float)cameraHeight * 0.5f);
		int width2 = (int)((float)cameraWidth * 0.25f);
		int height2 = (int)((float)cameraHeight * 0.25f);
		RenderTexture renderTexture = this.renderTexture_0;
		if (renderTexture != null)
		{
			renderTexture.Release();
		}
		this.renderTexture_0 = new RenderTexture(cameraWidth, cameraHeight, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
		RenderTexture renderTexture2 = this.renderTexture_1;
		if (renderTexture2 != null)
		{
			renderTexture2.Release();
		}
		this.renderTexture_1 = new RenderTexture(cameraWidth, cameraHeight, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default);
		RenderTexture renderTexture3 = this.renderTexture_2;
		if (renderTexture3 != null)
		{
			renderTexture3.Release();
		}
		this.renderTexture_2 = new RenderTexture(width, height, 24, RenderTextureFormat.R8, RenderTextureReadWrite.Default);
		RenderTexture renderTexture4 = this.renderTexture_3;
		if (renderTexture4 != null)
		{
			renderTexture4.Release();
		}
		this.renderTexture_3 = new RenderTexture(width, height, 24, RenderTextureFormat.R8, RenderTextureReadWrite.Default);
		RenderTexture renderTexture5 = this.renderTexture_4;
		if (renderTexture5 != null)
		{
			renderTexture5.Release();
		}
		this.renderTexture_4 = new RenderTexture(width2, height2, 24, RenderTextureFormat.R8, RenderTextureReadWrite.Default);
		RenderTexture renderTexture6 = this.renderTexture_5;
		if (renderTexture6 != null)
		{
			renderTexture6.Release();
		}
		this.renderTexture_5 = new RenderTexture(cameraWidth, cameraHeight, 24, RenderTextureFormat.RG32, RenderTextureReadWrite.Default);
	}

	// Token: 0x06004783 RID: 18307 RVA: 0x003921C0 File Offset: 0x003903C0
	public void method_10()
	{
		if (this.material_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.material_0);
		}
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_0);
		}
		if (this.renderTexture_1 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_1);
		}
		if (this.renderTexture_2 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_2);
		}
		if (this.renderTexture_3 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_3);
		}
		if (this.renderTexture_4 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_4);
		}
		if (this.renderTexture_5 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.renderTexture_5);
		}
		if (this.texture3D_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.texture3D_0);
		}
	}

	// Token: 0x06004784 RID: 18308 RVA: 0x00392298 File Offset: 0x00390498
	public void method_11(Texture2D texture)
	{
		if (this.texture3D_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.texture3D_0);
		}
		if (texture == null)
		{
			return;
		}
		int num = texture.width * texture.height;
		num = texture.height;
		Color[] pixels = texture.GetPixels();
		Color[] array = new Color[pixels.Length];
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					int num2 = num - j - 1;
					array[i + j * num + k * num * num] = pixels[k * num + i + num2 * num * num];
				}
			}
		}
		if (this.texture3D_0)
		{
			UnityEngine.Object.DestroyImmediate(this.texture3D_0);
		}
		this.texture3D_0 = new Texture3D(num, num, num, TextureFormat.ARGB32, false);
		this.texture3D_0.SetPixels(array);
		this.texture3D_0.Apply();
	}

	// Token: 0x06004785 RID: 18309 RVA: 0x00392388 File Offset: 0x00390588
	public Texture2D method_12(GradingPostFX.ColorBlindMode colorBlindMode)
	{
		GradingPostFX.Class615 @class = new GradingPostFX.Class615();
		@class.colorBlindMode = colorBlindMode;
		return this._colorBlindTextures.First(new Func<GradingPostFX.ColorBlindConnector, bool>(@class.method_0)).Texture;
	}

	// Token: 0x04003C82 RID: 15490
	[SerializeField]
	private Shader _shader;

	// Token: 0x04003C83 RID: 15491
	[SerializeField]
	private List<GradingPostFX.ColorBlindConnector> _colorBlindTextures = new List<GradingPostFX.ColorBlindConnector>();

	// Token: 0x04003C84 RID: 15492
	private Camera camera_0;

	// Token: 0x04003C85 RID: 15493
	private SSAA ssaa_0;

	// Token: 0x04003C86 RID: 15494
	private Material material_0;

	// Token: 0x04003C87 RID: 15495
	private RenderTexture renderTexture_0;

	// Token: 0x04003C88 RID: 15496
	private RenderTexture renderTexture_1;

	// Token: 0x04003C89 RID: 15497
	private RenderTexture renderTexture_2;

	// Token: 0x04003C8A RID: 15498
	private RenderTexture renderTexture_3;

	// Token: 0x04003C8B RID: 15499
	private RenderTexture renderTexture_4;

	// Token: 0x04003C8C RID: 15500
	private RenderTexture renderTexture_5;

	// Token: 0x04003C8D RID: 15501
	private Texture3D texture3D_0;

	// Token: 0x04003C8E RID: 15502
	private float float_0;

	// Token: 0x04003C8F RID: 15503
	private float float_1;

	// Token: 0x04003C90 RID: 15504
	private float float_2;

	// Token: 0x04003C91 RID: 15505
	private float float_3;

	// Token: 0x04003C92 RID: 15506
	private float float_4;

	// Token: 0x04003C93 RID: 15507
	private float float_5;

	// Token: 0x04003C94 RID: 15508
	private GradingPostFX.ColorBlindMode colorBlindMode_0;

	// Token: 0x04003C95 RID: 15509
	private float float_6;

	// Token: 0x04003C96 RID: 15510
	private CC_Vintage.Filter filter_0;

	// Token: 0x04003C97 RID: 15511
	private float float_7;

	// Token: 0x04003C98 RID: 15512
	private CC_Sharpen cc_Sharpen_0;

	// Token: 0x04003C99 RID: 15513
	private Texture2D texture2D_0;

	// Token: 0x04003C9A RID: 15514
	private readonly Vector2 vector2_0 = new Vector2(0f, 1f);

	// Token: 0x04003C9B RID: 15515
	private readonly Vector2 vector2_1 = new Vector2(0.75f, 1.25f);

	// Token: 0x04003C9C RID: 15516
	private readonly Vector2 vector2_2 = new Vector2(0.5f, 1.5f);

	// Token: 0x04003C9D RID: 15517
	private readonly Vector2 vector2_3 = new Vector2(0.8f, 2.2f);

	// Token: 0x04003C9E RID: 15518
	private readonly Vector2 vector2_4 = new Vector2(0f, 1f);

	// Token: 0x04003C9F RID: 15519
	private readonly Vector2 vector2_5 = new Vector2(0f, 1f);

	// Token: 0x04003CA0 RID: 15520
	private readonly Vector2 vector2_6 = new Vector2(0f, 1f);

	// Token: 0x04003CA1 RID: 15521
	private static readonly int int_0 = Shader.PropertyToID("_ClarityTex3");

	// Token: 0x04003CA2 RID: 15522
	private static readonly int int_1 = Shader.PropertyToID("_AdaptiveSharpen");

	// Token: 0x04003CA3 RID: 15523
	private static readonly int int_2 = Shader.PropertyToID("_ClarityStrength");

	// Token: 0x04003CA4 RID: 15524
	private static readonly int int_3 = Shader.PropertyToID("_Brightness");

	// Token: 0x04003CA5 RID: 15525
	private static readonly int int_4 = Shader.PropertyToID("_Saturation");

	// Token: 0x04003CA6 RID: 15526
	private static readonly int int_5 = Shader.PropertyToID("_Colourfulness");

	// Token: 0x04003CA7 RID: 15527
	private static readonly int int_6 = Shader.PropertyToID("_SharpStrength");

	// Token: 0x04003CA8 RID: 15528
	private static readonly int int_7 = Shader.PropertyToID("_CurveHeight");

	// Token: 0x04003CA9 RID: 15529
	private static readonly int int_8 = Shader.PropertyToID("_DesaturateMultiply");

	// Token: 0x04003CAA RID: 15530
	private static readonly int int_9 = Shader.PropertyToID("_ColorBlindTex");

	// Token: 0x04003CAB RID: 15531
	private static readonly int int_10 = Shader.PropertyToID("_ColorBlindScale");

	// Token: 0x04003CAC RID: 15532
	private static readonly int int_11 = Shader.PropertyToID("_ColorBlindOffset");

	// Token: 0x04003CAD RID: 15533
	private static readonly int int_12 = Shader.PropertyToID("_ColorBlindAmount");

	// Token: 0x04003CAE RID: 15534
	private static readonly int int_13 = Shader.PropertyToID("_LUTTex");

	// Token: 0x04003CAF RID: 15535
	private static readonly int int_14 = Shader.PropertyToID("_LUTAmount");

	// Token: 0x04003CB0 RID: 15536
	[CompilerGenerated]
	private Action action_0;

	// Token: 0x04003CB1 RID: 15537
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x02002556 RID: 9558
	public enum ColorBlindMode
	{
		// Token: 0x0400DC10 RID: 56336
		None,
		// Token: 0x0400DC11 RID: 56337
		Deuteranopia,
		// Token: 0x0400DC12 RID: 56338
		Tritanopia,
		// Token: 0x0400DC13 RID: 56339
		Protanopia
	}

	// Token: 0x02002557 RID: 9559
	[Serializable]
	public class ColorBlindConnector
	{
		// Token: 0x0400DC14 RID: 56340
		public GradingPostFX.ColorBlindMode ColorBlindMode;

		// Token: 0x0400DC15 RID: 56341
		public Texture2D Texture;
	}

	// Token: 0x02002558 RID: 9560
	[CompilerGenerated]
	public class Class615
	{
		// Token: 0x060116A7 RID: 71335 RVA: 0x00234FA2 File Offset: 0x002331A2
		public bool method_0(GradingPostFX.ColorBlindConnector colorBlindTexture)
		{
			return colorBlindTexture.ColorBlindMode == this.colorBlindMode;
		}

		// Token: 0x0400DC16 RID: 56342
		public GradingPostFX.ColorBlindMode colorBlindMode;
	}
}
