using System;
using System.Collections.Generic;
using EFT.Impostors;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200154F RID: 5455
public class Class2098 : Class2097, Interface15, Interface14, IDisposable
{
	// Token: 0x17001A58 RID: 6744
	// (get) Token: 0x0600AD27 RID: 44327 RVA: 0x001EAFD0 File Offset: 0x001E91D0
	public static CameraEvent CameraEvent_1
	{
		get
		{
			return CameraEvent.BeforeGBuffer;
		}
	}

	// Token: 0x0600AD28 RID: 44328 RVA: 0x00506250 File Offset: 0x00504450
	public Class2098(Class2098.Interface17 drawInstance, Camera camera) : base(camera)
	{
		this.Interface17_0 = drawInstance;
		this.Transform_0 = camera.transform;
		this.CommandBuffer_1 = new CommandBuffer
		{
			name = "Impostors culling(" + camera.name + ")"
		};
	}

	// Token: 0x0600AD29 RID: 44329 RVA: 0x005062D8 File Offset: 0x005044D8
	public override void Dispose()
	{
		this.Interface17_0 = null;
		this.Transform_0 = null;
		this.method_1();
		base.Dispose();
		Class494.smethod_2(ref this.CommandBuffer_1);
		Class494.smethod_1(ref this.ComputeBuffer_0);
		Class494.smethod_1(ref this.ComputeBuffer_1);
		Class494.smethod_1(ref this.ComputeBuffer_2);
		Class494.smethod_1(ref this.ComputeBuffer_3);
		Class494.smethod_1(ref this.ComputeBuffer_4);
		Class494.smethod_1(ref this.ComputeBuffer_5);
		Class494.smethod_1(ref this.ComputeBuffer_6);
	}

	// Token: 0x0600AD2A RID: 44330 RVA: 0x00506358 File Offset: 0x00504558
	public void DrawDistantShadow(CommandBuffer commandBuffer, uint impostorsPerFrame, out int impostorsRest)
	{
		IReadOnlyList<AmplifyImpostorsArrayElement> impostors = this.Interface17_0.Impostors;
		if (this.Interface17_0.Material == null)
		{
			impostorsRest = impostors.Count;
			return;
		}
		if (this.Uint_2 == 0U)
		{
			this.Uint_2 = (uint)impostors.Count;
		}
		if (this.Uint_2 < impostorsPerFrame)
		{
			impostorsPerFrame = this.Uint_2;
		}
		long num = (long)impostors.Count - (long)((ulong)this.Uint_2);
		this.Uint_2 -= impostorsPerFrame;
		impostorsRest = (int)this.Uint_2;
		this.Uint_0[1] = impostorsPerFrame;
		this.ComputeBuffer_0.SetData(this.Uint_0);
		this.Interface17_0.Material.SetFloat(Class2098.Class2102.ImpostorsOffset, (float)num);
		commandBuffer.SetGlobalBuffer(Class2098.Class2103.ImpostorsBuffer, this.ComputeBuffer_2);
		commandBuffer.SetInvertCulling(true);
		this.method_3(commandBuffer, this.ComputeBuffer_0, 1);
		commandBuffer.SetInvertCulling(false);
	}

	// Token: 0x0600AD2B RID: 44331 RVA: 0x001EAFD3 File Offset: 0x001E91D3
	public void OnPreCull_1(CommandBuffer cameraCommandBuffer)
	{
		if (this.Interface17_0.Material == null)
		{
			return;
		}
		this.method_2(cameraCommandBuffer);
	}

	// Token: 0x0600AD2C RID: 44332 RVA: 0x001EAFF0 File Offset: 0x001E91F0
	public void OnPreCull_1()
	{
		if (base.Camera == null)
		{
			return;
		}
		if (this.Interface17_0.Material == null)
		{
			return;
		}
		this.OnPreCull();
	}

	// Token: 0x0600AD2D RID: 44333 RVA: 0x00506438 File Offset: 0x00504638
	public void OnPreCull()
	{
		if (this.Bool_2 || this.method_10())
		{
			this.Bool_2 = false;
			this.method_14();
			this.method_5();
			this.method_4();
			this.method_0();
			this.method_2(base.CameraCommandBuffer);
			return;
		}
		if (this.method_12())
		{
			this.method_4();
			this.method_0();
			return;
		}
		this.method_1();
	}

