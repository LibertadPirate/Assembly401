using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200139C RID: 5020
public class GClass2416
{
	// Token: 0x0600A054 RID: 41044 RVA: 0x004E1594 File Offset: 0x004DF794
	public static T Pop<T>(T item, Transform parent) where T : Component
	{
		if (GClass2416.Dictionary_0 == null)
		{
			return default(T);
		}
		string name = item.name;
		Dictionary<string, Queue<GameObject>> dictionary_ = GClass2416.Dictionary_0;
		if (dictionary_.ContainsKey(name))
		{
			Queue<GameObject> queue = dictionary_[name];
			if (queue.Count > 0)
			{
				GameObject gameObject = queue.Dequeue();
				if (gameObject != null)
				{
					Transform transform = gameObject.transform;
					transform.SetParent(parent);
					transform.position = parent.position;
					transform.rotation = parent.rotation;
					return gameObject.GetComponent<T>();
				}
			}
		}
		return GClass2416.smethod_0<T>(item, parent);
	}

	// Token: 0x0600A055 RID: 41045 RVA: 0x004E1624 File Offset: 0x004DF824
	public static void Push<T>(T item) where T : Component
	{
		if (GClass2416.Dictionary_0 == null)
		{
			return;
		}
		string name = item.name;
		Dictionary<string, Queue<GameObject>> dictionary_ = GClass2416.Dictionary_0;
		if (dictionary_.ContainsKey(name))
		{
			dictionary_[name].Enqueue(item.gameObject);
			return;
		}
		Queue<GameObject> queue = new Queue<GameObject>();
		queue.Enqueue(item.gameObject);
		dictionary_.Add(name, queue);
	}

	// Token: 0x0600A056 RID: 41046 RVA: 0x004E168C File Offset: 0x004DF88C
	public static T smethod_0<T>(T item, Transform parent) where T : Component
	{
		if (item == null)
		{
			return default(T);
		}
		T t = UnityEngine.Object.Instantiate<T>(item, parent.position, parent.rotation, parent);
		t.name = item.name;
		return t.GetComponent<T>();
	}

	// Token: 0x040082E6 RID: 33510
	[NonSerialized]
	public static Dictionary<string, Queue<GameObject>> Dictionary_0 = new Dictionary<string, Queue<GameObject>>();
}
