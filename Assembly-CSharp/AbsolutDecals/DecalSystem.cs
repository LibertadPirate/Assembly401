using System;
using System.Collections.Generic;
using EFT.Ballistics;
using UnityEngine;

namespace AbsolutDecals
{
	// Token: 0x020009C0 RID: 2496
	[ExecuteInEditMode]
	[Serializable]
	public class DecalSystem : MonoBehaviourSingleton<DecalSystem>
	{
		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060051BE RID: 20926 RVA: 0x001AE9E3 File Offset: 0x001ACBE3
		// (set) Token: 0x060051BF RID: 20927 RVA: 0x001AE9EB File Offset: 0x001ACBEB
		public GameObject ProjectorsParent { get; set; }

		// Token: 0x060051C0 RID: 20928 RVA: 0x001AE9F4 File Offset: 0x001ACBF4
		public override void Awake()
		{
			base.Awake();
			this.count = this._staticTmpMeshes.Count;
			this.UpdateNonStaticSceneData();
		}

		// Token: 0x060051C1 RID: 20929 RVA: 0x001AEA13 File Offset: 0x001ACC13
		public void method_0()
		{
			this.OnDestroy(true);
		}

		// Token: 0x060051C2 RID: 20930 RVA: 0x001AEA1C File Offset: 0x001ACC1C
		public void Start()
		{
			this.FindProjectors();
		}

		// Token: 0x060051C3 RID: 20931 RVA: 0x003CCF98 File Offset: 0x003CB198
		public void UpdateSkinnedMeshSceneData()
		{
			this.method_9();
			SkinnedMeshRenderer[] array = GClass870.FindUnityObjectsOfType<SkinnedMeshRenderer>();
			for (int i = 0; i < array.Length; i++)
			{
				if (!(array[i].sharedMesh == null))
				{
					DecalSystem._skinnedMeshRenderers.Add(array[i]);
					DecalSystem._skinnedMeshBoneWeights.Add(array[i].sharedMesh.boneWeights);
					DecalSystem._skinnedMeshTransforms.Add(array[i].transform);
				}
			}
		}

		// Token: 0x060051C4 RID: 20932 RVA: 0x001AEA24 File Offset: 0x001ACC24
		public void UpdateNonStaticSceneData()
		{
			this.UpdateSceneData(false);
		}

		// Token: 0x060051C5 RID: 20933 RVA: 0x003CD008 File Offset: 0x003CB208
		public void UpdateSceneData(bool updateStatic)
		{
			Renderer[] array = GClass870.FindUnityObjectsOfType<Renderer>();
			LODGroup[] array2 = GClass870.FindUnityObjectsOfType<LODGroup>();
			List<int> list = new List<int>();
			this.method_9();
			this.method_8();
			for (int i = 0; i < array2.Length; i++)
			{
				LOD[] lods = array2[i].GetLODs();
				bool flag = false;
				if (lods.Length == 1)
				{
					for (int j = 0; j < lods[0].renderers.Length; j++)
					{
						flag = this.method_1(lods[0].renderers[j], updateStatic);
					}
				}
				else if (lods.Length > 1)
				{
					for (int k = 0; k < lods[1].renderers.Length; k++)
					{
						flag = this.method_1(lods[1].renderers[k], updateStatic);
					}
				}
				if (flag)
				{
					for (int l = 0; l < lods.Length; l++)
					{
						for (int m = 0; m < lods[l].renderers.Length; m++)
						{
							if (!(lods[l].renderers[m] == null))
							{
								list.Add(lods[l].renderers[m].gameObject.GetInstanceID());
							}
						}
					}
				}
			}
			for (int n = 0; n < array.Length; n++)
			{
				if (array[n].enabled && !list.Contains(array[n].gameObject.GetInstanceID()))
				{
					this.method_1(array[n], updateStatic);
				}
			}
			Terrain activeTerrain = Terrain.activeTerrain;
			if (activeTerrain != null && activeTerrain.transform != null && activeTerrain.terrainData != null)
			{
				DecalSystem._terrainMesh = DecalMeshClass.TerrainToMesh(activeTerrain.terrainData, Terrain.activeTerrain.transform, 3);
			}
			else
			{
				this._includeTerrain = false;
			}
			GameObject gameObject = GameObject.Find("DecalsParent");
			if (gameObject == null)
			{
				DecalSystem._decalsParent = new GameObject("DecalsParent");
				DecalSystem._decalsParent.transform.position = Vector3.zero;
				DecalSystem._decalsParent.transform.rotation = Quaternion.identity;
			}
			else
			{
				DecalSystem._decalsParent = gameObject;
			}
			GameObject gameObject2 = GameObject.Find("ProjectorsParent");
			if (gameObject2 == null)
			{
				this.ProjectorsParent = new GameObject("ProjectorsParent");
				this.ProjectorsParent.transform.position = Vector3.zero;
				this.ProjectorsParent.transform.rotation = Quaternion.identity;
			}
			else
			{
				this.ProjectorsParent = gameObject2;
			}
			this._transforms.AddRange(this._staticTransforms);
			int num = this._meshes.Count;
			this._meshes.AddRange(this._staticMeshes);
			this._renderers.AddRange(this._staticRenderers);
			for (int num2 = 0; num2 < this._meshes.Count; num2++)
			{
				if (num2 < num)
				{
					this._tmpMeshes.Add(new DecalMeshClass(this._meshes[num2], false, null));
				}
				else
				{
					this._tmpMeshes.Add(new DecalMeshClass(this._meshes[num2], true, this._transforms[num2]));
				}
			}
		}