	// Token: 0x0600AD2E RID: 44334 RVA: 0x001EB01B File Offset: 0x001E921B
	public void method_0()
	{
		if (this.Bool_0)
		{
			return;
		}
		if (base.Camera != null)
		{
			base.Camera.AddCommandBuffer(Class2098.CameraEvent_1, this.CommandBuffer_1);
		}
		this.Bool_0 = true;
	}

	// Token: 0x0600AD2F RID: 44335 RVA: 0x001EB051 File Offset: 0x001E9251
	public void method_1()
	{
		if (!this.Bool_0)
		{
			return;
		}
		if (base.Camera != null)
		{
			base.Camera.RemoveCommandBuffer(Class2098.CameraEvent_1, this.CommandBuffer_1);
		}
		this.Bool_0 = false;
	}

	// Token: 0x0600AD30 RID: 44336 RVA: 0x001EB087 File Offset: 0x001E9287
	public void method_2(CommandBuffer commandBuffer)
	{
		commandBuffer.Clear();
		commandBuffer.SetGlobalBuffer(Class2098.Class2103.InstancesBuffer, this.ComputeBuffer_6);
		this.method_3(commandBuffer, this.ComputeBuffer_1, 0);
	}

	// Token: 0x0600AD31 RID: 44337 RVA: 0x0050649C File Offset: 0x0050469C
	public void method_3(CommandBuffer commandBuffer, ComputeBuffer argsBuffer, int shaderPass)
	{
		commandBuffer.SetGlobalBuffer(Class2098.Class2102.ToWorldMatrixBuffer, this.Interface17_0.LocalToWorldMatrixBuffer);
		commandBuffer.SetGlobalBuffer(Class2098.Class2102.ToLocalMatrixBuffer, this.Interface17_0.WorldToLocalMatrixBuffer);
		commandBuffer.SetGlobalBuffer(Class2098.Class2102.PropBlockBuffer, this.Interface17_0.PropBlockBuffer);
		commandBuffer.SetGlobalBuffer(Class2098.Class2102.ImpostorsVertexBuffer, this.Interface17_0.ImpostorsVertexBuffer);
		commandBuffer.SetGlobalBuffer(Class2098.Class2102.ImpostorWindBuffer, this.Interface17_0.ImpostorsWindBuffer);
		commandBuffer.DrawMeshInstancedIndirect(this.Interface17_0.Mesh, 0, this.Interface17_0.Material, shaderPass, argsBuffer);
	}

	// Token: 0x0600AD32 RID: 44338 RVA: 0x00506538 File Offset: 0x00504738
	public void method_4()
	{
		this.ComputeBuffer_6.SetCounterValue(0U);
		Shader.SetGlobalVectorArray(Class2098.Class2104.Frustum, this.Vector4_0);
		Shader.SetGlobalFloat(Class2098.Class2104.FOVHalfAngle, this.Float_1);
		Shader.SetGlobalMatrix(Class2098.Class2104.LookMatrix, this.Matrix4x4_0);
		Shader.SetGlobalVector(Class2098.Class2104.CamPosition, this.Vector3_0);
		ComputeBuffer computeBuffer_ = this.ComputeBuffer_4;
		ComputeBuffer computeBuffer_2 = this.ComputeBuffer_3;
		this.ComputeBuffer_3 = computeBuffer_;
		this.ComputeBuffer_4 = computeBuffer_2;
		Shader.SetGlobalBuffer(Class2098.Class2103.CrossFadeBuffer, this.ComputeBuffer_3);
		Shader.SetGlobalBuffer(Class2098.Class2104.CrossFadeFutureBuffer, this.ComputeBuffer_4);
	}

