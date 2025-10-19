using System;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02001579 RID: 5497
public class Class2117 : IDisposable
{
	// Token: 0x17001A9E RID: 6814
	// (get) Token: 0x0600AE4A RID: 44618 RVA: 0x001EBEAF File Offset: 0x001EA0AF
	public static CameraEvent CameraEvent_0
	{
		get
		{
			return CameraEvent.BeforeGBuffer;
		}
	}

	// Token: 0x0600AE4B RID: 44619 RVA: 0x001EBEB2 File Offset: 0x001EA0B2
	public static Class2117 smethod_0(ComputeShader windShader, GStruct309[] windParams, float windIdleSway = 0.3f)
	{
		Class2117 @class = new Class2117();
		@class.Float_1 = windIdleSway;
		@class.method_0(windShader, windParams);
		return @class;
	}

	// Token: 0x0600AE4C RID: 44620 RVA: 0x0050C870 File Offset: 0x0050AA70
	public void Dispose()
	{
		CameraClass.Instance.OnCameraChanged -= this.method_1;
		this.method_3();
		Class494.smethod_2(ref this.CommandBuffer_0);
		Class494.smethod_1(ref this.ComputeBuffer_0);
		Class494.smethod_1(ref this.ComputeBuffer_1);
		Class494.smethod_1(ref this.ComputeBuffer_2);
		Class494.smethod_1(ref this.ComputeBuffer_3);
		Class494.smethod_1(ref this.ComputeBuffer_4);
	}

	// Token: 0x0600AE4D RID: 44621 RVA: 0x0050C8DC File Offset: 0x0050AADC
	public void method_0(ComputeShader windShader, GStruct309[] paramsSet)
	{
		int num = paramsSet.Length;
		Class494.smethod_0(ref this.ComputeBuffer_1, num, GStruct307.Stride, ComputeBufferType.Default);
		Class494.smethod_0(ref this.ComputeBuffer_2, num, GStruct307.Stride, ComputeBufferType.Default);
		Class494.smethod_0(ref this.ComputeBuffer_3, num, GStruct307.Stride, ComputeBufferType.Default);
		Class494.smethod_0(ref this.ComputeBuffer_4, num, GStruct307.Stride, ComputeBufferType.Default);
		Class494.smethod_0(ref this.ComputeBuffer_0, num, GStruct309.Stride, ComputeBufferType.Default);
		GStruct307[] data = new GStruct307[num];
		this.ComputeBuffer_1.SetData(data);
		this.ComputeBuffer_2.SetData(data);
		this.ComputeBuffer_3.SetData(data);
		this.ComputeBuffer_4.SetData(data);
		this.ComputeBuffer_0.SetData(paramsSet);
		int kernelIndex = windShader.FindKernel("CSMain");
		int threadGroupsX = (int)Math.Ceiling((double)((float)num / 32f));
		this.CommandBuffer_0 = new CommandBuffer
		{
			name = "Wind calculation buffer"
		};
		this.CommandBuffer_0.Clear();
		this.CommandBuffer_0.SetComputeIntParam(windShader, Class2117.Int_1, num);
		this.CommandBuffer_0.SetComputeBufferParam(windShader, kernelIndex, Class2117.Int_2, this.ComputeBuffer_0);
		this.CommandBuffer_0.DispatchCompute(windShader, kernelIndex, threadGroupsX, 1, 1);
		this.method_2();
		CameraClass.Instance.OnCameraChanged += this.method_1;
	}

	// Token: 0x0600AE4E RID: 44622 RVA: 0x001EBEC8 File Offset: 0x001EA0C8
	public void method_1()
	{
		this.method_3();
		this.method_2();
	}

