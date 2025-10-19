using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.EnvironmentEffect;
using UnityEngine;

namespace EFT
{
	// Token: 0x020012DD RID: 4829
	public class ThermobaricRenderer : MonoBehaviour
	{
		// Token: 0x17001732 RID: 5938
		// (set) Token: 0x06009C05 RID: 39941 RVA: 0x001DF72C File Offset: 0x001DD92C
		public bool IsDebug
		{
			set
			{
				this._debug = value;
				this._debugStepByStep = value;
				this.OnValidate();
			}
		}

		// Token: 0x06009C06 RID: 39942 RVA: 0x001DF742 File Offset: 0x001DD942
		public void Awake()
		{
			ThermobaricRenderer.Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(this);
			this.method_0();
		}

		// Token: 0x06009C07 RID: 39943 RVA: 0x004D4144 File Offset: 0x004D2344
		public void method_0()
		{
			ParticleSystem[] componentsInChildren = base.GetComponentsInChildren<ParticleSystem>(true);
			if (componentsInChildren != null && componentsInChildren.Length != 0)
			{
				this.gstruct285_0 = new ThermobaricRenderer.GStruct285[componentsInChildren.Length];
				for (int i = 0; i < this.gstruct285_0.Length; i++)
				{
					ParticleSystemRenderer component = componentsInChildren[i].GetComponent<ParticleSystemRenderer>();
					this.gstruct285_0[i] = new ThermobaricRenderer.GStruct285
					{
						System = componentsInChildren[i],
						Renderer = component,
						Material = component.material
					};
				}
				return;
			}
		}

		// Token: 0x06009C08 RID: 39944 RVA: 0x001DF756 File Offset: 0x001DD956
		public IEnumerable<ParticleSystem> method_1()
		{
			ThermobaricRenderer.Class1808 @class = new ThermobaricRenderer.Class1808(-2);
			@class.thermobaricRenderer_0 = this;
			return @class;
		}

		// Token: 0x06009C09 RID: 39945 RVA: 0x004D41C0 File Offset: 0x004D23C0
		public void Start()
		{
			foreach (ThermobaricRenderer.ParticlesConfig particlesConfig in this._controlledSystems)
			{
				this.dictionary_0[particlesConfig.ParticleSystem] = new ParticleSystem.Particle[particlesConfig.ParticleSystem.main.maxParticles];
			}
			foreach (ThermobaricRenderer.ParticlesConfig particlesConfig2 in this._controlledSystems)
			{
				this.dictionary_1[particlesConfig2.ParticleSystem] = particlesConfig2;
			}
			this.dictionary_0[this._debugPS] = new ParticleSystem.Particle[this._debugPS.main.maxParticles];
			this.dictionary_1[this._debugPS] = new ThermobaricRenderer.ParticlesConfig
			{
				ParticleSystem = this._debugPS,
				ExpandDuration = 1f
			};
		}

		// Token: 0x06009C0A RID: 39946 RVA: 0x004D42A4 File Offset: 0x004D24A4
		public void OnValidate()
		{
			this._debugPS.gameObject.SetActive(this._debug);
			ThermobaricRenderer.ParticlesConfig[] controlledSystems = this._controlledSystems;
			for (int i = 0; i < controlledSystems.Length; i++)
			{
				controlledSystems[i].ParticleSystem.gameObject.SetActive(!this._debug);
			}
		}

		// Token: 0x06009C0B RID: 39947 RVA: 0x004D42FC File Offset: 0x004D24FC
		[ContextMenu("TestPush")]
		public void method_2()
		{
			this.Start();
			List<Vector3> list = new List<Vector3>();
			for (int i = 0; i < 100; i++)
			{
				list.Add(base.transform.position + UnityEngine.Random.insideUnitSphere * 5f);
			}
			this.Push(list, base.transform.position, Vector3.down);
		}

		// Token: 0x06009C0C RID: 39948 RVA: 0x004D4360 File Offset: 0x004D2560
		public void Push(IEnumerable<Vector3> explosionPositions, Vector3 explosionCenter, Vector3 forward)
		{
			this.hashSet_0.Clear();
			foreach (Vector3 position in explosionPositions)
			{
				this.hashSet_0.Add(new GClass1897.GStruct176(position, 1f, 0));
			}
			this.Push(this.hashSet_0, explosionCenter, forward);
		}

