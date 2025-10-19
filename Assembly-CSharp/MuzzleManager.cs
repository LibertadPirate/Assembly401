using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using Systems.Effects;
using UnityEngine;

// Token: 0x020008C0 RID: 2240
public class MuzzleManager : BaseSystemComponent<MuzzleManager>, GInterface53, GInterface54, GInterface52, GInterface50
{
	// Token: 0x17000AD2 RID: 2770
	// (get) Token: 0x060048B5 RID: 18613 RVA: 0x001A83BC File Offset: 0x001A65BC
	// (set) Token: 0x060048B6 RID: 18614 RVA: 0x001A83C4 File Offset: 0x001A65C4
	public GameObject[] MuzzleJets { get; set; }

	// Token: 0x060048B7 RID: 18615 RVA: 0x0039B7D4 File Offset: 0x003999D4
	public void Awake()
	{
		if (this.JetLightCurve.postWrapMode == WrapMode.ClampForever && this.MoveCurve.postWrapMode == WrapMode.ClampForever)
		{
			this.float_2 = Mathf.Max(this.JetLightCurve.GetDuration(), this.MoveCurve.GetDuration());
		}
		else
		{
			this.float_2 = float.MaxValue;
		}
		float num;
		if (this.Light != null)
		{
			if (this.Light.LightIntensityCurve.postWrapMode == WrapMode.ClampForever)
			{
				num = this.Light.LightIntensityCurve.GetDuration();
				goto IL_85;
			}
		}
		num = float.MaxValue;
		IL_85:
		this.float_3 = num;
	}

	// Token: 0x060048B8 RID: 18616 RVA: 0x0039B86C File Offset: 0x00399A6C
	public void ManualUpdate()
	{
		float num = 1f - (this.float_0 - Time.time) / this.ShotLength;
		if (num <= this.float_2 || !this.bool_0)
		{
			this.SetT(num);
			this.bool_0 = (num > this.float_2);
		}
		this.method_1();
	}

	// Token: 0x060048B9 RID: 18617 RVA: 0x0039B8C0 File Offset: 0x00399AC0
	public void ManualLateUpdate()
	{
		float num = 1f - (this.float_0 - Time.time) / this.ShotLength;
		if (num <= this.float_3 || !this.bool_1)
		{
			this.method_2(num);
			this.bool_1 = (num > this.float_3);
		}
		Effects instance = Singleton<Effects>.Instance;
		if (!instance)
		{
			return;
		}
		instance.UpdateMBOITIndoorAttenuation();
	}

	// Token: 0x060048BA RID: 18618 RVA: 0x001A83CD File Offset: 0x001A65CD
	public override void OnDisable()
	{
		base.OnDisable();
		this.method_3();
	}

	// Token: 0x060048BB RID: 18619 RVA: 0x0039B924 File Offset: 0x00399B24
	public void OnDestroy()
	{
		Effects instance = Singleton<Effects>.Instance;
		if (instance == null)
		{
			return;
		}
		MuzzleParticleContainer[] commonSystems = instance.MuzzleEffect.CommonSystems;
		instance.TryRemoveFromMBOITParticleManager(commonSystems);
	}

	// Token: 0x060048BC RID: 18620 RVA: 0x0039B954 File Offset: 0x00399B54
	public void SetT(float t)
	{
		if (this.JetMaterial != null)
		{
			this.JetMaterial.SetVector(MuzzleManager.int_0, new Vector4(1f - this.JetLightCurve.Evaluate(t), this.MoveCurve.Evaluate(t), 0f, 0f));
		}
	}

	// Token: 0x060048BD RID: 18621 RVA: 0x0039B9AC File Offset: 0x00399BAC
	public void LauncherShot()
	{
		if (this.muzzleFume_1 != null)
		{
			for (int i = 0; i < this.muzzleFume_1.Length; i++)
			{
				this.muzzleFume_1[i].Emit(this);
			}
		}
	}

