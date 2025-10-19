using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000944 RID: 2372
public class WinterScript : MonoBehaviour
{
	// Token: 0x06004CC3 RID: 19651 RVA: 0x003B3124 File Offset: 0x003B1324
	public void Start()
	{
		this.method_0();
		this.method_3();
		Terrain activeTerrain = Terrain.activeTerrain;
		if (activeTerrain == null)
		{
			Debug.Log("terrain is null");
		}
		this.gclass994_0 = null;
		if (activeTerrain != null)
		{
			if (GClass842.DisabledForNow)
			{
				return;
			}
			if (this.TerrainDetails == null)
			{
				Debug.Log("TerrainDetails is null");
			}
			if (this.TerrainDetails.Length == 0)
			{
				Debug.Log("TerrainDetails.Length equal 0");
			}
			Texture2D detailTex = this.TerrainDetails[0];
			if (activeTerrain.terrainData == null)
			{
				Debug.Log("terrain.terrainData is null");
			}
			if (activeTerrain.terrainData.detailPrototypes == null)
			{
				Debug.Log("terrain.terrainData.detailPrototypes is null");
			}
			DetailPrototype[] detailPrototypes = activeTerrain.terrainData.detailPrototypes;
			if (detailPrototypes == null)
			{
				Debug.Log("prototypes is null");
			}
			if (detailPrototypes.Length == 0)
			{
				Debug.Log("prototypes.Length equal 0");
			}
			if (detailPrototypes != null && detailPrototypes.Length != 0)
			{
				string text = null;
				DetailPrototype[] array = detailPrototypes;
				int i = 0;
				while (i < array.Length)
				{
					DetailPrototype detailPrototype = array[i];
					if (!(detailPrototype.prototypeTexture != null))
					{
						i++;
					}
					else
					{
						text = detailPrototype.prototypeTexture.name;
						IL_10E:
						if (text == null)
						{
							Debug.Log("detailName is null");
						}
						if (text != null)
						{
							foreach (Texture2D texture2D in this.TerrainDetails)
							{
								if (texture2D.name == text)
								{
									detailTex = texture2D;
								}
							}
							this.gclass994_0 = new WinterScript.GClass994(activeTerrain, detailTex);
							return;
						}
						return;
					}
				}
				goto IL_10E;
			}
		}
	}

