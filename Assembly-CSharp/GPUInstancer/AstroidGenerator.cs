using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C31 RID: 3121
	public class AstroidGenerator : MonoBehaviour
	{
		// Token: 0x060060A6 RID: 24742 RVA: 0x00402BF4 File Offset: 0x00400DF4
		public void Awake()
		{
			this.int_0 = 0;
			this.vector3_0 = this.centerTransform.position;
			this.vector3_1 = Vector3.zero;
			this.quaternion_0 = Quaternion.identity;
			this.vector3_2 = Vector3.zero;
			this.vector3_3 = Vector3.one;
			this.float_0 = 1f;
			this.gameObject_0 = new GameObject("Asteroids");
			this.gameObject_0.transform.position = this.vector3_0;
			this.gameObject_0.transform.parent = base.gameObject.transform;
			this.int_1 = ((this.count < 5000) ? 1 : (this.count / 2500));
			int num = (this.count % this.int_1 > 0) ? (this.int_1 - 1) : this.int_1;
			this.list_0.Clear();
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < Mathf.FloorToInt((float)this.count / (float)this.int_1); j++)
				{
					this.list_0.Add(this.method_1(this.vector3_0, i));
				}
			}
			if (num != this.int_1)
			{
				for (int k = 0; k < this.count - Mathf.FloorToInt((float)this.count / (float)this.int_1) * num; k++)
				{
					this.list_0.Add(this.method_1(this.vector3_0, this.int_1));
				}
			}
			Debug.Log("Instantiated " + this.int_0.ToString() + " objects.");
		}

		// Token: 0x060060A7 RID: 24743 RVA: 0x00402D90 File Offset: 0x00400F90
		public void Start()
		{
			if (this.prefabManager != null && this.prefabManager.gameObject.activeSelf && this.prefabManager.enabled)
			{
				GClass1257.RegisterPrefabInstanceList(this.prefabManager, this.list_0);
				GClass1257.InitializeGPUInstancer(this.prefabManager, true);
			}
		}

		// Token: 0x060060A8 RID: 24744 RVA: 0x00402DE8 File Offset: 0x00400FE8
		public void method_0(Vector3 center, int column, float radius)
		{
			float num = UnityEngine.Random.value * 360f;
			this.vector3_1.x = center.x + radius * Mathf.Sin(num * 0.017453292f);
			this.vector3_1.y = center.y - (float)column * (float)this.int_2 / 2f + (float)(column * this.int_2) + UnityEngine.Random.Range(0f, 1f);
			this.vector3_1.z = center.z + radius * Mathf.Cos(num * 0.017453292f);
		}

		// Token: 0x060060A9 RID: 24745 RVA: 0x00402E80 File Offset: 0x00401080
		public GPUInstancerPrefab method_1(Vector3 center, int column)
		{
			this.method_0(center, column - Mathf.FloorToInt((float)this.int_1 / 2f), UnityEngine.Random.Range(80f, 150f));
			this.quaternion_0 = Quaternion.FromToRotation(Vector3.forward, center - this.vector3_1);
			this.gpuinstancerPrefab_0 = UnityEngine.Object.Instantiate<GPUInstancerPrefab>(this.asteroidObjects[UnityEngine.Random.Range(0, this.asteroidObjects.Count)], this.vector3_1, this.quaternion_0);
			this.gpuinstancerPrefab_0.transform.parent = this.gameObject_0.transform;
			this.vector3_2.x = UnityEngine.Random.Range(-180f, 180f);
			this.vector3_2.y = UnityEngine.Random.Range(-180f, 180f);
			this.vector3_2.z = UnityEngine.Random.Range(-180f, 180f);
			this.gpuinstancerPrefab_0.transform.localRotation = Quaternion.Euler(this.vector3_2);
			this.float_0 = UnityEngine.Random.Range(0.3f, 1.2f);
			this.vector3_3.x = this.float_0;
			this.vector3_3.y = this.float_0;
			this.vector3_3.z = this.float_0;
			this.gpuinstancerPrefab_0.transform.localScale = this.vector3_3;
			this.int_0++;
			return this.gpuinstancerPrefab_0;
		}

		// Token: 0x04005531 RID: 21809
		[Range(0f, 200000f)]
		public int count = 50000;

		// Token: 0x04005532 RID: 21810
		public List<GPUInstancerPrefab> asteroidObjects = new List<GPUInstancerPrefab>();

		// Token: 0x04005533 RID: 21811
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x04005534 RID: 21812
		public Transform centerTransform;

		// Token: 0x04005535 RID: 21813
		private List<GPUInstancerPrefab> list_0 = new List<GPUInstancerPrefab>();

		// Token: 0x04005536 RID: 21814
		private int int_0;

		// Token: 0x04005537 RID: 21815
		private Vector3 vector3_0;

		// Token: 0x04005538 RID: 21816
		private Vector3 vector3_1;

		// Token: 0x04005539 RID: 21817
		private Quaternion quaternion_0;

		// Token: 0x0400553A RID: 21818
		private Vector3 vector3_2;

		// Token: 0x0400553B RID: 21819
		private Vector3 vector3_3;

		// Token: 0x0400553C RID: 21820
		private GPUInstancerPrefab gpuinstancerPrefab_0;

		// Token: 0x0400553D RID: 21821
		private GameObject gameObject_0;

		// Token: 0x0400553E RID: 21822
		private float float_0;

		// Token: 0x0400553F RID: 21823
		private int int_1;

		// Token: 0x04005540 RID: 21824
		private int int_2 = 3;
	}
}
