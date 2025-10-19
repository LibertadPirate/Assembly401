using System;
using System.Collections.Generic;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

// Token: 0x020008F3 RID: 2291
[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Renderer))]
public class HotObject : MonoBehaviour
{
	// Token: 0x17000AE3 RID: 2787
	// (get) Token: 0x06004A09 RID: 18953 RVA: 0x003A3DB4 File Offset: 0x003A1FB4
	public float Single_0
	{
		get
		{
			BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
			if (instance == null)
			{
				return 1f;
			}
			return instance.Overheat.HeatVisibleFactor;
		}
	}

	// Token: 0x17000AE4 RID: 2788
	// (get) Token: 0x06004A0A RID: 18954 RVA: 0x003A3DDC File Offset: 0x003A1FDC
	public float Single_1
	{
		get
		{
			BackendConfigSettingsClass instance = Singleton<BackendConfigSettingsClass>.Instance;
			if (instance == null)
			{
				return 1f;
			}
			return instance.Overheat.HeatThermalFactor;
		}
	}

	// Token: 0x06004A0B RID: 18955 RVA: 0x003A3E04 File Offset: 0x003A2004
	public void Awake()
	{
		this.bool_0 = false;
		this.method_0();
		this.vector3_0 = this.transform_0.position;
		this.float_3 = Time.time;
		if (this.IsApplyAllMaterials)
		{
			this.int_9 = (this.renderer_0 ? this.renderer_0.sharedMaterials.Length : 0);
		}
		else
		{
			this.int_9 = this.materialsId.Count;
		}
		this.SetTemperatureToRenderer(this.TemperatureCelsio, true);
	}

	// Token: 0x06004A0C RID: 18956 RVA: 0x003A3E88 File Offset: 0x003A2088
	public void method_0()
	{
		if (this.bool_0)
		{
			return;
		}
		if (this.renderer_0 == null)
		{
			this.renderer_0 = base.GetComponent<Renderer>();
		}
		if (this.materialPropertyBlock_0 == null)
		{
			this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		}
		if (this.transform_0 == null)
		{
			this.transform_0 = base.transform;
		}
		this.bool_0 = true;
	}

	// Token: 0x06004A0D RID: 18957 RVA: 0x001A91B6 File Offset: 0x001A73B6
	public static float ConvertHeat2Celsio(float heatTemp)
	{
		return 10f * heatTemp / 220f + 30f;
	}

	// Token: 0x06004A0E RID: 18958 RVA: 0x001A91CB File Offset: 0x001A73CB
	public float method_1(float celcio)
	{
		return 0.6f + (celcio - 30.54f) / 6.5999985f;
	}

	// Token: 0x06004A0F RID: 18959 RVA: 0x001A91E0 File Offset: 0x001A73E0
	public float method_2(float celcio)
	{
		return Mathf.Max(0f, celcio - 30f) / 5.5999985f;
	}

	// Token: 0x06004A10 RID: 18960 RVA: 0x001A91F9 File Offset: 0x001A73F9
	[ContextMenu("SetTemperatureToRenderer")]
	public void DebugSetTemperatureToRenderer()
	{
		this.SetTemperatureToRenderer();
	}

	// Token: 0x06004A11 RID: 18961 RVA: 0x001A9201 File Offset: 0x001A7401
	public void SetTemperatureToRenderer()
	{
		this.SetTemperatureToRenderer(this.TemperatureCelsio, true);
	}