		// Token: 0x060051C6 RID: 20934 RVA: 0x001AEA2D File Offset: 0x001ACC2D
		public void UpdateStaticSceneData()
		{
			this.UpdateSceneData(true);
		}

		// Token: 0x060051C7 RID: 20935 RVA: 0x003CD334 File Offset: 0x003CB534
		public bool method_1(Renderer currentRenderer, bool forStatic)
		{
			int num = -1;
			if (currentRenderer == null)
			{
				return false;
			}
			if (this._ignoreProjectorTags != null)
			{
				num = Array.IndexOf<string>(this._ignoreProjectorTags, currentRenderer.gameObject.tag);
			}
			if (num == -1 && !(currentRenderer.gameObject.tag == "DecalIgnore") && (currentRenderer.gameObject.layer & this._ingoreDecalsLayers) == 0)
			{
				SkinnedMeshRenderer component = currentRenderer.GetComponent<SkinnedMeshRenderer>();
				if (component == null)
				{
					MeshFilter component2 = currentRenderer.GetComponent<MeshFilter>();
					if (component2 == null)
					{
						return false;
					}
					if (currentRenderer.gameObject.isStatic)
					{
						if (!forStatic)
						{
							return false;
						}
						if (!Application.isPlaying)
						{
							this._staticMeshes.Add(component2.sharedMesh);
						}
						else
						{
							this._staticMeshes.Add(component2.mesh);
						}
						this._staticRenderers.Add(currentRenderer.GetComponent<Renderer>());
						this._staticTransforms.Add(currentRenderer.transform);
					}
					else
					{
						if (forStatic)
						{
							return false;
						}
						if (component2.sharedMesh == null)
						{
							return false;
						}
						this._meshes.Add(component2.sharedMesh);
						this._transforms.Add(currentRenderer.transform);
						this._renderers.Add(currentRenderer.GetComponent<Renderer>());
					}
				}
				else
				{
					if (forStatic)
					{
						return false;
					}
					if (component.sharedMesh == null)
					{
						return false;
					}
					DecalSystem._skinnedMeshRenderers.Add(component);
					DecalSystem._skinnedMeshBoneWeights.Add(component.sharedMesh.boneWeights);
					DecalSystem._skinnedMeshTransforms.Add(component.transform);
					this._skinnedMeshes.Add(component.sharedMesh);
				}
				return true;
			}
			return false;
		}

		// Token: 0x060051C8 RID: 20936 RVA: 0x003CD4D8 File Offset: 0x003CB6D8
		public void RegisterRenderer(GameObject go)
		{
			Renderer component = go.GetComponent<Renderer>();
			if (component == null)
			{
				return;
			}
			this._renderers.Add(component);
			this._meshes.Add(go.GetComponent<MeshFilter>().sharedMesh);
			this._tmpMeshes.Add(new DecalMeshClass(this._meshes[this._meshes.Count - 1], false, null));
			this._transforms.Add(go.transform);
		}

		// Token: 0x060051C9 RID: 20937 RVA: 0x003CD554 File Offset: 0x003CB754
		public void BakeAndSaveAll()
		{
			foreach (KeyValuePair<DecalProjector, ProjectorHelperClass> keyValuePair in DecalSystem._projectors)
			{
				DecalProjector key = keyValuePair.Key;
				if (key.gameObject.activeSelf && key.CurrentState == DecalProjector.ProjectorState.Unbaked && !key.DontBakeInEditor && this.BakeDecal(key, false) != DecalSystem.BakeResult.Unsuccess)
				{
					key.CurrentState = DecalProjector.ProjectorState.WaitingForSaveOnDisc;
				}
			}
			GameObject gameObject = GameObject.Find("SavedDecalsParent");
			if (gameObject == null)
			{
				gameObject = new GameObject("SavedDecalsParent");
				gameObject.transform.position = Vector3.zero;
				gameObject.transform.rotation = Quaternion.identity;
			}
			List<Mesh> list = new List<Mesh>();
			foreach (KeyValuePair<Material, List<MeshFilter>> keyValuePair2 in DecalSystem._bakedMeshes)
			{
				foreach (MeshFilter meshFilter in keyValuePair2.Value)
				{
					meshFilter.gameObject.transform.parent = gameObject.transform;
					list.Add(meshFilter.sharedMesh);
				}
			}
			foreach (KeyValuePair<Material, MeshFilter> keyValuePair3 in DecalSystem._bakedReusableMeshes)
			{
				keyValuePair3.Value.gameObject.transform.parent = gameObject.transform;
				list.Add(keyValuePair3.Value.sharedMesh);
			}
			DecalSystem._bakedMeshes = new Dictionary<Material, List<MeshFilter>>();
			DecalSystem._bakedReusableMeshes = new Dictionary<Material, MeshFilter>();
			List<DecalProjector> list2 = new List<DecalProjector>();
			foreach (KeyValuePair<DecalProjector, ProjectorHelperClass> keyValuePair4 in DecalSystem._projectors)
			{
				if (keyValuePair4.Key.CurrentState == DecalProjector.ProjectorState.WaitingForSaveOnDisc)
				{
					keyValuePair4.Key.ResetState();
					list2.Add(keyValuePair4.Key);
					keyValuePair4.Key.gameObject.SetActive(false);
				}
			}
			if (this.OnAssetsReadyToSave != null)
			{
				this.OnAssetsReadyToSave(list);
			}
			foreach (DecalProjector decalProjector in list2)
			{
				this.UnregisterProjector(decalProjector, false);
			}
			this.UpdateSceneData(false);
			if (DecalSystem.CallProjectors != null)
			{
				DecalSystem.CallProjectors();
			}
		}

