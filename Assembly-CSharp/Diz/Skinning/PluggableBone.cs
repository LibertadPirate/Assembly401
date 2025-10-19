using System;
using System.Collections.Generic;
using UnityEngine;

namespace Diz.Skinning
{
	// Token: 0x02000E71 RID: 3697
	public class PluggableBone : MonoBehaviour
	{
		// Token: 0x0600726A RID: 29290 RVA: 0x0044FF54 File Offset: 0x0044E154
		public void Plug(Skeleton skeleton, Vector3 localPosition, Vector3 localRotation)
		{
			Dictionary<string, Transform> bones = skeleton.Bones;
			if (!bones.ContainsKey(this.BonePath))
			{
				throw new Exception("no bone with name " + this.BonePath + " found in " + ((skeleton != null) ? skeleton.ToString() : null));
			}
			base.transform.SetParent(bones[this.BonePath], false);
			base.transform.localPosition = localPosition;
			base.transform.localRotation = Quaternion.Euler(localRotation);
		}

		// Token: 0x0600726B RID: 29291 RVA: 0x001C4C78 File Offset: 0x001C2E78
		public void Unplug()
		{
			base.transform.SetParent(null, false);
		}

		// Token: 0x0400635D RID: 25437
		[SerializeField]
		public string BonePath;
	}
}
