using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x020008EA RID: 2282
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/SunOnGlass")]
public class SunOnGlass : MonoBehaviour
{
	// Token: 0x17000AE1 RID: 2785
	// (set) Token: 0x060049E1 RID: 18913 RVA: 0x003A2E10 File Offset: 0x003A1010
	public int Settings
	{
		set
		{
			switch (value)
			{
			case 0:
				this.bool_0 = false;
				this.bool_1 = false;
				this.bool_2 = true;
				return;
			case 1:
				this.bool_0 = false;
				this.bool_1 = true;
				this.bool_2 = true;
				return;
			case 2:
				this.bool_0 = true;
				this.bool_1 = true;
				this.bool_2 = true;
				return;
			default:
				this.bool_0 = true;
				this.bool_1 = true;
				this.bool_2 = true;
				return;
			}
		}
	}

	// Token: 0x060049E2 RID: 18914 RVA: 0x003A2E88 File Offset: 0x003A1088
	public void Start()
	{
		if (SystemInfo.supportsImageEffects && SystemInfo.graphicsShaderLevel >= 30)
		{
			if (this.ScreenShader == null)
			{
				Debug.Log("Shader are not set up! Disabling effect.");
				base.enabled = false;
			}
			this.camera_0 = base.GetComponent<Camera>();
			this.transform_0 = this.camera_0.transform;
			this.camera_0.depthTextureMode |= DepthTextureMode.Depth;
			this.SunBackGround.Initialize(false);
			this.LensFlares.Initialize();
			this.texture_0 = SunOnGlass.GetTexFromCurve(this.SunCurve, 255);
			return;
		}
		base.enabled = false;
	}

	// Token: 0x060049E3 RID: 18915 RVA: 0x001A8FA6 File Offset: 0x001A71A6
	public void Update()
	{
		if (this.bool_2)
		{
			this.SunBackGround.UpdatePos(base.transform.position);
		}
	}

	// Token: 0x060049E4 RID: 18916 RVA: 0x001A8FC6 File Offset: 0x001A71C6
	public Material method_0()
	{
		if (this.material_1 == null)
		{
			this.material_1 = new Material(this.VisibilityCheckerShader);
			this.material_1.hideFlags = HideFlags.HideAndDontSave;
		}
		return this.material_1;
	}

	// Token: 0x060049E5 RID: 18917 RVA: 0x003A2F2C File Offset: 0x003A112C
	public Material method_1()
	{
		if (this.material_0 == null)
		{
			this.material_0 = new Material(this.ScreenShader);
			this.material_0.hideFlags = HideFlags.HideAndDontSave;
			this.material_0.SetTexture(SunOnGlass.int_0, this.ScreenTexture);
			this.material_0.SetTexture(SunOnGlass.int_1, this.texture_0);
		}
		return this.material_0;
	}