		// Token: 0x060051CA RID: 20938 RVA: 0x003CD82C File Offset: 0x003CBA2C
		public DecalSystem.SingleDecal GetDecal(MaterialType typeOfMaterial)
		{
			if (typeOfMaterial == MaterialType.None)
			{
				return this.DefaultMaterial;
			}
			for (int i = 0; i < this.Decals.Length; i++)
			{
				if (this.Decals[i].TypeOfMaterial == typeOfMaterial)
				{
					return this.Decals[i];
				}
			}
			return this.DefaultMaterial;
		}

		// Token: 0x060051CB RID: 20939 RVA: 0x001AEA36 File Offset: 0x001ACC36
		public void RegisterProjector(DecalProjector projector)
		{
			if (DecalSystem._projectors.ContainsKey(projector))
			{
				return;
			}
			DecalSystem._projectors.Add(projector, new ProjectorHelperClass
			{
				DecalProjector = projector
			});
		}

		// Token: 0x060051CC RID: 20940 RVA: 0x003CD878 File Offset: 0x003CBA78
		public bool BakeUniqueDecal(DecalProjector projector)
		{
			DecalMeshClass decalMesh = this.GetDecalMesh(projector, false);
			if (decalMesh != null && decalMesh.IsSkinned)
			{
				return this.BakeToSkinnedMesh(decalMesh, projector) == DecalSystem.BakeResult.BakedToSkinnedMesh;
			}
			if (decalMesh == null)
			{
				return false;
			}
			GameObject gameObject;
			MeshFilter meshFilter;
			MeshRenderer meshRenderer;
			if (DecalSystem._uniqueMeshObjects.Count > 0)
			{
				gameObject = DecalSystem._uniqueMeshObjects.Dequeue();
				meshFilter = gameObject.GetComponent<MeshFilter>();
				meshRenderer = gameObject.GetComponent<MeshRenderer>();
			}
			else
			{
				gameObject = new GameObject("DecalProjector" + projector.GetHashCode().ToString());
				gameObject.transform.parent = DecalSystem._decalsParent.transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.rotation = Quaternion.identity;
				gameObject.tag = "DecalIgnore";
				meshFilter = gameObject.AddComponent<MeshFilter>();
				meshRenderer = gameObject.AddComponent<MeshRenderer>();
			}
			meshFilter.sharedMesh = decalMesh.ToMesh();
			meshRenderer.sharedMaterial = projector.Decal.DecalMaterial;
			DecalSystem._uniqueMeshes.Add(projector, gameObject);
			gameObject.SetActive(true);
			return true;
		}

		// Token: 0x060051CD RID: 20941 RVA: 0x003CD974 File Offset: 0x003CBB74
		public DecalSystem.BakeResult BakeDecal(DecalProjector projector, bool bakeToReusableMesh)
		{
			Material decalMaterial = projector.Decal.DecalMaterial;
			ProjectorHelperClass projectorHelper = DecalSystem._projectors[projector];
			if (!bakeToReusableMesh)
			{
				return this.method_4(decalMaterial, projectorHelper, projector);
			}
			return this.method_2(decalMaterial, projectorHelper, projector);
		}

