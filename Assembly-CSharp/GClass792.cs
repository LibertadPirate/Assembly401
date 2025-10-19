using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

// Token: 0x02000655 RID: 1621
public class GClass792
{
	// Token: 0x060036B0 RID: 14000 RVA: 0x0019B25F File Offset: 0x0019945F
	public static string smethod_0(string name)
	{
		if (!name.EndsWith(" 1"))
		{
			return name;
		}
		return name.Substring(0, name.Length - 2);
	}

	// Token: 0x060036B1 RID: 14001 RVA: 0x00345E38 File Offset: 0x00344038
	public static SkinnedMeshRenderer Skin(SkinnedMeshRenderer renderer, Transform target, bool removeSpaceOne = false)
	{
		GClass792.Class442 @class = new GClass792.Class442();
		@class.removeSpaceOne = removeSpaceOne;
		if (!(renderer == null) && !(target == null))
		{
			@class.skinBonesDictionary = renderer.bones.ToDictionary(new Func<Transform, string>(GClass792.Class441.class441_0.method_0));
			IEnumerable<KeyValuePair<string, Transform>> enumerable = target.GetComponentsInChildren<Transform>().Where(new Func<Transform, bool>(@class.method_0)).Select(new Func<Transform, KeyValuePair<string, Transform>>(@class.method_1));
			Dictionary<string, Transform> dictionary = new Dictionary<string, Transform>();
			foreach (KeyValuePair<string, Transform> keyValuePair in enumerable)
			{
				if (dictionary.ContainsKey(keyValuePair.Key))
				{
					Debug.LogWarning("[Skinner] Dictionary already contains " + keyValuePair.Key);
				}
				else
				{
					dictionary.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			Dictionary<Transform, Transform> dictionary2 = new Dictionary<Transform, Transform>();
			foreach (Transform transform in renderer.bones)
			{
				if (dictionary2.ContainsKey(transform))
				{
					Debug.LogErrorFormat("[Skinner] There is already transform '{0}'", new object[]
					{
						transform.name
					});
				}
				if (!dictionary.ContainsKey(transform.name))
				{
					Debug.LogErrorFormat("[Skinner] There is no transform with name '{0}' in '{1}'", new object[]
					{
						transform.name,
						target.name
					});
				}
				else
				{
					dictionary2[transform] = dictionary[transform.name];
					if (dictionary2[transform] == null)
					{
						Debug.LogErrorFormat("[Skinner] There is no transform with name '{0}' in '{1}'", new object[]
						{
							transform.name,
							target.name
						});
					}
				}
			}
			Transform transform2 = renderer.transform;
			while (transform2.parent != null)
			{
				transform2 = transform2.parent;
			}
			return GClass792.smethod_1(renderer, dictionary2, dictionary[renderer.rootBone.name]);
		}
		return null;
	}

	// Token: 0x060036B2 RID: 14002 RVA: 0x00346044 File Offset: 0x00344244
	public static SkinnedMeshRenderer smethod_1(SkinnedMeshRenderer source, Dictionary<Transform, Transform> bindedTransforms, Transform targetRoot)
	{
		SkinnedMeshRenderer skinnedMeshRenderer = UnityEngine.Object.Instantiate<SkinnedMeshRenderer>(source);
		skinnedMeshRenderer.name = source.name;
		skinnedMeshRenderer.transform.localScale = source.transform.localScale;
		skinnedMeshRenderer.transform.localPosition = source.transform.localPosition;
		skinnedMeshRenderer.transform.localRotation = source.transform.localRotation;
		skinnedMeshRenderer.rootBone = targetRoot;
		Transform[] array = new Transform[source.bones.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = bindedTransforms[source.bones[i]];
		}
		skinnedMeshRenderer.bones = array;
		return skinnedMeshRenderer;
	}

	// Token: 0x060036B3 RID: 14003 RVA: 0x003460E4 File Offset: 0x003442E4
	public static void smethod_2(GameObject target, Transform targetRoot, string path)
	{
		string[] array = path.Split('/', StringSplitOptions.None);
		Transform transform = targetRoot;
		for (int i = 0; i < array.Length; i++)
		{
			Transform transform2 = transform.Find(array[i]);
			bool flag = i == array.Length - 1;
			if (transform2 == null || flag)
			{
				GameObject gameObject;
				if (flag)
				{
					gameObject = target;
				}
				else
				{
					gameObject = new GameObject(array[i]);
				}
				gameObject.transform.parent = transform;
				gameObject.transform.localPosition = Vector3.zero;
				gameObject.transform.localRotation = Quaternion.identity;
				gameObject.transform.localScale = Vector3.one;
				transform = gameObject.transform;
			}
			else
			{
				transform = transform2;
			}
		}
	}

	// Token: 0x020023F2 RID: 9202
	[CompilerGenerated]
	[Serializable]
	public class Class441
	{
		// Token: 0x060112C1 RID: 70337 RVA: 0x0023290A File Offset: 0x00230B0A
		public string method_0(Transform x)
		{
			return x.name;
		}

		// Token: 0x0400D61D RID: 54813
		public static readonly GClass792.Class441 class441_0 = new GClass792.Class441();

		// Token: 0x0400D61E RID: 54814
		public static Func<Transform, string> func_0;
	}

	// Token: 0x020023F3 RID: 9203
	[CompilerGenerated]
	public class Class442
	{
		// Token: 0x060112C3 RID: 70339 RVA: 0x0023291A File Offset: 0x00230B1A
		public bool method_0(Transform transform)
		{
			return this.skinBonesDictionary.ContainsKey(this.removeSpaceOne ? GClass792.smethod_0(transform.name) : transform.name);
		}

		// Token: 0x060112C4 RID: 70340 RVA: 0x00232942 File Offset: 0x00230B42
		public KeyValuePair<string, Transform> method_1(Transform bone)
		{
			return new KeyValuePair<string, Transform>(this.removeSpaceOne ? GClass792.smethod_0(bone.name) : bone.name, bone);
		}

		// Token: 0x0400D61F RID: 54815
		public Dictionary<string, Transform> skinBonesDictionary;

		// Token: 0x0400D620 RID: 54816
		public bool removeSpaceOne;
	}
}
