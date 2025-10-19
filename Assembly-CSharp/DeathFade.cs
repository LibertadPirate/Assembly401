using System;
using UnityEngine;

// Token: 0x02000872 RID: 2162
[ExecuteInEditMode]
[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
public class DeathFade : MonoBehaviour
{
	// Token: 0x060045E3 RID: 17891 RVA: 0x001A62C7 File Offset: 0x001A44C7
	public void EnableEffect()
	{
		this.float_0 = this._closeEyesTime;
		this.bool_0 = true;
		this.animationCurve_0 = this._enableCurve;
	}

	// Token: 0x060045E4 RID: 17892 RVA: 0x00386C10 File Offset: 0x00384E10
	public void DisableEffect()
	{
		this.float_0 = this._disableTime;
		this._closeEyesValue = 0f;
		this._fadeValue = 0f;
		this.float_2 = 0f;
		this.float_3 = 0f;
		this.bool_0 = false;
		this.animationCurve_0 = this._disableCurve;
	}

	// Token: 0x060045E5 RID: 17893 RVA: 0x001A62E8 File Offset: 0x001A44E8
	public void Awake()
	{
		this.material_0 = this._deathFade.CopyToPreventMaterialChangeInEditor();
		this.material_1 = this._deathColorFade.CopyToPreventMaterialChangeInEditor();
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x060045E6 RID: 17894 RVA: 0x00386C68 File Offset: 0x00384E68
	public void Update()
	{
		if (this._debug)
		{
			return;
		}
		if (this.animationCurve_0 == null)
		{
			return;
		}
		if (this.bool_0)
		{
			this.float_3 += Time.deltaTime;
			this.float_2 = Mathf.Clamp01(this.float_2 + Time.deltaTime / 2f);
			if (this.float_3 >= this._closeEyesDelay)
			{
				this.float_1 = Mathf.Clamp01(this.float_1 + Time.deltaTime / this.float_0);
			}
		}
		else
		{
			this.float_2 = Mathf.Clamp01(this.float_2 - Time.deltaTime / 2f);
			this.float_1 = Mathf.Clamp01(this.float_1 - Time.deltaTime / this.float_0);
		}
		this._closeEyesValue = this.animationCurve_0.Evaluate(this.float_1);
		this._fadeValue = this.animationCurve_0.Evaluate(this.float_2);
	}

	// Token: 0x060045E7 RID: 17895 RVA: 0x00386D58 File Offset: 0x00384F58
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.GetSourceDestination(out source, out destination);
		}
		this.method_0(source, destination);
		if (this.ssaapropagator_0 != null)
		{
			this.ssaapropagator_0.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x060045E8 RID: 17896 RVA: 0x00386DB0 File Offset: 0x00384FB0
	public void method_0(RenderTexture source, RenderTexture destination)
	{
		if (Math.Abs(this._closeEyesValue) < Mathf.Epsilon && Math.Abs(this._fadeValue) < Mathf.Epsilon)
		{
			GClass860.BlitOrCopy(source, destination);
			return;
		}
		this.material_1.SetFloat(DeathFade.int_0, this._fadeValue / 1.5f);
		Graphics.Blit(source, destination, this.material_1);
		if (Math.Abs(this._closeEyesValue) < Mathf.Epsilon)
		{
			return;
		}
		this.material_0.SetFloat(DeathFade.int_0, this._closeEyesValue / 2f);
		this.material_0.SetColor(DeathFade.int_1, this._color);
		Graphics.Blit(source, destination, this.material_0);
	}

	// Token: 0x04003A5D RID: 14941
	[SerializeField]
	private Material _deathFade;

	// Token: 0x04003A5E RID: 14942
	[SerializeField]
	private Material _deathColorFade;

	// Token: 0x04003A5F RID: 14943
	[SerializeField]
	private Color _color = Color.black;

	// Token: 0x04003A60 RID: 14944
	[SerializeField]
	private float _closeEyesTime = 0.1f;

	// Token: 0x04003A61 RID: 14945
	[SerializeField]
	private float _closeEyesDelay = 1.8f;

	// Token: 0x04003A62 RID: 14946
	[SerializeField]
	private float _disableTime = 0.001f;

	// Token: 0x04003A63 RID: 14947
	[SerializeField]
	private AnimationCurve _enableCurve;

	// Token: 0x04003A64 RID: 14948
	[SerializeField]
	private AnimationCurve _disableCurve;

	// Token: 0x04003A65 RID: 14949
	[SerializeField]
	private bool _debug;

	// Token: 0x04003A66 RID: 14950
	private float float_0;

	// Token: 0x04003A67 RID: 14951
	[SerializeField]
	[Range(0f, 1f)]
	private float _closeEyesValue;

	// Token: 0x04003A68 RID: 14952
	[SerializeField]
	[Range(0f, 1f)]
	private float _fadeValue;

	// Token: 0x04003A69 RID: 14953
	private bool bool_0;

	// Token: 0x04003A6A RID: 14954
	private float float_1;

	// Token: 0x04003A6B RID: 14955
	private float float_2;

	// Token: 0x04003A6C RID: 14956
	private AnimationCurve animationCurve_0;

	// Token: 0x04003A6D RID: 14957
	private Material material_0;

	// Token: 0x04003A6E RID: 14958
	private Material material_1;

	// Token: 0x04003A6F RID: 14959
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x04003A70 RID: 14960
	private float float_3;

	// Token: 0x04003A71 RID: 14961
	private static readonly int int_0 = Shader.PropertyToID("_Value");

	// Token: 0x04003A72 RID: 14962
	private static readonly int int_1 = Shader.PropertyToID("_Color");
}
