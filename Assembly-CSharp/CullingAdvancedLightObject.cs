using System;
using UnityEngine;

// Token: 0x02000949 RID: 2377
[ExecuteInEditMode]
public class CullingAdvancedLightObject : CullingObject
{
	// Token: 0x17000B46 RID: 2886
	// (set) Token: 0x06004CF5 RID: 19701 RVA: 0x001AB346 File Offset: 0x001A9546
	public float IntensityMultiplier
	{
		set
		{
			this.float_2 = value;
		}
	}

	// Token: 0x06004CF6 RID: 19702 RVA: 0x003B491C File Offset: 0x003B2B1C
	public override void Awake()
	{
		this.int_2 = CullingAdvancedLightObject.int_1;
		CullingAdvancedLightObject.int_1 = (CullingAdvancedLightObject.int_1 + 1) % 20;
		base.Awake();
		this.float_3 = this._fadeStartDistance * this._fadeStartDistance;
		this.float_4 = this._fadeEndDistance * this._fadeEndDistance;
		this.float_5 = this.float_4 - this.float_3;
		this.float_2 = 1f;
		this._light = base.GetComponentInChildren<BaseLight>(true);
		if (this._light == null)
		{
			Debug.LogError("Cant find advanced light on " + base.gameObject.name + ". Turn culling advanced light object off");
			base.enabled = false;
			return;
		}
		if (!this._isControlledByLampController)
		{
			this._light.enabled = true;
		}
		this.float_1 = this._maxLightIntensity;
		this.CullDistance = this._fadeEndDistance;
	}

	// Token: 0x06004CF7 RID: 19703 RVA: 0x001AB34F File Offset: 0x001A954F
	public override void CustomUpdate()
	{
		this.int_3 = (this.int_3 + 1) % 20;
		if (this.int_3 != this.int_2)
		{
			return;
		}
		base.CustomUpdate();
		this.method_1();
	}

	// Token: 0x06004CF8 RID: 19704 RVA: 0x001AB37D File Offset: 0x001A957D
	public override void SetVisibility(bool isVisible)
	{
		if (base.IsVisible == isVisible)
		{
			return;
		}
		base.SetVisibility(isVisible);
		this.method_1();
	}

	// Token: 0x06004CF9 RID: 19705 RVA: 0x003B49FC File Offset: 0x003B2BFC
	public void method_1()
	{
		if (CullingManager.Instance == null)
		{
			return;
		}
		float multiplier = this.CalculateMultiplayer();
		this.UpdateCullingObject(multiplier);
	}

	// Token: 0x06004CFA RID: 19706 RVA: 0x003B4A28 File Offset: 0x003B2C28
	public void UpdateCullingObject(float multiplier)
	{
		float num = (CullingManager.Instance.IsOpticEnabled() & Mathf.Approximately(multiplier, 0f)) ? 1f : multiplier;
		num *= this.float_2;
		if (this._light != null)
		{
			this._light.m_Intensity = this.float_1 * num;
		}
	}

	// Token: 0x06004CFB RID: 19707 RVA: 0x003B4A80 File Offset: 0x003B2C80
	public float CalculateMultiplayer()
	{
		float result = 0f;
		if (base.IsVisible)
		{
			float num = (CullingManager.Instance.GetCameraDistanceSqr(base.Index) - this.float_3) / this.float_5;
			if (num < 0f)
			{
				num = 0f;
			}
			else if (num > 1f)
			{
				num = 1f;
			}
			result = this._fadeCurve.Evaluate(num);
		}
		return result;
	}

	// Token: 0x06004CFC RID: 19708 RVA: 0x001AB396 File Offset: 0x001A9596
	public virtual void OnDisable()
	{
		this.float_2 = 1f;
		if (this._light != null)
		{
			this._light.m_Intensity = this.float_1;
		}
	}

	// Token: 0x06004CFD RID: 19709 RVA: 0x001AB3C2 File Offset: 0x001A95C2
	public override void OnDestroy()
	{
		this.float_2 = 1f;
		base.OnDestroy();
		if (this._light != null)
		{
			this._light.m_Intensity = this.float_1;
		}
	}

	// Token: 0x04004464 RID: 17508
	[SerializeField]
	private BaseLight _light;

	// Token: 0x04004465 RID: 17509
	[SerializeField]
	private float _fadeStartDistance = 50f;

	// Token: 0x04004466 RID: 17510
	[SerializeField]
	private float _fadeEndDistance = 80f;

	// Token: 0x04004467 RID: 17511
	[SerializeField]
	private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	// Token: 0x04004468 RID: 17512
	[SerializeField]
	private float _maxLightIntensity = -10f;

	// Token: 0x04004469 RID: 17513
	[SerializeField]
	private bool _isControlledByLampController;

	// Token: 0x0400446A RID: 17514
	private float float_1;

	// Token: 0x0400446B RID: 17515
	private float float_2 = 1f;

	// Token: 0x0400446C RID: 17516
	private static int int_1;

	// Token: 0x0400446D RID: 17517
	private int int_2;

	// Token: 0x0400446E RID: 17518
	private int int_3;

	// Token: 0x0400446F RID: 17519
	private const int int_4 = 20;

	// Token: 0x04004470 RID: 17520
	private float float_3;

	// Token: 0x04004471 RID: 17521
	private float float_4;

	// Token: 0x04004472 RID: 17522
	private float float_5;
}