	// Token: 0x06004A12 RID: 18962 RVA: 0x003A3EEC File Offset: 0x003A20EC
	public void SetTemperatureToRenderer(float temperatureCelsio, bool force = false)
	{
		if ((force || Math.Abs(temperatureCelsio - this.TemperatureCelsio) >= Mathf.Epsilon) && this.int_9 != 0 && this.renderer_0)
		{
			this.method_0();
			float num = this.method_1(temperatureCelsio);
			Vector3 temperature = this.Temperature;
			temperature.z *= num;
			temperature.x *= num;
			this.materialPropertyBlock_0.SetVector(HotObject.int_3, temperature);
			this.materialPropertyBlock_0.SetVector(HotObject.int_4, temperature);
			this.materialPropertyBlock_0.SetVector(HotObject.int_2, this.HeatBounds.center);
			this.materialPropertyBlock_0.SetVector(HotObject.int_0, this.HeatBounds.size);
			this.materialPropertyBlock_0.SetFloat(HotObject.int_1, temperatureCelsio);
			this.materialPropertyBlock_0.SetFloat(HotObject.int_5, this.Single_0);
			this.materialPropertyBlock_0.SetFloat(HotObject.int_6, this.Single_1);
			this.materialPropertyBlock_0.SetFloat(HotObject.int_7, this.VisibleHeatAlpha);
			if (this.IsApplyAllMaterials)
			{
				for (int i = 0; i < this.int_9; i++)
				{
					this.renderer_0.SetPropertyBlock(this.materialPropertyBlock_0, i);
				}
			}
			else
			{
				for (int j = 0; j < this.int_9; j++)
				{
					this.renderer_0.SetPropertyBlock(this.materialPropertyBlock_0, this.materialsId[j]);
				}
			}
			this.TemperatureCelsio = temperatureCelsio;
			this.float_4 = this.method_2(temperatureCelsio);
			AnimationCurve heatParticleCountByTemp = this.HeatParticleCountByTemp;
			this.float_5 = ((heatParticleCountByTemp != null) ? heatParticleCountByTemp.Evaluate(this.float_4) : 0f);
			AnimationCurve heatParticleLifeTimeByTemp = this.HeatParticleLifeTimeByTemp;
			this.float_6 = ((heatParticleLifeTimeByTemp != null) ? heatParticleLifeTimeByTemp.Evaluate(this.float_4) : 0f);
			AnimationCurve heatParticleSizeByTemp = this.HeatParticleSizeByTemp;
			this.float_7 = ((heatParticleSizeByTemp != null) ? heatParticleSizeByTemp.Evaluate(this.float_4) : 0f);
			return;
		}
	}

	// Token: 0x06004A13 RID: 18963 RVA: 0x001A9210 File Offset: 0x001A7410
	public static bool NeedProcessEffects(Vector3 camPos, Vector3 pos)
	{
		return Vector3.SqrMagnitude(camPos - pos) <= 25f;
	}

	// Token: 0x06004A14 RID: 18964 RVA: 0x003A40F0 File Offset: 0x003A22F0
	public void ManualSyncEffects()
	{
		if (this.float_5 < 4f)
		{
			return;
		}
		Vector3 velocity = (this.transform_0.position - this.vector3_0) * 0.5f / Time.deltaTime;
		float num = 1f / this.float_5;
		int num2 = Mathf.FloorToInt((Time.time - this.float_3) / num);
		for (int i = 0; i < (int)this.float_5 * num2; i++)
		{
			float x = UnityEngine.Random.Range(this.HeatHazeBounds.min.x, this.HeatHazeBounds.max.x);
			float y = UnityEngine.Random.Range(this.HeatHazeBounds.min.y, this.HeatHazeBounds.max.y);
			float z = UnityEngine.Random.Range(this.HeatHazeBounds.min.z, this.HeatHazeBounds.max.z);
			Vector3 position = this.transform_0.TransformPoint(new Vector3(x, y, z));
			Singleton<Effects>.Instance.MuzzleEffect.Heat.Emit(new ParticleSystem.EmitParams
			{
				position = position,
				velocity = velocity,
				startSize = this.float_7,
				startLifetime = this.float_6 + UnityEngine.Random.Range(this.HeatParticleLifetimeDelta.x, this.HeatParticleLifetimeDelta.y)
			}, 1);
		}
		this.float_3 += (float)num2 * num;
	}

	// Token: 0x06004A15 RID: 18965 RVA: 0x001A9228 File Offset: 0x001A7428
	public void SyncPosition()
	{
		if (!this.transform_0)
		{
			return;
		}
		this.vector3_0 = this.transform_0.position;
		this.int_8 = Time.frameCount;
	}

	// Token: 0x06004A16 RID: 18966 RVA: 0x001A9254 File Offset: 0x001A7454
	public void PrepareForEffects()
	{
		if (Time.frameCount - this.int_8 > 30)
		{
			this.SyncPosition();
		}
	}

	// Token: 0x0400401B RID: 16411
	[Header("Выставляет температуру конкретному объекту")]
	[Tooltip("Применить ко всем материалам на Renderer")]
	[SerializeField]
	public bool IsApplyAllMaterials;

