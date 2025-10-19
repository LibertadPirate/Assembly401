using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000963 RID: 2403
public class GClass1000
{
	// Token: 0x17000B88 RID: 2952
	// (get) Token: 0x06004E32 RID: 20018 RVA: 0x001AC31C File Offset: 0x001AA51C
	public ComputeBuffer ParticlesVertices
	{
		get
		{
			return this.Class701_0.ParticlesVertices;
		}
	}

	// Token: 0x17000B89 RID: 2953
	// (get) Token: 0x06004E33 RID: 20019 RVA: 0x001AC329 File Offset: 0x001AA529
	public ComputeBuffer ParticlesOffsets
	{
		get
		{
			return this.Class701_0.ParticlesOffsets;
		}
	}

	// Token: 0x17000B8A RID: 2954
	// (get) Token: 0x06004E34 RID: 20020 RVA: 0x001AC336 File Offset: 0x001AA536
	public ComputeBuffer IndirectDataBuffer
	{
		get
		{
			return this.ComputeBuffer_0;
		}
	}

	// Token: 0x06004E35 RID: 20021 RVA: 0x003B761C File Offset: 0x003B581C
	public GClass1000(int initialSize, int incrementSize, ComputeShader particlesIndirectArgsCleaner, ComputeShader texturesCopyShader, ComputeShader renderDataCopyShader)
	{
		this.ComputeShader_0 = particlesIndirectArgsCleaner;
		this.ComputeShader_1 = renderDataCopyShader;
		this.Int_1 = initialSize;
		int vertexStride = Marshal.SizeOf<GClass1000.Struct166>();
		int offsetStride = Marshal.SizeOf<GClass1000.Struct170>();
		this.Class701_0 = new GClass1000.Class701(initialSize, incrementSize, vertexStride, offsetStride, "offsetsGlobal", "verticesGlobal");
		int stride = Marshal.SizeOf<GClass1000.Struct168>();
		int stride2 = Marshal.SizeOf<GClass1000.Struct167>();
		this.ComputeBuffer_0 = new ComputeBuffer(initialSize, stride, ComputeBufferType.DrawIndirect);
		this.ComputeBuffer_0.name = "indirectDataGlobal";
		this.ComputeBuffer_1 = new ComputeBuffer(initialSize, stride, ComputeBufferType.DrawIndirect);
		this.ComputeBuffer_1.name = "indirectDataLocal";
		this.ComputeBuffer_2 = new ComputeBuffer(initialSize, stride2, GClass1000.ComputeBufferType_0);
		GClass1000.Struct168[] array = new GClass1000.Struct168[initialSize];
		GClass1000.Struct168 @struct = new GClass1000.Struct168
		{
			vertexCountPerInstance = 0,
			instanceCount = 0,
			startVertex = 0,
			startInstance = 0
		};
		for (int i = 0; i < initialSize; i++)
		{
			array[i] = @struct;
		}
		this.ComputeBuffer_0.SetData(array);
		this.ComputeBuffer_1.SetData(array);
		this.Int_0 = incrementSize;
		this.Class700_1 = new GClass1000.Class700(1024, 14, texturesCopyShader, new Action(this.method_7));
		this.Class700_0 = new GClass1000.Class700(512, 4, texturesCopyShader, new Action(this.method_8));
		int stride3 = Marshal.SizeOf<GClass1000.Struct169>();
		this.ComputeBuffer_3 = new ComputeBuffer(1, stride3, ComputeBufferType.DrawIndirect);
	}

	// Token: 0x06004E36 RID: 20022 RVA: 0x003B780C File Offset: 0x003B5A0C
	public void Cleanup()
	{
		this.Class701_0.Cleanup();
		this.ComputeBuffer_0.Release();
		this.ComputeBuffer_1.Release();
		foreach (KeyValuePair<string, GClass1000.Struct172> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.ParticlesBuffers.Cleanup();
		}
	}

	// Token: 0x06004E37 RID: 20023 RVA: 0x003B788C File Offset: 0x003B5A8C
	public void AddParticleSystem(ParticleSystem ps, bool isDynamic = false)
	{
		if (this.Dictionary_1.ContainsKey(ps))
		{
			return;
		}
		ParticleSystemRenderer component = ps.GetComponent<ParticleSystemRenderer>();
		if (component == null)
		{
			return;
		}
		if (isDynamic)
		{
			this.List_4.Add(new GClass1000.Struct171
			{
				ParticleSystem = ps,
				MaxParticles = ps.main.maxParticles
			});
		}
		int num;
		int count;
		bool flag;
		this.Class701_0.AddParticleSystem(ps, out num, out count, out flag);
		if (flag)
		{
			this.method_5();
		}
		Material material = component.material;
		string name = material.shader.name;
		GClass1000.Struct172 @struct;
		int num2;
		if (this.Dictionary_0.TryGetValue(name, out @struct))
		{
			num2 = @struct.DrawArgsOffset;
		}
		else
		{
			num2 = this.method_1(num, count);
			int vertexStride = Marshal.SizeOf<GClass1000.Struct166>();
			int offsetStride = Marshal.SizeOf<uint>();
			@struct = new GClass1000.Struct172
			{
				DrawArgsOffset = num2,
				Material = material,
				ParticleSystems = new HashSet<ParticleSystem>
				{
					ps
				},
				ParticlesBuffers = new GClass1000.Class701(this.Int_1, this.Int_0, vertexStride, offsetStride, "offsets" + num2.ToString(), "vertices" + num2.ToString())
			};
			this.Dictionary_0.Add(name, @struct);
			this.List_5 = this.Dictionary_0.Values.ToList<GClass1000.Struct172>();
		}
		int num3;
		int num4;
		bool flag2;
		@struct.ParticlesBuffers.AddParticleSystem(ps, out num3, out num4, out flag2);
		if (flag2)
		{
			this.method_6();
		}
		int num5 = this.method_2(material);
		material.SetInt("_VerticesOffset", num);
		material.SetInt("_DrawArgsOffset", num5);
		material.SetInt("_ShaderIndex", this.method_4(num2));
		material.SetBuffer("_Vertices", this.ParticlesVertices);
		material.SetBuffer("_LocalVertices", @struct.ParticlesBuffers.ParticlesVertices);
		material.SetBuffer("_ParticlesOffsetsLocal", @struct.ParticlesBuffers.ParticlesOffsets);
		material.SetBuffer("_DrawArgs", this.ComputeBuffer_0);
		material.SetTexture("_MainTexArray", this.Class700_1.Storage);
		material.SetTexture("_NoiseTexArray", this.Class700_0.Storage);
		material.SetBuffer("_ParticlesOffsetsGlobal", this.ParticlesOffsets);
		material.SetBuffer("_DrawParams", this.ComputeBuffer_2);
		this.Dictionary_1[ps] = new GClass1000.Struct175
		{
			renderer = component,
			material = material,
			renderArgsOffset = num2,
			drawParamsOffset = num5
		};
	}

