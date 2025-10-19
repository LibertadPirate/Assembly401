using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x020006A6 RID: 1702
public abstract class TransformHelperClass
{
	// Token: 0x06003839 RID: 14393 RVA: 0x0034C940 File Offset: 0x0034AB40
	public static void Render(Transform T, Vector3 position, Quaternion rotation, int layer, Camera camera, bool fast = true)
	{
		Renderer[] componentsInChildren = T.GetComponentsInChildren<Renderer>();
		HashSet<Transform> hashSet = new HashSet<Transform>(new Transform[]
		{
			T
		});
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			Transform transform = componentsInChildren[i].transform;
			while (hashSet.Add(transform))
			{
				transform = transform.parent;
			}
		}
		if (fast)
		{
			TransformHelperClass.smethod_1(T, hashSet, position, rotation, layer, camera);
			return;
		}
		TransformHelperClass.smethod_0(T, hashSet, Matrix4x4.TRS(position, rotation, Vector3.one), layer, camera);
	}

	// Token: 0x0600383A RID: 14394 RVA: 0x0034C9B4 File Offset: 0x0034ABB4
	public static void smethod_0(Transform t, HashSet<Transform> transforms, Matrix4x4 matrix, int layer, Camera camera)
	{
		if (!transforms.Contains(t))
		{
			return;
		}
		matrix *= Matrix4x4.TRS(t.localPosition, t.localRotation, t.localScale);
		Renderer component = t.GetComponent<Renderer>();
		if (component)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = component as SkinnedMeshRenderer;
			Mesh sharedMesh;
			Material[] sharedMaterials;
			if (skinnedMeshRenderer)
			{
				sharedMesh = skinnedMeshRenderer.sharedMesh;
				sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			}
			else
			{
				sharedMesh = t.GetComponent<MeshFilter>().sharedMesh;
				sharedMaterials = component.sharedMaterials;
			}
			int subMeshCount = sharedMesh.subMeshCount;
			for (int i = 0; i < subMeshCount; i++)
			{
				Graphics.DrawMesh(sharedMesh, matrix, sharedMaterials[i], layer, camera, i);
			}
		}
		int childCount = t.childCount;
		for (int j = 0; j < childCount; j++)
		{
			TransformHelperClass.smethod_0(t.GetChild(j), transforms, matrix, layer, camera);
		}
	}

	// Token: 0x0600383B RID: 14395 RVA: 0x0034CA84 File Offset: 0x0034AC84
	public static void smethod_1(Transform t, HashSet<Transform> transforms, Vector3 position, Quaternion rotation, int layer, Camera camera)
	{
		if (!transforms.Contains(t))
		{
			return;
		}
		position += rotation * t.localPosition;
		rotation *= t.localRotation;
		Renderer component = t.GetComponent<Renderer>();
		if (component)
		{
			SkinnedMeshRenderer skinnedMeshRenderer = component as SkinnedMeshRenderer;
			Mesh sharedMesh;
			Material[] sharedMaterials;
			if (skinnedMeshRenderer)
			{
				sharedMesh = skinnedMeshRenderer.sharedMesh;
				sharedMaterials = skinnedMeshRenderer.sharedMaterials;
			}
			else
			{
				sharedMesh = t.GetComponent<MeshFilter>().sharedMesh;
				sharedMaterials = component.sharedMaterials;
			}
			int subMeshCount = sharedMesh.subMeshCount;
			for (int i = 0; i < subMeshCount; i++)
			{
				Graphics.DrawMesh(sharedMesh, position, rotation, sharedMaterials[i], layer, camera, i);
			}
		}
		int childCount = t.childCount;
		for (int j = 0; j < childCount; j++)
		{
			TransformHelperClass.smethod_1(t.GetChild(j), transforms, position, rotation, layer, camera);
		}
	}

	// Token: 0x0600383C RID: 14396 RVA: 0x0034CB5C File Offset: 0x0034AD5C
	public static Bounds GetAllBounds(GameObject itemGameObject)
	{
		Renderer[] componentsInChildren = itemGameObject.GetComponentsInChildren<Renderer>(true);
		List<Bounds> list = null;
		Renderer[] array = componentsInChildren;
		for (int i = 0; i < array.Length; i++)
		{
			Bounds bounds = array[i].bounds;
			if (!(bounds.extents == Vector3.zero))
			{
				if (list == null)
				{
					list = new List<Bounds>(componentsInChildren.Length);
				}
				list.Add(bounds);
			}
		}
		if (list != null && list.Count != 0)
		{
			for (int j = 1; j < list.Count; j++)
			{
				list[0].Encapsulate(list[j]);
			}
			return list[0];
		}
		return default(Bounds);
	}

	// Token: 0x0600383D RID: 14397 RVA: 0x0019C488 File Offset: 0x0019A688
	public static int NumParents(Transform child, Transform parent, int index = 0)
	{
		while (!(child == null) && !(child == parent))
		{
			child = child.parent;
			index = ++index;
		}
		return index;
	}

	// Token: 0x0600383E RID: 14398 RVA: 0x0034CC00 File Offset: 0x0034AE00
	public static void LocalRotateAround(this Transform t, Vector3 center, Vector3 eulerRotation)
	{
		Vector3 vector = t.parent.TransformDirection(eulerRotation);
		vector = t.InverseTransformDirection(vector);
		Quaternion quaternion = Quaternion.Euler(vector);
		Vector3 b = t.localRotation * center;
		Vector3 localPosition = t.localPosition + b + quaternion * -center;
		t.localPosition = localPosition;
		t.localRotation *= quaternion;
	}

	// Token: 0x0600383F RID: 14399 RVA: 0x0034CC70 File Offset: 0x0034AE70
	public static void RotateAround(this Transform t, Vector3 center, Vector3 eulerRotation)
	{
		Quaternion quaternion = Quaternion.Euler(t.TransformDirection(eulerRotation));
		Vector3 vector = t.position - center;
		vector = quaternion * vector;
		Quaternion rotation = t.rotation;
		t.SetPositionAndRotation(center + vector, quaternion * rotation);
	}

	// Token: 0x06003840 RID: 14400 RVA: 0x0034CCBC File Offset: 0x0034AEBC
	public static void RotateAround(this Transform t, Vector3 center, Vector3 eulerRotation, Quaternion q)
	{
		Quaternion quaternion = Quaternion.Euler(t.TransformDirection(eulerRotation));
		Vector3 vector = t.position - center;
		vector = quaternion * vector;
		Quaternion rotation = t.rotation;
		t.SetPositionAndRotation(center + vector, quaternion * rotation * q);
	}

	// Token: 0x06003841 RID: 14401 RVA: 0x0019C4B5 File Offset: 0x0019A6B5
	public static void LerpPositionAndRotation(this Transform transform, Vector3 newPos, Quaternion newRot, float t)
	{
		if (t <= 0f)
		{
			return;
		}
		transform.SetPositionAndRotation(Vector3.Lerp(transform.position, newPos, t), Quaternion.Slerp(transform.rotation, newRot, t));
	}

	// Token: 0x06003842 RID: 14402 RVA: 0x0034CD0C File Offset: 0x0034AF0C
	public static void RotateAround(this Transform t, Vector3 center, Quaternion rot)
	{
		Vector3 vector = t.position - center;
		vector = rot * vector;
		t.position = center + vector;
		Quaternion rotation = t.rotation;
		t.rotation *= Quaternion.Inverse(rotation) * rot * rotation;
	}

	// Token: 0x06003843 RID: 14403 RVA: 0x0034CD68 File Offset: 0x0034AF68
	public static void LookAtAround(this Transform t, Vector3 center, Quaternion rot)
	{
		Vector3 point = -t.InverseTransformPoint(center);
		t.position = center + rot * point;
		t.rotation = rot;
	}

	// Token: 0x06003844 RID: 14404 RVA: 0x0019C4E0 File Offset: 0x0019A6E0
	public static Vector3 GetPosition(Matrix4x4 m)
	{
		return m.MultiplyPoint(Vector3.zero);
	}

	// Token: 0x06003845 RID: 14405 RVA: 0x0034CD9C File Offset: 0x0034AF9C
	public static float Random(this Vector2 v, bool randomizeSign = false)
	{
		if (!randomizeSign)
		{
			return UnityEngine.Random.Range(v.x, v.y);
		}
		return UnityEngine.Random.Range(v.x, v.y) * (float)((UnityEngine.Random.Range(0f, 1f) > 0.5f) ? -1 : 1);
	}

	// Token: 0x06003846 RID: 14406 RVA: 0x0034CDEC File Offset: 0x0034AFEC
	public static int Random(this Vector2Int v, bool randomizeSign = false)
	{
		if (!randomizeSign)
		{
			return UnityEngine.Random.Range(v.x, v.y);
		}
		return UnityEngine.Random.Range(v.x, v.y) * ((UnityEngine.Random.Range(0f, 1f) > 0.5f) ? -1 : 1);
	}

	// Token: 0x06003847 RID: 14407 RVA: 0x0019C4EE File Offset: 0x0019A6EE
	public static float RandomInt(this Vector2 v, bool randomizeSign = false)
	{
		return (float)Mathf.FloorToInt(v.Random(randomizeSign));
	}

	// Token: 0x06003848 RID: 14408 RVA: 0x0019C4FD File Offset: 0x0019A6FD
	public static Quaternion GetRotation(Matrix4x4 m)
	{
		return Quaternion.LookRotation(m.MultiplyVector(Vector3.forward), m.MultiplyVector(Vector3.up));
	}

	// Token: 0x06003849 RID: 14409 RVA: 0x0034CE40 File Offset: 0x0034B040
	public static void GetPosRotRelativeToParent(Transform parent, Transform child, out Vector3 position, out Quaternion rotation)
	{
		Matrix4x4 matrixRelativeToParent = TransformHelperClass.GetMatrixRelativeToParent(parent, child);
		if (matrixRelativeToParent == Matrix4x4.zero)
		{
			position = Vector3.zero;
			rotation = Quaternion.identity;
			return;
		}
		rotation = TransformHelperClass.GetRotation(matrixRelativeToParent);
		position = TransformHelperClass.GetPosition(matrixRelativeToParent);
	}

	// Token: 0x0600384A RID: 14410 RVA: 0x0034CE94 File Offset: 0x0034B094
	public static Vector3 GetPositionRelativeToParent(Transform parent, Transform child)
	{
		Vector3 result;
		Quaternion quaternion;
		TransformHelperClass.GetPosRotRelativeToParent(parent, child, out result, out quaternion);
		return result;
	}

	// Token: 0x0600384B RID: 14411 RVA: 0x0034CEB0 File Offset: 0x0034B0B0
	public static Quaternion GetRotationRelativeToParent(Transform parent, Transform child)
	{
		Vector3 vector;
		Quaternion result;
		TransformHelperClass.GetPosRotRelativeToParent(parent, child, out vector, out result);
		return result;
	}

	// Token: 0x0600384C RID: 14412 RVA: 0x0034CECC File Offset: 0x0034B0CC
	public static Matrix4x4 GetMatrixRelativeToTransform(Transform parent, Transform my, Transform another)
	{
		Matrix4x4 matrixRelativeToParent = TransformHelperClass.GetMatrixRelativeToParent(parent, another);
		return Matrix4x4.Inverse(TransformHelperClass.GetMatrixRelativeToParent(parent, my)) * matrixRelativeToParent;
	}

	// Token: 0x0600384D RID: 14413 RVA: 0x0034CEF4 File Offset: 0x0034B0F4
	public static Matrix4x4 GetMatrixRelativeToParent(Transform parent, Transform child)
	{
		Matrix4x4 matrix4x = Matrix4x4.TRS(child.localPosition, child.localRotation, child.localScale);
		for (int i = 0; i < 100; i++)
		{
			if (child.parent == null)
			{
				return Matrix4x4.zero;
			}
			child = child.parent;
			if (child == parent)
			{
				return matrix4x;
			}
			matrix4x = Matrix4x4.TRS(child.localPosition, child.localRotation, child.localScale) * matrix4x;
		}
		return Matrix4x4.zero;
	}

	// Token: 0x0600384E RID: 14414 RVA: 0x0034CF74 File Offset: 0x0034B174
	public static Quaternion LocalIdenity(Transform parent, Transform child)
	{
		Quaternion quaternion = Quaternion.identity;
		Transform transform = child;
		for (;;)
		{
			transform = transform.parent;
			if (transform == null)
			{
				break;
			}
			quaternion *= Quaternion.Inverse(transform.localRotation);
			if (!(transform != parent))
			{
				return quaternion;
			}
		}
		Debug.LogError(((child != null) ? child.ToString() : null) + " is not a child of " + ((parent != null) ? parent.ToString() : null));
		return quaternion;
	}

	// Token: 0x0600384F RID: 14415 RVA: 0x0034CFE0 File Offset: 0x0034B1E0
	[CanBeNull]
	public static Transform GetMutualTransform(Transform a, Transform b)
	{
		if (a == b)
		{
			return a;
		}
		HashSet<Transform> hashSet = new HashSet<Transform>(new Transform[]
		{
			a,
			b
		});
		for (int i = 0; i < 100; i++)
		{
			if (a != null)
			{
				if (!hashSet.Add(a.parent))
				{
					return a.parent;
				}
				a = a.parent;
			}
			if (b != null)
			{
				if (!hashSet.Add(b.parent))
				{
					return b.parent;
				}
				b = b.parent;
			}
			else if (a == null)
			{
				return null;
			}
		}
		return null;
	}

	// Token: 0x06003850 RID: 14416 RVA: 0x0034D078 File Offset: 0x0034B278
	[CanBeNull]
	public static Transform FindTransformRecursive(Transform root, string name, bool ignoreCase = false)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			Transform transform = (ignoreCase ? child.name.Equals(name, StringComparison.InvariantCultureIgnoreCase) : (child.name == name)) ? child : TransformHelperClass.FindTransformRecursive(child, name, ignoreCase);
			if (transform)
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x06003851 RID: 14417 RVA: 0x0034D0D8 File Offset: 0x0034B2D8
	[CanBeNull]
	public static Transform FindTransformRecursiveWidthFirst(Transform root, string name)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child.name == name)
			{
				return child;
			}
		}
		for (int j = 0; j < childCount; j++)
		{
			Transform transform = TransformHelperClass.FindTransformRecursiveWidthFirst(root.GetChild(j), name);
			if (transform != null)
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x06003852 RID: 14418 RVA: 0x0034D13C File Offset: 0x0034B33C
	[CanBeNull]
	public static Transform FindTransformRecursiveContains(Transform root, string name, bool activeInHierarchyOnly = false)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!activeInHierarchyOnly || child.gameObject.activeInHierarchy)
			{
				Transform transform = child.name.Contains(name) ? child : TransformHelperClass.FindTransformRecursiveContains(child, name, false);
				if (transform)
				{
					return transform;
				}
			}
		}
		return null;
	}

	// Token: 0x06003853 RID: 14419 RVA: 0x0034D19C File Offset: 0x0034B39C
	public static List<Transform> FindChildsByNameRecNoneAlloc(Transform root, string name, List<Transform> childs, bool activeInHierarchyOnly = false)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (!activeInHierarchyOnly || child.gameObject.activeInHierarchy)
			{
				if (child.name.Contains(name))
				{
					childs.Add(child);
				}
				else
				{
					TransformHelperClass.FindChildsByNameRecNoneAlloc(child, name, childs, false);
				}
			}
		}
		return childs;
	}

	// Token: 0x06003854 RID: 14420 RVA: 0x0019C51C File Offset: 0x0019A71C
	[CanBeNull]
	public static Transform FindTransform(this Transform root, string name)
	{
		return TransformHelperClass.FindTransformRecursive(root, name, false);
	}

	// Token: 0x06003855 RID: 14421 RVA: 0x0034D1F8 File Offset: 0x0034B3F8
	[CanBeNull]
	public static Transform FindTransformWhere(this Transform root, Func<Transform, bool> where)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			Transform transform = where(child) ? child : child.FindTransformWhere(where);
			if (transform)
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x06003856 RID: 14422 RVA: 0x0034D240 File Offset: 0x0034B440
	[CanBeNull]
	public static Transform FindActiveTransformRecursive(Transform root, string name)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			Transform transform = (!(child.name == name) || !child.gameObject.activeInHierarchy) ? TransformHelperClass.FindTransformRecursive(child, name, false) : child;
			if (transform)
			{
				return transform;
			}
		}
		return null;
	}

	// Token: 0x06003857 RID: 14423 RVA: 0x0034D29C File Offset: 0x0034B49C
	public static void smethod_2(Transform root, string searchName, List<Transform> aimList)
	{
		int childCount = root.childCount;
		for (int i = 0; i < childCount; i++)
		{
			Transform child = root.GetChild(i);
			if (child.name == searchName)
			{
				aimList.Add(child);
			}
			TransformHelperClass.smethod_2(child, searchName, aimList);
		}
	}

	// Token: 0x06003858 RID: 14424 RVA: 0x0034D2E4 File Offset: 0x0034B4E4
	public static int smethod_3(Transform root, string searchName, List<Transform> yourList, bool activeOnly, params string[] ignore)
	{
		int num = 0;
		Queue<Transform> queue = new Queue<Transform>();
		queue.Enqueue(root);
		while (queue.Count > 0)
		{
			Transform transform = queue.Dequeue();
			if (transform.name.Contains(searchName) && (!activeOnly || transform.gameObject.activeInHierarchy))
			{
				num++;
				yourList.Add(transform);
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (ignore == null || !ignore.Contains(child.name))
				{
					queue.Enqueue(child);
				}
			}
		}
		return num;
	}

	// Token: 0x06003859 RID: 14425 RVA: 0x0034D37C File Offset: 0x0034B57C
	public static List<Transform> smethod_4(Transform root, string searchName, bool activeOnly, params string[] ignore)
	{
		List<Transform> list = new List<Transform>();
		TransformHelperClass.smethod_3(root, searchName, list, activeOnly, ignore);
		return list;
	}

	// Token: 0x0600385A RID: 14426 RVA: 0x0034D39C File Offset: 0x0034B59C
	public static int smethod_5(Transform root, string searchName, List<Transform> yourList, bool activeOnly, params string[] ignore)
	{
		int num = 0;
		Queue<Transform> queue = new Queue<Transform>();
		queue.Enqueue(root);
		while (queue.Count > 0)
		{
			Transform transform = queue.Dequeue();
			if (transform.name.StartsWith(searchName) && (!activeOnly || transform.gameObject.activeInHierarchy))
			{
				num++;
				yourList.Add(transform);
			}
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				Transform child = transform.GetChild(i);
				if (ignore == null || !ignore.Contains(child.name))
				{
					queue.Enqueue(child);
				}
			}
		}
		return num;
	}

	// Token: 0x0600385B RID: 14427 RVA: 0x0034D434 File Offset: 0x0034B634
	public static List<Transform> smethod_6(Transform root, string searchName, bool activeOnly, params string[] ignore)
	{
		List<Transform> list = new List<Transform>();
		TransformHelperClass.smethod_5(root, searchName, list, activeOnly, ignore);
		return list;
	}

	// Token: 0x0600385C RID: 14428 RVA: 0x0019C526 File Offset: 0x0019A726
	public static void ParentToInitial(Transform transform, Transform parentTransform)
	{
		transform.parent = parentTransform;
		transform.localRotation = Quaternion.identity;
		transform.localPosition = Vector3.zero;
	}

	// Token: 0x0600385D RID: 14429 RVA: 0x0034D454 File Offset: 0x0034B654
	public static void SetLayersRecursively(GameObject gameObject, int layer)
	{
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
		gameObject.layer = layer;
	}

	// Token: 0x0600385E RID: 14430 RVA: 0x0034D48C File Offset: 0x0034B68C
	public static void SetLayersRecursively(GameObject gameObject, int layer, params string[] ignore)
	{
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(true);
		int mask = LayerMask.GetMask(ignore);
		foreach (Transform transform in componentsInChildren)
		{
			if ((mask & 1 << transform.gameObject.layer) == 0)
			{
				transform.gameObject.layer = layer;
			}
		}
		gameObject.layer = layer;
	}

	// Token: 0x0600385F RID: 14431 RVA: 0x0034D4E4 File Offset: 0x0034B6E4
	public static void SetLayersRecursively<T>(GameObject gameObject, int layer) where T : Component
	{
		T[] componentsInChildren = gameObject.GetComponentsInChildren<T>(true);
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].gameObject.layer = layer;
		}
		gameObject.layer = layer;
	}

	// Token: 0x06003860 RID: 14432 RVA: 0x0034D528 File Offset: 0x0034B728
	public static void SetLayersRecursively<T>(GameObject gameObject, int layer, params string[] ignore) where T : Component
	{
		T[] componentsInChildren = gameObject.GetComponentsInChildren<T>(true);
		int mask = LayerMask.GetMask(ignore);
		foreach (T t in componentsInChildren)
		{
			if ((mask & 1 << t.gameObject.layer) == 0)
			{
				t.gameObject.layer = layer;
			}
		}
		gameObject.layer = layer;
	}
}
