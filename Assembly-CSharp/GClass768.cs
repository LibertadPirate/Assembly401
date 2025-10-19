using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using JetBrains.Annotations;
using UnityEngine;

// Token: 0x02000611 RID: 1553
public class GClass768 : IDisposable
{
	// Token: 0x0600340F RID: 13327 RVA: 0x0019950D File Offset: 0x0019770D
	public GClass768(AssetPoolObject poolObject, GameObject gameObject)
	{
		this.AssetPoolObject_0 = poolObject;
		this.GameObject = gameObject;
		this.AssetPoolObject_0.ContainerCollectionView = this;
	}

	// Token: 0x06003410 RID: 13328 RVA: 0x0019953A File Offset: 0x0019773A
	public void AddBone(EFT.InventoryLogic.IContainer container, Transform bone)
	{
		this.AddChildBones(bone);
		this.ContainerBones[container] = new GClass768.GClass769
		{
			Bone = bone
		};
	}

	// Token: 0x06003411 RID: 13329 RVA: 0x0033E15C File Offset: 0x0033C35C
	public void AddChildBones(Transform childRoot)
	{
		AssetPoolObject componentInChildren = childRoot.GetComponentInChildren<AssetPoolObject>();
		if (componentInChildren != null && componentInChildren.ContainerCollectionView != null)
		{
			foreach (KeyValuePair<EFT.InventoryLogic.IContainer, GClass768.GClass769> keyValuePair in componentInChildren.ContainerCollectionView.ContainerBones)
			{
				this.ContainerBones[keyValuePair.Key] = keyValuePair.Value;
			}
			componentInChildren.ContainerCollectionView.ContainerBones.Clear();
		}
	}

	// Token: 0x06003412 RID: 13330 RVA: 0x0019955B File Offset: 0x0019775B
	public void RemoveBone(EFT.InventoryLogic.IContainer container)
	{
		this.ContainerBones.Remove(container);
	}

	// Token: 0x06003413 RID: 13331 RVA: 0x0033E1F0 File Offset: 0x0033C3F0
	public void RemoveBones(IEnumerable<EFT.InventoryLogic.IContainer> containers)
	{
		foreach (EFT.InventoryLogic.IContainer key in containers)
		{
			this.ContainerBones.Remove(key);
		}
	}

	// Token: 0x06003414 RID: 13332 RVA: 0x0019956A File Offset: 0x0019776A
	public Transform GetBoneForSlot(EFT.InventoryLogic.IContainer container)
	{
		GClass768.GClass769 viewForSlot = this.GetViewForSlot(container);
		if (viewForSlot == null)
		{
			return null;
		}
		return viewForSlot.Bone;
	}

	// Token: 0x06003415 RID: 13333 RVA: 0x0033E240 File Offset: 0x0033C440
	[CanBeNull]
	public GClass768.GClass769 GetViewForSlot(EFT.InventoryLogic.IContainer container)
	{
		GClass768.GClass769 result;
		if (this.ContainerBones.TryGetValue(container, out result))
		{
			return result;
		}
		string[] array = new string[6];
		array[0] = "bone ";
		array[1] = container.ID;
		array[2] = " in ";
		array[3] = container.ParentItem.Id;
		array[4] = " not found: ";
		array[5] = string.Join("\n", this.ContainerBones.Keys.Select(new Func<EFT.InventoryLogic.IContainer, string>(GClass768.Class424.class424_0.method_0)).ToArray<string>());
		Debug.Log(string.Concat(array));
		return null;
	}

	// Token: 0x06003416 RID: 13334 RVA: 0x0033E2E0 File Offset: 0x0033C4E0
	public IEnumerable<GClass768.GClass769> GetBonesWhereSlot<TContainer>(Func<TContainer, bool> whereFunc) where TContainer : EFT.InventoryLogic.IContainer
	{
		GClass768.Class426<TContainer> @class = new GClass768.Class426<TContainer>();
		@class.whereFunc = whereFunc;
		return this.ContainerBones.Where(new Func<KeyValuePair<EFT.InventoryLogic.IContainer, GClass768.GClass769>, bool>(@class.method_0)).Select(new Func<KeyValuePair<EFT.InventoryLogic.IContainer, GClass768.GClass769>, GClass768.GClass769>(GClass768.Class425<TContainer>.class425_0.method_0));
	}

	// Token: 0x06003417 RID: 13335 RVA: 0x0033E338 File Offset: 0x0033C538
	public void LogEverything()
	{
		Debug.Log(string.Join("\n", this.ContainerBones.Keys.Select(new Func<EFT.InventoryLogic.IContainer, string>(GClass768.Class424.class424_0.method_1)).ToArray<string>()));
	}