	// Token: 0x06004E38 RID: 20024 RVA: 0x003B7B24 File Offset: 0x003B5D24
	public void UpdateParticleSystemMaterial(ParticleSystem ps, Material material)
	{
		GClass1000.Struct175 @struct;
		if (!this.Dictionary_1.TryGetValue(ps, out @struct))
		{
			return;
		}
		int drawParamsOffset = @struct.drawParamsOffset;
		@struct.material = material;
		this.method_0(material, drawParamsOffset);
		this.ComputeBuffer_2.SetData<GClass1000.Struct167>(this.List_2, drawParamsOffset, drawParamsOffset, 1);
	}

	// Token: 0x06004E39 RID: 20025 RVA: 0x003B7B70 File Offset: 0x003B5D70
	public void method_0(Material material, int index)
	{
		Vector4 indoorTintColor = material.HasProperty("_IndoorTintColor") ? material.GetVector("_IndoorTintColor") : Vector4.zero;
		float indoor = material.HasProperty("_Indoor") ? material.GetFloat("_Indoor") : 0f;
		this.List_2[index].SetIndoorPropertiesForce(indoorTintColor, indoor);
	}

	// Token: 0x06004E3A RID: 20026 RVA: 0x003B7BD4 File Offset: 0x003B5DD4
	public int method_1(int offset, int count)
	{
		int stride = Marshal.SizeOf<GClass1000.Struct168>();
		if (this.List_0.Count == this.ComputeBuffer_0.count)
		{
			this.ComputeBuffer_0 = new ComputeBuffer(this.ComputeBuffer_0.count + this.Int_0, stride, ComputeBufferType.DrawIndirect);
			this.ComputeBuffer_0.name = "indirectDataGlobal";
			this.ComputeBuffer_0.SetData<GClass1000.Struct168>(this.List_0);
			this.ComputeBuffer_1 = new ComputeBuffer(this.ComputeBuffer_1.count + this.Int_0, stride, ComputeBufferType.DrawIndirect);
			this.ComputeBuffer_1.name = "indirectDataLocal";
			this.ComputeBuffer_1.SetData<GClass1000.Struct168>(this.List_0);
			this.ReAssignDrawArgsBufferToMPBs();
		}
		int num = this.List_0.Count;
		if (this.List_1.Count > 0)
		{
			num = this.List_1[this.List_1.Count - 1];
			this.List_1.RemoveAt(this.List_1.Count - 1);
		}
		this.List_0.Add(new GClass1000.Struct168
		{
			vertexCountPerInstance = count,
			instanceCount = 1,
			startVertex = offset,
			startInstance = 0
		});
		this.ComputeBuffer_0.SetData<GClass1000.Struct168>(this.List_0, num, num, 1);
		this.ComputeBuffer_1.SetData<GClass1000.Struct168>(this.List_0, num, num, 1);
		return num;
	}

	// Token: 0x06004E3B RID: 20027 RVA: 0x003B7D38 File Offset: 0x003B5F38
	public int method_2(Material material)
	{
		int num;
		if (this.List_3.Count > 0)
		{
			num = this.List_3[this.List_3.Count - 1];
			this.List_3.RemoveAt(this.List_3.Count - 1);
		}
		else
		{
			int stride = Marshal.SizeOf<GClass1000.Struct167>();
			this.List_2.Add(default(GClass1000.Struct167));
			num = this.List_2.Count - 1;
			this.ComputeBuffer_2 = new ComputeBuffer(this.List_2.Count, stride, GClass1000.ComputeBufferType_0);
			this.ComputeBuffer_2.SetData<GClass1000.Struct167>(this.List_2, 0, 0, this.List_2.Count - 1);
			this.ReAssignDrawParamsBuffersToMPBs();
		}
		GClass1000.Struct167 value = this.method_3(material);
		this.List_2[num] = value;
		this.ComputeBuffer_2.SetData<GClass1000.Struct167>(this.List_2, num, num, 1);
		Texture2D mainTexture = material.HasProperty("_MainTex") ? (material.GetTexture("_MainTex") as Texture2D) : null;
		Texture2D noiseTexture = material.HasProperty("_NoiseTex") ? (material.GetTexture("_NoiseTex") as Texture2D) : null;
		GClass1000.Struct173 item = new GClass1000.Struct173
		{
			drawParamsIndex = num,
			mainTexture = mainTexture,
			noiseTexture = noiseTexture
		};
		this.List_6.Add(item);
		return num;
	}