	// Token: 0x0600AE4F RID: 44623 RVA: 0x0050CA20 File Offset: 0x0050AC20
	public void method_2()
	{
		if (this.Bool_0)
		{
			return;
		}
		this.Camera_0 = CameraClass.Instance.Camera;
		this.Bool_0 = (this.Camera_0 != null);
		if (!this.Bool_0)
		{
			return;
		}
		this.Camera_0.AddCommandBuffer(Class2117.CameraEvent_0, this.CommandBuffer_0);
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.OnPreCull));
		Shader.SetGlobalFloat(Class2117.Int_0, 1f);
	}

	// Token: 0x0600AE50 RID: 44624 RVA: 0x0050CAA8 File Offset: 0x0050ACA8
	public void method_3()
	{
		if (!this.Bool_0)
		{
			return;
		}
		Shader.SetGlobalFloat(Class2117.Int_0, 0f);
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.OnPreCull));
		if (this.Camera_0 != null)
		{
			this.Camera_0.RemoveCommandBuffer(Class2117.CameraEvent_0, this.CommandBuffer_0);
		}
		this.Camera_0 = null;
		this.Bool_0 = false;
	}

	// Token: 0x0600AE51 RID: 44625 RVA: 0x0050CB20 File Offset: 0x0050AD20
	public void method_4(Vector2 wind)
	{
		this.Float_2 = wind.magnitude;
		Vector2 vector = new Vector2(wind.x + this.Float_1, wind.y + this.Float_1);
		float num = -0.020000001f * (this.Float_2 + 6f * this.Float_1);
		this.Vector4_0 = new Vector4(vector.x * num, vector.y * num, 0f, 0f);
	}

	// Token: 0x0600AE52 RID: 44626 RVA: 0x001EBED6 File Offset: 0x001EA0D6
	public void OnPreCull(Camera cam)
	{
		this.method_5();
		this.method_6();
		if (this.Camera_0 != null && this.Camera_0 == cam)
		{
			this.method_7();
		}
	}

	// Token: 0x0600AE53 RID: 44627 RVA: 0x0050CB9C File Offset: 0x0050AD9C
	public void method_5()
	{
		this.Vector4_2 = this.Vector4_1;
		this.Vector4_1 += Time.deltaTime * this.Vector4_0;
		Shader.SetGlobalVector(Class2117.Int_9, this.Vector4_1);
		Shader.SetGlobalVector(Class2117.Int_10, this.Vector4_2);
	}

	// Token: 0x0600AE54 RID: 44628 RVA: 0x001EBF01 File Offset: 0x001EA101
	public void method_6()
	{
		this.Float_0 += Time.deltaTime * this.Float_2;
		Shader.SetGlobalFloat(Class2117.Int_8, this.Float_0);
	}

	// Token: 0x0600AE55 RID: 44629 RVA: 0x0050CBF8 File Offset: 0x0050ADF8
	public void method_7()
	{
		Shader.SetGlobalFloat(Class2117.Int_7, this.Float_2);
		ComputeBuffer computeBuffer = this.ComputeBuffer_2;
		ComputeBuffer computeBuffer2 = this.ComputeBuffer_1;
		this.ComputeBuffer_1 = computeBuffer;
		this.ComputeBuffer_2 = computeBuffer2;
		Shader.SetGlobalBuffer(Class2117.Int_3, this.ComputeBuffer_1);
		Shader.SetGlobalBuffer(Class2117.Int_4, this.ComputeBuffer_2);
		computeBuffer2 = this.ComputeBuffer_4;
		computeBuffer = this.ComputeBuffer_3;
		this.ComputeBuffer_3 = computeBuffer2;
		this.ComputeBuffer_4 = computeBuffer;
		Shader.SetGlobalBuffer(Class2117.Int_5, this.ComputeBuffer_3);
		Shader.SetGlobalBuffer(Class2117.Int_6, this.ComputeBuffer_4);
	}

	// Token: 0x04008D20 RID: 36128
	[NonSerialized]
	public static int Int_0 = Shader.PropertyToID("_WindCalculated");

	// Token: 0x04008D21 RID: 36129
	[NonSerialized]
	public static int Int_1 = Shader.PropertyToID("_WindBuffersLength");

	// Token: 0x04008D22 RID: 36130
	[NonSerialized]
	public static int Int_2 = Shader.PropertyToID("_WindParamsBuffer");

	// Token: 0x04008D23 RID: 36131
	[NonSerialized]
	public static int Int_3 = Shader.PropertyToID("_WindBuffer");

	// Token: 0x04008D24 RID: 36132
	[NonSerialized]
	public static int Int_4 = Shader.PropertyToID("_WindRWBuffer");

	// Token: 0x04008D25 RID: 36133
	[NonSerialized]
	public static int Int_5 = Shader.PropertyToID("_WindRestBuffer");

	// Token: 0x04008D26 RID: 36134
	[NonSerialized]
	public static int Int_6 = Shader.PropertyToID("_WindRestRWBuffer");

	// Token: 0x04008D27 RID: 36135
	[NonSerialized]
	public static int Int_7 = Shader.PropertyToID("_windMagnitude");

	// Token: 0x04008D28 RID: 36136
	[NonSerialized]
	public static int Int_8 = Shader.PropertyToID("_impostorsWind");

	// Token: 0x04008D29 RID: 36137
	[NonSerialized]
	public static int Int_9 = Shader.PropertyToID("_WindTimeScaledVector");

	// Token: 0x04008D2A RID: 36138
	[NonSerialized]
	public static int Int_10 = Shader.PropertyToID("_PrevWindTimeScaledVector");

	// Token: 0x04008D2B RID: 36139
	[NonSerialized]
	public CommandBuffer CommandBuffer_0;

	// Token: 0x04008D2C RID: 36140
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x04008D2D RID: 36141
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_1;

	// Token: 0x04008D2E RID: 36142
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_2;

	// Token: 0x04008D2F RID: 36143
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_3;

	// Token: 0x04008D30 RID: 36144
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_4;

	// Token: 0x04008D31 RID: 36145
	[NonSerialized]
	public bool Bool_0;

	// Token: 0x04008D32 RID: 36146
	[NonSerialized]
	public Camera Camera_0;

	// Token: 0x04008D33 RID: 36147
	[NonSerialized]
	public float Float_0;

	// Token: 0x04008D34 RID: 36148
	[NonSerialized]
	public float Float_1;

	// Token: 0x04008D35 RID: 36149
	[NonSerialized]
	public float Float_2;

	// Token: 0x04008D36 RID: 36150
	[NonSerialized]
	public Vector4 Vector4_0;

	// Token: 0x04008D37 RID: 36151
	[NonSerialized]
	public Vector4 Vector4_1;

	// Token: 0x04008D38 RID: 36152
	[NonSerialized]
	public Vector4 Vector4_2;
}