	// Token: 0x0600AD33 RID: 44339 RVA: 0x005065D4 File Offset: 0x005047D4
	public void method_5()
	{
		CommandBuffer commandBuffer_ = this.CommandBuffer_1;
		commandBuffer_.Clear();
		ComputeShader cullingShader = this.Interface17_0.CullingShader;
		commandBuffer_.SetComputeBufferParam(cullingShader, this.Int_2, Class2098.Class2103.ImpostorsBuffer, this.ComputeBuffer_2);
		commandBuffer_.SetComputeBufferParam(cullingShader, this.Int_2, Class2098.Class2104.BoundsBuffer, this.ComputeBuffer_5);
		commandBuffer_.SetComputeIntParam(cullingShader, Class2098.Class2104.ImpostorsCount, this.Interface17_0.Impostors.Count);
		commandBuffer_.SetComputeBufferParam(cullingShader, this.Int_2, Class2098.Class2103.InstancesBuffer, this.ComputeBuffer_6);
		int threadGroupsX = (int)Math.Ceiling((double)((float)this.Interface17_0.Impostors.Count / 32f));
		commandBuffer_.DispatchCompute(cullingShader, this.Int_2, threadGroupsX, 1, 1);
		commandBuffer_.CopyCounterValue(this.ComputeBuffer_6, this.ComputeBuffer_1, 4U);
	}

	// Token: 0x0600AD34 RID: 44340 RVA: 0x001EB0AE File Offset: 0x001E92AE
	public void EnablesChanged()
	{
		this.Bool_1 = true;
	}

	// Token: 0x0600AD35 RID: 44341 RVA: 0x005066A0 File Offset: 0x005048A0
	public void Refresh()
	{
		this.Bool_2 = true;
		this.method_1();
		this.Int_2 = this.Interface17_0.CullingShader.FindKernel("CSMain");
		this.Uint_2 = (uint)this.Interface17_0.Impostors.Count;
		Class494.smethod_0(ref this.ComputeBuffer_6, this.Interface17_0.Impostors.Count, 16, ComputeBufferType.Append);
		this.method_6();
		this.method_7();
		this.method_8();
		this.method_9();
		this.Vector3_0 = Vector3.zero;
		this.Quaternion_0 = Quaternion.identity;
		this.Vector3_1 = Vector3.forward;
	}

	// Token: 0x0600AD36 RID: 44342 RVA: 0x00506744 File Offset: 0x00504944
	public void method_6()
	{
		Mesh mesh = this.Interface17_0.Mesh;
		this.Uint_0[0] = mesh.GetIndexCount(0);
		this.Uint_0[1] = 0U;
		this.Uint_0[2] = mesh.GetIndexStart(0);
		this.Uint_0[3] = mesh.GetBaseVertex(0);
		Class494.smethod_0(ref this.ComputeBuffer_0, 1, this.Uint_0.Length * 4, ComputeBufferType.DrawIndirect);
		this.ComputeBuffer_0.SetData(this.Uint_0);
	}

	// Token: 0x0600AD37 RID: 44343 RVA: 0x005067C0 File Offset: 0x005049C0
	public void method_7()
	{
		Mesh mesh = this.Interface17_0.Mesh;
		this.Uint_1[0] = mesh.GetIndexCount(0);
		this.Uint_1[1] = 0U;
		this.Uint_1[2] = mesh.GetIndexStart(0);
		this.Uint_1[3] = mesh.GetBaseVertex(0);
		Class494.smethod_0(ref this.ComputeBuffer_1, 1, this.Uint_1.Length * 4, ComputeBufferType.DrawIndirect);
		this.ComputeBuffer_1.SetData(this.Uint_1);
	}

	// Token: 0x0600AD38 RID: 44344 RVA: 0x0050683C File Offset: 0x00504A3C
	public void method_8()
	{
		List<ImpostorBounds> bounds = this.Interface17_0.GetBounds();
		Class494.smethod_0(ref this.ComputeBuffer_5, bounds.Count, ImpostorBounds.Stride, ComputeBufferType.Default);
		this.ComputeBuffer_5.SetData<ImpostorBounds>(bounds);
	}

