using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x0200088B RID: 2187
public class EyeBurn : MonoBehaviour
{
	// Token: 0x17000AB6 RID: 2742
	// (get) Token: 0x06004712 RID: 18194 RVA: 0x001A6F09 File Offset: 0x001A5109
	// (set) Token: 0x06004713 RID: 18195 RVA: 0x001A6F11 File Offset: 0x001A5111
	public bool EyesBurn { get; set; }

	// Token: 0x06004714 RID: 18196 RVA: 0x001A6F1A File Offset: 0x001A511A
	public void Awake()
	{
		this.list_0 = new List<EyeBurn.Class611>();
		this._ssaaPropagator = base.GetComponent<SSAAPropagator>();
	}

	// Token: 0x06004715 RID: 18197 RVA: 0x001A6F33 File Offset: 0x001A5133
	public void OnEnable()
	{
		this.Awake();
	}

	// Token: 0x06004716 RID: 18198 RVA: 0x001A6F3B File Offset: 0x001A513B
	public void OnDisable()
	{
		this.list_0.Clear();
		this.ClearEyeBurnRT();
	}

	// Token: 0x06004717 RID: 18199 RVA: 0x0038E060 File Offset: 0x0038C260
	public void Update()
	{
		if (this.list_0.Count != 0 && !this.IsPaused)
		{
			RenderTexture active = RenderTexture.active;
			Graphics.SetRenderTarget(this.method_0());
			GL.Clear(true, true, Color.clear);
			this.EyeBurnScreenEffect.SetTexture(EyeBurn.int_1, this.method_0());
			for (int i = 0; i < this.list_0.Count; i++)
			{
				float num = Mathf.Clamp01(1f - (Time.timeSinceLevelLoad - this.list_0[i].StartTime) / this.list_0[i].MaxTime);
				float scaleCoef = this._scaleCoefCurve.Evaluate(num);
				this.Draw(this.list_0[i].ScreenPosition, this.list_0[i].Scale, this.list_0[i].Rotation, this.list_0[i].Material, num, scaleCoef);
			}
			RenderTexture.active = active;
			return;
		}
	}