	// Token: 0x060048BE RID: 18622 RVA: 0x0039B9E4 File Offset: 0x00399BE4
	public void Shot(bool isVisible = true, float sqrCameraDistance = 0f)
	{
		this.float_0 = Time.time + this.ShotLength;
		if (this.JetMaterial != null)
		{
			MuzzleJet.RandomizeMaterial(this.JetMaterial, this.vector2_0);
		}
		if (this.muzzleParticlePivot_0 != null && (isVisible || (!isVisible && sqrCameraDistance < 4f)))
		{
			for (int i = 0; i < this.muzzleParticlePivot_0.Length; i++)
			{
				this.muzzleParticlePivot_0[i].Play(this);
			}
		}
		if (this.muzzleSparks_0 != null && (isVisible || (!isVisible && sqrCameraDistance < 4f)))
		{
			for (int j = 0; j < this.muzzleSparks_0.Length; j++)
			{
				this.muzzleSparks_0[j].Emit(this);
			}
		}
		if (this.muzzleFume_0 != null && ((isVisible && sqrCameraDistance < 100f) || (!isVisible && sqrCameraDistance < 4f)))
		{
			for (int k = 0; k < this.muzzleFume_0.Length; k++)
			{
				this.muzzleFume_0[k].Emit(this);
			}
		}
		if (this.muzzleSmoke_0 != null && ((isVisible && sqrCameraDistance < 100f) || (!isVisible && sqrCameraDistance < 4f)))
		{
			for (int l = 0; l < this.muzzleSmoke_0.Length; l++)
			{
				this.muzzleSmoke_0[l].Shot();
			}
		}
		if (this.float_1 > 0f && (isVisible || (!isVisible && sqrCameraDistance < 400f)))
		{
			this.Light.method_0();
		}
		if (this.heatEmitter_0 != null && (isVisible || (!isVisible && sqrCameraDistance < 400f)))
		{
			for (int m = 0; m < this.heatEmitter_0.Length; m++)
			{
				this.heatEmitter_0[m].OnShot();
			}
		}
		if (this.heatHazeEmitter_0 != null && (isVisible || (!isVisible && sqrCameraDistance < 400f)))
		{
			for (int n = 0; n < this.heatHazeEmitter_0.Length; n++)
			{
				this.heatHazeEmitter_0[n].OnShot(this);
			}
		}
	}

	// Token: 0x060048BF RID: 18623 RVA: 0x0039BBAC File Offset: 0x00399DAC
	public void Play(EMuzzleParticlePivot pivot, Transform pTransform)
	{
		MuzzleManager.Class622 @class = new MuzzleManager.Class622();
		@class.pivot = pivot;
		Effects instance = Singleton<Effects>.Instance;
		MuzzleParticleContainer[] commonSystems = instance.MuzzleEffect.CommonSystems;
		instance.TryAddToMBOITParticleManager(commonSystems);
		ParticleSystem rootParticleSystem = commonSystems.First(new Func<MuzzleParticleContainer, bool>(@class.method_0)).RootParticleSystem;
		rootParticleSystem.transform.position = pTransform.position;
		rootParticleSystem.transform.rotation = pTransform.rotation;
		rootParticleSystem.Stop(true);
		rootParticleSystem.Play(true);
	}

	// Token: 0x060048C0 RID: 18624 RVA: 0x0039BC24 File Offset: 0x00399E24
	public void Emit(Vector3 position, Vector3 velocity, float time, float gravity, float drag, float lifeTime, byte emission, byte size, byte turbulence, byte frequency)
	{
		Singleton<Effects>.Instance.MuzzleEffect.Spark.EmitSeg(position, velocity, time, gravity, drag, lifeTime, emission, size, turbulence, frequency);
	}

	// Token: 0x060048C1 RID: 18625 RVA: 0x0039BC58 File Offset: 0x00399E58
	public void Emit_1(Vector3 position, Vector3 velocity, float size, float lifetime, Color32 color)
	{
		Singleton<Effects>.Instance.MuzzleEffect.Fume.Emit(new ParticleSystem.EmitParams
		{
			position = position,
			startLifetime = lifetime,
			velocity = velocity,
			randomSeed = GClass2608.Uint(),
			startColor = color,
			startSize = size,
			rotation = GClass2608.FloatRotation()
		}, 1);
	}

