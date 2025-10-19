using System;
using UnityEngine;

namespace Koenigz.PerfectCulling
{
	// Token: 0x02000BD1 RID: 3025
	public class PerfectCullingExcludeVolume : MonoBehaviour, GClass879.GInterface33
	{
		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x06005E46 RID: 24134 RVA: 0x001B6FF2 File Offset: 0x001B51F2
		// (set) Token: 0x06005E47 RID: 24135 RVA: 0x003F88F0 File Offset: 0x003F6AF0
		public Bounds volumeExcludeBounds
		{
			get
			{
				return new Bounds(base.transform.position, this.volumeSize);
			}
			set
			{
				base.transform.position = value.center;
				this.volumeSize = new Vector3(Mathf.Max(1f, value.size.x), Mathf.Max(1f, value.size.y), Mathf.Max(1f, value.size.z));
			}
		}

		// Token: 0x06005E48 RID: 24136 RVA: 0x003F895C File Offset: 0x003F6B5C
		public bool IsPositionActive(PerfectCullingBakingBehaviour bakingBehaviour, Vector3 pos)
		{
			if (this.restrictToBehaviours.Length != 0 && Array.IndexOf<PerfectCullingBakingBehaviour>(this.restrictToBehaviours, bakingBehaviour) < 0)
			{
				return false;
			}
			Matrix4x4 inverse = Matrix4x4.TRS(base.transform.position, base.transform.rotation, this.volumeExcludeBounds.size).inverse;
			return PerfectCullingExcludeVolume.bounds_0.Contains(inverse.MultiplyPoint3x4(pos));
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x06005E49 RID: 24137 RVA: 0x003F89CC File Offset: 0x003F6BCC
		// (set) Token: 0x06005E4A RID: 24138 RVA: 0x001B700A File Offset: 0x001B520A
		public Vector3 HandleSized
		{
			get
			{
				return this.volumeExcludeBounds.size;
			}
			set
			{
				this.volumeExcludeBounds = new Bounds(base.transform.position, value);
			}
		}

		// Token: 0x0400535E RID: 21342
		private static readonly Bounds bounds_0 = new Bounds(Vector3.zero, Vector3.one);

		// Token: 0x0400535F RID: 21343
		[SerializeField]
		public Vector3 volumeSize = Vector3.one;

		// Token: 0x04005360 RID: 21344
		[SerializeField]
		public PerfectCullingBakingBehaviour[] restrictToBehaviours = Array.Empty<PerfectCullingBakingBehaviour>();
	}
}