		// Token: 0x06009C0D RID: 39949 RVA: 0x004D43D4 File Offset: 0x004D25D4
		public void Push(HashSet<GClass1897.GStruct176> explosionNodes, Vector3 explosionCenter, Vector3 forward)
		{
			this.vector3_0 = explosionCenter;
			this.UpdateIndoorAttenuation(explosionCenter);
			if (this.gstruct285_0 != null && this.gstruct285_0.Length != 0)
			{
				this.TryAddToMBOITParticleManager(this.gstruct285_0);
			}
			foreach (ParticleSystem particleSystem in this._explosionCenters)
			{
				particleSystem.transform.position = explosionCenter;
				particleSystem.transform.rotation = Quaternion.LookRotation(-forward);
				particleSystem.Play(true);
			}
			base.StopAllCoroutines();
			if (this._debug && this._debugStepByStep)
			{
				base.StartCoroutine(this.method_6(explosionNodes, this._debugPS, this.dictionary_0[this._debugPS]));
				return;
			}
			foreach (ParticleSystem particleSystem2 in this.method_1())
			{
				base.StartCoroutine(this.method_5(explosionCenter, explosionNodes, particleSystem2, this.dictionary_0[particleSystem2], this.dictionary_1[particleSystem2]));
			}
		}

		// Token: 0x06009C0E RID: 39950 RVA: 0x004D44EC File Offset: 0x004D26EC
		public void UpdateIndoorAttenuation(Vector3 position)
		{
			if (!EnvironmentManager.Instance)
			{
				return;
			}
			if (this.gstruct285_0 != null && this.gstruct285_0.Length != 0)
			{
				EnvironmentType environmentByPos = EnvironmentManager.Instance.GetEnvironmentByPos(position);
				this.method_3(this.gstruct285_0, environmentByPos == EnvironmentType.Indoor, true);
				return;
			}
		}

		// Token: 0x06009C0F RID: 39951 RVA: 0x004D4538 File Offset: 0x004D2738
		public void method_3(ThermobaricRenderer.GStruct285[] particleData, bool indoor, bool instant = false)
		{
			if ((indoor && this.float_0 >= 1f) | (!indoor && this.float_0 <= 0f))
			{
				return;
			}
			float num = instant ? 1f : Time.deltaTime;
			num = (indoor ? num : (-num));
			this.float_0 += num;
			this.float_0 = Mathf.Clamp01(this.float_0);
			foreach (ThermobaricRenderer.GStruct285 gstruct in particleData)
			{
				gstruct.Material.SetFloat(ThermobaricRenderer.int_0, this.float_0);
				if (WindowsManager.InstanceIsActive())
				{
					GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
					if (particlesManager != null)
					{
						particlesManager.UpdateParticleSystemMaterial(gstruct.System, gstruct.Material);
					}
				}
			}
		}

		// Token: 0x06009C10 RID: 39952 RVA: 0x004D460C File Offset: 0x004D280C
		public void TryAddToMBOITParticleManager(ThermobaricRenderer.GStruct285[] containers)
		{
			if (!WindowsManager.InstanceIsActive())
			{
				return;
			}
			GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
			if (particlesManager == null)
			{
				return;
			}
			if (containers != null && containers.Length != 0)
			{
				foreach (ThermobaricRenderer.GStruct285 gstruct in containers)
				{
					if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(gstruct.Renderer))
					{
						particlesManager.AddParticleSystem(gstruct.System, true);
					}
				}
				return;
			}
		}

		// Token: 0x06009C11 RID: 39953 RVA: 0x001DF766 File Offset: 0x001DD966
		public void OnDestroy()
		{
			if (this.gstruct285_0 != null && this.gstruct285_0.Length != 0)
			{
				this.method_4(this.gstruct285_0);
			}
		}

		// Token: 0x06009C12 RID: 39954 RVA: 0x004D466C File Offset: 0x004D286C
		public void method_4(ThermobaricRenderer.GStruct285[] containers)
		{
			if (!WindowsManager.InstanceIsActive())
			{
				return;
			}
			GClass1000 particlesManager = WindowsManager.Instance.ParticlesManager;
			if (particlesManager == null)
			{
				return;
			}
			if (containers != null && containers.Length != 0)
			{
				foreach (ThermobaricRenderer.GStruct285 gstruct in containers)
				{
					if (WindowsManager.IsParticleSystemRendererSuitableForMBOIT(gstruct.Renderer))
					{
						particlesManager.RemoveParticleSystem(gstruct.System);
					}
				}
				return;
			}
		}

		// Token: 0x06009C13 RID: 39955 RVA: 0x001DF785 File Offset: 0x001DD985
		public static float smethod_0(float start, float end, float value)
		{
			end -= start;
			return end * (-Mathf.Pow(2f, -10f * value) + 1f) + start;
		}

