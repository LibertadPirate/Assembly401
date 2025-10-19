using System;
using Koenigz.PerfectCulling;
using UnityEngine;

// Token: 0x02000C03 RID: 3075
public abstract class GClass1241
{
	// Token: 0x06005F34 RID: 24372 RVA: 0x003FC2A0 File Offset: 0x003FA4A0
	public static ValueTuple<MeshRenderer[], GameObject> Create(float height, float centerSize, float branchLength, float branchSize, int numBranches)
	{
		GameObject gameObject = new GameObject();
		gameObject.name = "TreeProxy";
		Vector3 vector = new Vector3(0f, height, 0f);
		GameObject gameObject2 = GClass1241.smethod_1(height, centerSize, true, true);
		gameObject2.transform.Translate(vector * 0.5f, Space.Self);
		gameObject2.transform.SetParent(gameObject.transform);
		for (int i = 0; i < numBranches; i++)
		{
			GClass1241.smethod_0(gameObject.transform, branchLength, branchSize, vector);
			vector += -Vector3.up * branchSize * 3f;
		}
		return new ValueTuple<MeshRenderer[], GameObject>(gameObject.GetComponentsInChildren<MeshRenderer>(), gameObject);
	}

	// Token: 0x06005F35 RID: 24373 RVA: 0x003FC348 File Offset: 0x003FA548
	public static void smethod_0(Transform root, float len, float size, Vector3 localPosition)
	{
		GameObject gameObject = GClass1241.smethod_1(len, size, false, true);
		gameObject.transform.position = localPosition;
		gameObject.transform.up = Vector3.forward;
		GameObject gameObject2 = GClass1241.smethod_1(len, size, true, false);
		gameObject2.transform.position = localPosition;
		gameObject2.transform.up = Vector3.right;
		gameObject.transform.SetParent(root, true);
		gameObject2.transform.SetParent(root, true);
	}

	// Token: 0x06005F36 RID: 24374 RVA: 0x003FC3BC File Offset: 0x003FA5BC
	public static GameObject smethod_1(float height, float size, bool first = true, bool second = true)
	{
		GameObject gameObject = new GameObject();
		gameObject.transform.position = Vector3.zero;
		gameObject.transform.rotation = Quaternion.identity;
		if (first)
		{
			GameObject gameObject2 = GClass1241.smethod_2();
			gameObject2.transform.localScale = new Vector3(size, height, 1f);
			gameObject2.transform.SetParent(gameObject.transform, true);
		}
		if (second)
		{
			GameObject gameObject3 = GClass1241.smethod_2();
			gameObject3.transform.localScale = new Vector3(size, height, 1f);
			gameObject3.transform.Rotate(Vector3.up, 90f, Space.Self);
			gameObject3.transform.SetParent(gameObject.transform, true);
		}
		return gameObject;
	}

	// Token: 0x06005F37 RID: 24375 RVA: 0x003FC468 File Offset: 0x003FA668
	public static GameObject smethod_2()
	{
		GameObject gameObject = new GameObject();
		GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(PerfectCullingResourcesLocator.Instance.QuadPrefab);
		GameObject gameObject3 = UnityEngine.Object.Instantiate<GameObject>(PerfectCullingResourcesLocator.Instance.QuadPrefab);
		gameObject3.transform.forward = -gameObject3.transform.forward;
		gameObject2.transform.SetParent(gameObject.transform, true);
		gameObject3.transform.SetParent(gameObject.transform, true);
		return gameObject;
	}
}
