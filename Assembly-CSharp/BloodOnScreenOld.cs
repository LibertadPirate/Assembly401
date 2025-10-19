using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200086A RID: 2154
[Obsolete]
public class BloodOnScreenOld : Posteffect
{
	// Token: 0x17000A8D RID: 2701
	// (get) Token: 0x060045AB RID: 17835 RVA: 0x001A6034 File Offset: 0x001A4234
	// (set) Token: 0x060045AC RID: 17836 RVA: 0x001A603C File Offset: 0x001A423C
	public float Cutout
	{
		get
		{
			return this._cutout;
		}
		set
		{
			this._cutout = Mathf.Clamp01(value);
		}
	}

	// Token: 0x17000A8E RID: 2702
	// (get) Token: 0x060045AD RID: 17837 RVA: 0x001A604A File Offset: 0x001A424A
	public int TextureSetsAmount
	{
		get
		{
			return this._bloodData.Length;
		}
	}

	// Token: 0x060045AE RID: 17838 RVA: 0x003855F4 File Offset: 0x003837F4
	public override void Start()
	{
		base.Start();
		this.dictionary_0 = new Dictionary<int, BloodOnScreenOld.BloodData>(this._bloodData.Length);
		for (int i = 0; i < this._bloodData.Length; i++)
		{
			this.dictionary_0.Add(i, this._bloodData[i]);
		}
		this.SetTexture(0);
	}

	// Token: 0x060045AF RID: 17839 RVA: 0x0038564C File Offset: 0x0038384C
	public void SetTexture(int setNumber)
	{
		if (this.dictionary_0 == null)
		{
			this.dictionary_0 = new Dictionary<int, BloodOnScreenOld.BloodData>(this._bloodData.Length);
			for (int i = 0; i < this._bloodData.Length; i++)
			{
				this.dictionary_0.Add(i, this._bloodData[i]);
			}
		}
		setNumber = Mathf.Clamp(setNumber, 0, this.dictionary_0.Count - 1);
		this.EffectMaterial.SetTexture(this._dudvPropertyName, this.dictionary_0[setNumber].DuDv);
		this.EffectMaterial.SetTexture(this._bloodPropertyName, this.dictionary_0[setNumber].Blood);
	}