		// Token: 0x060051CE RID: 20942 RVA: 0x003CD9B0 File Offset: 0x003CBBB0
		public DecalSystem.BakeResult method_2(Material projectorMaterial, ProjectorHelperClass projectorHelper, DecalProjector projector)
		{
			DecalMeshClass decalMesh = this.GetDecalMesh(projector, false);
			if (decalMesh != null && decalMesh.IsSkinned)
			{
				return this.BakeToSkinnedMesh(decalMesh, projector);
			}
			if (!DecalSystem._bakedReusableMeshes.ContainsKey(projectorMaterial))
			{
				MeshFilter meshFilter;
				if (!this.method_6(projector, "ReusableMesh", projectorMaterial, projectorHelper, out meshFilter, decalMesh))
				{
					return DecalSystem.BakeResult.Unsuccess;
				}
				DecalSystem._bakedReusableMeshes.Add(projectorMaterial, meshFilter);
				DecalSystem._reusableMeshesProjectors.Add(meshFilter, new List<ProjectorHelperClass>
				{
					projectorHelper
				});
			}
			else
			{
				MeshFilter meshFilter2 = DecalSystem._bakedReusableMeshes[projectorMaterial];
				Mesh mesh = meshFilter2.sharedMesh;
				if (decalMesh == null)
				{
					return DecalSystem.BakeResult.Unsuccess;
				}
				int vertexCount = mesh.vertexCount;
				int vertexCount2 = decalMesh.VertexCount;
				if (vertexCount + vertexCount2 >= this.MaxMeshVerticies)
				{
					List<ProjectorHelperClass> list = DecalSystem._reusableMeshesProjectors[meshFilter2];
					float num = 0f;
					int i;
					for (i = 0; i < list.Count; i++)
					{
						Vector2 vertsStartEnd = list[i].VertsStartEnd;
						num += vertsStartEnd.y - vertsStartEnd.x;
						if (num >= (float)vertexCount2)
						{
							break;
						}
					}
					if (i == list.Count)
					{
						return DecalSystem.BakeResult.Unsuccess;
					}
					List<ProjectorHelperClass> list2 = new List<ProjectorHelperClass>();
					for (int j = i; j >= 0; j--)
					{
						mesh = GClass1033.RemoveFromMesh(list[j].VertsStartEnd, list[j].TrigsStartEnd, mesh);
						list2.Add(list[j]);
						list[j].DecalProjector.gameObject.SetActive(false);
						DecalSystem.smethod_0(list[j], DecalSystem._projectors);
					}
					foreach (ProjectorHelperClass projectorHelperClass in list2)
					{
						DecalSystem._projectors.Remove(projectorHelperClass.DecalProjector);
						DecalSystem._reusableMeshesProjectors[meshFilter2].Remove(projectorHelperClass);
					}
				}
				this.method_5(projectorHelper, meshFilter2, mesh, decalMesh);
				DecalSystem._reusableMeshesProjectors[meshFilter2].Add(projectorHelper);
			}
			return DecalSystem.BakeResult.BakedToMesh;
		}

		// Token: 0x060051CF RID: 20943 RVA: 0x003CDBB0 File Offset: 0x003CBDB0
		public DecalSystem.BakeResult BakeToSkinnedMesh(DecalMeshClass meshToBake, DecalProjector projector)
		{
			SkinnedMeshRenderer component = meshToBake.DecalTransform.GetComponent<SkinnedMeshRenderer>();
			component.bones = meshToBake.Bones;
			component.material = projector.Decal.DecalMaterial;
			meshToBake.ToMesh().RecalculateBounds();
			component.sharedMesh = meshToBake.ToMesh();
			component.enabled = true;
			return DecalSystem.BakeResult.BakedToSkinnedMesh;
		}

		// Token: 0x060051D0 RID: 20944 RVA: 0x003CDC04 File Offset: 0x003CBE04
		public Transform GetRelativeTransform(SkinnedMeshRenderer doll, out bool success)
		{
			SkinnedMeshRenderer skinnedMeshRenderer2;
			if (DecalSystem._skinnedDecals.ContainsKey(doll))
			{
				foreach (SkinnedMeshRenderer skinnedMeshRenderer in DecalSystem._skinnedDecals[doll])
				{
					if (!skinnedMeshRenderer.enabled)
					{
						success = true;
						return skinnedMeshRenderer.transform;
					}
				}
				if (DecalSystem._skinnedDecals[doll].Count >= this._maxDecalsOnSkinMesh)
				{
					success = false;
					return null;
				}
				skinnedMeshRenderer2 = this.method_3(doll);
				DecalSystem._skinnedDecals[doll].Add(skinnedMeshRenderer2);
				success = true;
				return skinnedMeshRenderer2.transform;
			}
			skinnedMeshRenderer2 = this.method_3(doll);
			success = true;
			DecalSystem._skinnedDecals.Add(doll, new List<SkinnedMeshRenderer>
			{
				skinnedMeshRenderer2
			});
			return skinnedMeshRenderer2.transform;
		}

		// Token: 0x060051D1 RID: 20945 RVA: 0x003CDCE4 File Offset: 0x003CBEE4
		public SkinnedMeshRenderer method_3(SkinnedMeshRenderer doll)
		{
			GameObject gameObject = new GameObject("SkinnedDecals" + doll.name);
			gameObject.tag = "DecalIgnore";
			SkinnedMeshRenderer skinnedMeshRenderer = gameObject.AddComponent<SkinnedMeshRenderer>();
			gameObject.transform.parent = doll.transform.parent;
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			skinnedMeshRenderer.enabled = false;
			return skinnedMeshRenderer;
		}