	// Token: 0x060048C2 RID: 18626 RVA: 0x0039BCC8 File Offset: 0x00399EC8
	public void Emit_1(Vector3 position, float rotation, Vector3 velocity, float size, float lifetime, Color32 color)
	{
		Singleton<Effects>.Instance.MuzzleEffect.HeatHaze.Emit(new ParticleSystem.EmitParams
		{
			position = position,
			rotation = rotation,
			velocity = velocity,
			startSize = size,
			startLifetime = lifetime,
			startColor = color
		}, 1);
	}

	// Token: 0x060048C3 RID: 18627 RVA: 0x0039BD28 File Offset: 0x00399F28
	public void UpdateJetsAndFumes()
	{
		MuzzleManager.Class623 @class = new MuzzleManager.Class623();
		Transform transform = this.Hierarchy.FindTransform("mod_launcher");
		this.muzzleFume_1 = (transform ? transform.GetComponentsInChildrenActiveIgnoreFirstLevel<MuzzleFume>().ToArray() : new MuzzleFume[0]);
		@class.launcherGo = this.muzzleFume_1.Select(new Func<MuzzleFume, GameObject>(MuzzleManager.Class621.class621_0.method_0)).ToArray<GameObject>();
		this.MuzzleJets = this.Hierarchy.GetComponentsInChildren<MuzzleEffect>(true).Where(new Func<MuzzleEffect, bool>(@class.method_0)).Select(new Func<MuzzleEffect, GameObject>(MuzzleManager.Class621.class621_0.method_1)).Distinct<GameObject>().ToArray<GameObject>();
		List<GameObject> list = new List<GameObject>();
		int num = 0;
		GameObject gameObject = null;
		for (int i = 0; i < this.MuzzleJets.Length; i++)
		{
			if (this.MuzzleJets[i].name == "extractor_smoke")
			{
				gameObject = this.MuzzleJets[i];
			}
			else
			{
				int num2 = TransformHelperClass.NumParents(this.MuzzleJets[i].transform, this.Hierarchy, 0);
				if (num < num2)
				{
					list.Clear();
					list.Add(this.MuzzleJets[i]);
					num = num2;
				}
				else if (num == num2)
				{
					list.Add(this.MuzzleJets[i]);
				}
			}
		}
		if (gameObject != null)
		{
			list.Add(gameObject);
		}
		this.MuzzleJets = list.ToArray();
		this.muzzleParticlePivot_0 = this.method_0<MuzzleParticlePivot>();
		this.muzzleFume_0 = this.method_0<MuzzleFume>();
		this.muzzleSmoke_0 = this.method_0<MuzzleSmoke>();
		this.muzzleSparks_0 = this.method_0<MuzzleSparks>();
		this.muzzleJet_0 = this.method_0<MuzzleJet>();
		this.float_1 = this.muzzleJet_0.Sum(new Func<MuzzleJet, float>(MuzzleManager.Class621.class621_0.method_2));
		this.vector2_0 = new Vector2(1f / (float)this.AtlasXCount, 1f / (float)this.AtlasYCount);
		if (this.JetMaterial != null)
		{
			MuzzleJet.UpdateOrCreateMesh(this.muzzleJet_0, this.Hierarchy.FindTransform(this.MeshParentName) ?? this.Hierarchy, this.JetMaterial, this.vector2_0);
		}
		this.heatHazeEmitter_0 = this.method_0<HeatHazeEmitter>();
	}

	// Token: 0x060048C4 RID: 18628 RVA: 0x0039BF8C File Offset: 0x0039A18C
	public T[] method_0<T>() where T : MonoBehaviour
	{
		List<T> list = new List<T>();
		for (int i = 0; i < this.MuzzleJets.Length; i++)
		{
			T[] components = this.MuzzleJets[i].GetComponents<T>();
			if (components.Length != 0)
			{
				list.AddRange(components);
			}
		}
		return list.ToArray();
	}