	// Token: 0x06004E3C RID: 20028 RVA: 0x003B7E94 File Offset: 0x003B6094
	public GClass1000.Struct167 method_3(Material material)
	{
		Texture2D texture2D = material.HasProperty("_MainTex") ? (material.GetTexture("_MainTex") as Texture2D) : null;
		if (!material.HasProperty("_TintColor"))
		{
			Debug.LogError("Add particleSystem material: " + material.name);
		}
		Color color = material.GetColor("_TintColor");
		float animationSpeed = material.HasProperty("_AnimationSpeed") ? material.GetFloat("_AnimationSpeed") : 0f;
		float distortion = material.HasProperty("_Distortion") ? material.GetFloat("_Distortion") : 0f;
		float invFade = material.HasProperty("_InvFade") ? material.GetFloat("_InvFade") : 0f;
		Vector4 indoorTintColor = material.HasProperty("_IndoorTintColor") ? material.GetVector("_IndoorTintColor") : Vector4.zero;
		float indoor = material.HasProperty("_Indoor") ? material.GetFloat("_Indoor") : 0f;
		Vector4 mainTex_ST = new Vector4((float)texture2D.width, (float)texture2D.height, 1f / (float)texture2D.width, 1f / (float)texture2D.height);
		return new GClass1000.Struct167
		{
			_MainTex_ST = mainTex_ST,
			_TintColor = color,
			_AnimationSpeed = animationSpeed,
			_Distortion = distortion,
			_InvFade = invFade,
			_IndoorTintColor = indoorTintColor,
			_Indoor = indoor,
			_MainTexArrayOffset = 0U,
			_NoiseTexArrayOffset = 0U
		};
	}

	// Token: 0x06004E3D RID: 20029 RVA: 0x001AC33E File Offset: 0x001AA53E
	public int method_4(int argsOffset)
	{
		return argsOffset + 1;
	}

	// Token: 0x06004E3E RID: 20030 RVA: 0x003B8020 File Offset: 0x003B6220
	public void BeforeRendering(CommandBuffer cmdBuf)
	{
		cmdBuf.BeginSample("MBOIT Particles Before Render");
		if (this.List_5.Count == 0)
		{
			cmdBuf.EndSample("MBOIT Particles Before Render");
			return;
		}
		cmdBuf.SetComputeBufferParam(this.ComputeShader_1, 0, "_GlobalDrawArgs", this.ComputeBuffer_0);
		cmdBuf.SetComputeBufferParam(this.ComputeShader_1, 0, "_IndirectDispatchArgs", this.ComputeBuffer_3);
		cmdBuf.DispatchCompute(this.ComputeShader_1, 0, 1, 1, 1);
		int num;
		for (int i = 0; i < this.List_5.Count; i += num)
		{
			int kernelIndex = 1;
			if (this.List_5.Count > i + 1)
			{
				kernelIndex = 2;
				if (this.List_5.Count > i + 2)
				{
					kernelIndex = 3;
				}
			}
			num = 1;
			cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_GlobalDrawArgs", this.ComputeBuffer_0);
			cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_GlobalVertices", this.ParticlesVertices);
			cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_GlobalOffsets", this.ParticlesOffsets);
			GClass1000.Class701 particlesBuffers = this.List_5[i].ParticlesBuffers;
			cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_LocalVertices0", particlesBuffers.ParticlesVertices);
			cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_LocalOffsets0", particlesBuffers.ParticlesOffsets);
			cmdBuf.SetComputeIntParam(this.ComputeShader_1, "_ShaderIndex0", this.method_4(this.List_5[i].DrawArgsOffset));
			if (this.List_5.Count > i + 1)
			{
				num = 2;
				GClass1000.Class701 particlesBuffers2 = this.List_5[i + 1].ParticlesBuffers;
				cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_LocalVertices1", particlesBuffers2.ParticlesVertices);
				cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_LocalOffsets1", particlesBuffers2.ParticlesOffsets);
				cmdBuf.SetComputeIntParam(this.ComputeShader_1, "_ShaderIndex1", this.method_4(this.List_5[i + 1].DrawArgsOffset));
				if (this.List_5.Count > i + 2)
				{
					num = 3;
					GClass1000.Class701 particlesBuffers3 = this.List_5[i + 2].ParticlesBuffers;
					cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_LocalVertices2", particlesBuffers3.ParticlesVertices);
					cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_LocalOffsets2", particlesBuffers3.ParticlesOffsets);
					cmdBuf.SetComputeIntParam(this.ComputeShader_1, "_ShaderIndex2", this.method_4(this.List_5[i + 2].DrawArgsOffset));
				}
			}
			cmdBuf.SetComputeIntParam(this.ComputeShader_1, "_ShaderIndexOffset", i);
			cmdBuf.SetComputeIntParam(this.ComputeShader_1, "_DrawArgsOffset", 0);
			cmdBuf.SetComputeBufferParam(this.ComputeShader_1, kernelIndex, "_DrawArgs", this.ComputeBuffer_1);
			cmdBuf.DispatchCompute(this.ComputeShader_1, kernelIndex, this.ComputeBuffer_3, 0U);
		}
		cmdBuf.EndSample("MBOIT Particles Before Render");
	}