		// Token: 0x060051D2 RID: 20946 RVA: 0x003CDD58 File Offset: 0x003CBF58
		public DecalSystem.BakeResult method_4(Material projectorMaterial, ProjectorHelperClass projectorHelper, DecalProjector projector)
		{
			DecalMeshClass decalMesh = this.GetDecalMesh(projector, false);
			if (decalMesh != null && decalMesh.IsSkinned)
			{
				return this.BakeToSkinnedMesh(decalMesh, projector);
			}
			if (!DecalSystem._bakedMeshes.ContainsKey(projectorMaterial))
			{
				MeshFilter item;
				if (!this.method_6(projector, "ReusableMesh", projectorMaterial, projectorHelper, out item, decalMesh))
				{
					return DecalSystem.BakeResult.Unsuccess;
				}
				DecalSystem._bakedMeshes.Add(projectorMaterial, new List<MeshFilter>
				{
					item
				});
			}
			else
			{
				List<MeshFilter> list = DecalSystem._bakedMeshes[projectorMaterial];
				MeshFilter meshFilter = list[list.Count - 1];
				Mesh sharedMesh = meshFilter.sharedMesh;
				if (decalMesh == null)
				{
					return DecalSystem.BakeResult.Unsuccess;
				}
				int vertexCount = sharedMesh.vertexCount;
				int vertexCount2 = decalMesh.VertexCount;
				if (vertexCount + vertexCount2 < this.MaxMeshVerticies)
				{
					this.method_5(projectorHelper, meshFilter, sharedMesh, decalMesh);
				}
				else
				{
					MeshFilter item2;
					this.method_6(projector, "ReusableMesh" + DecalSystem._currentIndex.ToString(), projectorMaterial, projectorHelper, out item2, decalMesh);
					list.Add(item2);
				}
			}
			return DecalSystem.BakeResult.BakedToMesh;
		}

		// Token: 0x060051D3 RID: 20947 RVA: 0x003CDE38 File Offset: 0x003CC038
		public void method_5(ProjectorHelperClass projectorHelper, MeshFilter filter, Mesh mesh, DecalMeshClass tmpMesh)
		{
			projectorHelper.ParentMesh = filter.sharedMesh;
			projectorHelper.ParentFilter = filter;
			int num = mesh.triangles.Length;
			int vertexCount = mesh.vertexCount;
			mesh += tmpMesh;
			projectorHelper.TrigsStartEnd = new Vector2((float)num, (float)mesh.triangles.Length);
			projectorHelper.VertsStartEnd = new Vector2((float)vertexCount, (float)mesh.vertexCount);
			filter.sharedMesh = mesh;
			projectorHelper.Index = DecalSystem._currentIndex;
			DecalSystem._currentIndex++;
		}

		// Token: 0x060051D4 RID: 20948 RVA: 0x003CDEBC File Offset: 0x003CC0BC
		public bool method_6(DecalProjector projector, string namePrefix, Material projectorMaterial, ProjectorHelperClass projectorHelper, out MeshFilter resultFilter, DecalMeshClass tmpMeshPrecalc = null)
		{
			if (tmpMeshPrecalc == null)
			{
				resultFilter = null;
				return false;
			}
			Mesh mesh = tmpMeshPrecalc.ToMesh();
			GameObject gameObject = new GameObject(namePrefix + projectorMaterial.name + projectorMaterial.GetHashCode().ToString());
			gameObject.transform.parent = DecalSystem._decalsParent.transform;
			gameObject.tag = "DecalIgnore";
			gameObject.transform.localPosition = Vector3.zero;
			resultFilter = gameObject.AddComponent<MeshFilter>();
			Renderer renderer = gameObject.AddComponent<MeshRenderer>();
			resultFilter.mesh = mesh;
			renderer.sharedMaterial = projectorMaterial;
			projectorHelper.ParentMesh = mesh;
			projectorHelper.ParentFilter = resultFilter;
			projectorHelper.TrigsStartEnd = new Vector2(0f, (float)mesh.triangles.Length);
			projectorHelper.VertsStartEnd = new Vector2(0f, (float)mesh.vertexCount);
			projectorHelper.Index = DecalSystem._currentIndex;
			DecalSystem._currentIndex++;
			return true;
		}

		// Token: 0x060051D5 RID: 20949 RVA: 0x003CDFA8 File Offset: 0x003CC1A8
		public void UnbakeDecal(DecalProjector projector)
		{
			if (projector.CurrentState == DecalProjector.ProjectorState.BakedToUniqueMesh)
			{
				GameObject gameObject = DecalSystem._uniqueMeshes[projector];
				DecalSystem._uniqueMeshes.Remove(projector);
				DecalSystem._uniqueMeshObjects.Enqueue(gameObject);
				gameObject.SetActive(false);
				return;
			}
			if (projector.CurrentState != DecalProjector.ProjectorState.BakedInProjectorSpace && DecalSystem._projectors.ContainsKey(projector))
			{
				ProjectorHelperClass projectorHelperClass = DecalSystem._projectors[projector];
				MeshFilter parentFilter = projectorHelperClass.ParentFilter;
				if (parentFilter != null)
				{
					parentFilter.sharedMesh = GClass1033.RemoveFromMesh(projectorHelperClass.VertsStartEnd, projectorHelperClass.TrigsStartEnd, parentFilter.sharedMesh);
				}
				if (projector.BakedInReusableMesh)
				{
					DecalSystem._reusableMeshesProjectors[projectorHelperClass.ParentFilter].Remove(projectorHelperClass);
				}
				DecalSystem.smethod_0(projectorHelperClass, DecalSystem._projectors);
				return;
			}
		}

		// Token: 0x060051D6 RID: 20950 RVA: 0x003CE064 File Offset: 0x003CC264
		public DecalMeshClass GetDecalMesh(DecalProjector projector, bool inProjectorSpace)
		{
			DecalMeshClass decalMesh = GClass1036.GetDecalMesh(projector, DecalSystem._skinnedMeshRenderers, DecalSystem._skinnedMeshBoneWeights, DecalSystem._skinnedMeshTransforms, null, this._skinnedMeshes, projector.Decal.GetUv(), this._offset);
			if (decalMesh != null)
			{
				return decalMesh;
			}
			return GClass1034.GetDecalMesh(projector, inProjectorSpace, DecalSystem._terrainMesh, this._renderers, this._transforms, this._meshes, this._tmpMeshes, this._offset, projector.Decal.GetUv(), this._includeTerrain);
		}

