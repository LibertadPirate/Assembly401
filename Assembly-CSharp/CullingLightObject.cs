using System;
using EFT.Visual;
using UnityEngine;

// Token: 0x0200094A RID: 2378
[ExecuteInEditMode]
public class CullingLightObject : CullingObject
{
	// Token: 0x17000B47 RID: 2887
	// (get) Token: 0x06004CFF RID: 19711 RVA: 0x001AB3F4 File Offset: 0x001A95F4
	// (set) Token: 0x06004D00 RID: 19712 RVA: 0x001AB3FC File Offset: 0x001A95FC
	public float IntensityMultiplier
	{
		get
		{
			return this.float_2;
		}
		set
		{
			this.float_2 = value;
		}
	}

	// Token: 0x17000B48 RID: 2888
	// (get) Token: 0x06004D01 RID: 19713 RVA: 0x001AB405 File Offset: 0x001A9605
	public float CurrentLightIntensity
	{
		get
		{
			return this._maxLightIntensity * this.float_2;
		}
	}

	// Token: 0x17000B49 RID: 2889
	// (get) Token: 0x06004D02 RID: 19714 RVA: 0x001AB414 File Offset: 0x001A9614
	public bool IsLightEnabled
	{
		get
		{
			return this.bool_2;
		}
	}

	// Token: 0x17000B4A RID: 2890
	// (get) Token: 0x06004D03 RID: 19715 RVA: 0x001AB41C File Offset: 0x001A961C
	public bool TakeFlareParametersFromCullingLight
	{
		get
		{
			return this._takeFlareParametersFromThisScript;
		}
	}

	// Token: 0x17000B4B RID: 2891
	// (get) Token: 0x06004D04 RID: 19716 RVA: 0x001AB424 File Offset: 0x001A9624
	public bool CullShadowsByDistance
	{
		get
		{
			return this._cullShadowsByDistance;
		}
	}

	// Token: 0x06004D05 RID: 19717 RVA: 0x003B4B48 File Offset: 0x003B2D48
	public override void Awake()
	{
		this.int_2 = CullingLightObject.int_1;
		CullingLightObject.int_1 = (CullingLightObject.int_1 + 1) % 20;
		base.Awake();
		this.method_3();
		this.method_6();
		this.float_2 = 1f;
		this._light = base.GetComponent<Light>();
		if (this._light == null)
		{
			Debug.LogError("Cant find light on " + base.gameObject.name + ". Turn culling light object off");
			base.enabled = false;
			return;
		}
		this._light.enabled = true;
		this.lightFlicker_0 = base.GetComponent<LightFlicker>();
		this.volumetricLight_0 = base.GetComponent<VolumetricLight>();
		this.float_1 = (this._useLightIntensityFromEditor ? this._maxLightIntensity : this._light.intensity);
		if (this._initialShadowsMode == LightShadows.None)
		{
			this._initialShadowsMode = this._light.shadows;
		}
		this.CullDistance = this._fadeEndDistance;
		if (this._light.type == LightType.Point)
		{
			base.Radius = this._light.range;
		}
		if (!CullingManager.Instance)
		{
			CullingManager.OnInstanceCreated += this.method_1;
		}
		CullingManager.OnInstanceDestroyed += this.method_2;
	}

	// Token: 0x06004D06 RID: 19718 RVA: 0x001AB42C File Offset: 0x001A962C
	public void method_1()
	{
		CullingManager.OnInstanceCreated -= this.method_1;
	}

	// Token: 0x06004D07 RID: 19719 RVA: 0x001AB43F File Offset: 0x001A963F
	public void method_2()
	{
		CullingManager.OnInstanceDestroyed -= this.method_2;
	}

	// Token: 0x06004D08 RID: 19720 RVA: 0x001AB452 File Offset: 0x001A9652
	public float getMaxIntensityFinal()
	{
		return this.float_1;
	}

	// Token: 0x06004D09 RID: 19721 RVA: 0x001AB45A File Offset: 0x001A965A
	public LightFlicker GetFlicker()
	{
		return this.lightFlicker_0;
	}

	// Token: 0x06004D0A RID: 19722 RVA: 0x001AB462 File Offset: 0x001A9662
	public Light GetLight()
	{
		return this._light;
	}

	// Token: 0x06004D0B RID: 19723 RVA: 0x001AB46A File Offset: 0x001A966A
	public bool GetCullShadowsByDistance()
	{
		return this._cullShadowsByDistance;
	}

	// Token: 0x06004D0C RID: 19724 RVA: 0x001AB472 File Offset: 0x001A9672
	public LightShadows GetInitialShadowsMode()
	{
		return this._initialShadowsMode;
	}

