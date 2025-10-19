using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.Interactive;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C01 RID: 3073
	public class PerfectCullingDoorPreProcess : PerfectCullingCrossSceneGroupPreProcess
	{
		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06005F22 RID: 24354 RVA: 0x001B78AC File Offset: 0x001B5AAC
		public IReadOnlyCollection<GuidReference> DoorContent
		{
			get
			{
				return this._doorContent;
			}
		}

		// Token: 0x06005F23 RID: 24355 RVA: 0x001B78B4 File Offset: 0x001B5AB4
		public override PerfectCullingBakeGroup[] CollectBakeGroups()
		{
			return Array.Empty<PerfectCullingBakeGroup>();
		}

		// Token: 0x06005F24 RID: 24356 RVA: 0x001B78BB File Offset: 0x001B5ABB
		public override BakeBatch[] CreateBakeBatches(PerfectCullingBakeGroup[] inputGroups)
		{
			return Array.Empty<BakeBatch>();
		}

		// Token: 0x06005F25 RID: 24357 RVA: 0x003FBE24 File Offset: 0x003FA024
		public override BakeBatch[] GetBakeBatches()
		{
			return new BakeBatch[]
			{
				new BakeBatch
				{
					Groups = this.method_1()
				}
			};
		}

		// Token: 0x06005F26 RID: 24358 RVA: 0x003FBE50 File Offset: 0x003FA050
		public override PerfectCullingBakeGroup[] PrebakeTransform(BakeBatch batch, ICollection<GameObject> tempObjects, out GClass1221.Mode writeMode)
		{
			writeMode = GClass1221.Mode.Overwrite;
			List<PerfectCullingBakeGroup> list = new List<PerfectCullingBakeGroup>();
			int num = 0;
			foreach (PerfectCullingBakeGroup perfectCullingBakeGroup in batch.Groups)
			{
				if (perfectCullingBakeGroup.groupType == PerfectCullingBakeGroup.GroupType.Door)
				{
					MeshRenderer meshRenderer = PerfectCullingDoorPreProcess.smethod_3(PerfectCullingDoorPreProcess.smethod_0(perfectCullingBakeGroup));
					tempObjects.Add(meshRenderer.gameObject);
					list.Add(new PerfectCullingBakeGroup
					{
						groupType = PerfectCullingBakeGroup.GroupType.User,
						renderers = new Renderer[]
						{
							meshRenderer
						},
						serializedGroupId = num
					});
				}
				else if (perfectCullingBakeGroup.groupType == PerfectCullingBakeGroup.GroupType.User)
				{
					list.Add(new PerfectCullingBakeGroup
					{
						groupType = PerfectCullingBakeGroup.GroupType.User,
						renderers = perfectCullingBakeGroup.renderers,
						serializedGroupId = num
					});
				}
				num++;
			}
			return list.ToArray();
		}

		// Token: 0x06005F27 RID: 24359 RVA: 0x003FBF1C File Offset: 0x003FA11C
		public static WorldInteractiveObject smethod_0(PerfectCullingBakeGroup cullingGroup)
		{
			foreach (Renderer renderer in cullingGroup.renderers)
			{
				if (!(renderer == null))
				{
					WorldInteractiveObject componentInParent = renderer.GetComponentInParent<WorldInteractiveObject>();
					if (componentInParent != null)
					{
						return componentInParent;
					}
				}
			}
			return null;
		}

		// Token: 0x06005F28 RID: 24360 RVA: 0x001B78C2 File Offset: 0x001B5AC2
		public override void OnEndContentCollect()
		{
			this.method_0();
		}

		// Token: 0x06005F29 RID: 24361 RVA: 0x001B78CA File Offset: 0x001B5ACA
		public override PerfectCullingBakeGroup[] PrepareRuntimeContent()
		{
			return this.method_1();
		}

		// Token: 0x06005F2A RID: 24362 RVA: 0x001B78D2 File Offset: 0x001B5AD2
		public void method_0()
		{
		}

		// Token: 0x06005F2B RID: 24363 RVA: 0x003FBF60 File Offset: 0x003FA160
		public static Vector3 smethod_1(WorldInteractiveObject door)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(door.gameObject);
			gameObject.transform.position = Vector3.zero;
			gameObject.transform.rotation = Quaternion.identity;
			Vector3 size = PerfectCullingDoorPreProcess.smethod_2(gameObject.transform).size;
			UnityEngine.Object.DestroyImmediate(gameObject.gameObject);
			return size;
		}

		// Token: 0x06005F2C RID: 24364 RVA: 0x003FBFB8 File Offset: 0x003FA1B8
		public static Bounds smethod_2(Transform root)
		{
			Bounds result = default(Bounds);
			foreach (MeshRenderer meshRenderer in root.GetComponentsInChildren<MeshRenderer>())
			{
				result.Encapsulate(meshRenderer.bounds);
			}
			return result;
		}

		// Token: 0x06005F2D RID: 24365 RVA: 0x003FBFF4 File Offset: 0x003FA1F4
		public static MeshRenderer smethod_3(WorldInteractiveObject doorObj)
		{
			GameObject gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
			UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<Collider>());
			gameObject.transform.position = doorObj.transform.position;
			Vector3 vector = PerfectCullingDoorPreProcess.smethod_1(doorObj) * 0.5f;
			switch (doorObj.DoorAxis)
			{
			case WorldInteractiveObject.EDoorAxis.X:
			case WorldInteractiveObject.EDoorAxis.XNegative:
			{
				gameObject.transform.up = doorObj.transform.right;
				float num = Mathf.Max(vector.y, vector.z) * 4f;
				gameObject.transform.localScale = new Vector3(num, vector.x, num);
				break;
			}
			case WorldInteractiveObject.EDoorAxis.Y:
			case WorldInteractiveObject.EDoorAxis.YNegative:
			{
				gameObject.transform.up = doorObj.transform.up;
				float num2 = Mathf.Max(vector.x, vector.z) * 4f;
				gameObject.transform.localScale = new Vector3(num2, vector.y, num2);
				break;
			}
			case WorldInteractiveObject.EDoorAxis.Z:
			case WorldInteractiveObject.EDoorAxis.ZNegative:
			{
				gameObject.transform.up = doorObj.transform.forward;
				float num3 = Mathf.Max(vector.x, vector.y) * 4f;
				gameObject.transform.localScale = new Vector3(num3, vector.z, num3);
				break;
			}
			}
			MeshRenderer component = gameObject.GetComponent<MeshRenderer>();
			component.sharedMaterial = PerfectCullingResourcesLocator.Instance.ProxyLightMaterial;
			return component;
		}

		// Token: 0x06005F2E RID: 24366 RVA: 0x001B78D4 File Offset: 0x001B5AD4
		public override int GetBakeHash()
		{
			return 48879;
		}

		// Token: 0x06005F2F RID: 24367 RVA: 0x003FC15C File Offset: 0x003FA35C
		public PerfectCullingBakeGroup[] method_1()
		{
			List<PerfectCullingCrossSceneContentDoors> list = new List<PerfectCullingCrossSceneContentDoors>();
			foreach (GuidReference guidReference in this._doorContent)
			{
				list.Add(guidReference.gameObject.GetComponent<PerfectCullingCrossSceneContentDoors>());
			}
			list.Sort(new Comparison<PerfectCullingCrossSceneContentDoors>(PerfectCullingDoorPreProcess.Class847.class847_0.method_0));
			List<PerfectCullingBakeGroup> list2 = new List<PerfectCullingBakeGroup>();
			foreach (PerfectCullingCrossSceneContentDoors perfectCullingCrossSceneContentDoors in list)
			{
				list2.AddRange(perfectCullingCrossSceneContentDoors.BakeGroups);
			}
			return list2.ToArray();
		}

		// Token: 0x06005F30 RID: 24368 RVA: 0x001B78DB File Offset: 0x001B5ADB
		public override SharedOccluder GenerateSharedOccluder()
		{
			return GClass1239.GenerateSharedOccluder(null, base.Group, this.method_1());
		}

		// Token: 0x04005405 RID: 21509
		[HideInInspector]
		[SerializeField]
		private GuidReference[] _doorContent = Array.Empty<GuidReference>();

		// Token: 0x02002701 RID: 9985
		[CompilerGenerated]
		[Serializable]
		public class Class847
		{
			// Token: 0x06011B1B RID: 72475 RVA: 0x002382C3 File Offset: 0x002364C3
			public int method_0(PerfectCullingCrossSceneContentDoors x, PerfectCullingCrossSceneContentDoors y)
			{
				if (x.ContentGroupId >= y.ContentGroupId)
				{
					return 1;
				}
				return -1;
			}

			// Token: 0x0400E2C7 RID: 58055
			public static readonly PerfectCullingDoorPreProcess.Class847 class847_0 = new PerfectCullingDoorPreProcess.Class847();

			// Token: 0x0400E2C8 RID: 58056
			public static Comparison<PerfectCullingCrossSceneContentDoors> comparison_0;
		}
	}
}
