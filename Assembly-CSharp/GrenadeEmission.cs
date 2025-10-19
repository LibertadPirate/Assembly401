using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Audio.SpatialSystem;
using Comfort.Common;
using EFT;
using EFT.EnvironmentEffect;
using UnityEngine;

// Token: 0x020008CF RID: 2255
public class GrenadeEmission : MonoBehaviour
{
	// Token: 0x17000AD8 RID: 2776
	// (get) Token: 0x0600490B RID: 18699 RVA: 0x001A86D2 File Offset: 0x001A68D2
	// (set) Token: 0x0600490C RID: 18700 RVA: 0x001A86DA File Offset: 0x001A68DA
	public string PoolName
	{
		get
		{
			return this.string_0;
		}
		set
		{
			this.string_0 = value;
		}
	}

	// Token: 0x0600490D RID: 18701 RVA: 0x0039D10C File Offset: 0x0039B30C
	public void AttachTo(Transform t, Vector3 offset)
	{
		this.transform_0 = t;
		this.vector3_0 = offset;
		this.vector3_1 = base.transform.position;
		if (this.transform_0 == null)
		{
			return;
		}
		base.transform.position = this.transform_0.position + this.transform_0.rotation * this.vector3_0;
		base.transform.rotation = this.transform_0.rotation;
	}

	// Token: 0x0600490E RID: 18702 RVA: 0x0039D190 File Offset: 0x0039B390
	public void OnValidate()
	{
		this._startSpeed = new Vector2[this._crucialSystems.Length];
		for (int i = 0; i < this._crucialSystems.Length; i++)
		{
			this._startSpeed[i] = new Vector2(this._crucialSystems[i].main.startSpeed.constantMin, this._crucialSystems[i].main.startSpeed.constantMax);
		}
		this._extrusion = base.gameObject.GetComponentInChildren<ColliderExtrusion>();
		this._particleSystemRenderers = base.GetComponentsInChildren<ParticleSystemRenderer>();
	}