	// Token: 0x06004D0D RID: 19725 RVA: 0x001AB47A File Offset: 0x001A967A
	public float GetFadeStartDistance()
	{
		return this._fadeStartDistance;
	}

	// Token: 0x06004D0E RID: 19726 RVA: 0x001AB482 File Offset: 0x001A9682
	public float GetFadEndDistance()
	{
		return this._fadeEndDistance;
	}

	// Token: 0x06004D0F RID: 19727 RVA: 0x001AB48A File Offset: 0x001A968A
	public void method_3()
	{
		this.float_3 = this._fadeStartDistance * this._fadeStartDistance;
		this.float_4 = this._fadeEndDistance * this._fadeEndDistance;
		this.float_5 = this.float_4 - this.float_3;
	}

	// Token: 0x06004D10 RID: 19728 RVA: 0x001AB4C5 File Offset: 0x001A96C5
	public override void SetVisibility(bool isVisible)
	{
		if (this._isVisible == isVisible)
		{
			return;
		}
		base.SetVisibility(isVisible);
		this.method_4();
	}

	// Token: 0x06004D11 RID: 19729 RVA: 0x001AB4DE File Offset: 0x001A96DE
	public override void CustomUpdate()
	{
		if (!CullingManager.Instance)
		{
			return;
		}
		this.int_3 = (this.int_3 + 1) % 20;
		if (this.int_3 != this.int_2)
		{
			return;
		}
		base.CustomUpdate();
		this.method_4();
	}

	// Token: 0x06004D12 RID: 19730 RVA: 0x003B4C84 File Offset: 0x003B2E84
	public void method_4()
	{
		if (!CullingManager.Instance)
		{
			return;
		}
		float num = this.method_5();
		float num2 = this.CalculateShadowMultiplier();
		if (this.float_10 == num && this.float_9 == num2 && this.float_11 == this.float_2)
		{
			if (this.bool_3 && num > 0f && this._light.intensity <= 0f)
			{
				this.UpdateCullingObject(num, num2);
				this.bool_3 = false;
			}
			return;
		}
		this.float_9 = num2;
		this.float_10 = num;
		this.float_11 = this.float_2;
		this.UpdateCullingObject(num, num2);
	}

	// Token: 0x06004D13 RID: 19731 RVA: 0x003B4D20 File Offset: 0x003B2F20
	public virtual void UpdateCullingObject(float multiplier, float shadowMultiplier)
	{
		float num = (CullingManager.Instance.IsOpticEnabled() & Mathf.Approximately(multiplier, 0f)) ? 1f : multiplier;
		num *= this.float_2;
		if (this.lightFlicker_0 != null && this.lightFlicker_0.enabled)
		{
			this.lightFlicker_0.CullingCoef = num;
		}
		else
		{
			this._light.intensity = this.float_1 * num;
		}
		if (this.volumetricLight_0 != null && this.volumetricLight_0.isActiveAndEnabled)
		{
			this.volumetricLight_0.CheckIntensity();
		}
		if (this._cullShadowsByDistance)
		{
			this._light.shadowStrength = shadowMultiplier;
			bool flag;
			if ((flag = Mathf.Approximately(shadowMultiplier, 0f)) && this._light.shadows == this._initialShadowsMode)
			{
				this._light.shadows = LightShadows.None;
				return;
			}
			if (!flag && this._light.shadows == LightShadows.None)
			{
				this._light.shadows = this._initialShadowsMode;
			}
		}
	}

	// Token: 0x06004D14 RID: 19732 RVA: 0x003B4E20 File Offset: 0x003B3020
	public float method_5()
	{
		float result = 0f;
		if (this._isVisible)
		{
			float time = Mathf.Clamp01((CullingManager.Instance.GetCameraDistanceSqr(base.Index) - this.float_3) / this.float_5);
			result = this._fadeCurve.Evaluate(time);
		}
		return result;
	}

	// Token: 0x06004D15 RID: 19733 RVA: 0x003B4E70 File Offset: 0x003B3070
	public float CalculateShadowMultiplier()
	{
		if (!this._cullShadowsByDistance)
		{
			return 1f;
		}
		float result = 0f;
		if (this._isVisible)
		{
			float time = Mathf.Clamp01((CullingManager.Instance.GetCameraDistanceSqr(base.Index) - this.float_6) / this.float_8);
			result = this._fadeCurve.Evaluate(time);
		}
		return result;
	}