		// Token: 0x060051D7 RID: 20951 RVA: 0x001AEA5D File Offset: 0x001ACC5D
		public override void OnDestroy()
		{
			base.OnDestroy();
			this.OnDestroy(false);
		}

		// Token: 0x060051D8 RID: 20952 RVA: 0x003CE0E0 File Offset: 0x003CC2E0
		public void method_7()
		{
			DecalSystem._bakedMeshes = new Dictionary<Material, List<MeshFilter>>();
			DecalSystem._bakedReusableMeshes = new Dictionary<Material, MeshFilter>();
			DecalSystem._reusableMeshesProjectors = new Dictionary<MeshFilter, List<ProjectorHelperClass>>();
			DecalSystem._projectors = new Dictionary<DecalProjector, ProjectorHelperClass>();
			DecalSystem._uniqueMeshes = new Dictionary<DecalProjector, GameObject>();
			DecalSystem._uniqueMeshObjects = new Queue<GameObject>();
			DecalSystem._projectors = new Dictionary<DecalProjector, ProjectorHelperClass>();
			if (Application.isPlaying)
			{
				this.ClearStaticLists();
			}
			this.method_8();
			this.method_9();
		}

		// Token: 0x060051D9 RID: 20953 RVA: 0x001AEA6C File Offset: 0x001ACC6C
		public void ClearStaticLists()
		{
			Debug.Log("++++++++++++++++clear static");
			this._staticTransforms = new List<Transform>();
			this._staticRenderers = new List<Renderer>();
			this._staticMeshes = new List<Mesh>();
			this._staticTmpMeshes = new List<DecalMeshClass>();
		}

		// Token: 0x060051DA RID: 20954 RVA: 0x001AEAA4 File Offset: 0x001ACCA4
		public void method_8()
		{
			this._renderers = new List<Renderer>();
			this._meshes = new List<Mesh>();
			this._tmpMeshes = new List<DecalMeshClass>();
			this._transforms = new List<Transform>();
		}

		// Token: 0x060051DB RID: 20955 RVA: 0x001AEAD2 File Offset: 0x001ACCD2
		public void method_9()
		{
			DecalSystem._skinnedMeshRenderers = new List<SkinnedMeshRenderer>();
			DecalSystem._skinnedMeshBoneWeights = new List<BoneWeight[]>();
			DecalSystem._skinnedMeshTransforms = new List<Transform>();
		}

		// Token: 0x060051DC RID: 20956 RVA: 0x003CE14C File Offset: 0x003CC34C
		public void OnDestroy(bool destroyProjectors)
		{
			foreach (DecalProjector decalProjector in new List<DecalProjector>(DecalSystem._projectors.Keys))
			{
				if (decalProjector.CurrentState != DecalProjector.ProjectorState.Unbaked)
				{
					decalProjector.ResetState();
					this.UnregisterProjector(decalProjector, true);
				}
				if (destroyProjectors)
				{
					UnityEngine.Object.Destroy(decalProjector.gameObject);
				}
			}
			this.method_7();
			if (DecalSystem._decalsParent != null)
			{
				UnityEngine.Object.Destroy(DecalSystem._decalsParent);
			}
			if (this.ProjectorsParent != null)
			{
				UnityEngine.Object.Destroy(this.ProjectorsParent);
			}
			GameObject gameObject = GameObject.Find("DecalsParent");
			if (gameObject != null)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
			GameObject gameObject2 = GameObject.Find("ProjectorsParent");
			if (gameObject2 != null)
			{
				UnityEngine.Object.Destroy(gameObject2);
			}
			if (destroyProjectors && base.gameObject != null)
			{
				UnityEngine.Object.Destroy(base.gameObject);
			}
		}

		// Token: 0x060051DD RID: 20957 RVA: 0x003CE24C File Offset: 0x003CC44C
		public void UnregisterProjector(DecalProjector decalProjector, bool destroyMesh = false)
		{
			if (!DecalSystem._projectors.ContainsKey(decalProjector))
			{
				return;
			}
			if (decalProjector.CurrentState == DecalProjector.ProjectorState.BakedToCommonMesh)
			{
				ProjectorHelperClass projectorHelperClass = DecalSystem._projectors[decalProjector];
				if (destroyMesh)
				{
					Mesh sharedMesh = GClass1033.RemoveFromMesh(projectorHelperClass.VertsStartEnd, projectorHelperClass.TrigsStartEnd, projectorHelperClass.ParentFilter.sharedMesh);
					projectorHelperClass.ParentFilter.sharedMesh = sharedMesh;
					DecalSystem.smethod_0(projectorHelperClass, DecalSystem._projectors);
				}
				DecalSystem._projectors.Remove(decalProjector);
				return;
			}
			if (decalProjector.CurrentState != DecalProjector.ProjectorState.BakedToUniqueMesh)
			{
				DecalSystem._projectors.Remove(decalProjector);
				return;
			}
			if (!DecalSystem._uniqueMeshes.ContainsKey(decalProjector))
			{
				return;
			}
			GameObject gameObject = DecalSystem._uniqueMeshes[decalProjector];
			if (destroyMesh)
			{
				gameObject.GetComponent<MeshRenderer>().enabled = false;
			}
			DecalSystem._projectors.Remove(decalProjector);
		}