	// Token: 0x060049E6 RID: 18918 RVA: 0x003A2F98 File Offset: 0x003A1198
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		Vector2 vector;
		if ((!this.bool_0 && !this.bool_1) || !this.method_3(-this.Sun.forward, out vector))
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		Vector4 vector2 = new Vector4(vector.x, vector.y, (float)Screen.width / (float)Screen.height, this.Size);
		this.method_2(source, destination, vector2);
		if (this.bool_0)
		{
			Material material = this.method_1();
			Shader.SetGlobalColor(SunOnGlass.int_2, SunOnGlass.smethod_0(this.SunColor));
			material.SetVector(SunOnGlass.int_3, vector2);
			if (Application.isEditor)
			{
				this.material_0.SetTexture(SunOnGlass.int_0, this.ScreenTexture);
				this.material_0.SetTexture(SunOnGlass.int_1, this.texture_0);
			}
			Graphics.Blit(source, destination, material);
		}
		else
		{
			Graphics.CopyTexture(source, destination);
		}
		if (this.bool_1)
		{
			this.LensFlares.Draw(vector);
		}
	}

	// Token: 0x060049E7 RID: 18919 RVA: 0x001A8FFA File Offset: 0x001A71FA
	public void OnDestroy()
	{
		if (this.SunBackGround != null && this.SunBackGround.GetSun())
		{
			UnityEngine.Object.DestroyImmediate(this.SunBackGround.GetSun().gameObject);
		}
	}

	// Token: 0x060049E8 RID: 18920 RVA: 0x001A902B File Offset: 0x001A722B
	public void OnApplicationQuit()
	{
		if (this.SunBackGround.GetSun() != null)
		{
			UnityEngine.Object.DestroyImmediate(this.SunBackGround.GetSun().gameObject);
		}
	}

	// Token: 0x060049E9 RID: 18921 RVA: 0x003A3090 File Offset: 0x003A1290
	public void method_2(RenderTexture source, RenderTexture destination, Vector4 sunPos)
	{
		Material material = this.method_0();
		material.SetVector(SunOnGlass.int_3, sunPos);
		if (this.renderTexture_0 == null)
		{
			this.renderTexture_0 = new RenderTexture(4, 4, 0)
			{
				name = "SunOnGlass _vc1"
			};
		}
		if (this.renderTexture_1 == null)
		{
			this.renderTexture_1 = new RenderTexture(1, 1, 0)
			{
				name = "SunOnGlass _vc2"
			};
			Shader.SetGlobalTexture(SunOnGlass.int_4, this.renderTexture_1);
		}
		DebugGraphics.Blit(source, destination, material, 2);
		DebugGraphics.Blit(destination, this.renderTexture_0, material, 0);
		DebugGraphics.Blit(this.renderTexture_0, this.renderTexture_1, material, 1);
	}

	// Token: 0x060049EA RID: 18922 RVA: 0x003A3138 File Offset: 0x003A1338
	public static Color smethod_0(Color color)
	{
		float num = 1f / ((color.r + color.g + color.b) / 3f);
		color.a = num - 1f;
		return color;
	}

	// Token: 0x060049EB RID: 18923 RVA: 0x003A3178 File Offset: 0x003A1378
	public bool method_3(Vector3 lightDirection, out Vector2 onScreen)
	{
		Vector3 position = this.transform_0.position;
		Vector3 vector = this.camera_0.WorldToViewportPoint(position + lightDirection);
		onScreen = vector;
		return vector.z >= 0f && this.method_4(vector);
	}

	// Token: 0x060049EC RID: 18924 RVA: 0x001A9055 File Offset: 0x001A7255
	public bool method_4(Vector2 lightPos)
	{
		return lightPos.x >= -0.2f && lightPos.x <= 1.2f && lightPos.y >= -0.2f && lightPos.y <= 1.2f;
	}

	// Token: 0x060049ED RID: 18925 RVA: 0x003A31D0 File Offset: 0x003A13D0
	public static Texture2D GetTexFromCurve(AnimationCurve curve, int width = 255)
	{
		Texture2D texture2D = new Texture2D(width, 1, TextureFormat.Alpha8, false);
		texture2D.name = "Sunonglass";
		texture2D.wrapMode = TextureWrapMode.Clamp;
		float num = 1f / (float)width;
		float num2 = 0f;
		for (int i = 0; i < width; i++)
		{
			float num3 = Mathf.Clamp(curve.Evaluate(num2), 0f, 1f);
			texture2D.SetPixel(i, 0, new Color(num3, num3, num3, num3));
			num2 += num;
		}
		texture2D.Apply();
		return texture2D;
	}

	// Token: 0x04003FBD RID: 16317
	public float Size = 1f;

	// Token: 0x04003FBE RID: 16318
	public Transform Sun;

	// Token: 0x04003FBF RID: 16319
	public Texture ScreenTexture;

	// Token: 0x04003FC0 RID: 16320
	public Shader ScreenShader;

	// Token: 0x04003FC1 RID: 16321
	public Shader VisibilityCheckerShader;

	// Token: 0x04003FC2 RID: 16322
	public CustomLensFlare LensFlares;

	// Token: 0x04003FC3 RID: 16323
	public SunOnGlass.SunBack SunBackGround;

	// Token: 0x04003FC4 RID: 16324
	public Color SunColor;

	// Token: 0x04003FC5 RID: 16325
	public AnimationCurve SunCurve;

	// Token: 0x04003FC6 RID: 16326
	private bool bool_0 = true;

	// Token: 0x04003FC7 RID: 16327
	private bool bool_1 = true;

	// Token: 0x04003FC8 RID: 16328
	private bool bool_2 = true;

	// Token: 0x04003FC9 RID: 16329
	private Texture texture_0;

	// Token: 0x04003FCA RID: 16330
	private Material material_0;

	// Token: 0x04003FCB RID: 16331
	private Material material_1;

	// Token: 0x04003FCC RID: 16332
	private Camera camera_0;

	// Token: 0x04003FCD RID: 16333
	private Transform transform_0;

	// Token: 0x04003FCE RID: 16334
	private Texture2D texture2D_0;

	// Token: 0x04003FCF RID: 16335
	private RenderTexture renderTexture_0;

	// Token: 0x04003FD0 RID: 16336
	private RenderTexture renderTexture_1;

	// Token: 0x04003FD1 RID: 16337
	private Rect rect_0;

	// Token: 0x04003FD2 RID: 16338
	private static readonly int int_0 = Shader.PropertyToID("_ScreenTex");

	// Token: 0x04003FD3 RID: 16339
	private static readonly int int_1 = Shader.PropertyToID("_FallofTex");

	// Token: 0x04003FD4 RID: 16340
	private static readonly int int_2 = Shader.PropertyToID("_SunColor");

	// Token: 0x04003FD5 RID: 16341
	private static readonly int int_3 = Shader.PropertyToID("_SunPos");

	// Token: 0x04003FD6 RID: 16342
	private static readonly int int_4 = Shader.PropertyToID("_SunVisible");

	// Token: 0x0200259F RID: 9631
	[Serializable]
	public class SunBack
	{
		// Token: 0x0601176B RID: 71531 RVA: 0x00663540 File Offset: 0x00661740
		public void Initialize(bool formEditor = false)
		{
			if (!Application.isPlaying && !formEditor)
			{
				return;
			}
			this._trans = this.CreatePolygon();
			this._trans.gameObject.hideFlags = HideFlags.DontSave;
			this._trans.name = "SunSprite";
			this._trans.rotation = this.Light.rotation;
			this.Position = this.Light.rotation * Vector3.back * 800f;
			this._trans.position = this.Position;
			this._trans.localScale = new Vector3(this.size, this.size, 0.1f);
			Debug.LogError("FIX IT");
			Material material = new Material(GClass872.Find("Particles/Additive"));
			material.hideFlags = HideFlags.HideAndDontSave;
			this._trans.GetComponent<Renderer>().material = material;
			material.mainTexture = this.SunTexture;
		}

		// Token: 0x0601176C RID: 71532 RVA: 0x00663634 File Offset: 0x00661834
		public void UpdatePos(Vector3 camPos)
		{
			if (this._trans == null)
			{
				return;
			}
			this.Position = this.Light.rotation * Vector3.back * 800f;
			this._trans.position = this.Position + camPos;
		}

		// Token: 0x0601176D RID: 71533 RVA: 0x002357EA File Offset: 0x002339EA
		public Transform GetSun()
		{
			return this._trans;
		}

		// Token: 0x0601176E RID: 71534 RVA: 0x0066368C File Offset: 0x0066188C
		public Transform CreatePolygon()
		{
			GameObject gameObject = new GameObject("SunBack", new Type[]
			{
				typeof(MeshFilter),
				typeof(MeshRenderer)
			});
			gameObject.GetComponent<MeshFilter>().mesh = new Mesh
			{
				vertices = new Vector3[]
				{
					new Vector3(-0.5f, -0.5f),
					new Vector3(-0.5f, 0.5f),
					new Vector3(0.5f, -0.5f),
					new Vector3(0.5f, 0.5f)
				},
				uv = new Vector2[]
				{
					new Vector2(0f, 0f),
					new Vector2(0f, 1f),
					new Vector2(1f, 0f),
					new Vector2(1f, 1f)
				},
				triangles = new int[]
				{
					0,
					2,
					3,
					3,
					1,
					0
				},
				name = "SunOnGlass CreatePolygon"
			};
			return gameObject.transform;
		}

		// Token: 0x0400DD81 RID: 56705
		public Transform Light;

		// Token: 0x0400DD82 RID: 56706
		public Texture SunTexture;

		// Token: 0x0400DD83 RID: 56707
		public Color SunColor;

		// Token: 0x0400DD84 RID: 56708
		public float size = 100f;

		// Token: 0x0400DD85 RID: 56709
		public Transform _trans;

		// Token: 0x0400DD86 RID: 56710
		[NonSerialized]
		public Vector3 Position;
	}
}