	// Token: 0x06004D16 RID: 19734 RVA: 0x001AB519 File Offset: 0x001A9719
	public void method_6()
	{
		this.float_6 = this._shadowsFadeStartDistance * this._shadowsFadeStartDistance;
		this.float_7 = this._shadowsFadeEndDistance * this._shadowsFadeEndDistance;
		this.float_8 = this.float_7 - this.float_6;
	}

	// Token: 0x06004D17 RID: 19735 RVA: 0x001AB554 File Offset: 0x001A9754
	public void Switch(bool enable)
	{
		this.bool_2 = enable;
	}

	// Token: 0x06004D18 RID: 19736 RVA: 0x003B4ECC File Offset: 0x003B30CC
	public virtual void OnDisable()
	{
		this.float_2 = 1f;
		this.float_9 = -1f;
		this.float_10 = -1f;
		this.float_11 = -1f;
		this.bool_3 = true;
		if (this._light != null)
		{
			this._light.intensity = this.float_1;
			this._light.shadows = this._initialShadowsMode;
			this._light.shadowStrength = 1f;
		}
	}

	// Token: 0x06004D19 RID: 19737 RVA: 0x003B4F4C File Offset: 0x003B314C
	public override void OnDestroy()
	{
		CullingManager.OnInstanceCreated -= this.method_1;
		CullingManager.OnInstanceDestroyed -= this.method_2;
		this.float_2 = 1f;
		base.OnDestroy();
		if (this._light != null)
		{
			this._light.intensity = this.float_1;
			this._light.shadows = this._initialShadowsMode;
			this._light.shadowStrength = 1f;
		}
	}

	// Token: 0x06004D1A RID: 19738 RVA: 0x001AB55D File Offset: 0x001A975D
	public Light GetEditorLight()
	{
		return this._light;
	}

	// Token: 0x04004473 RID: 17523
	[SerializeField]
	private Light _light;

	// Token: 0x04004474 RID: 17524
	[SerializeField]
	private float _fadeStartDistance = 50f;

	// Token: 0x04004475 RID: 17525
	[SerializeField]
	private float _fadeEndDistance = 80f;

	// Token: 0x04004476 RID: 17526
	[SerializeField]
	private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	// Token: 0x04004477 RID: 17527
	[SerializeField]
	private bool _useLightIntensityFromEditor = true;

	// Token: 0x04004478 RID: 17528
	[SerializeField]
	[Range(0f, 8f)]
	private float _maxLightIntensity = 5f;

	// Token: 0x04004479 RID: 17529
	[SerializeField]
	private bool _takeFlareParametersFromThisScript;

	// Token: 0x0400447A RID: 17530
	private GUIStyle guistyle_0 = new GUIStyle();

	// Token: 0x0400447B RID: 17531
	[SerializeField]
	private bool _cullShadowsByDistance = true;

	// Token: 0x0400447C RID: 17532
	[Header("Shadows")]
	[SerializeField]
	private float _shadowsFadeStartDistance = 12f;

	// Token: 0x0400447D RID: 17533
	[SerializeField]
	private float _shadowsFadeEndDistance = 17f;

	// Token: 0x0400447E RID: 17534
	private float float_1;

	// Token: 0x0400447F RID: 17535
	private bool bool_2 = true;

	// Token: 0x04004480 RID: 17536
	private float float_2 = 1f;

	// Token: 0x04004481 RID: 17537
	private static int int_1;

	// Token: 0x04004482 RID: 17538
	private int int_2;

	// Token: 0x04004483 RID: 17539
	private int int_3;

	// Token: 0x04004484 RID: 17540
	private const int int_4 = 20;

	// Token: 0x04004485 RID: 17541
	private float float_3;

	// Token: 0x04004486 RID: 17542
	private float float_4;

	// Token: 0x04004487 RID: 17543
	private float float_5;

	// Token: 0x04004488 RID: 17544
	private LightFlicker lightFlicker_0;

	// Token: 0x04004489 RID: 17545
	private VolumetricLight volumetricLight_0;

	// Token: 0x0400448A RID: 17546
	private float float_6;

	// Token: 0x0400448B RID: 17547
	private float float_7;

	// Token: 0x0400448C RID: 17548
	private float float_8;

	// Token: 0x0400448D RID: 17549
	private float float_9 = -1f;

	// Token: 0x0400448E RID: 17550
	private float float_10 = -1f;

	// Token: 0x0400448F RID: 17551
	private float float_11 = -1f;

	// Token: 0x04004490 RID: 17552
	private bool bool_3 = true;

	// Token: 0x04004491 RID: 17553
	[SerializeField]
	private LightShadows _initialShadowsMode;
}
