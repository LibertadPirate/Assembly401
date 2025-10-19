using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace GPUInstancer
{
	// Token: 0x02000C2D RID: 3117
	public class AddRemoveInstances : MonoBehaviour
	{
		// Token: 0x06006089 RID: 24713 RVA: 0x004023A4 File Offset: 0x004005A4
		public void Awake()
		{
			this.transform_0 = GameObject.Find("SphereObjects").transform;
			this.int_0 = this.transform_0.childCount;
			this.canvas_0 = UnityEngine.Object.FindObjectOfType<Canvas>();
			this.toggle_0 = GameObject.Find("AddRemoveInstantlyToggle").GetComponent<Toggle>();
		}

		// Token: 0x0600608A RID: 24714 RVA: 0x004023F8 File Offset: 0x004005F8
		public void Start()
		{
			for (int i = 0; i < this.int_0; i++)
			{
				this.list_0.Add(this.transform_0.GetChild(i).gameObject.GetComponent<GPUInstancerPrefab>());
			}
		}

		// Token: 0x0600608B RID: 24715 RVA: 0x001B8672 File Offset: 0x001B6872
		public void AddInstances()
		{
			this.method_4();
			base.StartCoroutine(this.method_0());
		}

		// Token: 0x0600608C RID: 24716 RVA: 0x001B8687 File Offset: 0x001B6887
		public void RemoveInstances()
		{
			this.method_4();
			base.StartCoroutine(this.method_1());
		}

		// Token: 0x0600608D RID: 24717 RVA: 0x001B869C File Offset: 0x001B689C
		public void AddExtraInstances()
		{
			this.method_4();
			base.StartCoroutine(this.method_2());
		}

		// Token: 0x0600608E RID: 24718 RVA: 0x001B86B1 File Offset: 0x001B68B1
		public void RemoveExtraInstances()
		{
			this.method_4();
			base.StartCoroutine(this.method_3());
		}

		// Token: 0x0600608F RID: 24719 RVA: 0x001B86C6 File Offset: 0x001B68C6
		public IEnumerator method_0()
		{
			AddRemoveInstances.Class865 @class = new AddRemoveInstances.Class865(0);
			@class.addRemoveInstances_0 = this;
			return @class;
		}

		// Token: 0x06006090 RID: 24720 RVA: 0x001B86D5 File Offset: 0x001B68D5
		public IEnumerator method_1()
		{
			AddRemoveInstances.Class867 @class = new AddRemoveInstances.Class867(0);
			@class.addRemoveInstances_0 = this;
			return @class;
		}

		// Token: 0x06006091 RID: 24721 RVA: 0x001B86E4 File Offset: 0x001B68E4
		public IEnumerator method_2()
		{
			AddRemoveInstances.Class864 @class = new AddRemoveInstances.Class864(0);
			@class.addRemoveInstances_0 = this;
			return @class;
		}

		// Token: 0x06006092 RID: 24722 RVA: 0x001B86F3 File Offset: 0x001B68F3
		public IEnumerator method_3()
		{
			AddRemoveInstances.Class866 @class = new AddRemoveInstances.Class866(0);
			@class.addRemoveInstances_0 = this;
			return @class;
		}

		// Token: 0x06006093 RID: 24723 RVA: 0x00402438 File Offset: 0x00400638
		public void method_4()
		{
			foreach (Selectable selectable in this.canvas_0.transform.GetComponentsInChildren<Selectable>())
			{
				if (selectable != this.toggle_0)
				{
					selectable.interactable = false;
				}
			}
		}

		// Token: 0x06006094 RID: 24724 RVA: 0x001B8702 File Offset: 0x001B6902
		public void method_5(string buttonName)
		{
			this.canvas_0.transform.GetChild(0).Find(buttonName).GetComponent<Selectable>().interactable = true;
		}

		// Token: 0x0400550E RID: 21774
		public GPUInstancerPrefab prefab;

		// Token: 0x0400550F RID: 21775
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x04005510 RID: 21776
		private Transform transform_0;

		// Token: 0x04005511 RID: 21777
		private int int_0;

		// Token: 0x04005512 RID: 21778
		private List<GPUInstancerPrefab> list_0 = new List<GPUInstancerPrefab>();

		// Token: 0x04005513 RID: 21779
		private List<GPUInstancerPrefab> list_1 = new List<GPUInstancerPrefab>();

		// Token: 0x04005514 RID: 21780
		private Toggle toggle_0;

		// Token: 0x04005515 RID: 21781
		private Canvas canvas_0;
	}
}
