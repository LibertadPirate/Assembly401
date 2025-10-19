using System;
using System.Collections;
using UnityEngine;

// Token: 0x020006EA RID: 1770
public class LightPillarEffect : HalloweenEffect
{
	// Token: 0x06003A5B RID: 14939 RVA: 0x0019E295 File Offset: 0x0019C495
	public void Initialize(Vector3 position)
	{
		this.materialPropertyBlock_0 = new MaterialPropertyBlock();
		this.materialPropertyBlock_1 = new MaterialPropertyBlock();
		this.vector3_0 = position;
		this.method_3();
	}

	// Token: 0x06003A5C RID: 14940 RVA: 0x0019E2BA File Offset: 0x0019C4BA
	public void SetValue(bool value)
	{
		this.bool_2 = value;
	}

	// Token: 0x06003A5D RID: 14941 RVA: 0x0019E2C3 File Offset: 0x0019C4C3
	public override IEnumerator RunProcess()
	{
		if (this.bool_2)
		{
			yield return this.method_0();
		}
		else
		{
			yield return this.method_1();
		}
		yield break;
	}

	// Token: 0x06003A5E RID: 14942 RVA: 0x0019E2D2 File Offset: 0x0019C4D2
	public IEnumerator method_0()
	{
		LightPillarEffect.Class498 @class = new LightPillarEffect.Class498(0);
		@class.lightPillarEffect_0 = this;
		return @class;
	}

	// Token: 0x06003A5F RID: 14943 RVA: 0x0019E2E1 File Offset: 0x0019C4E1
	public IEnumerator method_1()
	{
		LightPillarEffect.Class496 @class = new LightPillarEffect.Class496(0);
		@class.lightPillarEffect_0 = this;
		return @class;
	}

	// Token: 0x06003A60 RID: 14944 RVA: 0x0035335C File Offset: 0x0035155C
	public void method_2()
	{
		this.materialPropertyBlock_0.SetFloat(LightPillarEffect.int_0, this._heightFade);
		this._renderer.SetPropertyBlock(this.materialPropertyBlock_0);
		this.materialPropertyBlock_1.SetFloat(LightPillarEffect.int_0, this._heightFade);
		this._rendererGlow.SetPropertyBlock(this.materialPropertyBlock_1);
	}

	// Token: 0x06003A61 RID: 14945 RVA: 0x003533B8 File Offset: 0x003515B8
	public void LateUpdate()
	{
		if (this.bool_1 && !this._fire.isPlaying && this._fire.gameObject.activeSelf)
		{
			this._fire.gameObject.SetActive(false);
			this.bool_1 = false;
		}
		if (!this.bool_0 || !this._renderer || !this._rendererGlow || !CameraClass.Exist || CameraClass.Instance.Camera == null)
		{
			return;
		}
		float num = Vector3.Distance(CameraClass.Instance.Camera.transform.position, this.vector3_0);
		float time = Mathf.Clamp01((this._minMaxDistanceToFade.y - num) / this._minMaxDistanceToFade.x);
		this.materialPropertyBlock_0.SetFloat(LightPillarEffect.int_1, this._lightPillarFade.Evaluate(time));
		this._renderer.SetPropertyBlock(this.materialPropertyBlock_0);
		float time2 = Mathf.Clamp01((this._minMaxDistanceGlowToFade.y - num) / this._minMaxDistanceGlowToFade.x);
		this.materialPropertyBlock_1.SetFloat(LightPillarEffect.int_1, this._lightPillarGlowFade.Evaluate(time2));
		this._rendererGlow.SetPropertyBlock(this.materialPropertyBlock_1);
	}

	// Token: 0x06003A62 RID: 14946 RVA: 0x0019E2F0 File Offset: 0x0019C4F0
	public void OnDestroy()
	{
		base.Abort();
		this.method_3();
	}

	// Token: 0x06003A63 RID: 14947 RVA: 0x003534FC File Offset: 0x003516FC
	public void method_3()
	{
		this._heightFade = 0f;
		this.materialPropertyBlock_0.SetFloat(LightPillarEffect.int_0, this._heightFade);
		this.materialPropertyBlock_1.SetFloat(LightPillarEffect.int_0, this._heightFade);
		this._renderer.SetPropertyBlock(this.materialPropertyBlock_0);
		this._rendererGlow.SetPropertyBlock(this.materialPropertyBlock_1);
		this.bool_0 = false;
		this._fire.gameObject.SetActive(false);
	}

	// Token: 0x04002EB3 RID: 11955
	private static readonly int int_0 = Shader.PropertyToID("_HeightTopYFade");

	// Token: 0x04002EB4 RID: 11956
	private static readonly int int_1 = Shader.PropertyToID("_DistanceFade");

	// Token: 0x04002EB5 RID: 11957
	private MaterialPropertyBlock materialPropertyBlock_0;

	// Token: 0x04002EB6 RID: 11958
	private MaterialPropertyBlock materialPropertyBlock_1;

	// Token: 0x04002EB7 RID: 11959
	private Vector3 vector3_0;

	// Token: 0x04002EB8 RID: 11960
	private bool bool_0;

	// Token: 0x04002EB9 RID: 11961
	private bool bool_1;

	// Token: 0x04002EBA RID: 11962
	[SerializeField]
	private MeshRenderer _renderer;

	// Token: 0x04002EBB RID: 11963
	[SerializeField]
	private Vector2 _minMaxDistanceToFade = new Vector2(20f, 30f);

	// Token: 0x04002EBC RID: 11964
	[SerializeField]
	private AnimationCurve _lightPillarFade = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04002EBD RID: 11965
	[Space]
	[SerializeField]
	private MeshRenderer _rendererGlow;

	// Token: 0x04002EBE RID: 11966
	[SerializeField]
	private Vector2 _minMaxDistanceGlowToFade = new Vector2(20f, 30f);

	// Token: 0x04002EBF RID: 11967
	[SerializeField]
	private AnimationCurve _lightPillarGlowFade = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04002EC0 RID: 11968
	[Space]
	[SerializeField]
	[Range(0f, 1f)]
	private float _heightFade;

	// Token: 0x04002EC1 RID: 11969
	[SerializeField]
	[Range(0f, 1f)]
	private float _speed = 0.75f;

	// Token: 0x04002EC2 RID: 11970
	[SerializeField]
	private ParticleSystem _fire;

	// Token: 0x04002EC3 RID: 11971
	private bool bool_2;
}
