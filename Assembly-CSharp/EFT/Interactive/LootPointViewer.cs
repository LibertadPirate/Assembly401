using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D0A RID: 7434
	public class LootPointViewer : MonoBehaviour
	{
		// Token: 0x17002757 RID: 10071
		// (get) Token: 0x0600E3C9 RID: 58313 RVA: 0x005A23E4 File Offset: 0x005A05E4
		public LootPoint LootPoint_0
		{
			get
			{
				LootPoint result;
				if ((result = this.lootPoint_0) == null)
				{
					result = (this.lootPoint_0 = base.GetComponent<LootPoint>());
				}
				return result;
			}
		}

		// Token: 0x17002758 RID: 10072
		// (get) Token: 0x0600E3CA RID: 58314 RVA: 0x0020F757 File Offset: 0x0020D957
		// (set) Token: 0x0600E3CB RID: 58315 RVA: 0x0020F75F File Offset: 0x0020D95F
		public Item CurrentItem { get; set; }

		// Token: 0x0600E3CC RID: 58316 RVA: 0x005A240C File Offset: 0x005A060C
		public void ShowItem(Item item)
		{
			this.Clear();
			this.CurrentItem = item;
			List<Transform> list = new List<Transform>();
			if (this.LootPoint_0.IsGroupPosition)
			{
				using (List<GroupLootPoint>.Enumerator enumerator = this.LootPoint_0.GroupPositions.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						GroupLootPoint groupLootPoint = enumerator.Current;
						list.Add(groupLootPoint.transform);
					}
					goto IL_6D;
				}
			}
			list.Add(base.transform);
			IL_6D:
			foreach (Transform parent in list)
			{
				GameObject gameObject = GClass662<GClass663>.Instance.ObjectFactory.CreateItem(item, false);
				this.list_0.Add(gameObject);
				gameObject.SetActive(true);
				gameObject.hideFlags = HideFlags.DontSave;
				gameObject.transform.rotation = Quaternion.Euler(Vector3.zero);
				gameObject.transform.SetParent(parent, false);
				PreviewPivot component = gameObject.GetComponent<PreviewPivot>();
				Vector3 a = (component != null) ? component.SpawnPosition : Vector3.zero;
				gameObject.transform.localPosition = -a;
				MonoBehaviour[] componentsInChildren = gameObject.GetComponentsInChildren<MonoBehaviour>(true);
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					UnityEngine.Object.DestroyImmediate(componentsInChildren[i]);
				}
				Animator[] componentsInChildren2 = gameObject.GetComponentsInChildren<Animator>(true);
				for (int i = 0; i < componentsInChildren2.Length; i++)
				{
					UnityEngine.Object.DestroyImmediate(componentsInChildren2[i]);
				}
			}
		}

		// Token: 0x0600E3CD RID: 58317 RVA: 0x005A25B0 File Offset: 0x005A07B0
		public void Clear()
		{
			foreach (GameObject obj in this.list_0)
			{
				UnityEngine.Object.DestroyImmediate(obj);
			}
			this.list_0.Clear();
			this.CurrentItem = null;
			List<Transform> list = new List<Transform>();
			if (this.LootPoint_0.IsGroupPosition)
			{
				using (List<GroupLootPoint>.Enumerator enumerator2 = this.LootPoint_0.GroupPositions.GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						GroupLootPoint groupLootPoint = enumerator2.Current;
						list.Add(groupLootPoint.transform);
					}
					goto IL_A6;
				}
			}
			list.Add(base.transform);
			IL_A6:
			foreach (Transform transform in list)
			{
				while (transform.childCount > 0)
				{
					UnityEngine.Object.DestroyImmediate(transform.GetChild(0).gameObject);
				}
			}
		}

		// Token: 0x0400AC14 RID: 44052
		private LootPoint lootPoint_0;

		// Token: 0x0400AC15 RID: 44053
		private List<GameObject> list_0 = new List<GameObject>();

		// Token: 0x0400AC16 RID: 44054
		[CompilerGenerated]
		private Item item_0;
	}
}
