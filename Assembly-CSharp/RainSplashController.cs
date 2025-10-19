using System;
using UnityEngine;

// Token: 0x02000920 RID: 2336
public class RainSplashController : MonoBehaviour
{
	// Token: 0x17000B23 RID: 2851
	// (get) Token: 0x06004BC1 RID: 19393 RVA: 0x001AA34A File Offset: 0x001A854A
	// (set) Token: 0x06004BC2 RID: 19394 RVA: 0x001AA352 File Offset: 0x001A8552
	public float Intensity
	{
		get
		{
			return this.float_0;
		}
		set
		{
			this.float_0 = Mathf.Clamp01(value);
		}
	}

	// Token: 0x06004BC3 RID: 19395 RVA: 0x001AA360 File Offset: 0x001A8560
	public void Init(Camera targetCamera)
	{
		this.transform_0 = targetCamera.transform;
	}

	// Token: 0x06004BC4 RID: 19396 RVA: 0x001AA36E File Offset: 0x001A856E
	public void Awake()
	{
		this.gclass3727_0 = new GClass3727(300, 42, 0);
	}

	// Token: 0x06004BC5 RID: 19397 RVA: 0x003AE9DC File Offset: 0x003ACBDC
	public void Update()
	{
		if (this.transform_0 == null)
		{
			return;
		}
		int num = Mathf.FloorToInt(this._maxGeneratedParticlesInFrame * this.float_0);
		Color32 startColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
		ParticleSystem.EmitParams emitParams = new ParticleSystem.EmitParams
		{
			velocity = Vector3.zero
		};
		for (int i = 0; i < num; i++)
		{
			float num2 = (1f - this._dispersionCurve.Evaluate(this.gclass3727_0.Next())) * (this._maxDistance - this._minDistance) + this._minDistance;
			float num3 = 1f - this._falloffCurve.Evaluate(num2 / this._maxDistance);
			startColor.a = (byte)Mathf.RoundToInt((num3 * 0.7f + this.gclass3727_0.Next() * num3 * 0.3f) * 255f);
			emitParams.position = Vector3.up * this._splashesOffset;
			emitParams.startSize = this._particleSizeRange.x + this.gclass3727_0.Next() * (this._particleSizeRange.y - this._particleSizeRange.x);
			emitParams.startLifetime = this._splashLifetime * 0.7f + this.gclass3727_0.Next() * this._splashLifetime * 0.3f;
			emitParams.startColor = startColor;
			this._splashes.Emit(emitParams, 1);
		}
	}

	// Token: 0x04004295 RID: 17045
	[SerializeField]
	private DepthPhotograper _depthPhoto;

	// Token: 0x04004296 RID: 17046
	[SerializeField]
	private ParticleSystem _splashes;

	// Token: 0x04004297 RID: 17047
	[SerializeField]
	private float _splashLifetime = 0.3f;

	// Token: 0x04004298 RID: 17048
	[SerializeField]
	private Vector2 _particleSizeRange = new Vector2(0.01f, 0.08f);

	// Token: 0x04004299 RID: 17049
	[SerializeField]
	private float _splashesOffset;

	// Token: 0x0400429A RID: 17050
	[SerializeField]
	private float _minDistance = 1.25f;

	// Token: 0x0400429B RID: 17051
	[SerializeField]
	private float _maxDistance = 20f;

	// Token: 0x0400429C RID: 17052
	[SerializeField]
	private float _maxGeneratedParticlesInFrame = 50f;

	// Token: 0x0400429D RID: 17053
	[SerializeField]
	private AnimationCurve _falloffCurve;

	// Token: 0x0400429E RID: 17054
	[SerializeField]
	private AnimationCurve _dispersionCurve;

	// Token: 0x0400429F RID: 17055
	private Transform transform_0;

	// Token: 0x040042A0 RID: 17056
	private float float_0;

	// Token: 0x040042A1 RID: 17057
	private GClass3727 gclass3727_0;
}