		// Token: 0x06009C14 RID: 39956 RVA: 0x001DF7AA File Offset: 0x001DD9AA
		public IEnumerator method_5(Vector3 origin, HashSet<GClass1897.GStruct176> explosionNodes, ParticleSystem ps, ParticleSystem.Particle[] buffer, ThermobaricRenderer.ParticlesConfig config)
		{
			ThermobaricRenderer.Class1806 @class = new ThermobaricRenderer.Class1806(0);
			@class.thermobaricRenderer_0 = this;
			@class.origin = origin;
			@class.explosionNodes = explosionNodes;
			@class.ps = ps;
			@class.buffer = buffer;
			@class.config = config;
			return @class;
		}

		// Token: 0x06009C15 RID: 39957 RVA: 0x001DF7DE File Offset: 0x001DD9DE
		public IEnumerator method_6(HashSet<GClass1897.GStruct176> nodes, ParticleSystem ps, ParticleSystem.Particle[] buffer)
		{
			ThermobaricRenderer.Class1807 @class = new ThermobaricRenderer.Class1807(0);
			@class.thermobaricRenderer_0 = this;
			@class.nodes = nodes;
			@class.ps = ps;
			@class.buffer = buffer;
			return @class;
		}

		// Token: 0x04007E77 RID: 32375
		private static readonly int int_0 = Shader.PropertyToID("_Indoor");

		// Token: 0x04007E78 RID: 32376
		private float float_0;

		// Token: 0x04007E79 RID: 32377
		[SerializeField]
		private ThermobaricRenderer.ParticlesConfig[] _controlledSystems;

		// Token: 0x04007E7A RID: 32378
		[SerializeField]
		private ParticleSystem _debugPS;

		// Token: 0x04007E7B RID: 32379
		[SerializeField]
		private ParticleSystem[] _explosionCenters;

		// Token: 0x04007E7C RID: 32380
		[SerializeField]
		private bool _debug;

		// Token: 0x04007E7D RID: 32381
		[SerializeField]
		private bool _debugStepByStep;

		// Token: 0x04007E7E RID: 32382
		private HashSet<GClass1897.GStruct176> hashSet_0 = new HashSet<GClass1897.GStruct176>();

		// Token: 0x04007E7F RID: 32383
		private Dictionary<ParticleSystem, ParticleSystem.Particle[]> dictionary_0 = new Dictionary<ParticleSystem, ParticleSystem.Particle[]>();

		// Token: 0x04007E80 RID: 32384
		private Dictionary<ParticleSystem, ThermobaricRenderer.ParticlesConfig> dictionary_1 = new Dictionary<ParticleSystem, ThermobaricRenderer.ParticlesConfig>();

		// Token: 0x04007E81 RID: 32385
		private ThermobaricRenderer.GStruct285[] gstruct285_0;

		// Token: 0x04007E82 RID: 32386
		public static ThermobaricRenderer Instance;

		// Token: 0x04007E83 RID: 32387
		private Vector3 vector3_0;

		// Token: 0x02002CA2 RID: 11426
		public struct GStruct285
		{
			// Token: 0x0400FB04 RID: 64260
			public ParticleSystem System;

			// Token: 0x0400FB05 RID: 64261
			public ParticleSystemRenderer Renderer;

			// Token: 0x0400FB06 RID: 64262
			public Material Material;
		}

		// Token: 0x02002CA3 RID: 11427
		[Serializable]
		public struct ParticlesConfig
		{
			// Token: 0x0400FB07 RID: 64263
			public ParticleSystem ParticleSystem;

			// Token: 0x0400FB08 RID: 64264
			public float InitialDelay;

			// Token: 0x0400FB09 RID: 64265
			public bool UseEase;

			// Token: 0x0400FB0A RID: 64266
			public float ExpandDuration;
		}

		// Token: 0x02002CA4 RID: 11428
		[CompilerGenerated]
		[Serializable]
		public class Class1805
		{
			// Token: 0x06013174 RID: 78196 RVA: 0x00247721 File Offset: 0x00245921
			public int method_0(GClass1897.GStruct176 cell)
			{
				return cell.StepsTo;
			}

			// Token: 0x0400FB0B RID: 64267
			public static readonly ThermobaricRenderer.Class1805 class1805_0 = new ThermobaricRenderer.Class1805();

			// Token: 0x0400FB0C RID: 64268
			public static Func<GClass1897.GStruct176, int> func_0;
		}
	}
}
