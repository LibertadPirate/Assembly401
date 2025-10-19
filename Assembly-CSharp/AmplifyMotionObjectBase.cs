using System;
using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000064 RID: 100
[AddComponentMenu("")]
public class AmplifyMotionObjectBase : MonoBehaviour
{
	// Token: 0x17000116 RID: 278
	// (get) Token: 0x060002D6 RID: 726 RVA: 0x001770FD File Offset: 0x001752FD
	public bool Boolean_0
	{
		get
		{
			return this.bool_1;
		}
	}

	// Token: 0x17000117 RID: 279
	// (get) Token: 0x060002D7 RID: 727 RVA: 0x00177105 File Offset: 0x00175305
	public int Int32_0
	{
		get
		{
			return this.int_0;
		}
	}

	// Token: 0x17000118 RID: 280
	// (get) Token: 0x060002D8 RID: 728 RVA: 0x0017710D File Offset: 0x0017530D
	public ObjectType Type
	{
		get
		{
			return this.objectType_0;
		}
	}

	// Token: 0x060002D9 RID: 729 RVA: 0x002731A4 File Offset: 0x002713A4
	public void method_0(AmplifyMotionCamera camera)
	{
		Camera component = camera.GetComponent<Camera>();
		if ((component.cullingMask & 1 << base.gameObject.layer) != 0 && !this.dictionary_0.ContainsKey(component))
		{
			MotionState value;
			switch (this.objectType_0)
			{
			case ObjectType.Solid:
				value = new Class3640(camera, this);
				break;
			case ObjectType.Skinned:
				value = new Class3639(camera, this);
				break;
			case ObjectType.Cloth:
				value = new Class3637(camera, this);
				break;
			case ObjectType.Particle:
				value = new Class3638(camera, this);
				break;
			default:
				throw new Exception("[AmplifyMotion] Invalid object type.");
			}
			camera.RegisterObject(this);
			this.dictionary_0.Add(component, value);
		}
	}

	// Token: 0x060002DA RID: 730 RVA: 0x00273248 File Offset: 0x00271448
	public void method_1(AmplifyMotionCamera camera)
	{
		Camera component = camera.GetComponent<Camera>();
		MotionState motionState;
		if (this.dictionary_0.TryGetValue(component, out motionState))
		{
			camera.UnregisterObject(this);
			if (this.dictionary_0.TryGetValue(component, out motionState))
			{
				motionState.vmethod_1();
			}
			this.dictionary_0.Remove(component);
		}
	}

	// Token: 0x060002DB RID: 731 RVA: 0x00273298 File Offset: 0x00271498
	public bool method_2()
	{
		Renderer component = base.GetComponent<Renderer>();
		if (AmplifyMotionEffectBase.smethod_5(base.gameObject, false))
		{
			if (base.GetComponent<ParticleSystem>() != null)
			{
				this.objectType_0 = ObjectType.Particle;
				AmplifyMotionEffectBase.smethod_2(this);
			}
			else if (component != null)
			{
				if (component.GetType() == typeof(MeshRenderer))
				{
					this.objectType_0 = ObjectType.Solid;
				}
				else if (component.GetType() == typeof(SkinnedMeshRenderer))
				{
					if (base.GetComponent<Cloth>() != null)
					{
						this.objectType_0 = ObjectType.Cloth;
					}
					else
					{
						this.objectType_0 = ObjectType.Skinned;
					}
				}
				AmplifyMotionEffectBase.smethod_2(this);
			}
		}
		return component != null;
	}

	// Token: 0x060002DC RID: 732 RVA: 0x00273348 File Offset: 0x00271548
	public void OnEnable()
	{
		bool flag;
		if (flag = this.method_2())
		{
			if (this.objectType_0 == ObjectType.Cloth)
			{
				this.bool_1 = false;
			}
			else if (this.objectType_0 == ObjectType.Solid)
			{
				Rigidbody component = base.GetComponent<Rigidbody>();
				if (component != null && component.interpolation == RigidbodyInterpolation.None && !component.isKinematic)
				{
					this.bool_1 = true;
				}
			}
		}
		if (this.m_applyToChildren)
		{
			foreach (object obj in base.gameObject.transform)
			{
				AmplifyMotionEffectBase.RegisterRecursivelyS(((Transform)obj).gameObject);
			}
		}
		if (!flag)
		{
			base.enabled = false;
		}
	}

	// Token: 0x060002DD RID: 733 RVA: 0x00177115 File Offset: 0x00175315
	public void OnDisable()
	{
		AmplifyMotionEffectBase.smethod_3(this);
	}