	// Token: 0x06004E3F RID: 20031 RVA: 0x003B82EC File Offset: 0x003B64EC
	public void ProcessJobs()
	{
		this.Class700_1.ProcessDelayedJobs();
		this.Class700_0.ProcessDelayedJobs();
		if (this.List_6.Count > 0)
		{
			CommandBuffer commandBuffer = new CommandBuffer();
			commandBuffer.name = "MBOITParticlesTmpBuffer";
			HashSet<Texture2D> hashSet = new HashSet<Texture2D>();
			HashSet<Texture2D> hashSet2 = new HashSet<Texture2D>();
			for (int i = 0; i < this.List_6.Count; i++)
			{
				GClass1000.Struct173 @struct = this.List_6[i];
				if (this.Class700_1.ContainsTexture(@struct.mainTexture) < 0)
				{
					if (@struct.mainTexture != null)
					{
						hashSet.Add(@struct.mainTexture);
					}
					else
					{
						hashSet.Add(null);
					}
				}
				if (this.Class700_0.ContainsTexture(@struct.noiseTexture) < 0)
				{
					if (@struct.noiseTexture != null)
					{
						hashSet2.Add(@struct.noiseTexture);
					}
					else
					{
						hashSet2.Add(null);
					}
				}
			}
			this.Class700_1.ReserveTextureSpace(hashSet.Count, commandBuffer);
			this.Class700_0.ReserveTextureSpace(hashSet2.Count, commandBuffer);
			for (int j = 0; j < this.List_6.Count; j++)
			{
				GClass1000.Struct173 struct2 = this.List_6[j];
				int drawParamsIndex = struct2.drawParamsIndex;
				GClass1000.Struct167 value = this.List_2[drawParamsIndex];
				int num = this.Class700_1.ContainsTexture(struct2.mainTexture);
				value._MainTexArrayOffset = (uint)((num > -1) ? num : this.Class700_1.AddTexture(commandBuffer, struct2.mainTexture));
				int num2 = this.Class700_0.ContainsTexture(struct2.noiseTexture);
				value._NoiseTexArrayOffset = (uint)((num2 > -1) ? num2 : this.Class700_0.AddTexture(commandBuffer, struct2.noiseTexture));
				this.List_2[drawParamsIndex] = value;
				this.ComputeBuffer_2.SetData<GClass1000.Struct167>(this.List_2, drawParamsIndex, drawParamsIndex, 1);
			}
			this.List_6.Clear();
			Graphics.ExecuteCommandBuffer(commandBuffer);
			commandBuffer.Release();
		}
		for (int k = 0; k < this.List_4.Count; k++)
		{
			GClass1000.Struct171 struct3 = this.List_4[k];
			if (struct3.ParticleSystem.main.maxParticles > struct3.MaxParticles)
			{
				this.RemoveParticleSystem(struct3.ParticleSystem);
				this.AddParticleSystem(struct3.ParticleSystem, false);
				struct3.MaxParticles = struct3.ParticleSystem.main.maxParticles;
				this.List_4[k] = struct3;
			}
		}
	}

	// Token: 0x06004E40 RID: 20032 RVA: 0x003B8584 File Offset: 0x003B6784
	public void method_5()
	{
		foreach (GClass1000.Struct175 @struct in this.Dictionary_1.Values)
		{
			@struct.material.SetBuffer("_Vertices", this.ParticlesVertices);
			@struct.material.SetBuffer("_ParticlesOffsetsGlobal", this.ParticlesOffsets);
		}
	}

	// Token: 0x06004E41 RID: 20033 RVA: 0x003B8600 File Offset: 0x003B6800
	public void method_6()
	{
		foreach (KeyValuePair<string, GClass1000.Struct172> keyValuePair in this.Dictionary_0)
		{
			keyValuePair.Value.Material.SetBuffer("_LocalVertices", keyValuePair.Value.ParticlesBuffers.ParticlesVertices);
			keyValuePair.Value.Material.SetBuffer("_ParticlesOffsetsLocal", keyValuePair.Value.ParticlesBuffers.ParticlesOffsets);
		}
	}

	// Token: 0x06004E42 RID: 20034 RVA: 0x003B869C File Offset: 0x003B689C
	public void ReAssignDrawArgsBufferToMPBs()
	{
		foreach (GClass1000.Struct175 @struct in this.Dictionary_1.Values)
		{
			@struct.material.SetBuffer("_DrawArgs", this.ComputeBuffer_0);
		}
	}

	// Token: 0x06004E43 RID: 20035 RVA: 0x003B8704 File Offset: 0x003B6904
	public void ReAssignDrawParamsBuffersToMPBs()
	{
		foreach (GClass1000.Struct175 @struct in this.Dictionary_1.Values)
		{
			@struct.material.SetBuffer("_DrawParams", this.ComputeBuffer_2);
		}
	}

	// Token: 0x06004E44 RID: 20036 RVA: 0x003B876C File Offset: 0x003B696C
	public void method_7()
	{
		foreach (GClass1000.Struct175 @struct in this.Dictionary_1.Values)
		{
			@struct.material.SetTexture("_MainTexArray", this.Class700_1.Storage);
		}
	}

	// Token: 0x06004E45 RID: 20037 RVA: 0x003B87D8 File Offset: 0x003B69D8
	public void method_8()
	{
		foreach (GClass1000.Struct175 @struct in this.Dictionary_1.Values)
		{
			@struct.material.SetTexture("_NoiseTexArray", this.Class700_0.Storage);
		}
	}

	// Token: 0x06004E46 RID: 20038 RVA: 0x003B8844 File Offset: 0x003B6A44
	public void RemoveParticleSystem(ParticleSystem ps)
	{
		if (!this.Dictionary_1.ContainsKey(ps))
		{
			return;
		}
		this.Class701_0.RemoveParticleSystem(ps);
		string name = ps.GetComponent<ParticleSystemRenderer>().sharedMaterial.shader.name;
		GClass1000.Struct172 @struct = this.Dictionary_0[name];
		@struct.ParticleSystems.Remove(ps);
		GClass1000.Struct175 struct2 = this.Dictionary_1[ps];
		if (@struct.ParticleSystems.Count == 0)
		{
			int item = struct2.renderArgsOffset >> 2;
			this.List_1.Add(item);
		}
		this.List_3.Add(struct2.drawParamsOffset);
		this.Dictionary_1.Remove(ps);
	}

	// Token: 0x06004E47 RID: 20039 RVA: 0x003B88E8 File Offset: 0x003B6AE8
	public void RenderParticles(CommandBuffer cmdBuf, Camera camera)
	{
		if (!this.Class701_0.HasData())
		{
			return;
		}
		for (int i = 0; i < this.List_5.Count; i++)
		{
			GClass1000.Struct172 @struct = this.List_5[i];
			int num = @struct.Material.FindPass("MBOIT_Pass");
			num = Math.Max(num, 0);
			int drawArgsOffset = @struct.DrawArgsOffset;
			cmdBuf.DrawProceduralIndirect(Matrix4x4.identity, @struct.Material, num, MeshTopology.Triangles, this.ComputeBuffer_1, drawArgsOffset * 16);
		}
	}

