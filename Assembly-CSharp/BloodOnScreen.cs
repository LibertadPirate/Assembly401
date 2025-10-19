using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000869 RID: 2153
[DisallowMultipleComponent]
public class BloodOnScreen : MonoBehaviour
{
	// Token: 0x17000A8C RID: 2700
	// (get) Token: 0x06004598 RID: 17816 RVA: 0x00384A3C File Offset: 0x00382C3C
	public Material VignetteMaterial
	{
		get
		{
			if (this._vignetteMaterial == null)
			{
				Shader shader = Shader.Find("Hidden/CC_FastVignette");
				this._vignetteMaterial = new Material(shader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
			}
			return this._vignetteMaterial;
		}
	}

	// Token: 0x06004599 RID: 17817 RVA: 0x00384A7C File Offset: 0x00382C7C
	public void Start()
	{
		this.DropLifetimeDistribution.x = this.DropLifetimeDistribution.x * 3f;
		this.DropLifetimeDistribution.y = this.DropLifetimeDistribution.y * 1.2f;
		this.StartScaleDimension *= 1.2f;
		this.StartScaleDimension.x = Mathf.Min(this.StartXdistribution.x, this.EndScaleDimension.x);
		this.EndScaleDimension.x = this.StartScaleDimension.x;
		this.StartScaleDimension.y = Mathf.Max(this.StartXdistribution.y, this.EndScaleDimension.y);
		this.EndScaleDimension.y = this.StartScaleDimension.y;
		this.OffGlassScaleMultiplier = 1.8f;
		this.gclass958_0 = new GClass958(base.GetComponent<Camera>().aspect, this.RenderTextureDimension, this.BloodDropMaterial, this.DropLifetimeDistribution, this.OffGlassLifetimeMultiplier);
		GClass958 gclass = this.gclass958_0;
		gclass.OnImageRendered = (Action<RenderTexture>)Delegate.Combine(gclass.OnImageRendered, new Action<RenderTexture>(this.method_6));
		this.method_4();
		this.gclass957_0 = this.gclass958_0.DropPlacer;
		this.gclass958_0.Int32_0 = 2 * this.InitialBloodDrops;
		this.gclass957_0.Setup(this.StartScaleDimension, this.EndScaleDimension, this.DropCountRange, this.MaxRayLength, this.StartXdistribution, this.StartYdistribution, this.EndXdistribution, this.EndYdistribution, this.OffGlassScaleMultiplier);
		this.gclass958_0.ChangeGlassState(this.bool_1);
		this.gclass957_0.ChangeGlassState(this.bool_1);
		this.material_0 = new Material(this.BloodShader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		this.method_7();
		this.method_0();
	}

	// Token: 0x0600459A RID: 17818 RVA: 0x001A5EED File Offset: 0x001A40ED
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x0600459B RID: 17819 RVA: 0x001A5EFB File Offset: 0x001A40FB
	public void method_0()
	{
		this.float_1 = Time.time - this.MaxBloodTime * 0.99f;
		this.gclass958_0.CaptureBloodShot(Vector3.zero);
	}

	// Token: 0x0600459C RID: 17820 RVA: 0x001A5F25 File Offset: 0x001A4125
	public void OnDestroy()
	{
		GClass958 gclass = this.gclass958_0;
		gclass.OnImageRendered = (Action<RenderTexture>)Delegate.Remove(gclass.OnImageRendered, new Action<RenderTexture>(this.method_6));
		GClass958 gclass2 = this.gclass958_0;
		if (gclass2 != null)
		{
			gclass2.Destroy();
		}
		this.method_5();
	}

	// Token: 0x0600459D RID: 17821 RVA: 0x001A5F65 File Offset: 0x001A4165
	public void Update()
	{
		if (Time.time - this.float_1 > this.MaxBloodTime)
		{
			return;
		}
		this.gclass958_0.Update();
		this.method_3();
	}

	// Token: 0x0600459E RID: 17822 RVA: 0x00384C54 File Offset: 0x00382E54
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		this.method_1(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x0600459F RID: 17823 RVA: 0x00384CAC File Offset: 0x00382EAC
	public void method_1(RenderTexture source, RenderTexture destination)
	{
		if (Time.time - this.float_1 > this.MaxBloodTime)
		{
			Graphics.Blit(source, destination);
			return;
		}
		Graphics.Blit(source, this.renderTexture_3);
		for (int i = 0; i < this.DownsamplingCount; i++)
		{
			Graphics.Blit(this.renderTexture_3, this.renderTexture_4);
			Graphics.Blit(this.renderTexture_4, this.renderTexture_3);
		}
		this.material_0.SetTexture(BloodOnScreen.int_10, this.renderTexture_3);
		Graphics.Blit(source, this.renderTexture_1, this.material_0);
		this.method_2(this.renderTexture_1, destination);
	}

	// Token: 0x060045A0 RID: 17824 RVA: 0x00384D4C File Offset: 0x00382F4C
	public void method_2(RenderTexture source, RenderTexture destination)
	{
		if (Time.time - this.float_0 > 6f)
		{
			Graphics.Blit(source, destination);
			return;
		}
		this.darkness = 15f * (Mathf.Sin(Time.time) + 1f);
		this.VignetteMaterial.SetVector(BloodOnScreen.int_12, new Vector4(this.center.x, this.center.y, this.sharpness * 0.01f, this.darkness * 0.02f));
		DebugGraphics.Blit(source, destination, this.VignetteMaterial, 1);
	}

	// Token: 0x060045A1 RID: 17825 RVA: 0x001A5F8D File Offset: 0x001A418D
	public void Hit(Vector3 direction)
	{
		if (this.gclass958_0 == null || this.bool_0)
		{
			return;
		}
		if (UnityEngine.Random.Range(0, 3) != 0)
		{
			return;
		}
		this.float_1 = Time.time;
		this.gclass958_0.CaptureBloodShot(direction);
		this.bool_0 = true;
	}

	// Token: 0x060045A2 RID: 17826 RVA: 0x001A5FC8 File Offset: 0x001A41C8
	public void HitBleeding(Vector3 direction, bool isArterial = false)
	{
		if (this.gclass958_0 != null && !this.bool_0)
		{
			this.float_1 = Time.time;
			if (isArterial)
			{
				this.float_0 = Time.time;
			}
			this.gclass958_0.CaptureBloodShotBleeding(direction, isArterial);
			this.bool_0 = true;
			return;
		}
	}

	// Token: 0x060045A3 RID: 17827 RVA: 0x001A6008 File Offset: 0x001A4208
	public void ChangeGlassesState(bool hasGlasses)
	{
		this.bool_1 = hasGlasses;
		GClass957 gclass = this.gclass957_0;
		if (gclass != null)
		{
			gclass.ChangeGlassState(hasGlasses);
		}
		GClass958 gclass2 = this.gclass958_0;
		if (gclass2 == null)
		{
			return;
		}
		gclass2.ChangeGlassState(hasGlasses);
	}

	// Token: 0x060045A4 RID: 17828 RVA: 0x00384DE4 File Offset: 0x00382FE4
	public void method_3()
	{
		this.FadeoutMat.SetFloat(BloodOnScreen.int_3, Time.deltaTime / this.MaxBloodTime);
		Graphics.Blit(this.renderTexture_0, this.renderTexture_1, this.FadeoutMat);
		Graphics.Blit(this.renderTexture_1, this.renderTexture_0);
	}

	// Token: 0x060045A5 RID: 17829 RVA: 0x00384E38 File Offset: 0x00383038
	public void method_4()
	{
		Vector2Int vector2Int = new Vector2Int(Mathf.CeilToInt(Mathf.Pow(2f, (float)this.RenderTextureDimension)), Mathf.CeilToInt(Mathf.Pow(2f, (float)this.RenderTextureDimension)));
		this.renderTexture_0 = new RenderTexture(vector2Int.x, vector2Int.y, 0)
		{
			name = "BloodOnScreen _duDvMap"
		};
		this.renderTexture_1 = new RenderTexture(vector2Int.x, vector2Int.y, 0)
		{
			name = "BloodOnScreen _tempRt"
		};
		this.renderTexture_2 = new RenderTexture(vector2Int.x, vector2Int.y, 0)
		{
			name = "OnBloodImageRenderedTmpRT"
		};
		this.renderTexture_3 = new RenderTexture(512, 512, 0)
		{
			name = "BloodOnScreen 512x512"
		};
		this.renderTexture_4 = new RenderTexture(256, 256, 0)
		{
			name = "BloodOnScreen 256x256"
		};
	}

	// Token: 0x060045A6 RID: 17830 RVA: 0x00384F2C File Offset: 0x0038312C
	public void method_5()
	{
		if (this.renderTexture_0 != null)
		{
			UnityEngine.Object.Destroy(this.renderTexture_0);
		}
		if (this.renderTexture_1 != null)
		{
			UnityEngine.Object.Destroy(this.renderTexture_1);
		}
		if (this.renderTexture_2 != null)
		{
			UnityEngine.Object.Destroy(this.renderTexture_2);
		}
		if (this.renderTexture_3 != null)
		{
			UnityEngine.Object.Destroy(this.renderTexture_3);
		}
		if (this.renderTexture_4 != null)
		{
			UnityEngine.Object.Destroy(this.renderTexture_4);
		}
		if (this.material_0 != null)
		{
			UnityEngine.Object.Destroy(this.material_0);
		}
	}

	// Token: 0x060045A7 RID: 17831 RVA: 0x00384FD0 File Offset: 0x003831D0
	public void method_6(RenderTexture texture)
	{
		this.BlitMaterial.SetTexture(BloodOnScreen.int_11, this.renderTexture_0);
		if (this.bool_1)
		{
			Graphics.Blit(texture, this.renderTexture_1, this.BlitMaterial);
			Graphics.Blit(this.renderTexture_1, this.renderTexture_0);
		}
		else
		{
			GClass972.MakeBlur(texture, this.renderTexture_2, 34f, 1f);
			Graphics.Blit(texture, this.renderTexture_1, this.BlitMaterial);
			Graphics.Blit(this.renderTexture_1, this.renderTexture_0);
		}
		this.bool_0 = false;
	}

	// Token: 0x060045A8 RID: 17832 RVA: 0x00385060 File Offset: 0x00383260
	public void method_7()
	{
		this.VignetteMaterial.SetColor(BloodOnScreen.int_13, Color.red);
		this.darkness = 0f;
		this.material_0.SetTexture(BloodOnScreen.int_0, this.renderTexture_0);
		this.material_0.SetFloat(BloodOnScreen.int_2, this.Refraction);
		this.material_0.SetFloat(BloodOnScreen.int_1, this.BloodColorValue);
		this.material_0.SetColor(BloodOnScreen.int_4, this.BloodColor);
		if (this.Mode == 0)
		{
			this.material_0.SetVector(BloodOnScreen.int_5, new Vector4(this.InputMinL / 255f, this.InputMinL / 255f, this.InputMinL / 255f, 1f));
			this.material_0.SetVector(BloodOnScreen.int_6, new Vector4(this.InputMaxL / 255f, this.InputMaxL / 255f, this.InputMaxL / 255f, 1f));
			this.material_0.SetVector(BloodOnScreen.int_7, new Vector4(this.InputGammaL, this.InputGammaL, this.InputGammaL, 1f));
			this.material_0.SetVector(BloodOnScreen.int_8, new Vector4(this.OutputMinL / 255f, this.OutputMinL / 255f, this.OutputMinL / 255f, 1f));
			this.material_0.SetVector(BloodOnScreen.int_9, new Vector4(this.OutputMaxL / 255f, this.OutputMaxL / 255f, this.OutputMaxL / 255f, 1f));
			return;
		}
		this.material_0.SetVector(BloodOnScreen.int_5, new Vector4(this.InputMinR / 255f, this.InputMinG / 255f, this.InputMinB / 255f, 1f));
		this.material_0.SetVector(BloodOnScreen.int_6, new Vector4(this.InputMaxR / 255f, this.InputMaxG / 255f, this.InputMaxB / 255f, 1f));
		this.material_0.SetVector(BloodOnScreen.int_7, new Vector4(this.InputGammaR, this.InputGammaG, this.InputGammaB, 1f));
		this.material_0.SetVector(BloodOnScreen.int_8, new Vector4(this.OutputMinR / 255f, this.OutputMinG / 255f, this.OutputMinB / 255f, 1f));
		this.material_0.SetVector(BloodOnScreen.int_9, new Vector4(this.OutputMaxR / 255f, this.OutputMaxG / 255f, this.OutputMaxB / 255f, 1f));
	}

	// Token: 0x040039B6 RID: 14774
	public bool DebugMode;

	// Token: 0x040039B7 RID: 14775
	public float BloodColorValue = 1f;

	// Token: 0x040039B8 RID: 14776
	public float Refraction = 0.022f;

	// Token: 0x040039B9 RID: 14777
	public int DownsamplingCount = 1;

	// Token: 0x040039BA RID: 14778
	public float MaxBloodTime = 5f;

	// Token: 0x040039BB RID: 14779
	public int InitialBloodDrops = 3;

	// Token: 0x040039BC RID: 14780
	public Color BloodColor;

	// Token: 0x040039BD RID: 14781
	public bool GenerateUniqueMaterials = true;

	// Token: 0x040039BE RID: 14782
	public Shader BloodShader;

	// Token: 0x040039BF RID: 14783
	public Material BlitMaterial;

	// Token: 0x040039C0 RID: 14784
	public Material FadeoutMat;

	// Token: 0x040039C1 RID: 14785
	public Material BloodDropMaterial;

	// Token: 0x040039C2 RID: 14786
	private Material material_0;

	// Token: 0x040039C3 RID: 14787
	public int RenderTextureDimension;

	// Token: 0x040039C4 RID: 14788
	private GClass958 gclass958_0;

	// Token: 0x040039C5 RID: 14789
	private RenderTexture renderTexture_0;

	// Token: 0x040039C6 RID: 14790
	public Vector2 StartScaleDimension = new Vector2(1.5f, 2.2f);

	// Token: 0x040039C7 RID: 14791
	public Vector2 EndScaleDimension = new Vector2(0.3f, 0.7f);

	// Token: 0x040039C8 RID: 14792
	public Vector2 DropCountRange = new Vector2(5f, 10f);

	// Token: 0x040039C9 RID: 14793
	public Vector2 MaxRayLength = new Vector2(0.15f, 0.4f);

	// Token: 0x040039CA RID: 14794
	public Vector2 StartXdistribution = new Vector2(0f, 0.075f);

	// Token: 0x040039CB RID: 14795
	public Vector2 StartYdistribution = new Vector2(0f, 0.075f);

	// Token: 0x040039CC RID: 14796
	public Vector2 EndXdistribution = new Vector2(0.05f, 0.3f);

	// Token: 0x040039CD RID: 14797
	public Vector2 EndYdistribution = new Vector2(0.05f, 0.3f);

	// Token: 0x040039CE RID: 14798
	public Vector2 DropLifetimeDistribution = new Vector2(0.05f, 1f);

	// Token: 0x040039CF RID: 14799
	public float OffGlassScaleMultiplier = 2.5f;

	// Token: 0x040039D0 RID: 14800
	public float OffGlassLifetimeMultiplier = 2f;

	// Token: 0x040039D1 RID: 14801
	private GClass957 gclass957_0;

	// Token: 0x040039D2 RID: 14802
	public int Mode;

	// Token: 0x040039D3 RID: 14803
	[HideInInspector]
	[SerializeField]
	public float InputMinL;

	// Token: 0x040039D4 RID: 14804
	[HideInInspector]
	[SerializeField]
	public float InputMaxL = 255f;

	// Token: 0x040039D5 RID: 14805
	[HideInInspector]
	[SerializeField]
	public float InputGammaL = 1f;

	// Token: 0x040039D6 RID: 14806
	[HideInInspector]
	[SerializeField]
	public float InputMinR;

	// Token: 0x040039D7 RID: 14807
	[HideInInspector]
	[SerializeField]
	public float InputMaxR = 255f;

	// Token: 0x040039D8 RID: 14808
	[HideInInspector]
	[SerializeField]
	public float InputGammaR = 1f;

	// Token: 0x040039D9 RID: 14809
	[HideInInspector]
	[SerializeField]
	public float InputMinG;

	// Token: 0x040039DA RID: 14810
	[HideInInspector]
	[SerializeField]
	public float InputMaxG = 255f;

	// Token: 0x040039DB RID: 14811
	[HideInInspector]
	[SerializeField]
	public float InputGammaG = 1f;

	// Token: 0x040039DC RID: 14812
	[HideInInspector]
	[SerializeField]
	public float InputMinB;

	// Token: 0x040039DD RID: 14813
	[HideInInspector]
	[SerializeField]
	public float InputMaxB = 255f;

	// Token: 0x040039DE RID: 14814
	[HideInInspector]
	[SerializeField]
	public float InputGammaB = 1f;

	// Token: 0x040039DF RID: 14815
	[HideInInspector]
	[SerializeField]
	public float OutputMinL;

	// Token: 0x040039E0 RID: 14816
	[HideInInspector]
	[SerializeField]
	public float OutputMaxL = 255f;

	// Token: 0x040039E1 RID: 14817
	[HideInInspector]
	[SerializeField]
	public float OutputMinR;

	// Token: 0x040039E2 RID: 14818
	[HideInInspector]
	[SerializeField]
	public float OutputMaxR = 255f;

	// Token: 0x040039E3 RID: 14819
	[HideInInspector]
	[SerializeField]
	public float OutputMinG;

	// Token: 0x040039E4 RID: 14820
	[HideInInspector]
	[SerializeField]
	public float OutputMaxG = 255f;

	// Token: 0x040039E5 RID: 14821
	[HideInInspector]
	[SerializeField]
	public float OutputMinB;

	// Token: 0x040039E6 RID: 14822
	[HideInInspector]
	[SerializeField]
	public float OutputMaxB = 255f;

	// Token: 0x040039E7 RID: 14823
	public Vector2 center = new Vector2(0.5f, 0.5f);

	// Token: 0x040039E8 RID: 14824
	[Range(-100f, 100f)]
	public float sharpness = 10f;

	// Token: 0x040039E9 RID: 14825
	[Range(0f, 100f)]
	public float darkness = 30f;

	// Token: 0x040039EA RID: 14826
	private float float_0;

	// Token: 0x040039EB RID: 14827
	protected Material _vignetteMaterial;

	// Token: 0x040039EC RID: 14828
	private float float_1 = float.MinValue;

	// Token: 0x040039ED RID: 14829
	private RenderTexture renderTexture_1;

	// Token: 0x040039EE RID: 14830
	private RenderTexture renderTexture_2;

	// Token: 0x040039EF RID: 14831
	private RenderTexture renderTexture_3;

	// Token: 0x040039F0 RID: 14832
	private RenderTexture renderTexture_4;

	// Token: 0x040039F1 RID: 14833
	private bool bool_0;

	// Token: 0x040039F2 RID: 14834
	private bool bool_1;

	// Token: 0x040039F3 RID: 14835
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x040039F4 RID: 14836
	private static readonly int int_0 = Shader.PropertyToID("_DudvMap");

	// Token: 0x040039F5 RID: 14837
	private static readonly int int_1 = Shader.PropertyToID("_BloodTextureAmount");

	// Token: 0x040039F6 RID: 14838
	private static readonly int int_2 = Shader.PropertyToID("_Refraction");

	// Token: 0x040039F7 RID: 14839
	private static readonly int int_3 = Shader.PropertyToID("_FadeTime");

	// Token: 0x040039F8 RID: 14840
	private static readonly int int_4 = Shader.PropertyToID("_BloodColor");

	// Token: 0x040039F9 RID: 14841
	private static readonly int int_5 = Shader.PropertyToID("_inputMin");

	// Token: 0x040039FA RID: 14842
	private static readonly int int_6 = Shader.PropertyToID("_inputMax");

	// Token: 0x040039FB RID: 14843
	private static readonly int int_7 = Shader.PropertyToID("_inputGamma");

	// Token: 0x040039FC RID: 14844
	private static readonly int int_8 = Shader.PropertyToID("_outputMin");

	// Token: 0x040039FD RID: 14845
	private static readonly int int_9 = Shader.PropertyToID("_outputMax");

	// Token: 0x040039FE RID: 14846
	private static readonly int int_10 = Shader.PropertyToID("_Blured");

	// Token: 0x040039FF RID: 14847
	private static readonly int int_11 = Shader.PropertyToID("_AddTex");

	// Token: 0x04003A00 RID: 14848
	private static readonly int int_12 = Shader.PropertyToID("_Data");

	// Token: 0x04003A01 RID: 14849
	private static readonly int int_13 = Shader.PropertyToID("_Color");
}