	// Token: 0x0600490F RID: 18703 RVA: 0x0039D22C File Offset: 0x0039B42C
	public void method_0()
	{
		if (!GrenadeEmission.EnableMBOITEmission || !WindowsManager.InstanceIsActive())
		{
			return;
		}
		GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
		if (particlesManager == null)
		{
			return;
		}
		for (int i = 0; i < this._otherParticlesSystem.Count; i++)
		{
			if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(this._otherParticlesSystem[i].GetComponent<ParticleSystemRenderer>()))
			{
				particlesManager.AddParticleSystem(this._otherParticlesSystem[i], true);
			}
		}
	}

	// Token: 0x06004910 RID: 18704 RVA: 0x0039D298 File Offset: 0x0039B498
	public void StartEmission(float prewarm)
	{
		this.float_3 = Time.time - prewarm;
		this.vector3_1 = base.transform.position;
		this.method_7();
		this.UpdateExternalForces(false);
		this.method_0();
		this.betterSource_0 = Singleton<BetterAudio>.Instance.GetSource(BetterAudio.AudioSourceGroupType.Environment, true, true);
		this.betterSource_0.SetRolloff(25f);
		this.betterSource_0.StartTrackingPosition(base.transform, default(Vector3));
		MonoBehaviourSingleton<SpatialAudioSystem>.Instance.ProcessSourceOcclusion(this.betterSource_0, EOcclusionTest.ContinuousPropagated, default(Vector3));
		if (this._startAudioClip == null)
		{
			this.betterSource_0.Loop = true;
			this.betterSource_0.Play(this._audioClip, null, 1f, 1f, false, false);
		}
		else
		{
			this.betterSource_0.Loop = false;
			this.betterSource_0.source1.clip = this._startAudioClip;
			base.StartCoroutine(this.method_3(this._startAudioClip.length));
		}
		if (prewarm > 0f)
		{
			this.method_8(prewarm);
		}
		this._particleSystem.Play(true);
		if (this._fillSystem != null)
		{
			base.StartCoroutine(this.method_5());
		}
	}

	// Token: 0x06004911 RID: 18705 RVA: 0x001A86E3 File Offset: 0x001A68E3
	public void SetFillParams(float timePastSinceStart, float lifetimeLeft)
	{
		this.float_0 = Mathf.Max(0f, this._defaultStartFillDelay - timePastSinceStart);
		this.float_1 = lifetimeLeft - this.float_0 - 1f;
	}

	// Token: 0x06004912 RID: 18706 RVA: 0x0039D3D8 File Offset: 0x0039B5D8
	public void UpdateExternalForces(bool indoor)
	{
		ParticleSystem[] crucialSystems = this._crucialSystems;
		for (int i = 0; i < crucialSystems.Length; i++)
		{
			crucialSystems[i].externalForces.enabled = !indoor;
		}
	}

	// Token: 0x06004913 RID: 18707 RVA: 0x0039D410 File Offset: 0x0039B610
	public void method_1(bool indoor)
	{
		if ((indoor && this.float_2 >= 1f) | (!indoor && this.float_2 <= 0f))
		{
			return;
		}
		float num = Time.deltaTime;
		num = (indoor ? num : (-num));
		this.float_2 += num;
		this.float_2 = Mathf.Clamp01(this.float_2);
		for (int i = 0; i < this.list_0.Count; i++)
		{
			GrenadeEmission.Class625 @class = this.list_0[i];
			@class.Material.SetFloat(GrenadeEmission.int_0, this.float_2);
			if (WindowsManager.InstanceIsActive())
			{
				GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
				if (particlesManager != null)
				{
					particlesManager.UpdateParticleSystemMaterial(@class.ParticleSystem, @class.Material);
				}
			}
		}
	}

	// Token: 0x06004914 RID: 18708 RVA: 0x0039D4E0 File Offset: 0x0039B6E0
	public void LateUpdate()
	{
		this.method_2();
		if (this.transform_0 == null)
		{
			return;
		}
		base.transform.position = this.transform_0.position + this.transform_0.rotation * this.vector3_0;
		base.transform.rotation = this.transform_0.rotation;
		if (EnvironmentManager.Instance)
		{
			EnvironmentType environmentByPos = EnvironmentManager.Instance.GetEnvironmentByPos(base.transform.position);
			this.method_1(environmentByPos == EnvironmentType.Indoor);
		}
		if (Vector3.Distance(this.vector3_1, base.transform.position) > 0.25f)
		{
			this.vector3_1 = base.transform.position;
			this.UpdateExternalForces(this.bool_0);
			if (Time.time > this.float_3 + 2f)
			{
				this.Precaution();
			}
		}
	}

	// Token: 0x06004915 RID: 18709 RVA: 0x0039D5C8 File Offset: 0x0039B7C8
	public void method_2()
	{
		if (this.list_0 != null && this.list_0.Count > 0 && this._extrusion != null)
		{
			foreach (GrenadeEmission.Class625 @class in this.list_0)
			{
				@class.Material.SetVector(GrenadeEmission.int_1, this._extrusion.transform.position);
			}
		}
	}

	// Token: 0x06004916 RID: 18710 RVA: 0x0039D65C File Offset: 0x0039B85C
	[ContextMenu("Start Fill")]
	public void StartFill()
	{
		this._particleSystem.Play(true);
		this.TryAddParticleSystemToMBOIT(this._particleSystem);
		if (this._fillSystem != null)
		{
			base.StartCoroutine(this.method_5());
		}
		base.StartCoroutine(this.method_6(90));
	}

	// Token: 0x06004917 RID: 18711 RVA: 0x001A8711 File Offset: 0x001A6911
	public IEnumerator method_3(float delay)
	{
		GrenadeEmission.Class628 @class = new GrenadeEmission.Class628(0);
		@class.grenadeEmission_0 = this;
		@class.delay = delay;
		return @class;
	}

	// Token: 0x06004918 RID: 18712 RVA: 0x001A8727 File Offset: 0x001A6927
	public IEnumerator method_4(float delay)
	{
		GrenadeEmission.Class629 @class = new GrenadeEmission.Class629(0);
		@class.grenadeEmission_0 = this;
		@class.delay = delay;
		return @class;
	}

	// Token: 0x06004919 RID: 18713 RVA: 0x001A873D File Offset: 0x001A693D
	public IEnumerator method_5()
	{
		GrenadeEmission.Class627 @class = new GrenadeEmission.Class627(0);
		@class.grenadeEmission_0 = this;
		return @class;
	}

	// Token: 0x0600491A RID: 18714 RVA: 0x001A874C File Offset: 0x001A694C
	public IEnumerator method_6(int time)
	{
		GrenadeEmission.Class631 @class = new GrenadeEmission.Class631(0);
		@class.grenadeEmission_0 = this;
		@class.time = time;
		return @class;
	}

	// Token: 0x0600491B RID: 18715 RVA: 0x0039D6AC File Offset: 0x0039B8AC
	public void method_7()
	{
		foreach (ParticleSystem particleSystem in base.GetComponentsInChildren<ParticleSystem>())
		{
			ParticleSystemRenderer component = particleSystem.GetComponent<ParticleSystemRenderer>();
			this.list_0.Add(new GrenadeEmission.Class625
			{
				ParticleSystem = particleSystem,
				Material = component.material
			});
		}
	}

	// Token: 0x0600491C RID: 18716 RVA: 0x0039D6FC File Offset: 0x0039B8FC
	public void method_8(float prewarmTime)
	{
		ParticleSystem[] crucialSystems = this._crucialSystems;
		for (int i = 0; i < crucialSystems.Length; i++)
		{
			crucialSystems[i].Simulate(prewarmTime, false, true);
		}
	}

	// Token: 0x0600491D RID: 18717 RVA: 0x0039D72C File Offset: 0x0039B92C
	public void StopEmission(Grenade grenade)
	{
		this._particleSystem.Stop(true);
		if (this.betterSource_0 != null)
		{
			if (this._endAudioClip == null)
			{
				this.betterSource_0.VolumeFadeOut(1f, new Action(this.method_10));
			}
			else
			{
				this.betterSource_0.Loop = false;
				this.betterSource_0.Play(this._endAudioClip, null, 1f, 1f, false, false);
				base.StartCoroutine(this.method_4(this._endAudioClip.length));
			}
		}
		base.StartCoroutine(this.method_9(this._removalDelay, 5f));
	}

	// Token: 0x0600491E RID: 18718 RVA: 0x001A8762 File Offset: 0x001A6962
	public IEnumerator method_9(float delay, float refreshRate)
	{
		GrenadeEmission.Class630 @class = new GrenadeEmission.Class630(0);
		@class.grenadeEmission_0 = this;
		@class.delay = delay;
		@class.refreshRate = refreshRate;
		return @class;
	}

	// Token: 0x0600491F RID: 18719 RVA: 0x001A877F File Offset: 0x001A697F
	public void method_10()
	{
		if (this.betterSource_0 == null)
		{
			return;
		}
		this.betterSource_0.Release();
		this.betterSource_0 = null;
		this.transform_0 = null;
	}

	// Token: 0x06004920 RID: 18720 RVA: 0x0039D7DC File Offset: 0x0039B9DC
	public void Clear()
	{
		this.transform_0 = null;
		this._particleSystem.Clear();
		if (!GrenadeEmission.EnableMBOITEmission || !WindowsManager.InstanceIsActive())
		{
			return;
		}
		GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
		if (particlesManager == null)
		{
			return;
		}
		this.method_11(this._particleSystem, particlesManager);
		this.method_11(this._fillSystem, particlesManager);
		for (int i = 0; i < this._crucialSystems.Length; i++)
		{
			this.method_11(this._crucialSystems[i], particlesManager);
		}
		for (int j = 0; j < this._otherParticlesSystem.Count; j++)
		{
			if (!(this._otherParticlesSystem[j] == null))
			{
				particlesManager.RemoveParticleSystem(this._otherParticlesSystem[j]);
			}
		}
	}

	// Token: 0x06004921 RID: 18721 RVA: 0x001A87A9 File Offset: 0x001A69A9
	public void method_11(ParticleSystem system, GClass1000 manager)
	{
		if (system == null)
		{
			return;
		}
		if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(system.GetComponent<ParticleSystemRenderer>()))
		{
			manager.RemoveParticleSystem(system);
		}
	}

	// Token: 0x06004922 RID: 18722 RVA: 0x001A87C9 File Offset: 0x001A69C9
	public void Stall(Throwable obj)
	{
		this.Precaution();
	}

	// Token: 0x06004923 RID: 18723 RVA: 0x0039D898 File Offset: 0x0039BA98
	public void Precaution()
	{
		float t = 1f;
		float t2 = 1f;
		Ray ray = new Ray(base.transform.position + Vector3.up * 0.2f, base.transform.forward);
		RaycastHit raycastHit;
		if (Physics.Raycast(ray, out raycastHit, 1f, LayerMask.GetMask(new string[]
		{
			"Terrain",
			"LowPolyCollider"
		})))
		{
			t = raycastHit.distance;
		}
		float num = Mathf.Lerp(-1f, 1f, t);
		if (num < 0f)
		{
			ray.direction = -base.transform.forward;
			if (Physics.Raycast(ray, out raycastHit, 1f, LayerMask.GetMask(new string[]
			{
				"Terrain",
				"LowPolyCollider"
			})))
			{
				t2 = raycastHit.distance;
			}
			num = Mathf.Lerp(0f, num, t2);
		}
		this.TryAddParticleSystemToMBOIT(this._particleSystem);
		for (int i = 0; i < this._crucialSystems.Length; i++)
		{
			ParticleSystem particleSystem = this._crucialSystems[i];
			ParticleSystem.MainModule main = particleSystem.main;
			Vector2 vector = this._startSpeed[i] * num;
			main.startSpeed = ((vector.y < vector.x) ? new ParticleSystem.MinMaxCurve(vector.y, vector.x) : new ParticleSystem.MinMaxCurve(vector.x, vector.y));
			this.TryAddParticleSystemToMBOIT(particleSystem);
		}
	}

	// Token: 0x06004924 RID: 18724 RVA: 0x0039DA20 File Offset: 0x0039BC20
	public void TryAddParticleSystemToMBOIT(ParticleSystem system)
	{
		if (system == null)
		{
			return;
		}
		if (!GrenadeEmission.EnableMBOITEmission || !WindowsManager.InstanceIsActive())
		{
			return;
		}
		if (!WindowsManager.IsParticleSystemRendererSuitableForMBOIT(system.GetComponent<ParticleSystemRenderer>()))
		{
			return;
		}
		GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
		if (particlesManager != null)
		{
			particlesManager.AddParticleSystem(system, true);
		}
	}

	// Token: 0x06004925 RID: 18725 RVA: 0x0039DA6C File Offset: 0x0039BC6C
	public void EnableRenderers(bool value)
	{
		ParticleSystemRenderer[] particleSystemRenderers = this._particleSystemRenderers;
		for (int i = 0; i < particleSystemRenderers.Length; i++)
		{
			particleSystemRenderers[i].enabled = value;
		}
	}

	// Token: 0x04003E9F RID: 16031
	private Transform transform_0;

	// Token: 0x04003EA0 RID: 16032
	private Vector3 vector3_0;

	// Token: 0x04003EA1 RID: 16033
	private string string_0;

	// Token: 0x04003EA2 RID: 16034
	public static bool EnableMBOITEmission = true;

	// Token: 0x04003EA3 RID: 16035
	[SerializeField]
	private ParticleSystem _particleSystem;

	// Token: 0x04003EA4 RID: 16036
	[SerializeField]
	private ParticleSystem[] _crucialSystems;

	// Token: 0x04003EA5 RID: 16037
	[SerializeField]
	private ParticleSystem _fillSystem;

	// Token: 0x04003EA6 RID: 16038
	[SerializeField]
	private List<ParticleSystem> _otherParticlesSystem;

	// Token: 0x04003EA7 RID: 16039
	[SerializeField]
	private ParticleSystemRenderer[] _particleSystemRenderers = Array.Empty<ParticleSystemRenderer>();

	// Token: 0x04003EA8 RID: 16040
	[SerializeField]
	private float _defaultStartFillDelay = 25f;

	// Token: 0x04003EA9 RID: 16041
	[SerializeField]
	private float _startFillSize = 3.5f;

	// Token: 0x04003EAA RID: 16042
	[SerializeField]
	private float _startFillDistance = 1f;

	// Token: 0x04003EAB RID: 16043
	private float float_0 = 25f;

	// Token: 0x04003EAC RID: 16044
	private float float_1 = 65f;

	// Token: 0x04003EAD RID: 16045
	private bool bool_0;

	// Token: 0x04003EAE RID: 16046
	[SerializeField]
	private AudioClip _startAudioClip;

	// Token: 0x04003EAF RID: 16047
	[SerializeField]
	private AudioClip _audioClip;

	// Token: 0x04003EB0 RID: 16048
	[SerializeField]
	private AudioClip _endAudioClip;

	// Token: 0x04003EB1 RID: 16049
	[SerializeField]
	private float _removalDelay = 90f;

	// Token: 0x04003EB2 RID: 16050
	private Vector3 vector3_1;

	// Token: 0x04003EB3 RID: 16051
	private BetterSource betterSource_0;

	// Token: 0x04003EB4 RID: 16052
	private List<GrenadeEmission.Class625> list_0 = new List<GrenadeEmission.Class625>();

	// Token: 0x04003EB5 RID: 16053
	private float float_2;

	// Token: 0x04003EB6 RID: 16054
	private float float_3;

	// Token: 0x04003EB7 RID: 16055
	[Header("Auto-fill parameters")]
	[SerializeField]
	private ColliderExtrusion _extrusion;

	// Token: 0x04003EB8 RID: 16056
	[SerializeField]
	private Vector2[] _startSpeed;

	// Token: 0x04003EB9 RID: 16057
	private static readonly int int_0 = Shader.PropertyToID("_Indoor");

	// Token: 0x04003EBA RID: 16058
	private static readonly int int_1 = Shader.PropertyToID("_GrenadeWorldPosition");

	// Token: 0x04003EBB RID: 16059
	public Action OnRemove;

	// Token: 0x0200257C RID: 9596
	public class Class625
	{
		// Token: 0x0400DCF4 RID: 56564
		public ParticleSystem ParticleSystem;

		// Token: 0x0400DCF5 RID: 56565
		public Material Material;
	}

	// Token: 0x0200257D RID: 9597
	[CompilerGenerated]
	[Serializable]
	public class Class626
	{
		// Token: 0x060116E2 RID: 71394 RVA: 0x00235183 File Offset: 0x00233383
		public bool method_0(ParticleSystem x)
		{
			return x.particleCount > 1;
		}

		// Token: 0x0400DCF6 RID: 56566
		public static readonly GrenadeEmission.Class626 class626_0 = new GrenadeEmission.Class626();

		// Token: 0x0400DCF7 RID: 56567
		public static Func<ParticleSystem, bool> func_0;
	}
}