	// Token: 0x060048C5 RID: 18629 RVA: 0x0039BFD4 File Offset: 0x0039A1D4
	public void method_1()
	{
		if (this.muzzleFume_0 == null)
		{
			return;
		}
		for (int i = 0; i < this.muzzleFume_0.Length; i++)
		{
			this.muzzleFume_0[i].UpdateValues();
		}
	}

	// Token: 0x060048C6 RID: 18630 RVA: 0x0039C00C File Offset: 0x0039A20C
	public void LateUpdateMuzzleEffectsValues(Camera cam)
	{
		if (this.muzzleSmoke_0 == null)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		if (deltaTime < 1E-45f)
		{
			return;
		}
		for (int i = 0; i < this.muzzleSmoke_0.Length; i++)
		{
			MuzzleSmoke muzzleSmoke = this.muzzleSmoke_0[i];
			if (!(muzzleSmoke == null) && muzzleSmoke.enabled)
			{
				muzzleSmoke.LateUpdateValues(cam, deltaTime);
			}
		}
	}

	// Token: 0x060048C7 RID: 18631 RVA: 0x0039C068 File Offset: 0x0039A268
	public void method_2(float t)
	{
		if (this.Light != null && this.muzzleJet_0 != null && this.muzzleJet_0.Length != 0 && this.float_1 > 0f)
		{
			this.Light.SetIntensity(this.Light.LightIntensityCurve.Evaluate(t));
		}
	}

	// Token: 0x060048C8 RID: 18632 RVA: 0x0039C0C0 File Offset: 0x0039A2C0
	public void method_3()
	{
		if (this.muzzleSmoke_0 == null)
		{
			return;
		}
		for (int i = this.muzzleSmoke_0.Length - 1; i >= 0; i--)
		{
			MuzzleSmoke muzzleSmoke = this.muzzleSmoke_0[i];
			if (muzzleSmoke != null)
			{
				muzzleSmoke.Clear();
			}
		}
	}

	// Token: 0x060048C9 RID: 18633 RVA: 0x0039C104 File Offset: 0x0039A304
	public void method_4()
	{
		if (this.Hierarchy == null)
		{
			return;
		}
		this.Light = this.Hierarchy.GetComponentInChildrenActiveIgnoreFirstLevel<MuzzleLight>();
		if (this.Light != null)
		{
			return;
		}
		this.Light = new GameObject("Muzzle Light", new Type[]
		{
			typeof(MuzzleLight)
		}).GetComponent<MuzzleLight>();
		Transform transform = TransformHelperClass.FindTransformRecursive(this.Hierarchy, "fireport", false);
		Transform transform2 = (transform == null) ? this.Hierarchy : transform.transform;
		this.Light.transform.parent = transform2.parent;
		this.Light.transform.position = transform2.position;
		this.Light.transform.localPosition = new Vector3(this.Light.transform.localPosition.x - 0.05f, this.Light.transform.localPosition.y, this.Light.transform.localPosition.z);
	}

	// Token: 0x04003E43 RID: 15939
	private const string string_0 = "Muzzle Light";

	// Token: 0x04003E44 RID: 15940
	public Material JetMaterial;

	// Token: 0x04003E45 RID: 15941
	public int AtlasXCount;

	// Token: 0x04003E46 RID: 15942
	public int AtlasYCount;

	// Token: 0x04003E47 RID: 15943
	public AnimationCurve MoveCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	// Token: 0x04003E48 RID: 15944
	public AnimationCurve JetLightCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	// Token: 0x04003E49 RID: 15945
	public float ShotLength = 0.1f;

	// Token: 0x04003E4A RID: 15946
	public bool TestPlay;

	// Token: 0x04003E4B RID: 15947
	public bool TestShoot;

	// Token: 0x04003E4C RID: 15948
	public bool TestHold;

	// Token: 0x04003E4D RID: 15949
	public float TestDebugPosition;

	// Token: 0x04003E4E RID: 15950
	public float TestDelay;

