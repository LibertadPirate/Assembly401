using System;
using EFT.BlitDebug;
using UnityEngine;

// Token: 0x02000074 RID: 116
[ExecuteInEditMode]
[AddComponentMenu("Colorful/Glitch")]
public class CC_Glitch : CC_Base
{
	// Token: 0x1700011B RID: 283
	// (get) Token: 0x0600031E RID: 798 RVA: 0x0017765E File Offset: 0x0017585E
	public bool IsActive
	{
		get
		{
			return this.m_Activated;
		}
	}

	// Token: 0x0600031F RID: 799 RVA: 0x00177666 File Offset: 0x00175866
	public virtual void OnEnable()
	{
		this.m_Camera = base.GetComponent<Camera>();
	}

	// Token: 0x06000320 RID: 800 RVA: 0x00177674 File Offset: 0x00175874
	public override void Start()
	{
		base.Start();
		this.m_DurationTimerEnd = UnityEngine.Random.Range(this.randomDuration.x, this.randomDuration.y);
	}

	// Token: 0x06000321 RID: 801 RVA: 0x00274214 File Offset: 0x00272414
	public virtual void Update()
	{
		if (this.m_Activated)
		{
			this.m_DurationTimer += Time.deltaTime;
			if (this.m_DurationTimer >= this.m_DurationTimerEnd)
			{
				this.m_DurationTimer = 0f;
				this.m_Activated = false;
				this.m_EveryTimerEnd = UnityEngine.Random.Range(this.randomEvery.x, this.randomEvery.y);
				return;
			}
		}
		else
		{
			this.m_EveryTimer += Time.deltaTime;
			if (this.m_EveryTimer >= this.m_EveryTimerEnd)
			{
				this.m_EveryTimer = 0f;
				this.m_Activated = true;
				this.m_DurationTimerEnd = UnityEngine.Random.Range(this.randomDuration.x, this.randomDuration.y);
			}
		}
	}

	// Token: 0x06000322 RID: 802 RVA: 0x002742D4 File Offset: 0x002724D4
	public virtual void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!this.m_Activated)
		{
			Graphics.Blit(source, destination);
			return;
		}
		if (this.mode == CC_Glitch.Mode.Interferences)
		{
			this.DoInterferences(source, destination, this.interferencesSettings);
			return;
		}
		if (this.mode == CC_Glitch.Mode.Tearing)
		{
			this.DoTearing(source, destination, this.tearingSettings);
			return;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(this.m_Camera.pixelWidth, this.m_Camera.pixelHeight, 0, RenderTextureFormat.ARGB32);
		temporary.name = "CC_Glith RT";
		this.DoTearing(source, temporary, this.tearingSettings);
		this.DoInterferences(temporary, destination, this.interferencesSettings);
		temporary.Release();
	}

	// Token: 0x06000323 RID: 803 RVA: 0x0017769D File Offset: 0x0017589D
	public virtual void DoInterferences(RenderTexture source, RenderTexture destination, CC_Glitch.InterferenceSettings settings)
	{
		base.material.SetVector(CC_Glitch.int_0, new Vector3(settings.speed, settings.density, settings.maxDisplacement));
		DebugGraphics.Blit(source, destination, base.material, 0);
	}

	// Token: 0x06000324 RID: 804 RVA: 0x0027436C File Offset: 0x0027256C
	public virtual void DoTearing(RenderTexture source, RenderTexture destination, CC_Glitch.TearingSettings settings)
	{
		base.material.SetVector(CC_Glitch.int_0, new Vector4(settings.speed, settings.intensity, settings.maxDisplacement, settings.yuvOffset));
		int pass = 1;
		if (settings.allowFlipping && settings.yuvColorBleeding)
		{
			pass = 4;
		}
		else if (settings.allowFlipping)
		{
			pass = 2;
		}
		else if (settings.yuvColorBleeding)
		{
			pass = 3;
		}
		DebugGraphics.Blit(source, destination, base.material, pass);
	}

	// Token: 0x040001D1 RID: 465
	public bool randomActivation;

	// Token: 0x040001D2 RID: 466
	public Vector2 randomEvery = new Vector2(1f, 2f);

	// Token: 0x040001D3 RID: 467
	public Vector2 randomDuration = new Vector2(1f, 2f);

	// Token: 0x040001D4 RID: 468
	public CC_Glitch.Mode mode;

	// Token: 0x040001D5 RID: 469
	public CC_Glitch.InterferenceSettings interferencesSettings;

	// Token: 0x040001D6 RID: 470
	public CC_Glitch.TearingSettings tearingSettings;

	// Token: 0x040001D7 RID: 471
	protected Camera m_Camera;

	// Token: 0x040001D8 RID: 472
	protected bool m_Activated = true;

	// Token: 0x040001D9 RID: 473
	protected float m_EveryTimer;

	// Token: 0x040001DA RID: 474
	protected float m_EveryTimerEnd;

	// Token: 0x040001DB RID: 475
	protected float m_DurationTimer;

	// Token: 0x040001DC RID: 476
	protected float m_DurationTimerEnd;

	// Token: 0x040001DD RID: 477
	private static readonly int int_0 = Shader.PropertyToID("_Params");

	// Token: 0x020021ED RID: 8685
	public enum Mode
	{
		// Token: 0x0400CF1A RID: 53018
		Interferences,
		// Token: 0x0400CF1B RID: 53019
		Tearing,
		// Token: 0x0400CF1C RID: 53020
		Complete
	}

	// Token: 0x020021EE RID: 8686
	[Serializable]
	public class InterferenceSettings
	{
		// Token: 0x0400CF1D RID: 53021
		public float speed = 10f;

		// Token: 0x0400CF1E RID: 53022
		public float density = 8f;

		// Token: 0x0400CF1F RID: 53023
		public float maxDisplacement = 2f;
	}

	// Token: 0x020021EF RID: 8687
	[Serializable]
	public class TearingSettings
	{
		// Token: 0x0400CF20 RID: 53024
		public float speed = 1f;

		// Token: 0x0400CF21 RID: 53025
		[Range(0f, 1f)]
		public float intensity = 0.25f;

		// Token: 0x0400CF22 RID: 53026
		[Range(0f, 0.5f)]
		public float maxDisplacement = 0.05f;

		// Token: 0x0400CF23 RID: 53027
		public bool allowFlipping;

		// Token: 0x0400CF24 RID: 53028
		public bool yuvColorBleeding = true;

		// Token: 0x0400CF25 RID: 53029
		[Range(-2f, 2f)]
		public float yuvOffset = 0.5f;
	}
}
