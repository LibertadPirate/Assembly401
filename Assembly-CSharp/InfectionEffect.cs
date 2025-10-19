using System;
using UnityEngine;

// Token: 0x020008AE RID: 2222
public class InfectionEffect : MonoBehaviour
{
	// Token: 0x17000AD1 RID: 2769
	// (get) Token: 0x06004861 RID: 18529 RVA: 0x001A7FB7 File Offset: 0x001A61B7
	// (set) Token: 0x06004862 RID: 18530 RVA: 0x001A7FBF File Offset: 0x001A61BF
	public float EffectValue
	{
		get
		{
			return this._effectValue;
		}
		set
		{
			this._effectValue = value;
		}
	}

	// Token: 0x06004863 RID: 18531 RVA: 0x001A7FC8 File Offset: 0x001A61C8
	public void Awake()
	{
		this.ssaapropagator_0 = base.GetComponent<SSAAPropagator>();
		this.vector4_0 = this._effectMaterial.GetVector(InfectionEffect.int_0);
	}

	// Token: 0x06004864 RID: 18532 RVA: 0x003996D8 File Offset: 0x003978D8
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

	// Token: 0x06004865 RID: 18533 RVA: 0x00399730 File Offset: 0x00397930
	public void method_0(RenderTexture source, RenderTexture destination)
	{
		this._effectValue = Mathf.Clamp01(this._effectValue);
		if (this._effectValue > 0f)
		{
			this.vector4_0.z = this._infectCurve.Evaluate(this._effectValue);
			this.vector4_0.w = this._refractCurve.Evaluate(this._effectValue);
			this._effectMaterial.SetVector(InfectionEffect.int_0, this.vector4_0);
			Graphics.Blit(source, destination, this._effectMaterial);
			return;
		}
		Graphics.Blit(source, destination);
	}

	// Token: 0x04003DCB RID: 15819
	private static int int_0 = Shader.PropertyToID("_MaskArea");

	// Token: 0x04003DCC RID: 15820
	[SerializeField]
	private Material _effectMaterial;

	// Token: 0x04003DCD RID: 15821
	[SerializeField]
	private AnimationCurve _refractCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04003DCE RID: 15822
	[SerializeField]
	private AnimationCurve _infectCurve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

	// Token: 0x04003DCF RID: 15823
	private SSAAPropagator ssaapropagator_0;

	// Token: 0x04003DD0 RID: 15824
	[SerializeField]
	[Range(0f, 1f)]
	private float _effectValue;

	// Token: 0x04003DD1 RID: 15825
	private Vector4 vector4_0;
}
