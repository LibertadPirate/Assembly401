using System;
using System.Collections.Generic;
using System.Linq;
using EFT.Ballistics;
using UnityEngine;
using UnityEngine.Rendering;

namespace DeferredDecals
{
	// Token: 0x020009BD RID: 2493
	public class DeferredDecalRenderer : MonoBehaviour
	{
		// Token: 0x06005183 RID: 20867 RVA: 0x003CB624 File Offset: 0x003C9824
		public void Awake()
		{
			this.int_1 = 24 * this._maxDecals;
			this.int_2 = Shader.PropertyToID("_NormalsCopy");
			this._environmentBlood.Init();
			this._bleedingDecal.Init();
			this._genericDecal.Init();
			this._grenadeDecal.Init();
			foreach (DeferredDecalRenderer.SingleDecal singleDecal in this._decals)
			{
				singleDecal.Init();
				foreach (MaterialType key in singleDecal.DecalMaterialType)
				{
					this.dictionary_1.Add(key, singleDecal);
				}
			}
			this.list_0 = new List<DynamicDeferredDecalRenderer>(this._maxDynamicDecals);
			this.boundingSphere_0 = new BoundingSphere[this._maxDynamicDecals];
			this.int_3 = 0;
			this.vector4_0 = new Vector4[24];
			this.vector4_1 = new Vector4[24];
			this.vector4_2 = new Vector4[24];
			this.vector3_0 = new Vector3[24];
			this.vector3_1 = new Vector3[24];
			this.vector4_3 = new Vector4[24];
			this.transform_0 = new GameObject("dynamic_decals_parent").transform;
			this.transform_0.position = Vector3.zero;
			this.transform_0.rotation = Quaternion.identity;
			UnityEngine.Object.DontDestroyOnLoad(this.transform_0);
			this.method_1(this.dictionary_1.Count);
			this.method_3();
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.OnPreCullCameraRender));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Combine(Camera.onPreRender, new Camera.CameraCallback(this.OnPreCameraRender));
		}

		// Token: 0x06005184 RID: 20868 RVA: 0x001AE7F7 File Offset: 0x001AC9F7
		public void DrawDecal(RaycastHit hit, BallisticCollider hitCollider)
		{
			this.DrawDecal(hit.point, hit.normal, hitCollider, false);
		}

		// Token: 0x06005185 RID: 20869 RVA: 0x003CB7D8 File Offset: 0x003C99D8
		public void SetMaxStaticDecals(int maxDecals)
		{
			this._maxDecals = maxDecals;
			this.int_1 = 24 * this._maxDecals;
			foreach (Material key in this.dictionary_0.Keys.ToArray<Material>())
			{
				this.dictionary_0[key] = new DeferredDecalRenderer.DeferredDecalMeshDataClass(this.int_1);
			}
		}

		// Token: 0x06005186 RID: 20870 RVA: 0x003CB838 File Offset: 0x003C9A38
		public void SetMaxDynamicDecals(int maxDecals)
		{
			this._maxDynamicDecals = maxDecals;
			for (int i = 0; i < this.list_0.Count; i++)
			{
				UnityEngine.Object.Destroy(this.list_0[i].gameObject);
			}
			this.method_4();
			this.method_3();
		}

		// Token: 0x06005187 RID: 20871 RVA: 0x003CB884 File Offset: 0x003C9A84
		public void EmitBloodOnEnvironment(Vector3 position, Vector3 normal)
		{
			if (!this.dictionary_0.ContainsKey(this._environmentBlood.DecalMaterial))
			{
				foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair in this.dictionary_2)
				{
					keyValuePair.Value.IsStaticBufferDirty = true;
				}
				this.method_7(this._environmentBlood);
			}
			this.method_6(position, normal, this.dictionary_0[this._environmentBlood.DecalMaterial], this._environmentBlood, this._decalProjectorHeight);
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x003CB92C File Offset: 0x003C9B2C
		public void EmitBleeding(Vector3 position, Vector3 normal)
		{
			if (!this.dictionary_0.ContainsKey(this._bleedingDecal.DecalMaterial))
			{
				foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair in this.dictionary_2)
				{
					keyValuePair.Value.IsStaticBufferDirty = true;
				}
				this.method_7(this._bleedingDecal);
			}
			this.method_6(position, normal, this.dictionary_0[this._bleedingDecal.DecalMaterial], this._bleedingDecal, this._decalProjectorHeight);
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x003CB9D4 File Offset: 0x003C9BD4
		public void DrawDecal(Vector3 position, Vector3 normal, BallisticCollider hitCollider, bool isGrenade)
		{
			bool flag = hitCollider == null || hitCollider.gameObject.isStatic;
			DeferredDecalRenderer.SingleDecal singleDecal = this.method_0(hitCollider, isGrenade);
			float projectorHeight = isGrenade ? this._decalProjectorHeightForGrenade : this._decalProjectorHeight;
			if (flag)
			{
				if (!this.dictionary_0.ContainsKey(singleDecal.DecalMaterial))
				{
					this.method_7(singleDecal);
					foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair in this.dictionary_2)
					{
						keyValuePair.Value.IsStaticBufferDirty = true;
					}
				}
				this.method_6(position, normal, this.dictionary_0[singleDecal.DecalMaterial], singleDecal, projectorHeight);
				return;
			}
			this.method_5(position, normal, hitCollider, singleDecal, singleDecal.DynamicDecalMaterial, projectorHeight);
			foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair2 in this.dictionary_2)
			{
				keyValuePair2.Value.IsDynamicBufferDirty = true;
			}
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x003CBAF8 File Offset: 0x003C9CF8
		public DeferredDecalRenderer.SingleDecal method_0(BallisticCollider hitCollider, bool isGrenade)
		{
			if (isGrenade)
			{
				return this._grenadeDecal;
			}
			MaterialType key = (hitCollider == null) ? MaterialType.None : hitCollider.TypeOfMaterial;
			if (!this.dictionary_1.ContainsKey(key))
			{
				return this._genericDecal;
			}
			return this.dictionary_1[key];
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x003CBB44 File Offset: 0x003C9D44
		public void method_1(int size)
		{
			for (int i = 0; i < size; i++)
			{
				this.queue_0.Enqueue(new DeferredDecalRenderer.DeferredDecalMeshDataClass(this._maxDecals));
			}
		}

		// Token: 0x0600518C RID: 20876 RVA: 0x001AE80F File Offset: 0x001ACA0F
		public DeferredDecalRenderer.DeferredDecalMeshDataClass method_2()
		{
			if (this.queue_0.Count == 0)
			{
				this.queue_0.Enqueue(new DeferredDecalRenderer.DeferredDecalMeshDataClass(this._maxDecals));
			}
			return this.queue_0.Dequeue();
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x003CBB74 File Offset: 0x003C9D74
		public void method_3()
		{
			foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair in this.dictionary_2)
			{
				keyValuePair.Value.CullGroup.SetBoundingSphereCount(this._maxDynamicDecals);
			}
			for (int i = 0; i < this._maxDynamicDecals; i++)
			{
				GameObject gameObject = new GameObject();
				gameObject.name = "DynamicDecal" + i.ToString();
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				DynamicDeferredDecalRenderer dynamicDeferredDecalRenderer = gameObject.AddComponent<DynamicDeferredDecalRenderer>();
				GameObject gameObject2 = new GameObject
				{
					name = "DecalHelper" + i.ToString()
				};
				UnityEngine.Object.DontDestroyOnLoad(gameObject2);
				dynamicDeferredDecalRenderer.enabled = false;
				dynamicDeferredDecalRenderer.GameObjectHelper = gameObject2;
				dynamicDeferredDecalRenderer.TransformHelper = gameObject2.transform;
				gameObject.transform.parent = this.transform_0;
				dynamicDeferredDecalRenderer.TransformHelper.parent = this.transform_0;
				this.list_0.Add(dynamicDeferredDecalRenderer);
			}
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x003CBC88 File Offset: 0x003C9E88
		public void method_4()
		{
			if (this.list_0 == null)
			{
				return;
			}
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (!(this.list_0[i] == null))
				{
					if (this.list_0[i].gameObject != null)
					{
						UnityEngine.Object.DestroyImmediate(this.list_0[i].gameObject);
					}
					if (this.list_0[i].GameObjectHelper != null)
					{
						UnityEngine.Object.DestroyImmediate(this.list_0[i].GameObjectHelper);
					}
				}
			}
			this.list_0.Clear();
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x003CBD34 File Offset: 0x003C9F34
		public void method_5(Vector3 position, Vector3 normal, BallisticCollider hitCollider, DeferredDecalRenderer.SingleDecal currentDecal, Material currentMaterial, float projectorHeight)
		{
			DynamicDeferredDecalRenderer dynamicDeferredDecalRenderer = this.list_0[this.int_3];
			GameObject gameObject = dynamicDeferredDecalRenderer.gameObject;
			Transform transformHelper = dynamicDeferredDecalRenderer.TransformHelper;
			int cullingGroupSphereIndex = dynamicDeferredDecalRenderer.CullingGroupSphereIndex;
			float num = UnityEngine.Random.Range(currentDecal.DecalSize.x, currentDecal.DecalSize.y);
			float num2 = num * 2f;
			float rad = Mathf.Sqrt(num * num + num * num);
			this.boundingSphere_0[cullingGroupSphereIndex] = new BoundingSphere(position, rad);
			if (gameObject != null)
			{
				gameObject.transform.localScale = new Vector3(num2, projectorHeight, num2);
				gameObject.transform.up = normal;
				gameObject.transform.position = position;
				if (currentDecal.RandomizeRotation)
				{
					gameObject.transform.Rotate(Vector3.up, UnityEngine.Random.Range(0f, 359f), Space.Self);
				}
				if (transformHelper != null)
				{
					transformHelper.position = position;
					transformHelper.rotation = gameObject.transform.rotation;
					transformHelper.parent = hitCollider.transform;
				}
			}
			int num3 = UnityEngine.Random.Range(0, currentDecal.TileSheetColumns);
			int num4 = UnityEngine.Random.Range(0, currentDecal.TileSheetRows);
			Vector4 uvStartEnd = new Vector4((float)num4 * currentDecal.TileUSize, (float)num3 * currentDecal.TileVSize, (float)num4 * currentDecal.TileUSize + currentDecal.TileUSize, (float)num3 * currentDecal.TileVSize + currentDecal.TileVSize);
			dynamicDeferredDecalRenderer.enabled = true;
			dynamicDeferredDecalRenderer.Init(currentMaterial, this._cube, normal, uvStartEnd, currentDecal.IsTiled, cullingGroupSphereIndex);
			this.int_3 = (this.int_3 + 1) % this._maxDynamicDecals;
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x003CBED8 File Offset: 0x003CA0D8
		public void method_6(Vector3 position, Vector3 normal, DeferredDecalRenderer.DeferredDecalMeshDataClass mesh, DeferredDecalRenderer.SingleDecal decal, float projectorHeight)
		{
			float num = UnityEngine.Random.Range(decal.DecalSize.x, decal.DecalSize.y);
			num = Mathf.Clamp(num, 0f, 0.4f);
			Vector3 vector = new Vector3(num, projectorHeight, num);
			Vector3 normalized = normal.normalized;
			float num2 = Mathf.Abs(Vector3.Dot(normalized, Vector3.up));
			Vector3 vector2 = Vector3.Cross(normalized, (num2 > 0.999f) ? Vector3.right : Vector3.up).normalized;
			Vector3 vector3 = Vector3.Cross(normalized, vector2).normalized;
			if (decal.RandomizeRotation)
			{
				Quaternion rotation = Quaternion.AngleAxis((float)UnityEngine.Random.Range(0, 359), normalized);
				vector2 = rotation * vector2;
				vector3 = rotation * vector3;
			}
			this.vector3_0 = DeferredDecalMeshHelper.GenerateVerts(this.vector3_0, position, vector, vector2, normalized, vector3);
			this.vector4_3 = DeferredDecalMeshHelper.GenerateTangents(this.vector4_3, decal);
			this.vector3_1.FillWith(vector);
			this.vector4_0.FillWith(new Vector4(vector2.x, vector2.y, vector2.z, position.x));
			this.vector4_1.FillWith(new Vector4(normalized.x, normalized.y, normalized.z, position.y));
			this.vector4_2.FillWith(new Vector4(vector3.x, vector3.y, vector3.z, position.z));
			mesh.PasteProjectorIntoMiddle(this.int_0 * 24, this.vector3_0, this.vector4_3, this.vector3_1, this.vector4_0, this.vector4_1, this.vector4_2);
			this.int_0 = (this.int_0 + 1) % this._maxDecals;
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x001AE83F File Offset: 0x001ACA3F
		public void method_7(DeferredDecalRenderer.SingleDecal decal)
		{
			decal.TileUSize = 1f / (float)decal.TileSheetColumns;
			decal.TileVSize = 1f / (float)decal.TileSheetRows;
			this.dictionary_0.Add(decal.DecalMaterial, this.method_2());
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x001AE87E File Offset: 0x001ACA7E
		public void OnDisable()
		{
			this.method_8();
		}

		// Token: 0x06005193 RID: 20883 RVA: 0x003CC0A0 File Offset: 0x003CA2A0
		public void method_8()
		{
			foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair in this.dictionary_2)
			{
				if (keyValuePair.Key != null)
				{
					keyValuePair.Key.RemoveCommandBuffer(CameraEvent.BeforeLighting, keyValuePair.Value.StaticDecalsBuffer);
					keyValuePair.Key.RemoveCommandBuffer(CameraEvent.BeforeLighting, keyValuePair.Value.DynamicDecalsBuffer);
				}
				keyValuePair.Value.CullGroup.Dispose();
				keyValuePair.Value.CullGroup = null;
			}
			this.dictionary_2.Clear();
		}

		// Token: 0x06005194 RID: 20884 RVA: 0x003CC158 File Offset: 0x003CA358
		public void OnPreCullCameraRender(Camera currentCamera)
		{
			if (!this.method_12(currentCamera))
			{
				return;
			}
			this.commandBuffer_0 = null;
			this.commandBuffer_1 = null;
			this.bool_0 = false;
			if (this.dictionary_2.ContainsKey(currentCamera))
			{
				this.commandBuffer_0 = this.dictionary_2[currentCamera].StaticDecalsBuffer;
				this.commandBuffer_1 = this.dictionary_2[currentCamera].DynamicDecalsBuffer;
			}
			else
			{
				this.commandBuffer_0 = new CommandBuffer();
				this.commandBuffer_0.name = "Deferred decals Static";
				currentCamera.AddCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_0);
				this.commandBuffer_1 = new CommandBuffer();
				this.commandBuffer_1.name = "Deferred decals Dynamic";
				currentCamera.AddCommandBuffer(CameraEvent.BeforeLighting, this.commandBuffer_1);
				this.bool_0 = true;
				this.dictionary_2.Add(currentCamera, new DeferredDecalRenderer.DeferredDecalBufferClass
				{
					StaticDecalsBuffer = this.commandBuffer_0,
					DynamicDecalsBuffer = this.commandBuffer_1,
					CullGroup = new CullingGroup()
				});
				this.dictionary_2[currentCamera].CullGroup.targetCamera = currentCamera;
				this.dictionary_2[currentCamera].CullGroup.SetBoundingSpheres(this.boundingSphere_0);
			}
			if (this.dictionary_2[currentCamera].IsStaticBufferDirty || this.bool_0)
			{
				this.dictionary_2[currentCamera].IsStaticBufferDirty = false;
				this.method_9(this.commandBuffer_0, currentCamera, new Action<Camera, CommandBuffer>(this.method_11));
			}
		}

		// Token: 0x06005195 RID: 20885 RVA: 0x003CC2CC File Offset: 0x003CA4CC
		public void OnPreCameraRender(Camera currentCamera)
		{
			if (!this.method_12(currentCamera))
			{
				return;
			}
			if (this.dictionary_2.ContainsKey(currentCamera) && (this.dictionary_2[currentCamera].IsDynamicBufferDirty || this.bool_0))
			{
				this.dictionary_2[currentCamera].IsDynamicBufferDirty = false;
				this.method_9(this.commandBuffer_1, currentCamera, new Action<Camera, CommandBuffer>(this.method_10));
			}
		}

		// Token: 0x06005196 RID: 20886 RVA: 0x003CC338 File Offset: 0x003CA538
		public void method_9(CommandBuffer buffer, Camera currentCamera, Action<Camera, CommandBuffer> drawFunc)
		{
			buffer.Clear();
			buffer.GetTemporaryRT(this.int_2, -1, -1);
			buffer.Blit(BuiltinRenderTextureType.GBuffer2, this.int_2);
			buffer.SetRenderTarget(new RenderTargetIdentifier[]
			{
				BuiltinRenderTextureType.GBuffer0,
				BuiltinRenderTextureType.GBuffer1,
				BuiltinRenderTextureType.GBuffer2,
				currentCamera.allowHDR ? BuiltinRenderTextureType.CameraTarget : BuiltinRenderTextureType.GBuffer3
			}, BuiltinRenderTextureType.CameraTarget);
			drawFunc(currentCamera, buffer);
			buffer.ReleaseTemporaryRT(this.int_2);
		}

		// Token: 0x06005197 RID: 20887 RVA: 0x003CC3DC File Offset: 0x003CA5DC
		public void Update()
		{
			bool flag = false;
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.list_0[i].enabled && this.list_0[i].ManualUpdate())
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return;
			}
			this.method_13();
		}

		// Token: 0x06005198 RID: 20888 RVA: 0x003CC434 File Offset: 0x003CA634
		public void method_10(Camera currentCamera, CommandBuffer buffer)
		{
			for (int i = 0; i < this.list_0.Count; i++)
			{
				if (this.list_0[i].enabled && this.dictionary_2[currentCamera].CullGroup.GetDistance(this.list_0[i].CullingGroupSphereIndex) < this._cullDistance)
				{
					buffer.DrawMesh(this._cube, this.list_0[i].ModelMatrix, this.list_0[i].DecalMaterial);
				}
			}
		}

		// Token: 0x06005199 RID: 20889 RVA: 0x003CC4CC File Offset: 0x003CA6CC
		public void method_11(Camera currentCamera, CommandBuffer buffer)
		{
			foreach (KeyValuePair<Material, DeferredDecalRenderer.DeferredDecalMeshDataClass> keyValuePair in this.dictionary_0)
			{
				buffer.DrawMesh(keyValuePair.Value.Mesh, Matrix4x4.identity, keyValuePair.Key);
			}
		}

		// Token: 0x0600519A RID: 20890 RVA: 0x003CC538 File Offset: 0x003CA738
		public bool method_12(Camera currentCamera)
		{
			if (currentCamera == null || !EFTHardSettings.Instance.DEFERRED_DECALS_ENABLED)
			{
				return false;
			}
			if (!currentCamera.isActiveAndEnabled)
			{
				return false;
			}
			bool flag = currentCamera.CompareTag("OpticCamera");
			return (currentCamera.renderingPath == RenderingPath.DeferredShading || flag) && ((CameraClass.Instance.Camera != null && CameraClass.Instance.Camera == currentCamera) || flag) && (this.dictionary_0.Count != 0 || this.list_0.Count != 0);
		}

		// Token: 0x0600519B RID: 20891 RVA: 0x003CC5C8 File Offset: 0x003CA7C8
		public void method_13()
		{
			foreach (KeyValuePair<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> keyValuePair in this.dictionary_2)
			{
				keyValuePair.Value.IsDynamicBufferDirty = true;
			}
		}

		// Token: 0x0600519C RID: 20892 RVA: 0x003CC624 File Offset: 0x003CA824
		public void OnDestroy()
		{
			Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.OnPreCullCameraRender));
			Camera.onPreRender = (Camera.CameraCallback)Delegate.Remove(Camera.onPreRender, new Camera.CameraCallback(this.OnPreCameraRender));
			this.method_8();
			this.method_4();
			foreach (DeferredDecalRenderer.DeferredDecalMeshDataClass deferredDecalMeshDataClass in this.queue_0)
			{
				deferredDecalMeshDataClass.Dispose();
			}
			this.queue_0.Clear();
			foreach (DeferredDecalRenderer.DeferredDecalMeshDataClass deferredDecalMeshDataClass2 in this.dictionary_0.Values)
			{
				deferredDecalMeshDataClass2.Dispose();
			}
			this.dictionary_0.Clear();
			if (this.transform_0 != null)
			{
				UnityEngine.Object.DestroyImmediate(this.transform_0.gameObject);
			}
		}

		// Token: 0x0600519D RID: 20893 RVA: 0x003CC73C File Offset: 0x003CA93C
		public void Clear()
		{
			this.method_4();
			foreach (DeferredDecalRenderer.DeferredDecalMeshDataClass deferredDecalMeshDataClass in this.queue_0)
			{
				deferredDecalMeshDataClass.Dispose();
			}
			this.queue_0.Clear();
			foreach (DeferredDecalRenderer.DeferredDecalMeshDataClass deferredDecalMeshDataClass2 in this.dictionary_0.Values)
			{
				deferredDecalMeshDataClass2.Dispose();
			}
			this.dictionary_0.Clear();
			this.int_3 = 0;
			this.method_3();
			this.method_13();
		}

		// Token: 0x040047FA RID: 18426
		[SerializeField]
		[Range(0.001f, 3f)]
		private float _decalProjectorHeight = 0.5f;

		// Token: 0x040047FB RID: 18427
		[SerializeField]
		[Range(0.001f, 3f)]
		private float _decalProjectorHeightForGrenade = 0.7f;

		// Token: 0x040047FC RID: 18428
		[Range(1f, 1024f)]
		[SerializeField]
		private int _maxDecals = 500;

		// Token: 0x040047FD RID: 18429
		[Range(1f, 1024f)]
		[SerializeField]
		private int _maxDynamicDecals = 500;

		// Token: 0x040047FE RID: 18430
		[Range(1f, 1000f)]
		[SerializeField]
		private int _cullDistance = 100;

		// Token: 0x040047FF RID: 18431
		[SerializeField]
		private DeferredDecalRenderer.SingleDecal[] _decals;

		// Token: 0x04004800 RID: 18432
		[SerializeField]
		private DeferredDecalRenderer.SingleDecal _environmentBlood;

		// Token: 0x04004801 RID: 18433
		[SerializeField]
		private DeferredDecalRenderer.SingleDecal _bleedingDecal;

		// Token: 0x04004802 RID: 18434
		[SerializeField]
		private DeferredDecalRenderer.SingleDecal _grenadeDecal;

		// Token: 0x04004803 RID: 18435
		[SerializeField]
		private DeferredDecalRenderer.SingleDecal _genericDecal;

		// Token: 0x04004804 RID: 18436
		[SerializeField]
		private Mesh _cube;

		// Token: 0x04004805 RID: 18437
		private readonly Queue<DeferredDecalRenderer.DeferredDecalMeshDataClass> queue_0 = new Queue<DeferredDecalRenderer.DeferredDecalMeshDataClass>();

		// Token: 0x04004806 RID: 18438
		private readonly Dictionary<Material, DeferredDecalRenderer.DeferredDecalMeshDataClass> dictionary_0 = new Dictionary<Material, DeferredDecalRenderer.DeferredDecalMeshDataClass>();

		// Token: 0x04004807 RID: 18439
		private readonly Dictionary<MaterialType, DeferredDecalRenderer.SingleDecal> dictionary_1 = GClass866<MaterialType>.GetDictWith<DeferredDecalRenderer.SingleDecal>();

		// Token: 0x04004808 RID: 18440
		private int int_0;

		// Token: 0x04004809 RID: 18441
		private int int_1;

		// Token: 0x0400480A RID: 18442
		private int int_2;

		// Token: 0x0400480B RID: 18443
		private Dictionary<Camera, DeferredDecalRenderer.DeferredDecalBufferClass> dictionary_2 = new Dictionary<Camera, DeferredDecalRenderer.DeferredDecalBufferClass>();

		// Token: 0x0400480C RID: 18444
		private BoundingSphere[] boundingSphere_0;

		// Token: 0x0400480D RID: 18445
		private int int_3;

		// Token: 0x0400480E RID: 18446
		private List<DynamicDeferredDecalRenderer> list_0;

		// Token: 0x0400480F RID: 18447
		private Vector4[] vector4_0;

		// Token: 0x04004810 RID: 18448
		private Vector4[] vector4_1;

		// Token: 0x04004811 RID: 18449
		private Vector4[] vector4_2;

		// Token: 0x04004812 RID: 18450
		private Vector3[] vector3_0;

		// Token: 0x04004813 RID: 18451
		private Vector3[] vector3_1;

		// Token: 0x04004814 RID: 18452
		private Vector4[] vector4_3;

		// Token: 0x04004815 RID: 18453
		private Transform transform_0;

		// Token: 0x04004816 RID: 18454
		private const float float_0 = 0.4f;

		// Token: 0x04004817 RID: 18455
		private CommandBuffer commandBuffer_0;

		// Token: 0x04004818 RID: 18456
		private CommandBuffer commandBuffer_1;

		// Token: 0x04004819 RID: 18457
		private bool bool_0;

		// Token: 0x02002611 RID: 9745
		public class DeferredDecalMeshDataClass : IDisposable
		{
			// Token: 0x0601189E RID: 71838 RVA: 0x0066712C File Offset: 0x0066532C
			public DeferredDecalMeshDataClass(int nDecals)
			{
				int num = nDecals * 24;
				this.Vertices = new Vector3[num];
				this.Normals = new Vector3[num];
				this.Tangents = new Vector4[num];
				this.Uvs0 = new List<Vector4>(num);
				this.Uvs1 = new List<Vector4>(num);
				this.Uvs2 = new List<Vector4>(num);
				for (int i = 0; i < num; i++)
				{
					this.Uvs0.Add(GClass842.Vector4Zero);
					this.Uvs1.Add(GClass842.Vector4Zero);
					this.Uvs2.Add(GClass842.Vector4Zero);
				}
				if (DeferredDecalRenderer.DeferredDecalMeshDataClass.Int_0 == null || DeferredDecalRenderer.DeferredDecalMeshDataClass.Int_1 != nDecals)
				{
					DeferredDecalRenderer.DeferredDecalMeshDataClass.Int_0 = new int[nDecals * 36];
					DeferredDecalMeshHelper.GenerateTrigs(DeferredDecalRenderer.DeferredDecalMeshDataClass.Int_0);
				}
				DeferredDecalRenderer.DeferredDecalMeshDataClass.Int_1 = nDecals;
				this.Mesh = new Mesh
				{
					name = "DeferredDecalRenderer ManagedMesh"
				};
				this.Mesh.MarkDynamic();
				this.UpdateInnerMesh();
				this.Mesh.triangles = DeferredDecalRenderer.DeferredDecalMeshDataClass.Int_0;
				this.Mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 10000f);
			}

			// Token: 0x0601189F RID: 71839 RVA: 0x00667250 File Offset: 0x00665450
			public void UpdateInnerMesh()
			{
				this.Mesh.vertices = this.Vertices;
				this.Mesh.normals = this.Normals;
				this.Mesh.tangents = this.Tangents;
				this.Mesh.SetUVs(0, this.Uvs0);
				this.Mesh.SetUVs(1, this.Uvs1);
				this.Mesh.SetUVs(2, this.Uvs2);
			}

			// Token: 0x060118A0 RID: 71840 RVA: 0x006672C8 File Offset: 0x006654C8
			public void PasteProjectorIntoMiddle(int startvIndex, Vector3[] newDecalVerts, Vector4[] newDecalTangents, Vector3[] newDecalNormals, Vector4[] decalUv0Right, Vector4[] decalUv1Up, Vector4[] decalUv2Fwd)
			{
				for (int i = startvIndex; i < startvIndex + 24; i++)
				{
					this.Vertices[i] = newDecalVerts[i - startvIndex];
					this.Tangents[i] = newDecalTangents[i - startvIndex];
					this.Normals[i] = newDecalNormals[i - startvIndex];
					this.Uvs0[i] = decalUv0Right[i - startvIndex];
					this.Uvs1[i] = decalUv1Up[i - startvIndex];
					this.Uvs2[i] = decalUv2Fwd[i - startvIndex];
				}
				this.UpdateInnerMesh();
			}

			// Token: 0x060118A1 RID: 71841 RVA: 0x002367E9 File Offset: 0x002349E9
			public void Dispose()
			{
				UnityEngine.Object.DestroyImmediate(this.Mesh);
			}

			// Token: 0x0400DF30 RID: 57136
			public readonly int VertexCount;

			// Token: 0x0400DF31 RID: 57137
			public readonly Mesh Mesh;

			// Token: 0x0400DF32 RID: 57138
			public readonly Vector3[] Vertices;

			// Token: 0x0400DF33 RID: 57139
			public readonly Vector3[] Normals;

			// Token: 0x0400DF34 RID: 57140
			public readonly Vector4[] Tangents;

			// Token: 0x0400DF35 RID: 57141
			public readonly List<Vector4> Uvs0;

			// Token: 0x0400DF36 RID: 57142
			public readonly List<Vector4> Uvs1;

			// Token: 0x0400DF37 RID: 57143
			public readonly List<Vector4> Uvs2;

			// Token: 0x0400DF38 RID: 57144
			[NonSerialized]
			public static int[] Int_0;

			// Token: 0x0400DF39 RID: 57145
			[NonSerialized]
			public static int Int_1;

			// Token: 0x0400DF3A RID: 57146
			[NonSerialized]
			public const int Int_2 = 10000;
		}

		// Token: 0x02002612 RID: 9746
		[Serializable]
		public class SingleDecal
		{
			// Token: 0x060118A2 RID: 71842 RVA: 0x00667374 File Offset: 0x00665574
			public void Init()
			{
				this.TileUSize = 1f / (float)this.TileSheetColumns;
				this.TileVSize = 1f / (float)this.TileSheetRows;
				this.IsTiled = (this.TileSheetColumns != 1 || this.TileSheetRows != 1);
			}

			// Token: 0x0400DF3B RID: 57147
			public bool RandomizeRotation;

			// Token: 0x0400DF3C RID: 57148
			[GAttribute6(0f, 2f, -1f)]
			public Vector2 DecalSize = new Vector2(0.1f, 0.15f);

			// Token: 0x0400DF3D RID: 57149
			[Range(1f, 10f)]
			public int TileSheetRows = 1;

			// Token: 0x0400DF3E RID: 57150
			[Range(1f, 10f)]
			public int TileSheetColumns = 1;

			// Token: 0x0400DF3F RID: 57151
			public MaterialType[] DecalMaterialType;

			// Token: 0x0400DF40 RID: 57152
			public Material DecalMaterial;

			// Token: 0x0400DF41 RID: 57153
			public Material DynamicDecalMaterial;

			// Token: 0x0400DF42 RID: 57154
			[HideInInspector]
			public float TileUSize;

			// Token: 0x0400DF43 RID: 57155
			[HideInInspector]
			public float TileVSize;

			// Token: 0x0400DF44 RID: 57156
			[HideInInspector]
			public bool IsTiled;
		}

		// Token: 0x02002613 RID: 9747
		public class DeferredDecalBufferClass
		{
			// Token: 0x0400DF45 RID: 57157
			public CommandBuffer StaticDecalsBuffer;

			// Token: 0x0400DF46 RID: 57158
			public CommandBuffer DynamicDecalsBuffer;

			// Token: 0x0400DF47 RID: 57159
			public CullingGroup CullGroup;

			// Token: 0x0400DF48 RID: 57160
			public bool IsStaticBufferDirty = true;

			// Token: 0x0400DF49 RID: 57161
			public bool IsDynamicBufferDirty = true;
		}
	}
}
