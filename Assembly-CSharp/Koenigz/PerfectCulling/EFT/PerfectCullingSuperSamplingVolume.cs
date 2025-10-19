using System;
using System.Collections.Generic;
using UnityEngine;

namespace Koenigz.PerfectCulling.EFT
{
	// Token: 0x02000C27 RID: 3111
	public class PerfectCullingSuperSamplingVolume : MonoBehaviour, GClass879.GInterface33
	{
		// Token: 0x17000DF4 RID: 3572
		// (get) Token: 0x0600605D RID: 24669 RVA: 0x001B8452 File Offset: 0x001B6652
		public GuidReference CrossGroupReference
		{
			get
			{
				return this._crossGroupReference;
			}
		}

		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x0600605E RID: 24670 RVA: 0x001B845A File Offset: 0x001B665A
		public PerfectCullingCrossSceneGroup CrossGroup
		{
			get
			{
				GuidReference crossGroupReference = this._crossGroupReference;
				if (crossGroupReference == null)
				{
					return null;
				}
				GameObject gameObject = crossGroupReference.gameObject;
				if (gameObject == null)
				{
					return null;
				}
				return gameObject.GetComponent<PerfectCullingCrossSceneGroup>();
			}
		}

		// Token: 0x0600605F RID: 24671 RVA: 0x001B8478 File Offset: 0x001B6678
		public static PerfectCullingSuperSamplingVolume Create(PerfectCullingCrossSceneVolume volume, PerfectCullingCrossSceneGroup group, int cellSizeType)
		{
			PerfectCullingSuperSamplingVolume perfectCullingSuperSamplingVolume = new GameObject().AddComponent<PerfectCullingSuperSamplingVolume>();
			perfectCullingSuperSamplingVolume._crossGroupReference = new GuidReference(group.GetComponent<GuidComponent>());
			perfectCullingSuperSamplingVolume._cellSize = cellSizeType;
			perfectCullingSuperSamplingVolume.VolumeBakeBounds = volume.volumeBakeBounds;
			return perfectCullingSuperSamplingVolume;
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x06006060 RID: 24672 RVA: 0x001B84A8 File Offset: 0x001B66A8
		// (set) Token: 0x06006061 RID: 24673 RVA: 0x001B84B0 File Offset: 0x001B66B0
		public int CellSize
		{
			get
			{
				return this._cellSize;
			}
			set
			{
				this._cellSize = value;
			}
		}

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x06006062 RID: 24674 RVA: 0x001B84B9 File Offset: 0x001B66B9
		public Vector3 VolumeSize
		{
			get
			{
				return this._volumeSize;
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x06006063 RID: 24675 RVA: 0x001B84C1 File Offset: 0x001B66C1
		// (set) Token: 0x06006064 RID: 24676 RVA: 0x00400F7C File Offset: 0x003FF17C
		public Bounds VolumeBakeBounds
		{
			get
			{
				return new Bounds(base.transform.position, this._volumeSize);
			}
			set
			{
				base.transform.position = value.center;
				this._volumeSize = new Vector3(Mathf.Max(1f, value.size.x), Mathf.Max(1f, value.size.y), Mathf.Max(1f, value.size.z));
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x06006065 RID: 24677 RVA: 0x001B84D9 File Offset: 0x001B66D9
		public Vector3 BakeCellSize
		{
			get
			{
				return Vector3.one * PerfectCullingCrossSceneVolume.BAKE_CELL_SIZES[this._cellSize];
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x06006066 RID: 24678 RVA: 0x001B84F1 File Offset: 0x001B66F1
		public int CellCount
		{
			get
			{
				return GClass1225.CalculateNumberOfCells(this._volumeSize, this.BakeCellSize);
			}
		}

		// Token: 0x06006067 RID: 24679 RVA: 0x00400FE8 File Offset: 0x003FF1E8
		public List<Vector3> GetSamplingPositions(Space space = Space.Self)
		{
			List<Vector3> list = new List<Vector3>(this.CellCount);
			for (int i = 0; i < this.CellCount; i++)
			{
				list.Add(this.method_0(i, this.BakeCellSize, space));
			}
			return list;
		}

		// Token: 0x06006068 RID: 24680 RVA: 0x00401028 File Offset: 0x003FF228
		public Vector3 method_0(int index, Vector3 cellSize, Space space = Space.Self)
		{
			Vector3 gridSize = new Vector3(this._volumeSize.x / cellSize.x, this._volumeSize.y / cellSize.y, this._volumeSize.z / cellSize.z);
			return this.method_1(index, gridSize, cellSize, space);
		}

		// Token: 0x06006069 RID: 24681 RVA: 0x0040107C File Offset: 0x003FF27C
		public Vector3 method_1(int index, Vector3 gridSize, Vector3 cellSize, Space space = Space.Self)
		{
			Vector3 vector = gridSize * 0.5f;
			int num;
			int num2;
			int num3;
			GClass1225.UnflattenToXYZ(index, out num, out num2, out num3, gridSize);
			Vector3 vector2 = cellSize / 2f + new Vector3((float)num * cellSize.x, (float)num2 * cellSize.y, (float)num3 * cellSize.z) - new Vector3(vector.x * cellSize.x, vector.y * cellSize.y, vector.z * cellSize.z);
			if (space == Space.World)
			{
				return base.transform.position + base.transform.rotation * vector2;
			}
			return vector2;
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x0600606A RID: 24682 RVA: 0x00401130 File Offset: 0x003FF330
		// (set) Token: 0x0600606B RID: 24683 RVA: 0x001B8504 File Offset: 0x001B6704
		public Vector3 HandleSized
		{
			get
			{
				return this.VolumeBakeBounds.size;
			}
			set
			{
				this.VolumeBakeBounds = new Bounds(base.transform.position, value);
			}
		}

		// Token: 0x0600606C RID: 24684 RVA: 0x0040114C File Offset: 0x003FF34C
		public void FixVolumeSize()
		{
			Bounds volumeBakeBounds = this.VolumeBakeBounds;
			volumeBakeBounds.size = GClass1228.Snap(volumeBakeBounds.size, PerfectCullingCrossSceneVolume.BAKE_CELL_SIZES[this._cellSize]);
			this.VolumeBakeBounds = volumeBakeBounds;
		}

		// Token: 0x040054B7 RID: 21687
		public static readonly Color GIZMO_VOLUME_COLOR = new Color(0f, 0f, 1f, 0.25f);

		// Token: 0x040054B8 RID: 21688
		[SerializeField]
		private GuidReference _crossGroupReference;

		// Token: 0x040054B9 RID: 21689
		[SerializeField]
		private int _cellSize = 1;

		// Token: 0x040054BA RID: 21690
		[SerializeField]
		private Vector3 _volumeSize = new Vector3(5f, 5f, 5f);
	}
}
