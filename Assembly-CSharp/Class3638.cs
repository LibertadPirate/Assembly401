using System;
using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020021C3 RID: 8643
public class Class3638 : MotionState
{
	// Token: 0x06010C3C RID: 68668 RVA: 0x0063BC98 File Offset: 0x00639E98
	public Class3638(AmplifyMotionCamera owner, AmplifyMotionObjectBase obj) : base(owner, obj)
	{
		this.m_particleSystem = this.M_obj.GetComponent<ParticleSystem>();
		this.m_renderer = this.m_particleSystem.GetComponent<ParticleSystemRenderer>();
		this.RotationOverLifetimeModule_0 = this.m_particleSystem.rotationOverLifetime;
		this.RotationBySpeedModule_0 = this.m_particleSystem.rotationBySpeed;
	}

	// Token: 0x06010C3D RID: 68669 RVA: 0x0022E502 File Offset: 0x0022C702
	public void method_1(string message)
	{
		if (!Class3638.HashSet_0.Contains(this.M_obj))
		{
			Debug.LogWarning(message);
			Class3638.HashSet_0.Add(this.M_obj);
		}
		this.M_error = true;
	}

	// Token: 0x06010C3E RID: 68670 RVA: 0x0063BCF4 File Offset: 0x00639EF4
	public Mesh method_2()
	{
		int[] triangles = new int[]
		{
			0,
			1,
			2,
			2,
			3,
			0
		};
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(-0.5f, -0.5f, 0f),
			new Vector3(0.5f, -0.5f, 0f),
			new Vector3(0.5f, 0.5f, 0f),
			new Vector3(-0.5f, 0.5f, 0f)
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		return new Mesh
		{
			vertices = vertices,
			uv = uv,
			triangles = triangles
		};
	}

	// Token: 0x06010C3F RID: 68671 RVA: 0x0063BE00 File Offset: 0x0063A000
	public Mesh method_3()
	{
		int[] triangles = new int[]
		{
			0,
			1,
			2,
			2,
			3,
			0
		};
		Vector3[] vertices = new Vector3[]
		{
			new Vector3(0f, -0.5f, -1f),
			new Vector3(0f, -0.5f, 0f),
			new Vector3(0f, 0.5f, 0f),
			new Vector3(0f, 0.5f, -1f)
		};
		Vector2[] uv = new Vector2[]
		{
			new Vector2(1f, 1f),
			new Vector2(0f, 1f),
			new Vector2(0f, 0f),
			new Vector2(1f, 0f)
		};
		return new Mesh
		{
			vertices = vertices,
			uv = uv,
			triangles = triangles
		};
	}

	// Token: 0x06010C40 RID: 68672 RVA: 0x0063BF0C File Offset: 0x0063A10C
	public override void vmethod_0()
	{
		if (this.m_renderer == null)
		{
			this.method_1("[AmplifyMotion] Missing/Invalid Particle Renderer in object " + this.M_obj.name + ". Skipping.");
			return;
		}
		base.vmethod_0();
		if (this.m_renderer.renderMode == ParticleSystemRenderMode.Mesh)
		{
			this.Mesh_0 = this.m_renderer.mesh;
		}
		else if (this.m_renderer.renderMode == ParticleSystemRenderMode.Stretch)
		{
			this.Mesh_0 = this.method_3();
		}
		else
		{
			this.Mesh_0 = this.method_2();
		}
		this.Struct1313_0 = base.method_0(this.m_renderer.sharedMaterials);
		this.Int_0 = this.m_particleSystem.main.maxParticles;
		this.Dictionary_0 = new Dictionary<uint, Class3638.Class3641>(this.Int_0);
		this.Particle_0 = new ParticleSystem.Particle[this.Int_0];
		this.List_0 = new List<uint>(this.Int_0);
		this.Stack_0 = new Stack<Class3638.Class3641>(this.Int_0);
		for (int i = 0; i < this.Int_0; i++)
		{
			this.Stack_0.Push(new Class3638.Class3641());
		}
		this.Bool_1 = false;
	}