	// Token: 0x06004E48 RID: 20040 RVA: 0x003B8964 File Offset: 0x003B6B64
	public void ClearIndirectDrawData(CommandBuffer cmdBuf)
	{
		cmdBuf.BeginSample("Clear Particles Indirect Data");
		int threadGroupsX = this.List_0.Count / 64 + 1;
		cmdBuf.SetComputeBufferParam(this.ComputeShader_0, 0, "_DrawArgs", this.ComputeBuffer_0);
		cmdBuf.SetComputeIntParam(this.ComputeShader_0, "_DrawArgsCount", this.List_0.Count);
		cmdBuf.DispatchCompute(this.ComputeShader_0, 0, threadGroupsX, 1, 1);
		cmdBuf.SetComputeBufferParam(this.ComputeShader_0, 0, "_DrawArgs", this.ComputeBuffer_1);
		cmdBuf.SetComputeIntParam(this.ComputeShader_0, "_DrawArgsCount", this.List_0.Count);
		cmdBuf.DispatchCompute(this.ComputeShader_0, 0, threadGroupsX, 1, 1);
		cmdBuf.EndSample("Clear Particles Indirect Data");
	}

	// Token: 0x04004524 RID: 17700
	[NonSerialized]
	public GClass1000.Class701 Class701_0;

	// Token: 0x04004525 RID: 17701
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_0;

	// Token: 0x04004526 RID: 17702
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_1;

	// Token: 0x04004527 RID: 17703
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_2;

	// Token: 0x04004528 RID: 17704
	[NonSerialized]
	public ComputeBuffer ComputeBuffer_3;

	// Token: 0x04004529 RID: 17705
	[NonSerialized]
	public List<GClass1000.Struct168> List_0 = new List<GClass1000.Struct168>();

	// Token: 0x0400452A RID: 17706
	[NonSerialized]
	public List<int> List_1 = new List<int>();

	// Token: 0x0400452B RID: 17707
	[NonSerialized]
	public List<GClass1000.Struct167> List_2 = new List<GClass1000.Struct167>();

	// Token: 0x0400452C RID: 17708
	[NonSerialized]
	public List<int> List_3 = new List<int>();

	// Token: 0x0400452D RID: 17709
	[NonSerialized]
	public List<GClass1000.Struct171> List_4 = new List<GClass1000.Struct171>();

	// Token: 0x0400452E RID: 17710
	[NonSerialized]
	public int Int_0 = 200;

	// Token: 0x0400452F RID: 17711
	[NonSerialized]
	public ComputeShader ComputeShader_0;

	// Token: 0x04004530 RID: 17712
	[NonSerialized]
	public ComputeShader ComputeShader_1;

	// Token: 0x04004531 RID: 17713
	[NonSerialized]
	public GClass1000.Class700 Class700_0;

	// Token: 0x04004532 RID: 17714
	[NonSerialized]
	public GClass1000.Class700 Class700_1;

	// Token: 0x04004533 RID: 17715
	[NonSerialized]
	public Dictionary<string, GClass1000.Struct172> Dictionary_0 = new Dictionary<string, GClass1000.Struct172>();

	// Token: 0x04004534 RID: 17716
	[NonSerialized]
	public List<GClass1000.Struct172> List_5 = new List<GClass1000.Struct172>();

	// Token: 0x04004535 RID: 17717
	[NonSerialized]
	public List<GClass1000.Struct173> List_6 = new List<GClass1000.Struct173>();

	// Token: 0x04004536 RID: 17718
	[NonSerialized]
	public static ComputeBufferType ComputeBufferType_0 = ComputeBufferType.Structured;

	// Token: 0x04004537 RID: 17719
	[NonSerialized]
	public Dictionary<ParticleSystem, GClass1000.Struct175> Dictionary_1 = new Dictionary<ParticleSystem, GClass1000.Struct175>();

	// Token: 0x04004538 RID: 17720
	[NonSerialized]
	public int Int_1 = 100;

	// Token: 0x04004539 RID: 17721
	[NonSerialized]
	public const string String_0 = "MBOIT Particles Before Render";

	// Token: 0x0400453A RID: 17722
	[NonSerialized]
	public const string String_1 = "Clear Particles Indirect Data";

	// Token: 0x020025E2 RID: 9698
	public struct Struct166
	{
		// Token: 0x0400DE78 RID: 56952
		public Vector4 color;

		// Token: 0x0400DE79 RID: 56953
		public Vector4 pos;

		// Token: 0x0400DE7A RID: 56954
		public Vector4 uv0;

		// Token: 0x0400DE7B RID: 56955
		public Vector4 uv1;

		// Token: 0x0400DE7C RID: 56956
		public Vector2 distortAndFog;

		// Token: 0x0400DE7D RID: 56957
		public Vector4 projPos;
	}

	// Token: 0x020025E3 RID: 9699
	public struct Struct167
	{
		// Token: 0x0601183D RID: 71741 RVA: 0x00236440 File Offset: 0x00234640
		public void SetIndoorPropertiesForce(Vector4 indoorTintColor, float indoor)
		{
			this._IndoorTintColor = indoorTintColor;
			this._Indoor = indoor;
		}

		// Token: 0x0400DE7E RID: 56958
		public Vector4 _MainTex_ST;

		// Token: 0x0400DE7F RID: 56959
		public Vector4 _TintColor;

		// Token: 0x0400DE80 RID: 56960
		public Vector4 _IndoorTintColor;

		// Token: 0x0400DE81 RID: 56961
		public float _AnimationSpeed;

		// Token: 0x0400DE82 RID: 56962
		public float _Distortion;

		// Token: 0x0400DE83 RID: 56963
		public float _InvFade;

		// Token: 0x0400DE84 RID: 56964
		public uint _MainTexArrayOffset;

		// Token: 0x0400DE85 RID: 56965
		public uint _NoiseTexArrayOffset;

		// Token: 0x0400DE86 RID: 56966
		public float _Indoor;
	}

	// Token: 0x020025E4 RID: 9700
	public struct Struct168
	{
		// Token: 0x0400DE87 RID: 56967
		public int vertexCountPerInstance;

		// Token: 0x0400DE88 RID: 56968
		public int instanceCount;

		// Token: 0x0400DE89 RID: 56969
		public int startVertex;

		// Token: 0x0400DE8A RID: 56970
		public int startInstance;
	}

