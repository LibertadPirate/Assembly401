using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using MultiFlare;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x020000D1 RID: 209
public abstract class GClass6
{
	// Token: 0x06000558 RID: 1368 RVA: 0x00179016 File Offset: 0x00177216
	public static GameObject InstantiatePrefab(this Transform parent, GameObject prefab)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(prefab, parent, false);
		gameObject.SetActive(true);
		return gameObject;
	}

	// Token: 0x06000559 RID: 1369 RVA: 0x00179027 File Offset: 0x00177227
	public static T InstantiatePrefab<T>(this Transform parent, GameObject prefab) where T : MonoBehaviour
	{
		return parent.InstantiatePrefab(prefab).GetComponent<T>();
	}

	// Token: 0x0600055A RID: 1370 RVA: 0x00179035 File Offset: 0x00177235
	public static T InstantiatePrefab<T>(this GameObject parent, GameObject prefab) where T : MonoBehaviour
	{
		return parent.transform.InstantiatePrefab(prefab);
	}

	// Token: 0x0600055B RID: 1371 RVA: 0x0027D810 File Offset: 0x0027BA10
	public static void smethod_0(this Transform parent, bool onlyActive = false)
	{
		for (int i = parent.childCount - 1; i >= 0; i--)
		{
			Transform child = parent.GetChild(i);
			if (!onlyActive || child.gameObject.activeSelf)
			{
				if (Application.isPlaying)
				{
					UnityEngine.Object.Destroy(child.gameObject);
				}
				else
				{
					UnityEngine.Object.DestroyImmediate(child.gameObject);
				}
			}
		}
	}

	// Token: 0x0600055C RID: 1372 RVA: 0x00179043 File Offset: 0x00177243
	public static void DestroyAllChildren(this GameObject parent, bool onlyActive = false)
	{
		parent.transform.smethod_0(onlyActive);
	}

	// Token: 0x0600055D RID: 1373 RVA: 0x00179051 File Offset: 0x00177251
	public static void ParentFake(this Transform child, Transform parent)
	{
	}

	// Token: 0x0600055E RID: 1374 RVA: 0x00179053 File Offset: 0x00177253
	public static void PreventMaterialChangeInEditor(this Renderer renderer)
	{
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00179055 File Offset: 0x00177255
	public static Material CopyToPreventMaterialChangeInEditor(this Material material)
	{
		return material;
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x00179058 File Offset: 0x00177258
	public static void SmartEnable(this GameObject @object)
	{
		GClass6.smethod_2(@object, true);
		GClass6.smethod_1(@object, true);
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x00179068 File Offset: 0x00177268
	public static void SmartEnableWithoutHierarchy(this GameObject @object)
	{
		@object.gameObject.SetActive(true);
		GClass6.smethod_1(@object, true);
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x0027D868 File Offset: 0x0027BA68
	public static Task SmartEnableAsync(this GameObject @object, float delay, Action<Transform> onTick = null)
	{
		GClass6.Struct4 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.@object = @object;
		@struct.delay = delay;
		@struct.onTick = onTick;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass6.Struct4>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x0017907D File Offset: 0x0017727D
	public static void SmartDisable(this GameObject @object)
	{
		GClass6.smethod_1(@object, false);
		GClass6.smethod_2(@object, false);
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x0017908D File Offset: 0x0017728D
	public static void SmartDisableWithoutHierarchy(this GameObject @object)
	{
		GClass6.smethod_1(@object, false);
		@object.gameObject.SetActive(false);
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x0027D8BC File Offset: 0x0027BABC
	public static void smethod_1(GameObject @object, bool value)
	{
		FlareLight[] componentsInChildren = @object.GetComponentsInChildren<FlareLight>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = value;
		}
	}

	// Token: 0x06000566 RID: 1382 RVA: 0x0027D8E8 File Offset: 0x0027BAE8
	public static void smethod_2(GameObject @object, bool value)
	{
		int childCount = @object.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			@object.transform.GetChild(i).gameObject.SetActive(value);
		}
		@object.gameObject.SetActive(value);
	}

	// Token: 0x06000567 RID: 1383 RVA: 0x0027D930 File Offset: 0x0027BB30
	public static Task smethod_3(float delay, GameObject @object, Action<Transform> onTick)
	{
		GClass6.Struct3 @struct;
		@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
		@struct.delay = delay;
		@struct.@object = @object;
		@struct.onTick = onTick;
		@struct.int_0 = -1;
		@struct.asyncTaskMethodBuilder_0.Start<GClass6.Struct3>(ref @struct);
		return @struct.asyncTaskMethodBuilder_0.Task;
	}

	// Token: 0x06000568 RID: 1384 RVA: 0x0027D984 File Offset: 0x0027BB84
	public static T GetOrAddComponent<T>(this GameObject gameObject) where T : Component
	{
		T t = gameObject.GetComponent<T>();
		if (t == null)
		{
			t = gameObject.AddComponent<T>();
		}
		return t;
	}

	// Token: 0x06000569 RID: 1385 RVA: 0x0027D9B0 File Offset: 0x0027BBB0
	public static Component GetOrAddComponent(this GameObject gameObject, Type type)
	{
		Component component = gameObject.GetComponent(type);
		if (component == null)
		{
			component = gameObject.AddComponent(type);
		}
		return component;
	}

	// Token: 0x0600056A RID: 1386 RVA: 0x001790A2 File Offset: 0x001772A2
	public static T GetOrAddComponent<T>(this MonoBehaviour component) where T : Component
	{
		return component.gameObject.GetOrAddComponent<T>();
	}

	// Token: 0x0600056B RID: 1387 RVA: 0x0027D9D8 File Offset: 0x0027BBD8
	public static string GetFullPath(this Transform transform, bool withSceneName = false)
	{
		Transform transform2 = transform;
		StringBuilder stringBuilder = new StringBuilder();
		do
		{
			stringBuilder.Insert(0, "/" + transform2.name);
			if (withSceneName && transform2.parent == null)
			{
				stringBuilder.Insert(0, transform2.gameObject.scene.name + ":");
			}
		}
		while ((transform2 = transform2.parent) != null);
		return stringBuilder.ToString();
	}

	// Token: 0x0600056C RID: 1388 RVA: 0x0027DA5C File Offset: 0x0027BC5C
	public static Transform FindObjectByFullPath(string path)
	{
		string[] array = path.Split('/', StringSplitOptions.None);
		if (array.Length == 0)
		{
			return null;
		}
		Transform transform = null;
		string text = array[0];
		if (text.EndsWith(":"))
		{
			text = text.Remove(text.Length - 1);
		}
		using (IEnumerator<string> enumerator = array.Skip(1).GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				GClass6.Class91 @class = new GClass6.Class91();
				@class.part = enumerator.Current;
				if (transform == null)
				{
					for (int i = 0; i < SceneManager.sceneCount; i++)
					{
						Scene sceneAt = SceneManager.GetSceneAt(i);
						if (sceneAt.isLoaded && (!(text != "") || !(sceneAt.name != text)))
						{
							IEnumerable<GameObject> source = sceneAt.GetRootGameObjects() ?? Array.Empty<GameObject>();
							Func<GameObject, bool> predicate;
							if ((predicate = @class.func_0) == null)
							{
								predicate = (@class.func_0 = new Func<GameObject, bool>(@class.method_0));
							}
							GameObject gameObject = source.FirstOrDefault(predicate);
							if (gameObject != null)
							{
								transform = gameObject.transform;
								break;
							}
						}
					}
				}
				else
				{
					transform = transform.transform.Find(@class.part);
				}
				if (transform == null)
				{
					break;
				}
			}
		}
		return transform;
	}

	// Token: 0x0600056D RID: 1389 RVA: 0x0027DBAC File Offset: 0x0027BDAC
	public static List<T> GetComponentsInChildrenActiveIgnoreFirstLevel<T>(this Transform transform) where T : Component
	{
		T[] componentsInChildren = transform.GetComponentsInChildren<T>(true);
		List<T> list = new List<T>();
		foreach (T t in componentsInChildren)
		{
			if (GClass6.smethod_4(t, transform))
			{
				list.Add(t);
			}
		}
		return list;
	}

	// Token: 0x0600056E RID: 1390 RVA: 0x0027DBF4 File Offset: 0x0027BDF4
	public static T GetComponentInChildrenActiveIgnoreFirstLevel<T>(this Transform transform) where T : Component
	{
		T componentInChildren = transform.GetComponentInChildren<T>(true);
		if (componentInChildren != null && GClass6.smethod_4(componentInChildren, transform))
		{
			return componentInChildren;
		}
		return default(T);
	}

	// Token: 0x0600056F RID: 1391 RVA: 0x0027DC30 File Offset: 0x0027BE30
	public static bool smethod_4(Component component, Transform firstLevel)
	{
		Transform transform = component.transform;
		if (transform == firstLevel)
		{
			return true;
		}
		while (transform.gameObject.activeSelf)
		{
			if (!((transform = transform.parent) != firstLevel))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000570 RID: 1392 RVA: 0x0027DC70 File Offset: 0x0027BE70
	public static T AddComponentCopy<T>(this GameObject go, T source) where T : Component
	{
		T t = go.AddComponent<T>();
		foreach (PropertyInfo propertyInfo in typeof(T).GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			if (propertyInfo.CanWrite)
			{
				try
				{
					propertyInfo.SetValue(t, propertyInfo.GetValue(source, null), null);
				}
				catch (Exception exception)
				{
					Debug.LogException(exception);
				}
			}
		}
		foreach (FieldInfo fieldInfo in typeof(T).GetFields(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
		{
			fieldInfo.SetValue(t, fieldInfo.GetValue(source));
		}
		return t;
	}

	// Token: 0x06000571 RID: 1393 RVA: 0x0027DD28 File Offset: 0x0027BF28
	public static List<Transform> GetChildren(this Transform transform)
	{
		List<Transform> list = new List<Transform>(transform.childCount);
		for (int i = 0; i < transform.childCount; i++)
		{
			list.Add(transform.GetChild(i));
		}
		return list;
	}

	// Token: 0x06000572 RID: 1394 RVA: 0x001790AF File Offset: 0x001772AF
	public static void SetActiveWithCheck(this GameObject go, bool active)
	{
		if (go.activeSelf != active)
		{
			go.SetActive(active);
		}
	}

	// Token: 0x06000573 RID: 1395 RVA: 0x001790C1 File Offset: 0x001772C1
	public static bool TryGetComponentsInChildren<T>(this GameObject go, bool includeInactive, out T[] components) where T : Component
	{
		components = go.GetComponentsInChildren<T>(includeInactive);
		return components != null && components.Length != 0;
	}

	// Token: 0x06000574 RID: 1396 RVA: 0x0027DD60 File Offset: 0x0027BF60
	[CompilerGenerated]
	public static void smethod_5(ref GClass6.Struct2 struct2_0)
	{
		for (int i = struct2_0.objectsChildren.Count - 1; i >= 0; i--)
		{
			GClass6.smethod_6(struct2_0.objectsChildren[i], ref struct2_0);
		}
	}

	// Token: 0x06000575 RID: 1397 RVA: 0x001790D8 File Offset: 0x001772D8
	[CompilerGenerated]
	public static void smethod_6(Transform transform, ref GClass6.Struct2 struct2_0)
	{
		struct2_0.onTick(transform);
		struct2_0.objectsChildren.Remove(transform);
	}

	// Token: 0x020021FA RID: 8698
	[CompilerGenerated]
	[StructLayout(LayoutKind.Auto)]
	public struct Struct2
	{
		// Token: 0x0400CF7F RID: 53119
		public List<Transform> objectsChildren;

		// Token: 0x0400CF80 RID: 53120
		public Action<Transform> onTick;
	}

	// Token: 0x020021FB RID: 8699
	[CompilerGenerated]
	public class Class91
	{
		// Token: 0x06010CED RID: 68845 RVA: 0x0022EAE3 File Offset: 0x0022CCE3
		public bool method_0(GameObject o)
		{
			return o.name == this.part;
		}

		// Token: 0x0400CF81 RID: 53121
		public string part;

		// Token: 0x0400CF82 RID: 53122
		public Func<GameObject, bool> func_0;
	}
}
