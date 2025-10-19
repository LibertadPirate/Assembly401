using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Comfort.Common;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200087F RID: 2175
[ExecuteInEditMode]
[GAttribute8(20010)]
public class StaticDeferredDecalRenderer : MonoBehaviour
{
	// Token: 0x17000AB0 RID: 2736
	// (get) Token: 0x0600468A RID: 18058 RVA: 0x001A6988 File Offset: 0x001A4B88
	// (set) Token: 0x0600468B RID: 18059 RVA: 0x001A698F File Offset: 0x001A4B8F
	public static StaticDeferredDecalRenderer Instance { get; set; }

	// Token: 0x0600468C RID: 18060 RVA: 0x00389F78 File Offset: 0x00388178
	public void Awake()
	{
		this.int_2 = 0;
		this.method_1();
		this.method_11();
		this.method_13();
		this.method_10();
		this.int_0 = this.DecalsGridSize;
		if (Application.isPlaying)
		{
			if (Singleton<SharedGameSettingsClass>.Instantiated)
			{
				bool flag = Singleton<SharedGameSettingsClass>.Instance.Graphics.Settings.MipStreaming;
				this.UseTexturesQuadTreeInPlayMode = (this.UseTexturesQuadTreeInPlayMode && flag);
			}
			this.bool_0 = this.UseQuadTreeRenderInPlayMode;
			this.bool_1 = this.UseTexturesQuadTreeInPlayMode;
		}
		else
		{
			this.bool_0 = this.UseQuadTreeRenderInEditor;
			this.bool_1 = this.UseTexturesQuadTreeInEditor;
		}
		StaticDeferredDecalRenderer.Instance = this;
	}

	// Token: 0x0600468D RID: 18061 RVA: 0x0038A020 File Offset: 0x00388220
	public void LateUpdate()
	{
		bool flag = Application.isPlaying ? this.UseQuadTreeRenderInPlayMode : this.UseQuadTreeRenderInEditor;
		bool flag2 = Application.isPlaying ? this.UseTexturesQuadTreeInPlayMode : this.UseTexturesQuadTreeInEditor;
		if (this.DecalsGridSize != this.int_0 || flag != this.bool_0 || flag2 != this.bool_1)
		{
			this.OnDestroy();
			this.Awake();
			this.Refresh();
		}
	}

	// Token: 0x0600468E RID: 18062 RVA: 0x0038A08C File Offset: 0x0038828C
	public void method_0()
	{
		GClass966 gclass = this.gclass966_0;
		if (gclass != null)
		{
			gclass.Dispose();
		}
		this.gclass966_0 = null;
		if (this.list_0 != null)
		{
			this.list_0.Clear();
			this.list_0 = null;
		}
		if (this.dictionary_1 != null)
		{
			foreach (KeyValuePair<Texture2D, GClass967> keyValuePair in this.dictionary_1)
			{
				keyValuePair.Value.Dispose();
			}
			this.dictionary_1.Clear();
			this.dictionary_1 = null;
		}
	}

	// Token: 0x0600468F RID: 18063 RVA: 0x001A6997 File Offset: 0x001A4B97
	public void OnDestroy()
	{
		this.method_12();
		this.method_14();
		this.method_21();
		this.method_0();
		this.method_23();
		this.method_3();
	}