	// Token: 0x0600AD39 RID: 44345 RVA: 0x00506878 File Offset: 0x00504A78
	public void method_9()
	{
		this.List_0.Clear();
		IDictionary<GStruct303, uint> winds = this.Interface17_0.Winds;
		for (int i = 0; i < this.Interface17_0.Impostors.Count; i++)
		{
			AmplifyImpostorsArrayElement amplifyImpostorsArrayElement = this.Interface17_0.Impostors[i];
			uint wind_id;
			winds.TryGetValue(amplifyImpostorsArrayElement.ImpostorWind, out wind_id);
			int type_id = this.Interface17_0.Ids[(int)amplifyImpostorsArrayElement.TypeId];
			Transform transform = amplifyImpostorsArrayElement.transform;
			Vector3 lossyScale = transform.lossyScale;
			Vector2 customScale = new Vector2(Math.Max(lossyScale.x, lossyScale.z), lossyScale.y);
			Struct796 item = new Struct796
			{
				enabled = (amplifyImpostorsArrayElement.isActiveAndEnabled ? 1U : 0U),
				position = transform.position,
				customScale = customScale,
				type_id = (uint)type_id,
				wind_id = wind_id
			};
			this.List_0.Add(item);
		}
		Class494.smethod_0(ref this.ComputeBuffer_2, this.List_0.Count, Struct796.Stride, ComputeBufferType.Default);
		this.ComputeBuffer_2.SetData<Struct796>(this.List_0);
		Class494.smethod_0(ref this.ComputeBuffer_3, this.List_0.Count, GStruct302.Stride, ComputeBufferType.Default);
		Class494.smethod_0(ref this.ComputeBuffer_4, this.List_0.Count, GStruct302.Stride, ComputeBufferType.Default);
	}

	// Token: 0x0600AD3A RID: 44346 RVA: 0x001EB0B7 File Offset: 0x001E92B7
	public bool method_10()
	{
		if (!this.Bool_1)
		{
			return false;
		}
		this.method_11();
		this.Bool_1 = false;
		return true;
	}

	// Token: 0x0600AD3B RID: 44347 RVA: 0x005069E0 File Offset: 0x00504BE0
	public void method_11()
	{
		for (int i = 0; i < this.Interface17_0.Impostors.Count; i++)
		{
			AmplifyImpostorsArrayElement amplifyImpostorsArrayElement = this.Interface17_0.Impostors[i];
			Struct796 @struct = this.List_0[i];
			int type_id = this.Interface17_0.Ids[(int)amplifyImpostorsArrayElement.TypeId];
			Transform transform = amplifyImpostorsArrayElement.transform;
			Vector3 lossyScale = transform.lossyScale;
			Vector2 customScale = new Vector2(Math.Max(lossyScale.x, lossyScale.z), lossyScale.y);
			Struct796 value = new Struct796
			{
				enabled = (amplifyImpostorsArrayElement.isActiveAndEnabled ? 1U : 0U),
				position = transform.position,
				customScale = customScale,
				type_id = (uint)type_id,
				wind_id = @struct.wind_id
			};
			this.List_0[i] = value;
		}
		Class494.smethod_0(ref this.ComputeBuffer_2, this.List_0.Count, Struct796.Stride, ComputeBufferType.Default);
		this.ComputeBuffer_2.SetData<Struct796>(this.List_0);
	}

	// Token: 0x0600AD3C RID: 44348 RVA: 0x001EB0D1 File Offset: 0x001E92D1
	public bool method_12()
	{
		bool flag = this.method_13();
		if (flag)
		{
			this.method_14();
		}
		return flag;
	}

	// Token: 0x0600AD3D RID: 44349 RVA: 0x00506AF8 File Offset: 0x00504CF8
	public bool method_13()
	{
		Vector3 position = this.Transform_0.position;
		Quaternion rotation = this.Transform_0.rotation;
		return Vector3.SqrMagnitude(position - this.Vector3_0) > 1E-05f || 1E-05f + Mathf.Abs(Quaternion.Dot(rotation, this.Quaternion_0)) < 1f;
	}

	// Token: 0x0600AD3E RID: 44350 RVA: 0x00506B54 File Offset: 0x00504D54
	public void method_14()
	{
		this.Vector3_0 = this.Transform_0.position;
		this.Quaternion_0 = this.Transform_0.rotation;
		this.Vector3_1 = this.Transform_0.forward;
		this.Matrix4x4_0 = GClass2598.LookAtImpostor(this.Vector3_0, this.Vector3_1);
		this.Float_1 = Mathf.Tan(0.017453292f * base.Camera.fieldOfView * 0.5f);
		this.Float_1 *= 2f / QualitySettings.lodBias;
		this.method_15();
	}

