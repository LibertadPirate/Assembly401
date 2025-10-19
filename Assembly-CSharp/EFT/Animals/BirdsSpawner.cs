using System;
using System.Collections;
using BezierSplineTools;
using UnityEngine;

namespace EFT.Animals
{
	// Token: 0x020020F7 RID: 8439
	public class BirdsSpawner : MonoBehaviour
	{
		// Token: 0x060107F5 RID: 67573 RVA: 0x0022B9E6 File Offset: 0x00229BE6
		public void Awake()
		{
			this.Spawn();
		}

		// Token: 0x060107F6 RID: 67574 RVA: 0x0022B9EE File Offset: 0x00229BEE
		public void Spawn()
		{
			if (this._count > 0)
			{
				this.Spawn(this._count);
			}
		}

		// Token: 0x060107F7 RID: 67575 RVA: 0x0022BA05 File Offset: 0x00229C05
		public void Spawn(int count)
		{
			if (this._paths.Length != 0 && this._birdsPrefabs.Length != 0)
			{
				base.StartCoroutine(this.method_0(count));
				return;
			}
			Debug.LogError("bad initialization data in BirdsSpawner");
		}

		// Token: 0x060107F8 RID: 67576 RVA: 0x0022BA32 File Offset: 0x00229C32
		public IEnumerator method_0(int count)
		{
			int i = 0;
			while (i < count)
			{
				foreach (BezierSpline spline in this._paths)
				{
					Bird component = UnityEngine.Object.Instantiate<GameObject>(this._birdsPrefabs[UnityEngine.Random.Range(0, this._birdsPrefabs.Length)]).GetComponent<Bird>();
					component.gameObject.transform.SetParent(base.transform, false);
					component.gameObject.AddComponent<BirdCurveBrain>().Init(spline);
					int num = i;
					i = num + 1;
					if (i >= count)
					{
						yield break;
					}
				}
				yield return new WaitForSeconds(this._spawnDelay);
			}
			yield break;
		}

		// Token: 0x0400CB3A RID: 52026
		[SerializeField]
		private BezierSpline[] _paths;

		// Token: 0x0400CB3B RID: 52027
		[SerializeField]
		private GameObject[] _birdsPrefabs;

		// Token: 0x0400CB3C RID: 52028
		[SerializeField]
		private int _count;

		// Token: 0x0400CB3D RID: 52029
		[SerializeField]
		private float _spawnDelay = 5f;
	}
}