	// Token: 0x060002DE RID: 734 RVA: 0x00273408 File Offset: 0x00271608
	public void method_3()
	{
		foreach (KeyValuePair<Camera, MotionState> keyValuePair in this.dictionary_0)
		{
			MotionState value = keyValuePair.Value;
			if (value.Owner.Initialized && !value.Error && !value.Initialized)
			{
				value.vmethod_0();
			}
		}
	}

	// Token: 0x060002DF RID: 735 RVA: 0x0017711D File Offset: 0x0017531D
	public void Start()
	{
		if (AmplifyMotionEffectBase.Instance != null)
		{
			this.method_3();
		}
		this.vector3_0 = base.transform.position;
	}

	// Token: 0x060002E0 RID: 736 RVA: 0x00177143 File Offset: 0x00175343
	public void Update()
	{
		if (AmplifyMotionEffectBase.Instance != null)
		{
			this.method_3();
		}
	}

	// Token: 0x060002E1 RID: 737 RVA: 0x00273460 File Offset: 0x00271660
	public static void smethod_0(Transform transform, AmplifyMotionObjectBase obj, int frame)
	{
		if (obj != null)
		{
			obj.int_1 = frame;
		}
		foreach (object obj2 in transform)
		{
			Transform transform2 = (Transform)obj2;
			AmplifyMotionObjectBase.smethod_0(transform2, transform2.GetComponent<AmplifyMotionObjectBase>(), frame);
		}
	}

	// Token: 0x060002E2 RID: 738 RVA: 0x00177158 File Offset: 0x00175358
	public void ResetMotionNow()
	{
		AmplifyMotionObjectBase.smethod_0(base.transform, this, Time.frameCount);
	}

	// Token: 0x060002E3 RID: 739 RVA: 0x0017716B File Offset: 0x0017536B
	public void ResetMotionAtFrame(int frame)
	{
		AmplifyMotionObjectBase.smethod_0(base.transform, this, frame);
	}

	// Token: 0x060002E4 RID: 740 RVA: 0x0017717A File Offset: 0x0017537A
	public void method_4(AmplifyMotionEffectBase inst)
	{
		if (Vector3.SqrMagnitude(base.transform.position - this.vector3_0) > inst.MinResetDeltaDistSqr)
		{
			AmplifyMotionObjectBase.smethod_0(base.transform, this, Time.frameCount + inst.ResetFrameDelay);
		}
	}

	// Token: 0x060002E5 RID: 741 RVA: 0x002734CC File Offset: 0x002716CC
	public void method_5(AmplifyMotionEffectBase inst, Camera camera, CommandBuffer updateCB, bool starting)
	{
		MotionState motionState;
		if (this.dictionary_0.TryGetValue(camera, out motionState) && !motionState.Error)
		{
			this.method_4(inst);
			bool flag = this.int_1 > 0 && Time.frameCount >= this.int_1;
			motionState.vmethod_3(updateCB, starting || flag);
		}
		this.vector3_0 = base.transform.position;
	}

	// Token: 0x060002E6 RID: 742 RVA: 0x00273534 File Offset: 0x00271734
	public void method_6(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
	{
		MotionState motionState;
		if (this.dictionary_0.TryGetValue(camera, out motionState) && !motionState.Error)
		{
			motionState.vmethod_4(camera, renderCB, scale, quality);
			if (this.int_1 > 0 && Time.frameCount >= this.int_1)
			{
				this.int_1 = -1;
			}
		}
	}

	// Token: 0x04000156 RID: 342
	internal static bool bool_0 = true;

	// Token: 0x04000157 RID: 343
	[SerializeField]
	private bool m_applyToChildren = AmplifyMotionObjectBase.bool_0;

	// Token: 0x04000158 RID: 344
	private ObjectType objectType_0;

	// Token: 0x04000159 RID: 345
	private Dictionary<Camera, MotionState> dictionary_0 = new Dictionary<Camera, MotionState>();

	// Token: 0x0400015A RID: 346
	private bool bool_1;

	// Token: 0x0400015B RID: 347
	private int int_0;

	// Token: 0x0400015C RID: 348
	private Vector3 vector3_0 = Vector3.zero;

	// Token: 0x0400015D RID: 349
	private int int_1 = -1;

	// Token: 0x020021EC RID: 8684
	public enum MinMaxCurveState
	{
		// Token: 0x0400CF15 RID: 53013
		Scalar,
		// Token: 0x0400CF16 RID: 53014
		Curve,
		// Token: 0x0400CF17 RID: 53015
		TwoCurves,
		// Token: 0x0400CF18 RID: 53016
		TwoScalars
	}
}
