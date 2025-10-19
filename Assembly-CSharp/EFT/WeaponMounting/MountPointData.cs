using System;
using UnityEngine;

namespace EFT.WeaponMounting
{
	// Token: 0x020015DF RID: 5599
	public class MountPointData
	{
		// Token: 0x17001B61 RID: 7009
		// (get) Token: 0x0600B163 RID: 45411 RVA: 0x001EDD84 File Offset: 0x001EBF84
		public EMountSideDirection MountSideDirection { get; }

		// Token: 0x17001B62 RID: 7010
		// (get) Token: 0x0600B164 RID: 45412 RVA: 0x001EDD8C File Offset: 0x001EBF8C
		public Vector3 MountPoint { get; }

		// Token: 0x17001B63 RID: 7011
		// (get) Token: 0x0600B165 RID: 45413 RVA: 0x001EDD94 File Offset: 0x001EBF94
		public Vector3 MountDirection { get; }

		// Token: 0x0600B166 RID: 45414 RVA: 0x001EDD9C File Offset: 0x001EBF9C
		public MountPointData(Vector3 mountPoint, Vector3 mountDirection, EMountSideDirection mountSideDirection)
		{
			this.MountPoint = mountPoint;
			this.MountDirection = mountDirection;
			this.MountSideDirection = mountSideDirection;
		}
	}
}