	// Token: 0x06004718 RID: 18200 RVA: 0x0038E16C File Offset: 0x0038C36C
	public void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.GetSourceDestination(out source, out destination);
		}
		Graphics.Blit(source, destination, this.EyeBurnScreenEffect);
		if (this._ssaaPropagator != null)
		{
			this._ssaaPropagator.ReleaseSourceDestination(source, destination);
		}
	}

	// Token: 0x06004719 RID: 18201 RVA: 0x0038E1CC File Offset: 0x0038C3CC
	public void Burn(Vector3 position, float stregnth, Vector2 deltaRotation)
	{
		float num = Mathf.Lerp(this._scaleMinMax.x, this._scaleMinMax.y, stregnth);
		Vector3 scale = new Vector3(num, num / (float)Screen.height * (float)Screen.width);
		float eyeBurnTime = this._eyeBurnMaxTime * stregnth;
		Vector3 screenPosition = CameraClass.Instance.Camera.WorldToViewportPoint(position);
		if (!this.method_4(screenPosition))
		{
			return;
		}
		this.method_2(screenPosition, scale, eyeBurnTime);
		this.method_3(new Vector2(deltaRotation.x, -deltaRotation.y), scale, eyeBurnTime);
		if (this.coroutine_0 != null)
		{
			base.StopCoroutine(this.coroutine_0);
		}
		this.coroutine_0 = base.StartCoroutine(this.method_1(this._eyeBurnMaxTime));
	}

	// Token: 0x0600471A RID: 18202 RVA: 0x0038E288 File Offset: 0x0038C488
	public void Draw(Vector3 position, Vector3 scale, float rotation, Material material, float coef, float scaleCoef)
	{
		material.SetPass(0);
		material.SetFloat("_Rotation", rotation);
		material.SetFloat("_Coef", coef);
		float x = position.x - scale.x * scaleCoef;
		float x2 = position.x + scale.x * scaleCoef;
		float y = -position.y - scale.y * scaleCoef;
		float y2 = -position.y + scale.y * scaleCoef;
		GL.Begin(7);
		material.SetPass(0);
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(x, y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(x2, y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(x2, y2, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(x, y2, 0f);
		GL.End();
	}

	// Token: 0x0600471B RID: 18203 RVA: 0x0038E384 File Offset: 0x0038C584
	public RenderTexture method_0()
	{
		if (this.renderTexture_0 != null)
		{
			return this.renderTexture_0;
		}
		this.renderTexture_0 = new RenderTexture(Screen.currentResolution.width, Screen.currentResolution.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Default)
		{
			name = "EyeBurnRT",
			autoGenerateMips = false,
			useMipMap = false
		};
		return this.renderTexture_0;
	}

	// Token: 0x0600471C RID: 18204 RVA: 0x001A6F4E File Offset: 0x001A514E
	public IEnumerator method_1(float t)
	{
		EyeBurn.Class612 @class = new EyeBurn.Class612(0);
		@class.eyeBurn_0 = this;
		@class.t = t;
		return @class;
	}

	// Token: 0x0600471D RID: 18205 RVA: 0x0038E3F0 File Offset: 0x0038C5F0
	public void method_2(Vector3 screenPosition, Vector3 scale, float eyeBurnTime)
	{
		Material[] eyeBurnEffectMaterial = this._eyeBurnEffectMaterial;
		int num = this.int_0 + 1;
		this.int_0 = num;
		Material material = eyeBurnEffectMaterial[num % this._eyeBurnEffectMaterial.Length];
		int num2 = UnityEngine.Random.Range(0, 360);
		Vector3 screenPosition2 = this.method_5(screenPosition);
		EyeBurn.Class611 item = new EyeBurn.Class611(screenPosition2, material, (float)num2, scale, Time.timeSinceLevelLoad, eyeBurnTime);
		this.vector3_0 = screenPosition2;
		this.list_0.Add(item);
	}

	// Token: 0x0600471E RID: 18206 RVA: 0x0038E45C File Offset: 0x0038C65C
	public void method_3(Vector3 direction, Vector3 scale, float eyeBurnTime)
	{
		Vector3 normalized = direction.normalized;
		int num = Mathf.Min(this.MaxTrailLength, (int)(direction.magnitude / this.TrailSpotEvery));
		if (num < 1)
		{
			return;
		}
		Vector3 vector = this.vector3_0 + normalized * this.TrailSpotShift * scale.x;
		for (int i = 0; i < num; i++)
		{
			Material material = this._eyeBurnTrailMaterial[UnityEngine.Random.Range(0, this._eyeBurnTrailMaterial.Length)];
			int num2 = UnityEngine.Random.Range(0, 360);
			Vector3 vector2 = scale * this.trailDecreaseCurve.Evaluate((float)i);
			EyeBurn.Class611 item = new EyeBurn.Class611(vector, material, (float)num2, vector2, Time.timeSinceLevelLoad, eyeBurnTime);
			this.list_0.Add(item);
			vector += normalized * this.TrailSpotShift * vector2.x;
		}
	}

	// Token: 0x0600471F RID: 18207 RVA: 0x0038E540 File Offset: 0x0038C740
	public bool method_4(Vector3 screenPosition)
	{
		return screenPosition.x < 1f && screenPosition.x > 0f && screenPosition.y < 1f && screenPosition.y > 0f && screenPosition.z > 0f;
	}

	// Token: 0x06004720 RID: 18208 RVA: 0x001A6F64 File Offset: 0x001A5164
	public Vector3 method_5(Vector3 screenPosition)
	{
		return new Vector3(screenPosition.x * 2f - 1f, screenPosition.y * 2f - 1f, screenPosition.z);
	}

	// Token: 0x06004721 RID: 18209 RVA: 0x001A6F95 File Offset: 0x001A5195
	public void ClearEyeBurnRT()
	{
		RenderTexture active = RenderTexture.active;
		Graphics.SetRenderTarget(this.method_0());
		GL.Clear(true, true, Color.clear);
		RenderTexture.active = active;
	}

	// Token: 0x04003B7F RID: 15231
	public Material EyeBurnScreenEffect;

	// Token: 0x04003B80 RID: 15232
	[SerializeField]
	private Material[] _eyeBurnEffectMaterial;

	// Token: 0x04003B81 RID: 15233
	[SerializeField]
	private Material[] _eyeBurnTrailMaterial;

	// Token: 0x04003B82 RID: 15234
	[SerializeField]
	private Vector2 _scaleMinMax;

	// Token: 0x04003B83 RID: 15235
	[SerializeField]
	private float _eyeBurnMaxTime = 100f;

	// Token: 0x04003B84 RID: 15236
	[SerializeField]
	private float TrailSpotEvery = 0.4f;

	// Token: 0x04003B85 RID: 15237
	[SerializeField]
	private float TrailSpotShift = 0.15f;

	// Token: 0x04003B86 RID: 15238
	[SerializeField]
	private AnimationCurve trailDecreaseCurve;

	// Token: 0x04003B87 RID: 15239
	[SerializeField]
	private int MaxTrailLength = 8;

	// Token: 0x04003B88 RID: 15240
	[SerializeField]
	private AnimationCurve _scaleCoefCurve;

	// Token: 0x04003B89 RID: 15241
	[CompilerGenerated]
	private bool bool_0;

	// Token: 0x04003B8A RID: 15242
	public bool IsPaused;

	// Token: 0x04003B8B RID: 15243
	private const string string_0 = "_Rotation";

	// Token: 0x04003B8C RID: 15244
	private const string string_1 = "_Coef";

	// Token: 0x04003B8D RID: 15245
	private RenderTexture renderTexture_0;

	// Token: 0x04003B8E RID: 15246
	private Coroutine coroutine_0;

	// Token: 0x04003B8F RID: 15247
	private List<EyeBurn.Class611> list_0 = new List<EyeBurn.Class611>();

	// Token: 0x04003B90 RID: 15248
	private int int_0;

	// Token: 0x04003B91 RID: 15249
	private Vector3 vector3_0;

	// Token: 0x04003B92 RID: 15250
	private static readonly int int_1 = Shader.PropertyToID("_EyeBurnTex");

	// Token: 0x04003B93 RID: 15251
	protected SSAAPropagator _ssaaPropagator;

	// Token: 0x0200254F RID: 9551
	public class Class611
	{
		// Token: 0x0601169C RID: 71324 RVA: 0x00234F2D File Offset: 0x0023312D
		public Class611(Vector3 screenPosition, Material material, float rotation, Vector3 scale, float startTime, float maxTime)
		{
			this.ScreenPosition = screenPosition;
			this.Material = material;
			this.Rotation = rotation;
			this.Scale = scale;
			this.StartTime = startTime;
			this.MaxTime = maxTime;
		}

		// Token: 0x0400DBDC RID: 56284
		public Vector3 ScreenPosition;

		// Token: 0x0400DBDD RID: 56285
		public Material Material;

		// Token: 0x0400DBDE RID: 56286
		public float Rotation;

		// Token: 0x0400DBDF RID: 56287
		public Vector3 Scale;

		// Token: 0x0400DBE0 RID: 56288
		public float StartTime;

		// Token: 0x0400DBE1 RID: 56289
		public float MaxTime;
	}
}
