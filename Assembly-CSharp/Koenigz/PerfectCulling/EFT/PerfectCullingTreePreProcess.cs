using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Impostors;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C04 RID: 3076
	public class PerfectCullingTreePreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x06005F38 RID: 24376 RVA: 0x003FC4DC File Offset: 0x003FA6DC
		public override PerfectCullingBakeGroup[] CollectBakeGroups()
		{
			this._treeGroups.Clear();
			LODGroup[] componentsInChildren = base.Group.GetComponentsInChildren<LODGroup>();
			List<PerfectCullingBakeGroup> list = new List<PerfectCullingBakeGroup>();
			int num = 0;
			foreach (LODGroup lodgroup in componentsInChildren)
			{
				List<Renderer> list2 = PerfectCullingTreePreProcess.smethod_0(lodgroup);
				list2.RemoveAll(new Predicate<Renderer>(PerfectCullingTreePreProcess.Class848.class848_0.method_0));
				list2.Sort(new Comparison<Renderer>(PerfectCullingTreePreProcess.Class848.class848_0.method_1));
				Vector3 position = lodgroup.transform.position;
				float y = list2[0].bounds.size.y;
				list.Add(new PerfectCullingBakeGroup
				{
					groupType = PerfectCullingBakeGroup.GroupType.Other,
					renderers = list2.ToArray(),
					lightBakePosition = position,
					lightBakeSize = y
				});
				num++;
				if (this.m_MaxCount > 0 && num == this.m_MaxCount)
				{
					break;
				}
			}
			if (this.m_MergeRadius > 0f)
			{
				HashSet<PerfectCullingBakeGroup> hashSet = new HashSet<PerfectCullingBakeGroup>();
				foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in list)
				{
					if (!hashSet.Contains(perfectCullingBakeGroup))
					{
						PerfectCullingTreePreProcess.TreeGroup treeGroup = new PerfectCullingTreePreProcess.TreeGroup();
						treeGroup.AddTree(perfectCullingBakeGroup);
						hashSet.Add(perfectCullingBakeGroup);
						foreach (PerfectCullingBakeGroup perfectCullingBakeGroup2 in list)
						{
							if (perfectCullingBakeGroup2 != perfectCullingBakeGroup && !hashSet.Contains(perfectCullingBakeGroup2) && (perfectCullingBakeGroup2.lightBakePosition - perfectCullingBakeGroup.lightBakePosition).sqrMagnitude <= this.m_MergeRadius * this.m_MergeRadius)
							{
								hashSet.Add(perfectCullingBakeGroup2);
								treeGroup.AddTree(perfectCullingBakeGroup2);
							}
						}
						this._treeGroups.Add(treeGroup);
					}
				}
				list.Clear();
				foreach (PerfectCullingTreePreProcess.TreeGroup treeGroup2 in this._treeGroups)
				{
					List<Renderer> list3 = new List<Renderer>();
					foreach (PerfectCullingBakeGroup perfectCullingBakeGroup3 in treeGroup2.TreeBakeGroups)
					{
						list3.AddRange(perfectCullingBakeGroup3.renderers);
					}
					list.Add(new PerfectCullingBakeGroup
					{
						renderers = list3.ToArray(),
						groupType = PerfectCullingBakeGroup.GroupType.Other
					});
				}
			}
			return list.ToArray();
		}

		// Token: 0x06005F39 RID: 24377 RVA: 0x003FC7B4 File Offset: 0x003FA9B4
		public static List<Renderer> smethod_0(LODGroup lodGroup)
		{
			List<Renderer> list = new List<Renderer>();
			LOD[] lods = lodGroup.GetLODs();
			for (int i = 0; i < lods.Length; i++)
			{
				Renderer[] renderers = lods[i].renderers;
				if (renderers != null)
				{
					foreach (Renderer renderer in renderers)
					{
						AmplifyImpostorsArrayElement amplifyImpostorsArrayElement;
						if (renderer.gameObject.TryGetComponent<AmplifyImpostorsArrayElement>(out amplifyImpostorsArrayElement))
						{
							if (renderer.enabled)
							{
								renderer.enabled = false;
								string str = string.Join("/", renderer.gameObject.GetComponentsInParent<Transform>().Select(new Func<Transform, string>(PerfectCullingTreePreProcess.Class848.class848_0.method_2)).Reverse<string>().ToArray<string>());
								Debug.LogError("impostor renderer enabled: " + str, renderer.gameObject);
							}
						}
						else
						{
							list.Add(renderer);
						}
					}
				}
			}
			return list;
		}

		// Token: 0x06005F3A RID: 24378 RVA: 0x003FC8A0 File Offset: 0x003FAAA0
		public override PerfectCullingBakeGroup[] PrebakeTransform(BakeBatch batch, ICollection<GameObject> tempObjects, out GClass1221.Mode writeMode)
		{
			writeMode = GClass1221.Mode.Overwrite;
			int num = 0;
			if (this.m_MergeRadius > 0f)
			{
				List<PerfectCullingBakeGroup> list = new List<PerfectCullingBakeGroup>();
				foreach (PerfectCullingTreePreProcess.TreeGroup treeGroup in this._treeGroups)
				{
					List<Renderer> list2 = new List<Renderer>();
					foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in treeGroup.TreeBakeGroups)
					{
						ValueTuple<MeshRenderer[], GameObject> valueTuple = GClass1241.Create(perfectCullingBakeGroup.lightBakeSize, this.m_CenterSize, this.m_BranchLength, this.m_BranchSize, 5);
						valueTuple.Item2.transform.position = perfectCullingBakeGroup.lightBakePosition;
						if (tempObjects != null)
						{
							tempObjects.Add(valueTuple.Item2);
						}
						list2.AddRange(valueTuple.Item1);
					}
					list.Add(new PerfectCullingBakeGroup
					{
						renderers = list2.ToArray(),
						serializedGroupId = batch.Groups[num].serializedGroupId
					});
					num++;
				}
				return list.ToArray();
			}
			List<PerfectCullingBakeGroup> list3 = new List<PerfectCullingBakeGroup>();
			foreach (PerfectCullingBakeGroup perfectCullingBakeGroup2 in batch.Groups)
			{
				ValueTuple<MeshRenderer[], GameObject> valueTuple2 = GClass1241.Create(perfectCullingBakeGroup2.renderers[0].bounds.size.y, this.m_CenterSize, this.m_BranchLength, this.m_BranchSize, 5);
				valueTuple2.Item2.transform.position = perfectCullingBakeGroup2.lightBakePosition;
				List<PerfectCullingBakeGroup> list4 = list3;
				PerfectCullingBakeGroup perfectCullingBakeGroup3 = new PerfectCullingBakeGroup();
				perfectCullingBakeGroup3.groupType = PerfectCullingBakeGroup.GroupType.Other;
				Renderer[] item = valueTuple2.Item1;
				perfectCullingBakeGroup3.renderers = item;
				perfectCullingBakeGroup3.serializedGroupId = perfectCullingBakeGroup2.serializedGroupId;
				list4.Add(perfectCullingBakeGroup3);
				if (tempObjects != null)
				{
					tempObjects.Add(valueTuple2.Item2);
				}
				num++;
			}
			return list3.ToArray();
		}

		// Token: 0x06005F3B RID: 24379 RVA: 0x003FCAA4 File Offset: 0x003FACA4
		[ContextMenu("Generate tree proxies")]
		public void method_0()
		{
			GameObject gameObject = new GameObject();
			gameObject.name = "TreeProxies";
			List<GameObject> list = new List<GameObject>();
			GClass1221.Mode mode;
			PerfectCullingBakeGroup[] array = this.PrebakeTransform(base.Group.bakeBatches[0], list, out mode);
			foreach (GameObject gameObject2 in list)
			{
				gameObject2.transform.SetParent(gameObject.transform);
			}
			Color32[] colors = PerfectCullingResourcesLocator.Instance.ColorTable.Colors;
			int num = 0;
			foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in array)
			{
				MaterialPropertyBlock materialPropertyBlock = new MaterialPropertyBlock();
				materialPropertyBlock.SetColor("_Color", colors[num]);
				Renderer[] renderers = perfectCullingBakeGroup.renderers;
				for (int j = 0; j < renderers.Length; j++)
				{
					renderers[j].SetPropertyBlock(materialPropertyBlock);
				}
				num++;
			}
		}

		// Token: 0x04005406 RID: 21510
		[SerializeField]
		private float m_BranchLength;

		// Token: 0x04005407 RID: 21511
		[SerializeField]
		private float m_BranchSize;

		// Token: 0x04005408 RID: 21512
		[SerializeField]
		private float m_CenterSize;

		// Token: 0x04005409 RID: 21513
		[SerializeField]
		private float m_MergeRadius = 15f;

		// Token: 0x0400540A RID: 21514
		[SerializeField]
		private int m_MaxCount;

		// Token: 0x0400540B RID: 21515
		[HideInInspector]
		[SerializeField]
		private List<PerfectCullingTreePreProcess.TreeGroup> _treeGroups = new List<PerfectCullingTreePreProcess.TreeGroup>();

		// Token: 0x02002702 RID: 9986
		[Serializable]
		public class TreeGroup
		{
			// Token: 0x06011B1C RID: 72476 RVA: 0x002382D6 File Offset: 0x002364D6
			public void AddTree(PerfectCullingBakeGroup tree)
			{
				this.TreeBakeGroups.Add(tree);
			}

			// Token: 0x0400E2C9 RID: 58057
			public List<PerfectCullingBakeGroup> TreeBakeGroups = new List<PerfectCullingBakeGroup>();
		}

		// Token: 0x02002703 RID: 9987
		[CompilerGenerated]
		[Serializable]
		public class Class848
		{
			// Token: 0x06011B20 RID: 72480 RVA: 0x0023830B File Offset: 0x0023650B
			public bool method_0(Renderer x)
			{
				return x == null || !(x is MeshRenderer) || !x.enabled || !x.gameObject.activeInHierarchy;
			}

			// Token: 0x06011B21 RID: 72481 RVA: 0x0066DD9C File Offset: 0x0066BF9C
			public int method_1(Renderer x, Renderer y)
			{
				if (x.bounds.size.y >= y.bounds.size.y)
				{
					return -1;
				}
				return 1;
			}

			// Token: 0x06011B22 RID: 72482 RVA: 0x00238336 File Offset: 0x00236536
			public string method_2(Transform t)
			{
				return t.name;
			}

			// Token: 0x0400E2CA RID: 58058
			public static readonly PerfectCullingTreePreProcess.Class848 class848_0 = new PerfectCullingTreePreProcess.Class848();

			// Token: 0x0400E2CB RID: 58059
			public static Predicate<Renderer> predicate_0;

			// Token: 0x0400E2CC RID: 58060
			public static Comparison<Renderer> comparison_0;

			// Token: 0x0400E2CD RID: 58061
			public static Func<Transform, string> func_0;
		}
	}
}