	// Token: 0x020025E5 RID: 9701
	public struct Struct169
	{
		// Token: 0x0400DE8B RID: 56971
		public int groupsX;

		// Token: 0x0400DE8C RID: 56972
		public int groupsY;

		// Token: 0x0400DE8D RID: 56973
		public int groupsZ;
	}

	// Token: 0x020025E6 RID: 9702
	public struct Struct170
	{
		// Token: 0x0400DE8E RID: 56974
		public uint DrawParamsOffset;

		// Token: 0x0400DE8F RID: 56975
		public uint ShaderIndex;
	}

	// Token: 0x020025E7 RID: 9703
	public struct Struct171
	{
		// Token: 0x0400DE90 RID: 56976
		public ParticleSystem ParticleSystem;

		// Token: 0x0400DE91 RID: 56977
		public int MaxParticles;
	}

	// Token: 0x020025E8 RID: 9704
	public struct Struct172
	{
		// Token: 0x0400DE92 RID: 56978
		public int DrawArgsOffset;

		// Token: 0x0400DE93 RID: 56979
		public Material Material;

		// Token: 0x0400DE94 RID: 56980
		public HashSet<ParticleSystem> ParticleSystems;

		// Token: 0x0400DE95 RID: 56981
		public GClass1000.Class701 ParticlesBuffers;
	}

	// Token: 0x020025E9 RID: 9705
	public struct Struct173
	{
		// Token: 0x0400DE96 RID: 56982
		public Texture2D noiseTexture;

		// Token: 0x0400DE97 RID: 56983
		public Texture2D mainTexture;

		// Token: 0x0400DE98 RID: 56984
		public int drawParamsIndex;
	}

	// Token: 0x020025EA RID: 9706
	public class Class700
	{
		// Token: 0x17002DD6 RID: 11734
		// (get) Token: 0x0601183E RID: 71742 RVA: 0x00236450 File Offset: 0x00234650
		public RenderTexture Storage
		{
			get
			{
				return this.RenderTexture_0;
			}
		}

		// Token: 0x0601183F RID: 71743 RVA: 0x00665C04 File Offset: 0x00663E04
		public Class700(int resolution, int initialLayers, ComputeShader copyShader, Action textureIsRecreated)
		{
			int num = 0;
			for (int i = resolution; i > 0; i >>= 1)
			{
				num++;
			}
			this.RenderTexture_0 = new RenderTexture(resolution, resolution, 0, RenderTextureFormat.ARGB32, num);
			this.RenderTexture_0.volumeDepth = initialLayers;
			this.RenderTexture_0.enableRandomWrite = true;
			this.RenderTexture_0.dimension = TextureDimension.Tex2DArray;
			this.RenderTexture_0.Create();
			this.List_0 = new List<bool>();
			for (int j = 0; j < initialLayers; j++)
			{
				this.List_0.Add(true);
			}
			this.ComputeShader_0 = copyShader;
			this.Action_0 = textureIsRecreated;
		}

		// Token: 0x06011840 RID: 71744 RVA: 0x00665CB4 File Offset: 0x00663EB4
		public void ReserveTextureSpace(int count, CommandBuffer cmdBuf)
		{
			int num = 0;
			for (int i = 0; i < this.List_0.Count; i++)
			{
				num += (this.List_0[i] ? 1 : 0);
			}
			if (num < count)
			{
				int num2 = count - num;
				for (int j = 0; j < num2; j++)
				{
					this.List_0.Add(true);
				}
				RenderTexture renderTexture = new RenderTexture(this.RenderTexture_0.width, this.RenderTexture_0.height, 0, this.RenderTexture_0.format, this.RenderTexture_0.mipmapCount);
				renderTexture.volumeDepth = this.RenderTexture_0.volumeDepth + num2;
				renderTexture.enableRandomWrite = true;
				renderTexture.dimension = TextureDimension.Tex2DArray;
				renderTexture.Create();
				int mipmapCount = this.RenderTexture_0.mipmapCount;
				int volumeDepth = this.RenderTexture_0.volumeDepth;
				for (int k = 0; k < volumeDepth; k++)
				{
					for (int l = 0; l < mipmapCount; l++)
					{
						cmdBuf.CopyTexture(this.RenderTexture_0, k, l, 0, 0, this.RenderTexture_0.width, this.RenderTexture_0.height, renderTexture, k, l, 0, 0);
					}
				}
				this.List_1.Add(this.RenderTexture_0);
				this.RenderTexture_0 = renderTexture;
				Action action_ = this.Action_0;
				if (action_ == null)
				{
					return;
				}
				action_();
			}
		}

		// Token: 0x06011841 RID: 71745 RVA: 0x00236458 File Offset: 0x00234658
		public int ContainsTexture(Texture2D texture)
		{
			if (texture == null)
			{
				texture = Texture2D.whiteTexture;
			}
			if (this.Dictionary_0.ContainsKey(texture))
			{
				return this.Dictionary_0[texture];
			}
			return -1;
		}

		// Token: 0x06011842 RID: 71746 RVA: 0x00665E10 File Offset: 0x00664010
		public int AddTexture(CommandBuffer cmdBuf, Texture2D texture)
		{
			if (texture == null)
			{
				texture = Texture2D.whiteTexture;
			}
			if (this.Dictionary_0.ContainsKey(texture))
			{
				return this.Dictionary_0[texture];
			}
			int num = -1;
			int i = 0;
			while (i < this.List_0.Count)
			{
				if (!this.List_0[i])
				{
					i++;
				}
				else
				{
					num = i;
					IL_5D:
					if (num == -1)
					{
						throw new IndexOutOfRangeException("Reserve before adding texture");
					}
					int threadGroupsX = this.RenderTexture_0.width / 8 + 1;
					int threadGroupsY = this.RenderTexture_0.height / 8 + 1;
					int[] values = new int[]
					{
						this.RenderTexture_0.width,
						this.RenderTexture_0.height
					};
					cmdBuf.SetComputeIntParams(this.ComputeShader_0, "resolution", values);
					cmdBuf.SetComputeIntParam(this.ComputeShader_0, "copyTo", num);
					cmdBuf.SetComputeTextureParam(this.ComputeShader_0, 0, "_Src", texture);
					cmdBuf.SetComputeTextureParam(this.ComputeShader_0, 0, "_Dst", this.RenderTexture_0);
					cmdBuf.DispatchCompute(this.ComputeShader_0, 0, threadGroupsX, threadGroupsY, 1);
					this.List_0[num] = false;
					this.Dictionary_0.Add(texture, num);
					return num;
				}
			}
			goto IL_5D;
		}

