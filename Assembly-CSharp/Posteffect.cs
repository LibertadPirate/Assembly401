using System;
using UnityEngine;

// Token: 0x020008DE RID: 2270
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class Posteffect : MonoBehaviour
{
	// Token: 0x17000ADE RID: 2782
	// (get) Token: 0x06004983 RID: 18819 RVA: 0x001A8BDA File Offset: 0x001A6DDA
	// (set) Token: 0x06004984 RID: 18820 RVA: 0x001A8BE2 File Offset: 0x001A6DE2
	public float EffectAmount
	{
		get
		{
			return this._effectAmount;
		}
		set
		{
			this._effectAmount = Mathf.Clamp01(value);
		}
	}

	// Token: 0x06004985 RID: 18821 RVA: 0x003A06A4 File Offset: 0x0039E8A4
	public virtual void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (this.EffectShader == null)
		{
			Debug.Log("Post effect shader is not set up!");
			base.enabled = false;
		}
		else if (!this.EffectShader.isSupported)
		{
			Debug.Log(this.EffectShader.name + " is not supported");
			base.enabled = false;
		}
		this.EffectMaterial = new Material(this.EffectShader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	// Token: 0x06004986 RID: 18822 RVA: 0x001A8BF0 File Offset: 0x001A6DF0
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (Math.Abs(this.EffectAmount) < Mathf.Epsilon)
		{
			GClass860.BlitOrCopy(source, destanation);
			return;
		}
		this.EffectMaterial.SetFloat(this.EffectValueName, this.EffectAmount);
		Graphics.Blit(source, destanation, this.EffectMaterial);
	}

	// Token: 0x04003F5B RID: 16219
	[SerializeField]
	protected Shader EffectShader;

	// Token: 0x04003F5C RID: 16220
	[SerializeField]
	protected string EffectValueName = "Effect amount";

	// Token: 0x04003F5D RID: 16221
	[Range(0f, 1f)]
	[SerializeField]
	private float _effectAmount;

	// Token: 0x04003F5E RID: 16222
	protected Material EffectMaterial;
}