	// Token: 0x06010C41 RID: 68673 RVA: 0x0063C034 File Offset: 0x0063A234
	public void method_4()
	{
		this.List_0.Clear();
		foreach (KeyValuePair<uint, Class3638.Class3641> keyValuePair in this.Dictionary_0)
		{
			if (keyValuePair.Value.refCount <= 0)
			{
				this.Stack_0.Push(keyValuePair.Value);
				if (!this.List_0.Contains(keyValuePair.Key))
				{
					this.List_0.Add(keyValuePair.Key);
				}
			}
			else
			{
				keyValuePair.Value.refCount = 0;
			}
		}
		for (int i = 0; i < this.List_0.Count; i++)
		{
			this.Dictionary_0.Remove(this.List_0[i]);
		}
	}

	// Token: 0x06010C42 RID: 68674 RVA: 0x0063C0F0 File Offset: 0x0063A2F0
	public override void vmethod_3(CommandBuffer updateCB, bool starting)
	{
		if (this.M_initialized)
		{
			if (this.Int_0 == this.m_particleSystem.main.maxParticles)
			{
				if (!starting && this.Bool_1)
				{
					foreach (KeyValuePair<uint, Class3638.Class3641> keyValuePair in this.Dictionary_0)
					{
						Class3638.Class3641 value = keyValuePair.Value;
						value.prevLocalToWorld = value.currLocalToWorld;
					}
				}
				this.Bool_0 = true;
				int particles = this.m_particleSystem.GetParticles(this.Particle_0);
				Matrix4x4 lhs = Matrix4x4.TRS(this.M_transform.position, this.M_transform.rotation, Vector3.one);
				bool flag = (this.RotationOverLifetimeModule_0.enabled && this.RotationOverLifetimeModule_0.separateAxes) || (this.RotationBySpeedModule_0.enabled && this.RotationBySpeedModule_0.separateAxes);
				for (int i = 0; i < particles; i++)
				{
					uint randomSeed = this.Particle_0[i].randomSeed;
					bool flag2 = false;
					Class3638.Class3641 @class;
					if (!this.Dictionary_0.TryGetValue(randomSeed, out @class) && this.Stack_0.Count > 0)
					{
						@class = (this.Dictionary_0[randomSeed] = this.Stack_0.Pop());
						flag2 = true;
					}
					if (@class != null)
					{
						float currentSize = this.Particle_0[i].GetCurrentSize(this.m_particleSystem);
						Vector3 s = new Vector3(currentSize, currentSize, currentSize);
						Matrix4x4 from;
						if (this.m_renderer.renderMode == ParticleSystemRenderMode.Mesh)
						{
							Quaternion q;
							if (flag)
							{
								q = Quaternion.Euler(this.Particle_0[i].rotation3D);
							}
							else
							{
								q = Quaternion.AngleAxis(this.Particle_0[i].rotation, this.Particle_0[i].axisOfRotation);
							}
							Matrix4x4 matrix4x = Matrix4x4.TRS(this.Particle_0[i].position, q, s);
							if (this.m_particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.World)
							{
								from = matrix4x;
							}
							else
							{
								from = lhs * matrix4x;
							}
						}
						else if (this.m_renderer.renderMode == ParticleSystemRenderMode.Billboard)
						{
							if (this.m_particleSystem.main.simulationSpace == ParticleSystemSimulationSpace.Local)
							{
								this.Particle_0[i].position = lhs.MultiplyPoint(this.Particle_0[i].position);
							}
							Quaternion rhs;
							if (flag)
							{
								rhs = Quaternion.Euler(-this.Particle_0[i].rotation3D.x, -this.Particle_0[i].rotation3D.y, this.Particle_0[i].rotation3D.z);
							}
							else
							{
								rhs = Quaternion.AngleAxis(this.Particle_0[i].rotation, Vector3.back);
							}
							from = Matrix4x4.TRS(this.Particle_0[i].position, this.M_owner.Transform.rotation * rhs, s);
						}
						else
						{
							from = Matrix4x4.identity;
						}
						@class.refCount = 1;
						@class.currLocalToWorld = from;
						if (flag2)
						{
							@class.prevLocalToWorld = @class.currLocalToWorld;
						}
					}
				}
				if (starting || !this.Bool_1)
				{
					foreach (KeyValuePair<uint, Class3638.Class3641> keyValuePair in this.Dictionary_0)
					{
						Class3638.Class3641 value2 = keyValuePair.Value;
						value2.prevLocalToWorld = value2.currLocalToWorld;
					}
				}
				this.method_4();
				this.Bool_1 = this.m_renderer.isVisible;
				return;
			}
		}
		this.vmethod_0();
	}