	// Token: 0x06003418 RID: 13336 RVA: 0x0033E388 File Offset: 0x0033C588
	public void Dispose()
	{
		if (this.GameObject != null)
		{
			GInterface236[] components = this.GameObject.GetComponents<GInterface236>();
			for (int i = 0; i < components.Length; i++)
			{
				components[i].Deinit();
			}
		}
		foreach (GClass768.GClass769 gclass in this.ContainerBones.Values)
		{
			if (gclass.Item != null)
			{
				gclass.RemoveItem();
			}
		}
		if (this.AssetPoolObject_0 != null)
		{
			this.AssetPoolObject_0.ContainerCollectionView = null;
		}
	}

	// Token: 0x04002861 RID: 10337
	public readonly Dictionary<EFT.InventoryLogic.IContainer, GClass768.GClass769> ContainerBones = new Dictionary<EFT.InventoryLogic.IContainer, GClass768.GClass769>();

	// Token: 0x04002862 RID: 10338
	[NonSerialized]
	public AssetPoolObject AssetPoolObject_0;

	// Token: 0x04002863 RID: 10339
	public GameObject GameObject;

	// Token: 0x020023CB RID: 9163
	public class GClass769
	{
		// Token: 0x06011241 RID: 70209 RVA: 0x006514EC File Offset: 0x0064F6EC
		public void InsertItem(Item item, GameObject itemView)
		{
			this.Item = item;
			this.ItemView = itemView.transform;
			itemView.transform.SetParent(this.Bone, false);
			ModPlacer component = itemView.GetComponent<ModPlacer>();
			if (component != null)
			{
				itemView.transform.localPosition = component.ModPosition;
				itemView.transform.localRotation = Quaternion.Euler(component.ModRotation);
				itemView.transform.localScale = component.ModScale;
			}
			else
			{
				itemView.transform.localPosition = Vector3.zero;
				itemView.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
				itemView.transform.localScale = Vector3.one;
			}
			itemView.SetActive(true);
		}

		// Token: 0x06011242 RID: 70210 RVA: 0x006515B0 File Offset: 0x0064F7B0
		public void RemoveItem()
		{
			if (this.ItemView != null)
			{
				GInterface236[] components = this.ItemView.GetComponents<GInterface236>();
				for (int i = 0; i < components.Length; i++)
				{
					components[i].Deinit();
				}
			}
			this.Item = null;
			this.ItemView = null;
		}

		// Token: 0x0400D585 RID: 54661
		public Transform Bone;

		// Token: 0x0400D586 RID: 54662
		public Item Item;

		// Token: 0x0400D587 RID: 54663
		public Transform ItemView;
	}

	// Token: 0x020023CC RID: 9164
	[CompilerGenerated]
	[Serializable]
	public class Class424
	{
		// Token: 0x06011246 RID: 70214 RVA: 0x00232381 File Offset: 0x00230581
		public string method_0(EFT.InventoryLogic.IContainer x)
		{
			if (x != null)
			{
				return x.ID + " in " + x.ParentItem.Id;
			}
			return "null";
		}

		// Token: 0x06011247 RID: 70215 RVA: 0x002323A7 File Offset: 0x002305A7
		public string method_1(EFT.InventoryLogic.IContainer x)
		{
			if (x != null)
			{
				return x.ID + " in " + x.ParentItem.Id;
			}
			return "null";
		}

		// Token: 0x0400D588 RID: 54664
		public static readonly GClass768.Class424 class424_0 = new GClass768.Class424();

		// Token: 0x0400D589 RID: 54665
		public static Func<EFT.InventoryLogic.IContainer, string> func_0;

		// Token: 0x0400D58A RID: 54666
		public static Func<EFT.InventoryLogic.IContainer, string> func_1;
	}

	// Token: 0x020023CD RID: 9165
	[CompilerGenerated]
	[Serializable]
	public class Class425<TContainer> where TContainer : EFT.InventoryLogic.IContainer
	{
		// Token: 0x0601124A RID: 70218 RVA: 0x002323E1 File Offset: 0x002305E1
		public GClass768.GClass769 method_0(KeyValuePair<EFT.InventoryLogic.IContainer, GClass768.GClass769> pair)
		{
			return pair.Value;
		}

		// Token: 0x0400D58B RID: 54667
		public static readonly GClass768.Class425<TContainer> class425_0 = new GClass768.Class425<TContainer>();

		// Token: 0x0400D58C RID: 54668
		public static Func<KeyValuePair<EFT.InventoryLogic.IContainer, GClass768.GClass769>, GClass768.GClass769> func_0;
	}

	// Token: 0x020023CE RID: 9166
	[CompilerGenerated]
	public class Class426<T> where T : EFT.InventoryLogic.IContainer
	{
		// Token: 0x0601124C RID: 70220 RVA: 0x002323F2 File Offset: 0x002305F2
		public bool method_0(KeyValuePair<EFT.InventoryLogic.IContainer, GClass768.GClass769> pair)
		{
			return pair.Key is T && this.whereFunc((T)((object)pair.Key));
		}

		// Token: 0x0400D58D RID: 54669
		public Func<T, bool> whereFunc;
	}
}