		// Token: 0x060051DE RID: 20958 RVA: 0x003CE30C File Offset: 0x003CC50C
		public void FindProjectors()
		{
			foreach (DecalProjector projector in GClass870.FindUnityObjectsOfType<DecalProjector>())
			{
				this.RegisterProjector(projector);
			}
		}

		// Token: 0x060051DF RID: 20959 RVA: 0x003CE338 File Offset: 0x003CC538
		public static void smethod_0(ProjectorHelperClass projector, Dictionary<DecalProjector, ProjectorHelperClass> projectorHelpers)
		{
			Vector2 b = new Vector2(projector.TrigsStartEnd.y - projector.TrigsStartEnd.x, projector.TrigsStartEnd.y - projector.TrigsStartEnd.x);
			Vector2 b2 = new Vector2(projector.VertsStartEnd.y - projector.VertsStartEnd.x, projector.VertsStartEnd.y - projector.VertsStartEnd.x);
			MeshFilter parentFilter = projector.ParentFilter;
			foreach (ProjectorHelperClass projectorHelperClass in projectorHelpers.Values)
			{
				if (projectorHelperClass.Index > 0 && projectorHelperClass.Index > projector.Index && projectorHelperClass.ParentFilter == parentFilter)
				{
					projectorHelperClass.TrigsStartEnd -= b;
					projectorHelperClass.VertsStartEnd -= b2;
				}
			}
			projector.TrigsStartEnd = -Vector3.one;
			projector.VertsStartEnd = -Vector3.one;
			projector.ParentFilter = null;
			projector.ParentMesh = null;
			projector.Index = -1;
		}

		// Token: 0x0400482C RID: 18476
		public DecalSystem.SingleDecal DefaultMaterial;

		// Token: 0x0400482D RID: 18477
		public DecalSystem.SingleDecal BloodOnWallsMaterial;

		// Token: 0x0400482E RID: 18478
		public DecalSystem.SingleDecal[] Decals;

		// Token: 0x0400482F RID: 18479
		private List<Renderer> _renderers = new List<Renderer>();

		// Token: 0x04004830 RID: 18480
		private List<Mesh> _meshes = new List<Mesh>();

		// Token: 0x04004831 RID: 18481
		private List<DecalMeshClass> _tmpMeshes = new List<DecalMeshClass>();

		// Token: 0x04004832 RID: 18482
		private List<Transform> _transforms = new List<Transform>();

		// Token: 0x04004833 RID: 18483
		[SerializeField]
		private List<Renderer> _staticRenderers = new List<Renderer>();

		// Token: 0x04004834 RID: 18484
		[SerializeField]
		private List<Mesh> _staticMeshes = new List<Mesh>();

		// Token: 0x04004835 RID: 18485
		[SerializeField]
		private List<DecalMeshClass> _staticTmpMeshes = new List<DecalMeshClass>();

		// Token: 0x04004836 RID: 18486
		[SerializeField]
		private List<Transform> _staticTransforms = new List<Transform>();

		// Token: 0x04004837 RID: 18487
		public int count;

		// Token: 0x04004838 RID: 18488
		private static List<SkinnedMeshRenderer> _skinnedMeshRenderers = new List<SkinnedMeshRenderer>();

		// Token: 0x04004839 RID: 18489
		private static List<BoneWeight[]> _skinnedMeshBoneWeights = new List<BoneWeight[]>();

		// Token: 0x0400483A RID: 18490
		private static List<Transform> _skinnedMeshTransforms = new List<Transform>();

		// Token: 0x0400483B RID: 18491
		[SerializeField]
		private float _offset = 0.05f;

		// Token: 0x0400483C RID: 18492
		[SerializeField]
		private string[] _ignoreProjectorTags;

		// Token: 0x0400483D RID: 18493
		[SerializeField]
		private LayerMask _ingoreDecalsLayers = 0;

		// Token: 0x0400483E RID: 18494
		[SerializeField]
		private int _maxDecalsOnSkinMesh = 3;

		// Token: 0x0400483F RID: 18495
		private const string IgnoreProjectorTag = "DecalIgnore";

		// Token: 0x04004840 RID: 18496
		private static DecalMeshClass _terrainMesh;

		// Token: 0x04004841 RID: 18497
		private const int _maxUniqueDecalQueueCapasity = 20;

		// Token: 0x04004842 RID: 18498
		private static GameObject _decalsParent;

		// Token: 0x04004843 RID: 18499
		[SerializeField]
		private int MaxMeshVerticies = 60000;

		// Token: 0x04004844 RID: 18500
		[SerializeField]
		private bool _includeTerrain = true;

		// Token: 0x04004845 RID: 18501
		private static Dictionary<Material, List<MeshFilter>> _bakedMeshes = new Dictionary<Material, List<MeshFilter>>();

