using System;
using CW2;
using UnityEngine;

// Token: 0x02000968 RID: 2408
public class GarbageEmitter : MonoBehaviour
{
	// Token: 0x06004EA0 RID: 20128 RVA: 0x003BF284 File Offset: 0x003BD484
	public void Update()
	{
		if (Input.GetMouseButton(0) && this.float_0 < Time.time)
		{
			this.float_0 = Time.time + this.Delay;
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			GameObject prefab = this.Garbage[UnityEngine.Random.Range(0, this.Garbage.Length)];
			this.method_0(prefab, ray.origin, ray.direction * this.Speed);
		}
	}

	// Token: 0x06004EA1 RID: 20129 RVA: 0x003BF300 File Offset: 0x003BD500
	public void method_0(GameObject prefab, Vector3 position, Vector3 direction)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, position, UnityEngine.Random.rotation);
		gameObject.transform.SetParent(base.transform, true);
		if (gameObject.GetComponent<Collider>() == null)
		{
			gameObject.AddComponent<MeshCollider>().convex = true;
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.velocity = direction;
		rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		AdditiveMeshBaker additiveMeshBaker = gameObject.AddComponent<AdditiveMeshBaker>();
		additiveMeshBaker.SaveCollider = true;
		additiveMeshBaker.DontDesttroyComponents = false;
	}

	// Token: 0x040045D2 RID: 17874
	public GameObject[] Garbage;

	// Token: 0x040045D3 RID: 17875
	public float Speed = 1f;

	// Token: 0x040045D4 RID: 17876
	public float Delay = 0.1f;

	// Token: 0x040045D5 RID: 17877
	public bool SaveCollider = true;

	// Token: 0x040045D6 RID: 17878
	public bool DontDesttroyComponents;

	// Token: 0x040045D7 RID: 17879
	private float float_0;
}