		// Token: 0x06011843 RID: 71747 RVA: 0x00665F50 File Offset: 0x00664150
		public int CopyTexture(CommandBuffer cmdBuf, Texture2D texture, int copyTo)
		{
			if (texture == null)
			{
				texture = Texture2D.whiteTexture;
			}
			int threadGroupsX = this.RenderTexture_0.width / 8 + 1;
			int threadGroupsY = this.RenderTexture_0.height / 8 + 1;
			int[] values = new int[]
			{
				this.RenderTexture_0.width,
				this.RenderTexture_0.height
			};
			cmdBuf.SetComputeIntParams(this.ComputeShader_0, "resolution", values);
			cmdBuf.SetComputeIntParam(this.ComputeShader_0, "copyTo", copyTo);
			cmdBuf.SetComputeTextureParam(this.ComputeShader_0, 0, "_Src", texture);
			cmdBuf.SetComputeTextureParam(this.ComputeShader_0, 0, "_Dst", this.RenderTexture_0);
			cmdBuf.DispatchCompute(this.ComputeShader_0, 0, threadGroupsX, threadGroupsY, 1);
			this.List_0[copyTo] = false;
			return copyTo;
		}

		// Token: 0x06011844 RID: 71748 RVA: 0x00236488 File Offset: 0x00234688
		public void RemoveTexture(int index)
		{
			this.List_0[index] = true;
		}

		// Token: 0x06011845 RID: 71749 RVA: 0x0066602C File Offset: 0x0066422C
		public void ProcessDelayedJobs()
		{
			for (int i = 0; i < this.List_1.Count; i++)
			{
				if (this.List_1[i] != null)
				{
					this.List_1[i].Release();
					if (Application.isPlaying)
					{
						UnityEngine.Object.Destroy(this.List_1[i]);
					}
					else
					{
						UnityEngine.Object.DestroyImmediate(this.List_1[i]);
					}
				}
			}
			this.List_1.Clear();
		}

		// Token: 0x0400DE99 RID: 56985
		[NonSerialized]
		public RenderTexture RenderTexture_0;

		// Token: 0x0400DE9A RID: 56986
		[NonSerialized]
		public List<bool> List_0;

		// Token: 0x0400DE9B RID: 56987
		[NonSerialized]
		public ComputeShader ComputeShader_0;

		// Token: 0x0400DE9C RID: 56988
		[NonSerialized]
		public Action Action_0;

		// Token: 0x0400DE9D RID: 56989
		[NonSerialized]
		public List<RenderTexture> List_1 = new List<RenderTexture>();

		// Token: 0x0400DE9E RID: 56990
		[NonSerialized]
		public Dictionary<Texture2D, int> Dictionary_0 = new Dictionary<Texture2D, int>();
	}

	// Token: 0x020025EB RID: 9707
	public class Class701
	{
		// Token: 0x17002DD7 RID: 11735
		// (get) Token: 0x06011846 RID: 71750 RVA: 0x00236497 File Offset: 0x00234697
		public ComputeBuffer ParticlesVertices
		{
			get
			{
				return this.ComputeBuffer_0;
			}
		}

		// Token: 0x17002DD8 RID: 11736
		// (get) Token: 0x06011847 RID: 71751 RVA: 0x0023649F File Offset: 0x0023469F
		public ComputeBuffer ParticlesOffsets
		{
			get
			{
				return this.ComputeBuffer_1;
			}
		}

		// Token: 0x06011848 RID: 71752 RVA: 0x006660AC File Offset: 0x006642AC
		public Class701(int initialSize, int incrementSize, int vertexStride, int offsetStride, string offsetsName, string verticesName)
		{
			this.ComputeBuffer_0 = new ComputeBuffer(initialSize + 1, vertexStride, GClass1000.ComputeBufferType_0);
			ComputeBuffer computeBuffer_ = this.ComputeBuffer_0;
			this.String_1 = verticesName;
			computeBuffer_.name = verticesName;
			this.ComputeBuffer_1 = new ComputeBuffer(initialSize, offsetStride, GClass1000.ComputeBufferType_0);
			ComputeBuffer computeBuffer_2 = this.ComputeBuffer_1;
			this.String_0 = offsetsName;
			computeBuffer_2.name = offsetsName;
			this.List_0.Add(new GClass1000.Class701.Struct174
			{
				offset = 0,
				count = initialSize
			});
			this.Int_0 = incrementSize;
		}

		// Token: 0x06011849 RID: 71753 RVA: 0x002364A7 File Offset: 0x002346A7
		public bool HasData()
		{
			return this.Dictionary_0.Count != 0;
		}

		// Token: 0x0601184A RID: 71754 RVA: 0x002364B7 File Offset: 0x002346B7
		public void Cleanup()
		{
			this.ComputeBuffer_0.Release();
			this.ComputeBuffer_1.Release();
		}