		// Token: 0x04004846 RID: 18502
		private static Dictionary<Material, MeshFilter> _bakedReusableMeshes = new Dictionary<Material, MeshFilter>();

		// Token: 0x04004847 RID: 18503
		private static Dictionary<MeshFilter, List<ProjectorHelperClass>> _reusableMeshesProjectors = new Dictionary<MeshFilter, List<ProjectorHelperClass>>();

		// Token: 0x04004848 RID: 18504
		private static Dictionary<DecalProjector, ProjectorHelperClass> _projectors = new Dictionary<DecalProjector, ProjectorHelperClass>();

		// Token: 0x04004849 RID: 18505
		private static Dictionary<DecalProjector, GameObject> _uniqueMeshes = new Dictionary<DecalProjector, GameObject>();

		// Token: 0x0400484A RID: 18506
		private static Queue<GameObject> _uniqueMeshObjects = new Queue<GameObject>(20);

		// Token: 0x0400484B RID: 18507
		private static Dictionary<SkinnedMeshRenderer, List<SkinnedMeshRenderer>> _skinnedDecals = new Dictionary<SkinnedMeshRenderer, List<SkinnedMeshRenderer>>();

		// Token: 0x0400484C RID: 18508
		private static int _currentIndex = 1;

		// Token: 0x0400484D RID: 18509
		public Action<List<Mesh>> OnAssetsReadyToSave;

		// Token: 0x0400484E RID: 18510
		public static Action CallProjectors;

		// Token: 0x04004850 RID: 18512
		private List<Mesh> _skinnedMeshes = new List<Mesh>();

		// Token: 0x02002617 RID: 9751
		public enum BakeResult
		{
			// Token: 0x0400DF5C RID: 57180
			Unsuccess,
			// Token: 0x0400DF5D RID: 57181
			BakedToSkinnedMesh,
			// Token: 0x0400DF5E RID: 57182
			BakedToMesh
		}

		// Token: 0x02002618 RID: 9752
		[Serializable]
		public class SingleDecal
		{
			// Token: 0x060118AB RID: 71851 RVA: 0x0023685F File Offset: 0x00234A5F
			public Vector3 GetScale()
			{
				if (!this.UseRandomScale)
				{
					return this.MaxScale;
				}
				return Vector3.Lerp(this.MinScale, this.MaxScale, UnityEngine.Random.Range(0f, 1f));
			}

			// Token: 0x060118AC RID: 71852 RVA: 0x00667428 File Offset: 0x00665628
			public Vector2[] GetUv()
			{
				if (this.TileSheetRows == 1 && this.TileSheetColumns == 1)
				{
					return new Vector2[]
					{
						new Vector2(0f, 0f),
						new Vector2(0f, 1f),
						new Vector2(1f, 1f),
						new Vector2(1f, 0f)
					};
				}
				if (!this.IsPrecalculated)
				{
					this.method_0();
				}
				int num = UnityEngine.Random.Range(0, this.TileSheetColumns * this.TileSheetRows);
				return this.UvSet[num];
			}

			// Token: 0x060118AD RID: 71853 RVA: 0x006674D0 File Offset: 0x006656D0
			public void method_0()
			{
				int num = this.TileSheetRows * this.TileSheetColumns;
				this.UvSet = new Vector2[num][];
				float num2 = 1f / (float)this.TileSheetRows;
				float num3 = 1f / (float)this.TileSheetColumns;
				int i = 0;
				int num4 = 0;
				int num5 = 0;
				while (i < num)
				{
					float x = num2 * (float)num4;
					float x2 = num2 * (float)(num4 + 1);
					float y = num3 * (float)num5;
					float y2 = num3 * (float)(num5 + 1);
					this.UvSet[i] = new Vector2[4];
					this.UvSet[i][0] = new Vector2(x, y);
					this.UvSet[i][1] = new Vector2(x, y2);
					this.UvSet[i][2] = new Vector2(x2, y2);
					this.UvSet[i][3] = new Vector2(x2, y);
					num4++;
					if (num4 >= this.TileSheetRows)
					{
						num5++;
						num4 = 0;
					}
					i++;
				}
				this.IsPrecalculated = true;
			}

			// Token: 0x0400DF5F RID: 57183
			public Material DecalMaterial;

			// Token: 0x0400DF60 RID: 57184
			public int TileSheetRows = 1;

			// Token: 0x0400DF61 RID: 57185
			public int TileSheetColumns = 1;

			// Token: 0x0400DF62 RID: 57186
			public bool UseRandomScale = true;

			// Token: 0x0400DF63 RID: 57187
			public Vector3 MaxScale = new Vector3(0.5f, 0.2f, 0.5f);

			// Token: 0x0400DF64 RID: 57188
			public Vector3 MinScale = new Vector3(0.2f, 0.2f, 0.2f);

			// Token: 0x0400DF65 RID: 57189
			public bool CanRotate = true;

			// Token: 0x0400DF66 RID: 57190
			public MaterialType TypeOfMaterial;

			// Token: 0x0400DF67 RID: 57191
			[NonSerialized]
			public bool IsPrecalculated;

			// Token: 0x0400DF68 RID: 57192
			[NonSerialized]
			public Vector2[][] UvSet;
		}
	}
}