	// Token: 0x0600AD3F RID: 44351 RVA: 0x00506BEC File Offset: 0x00504DEC
	public unsafe void method_15()
	{
		GeometryUtility.CalculateFrustumPlanes(base.Camera, this.Plane_0);
		fixed (Plane* ptr = &this.Plane_0[0])
		{
			Plane* ptr2 = ptr;
			fixed (Vector4* ptr3 = &this.Vector4_0[0])
			{
				Vector4* ptr4 = ptr3;
				for (int i = 0; i < 6; i++)
				{
					Vector4* ptr5 = ptr4 + i;
					Plane* ptr6 = ptr2 + i;
					Vector3 normal = ptr6->normal;
					ptr5->x = normal.x;
					ptr5->y = normal.y;
					ptr5->z = normal.z;
					ptr5->w = ptr6->distance;
				}
			}
		}
	}

	// Token: 0x04008B82 RID: 35714
	[NonSerialized]
	public const int Int_0 = 0;

	// Token: 0x04008B83 RID: 35715
	[NonSerialized]
	public const int Int_1 = 1;

	// Token: 0x04008B84 RID: 35716
	[NonSerialized]
	public const float Float_0 = 1E-05f;

	// Token: 0x04008B85 RID: 35717
	[NonSerialized]
	public uint[] Uint_0 = new uint[5];

	// Token: 0x04008B86 RID: 35718
	[NonSerialized]
	public uint[] Uint_1 = new uint[5];

	// Token: 0x04008B87 RID: 35719
	[NonSerialized]
	public Plane[] Plane_0 = new Plane[6];

	// Token: 0x04008B88 RID: 35720
	[NonSerialized]
	public Vector4[] Vector4_0 = new Vector4[6];

	// Token: 0x04008B89 RID: 35721
	[NonSerialized]
	public Vector3 Vector3_0;

	// Token: 0x04008B8A RID: 35722
	[NonSerialized]
	public Quaternion Quaternion_0;

	// Token: 0x04008B8B RID: 35723
	[NonSerialized]
	public Vector3 Vector3_1;

	// Token: 0x04008B8C RID: 35724
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008B8D RID: 35725
	[NonSerialized]
	public Matrix4x4 Matrix4x4_0;

	// Token: 0x04008B8E RID: 35726
	[NonSerialized]
	public Class2098.Interface17 Interface17_0;

	// Token: 0x04008B8F RID: 35727
	[NonSerialized]
	public Transform Transform_0;

	// Token: 0x04008B90 RID: 35728
	[NonSerialized]
	public int Int_2;

	// Token: 0x04008B91 RID: 35729
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x04008B92 RID: 35730
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_1;

	// Token: 0x04008B93 RID: 35731
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_2;

	// Token: 0x04008B94 RID: 35732
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_3;

	// Token: 0x04008B95 RID: 35733
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_4;

	// Token: 0x04008B96 RID: 35734
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_5;

	// Token: 0x04008B97 RID: 35735
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_6;

	// Token: 0x04008B98 RID: 35736
	[NonSerialized]
	public CommandBuffer CommandBuffer_1;

	// Token: 0x04008B99 RID: 35737
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008B9A RID: 35738
	[NonSerialized]
	public List<Struct796> List_0 = new List<Struct796>();

	// Token: 0x04008B9B RID: 35739
	[NonSerialized]
	public bool Bool_1;

	// Token: 0x04008B9C RID: 35740
	[NonSerialized]
	public uint Uint_2;

	// Token: 0x04008B9D RID: 35741
	[NonSerialized]
	public bool Bool_2;

	// Token: 0x02002EE6 RID: 12006
	public interface Interface17
	{
		// Token: 0x170030C6 RID: 12486
		// (get) Token: 0x06013795 RID: 79765
		int[] Ids { get; }

		// Token: 0x170030C7 RID: 12487
		// (get) Token: 0x06013796 RID: 79766
		IReadOnlyList<AmplifyImpostorsArrayElement> Impostors { get; }

		// Token: 0x170030C8 RID: 12488
		// (get) Token: 0x06013797 RID: 79767
		ComputeShader CullingShader { get; }

