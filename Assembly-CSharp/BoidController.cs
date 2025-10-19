using System;
using GPUInstancer;
using UnityEngine;

// Token: 0x020006E6 RID: 1766
public class BoidController : MonoBehaviour
{
	// Token: 0x06003A49 RID: 14921 RVA: 0x00353014 File Offset: 0x00351214
	public void Start()
	{
		this.matrix4x4_0 = new Matrix4x4[this.spawnCount];
		this.vector4_0 = new Vector4[this.spawnCount];
		for (int i = 0; i < this.spawnCount; i++)
		{
			this.Spawn(i);
		}
		this.gpuinstancerPrefabManager_0 = UnityEngine.Object.FindObjectOfType<GPUInstancerPrefabManager>();
		if (this.gpuinstancerPrefabManager_0 != null && this.gpuinstancerPrefabManager_0.prototypeList.Count > 0)
		{
			GPUInstancerPrefabPrototype prototype = (GPUInstancerPrefabPrototype)this.gpuinstancerPrefabManager_0.prototypeList[0];
			GClass1257.InitializeWithMatrix4x4Array(this.gpuinstancerPrefabManager_0, prototype, this.matrix4x4_0);
			GClass1257.DefineAndAddVariationFromArray<Vector4>(this.gpuinstancerPrefabManager_0, prototype, this.string_0, this.vector4_0);
			this.computeBuffer_0 = GClass1257.GetTransformDataBuffer(this.gpuinstancerPrefabManager_0, prototype);
		}
	}

	// Token: 0x06003A4A RID: 14922 RVA: 0x003530DC File Offset: 0x003512DC
	public void Spawn(int index)
	{
		this.matrix4x4_0[index] = Matrix4x4.TRS(this.centerTransform.position + UnityEngine.Random.insideUnitSphere * this.spawnRadius, UnityEngine.Random.rotation, Vector3.one);
		this.vector4_0[index] = UnityEngine.Random.ColorHSV();
	}

	// Token: 0x06003A4B RID: 14923 RVA: 0x0035313C File Offset: 0x0035133C
	public void Update()
	{
		if (this.computeShader_0 == null)
		{
			this.computeShader_0 = Resources.Load<ComputeShader>("GPUIBoids");
		}
		if (!(this.computeShader_0 == null) && this.computeBuffer_0 != null)
		{
			this.centerTransform.localToWorldMatrix.Matrix4x4ToFloatArray(this.float_0);
			this.computeShader_0.SetBuffer(0, BoidController.GClass874.BP_boidsData, this.computeBuffer_0);
			this.computeShader_0.SetTexture(0, BoidController.GClass874.BP_noiseTexture, this.noiseTexture);
			this.computeShader_0.SetInt(BoidController.GClass874.BP_bufferSize, this.spawnCount);
			this.computeShader_0.SetFloats(BoidController.GClass874.BP_controllerTransform, this.float_0);
			this.computeShader_0.SetFloat(BoidController.GClass874.BP_controllerVelocity, this.velocity);
			this.computeShader_0.SetFloat(BoidController.GClass874.BP_controllerVelocityVariation, this.velocityVariation);
			this.computeShader_0.SetFloat(BoidController.GClass874.BP_controllerRotationCoeff, this.rotationCoeff);
			this.computeShader_0.SetFloat(BoidController.GClass874.BP_controllerNeighborDist, this.neighborDist);
			this.computeShader_0.SetFloat(BoidController.GClass874.BP_time, Time.time);
			this.computeShader_0.SetFloat(BoidController.GClass874.BP_deltaTime, Time.deltaTime);
			this.computeShader_0.Dispatch(0, Mathf.CeilToInt((float)this.spawnCount / GClass1262.COMPUTE_SHADER_THREAD_COUNT), 1, 1);
			return;
		}
	}

	// Token: 0x04002E9D RID: 11933
	public int spawnCount = 10;

	// Token: 0x04002E9E RID: 11934
	public float spawnRadius = 4f;

	// Token: 0x04002E9F RID: 11935
	[Range(0.1f, 20f)]
	public float velocity = 6f;

	// Token: 0x04002EA0 RID: 11936
	[Range(0f, 0.9f)]
	public float velocityVariation = 0.5f;

	// Token: 0x04002EA1 RID: 11937
	[Range(0.1f, 20f)]
	public float rotationCoeff = 4f;

	// Token: 0x04002EA2 RID: 11938
	[Range(0.1f, 10f)]
	public float neighborDist = 2f;

	// Token: 0x04002EA3 RID: 11939
	private Matrix4x4[] matrix4x4_0;

	// Token: 0x04002EA4 RID: 11940
	private Vector4[] vector4_0;

	// Token: 0x04002EA5 RID: 11941
	public Transform centerTransform;

	// Token: 0x04002EA6 RID: 11942
	public Texture2D noiseTexture;

	// Token: 0x04002EA7 RID: 11943
	private GPUInstancerPrefabManager gpuinstancerPrefabManager_0;

	// Token: 0x04002EA8 RID: 11944
	private ComputeShader computeShader_0;

	// Token: 0x04002EA9 RID: 11945
	private string string_0 = "colorBuffer";

	// Token: 0x04002EAA RID: 11946
	private float[] float_0 = new float[16];

	// Token: 0x04002EAB RID: 11947
	private ComputeBuffer computeBuffer_0;

	// Token: 0x0200243B RID: 9275
	public abstract class GClass874
	{
		// Token: 0x0400D6DE RID: 55006
		public static readonly int BP_boidsData = Shader.PropertyToID("boidsData");

		// Token: 0x0400D6DF RID: 55007
		public static readonly int BP_bufferSize = Shader.PropertyToID("bufferSize");

		// Token: 0x0400D6E0 RID: 55008
		public static readonly int BP_controllerTransform = Shader.PropertyToID("controllerTransform");

		// Token: 0x0400D6E1 RID: 55009
		public static readonly int BP_controllerVelocity = Shader.PropertyToID("controllerVelocity");

		// Token: 0x0400D6E2 RID: 55010
		public static readonly int BP_controllerVelocityVariation = Shader.PropertyToID("controllerVelocityVariation");

		// Token: 0x0400D6E3 RID: 55011
		public static readonly int BP_controllerRotationCoeff = Shader.PropertyToID("controllerRotationCoeff");

		// Token: 0x0400D6E4 RID: 55012
		public static readonly int BP_controllerNeighborDist = Shader.PropertyToID("controllerNeighborDist");

		// Token: 0x0400D6E5 RID: 55013
		public static readonly int BP_time = Shader.PropertyToID("time");

		// Token: 0x0400D6E6 RID: 55014
		public static readonly int BP_deltaTime = Shader.PropertyToID("deltaTime");

		// Token: 0x0400D6E7 RID: 55015
		public static readonly int BP_noiseTexture = Shader.PropertyToID("noiseTexture");
	}
}
