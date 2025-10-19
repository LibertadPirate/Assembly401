using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D12 RID: 7442
	public class BetterPropagationGroups : MonoBehaviour
	{
		// Token: 0x0600E3FB RID: 58363 RVA: 0x005A2C4C File Offset: 0x005A0E4C
		public void GetVolumes(Vector3 position, in List<BetterPropagationVolume> buffer)
		{
			this.list_0.Clear();
			buffer.Clear();
			foreach (BetterPropagationGroups.Volumes volumes in this.Groups)
			{
				if (volumes.Contains2dPoint(position))
				{
					foreach (BetterPropagationVolume betterPropagationVolume in volumes.PropagationVolumes)
					{
						if (betterPropagationVolume.Collider.ContainsPoint(position))
						{
							buffer.Add(betterPropagationVolume);
						}
					}
				}
			}
		}

		// Token: 0x0600E3FC RID: 58364 RVA: 0x005A2CC4 File Offset: 0x005A0EC4
		public List<BetterPropagationVolume> GetIsolatedVolumes(Vector3 position, List<BetterPropagationVolume> volumesBuffer)
		{
			foreach (BetterPropagationGroups.Volumes volumes in this.Groups)
			{
				if (volumes.Contains2dPoint(position))
				{
					foreach (BetterPropagationVolume betterPropagationVolume in volumes.PropagationVolumes)
					{
						if (betterPropagationVolume.IsIsolated && !volumesBuffer.Contains(betterPropagationVolume) && betterPropagationVolume.Collider.ContainsPoint(position))
						{
							volumesBuffer.Add(betterPropagationVolume);
						}
					}
				}
			}
			return volumesBuffer;
		}

		// Token: 0x0600E3FD RID: 58365 RVA: 0x005A2D40 File Offset: 0x005A0F40
		[ContextMenu("Collect volumes")]
		public void method_0()
		{
			BetterPropagationVolume[] componentsInChildren = base.gameObject.GetComponentsInChildren<BetterPropagationVolume>();
			foreach (BetterPropagationGroups.Volumes volumes in this.Groups)
			{
				volumes.PropagationVolumes = new BetterPropagationVolume[0];
				BetterPropagationVolume[] array = componentsInChildren;
				int j = 0;
				IL_1D7:
				while (j < array.Length)
				{
					BetterPropagationVolume betterPropagationVolume = array[j];
					Vector3 position = betterPropagationVolume.transform.position;
					Quaternion rotation = betterPropagationVolume.transform.rotation;
					Vector3 size = betterPropagationVolume.Collider.size;
					size.x *= betterPropagationVolume.transform.localScale.x;
					size.z *= betterPropagationVolume.transform.localScale.z;
					foreach (Vector3 position2 in new Vector3[]
					{
						position + rotation * new Vector3(size.x, 0f, size.z) / 2f,
						position + rotation * new Vector3(size.x, 0f, -size.z) / 2f,
						position + rotation * new Vector3(-size.x, 0f, size.z) / 2f,
						position + rotation * new Vector3(-size.x, 0f, -size.z) / 2f
					})
					{
						if (volumes.Contains2dPoint(position2))
						{
							volumes.PropagationVolumes = volumes.PropagationVolumes.Concat(new BetterPropagationVolume[]
							{
								betterPropagationVolume
							}).ToArray<BetterPropagationVolume>();
							IL_1D1:
							j++;
							goto IL_1D7;
						}
					}
					goto IL_1D1;
				}
				volumes.PropagationVolumes = volumes.PropagationVolumes.OrderByDescending(new Func<BetterPropagationVolume, float>(BetterPropagationGroups.Class2712.class2712_0.method_0)).ToArray<BetterPropagationVolume>();
			}
		}

		// Token: 0x0400AC25 RID: 44069
		[Header("Keep Area size: X < Z and Y < W")]
		public BetterPropagationGroups.Volumes[] Groups;

		// Token: 0x0400AC26 RID: 44070
		private List<BetterPropagationVolume> list_0 = new List<BetterPropagationVolume>(5);

		// Token: 0x02003381 RID: 13185
		[Serializable]
		public class Volumes
		{
			// Token: 0x0601488A RID: 84106 RVA: 0x006F11BC File Offset: 0x006EF3BC
			public bool Contains2dPoint(Vector3 position)
			{
				return position.x > this.Area.x && position.x < this.Area.z && position.z > this.Area.y && position.z < this.Area.w;
			}

			// Token: 0x0401130F RID: 70415
			public Vector4 Area;

			// Token: 0x04011310 RID: 70416
			public BetterPropagationVolume[] PropagationVolumes;
		}

		// Token: 0x02003382 RID: 13186
		[CompilerGenerated]
		[Serializable]
		public class Class2712
		{
			// Token: 0x0601488E RID: 84110 RVA: 0x006F1218 File Offset: 0x006EF418
			public float method_0(BetterPropagationVolume v)
			{
				return v.transform.localScale.magnitude;
			}

			// Token: 0x04011311 RID: 70417
			public static readonly BetterPropagationGroups.Class2712 class2712_0 = new BetterPropagationGroups.Class2712();

			// Token: 0x04011312 RID: 70418
			public static Func<BetterPropagationVolume, float> func_0;
		}
	}
}