	// Token: 0x06004CC4 RID: 19652 RVA: 0x003B3290 File Offset: 0x003B1490
	public void Update()
	{
		float num = -this.StartTime;
		num = 60f;
		float num2 = this.SnowFallingCurve.Evaluate(num);
		if (this.light_0 != null)
		{
			this.light_0.color = Color.Lerp(this.color_0, this.color_1, this.DesaturateSunCurve.Evaluate(num));
			float num3 = 1f - num2 * this.FadeShadow;
			this.light_0.intensity = this.float_0 * num3 * this.SunIntensityCurve.Evaluate(num);
			this.light_0.shadowStrength = this.float_1 * num3;
		}
		float num4 = this.SoundsLerpCurve.Evaluate(num);
		if (Mathf.Abs(this.float_2 - num4) > 0.04f)
		{
			this.float_2 = num4;
			if (this.linkedList_0 == null)
			{
				Debug.Log("_lerpers is null");
			}
			using (LinkedList<WinterScript.GClass993>.Enumerator enumerator = this.linkedList_0.GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					if (enumerator.Current == null)
					{
						Debug.Log("lerper is null");
					}
				}
			}
			foreach (WinterScript.GClass993 gclass in this.linkedList_0)
			{
				gclass.Add(num4);
			}
		}
		if (this.audioSource_0 != null)
		{
			this.audioSource_0.volume = this.MusicFadeOut.Evaluate(num);
			if (this.MusicFadeOut[this.MusicFadeOut.length - 1].time < num)
			{
				UnityEngine.Object.Destroy(this.audioSource_0);
				this.audioSource_0 = null;
			}
		}
		if (this.audioSource_1 != null)
		{
			this.audioSource_1.volume = this.MusicFadeIn.Evaluate(num);
			if (this.MusicFadeIn[this.MusicFadeIn.length - 1].time < num)
			{
				this.audioSource_1 = null;
			}
		}
		if (this.particleSystem_0 != null)
		{
			this.particleSystem_0.main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, this.BreathCurve.Evaluate(num)));
			if (Camera.main.transform.parent != this.transform_1)
			{
				this.transform_1 = Camera.main.transform.parent;
				if (this.transform_1.name == "CameraShaker")
				{
					this.transform_0.parent = Camera.main.transform;
					this.transform_0.localPosition = new Vector3(0f, -0.015f, 0.0301f);
					this.transform_0.localRotation = Quaternion.identity;
					this.particleSystem_0.gameObject.SetActive(true);
					this.particleSystem_0.emission.enabled = true;
					this.particleSystem_0.Play(false);
				}
				else
				{
					this.particleSystem_0.gameObject.SetActive(false);
					this.particleSystem_0.emission.enabled = false;
					this.particleSystem_0.Pause(false);
				}
			}
		}
		if (this.gclass994_0 != null)
		{
			this.gclass994_0.Update(this.TerrainDetailCurve.Evaluate(num));
		}
	}

	// Token: 0x06004CC5 RID: 19653 RVA: 0x003B3604 File Offset: 0x003B1804
	public void method_0()
	{
		this.light_0 = GameObject.Find("sun").GetComponent<Light>();
		this.color_0 = this.light_0.color;
		this.float_0 = this.light_0.intensity;
		this.float_1 = this.light_0.shadowStrength;
		LevelSettings levelSettings = (LevelSettings)GClass870.FindUnityObjectOfType(typeof(LevelSettings));
		levelSettings != null;
		this.color_1 = WinterScript.smethod_0(this.color_0);
		this.method_2();
		AudioSource[] array = new AudioSource[0];
		if (levelSettings != null)
		{
			array = levelSettings.gameObject.GetComponentsInChildren<AudioSource>();
		}
		foreach (AudioSource audioSource in array)
		{
			if (audioSource.playOnAwake && audioSource.loop)
			{
				this.audioSource_0 = audioSource;
				this.audioSource_1 = audioSource.gameObject.AddComponent<AudioSource>();
				this.audioSource_1.clip = this.SnowyWind;
				this.audioSource_1.loop = true;
				this.audioSource_1.Play();
				IL_103:
				this.transform_0 = UnityEngine.Object.Instantiate<Transform>(this.BreathSystem);
				this.transform_0.gameObject.name = "Breath";
				this.particleSystem_0 = this.transform_0.GetComponent<ParticleSystem>();
				this.method_1();
				return;
			}
		}
		goto IL_103;
	}

	// Token: 0x06004CC6 RID: 19654 RVA: 0x001AB180 File Offset: 0x001A9380
	public void method_1()
	{
		this.TerrainMaterial.SetColor(WinterScript.int_0, Color.black);
	}

	// Token: 0x06004CC7 RID: 19655 RVA: 0x001AB197 File Offset: 0x001A9397
	public void method_2()
	{
	}

	// Token: 0x06004CC8 RID: 19656 RVA: 0x001AB199 File Offset: 0x001A9399
	public static Color smethod_0(Color color)
	{
		float num = (color.r + color.g + color.b) / 3f;
		return new Color(num, num, num, color.a);
	}

	// Token: 0x06004CC9 RID: 19657 RVA: 0x003B3754 File Offset: 0x003B1954
	public void method_3()
	{
		Vector3 position = GClass870.FindUnityObjectOfType<UpperLeftAnchor>().transform.position;
		Vector3 position2 = GClass870.FindUnityObjectOfType<LowerRightAnchor>().transform.position;
		Vector2 a = new Vector2(Mathf.Max(position.x, position2.x), Mathf.Max(position.z, position2.z));
		Vector2 b = new Vector2(Mathf.Min(position.x, position2.x), Mathf.Min(position.z, position2.z));
		Vector2 vector = (a + b) * 0.5f;
		Vector2 vector2 = a - b;
		Vector2 vector3 = new Vector2(Mathf.Min(position.y, position2.y), Mathf.Max(position.y, position2.y));
		float orthographicSize = Mathf.Max(vector2.x, vector2.y);
		float farClipPlane = vector3.y - vector3.x;
		GameObject gameObject = new GameObject("SnowCam", new Type[]
		{
			typeof(Camera)
		});
		gameObject.transform.position = new Vector3(vector.x, vector3.y, vector.y);
		gameObject.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		Camera component = gameObject.GetComponent<Camera>();
		component.orthographic = true;
		component.orthographicSize = orthographicSize;
		component.aspect = 1f;
		component.farClipPlane = farClipPlane;
		component.depthTextureMode = DepthTextureMode.Depth;
		LinkedList<Renderer> linkedList = WinterScript.smethod_1();
		foreach (Renderer renderer in linkedList)
		{
			renderer.enabled = false;
		}
		RenderTexture dest = new RenderTexture(2048, 2048, 1, RenderTextureFormat.ARGB32)
		{
			name = "WinterScript RT"
		};
		component.cullingMask = this.DepthRendererMask.value;
		component.targetTexture = RenderTexture.GetTemporary(2048, 2048, 1, RenderTextureFormat.ARGB32);
		component.Render();
		Graphics.Blit(component.targetTexture, dest, this.DepthMaterial);
		RenderTexture.ReleaseTemporary(component.targetTexture);
		foreach (Renderer renderer2 in linkedList)
		{
			renderer2.enabled = true;
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	// Token: 0x06004CCA RID: 19658 RVA: 0x003B39D4 File Offset: 0x003B1BD4
	public static LinkedList<Renderer> smethod_1()
	{
		LevelSettings levelSettings = (LevelSettings)GClass870.FindUnityObjectOfType(typeof(LevelSettings));
		if (levelSettings == null)
		{
			return new LinkedList<Renderer>();
		}
		GameObject gameObject = levelSettings.gameObject;
		HashSet<string> hashSet = new HashSet<string>(new string[]
		{
			"Hidden/Nature/Tree Creator Bark Optimized Snow",
			"Hidden/Nature/Tree Creator Bark Optimized",
			"Hidden/Nature/Tree Creator Leaves Optimized Snow 2",
			"Hidden/Nature/Tree Creator Leaves Optimized",
			"Hidden/TerrainEngine/Details/WavingDoublePass",
			"Hidden/TerrainEngine/Details/BillboardWavingDoublePass",
			"Transparent/Cutout/Diffuse TreesSnow 1"
		});
		LinkedList<Renderer> linkedList = new LinkedList<Renderer>();
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>();
		int i = 0;
		IL_D1:
		while (i < componentsInChildren.Length)
		{
			Renderer renderer = componentsInChildren[i];
			foreach (Material material in renderer.materials)
			{
				if (hashSet.Contains(material.shader.name))
				{
					linkedList.AddLast(renderer);
					IL_CB:
					i++;
					goto IL_D1;
				}
			}
			goto IL_CB;
		}
		return linkedList;
	}

	// Token: 0x06004CCB RID: 19659 RVA: 0x001AB1C2 File Offset: 0x001A93C2
	public static Vector2 smethod_2()
	{
		return new Vector2(-50f, 60f);
	}

	// Token: 0x04004413 RID: 17427
	public float debugValue;

	// Token: 0x04004414 RID: 17428
	public bool debugWrite;

	// Token: 0x04004415 RID: 17429
	public Texture SnowTex;

	// Token: 0x04004416 RID: 17430
	public float StartTime;

	// Token: 0x04004417 RID: 17431
	public AnimationCurve SnowLevelCurve;

	// Token: 0x04004418 RID: 17432
	public AnimationCurve SnowFallingCurve;

	// Token: 0x04004419 RID: 17433
	public AnimationCurve DesaturateSunCurve;

	// Token: 0x0400441A RID: 17434
	public AnimationCurve SunIntensityCurve = AnimationCurve.Linear(0f, 1f, 100f, 1f);

	// Token: 0x0400441B RID: 17435
	public AnimationCurve SoundsLerpCurve;

	// Token: 0x0400441C RID: 17436
	public AudioClip[] SnowStepClip;

	// Token: 0x0400441D RID: 17437
	public AudioClip SnowyWind;

	// Token: 0x0400441E RID: 17438
	public AnimationCurve MusicFadeOut;

	// Token: 0x0400441F RID: 17439
	public AnimationCurve MusicFadeIn;

	// Token: 0x04004420 RID: 17440
	public AnimationCurve BreathCurve;

	// Token: 0x04004421 RID: 17441
	public float FadeShadow = 0.4f;

	// Token: 0x04004422 RID: 17442
	public float FadeScratches = 0.7f;

	// Token: 0x04004423 RID: 17443
	public float FadeFog = 1.2f;

	// Token: 0x04004424 RID: 17444
	private Light light_0;

	// Token: 0x04004425 RID: 17445
	private Color color_0;

	// Token: 0x04004426 RID: 17446
	private Color color_1;

	// Token: 0x04004427 RID: 17447
	private float float_0;

	// Token: 0x04004428 RID: 17448
	private float float_1;

	// Token: 0x04004429 RID: 17449
	private float float_2;

	// Token: 0x0400442A RID: 17450
	private AudioSource audioSource_0;

	// Token: 0x0400442B RID: 17451
	private AudioSource audioSource_1;

	// Token: 0x0400442C RID: 17452
	private LinkedList<WinterScript.GClass993> linkedList_0 = new LinkedList<WinterScript.GClass993>();

	// Token: 0x0400442D RID: 17453
	public Transform BreathSystem;

	// Token: 0x0400442E RID: 17454
	private Transform transform_0;

	// Token: 0x0400442F RID: 17455
	private ParticleSystem particleSystem_0;

	// Token: 0x04004430 RID: 17456
	private Transform transform_1;

	// Token: 0x04004431 RID: 17457
	public LayerMask DepthRendererMask;

	// Token: 0x04004432 RID: 17458
	public Material DepthMaterial;

	// Token: 0x04004433 RID: 17459
	public Material TerrainMaterial;

	// Token: 0x04004434 RID: 17460
	private WinterScript.GClass994 gclass994_0;

	// Token: 0x04004435 RID: 17461
	public AnimationCurve TerrainDetailCurve;

	// Token: 0x04004436 RID: 17462
	public Texture2D[] TerrainDetails;

	// Token: 0x04004437 RID: 17463
	private static readonly int int_0 = Shader.PropertyToID("_SpecColor");

	// Token: 0x020025CC RID: 9676
	public class GClass993
	{
		// Token: 0x060117FB RID: 71675 RVA: 0x006645BC File Offset: 0x006627BC
		public GClass993(AudioClip sourceClip, float[] addData)
		{
			if (sourceClip == null)
			{
				Debug.Log("sourceClip is null");
			}
			if (addData == null)
			{
				Debug.Log("addData is null");
			}
			this.AudioClip_0 = sourceClip;
			this.Float_1 = new float[sourceClip.samples];
			sourceClip.GetData(this.Float_1, 0);
			this.Float_0 = new float[this.Float_1.Length];
			for (int i = 0; i < this.Float_0.Length; i++)
			{
				this.Float_0[i] = this.Float_1[i];
			}
			this.Float_2 = addData;
			this.Int_0 = ((sourceClip.samples < addData.Length) ? sourceClip.samples : addData.Length);
		}

		// Token: 0x060117FC RID: 71676 RVA: 0x00664670 File Offset: 0x00662870
		public void Add(float f)
		{
			for (int i = 0; i < this.Int_0; i++)
			{
				this.Float_0[i] = this.Float_1[i] + (this.Float_2[i] - this.Float_1[i]) * f;
			}
			this.AudioClip_0.SetData(this.Float_0, 0);
		}

		// Token: 0x0400DE0A RID: 56842
		[NonSerialized]
		public AudioClip AudioClip_0;

		// Token: 0x0400DE0B RID: 56843
		[NonSerialized]
		public float[] Float_0;

		// Token: 0x0400DE0C RID: 56844
		[NonSerialized]
		public float[] Float_1;

		// Token: 0x0400DE0D RID: 56845
		[NonSerialized]
		public float[] Float_2;

		// Token: 0x0400DE0E RID: 56846
		[NonSerialized]
		public int Int_0;
	}

	// Token: 0x020025CD RID: 9677
	public class GClass994
	{
		// Token: 0x060117FD RID: 71677 RVA: 0x006646C8 File Offset: 0x006628C8
		public GClass994(Terrain terrain, Texture2D detailTex)
		{
			Debug.Log("TerrainDetailsRepaint Ctr");
			if (terrain == null)
			{
				Debug.Log("terrain is null");
			}
			if (detailTex == null)
			{
				Debug.Log("detailTex is null");
			}
			this.TerrainData_0 = terrain.terrainData;
			this.DetailPrototype_0 = this.TerrainData_0.detailPrototypes;
			if (this.TerrainData_0 == null)
			{
				Debug.Log("_terrainData is null");
			}
			if (this.DetailPrototype_0 == null)
			{
				Debug.Log("_prototypes is null");
			}
			if (this.DetailPrototype_0.Length == 0)
			{
				Debug.Log("_prototypes.Length equal 0");
			}
			if (this.DetailPrototype_0.Length != 0)
			{
				this.Color32_0 = detailTex.GetPixels32();
				this.Color32_1 = new Color32[this.Color32_0.Length];
				for (int i = 0; i < this.Color32_1.Length; i++)
				{
					this.Color32_1[i] = this.Color32_0[i];
				}
				this.Texture2D_0 = new Texture2D(detailTex.width, detailTex.height, TextureFormat.RGBA32, true);
				this.Texture2D_0.name = "WinterScript";
				this.Class689_0 = new WinterScript.GClass994.Class689[this.DetailPrototype_0.Length];
				for (int j = 0; j < this.DetailPrototype_0.Length; j++)
				{
					this.DetailPrototype_0[j].prototypeTexture = this.Texture2D_0;
					this.Class689_0[j] = new WinterScript.GClass994.Class689(this.DetailPrototype_0[j]);
				}
			}
			this.Int_0 = new int[256];
		}

		// Token: 0x060117FE RID: 71678 RVA: 0x00664844 File Offset: 0x00662A44
		public void Update(float t)
		{
			if (Mathf.Abs(this.Float_0 - t) < 0.02f)
			{
				return;
			}
			this.Float_0 = t;
			int num = (int)(t * 140f) - 50;
			t *= 2f;
			if (this.Class689_0 == null)
			{
				Debug.Log("Terrain._lerpers is null");
			}
			WinterScript.GClass994.Class689[] class689_ = this.Class689_0;
			for (int i = 0; i < class689_.Length; i++)
			{
				if (class689_[i] == null)
				{
					Debug.Log("Terrain.lerper is null");
				}
			}
			class689_ = this.Class689_0;
			for (int i = 0; i < class689_.Length; i++)
			{
				class689_[i].Lerp(t);
			}
			for (int j = 0; j < 256; j++)
			{
				int num2 = (j >> 1) + num;
				if (num2 < 0)
				{
					num2 = 0;
				}
				if (num2 > 255)
				{
					num2 = 255;
				}
				this.Int_0[j] = num2;
			}
			WinterScript.GClass994.smethod_0(this.Color32_0, this.Color32_1, this.Int_0);
			if (this.Texture2D_0 == null)
			{
				Debug.Log("_texture is null");
			}
			if (this.TerrainData_0 == null)
			{
				Debug.Log("_terrainData2 is null");
			}
			if (this.DetailPrototype_0 == null)
			{
				Debug.Log("_prototypes2 is null");
			}
			this.Texture2D_0.SetPixels32(this.Color32_1);
			this.Texture2D_0.Apply(true);
			this.TerrainData_0.detailPrototypes = this.DetailPrototype_0;
		}

		// Token: 0x060117FF RID: 71679 RVA: 0x00664998 File Offset: 0x00662B98
		public static void smethod_0(Color32[] source, Color32[] current, int[] green)
		{
			for (int i = 0; i < source.Length; i++)
			{
				int b = green[(int)source[i].g];
				current[i].r = WinterScript.GClass994.smethod_1(source[i].r, b);
				current[i].g = WinterScript.GClass994.smethod_1(source[i].g, b);
				current[i].b = WinterScript.GClass994.smethod_1(source[i].b, b);
			}
		}

		// Token: 0x06011800 RID: 71680 RVA: 0x0023614C File Offset: 0x0023434C
		public static byte smethod_1(byte a, int b)
		{
			b += (int)a;
			if (b > 255)
			{
				b = 255;
			}
			return (byte)b;
		}

		// Token: 0x0400DE0F RID: 56847
		[NonSerialized]
		public TerrainData TerrainData_0;

		// Token: 0x0400DE10 RID: 56848
		[NonSerialized]
		public DetailPrototype[] DetailPrototype_0;

		// Token: 0x0400DE11 RID: 56849
		[NonSerialized]
		public WinterScript.GClass994.Class689[] Class689_0;

		// Token: 0x0400DE12 RID: 56850
		[NonSerialized]
		public int[] Int_0;

		// Token: 0x0400DE13 RID: 56851
		[NonSerialized]
		public Color32[] Color32_0;

		// Token: 0x0400DE14 RID: 56852
		[NonSerialized]
		public Color32[] Color32_1;

		// Token: 0x0400DE15 RID: 56853
		[NonSerialized]
		public Texture2D Texture2D_0;

		// Token: 0x0400DE16 RID: 56854
		[NonSerialized]
		public float Float_0;

		// Token: 0x0200394C RID: 14668
		public class Class689
		{
			// Token: 0x06015A49 RID: 88649 RVA: 0x00263A37 File Offset: 0x00261C37
			public Class689(DetailPrototype prototype)
			{
				this.DetailPrototype_0 = prototype;
				this.Color_1 = prototype.dryColor;
				this.Color_2 = prototype.healthyColor;
			}

			// Token: 0x06015A4A RID: 88650 RVA: 0x00722654 File Offset: 0x00720854
			public void Lerp(float t)
			{
				if (t >= 1f)
				{
					this.DetailPrototype_0.dryColor = WinterScript.GClass994.Class689.Color_0;
					this.DetailPrototype_0.healthyColor = WinterScript.GClass994.Class689.Color_0;
					return;
				}
				this.DetailPrototype_0.dryColor = WinterScript.GClass994.Class689.smethod_0(this.Color_1, WinterScript.GClass994.Class689.Color_0, t);
				this.DetailPrototype_0.healthyColor = WinterScript.GClass994.Class689.smethod_0(this.Color_2, WinterScript.GClass994.Class689.Color_0, t);
			}

			// Token: 0x06015A4B RID: 88651 RVA: 0x007226C4 File Offset: 0x007208C4
			public static Color smethod_0(Color a, Color b, float t)
			{
				return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t);
			}

			// Token: 0x040126EB RID: 75499
			[NonSerialized]
			public static Color Color_0 = Color.white;

			// Token: 0x040126EC RID: 75500
			[NonSerialized]
			public DetailPrototype DetailPrototype_0;

			// Token: 0x040126ED RID: 75501
			[NonSerialized]
			public Color Color_1;

			// Token: 0x040126EE RID: 75502
			[NonSerialized]
			public Color Color_2;
		}
	}
}