	// Token: 0x06010C43 RID: 68675 RVA: 0x0063C498 File Offset: 0x0063A698
	public override void vmethod_4(Camera camera, CommandBuffer renderCB, float scale, Quality quality)
	{
		bool flag;
		if (this.M_initialized && !this.M_error && this.m_renderer.isVisible && (!(flag = ((this.M_owner.Instance.CullingMask & 1 << this.M_obj.gameObject.layer) != 0)) || (flag && this.Bool_0)))
		{
			int num = flag ? this.M_owner.Instance.method_1(this.M_obj.gameObject) : 255;
			renderCB.SetGlobalFloat("_AM_OBJECT_ID", (float)num * 0.003921569f);
			renderCB.SetGlobalFloat("_AM_MOTION_SCALE", flag ? scale : 0f);
			int num2 = (quality == Quality.Mobile) ? 0 : 2;
			for (int i = 0; i < this.Struct1313_0.Length; i++)
			{
				MotionState.Struct1313 @struct = this.Struct1313_0[i];
				int shaderPass = num2 + (@struct.coverage ? 1 : 0);
				if (@struct.coverage)
				{
					Texture mainTexture = @struct.material.mainTexture;
					if (mainTexture != null)
					{
						@struct.propertyBlock.SetTexture("_MainTex", mainTexture);
					}
					if (@struct.cutoff)
					{
						@struct.propertyBlock.SetFloat("_Cutoff", @struct.material.GetFloat("_Cutoff"));
					}
				}
				foreach (KeyValuePair<uint, Class3638.Class3641> keyValuePair in this.Dictionary_0)
				{
					Matrix4x4 value = this.M_owner.PrevViewProjMatrixRT * keyValuePair.Value.prevLocalToWorld;
					renderCB.SetGlobalMatrix("_AM_MATRIX_PREV_MVP", value);
					renderCB.DrawMesh(this.Mesh_0, keyValuePair.Value.currLocalToWorld, this.M_owner.Instance.Material_1, i, shaderPass, @struct.propertyBlock);
				}
			}
		}
	}

	// Token: 0x0400CD95 RID: 52629
	public ParticleSystem m_particleSystem;

	// Token: 0x0400CD96 RID: 52630
	public ParticleSystemRenderer m_renderer;

	// Token: 0x0400CD97 RID: 52631
	[NonSerialized]
	public Mesh Mesh_0;

	// Token: 0x0400CD98 RID: 52632
	[NonSerialized]
	public ParticleSystem.RotationOverLifetimeModule RotationOverLifetimeModule_0;

	// Token: 0x0400CD99 RID: 52633
	[NonSerialized]
	public ParticleSystem.RotationBySpeedModule RotationBySpeedModule_0;

	// Token: 0x0400CD9A RID: 52634
	[NonSerialized]
	public ParticleSystem.Particle[] Particle_0;

	// Token: 0x0400CD9B RID: 52635
	[NonSerialized]
	public Dictionary<uint, Class3638.Class3641> Dictionary_0;

	// Token: 0x0400CD9C RID: 52636
	[NonSerialized]
	public List<uint> List_0;

	// Token: 0x0400CD9D RID: 52637
	[NonSerialized]
	public Stack<Class3638.Class3641> Stack_0;

	// Token: 0x0400CD9E RID: 52638
	[NonSerialized]
	public int Int_0;

	// Token: 0x0400CD9F RID: 52639
	[NonSerialized]
	public MotionState.Struct1313[] Struct1313_0;

	// Token: 0x0400CDA0 RID: 52640
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x0400CDA1 RID: 52641
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x0400CDA2 RID: 52642
	[NonSerialized]
	public static HashSet<AmplifyMotionObjectBase> HashSet_0 = new HashSet<AmplifyMotionObjectBase>();

	// Token: 0x02003908 RID: 14600
	public class Class3641
	{
		// Token: 0x0401265D RID: 75357
		public int refCount;

		// Token: 0x0401265E RID: 75358
		public MotionState.Struct1314 prevLocalToWorld;

		// Token: 0x0401265F RID: 75359
		public MotionState.Struct1314 currLocalToWorld;
	}
}