	// Token: 0x060045B0 RID: 17840 RVA: 0x003856FC File Offset: 0x003838FC
	public override void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (Math.Abs(base.EffectAmount) < Mathf.Epsilon)
		{
			GClass860.BlitOrCopy(source, destanation);
			return;
		}
		this.EffectMaterial.SetFloat(this._refractionPropertyName, this._refraction);
		this.EffectMaterial.SetFloat(this.EffectValueName, base.EffectAmount);
		this.EffectMaterial.SetFloat(this._bloodAmountPropertyName, this._bloodTextureAmount);
		this.EffectMaterial.SetFloat(this._cutoutPropertyName, this.Cutout);
		if (this.Mode == 0)
		{
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_0, new Vector4(this.InputMinL / 255f, this.InputMinL / 255f, this.InputMinL / 255f, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_1, new Vector4(this.InputMaxL / 255f, this.InputMaxL / 255f, this.InputMaxL / 255f, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_2, new Vector4(this.InputGammaL, this.InputGammaL, this.InputGammaL, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_3, new Vector4(this.OutputMinL / 255f, this.OutputMinL / 255f, this.OutputMinL / 255f, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_4, new Vector4(this.OutputMaxL / 255f, this.OutputMaxL / 255f, this.OutputMaxL / 255f, 1f));
		}
		else
		{
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_0, new Vector4(this.InputMinR / 255f, this.InputMinG / 255f, this.InputMinB / 255f, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_1, new Vector4(this.InputMaxR / 255f, this.InputMaxG / 255f, this.InputMaxB / 255f, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_2, new Vector4(this.InputGammaR, this.InputGammaG, this.InputGammaB, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_3, new Vector4(this.OutputMinR / 255f, this.OutputMinG / 255f, this.OutputMinB / 255f, 1f));
			this.EffectMaterial.SetVector(BloodOnScreenOld.int_4, new Vector4(this.OutputMaxR / 255f, this.OutputMaxG / 255f, this.OutputMaxB / 255f, 1f));
		}
		RenderTexture temporary = RenderTexture.GetTemporary(512, 512, 0);
		temporary.name = "BloodOnScreen T1";
		RenderTexture temporary2 = RenderTexture.GetTemporary(256, 256, 0);
		temporary2.name = "BloodOnScreen T2";
		Graphics.Blit(source, temporary);
		for (int i = 0; i < this._downsampling; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		this.EffectMaterial.SetTexture(BloodOnScreenOld.int_5, temporary);
		Graphics.Blit(source, destanation, this.EffectMaterial);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	// Token: 0x04003A02 RID: 14850
	[Header("Blood")]
	[SerializeField]
	private BloodOnScreenOld.BloodData[] _bloodData;

	// Token: 0x04003A03 RID: 14851
	[SerializeField]
	private string _dudvPropertyName = "_DudvMap";

	// Token: 0x04003A04 RID: 14852
	[SerializeField]
	private string _bloodPropertyName = "_BloodTex";

	// Token: 0x04003A05 RID: 14853
	[SerializeField]
	private string _bloodAmountPropertyName = "_BloodTextureAmount";

	// Token: 0x04003A06 RID: 14854
	[SerializeField]
	private string _cutoutPropertyName = "_Cutout";

	// Token: 0x04003A07 RID: 14855
	[Range(0f, 1f)]
	[SerializeField]
	private float _cutout;

	// Token: 0x04003A08 RID: 14856
	[Range(0f, 1f)]
	[SerializeField]
	private float _bloodTextureAmount = 0.5f;

	// Token: 0x04003A09 RID: 14857
	[Header("Refraction")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _refraction = 0.022f;

	// Token: 0x04003A0A RID: 14858
	[SerializeField]
	private string _refractionPropertyName = "_Refraction";

	// Token: 0x04003A0B RID: 14859
	[Header("Downsampling")]
	[Range(0f, 4f)]
	[SerializeField]
	private int _downsampling = 4;

	// Token: 0x04003A0C RID: 14860
	[Header("Color corection")]
	[HideInInspector]
	[SerializeField]
	public int Mode;

	// Token: 0x04003A0D RID: 14861
	[HideInInspector]
	[SerializeField]
	public float InputMinL;

	// Token: 0x04003A0E RID: 14862
	[HideInInspector]
	[SerializeField]
	public float InputMaxL = 255f;

	// Token: 0x04003A0F RID: 14863
	[HideInInspector]
	[SerializeField]
	public float InputGammaL = 1f;

	// Token: 0x04003A10 RID: 14864
	[HideInInspector]
	[SerializeField]
	public float InputMinR;

	// Token: 0x04003A11 RID: 14865
	[HideInInspector]
	[SerializeField]
	public float InputMaxR = 255f;

	// Token: 0x04003A12 RID: 14866
	[HideInInspector]
	[SerializeField]
	public float InputGammaR = 1f;

	// Token: 0x04003A13 RID: 14867
	[HideInInspector]
	[SerializeField]
	public float InputMinG;

	// Token: 0x04003A14 RID: 14868
	[HideInInspector]
	[SerializeField]
	public float InputMaxG = 255f;

	// Token: 0x04003A15 RID: 14869
	[HideInInspector]
	[SerializeField]
	public float InputGammaG = 1f;

	// Token: 0x04003A16 RID: 14870
	[HideInInspector]
	[SerializeField]
	public float InputMinB;

	// Token: 0x04003A17 RID: 14871
	[HideInInspector]
	[SerializeField]
	public float InputMaxB = 255f;

	// Token: 0x04003A18 RID: 14872
	[HideInInspector]
	[SerializeField]
	public float InputGammaB = 1f;

	// Token: 0x04003A19 RID: 14873
	[HideInInspector]
	[SerializeField]
	public float OutputMinL;

	// Token: 0x04003A1A RID: 14874
	[HideInInspector]
	[SerializeField]
	public float OutputMaxL = 255f;

	// Token: 0x04003A1B RID: 14875
	[HideInInspector]
	[SerializeField]
	public float OutputMinR;

	// Token: 0x04003A1C RID: 14876
	[HideInInspector]
	[SerializeField]
	public float OutputMaxR = 255f;

	// Token: 0x04003A1D RID: 14877
	[HideInInspector]
	[SerializeField]
	public float OutputMinG;

	// Token: 0x04003A1E RID: 14878
	[HideInInspector]
	[SerializeField]
	public float OutputMaxG = 255f;

	// Token: 0x04003A1F RID: 14879
	[HideInInspector]
	[SerializeField]
	public float OutputMinB;

	// Token: 0x04003A20 RID: 14880
	[HideInInspector]
	[SerializeField]
	public float OutputMaxB = 255f;

	// Token: 0x04003A21 RID: 14881
	private Dictionary<int, BloodOnScreenOld.BloodData> dictionary_0;

	// Token: 0x04003A22 RID: 14882
	private static readonly int int_0 = Shader.PropertyToID("_inputMin");

	// Token: 0x04003A23 RID: 14883
	private static readonly int int_1 = Shader.PropertyToID("_inputMax");

	// Token: 0x04003A24 RID: 14884
	private static readonly int int_2 = Shader.PropertyToID("_inputGamma");

	// Token: 0x04003A25 RID: 14885
	private static readonly int int_3 = Shader.PropertyToID("_outputMin");

	// Token: 0x04003A26 RID: 14886
	private static readonly int int_4 = Shader.PropertyToID("_outputMax");

	// Token: 0x04003A27 RID: 14887
	private static readonly int int_5 = Shader.PropertyToID("_Blured");

	// Token: 0x02002540 RID: 9536
	[Serializable]
	public struct BloodData
	{
		// Token: 0x0400DBA9 RID: 56233
		public Texture DuDv;

		// Token: 0x0400DBAA RID: 56234
		public Texture Blood;
	}
}