	// Token: 0x0400401C RID: 16412
	[Tooltip("(min, max, factor)")]
	[SerializeField]
	public Vector3 Temperature = new Vector3(0.1f, 1f, 3.5f);

	// Token: 0x0400401D RID: 16413
	[Tooltip("Множитель Temperature.z для управления температуры из скрипта")]
	[SerializeField]
	public float TemperatureCelsio = 29f;

	// Token: 0x0400401E RID: 16414
	[Tooltip("Порядковый номер материала в Renderer к которым необходимо применить температуру")]
	[SerializeField]
	private List<int> materialsId = new List<int>();

	// Token: 0x0400401F RID: 16415
	[SerializeField]
	public Bounds HeatBounds = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(0.03f, 0.08f, 0.03f));

	// Token: 0x04004020 RID: 16416
	[SerializeField]
	public float VisibleHeatAlpha = 1f;

	// Token: 0x04004021 RID: 16417
	[Space]
	[Header("Эффект HeatHaze")]
	[SerializeField]
	public bool UseHeatHaze;

	// Token: 0x04004022 RID: 16418
	[SerializeField]
	public Bounds HeatHazeBounds = new Bounds(new Vector3(0f, 0f, 0f), new Vector3(0.018f, 0.06f, 0.018f));

	// Token: 0x04004023 RID: 16419
	[SerializeField]
	private Vector2 HeatParticleLifetimeDelta = new Vector2(0.3f, 0.5f);

	// Token: 0x04004024 RID: 16420
	[SerializeField]
	private AnimationCurve HeatParticleCountByTemp = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0f),
		new Keyframe(1f, 20f)
	});

	// Token: 0x04004025 RID: 16421
	[SerializeField]
	private AnimationCurve HeatParticleLifeTimeByTemp = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0.15f),
		new Keyframe(1f, 0.3f)
	});

	// Token: 0x04004026 RID: 16422
	[SerializeField]
	private AnimationCurve HeatParticleSizeByTemp = new AnimationCurve(new Keyframe[]
	{
		new Keyframe(0f, 0.01f),
		new Keyframe(1f, 0.14f)
	});

	// Token: 0x04004027 RID: 16423
	private const float float_0 = 0.5f;

	// Token: 0x04004028 RID: 16424
	private const float float_1 = 5f;

	// Token: 0x04004029 RID: 16425
	private const float float_2 = 4f;

	// Token: 0x0400402A RID: 16426
	private static readonly int int_0 = Shader.PropertyToID("_HeatSize");

	// Token: 0x0400402B RID: 16427
	private static readonly int int_1 = Shader.PropertyToID("_HeatTemp");

	// Token: 0x0400402C RID: 16428
	private static readonly int int_2 = Shader.PropertyToID("_HeatCenter");

	// Token: 0x0400402D RID: 16429
	private static readonly int int_3 = Shader.PropertyToID("_Temperature");

	// Token: 0x0400402E RID: 16430
	private static readonly int int_4 = Shader.PropertyToID("_Temperature2");

	// Token: 0x0400402F RID: 16431
	private static readonly int int_5 = Shader.PropertyToID("_HeatVisibleFactor");

	// Token: 0x04004030 RID: 16432
	private static readonly int int_6 = Shader.PropertyToID("_HeatThermalFactor");

	// Token: 0x04004031 RID: 16433
	private static readonly int int_7 = Shader.PropertyToID("_HeatVisible");

	// Token: 0x04004032 RID: 16434
	private static readonly string string_0 = "USEHEAT";

	// Token: 0x04004033 RID: 16435
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04004034 RID: 16436
	private Renderer renderer_0;

	// Token: 0x04004035 RID: 16437
	private Vector3 vector3_0;

	// Token: 0x04004036 RID: 16438
	private int int_8;

	// Token: 0x04004037 RID: 16439
	private float float_3;

	// Token: 0x04004038 RID: 16440
	private int int_9;

	// Token: 0x04004039 RID: 16441
	private Transform transform_0;

	// Token: 0x0400403A RID: 16442
	private float float_4;

	// Token: 0x0400403B RID: 16443
	private float float_5;

	// Token: 0x0400403C RID: 16444
	private float float_6;

	// Token: 0x0400403D RID: 16445
	private float float_7;

	// Token: 0x0400403E RID: 16446
	private bool bool_0;
}