	// Token: 0x04003E4F RID: 15951
	public MuzzleLight Light;

	// Token: 0x04003E50 RID: 15952
	public string MeshParentName = "weapon";

	// Token: 0x04003E51 RID: 15953
	private MuzzleJet[] muzzleJet_0;

	// Token: 0x04003E52 RID: 15954
	private MuzzleSparks[] muzzleSparks_0;

	// Token: 0x04003E53 RID: 15955
	private MuzzleFume[] muzzleFume_0;

	// Token: 0x04003E54 RID: 15956
	private MuzzleFume[] muzzleFume_1;

	// Token: 0x04003E55 RID: 15957
	private MuzzleSmoke[] muzzleSmoke_0;

	// Token: 0x04003E56 RID: 15958
	private MuzzleParticlePivot[] muzzleParticlePivot_0;

	// Token: 0x04003E57 RID: 15959
	private HeatEmitter[] heatEmitter_0;

	// Token: 0x04003E58 RID: 15960
	private HeatHazeEmitter[] heatHazeEmitter_0;

	// Token: 0x04003E59 RID: 15961
	private Vector2 vector2_0;

	// Token: 0x04003E5A RID: 15962
	private float float_0;

	// Token: 0x04003E5B RID: 15963
	public Transform Hierarchy;

	// Token: 0x04003E5C RID: 15964
	private float float_1;

	// Token: 0x04003E5D RID: 15965
	private static readonly int int_0 = Shader.PropertyToID("_ShotVals");

	// Token: 0x04003E5E RID: 15966
	private float float_2;

	// Token: 0x04003E5F RID: 15967
	private float float_3;

	// Token: 0x04003E60 RID: 15968
	private bool bool_0;

	// Token: 0x04003E61 RID: 15969
	private bool bool_1;

	// Token: 0x04003E62 RID: 15970
	[CompilerGenerated]
	private GameObject[] gameObject_0;

	// Token: 0x02002575 RID: 9589
	[CompilerGenerated]
	[Serializable]
	public class Class621
	{
		// Token: 0x060116CD RID: 71373 RVA: 0x00235105 File Offset: 0x00233305
		public GameObject method_0(MuzzleFume f)
		{
			return f.gameObject;
		}

		// Token: 0x060116CE RID: 71374 RVA: 0x0023510D File Offset: 0x0023330D
		public GameObject method_1(MuzzleEffect x)
		{
			return x.gameObject;
		}

		// Token: 0x060116CF RID: 71375 RVA: 0x00235115 File Offset: 0x00233315
		public float method_2(MuzzleJet x)
		{
			return x.Chance;
		}

		// Token: 0x0400DCE0 RID: 56544
		public static readonly MuzzleManager.Class621 class621_0 = new MuzzleManager.Class621();

		// Token: 0x0400DCE1 RID: 56545
		public static Func<MuzzleFume, GameObject> func_0;

		// Token: 0x0400DCE2 RID: 56546
		public static Func<MuzzleEffect, GameObject> func_1;

		// Token: 0x0400DCE3 RID: 56547
		public static Func<MuzzleJet, float> func_2;
	}

	// Token: 0x02002576 RID: 9590
	[CompilerGenerated]
	public class Class622
	{
		// Token: 0x060116D1 RID: 71377 RVA: 0x00235125 File Offset: 0x00233325
		public bool method_0(MuzzleParticleContainer container)
		{
			return container.Pivot == this.pivot;
		}

		// Token: 0x0400DCE4 RID: 56548
		public EMuzzleParticlePivot pivot;
	}

	// Token: 0x02002577 RID: 9591
	[CompilerGenerated]
	public class Class623
	{
		// Token: 0x060116D3 RID: 71379 RVA: 0x0023513D File Offset: 0x0023333D
		public bool method_0(MuzzleEffect x)
		{
			return !this.launcherGo.Contains(x.gameObject);
		}

		// Token: 0x0400DCE5 RID: 56549
		public GameObject[] launcherGo;
	}
}
