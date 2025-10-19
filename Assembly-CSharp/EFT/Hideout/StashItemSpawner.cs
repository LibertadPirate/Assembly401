using System;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x020013E6 RID: 5094
	public class StashItemSpawner : MonoBehaviour
	{
		// Token: 0x0600A3E0 RID: 41952 RVA: 0x004ECF70 File Offset: 0x004EB170
		public void Update()
		{
			if (Time.time <= this.float_0)
			{
				return;
			}
			this.float_0 = Time.time + this.RateOfSpawn;
			Vector3 vector = new Vector3(UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f), UnityEngine.Random.Range(-1f, 1f));
			vector = base.transform.TransformPoint(vector * 0.5f);
			UnityEngine.Object.Instantiate<GameObject>(this.ObjectToSpawn, vector, base.transform.rotation);
		}

		// Token: 0x04008502 RID: 34050
		public GameObject ObjectToSpawn;

		// Token: 0x04008503 RID: 34051
		public float RateOfSpawn = 1f;

		// Token: 0x04008504 RID: 34052
		private float float_0;
	}
}