	// Token: 0x06004690 RID: 18064 RVA: 0x0038A134 File Offset: 0x00388334
	public void method_1()
	{
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.mesh_0);
		}
		this.mesh_0 = new Mesh
		{
			name = "StaticDeferredDecal DecalMesh"
		};
		this.mesh_0.vertices = StaticDeferredDecalRenderer.vector3_0;
		this.mesh_0.triangles = StaticDeferredDecalRenderer.int_6;
	}

	// Token: 0x06004691 RID: 18065 RVA: 0x001A69BD File Offset: 0x001A4BBD
	public Mesh method_2()
	{
		if (this.mesh_0 == null)
		{
			this.method_1();
		}
		return this.mesh_0;
	}

	// Token: 0x06004692 RID: 18066 RVA: 0x001A69D9 File Offset: 0x001A4BD9
	public void method_3()
	{
		if (this.mesh_0 != null)
		{
			UnityEngine.Object.DestroyImmediate(this.mesh_0);
		}
	}

	// Token: 0x06004693 RID: 18067 RVA: 0x001A69F4 File Offset: 0x001A4BF4
	public void method_4(StaticDeferredDecal decal, bool updateInstances)
	{
		if (this.int_2 >= 60000)
		{
			return;
		}
		if (decal.enabled && decal.gameObject.activeInHierarchy)
		{
			this.method_8(decal, updateInstances);
			return;
		}
	}

	// Token: 0x06004694 RID: 18068 RVA: 0x001A6A22 File Offset: 0x001A4C22
	public void method_5(StaticDeferredDecal decal, bool updateInstances)
	{
		this.method_9(decal, updateInstances);
	}

	// Token: 0x06004695 RID: 18069 RVA: 0x0038A190 File Offset: 0x00388390
	public string method_6(StaticDeferredDecal decal)
	{
		string text = decal.DecalQueue.ToString();
		Texture mainTexture = decal.DecalMaterial.mainTexture;
		if (mainTexture)
		{
			text = text + mainTexture.width.ToString() + mainTexture.height.ToString() + (mainTexture as Texture2D).format.ToString();
		}
		if (decal.DecalMaterial.HasProperty(StaticDeferredDecalRenderer.int_3))
		{
			Texture texture = decal.DecalMaterial.GetTexture(StaticDeferredDecalRenderer.int_3);
			if (texture)
			{
				text = text + texture.width.ToString() + texture.height.ToString() + (texture as Texture2D).format.ToString();
			}
		}
		return text;
	}

	// Token: 0x06004696 RID: 18070 RVA: 0x0038A26C File Offset: 0x0038846C
	public void method_7(StaticDeferredDecal decal, ref Vector3 minPoint, ref Vector3 maxPoint)
	{
		Vector3[] vertices = this.method_2().vertices;
		Matrix4x4 localToWorldMatrix = decal.transform.localToWorldMatrix;
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] = localToWorldMatrix.MultiplyPoint(vertices[i]);
		}
		Vector3 vector = vertices[0];
		Vector3 vector2 = vertices[0];
		foreach (Vector3 rhs in vertices)
		{
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		minPoint = vector;
		maxPoint = vector2;
	}

	// Token: 0x06004697 RID: 18071 RVA: 0x0038A30C File Offset: 0x0038850C
	public void method_8(StaticDeferredDecal decal, bool updateInstances)
	{
		string text = this.method_6(decal);
		Vector3 zero = Vector3.zero;
		Vector3 zero2 = Vector3.zero;
		this.method_7(decal, ref zero, ref zero2);
		if (!this.gclass818_0.ContainsKey(text))
		{
			Vector3 center = (zero2 + zero) * 0.5f;
			Vector3 size = zero2 - zero;
			StaticDeferredDecalRenderer.GClass970 value = new StaticDeferredDecalRenderer.GClass970(text, decal.DecalMaterial, decal.DecalQueue, new List<StaticDeferredDecal>(), new Bounds(center, size));
			this.gclass818_0.Add(text, value);
		}
		StaticDeferredDecalRenderer.GClass970 byKey = this.gclass818_0.GetByKey(text);
		List<StaticDeferredDecal> decals = byKey.Decals;
		if (decals.Contains(decal))
		{
			return;
		}
		decals.Add(decal);
		byKey.Bounds.Encapsulate(zero);
		byKey.Bounds.Encapsulate(zero2);
		this.int_2++;
		if (updateInstances)
		{
			this.bool_2 = true;
		}
	}

	// Token: 0x06004698 RID: 18072 RVA: 0x0038A3EC File Offset: 0x003885EC
	public void method_9(StaticDeferredDecal decal, bool updateInstances)
	{
		string key = this.method_6(decal);
		if (!this.gclass818_0.ContainsKey(key))
		{
			return;
		}
		StaticDeferredDecalRenderer.GClass970 byKey = this.gclass818_0.GetByKey(key);
		List<StaticDeferredDecal> decals = this.gclass818_0.GetByKey(key).Decals;
		if (!decals.Contains(decal))
		{
			return;
		}
		decals.Remove(decal);
		this.int_2--;
		if (decals.Count == 0)
		{
			this.gclass818_0.Remove(key);
			if (this.sortedList_0.ContainsKey(key))
			{
				this.sortedList_0[key].DestroyResources();
				this.sortedList_0.Remove(key);
			}
			byKey.Bounds.SetMinMax(Vector3.zero, Vector3.zero);
		}
		else
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			this.method_7(decals[0], ref zero, ref zero2);
			byKey.Bounds = new Bounds((zero2 + zero) * 0.5f, zero2 - zero);
			foreach (StaticDeferredDecal decal2 in byKey.Decals)
			{
				this.method_7(decal2, ref zero, ref zero2);
				byKey.Bounds.Encapsulate(zero);
				byKey.Bounds.Encapsulate(zero2);
			}
		}
		if (updateInstances)
		{
			this.bool_2 = true;
		}
	}

	// Token: 0x06004699 RID: 18073 RVA: 0x0038A560 File Offset: 0x00388760
	public GClass968[] GetDecalDrawInstancesArray()
	{
		GClass968[] array = new GClass968[this.sortedList_0.Count];
		int num = 0;
		foreach (KeyValuePair<string, GClass968> keyValuePair in this.sortedList_0)
		{
			array[num] = keyValuePair.Value;
			num++;
		}
		return array;
	}

	// Token: 0x0600469A RID: 18074 RVA: 0x0038A5CC File Offset: 0x003887CC
	public void method_10()
	{
		StaticDeferredDecal[] array = GClass870.FindUnityObjectsOfType<StaticDeferredDecal>();
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].DecalMaterial != null)
			{
				this.method_4(array[i], false);
			}
		}
	}

	// Token: 0x0600469B RID: 18075 RVA: 0x001A6A2C File Offset: 0x001A4C2C
	public void method_11()
	{
		StaticDeferredDecal.OnDecalRegister += this.method_4;
		StaticDeferredDecal.OnDecalUnregister += this.method_5;
	}

	// Token: 0x0600469C RID: 18076 RVA: 0x001A6A50 File Offset: 0x001A4C50
	public void method_12()
	{
		StaticDeferredDecal.OnDecalRegister -= this.method_4;
		StaticDeferredDecal.OnDecalUnregister -= this.method_5;
	}

	// Token: 0x0600469D RID: 18077 RVA: 0x001A6A74 File Offset: 0x001A4C74
	public void method_13()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.method_15));
	}

	// Token: 0x0600469E RID: 18078 RVA: 0x001A6A96 File Offset: 0x001A4C96
	public void method_14()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.method_15));
	}

	// Token: 0x0600469F RID: 18079 RVA: 0x0038A608 File Offset: 0x00388808
	public void method_15(Camera currentCamera)
	{
		if (this.sortedList_0.Count == 0)
		{
			return;
		}
		if (currentCamera == null || !EFTHardSettings.Instance.STATIC_DEFERRED_DECALS_ENABLED)
		{
			return;
		}
		bool flag = currentCamera.CompareTag("OpticCamera");
		if (!currentCamera.CompareTag("MainCamera") && !flag && Application.isPlaying)
		{
			return;
		}
		this.method_22(currentCamera);
		if (!this.dictionary_0.ContainsKey(currentCamera))
		{
			this.method_16(currentCamera);
		}
		this.method_19(currentCamera);
	}

	// Token: 0x060046A0 RID: 18080 RVA: 0x0038A680 File Offset: 0x00388880
	public void method_16(Camera camera)
	{
		StaticDeferredDecalRenderer.Class606 @class = new StaticDeferredDecalRenderer.Class606();
		@class.BeginCB = new CommandBuffer();
		@class.BeginCB.name = "Static decals begin";
		camera.AddCommandBuffer(CameraEvent.BeforeReflections, @class.BeginCB);
		@class.EndCB = new CommandBuffer();
		@class.EndCB.name = "Static decals end";
		camera.AddCommandBuffer(CameraEvent.BeforeReflections, @class.EndCB);
		this.dictionary_0.Add(camera, @class);
	}

	// Token: 0x060046A1 RID: 18081 RVA: 0x0038A6F4 File Offset: 0x003888F4
	public void UpdateInstancesBuffers()
	{
		this.bool_2 = false;
		Mesh mesh = this.method_2();
		List<GClass968> list = new List<GClass968>();
		List<List<StaticDeferredDecal>> list2 = new List<List<StaticDeferredDecal>>();
		List<Bounds> list3 = new List<Bounds>();
		int num = 0;
		for (int i = 0; i < this.gclass818_0.Count; i++)
		{
			StaticDeferredDecalRenderer.GClass970 byIndex = this.gclass818_0.GetByIndex(i);
			if (!this.sortedList_0.ContainsKey(byIndex.Hash))
			{
				GClass968 gclass = new GClass968();
				Material material = (byIndex.DecalQueue == 0) ? byIndex.OwnMaterial : new Material(byIndex.OwnMaterial);
				gclass.InitInstance(material, byIndex.DecalQueue != 0, byIndex.Decals.Count, mesh);
				this.sortedList_0.Add(byIndex.Hash, gclass);
			}
			this.sortedList_0[byIndex.Hash].SetStartIndex(num);
			num += byIndex.Decals.Count;
			list.Add(this.sortedList_0[byIndex.Hash]);
			list2.Add(byIndex.Decals);
			list3.Add(byIndex.Bounds);
		}
		GClass968.InitGlobalBuffers(num);
		for (int j = 0; j < list.Count; j++)
		{
			list[j].UpdateBuffers(list2[j], mesh, list3[j]);
		}
		if (Application.isPlaying ? (this.UseQuadTreeRenderInPlayMode | this.UseTexturesQuadTreeInPlayMode) : (this.UseQuadTreeRenderInEditor | this.UseTexturesQuadTreeInEditor))
		{
			this.method_17();
		}
	}

	// Token: 0x060046A2 RID: 18082 RVA: 0x0038A884 File Offset: 0x00388A84
	public void method_17()
	{
		if (this.gclass818_0.Count == 0)
		{
			return;
		}
		this.method_21();
		this.method_0();
		this.gclass966_0 = new GClass966();
		Bounds bounds = new Bounds(this.gclass818_0.GetByIndex(0).Bounds.center, this.gclass818_0.GetByIndex(0).Bounds.extents);
		for (int i = 1; i < this.gclass818_0.Count; i++)
		{
			StaticDeferredDecalRenderer.GClass970 byIndex = this.gclass818_0.GetByIndex(i);
			bounds.Encapsulate(byIndex.Bounds);
		}
		this.gclass966_0.Bounds = new Rect(bounds.min.x, bounds.min.z, bounds.size.x, bounds.size.z);
		this.gclass966_0.SizeLimit = (float)this.DecalsGridSize;
		Mesh mesh = this.method_2();
		for (int j = 0; j < this.gclass818_0.Count; j++)
		{
			foreach (StaticDeferredDecal decal in this.gclass818_0.GetByIndex(j).Decals)
			{
				this.gclass966_0.Insert(decal, mesh);
			}
		}
		this.dictionary_1 = this.gclass966_0.ConstructCommandBuffersAndTexturesTrees(mesh, new GClass963.GDelegate34(this.method_20));
		this.list_0 = new List<GClass967>();
		foreach (KeyValuePair<Texture2D, GClass967> keyValuePair in this.dictionary_1)
		{
			this.list_0.Add(keyValuePair.Value);
		}
	}

	// Token: 0x060046A3 RID: 18083 RVA: 0x0038AA64 File Offset: 0x00388C64
	public bool method_18(GClass968 drawInstance)
	{
		this.vector3_1[0] = drawInstance.Bounds.center + new Vector3(drawInstance.Bounds.extents.x, drawInstance.Bounds.extents.y, drawInstance.Bounds.extents.z);
		this.vector3_1[1] = drawInstance.Bounds.center + new Vector3(drawInstance.Bounds.extents.x, drawInstance.Bounds.extents.y, -drawInstance.Bounds.extents.z);
		this.vector3_1[2] = drawInstance.Bounds.center + new Vector3(drawInstance.Bounds.extents.x, -drawInstance.Bounds.extents.y, drawInstance.Bounds.extents.z);
		this.vector3_1[3] = drawInstance.Bounds.center + new Vector3(drawInstance.Bounds.extents.x, -drawInstance.Bounds.extents.y, -drawInstance.Bounds.extents.z);
		this.vector3_1[4] = drawInstance.Bounds.center + new Vector3(-drawInstance.Bounds.extents.x, drawInstance.Bounds.extents.y, drawInstance.Bounds.extents.z);
		this.vector3_1[5] = drawInstance.Bounds.center + new Vector3(-drawInstance.Bounds.extents.x, drawInstance.Bounds.extents.y, -drawInstance.Bounds.extents.z);
		this.vector3_1[6] = drawInstance.Bounds.center + new Vector3(-drawInstance.Bounds.extents.x, -drawInstance.Bounds.extents.y, drawInstance.Bounds.extents.z);
		this.vector3_1[7] = drawInstance.Bounds.center + new Vector3(-drawInstance.Bounds.extents.x, -drawInstance.Bounds.extents.y, -drawInstance.Bounds.extents.z);
		for (int i = 0; i < 6; i++)
		{
			int num = 0;
			for (int j = 0; j < 8; j++)
			{
				if (Vector4.Dot(this.vector4_0[i], new Vector4(this.vector3_1[j].x, this.vector3_1[j].y, this.vector3_1[j].z, 1f)) < 0f)
				{
					num++;
				}
			}
			if (num == 8)
			{
				return false;
			}
		}
		return true;
	}

	// Token: 0x060046A4 RID: 18084 RVA: 0x0038ADE4 File Offset: 0x00388FE4
	public void method_19(Camera currentCamera)
	{
		StaticDeferredDecalRenderer.Class606 @class = this.dictionary_0[currentCamera];
		@class.BeginCB.Clear();
		@class.EndCB.Clear();
		@class.BeginCB.GetTemporaryRT(StaticDeferredDecalRenderer.int_7, -1, -1);
		@class.BeginCB.Blit(BuiltinRenderTextureType.GBuffer2, StaticDeferredDecalRenderer.int_7);
		@class.BeginCB.SetRenderTarget(this.renderTargetIdentifier_0, BuiltinRenderTextureType.CameraTarget);
		currentCamera.AddCommandBuffer(CameraEvent.BeforeReflections, @class.BeginCB);
		Mesh mesh = this.method_2();
		this.gclass2380_0.Update(currentCamera);
		this.gclass2380_0.GetPlanes(this.plane_0);
		for (int i = 0; i < 6; i++)
		{
			this.vector4_0[i].x = this.plane_0[i].normal.x;
			this.vector4_0[i].y = this.plane_0[i].normal.y;
			this.vector4_0[i].z = this.plane_0[i].normal.z;
			this.vector4_0[i].w = this.plane_0[i].distance;
		}
		bool flag = Application.isPlaying ? this.UseQuadTreeRenderInPlayMode : this.UseQuadTreeRenderInEditor;
		bool flag2 = Application.isPlaying ? this.UseTexturesQuadTreeInPlayMode : this.UseTexturesQuadTreeInEditor;
		for (int j = 0; j < this.sortedList_0.Values.Count; j++)
		{
			GClass968 gclass = this.sortedList_0.Values[j];
			if (!flag)
			{
				gclass.Material.SetInt(StaticDeferredDecalRenderer.int_4, gclass.StartIndex);
				@class.BeginCB.DrawMeshInstancedIndirect(mesh, 0, gclass.Material, -1, gclass.ArgsBuffer);
			}
		}
		GClass966.ThreadSkipJob = !flag;
		GClass966.ThreadSleepTime = this.TreeThreadSleepTime;
		GClass967.ThreadSkipJob = !flag2;
		GClass967.ThreadSleepTime = this.TreeThreadSleepTime;
		if (flag2 && this.dictionary_1 != null)
		{
			float val = (float)currentCamera.pixelWidth * currentCamera.nearClipPlane;
			float val2 = (float)currentCamera.pixelHeight * currentCamera.nearClipPlane;
			this.float_0 = Math.Max(this.float_0, val);
			this.float_1 = Math.Max(this.float_1, val2);
			if (this.list_0 != null)
			{
				for (int k = 0; k < this.UpdateTexturesPerFrame; k++)
				{
					this.int_5 = (this.int_5 + 1) % this.list_0.Count;
					this.list_0[this.int_5].SetThreadParams(currentCamera, this.gclass2380_0, this.float_0, this.float_1);
					this.list_0[this.int_5].UpdateTextureRequestedMipMapLevel();
				}
			}
		}
		if (flag && this.gclass966_0 != null)
		{
			this.gclass966_0.SetThreadParams(this.gclass2380_0, this.TreeCmdBufMaxDepth);
			if (this.UseTreeAsync && !this.QuadTreeRecordPerFrame)
			{
				List<CommandBuffer> list = new List<CommandBuffer>();
				if (!this.gclass966_0.GetThreadResults(ref list))
				{
					goto IL_417;
				}
				using (List<CommandBuffer>.Enumerator enumerator = list.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						CommandBuffer commandBuffer = enumerator.Current;
						currentCamera.AddCommandBuffer(CameraEvent.BeforeReflections, commandBuffer);
						@class.DrawCBs.Add(commandBuffer);
					}
					goto IL_417;
				}
			}
			if (this.QuadTreeRecordPerFrame)
			{
				Mesh mesh2 = this.method_2();
				this.gclass966_0.RecordCommandBuffer(this.gclass2380_0, @class.EndCB, this.TreeCmdBufMaxDepth, new GClass963.GDelegate34(this.method_20), mesh2);
			}
			else
			{
				List<CommandBuffer> list2 = new List<CommandBuffer>();
				this.gclass966_0.GetCommandBuffers(this.gclass2380_0, ref list2, this.TreeCmdBufMaxDepth);
				foreach (CommandBuffer commandBuffer2 in list2)
				{
					currentCamera.AddCommandBuffer(CameraEvent.BeforeReflections, commandBuffer2);
					@class.DrawCBs.Add(commandBuffer2);
				}
			}
		}
		IL_417:
		currentCamera.AddCommandBuffer(CameraEvent.BeforeReflections, @class.EndCB);
		@class.EndCB.ReleaseTemporaryRT(StaticDeferredDecalRenderer.int_7);
	}

	// Token: 0x060046A5 RID: 18085 RVA: 0x001A6AB8 File Offset: 0x001A4CB8
	public void method_20(CommandBuffer cmdBuf)
	{
		cmdBuf.SetRenderTarget(this.renderTargetIdentifier_0, BuiltinRenderTextureType.CameraTarget);
	}

	// Token: 0x060046A6 RID: 18086 RVA: 0x0038B244 File Offset: 0x00389444
	public void method_21()
	{
		foreach (Camera camera in this.dictionary_0.Keys)
		{
			if (camera != null)
			{
				this.method_22(camera);
			}
		}
		this.dictionary_0.Clear();
		this.float_0 = 1f;
		this.float_1 = 1f;
	}

	// Token: 0x060046A7 RID: 18087 RVA: 0x0038B2C8 File Offset: 0x003894C8
	public void method_22(Camera cam)
	{
		StaticDeferredDecalRenderer.Class606 @class;
		if (this.dictionary_0.TryGetValue(cam, out @class))
		{
			cam.RemoveCommandBuffer(CameraEvent.BeforeReflections, @class.BeginCB);
			cam.RemoveCommandBuffer(CameraEvent.BeforeReflections, @class.EndCB);
			foreach (CommandBuffer buffer in @class.DrawCBs)
			{
				cam.RemoveCommandBuffer(CameraEvent.BeforeReflections, buffer);
			}
			@class.DrawCBs.Clear();
		}
	}

	// Token: 0x060046A8 RID: 18088 RVA: 0x0038B358 File Offset: 0x00389558
	public void method_23()
	{
		this.gclass818_0.Clear();
		foreach (KeyValuePair<string, GClass968> keyValuePair in this.sortedList_0)
		{
			keyValuePair.Value.DestroyResources();
		}
		this.sortedList_0.Clear();
	}

	// Token: 0x060046A9 RID: 18089 RVA: 0x001A6ACC File Offset: 0x001A4CCC
	public void ReInitialize()
	{
		this.method_14();
		this.method_21();
		this.method_23();
		this.Awake();
		this.UpdateInstancesBuffers();
	}

	// Token: 0x060046AA RID: 18090 RVA: 0x001A6AEC File Offset: 0x001A4CEC
	public void Refresh()
	{
	}

	// Token: 0x060046AB RID: 18091 RVA: 0x001A6AEE File Offset: 0x001A4CEE
	public void method_24()
	{
	}

	// Token: 0x060046AC RID: 18092 RVA: 0x001A6AF0 File Offset: 0x001A4CF0
	public void OnDrawGizmosSelected()
	{
	}

	// Token: 0x04003AF2 RID: 15090
	public int DecalsGridSize = 25;

	// Token: 0x04003AF3 RID: 15091
	private GClass2380 gclass2380_0 = new GClass2380();

	// Token: 0x04003AF4 RID: 15092
	public bool UseQuadTreeRenderInEditor;

	// Token: 0x04003AF5 RID: 15093
	public bool UseQuadTreeRenderInPlayMode;

	// Token: 0x04003AF6 RID: 15094
	public bool UseTexturesQuadTreeInEditor;

	// Token: 0x04003AF7 RID: 15095
	public bool UseTexturesQuadTreeInPlayMode = true;

	// Token: 0x04003AF8 RID: 15096
	public bool QuadTreeRecordPerFrame;

	// Token: 0x04003AF9 RID: 15097
	public bool UseTreeAsync = true;

	// Token: 0x04003AFA RID: 15098
	private bool bool_0;

	// Token: 0x04003AFB RID: 15099
	private bool bool_1;

	// Token: 0x04003AFC RID: 15100
	public int TreeCmdBufMaxDepth = 5;

	// Token: 0x04003AFD RID: 15101
	public int TreeTexturesMaxDepth = 10;

	// Token: 0x04003AFE RID: 15102
	public int TreeThreadSleepTime = 100;

	// Token: 0x04003AFF RID: 15103
	private float float_0 = 1f;

	// Token: 0x04003B00 RID: 15104
	private float float_1 = 1f;

	// Token: 0x04003B01 RID: 15105
	[CompilerGenerated]
	private static StaticDeferredDecalRenderer staticDeferredDecalRenderer_0;

	// Token: 0x04003B02 RID: 15106
	private int int_0;

	// Token: 0x04003B03 RID: 15107
	private const int int_1 = 60000;

	// Token: 0x04003B04 RID: 15108
	private int int_2;

	// Token: 0x04003B05 RID: 15109
	private bool bool_2;

	// Token: 0x04003B06 RID: 15110
	private readonly GClass818<string, StaticDeferredDecalRenderer.GClass970> gclass818_0 = new GClass818<string, StaticDeferredDecalRenderer.GClass970>(0);

	// Token: 0x04003B07 RID: 15111
	private readonly SortedList<string, GClass968> sortedList_0 = new SortedList<string, GClass968>();

	// Token: 0x04003B08 RID: 15112
	private readonly Dictionary<Camera, StaticDeferredDecalRenderer.Class606> dictionary_0 = new Dictionary<Camera, StaticDeferredDecalRenderer.Class606>();

	// Token: 0x04003B09 RID: 15113
	private static readonly int int_3 = Shader.PropertyToID("_BumpMap");

	// Token: 0x04003B0A RID: 15114
	private static readonly int int_4 = Shader.PropertyToID("decalID");

	// Token: 0x04003B0B RID: 15115
	private Mesh mesh_0;

	// Token: 0x04003B0C RID: 15116
	private GClass966 gclass966_0;

	// Token: 0x04003B0D RID: 15117
	private Dictionary<Texture2D, GClass967> dictionary_1;

	// Token: 0x04003B0E RID: 15118
	private List<GClass967> list_0;

	// Token: 0x04003B0F RID: 15119
	public int UpdateTexturesPerFrame = 10;

	// Token: 0x04003B10 RID: 15120
	private int int_5 = -1;

	// Token: 0x04003B11 RID: 15121
	private static readonly int[] int_6 = new int[]
	{
		3,
		1,
		0,
		3,
		2,
		1,
		7,
		5,
		4,
		7,
		6,
		5,
		11,
		9,
		8,
		11,
		10,
		9,
		15,
		13,
		12,
		15,
		14,
		13,
		19,
		17,
		16,
		19,
		18,
		17,
		23,
		21,
		20,
		23,
		22,
		21
	};

	// Token: 0x04003B12 RID: 15122
	private static readonly Vector3[] vector3_0 = new Vector3[]
	{
		new Vector3(-0.5f, -0.5f, 0.5f),
		new Vector3(0.5f, -0.5f, 0.5f),
		new Vector3(0.5f, -0.5f, -0.5f),
		new Vector3(-0.5f, -0.5f, -0.5f),
		new Vector3(-0.5f, 0.5f, -0.5f),
		new Vector3(-0.5f, 0.5f, 0.5f),
		new Vector3(-0.5f, -0.5f, 0.5f),
		new Vector3(-0.5f, -0.5f, -0.5f),
		new Vector3(-0.5f, 0.5f, 0.5f),
		new Vector3(0.5f, 0.5f, 0.5f),
		new Vector3(0.5f, -0.5f, 0.5f),
		new Vector3(-0.5f, -0.5f, 0.5f),
		new Vector3(0.5f, 0.5f, -0.5f),
		new Vector3(-0.5f, 0.5f, -0.5f),
		new Vector3(-0.5f, -0.5f, -0.5f),
		new Vector3(0.5f, -0.5f, -0.5f),
		new Vector3(0.5f, 0.5f, 0.5f),
		new Vector3(0.5f, 0.5f, -0.5f),
		new Vector3(0.5f, -0.5f, -0.5f),
		new Vector3(0.5f, -0.5f, 0.5f),
		new Vector3(-0.5f, 0.5f, -0.5f),
		new Vector3(0.5f, 0.5f, -0.5f),
		new Vector3(0.5f, 0.5f, 0.5f),
		new Vector3(-0.5f, 0.5f, 0.5f)
	};

	// Token: 0x04003B13 RID: 15123
	private readonly RenderTargetIdentifier[] renderTargetIdentifier_0 = new RenderTargetIdentifier[]
	{
		BuiltinRenderTextureType.GBuffer0,
		BuiltinRenderTextureType.GBuffer1,
		BuiltinRenderTextureType.GBuffer2,
		BuiltinRenderTextureType.CameraTarget
	};

	// Token: 0x04003B14 RID: 15124
	private static readonly int int_7 = Shader.PropertyToID("_NormalsCopy");

	// Token: 0x04003B15 RID: 15125
	private Vector4[] vector4_0 = new Vector4[6];

	// Token: 0x04003B16 RID: 15126
	private Plane[] plane_0 = new Plane[6];

	// Token: 0x04003B17 RID: 15127
	private Vector3[] vector3_1 = new Vector3[8];

	// Token: 0x02002547 RID: 9543
	public class GClass970
	{
		// Token: 0x06011694 RID: 71316 RVA: 0x00234E92 File Offset: 0x00233092
		public GClass970(string hash, Material decalMaterial, int decalQueue, List<StaticDeferredDecal> decals, Bounds initialBounds)
		{
			this.Hash = hash;
			this.ParentMaterial = decalMaterial;
			this.OwnMaterial = new Material(this.ParentMaterial);
			this.DecalQueue = decalQueue;
			this.Decals = decals;
			this.Bounds = initialBounds;
		}

		// Token: 0x0400DBBD RID: 56253
		public string Hash;

		// Token: 0x0400DBBE RID: 56254
		public Material ParentMaterial;

		// Token: 0x0400DBBF RID: 56255
		public Material OwnMaterial;

		// Token: 0x0400DBC0 RID: 56256
		public int DecalQueue;

		// Token: 0x0400DBC1 RID: 56257
		public List<StaticDeferredDecal> Decals;

		// Token: 0x0400DBC2 RID: 56258
		public Bounds Bounds;
	}

	// Token: 0x02002548 RID: 9544
	public class Class606
	{
		// Token: 0x0400DBC3 RID: 56259
		public CommandBuffer BeginCB;

		// Token: 0x0400DBC4 RID: 56260
		public CommandBuffer EndCB;

		// Token: 0x0400DBC5 RID: 56261
		public HashSet<CommandBuffer> DrawCBs = new HashSet<CommandBuffer>();
	}
}