		// Token: 0x0601184B RID: 71755 RVA: 0x00666174 File Offset: 0x00664374
		public void AddParticleSystem(ParticleSystem ps, out int outOffset, out int outCount, out bool outNeedToRebingBuffers)
		{
			int num = ps.main.maxParticles * 6;
			GClass1000.Class701.Struct174 @struct = new GClass1000.Class701.Struct174
			{
				offset = -1,
				count = -1
			};
			int num2 = -1;
			for (int i = 0; i < this.List_0.Count; i++)
			{
				GClass1000.Class701.Struct174 struct2 = this.List_0[i];
				if (struct2.count >= num)
				{
					GClass1000.Class701.Struct174 struct3 = new GClass1000.Class701.Struct174
					{
						offset = struct2.offset + num,
						count = struct2.count - num
					};
					if (struct3.count > 0)
					{
						this.List_0.Add(struct3);
					}
					@struct.offset = struct2.offset;
					@struct.count = num;
					this.Dictionary_0[ps] = @struct;
					num2 = i;
					IL_CC:
					if (num2 > -1)
					{
						this.List_0.RemoveAt(num2);
					}
					bool flag = false;
					if (@struct.offset == -1)
					{
						int num3 = Mathf.Max(this.Int_0, num);
						bool flag2 = false;
						if (this.List_0.Count > 0)
						{
							GClass1000.Class701.Struct174 struct4 = this.List_0[this.List_0.Count - 1];
							flag2 = (struct4.offset + struct4.count == this.ComputeBuffer_0.count);
						}
						int count = this.ComputeBuffer_0.count;
						this.ComputeBuffer_0.Release();
						int stride = Marshal.SizeOf<GClass1000.Struct166>();
						this.ComputeBuffer_0 = new ComputeBuffer(count + num3, stride, GClass1000.ComputeBufferType_0);
						this.ComputeBuffer_0.name = this.String_1;
						this.ComputeBuffer_1 = new ComputeBuffer(count + num3 + 1, 4);
						this.ComputeBuffer_1.name = this.String_0;
						flag = true;
						if (flag2)
						{
							GClass1000.Class701.Struct174 value = this.List_0[this.List_0.Count - 1];
							value.count += num3;
							this.List_0[this.List_0.Count - 1] = value;
						}
						else
						{
							this.List_0.Add(new GClass1000.Class701.Struct174
							{
								offset = count,
								count = num3
							});
						}
						GClass1000.Class701.Struct174 struct5 = this.List_0[this.List_0.Count - 1];
						GClass1000.Class701.Struct174 struct6 = new GClass1000.Class701.Struct174
						{
							offset = struct5.offset + num,
							count = struct5.count - num
						};
						this.List_0.RemoveAt(this.List_0.Count - 1);
						if (struct6.count > 0)
						{
							this.List_0.Add(struct6);
						}
						@struct.offset = struct5.offset;
						@struct.count = num;
						this.Dictionary_0[ps] = @struct;
					}
					GClass1000.Class701.Struct174 struct7 = this.Dictionary_0[ps];
					outOffset = struct7.offset;
					outCount = struct7.count;
					outNeedToRebingBuffers = flag;
					return;
				}
			}
			goto IL_CC;
		}

		// Token: 0x0601184C RID: 71756 RVA: 0x0066645C File Offset: 0x0066465C
		public void RemoveParticleSystem(ParticleSystem ps)
		{
			GClass1000.Class701.Struct174 @struct = this.Dictionary_0[ps];
			int num = this.List_0.Count;
			for (int i = 0; i < this.List_0.Count; i++)
			{
				GClass1000.Class701.Struct174 struct2 = this.List_0[i];
				if (@struct.offset < struct2.offset)
				{
					num = i;
					IL_4E:
					this.List_0.Insert(num, @struct);
					this.Dictionary_0.Remove(ps);
					if (num < this.List_0.Count - 1)
					{
						GClass1000.Class701.Struct174 struct3 = this.List_0[num + 1];
						if (@struct.offset + @struct.count == struct3.offset)
						{
							GClass1000.Class701.Struct174 value = new GClass1000.Class701.Struct174
							{
								offset = @struct.offset,
								count = @struct.count + struct3.count
							};
							this.List_0[num] = value;
							this.List_0.RemoveAt(num + 1);
						}
					}
					if (num > 0)
					{
						GClass1000.Class701.Struct174 struct4 = this.List_0[num - 1];
						GClass1000.Class701.Struct174 struct5 = this.List_0[num];
						if (struct4.offset + struct4.count == struct5.offset)
						{
							GClass1000.Class701.Struct174 value2 = new GClass1000.Class701.Struct174
							{
								offset = struct4.offset,
								count = struct4.count + struct5.count
							};
							this.List_0.RemoveAt(num);
							this.List_0[num - 1] = value2;
						}
					}
					return;
				}
			}
			goto IL_4E;
		}

		// Token: 0x0400DE9F RID: 56991
		[NonSerialized]
		public ComputeBuffer ComputeBuffer_0;

		// Token: 0x0400DEA0 RID: 56992
		[NonSerialized]
		public ComputeBuffer ComputeBuffer_1;

		// Token: 0x0400DEA1 RID: 56993
		[NonSerialized]
		public List<GClass1000.Class701.Struct174> List_0 = new List<GClass1000.Class701.Struct174>();

		// Token: 0x0400DEA2 RID: 56994
		[NonSerialized]
		public Dictionary<ParticleSystem, GClass1000.Class701.Struct174> Dictionary_0 = new Dictionary<ParticleSystem, GClass1000.Class701.Struct174>();

		// Token: 0x0400DEA3 RID: 56995
		[NonSerialized]
		public int Int_0 = 200;

		// Token: 0x0400DEA4 RID: 56996
		[NonSerialized]
		public string String_0 = "offsets__";

		// Token: 0x0400DEA5 RID: 56997
		[NonSerialized]
		public string String_1 = "vertices__";

		// Token: 0x02003950 RID: 14672
		public struct Struct174
		{
			// Token: 0x040126F8 RID: 75512
			public int offset;

			// Token: 0x040126F9 RID: 75513
			public int count;
		}
	}

	// Token: 0x020025EC RID: 9708
	public struct Struct175
	{
		// Token: 0x0400DEA6 RID: 56998
		public ParticleSystemRenderer renderer;

		// Token: 0x0400DEA7 RID: 56999
		public Material material;

		// Token: 0x0400DEA8 RID: 57000
		public int renderArgsOffset;

		// Token: 0x0400DEA9 RID: 57001
		public int drawParamsOffset;
	}
}