		// Token: 0x170030C9 RID: 12489
		// (get) Token: 0x06013798 RID: 79768
		Mesh Mesh { get; }

		// Token: 0x170030CA RID: 12490
		// (get) Token: 0x06013799 RID: 79769
		ImpostorBounds[] Bounds { get; }

		// Token: 0x0601379A RID: 79770
		List<ImpostorBounds> GetBounds();

		// Token: 0x170030CB RID: 12491
		// (get) Token: 0x0601379B RID: 79771
		IDictionary<GStruct303, uint> Winds { get; }

		// Token: 0x170030CC RID: 12492
		// (get) Token: 0x0601379C RID: 79772
		Material Material { get; }

		// Token: 0x170030CD RID: 12493
		// (get) Token: 0x0601379D RID: 79773
		ComputeBuffer LocalToWorldMatrixBuffer { get; }

		// Token: 0x170030CE RID: 12494
		// (get) Token: 0x0601379E RID: 79774
		ComputeBuffer WorldToLocalMatrixBuffer { get; }

		// Token: 0x170030CF RID: 12495
		// (get) Token: 0x0601379F RID: 79775
		ComputeBuffer PropBlockBuffer { get; }

		// Token: 0x170030D0 RID: 12496
		// (get) Token: 0x060137A0 RID: 79776
		ComputeBuffer ImpostorsVertexBuffer { get; }

		// Token: 0x170030D1 RID: 12497
		// (get) Token: 0x060137A1 RID: 79777
		ComputeBuffer ImpostorsWindBuffer { get; }
	}

	// Token: 0x02002EE7 RID: 12007
	public abstract class Class2102
	{
		// Token: 0x0401039C RID: 66460
		public static readonly int ImpostorsOffset = Shader.PropertyToID("impostors_offset");

		// Token: 0x0401039D RID: 66461
		public static readonly int ToWorldMatrixBuffer = Shader.PropertyToID("_localToWorldMatrixBuffer");

		// Token: 0x0401039E RID: 66462
		public static readonly int ToLocalMatrixBuffer = Shader.PropertyToID("_worldToLocalMatrixBuffer");

		// Token: 0x0401039F RID: 66463
		public static readonly int PropBlockBuffer = Shader.PropertyToID("_PropBlockBuffer");

		// Token: 0x040103A0 RID: 66464
		public static readonly int ImpostorsVertexBuffer = Shader.PropertyToID("_impostorsVertexBuffer");

		// Token: 0x040103A1 RID: 66465
		public static readonly int ImpostorWindBuffer = Shader.PropertyToID("_impostorWindBuffer");
	}

	// Token: 0x02002EE8 RID: 12008
	public abstract class Class2103
	{
		// Token: 0x040103A2 RID: 66466
		public static readonly int InstancesBuffer = Shader.PropertyToID("_InstancesBuffer");

		// Token: 0x040103A3 RID: 66467
		public static readonly int CrossFadeBuffer = Shader.PropertyToID("_CrossFadeBuffer");

		// Token: 0x040103A4 RID: 66468
		public static readonly int ImpostorsBuffer = Shader.PropertyToID("_ImpostorsBuffer");
	}

	// Token: 0x02002EE9 RID: 12009
	public abstract class Class2104
	{
		// Token: 0x040103A5 RID: 66469
		public static readonly int BoundsBuffer = Shader.PropertyToID("_BoundsBuffer");

		// Token: 0x040103A6 RID: 66470
		public static readonly int ImpostorsCount = Shader.PropertyToID("_ImpostorsCount");

		// Token: 0x040103A7 RID: 66471
		public static readonly int Frustum = Shader.PropertyToID("_Frustum");

		// Token: 0x040103A8 RID: 66472
		public static readonly int FOVHalfAngle = Shader.PropertyToID("_FOVHalfAngle");

		// Token: 0x040103A9 RID: 66473
		public static readonly int LookMatrix = Shader.PropertyToID("_LookMatrix");

		// Token: 0x040103AA RID: 66474
		public static readonly int CamPosition = Shader.PropertyToID("_CamPosition");

		// Token: 0x040103AB RID: 66475
		public static readonly int CrossFadeFutureBuffer = Shader.PropertyToID("_CrossFadeFutureBuffer");
	}
}
