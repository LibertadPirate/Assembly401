using System;
using UnityEngine;

namespace CW2
{
	// Token: 0x020009EB RID: 2539
	public class AdditiveMeshBaker : MonoBehaviour
	{
		// Token: 0x060052DA RID: 21210 RVA: 0x001AF45F File Offset: 0x001AD65F
		public void Awake()
		{
			this.Rigidbody = base.GetComponent<Rigidbody>();
		}

		// Token: 0x060052DB RID: 21211 RVA: 0x003D6608 File Offset: 0x003D4808
		public void FixedUpdate()
		{
			if (this.Rigidbody != null && !this.Rigidbody.isKinematic && this.Rigidbody.IsSleeping())
			{
				GClass1042.Add(base.gameObject, this.SaveCollider, this.DontDesttroyComponents);
			}
		}

		// Token: 0x04004967 RID: 18791
		public bool SaveCollider;

		// Token: 0x04004968 RID: 18792
		public bool DontDesttroyComponents = true;

		// Token: 0x04004969 RID: 18793
		[HideInInspector]
		public Rigidbody Rigidbody;
	}
}
