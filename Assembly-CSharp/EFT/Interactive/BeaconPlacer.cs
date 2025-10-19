using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D0F RID: 7439
	public class BeaconPlacer : MonoBehaviour
	{
		// Token: 0x1700275D RID: 10077
		// (get) Token: 0x0600E3E7 RID: 58343 RVA: 0x0020F84D File Offset: 0x0020DA4D
		// (set) Token: 0x0600E3E8 RID: 58344 RVA: 0x0020F855 File Offset: 0x0020DA55
		public bool Available { get; set; }

		// Token: 0x1700275E RID: 10078
		// (get) Token: 0x0600E3E9 RID: 58345 RVA: 0x005A29BC File Offset: 0x005A0BBC
		public BoxCollider BoxCollider_0
		{
			get
			{
				if (!this.boxCollider_0)
				{
					return this.boxCollider_0 = base.GetComponentInChildren<BoxCollider>();
				}
				return this.boxCollider_0;
			}
		}

		// Token: 0x0600E3EA RID: 58346 RVA: 0x005A29EC File Offset: 0x005A0BEC
		public void Update()
		{
			DateTime utcNow = EFTDateTimeClass.UtcNow;
			DateTime t = this.dateTime_0.AddSeconds(0.20000000298023224);
			if (!(utcNow < t) && !(utcNow == this.dateTime_0))
			{
				this.dateTime_0 = utcNow;
				this.method_0();
				return;
			}
		}

		// Token: 0x0600E3EB RID: 58347 RVA: 0x005A2A3C File Offset: 0x005A0C3C
		public void method_0()
		{
			List<PlaceItemTrigger> list = new List<PlaceItemTrigger>();
			Collider[] array = Physics.OverlapBox(this.BoxCollider_0.center + this.BoxCollider_0.transform.position, this.BoxCollider_0.size / 2f, this.BoxCollider_0.transform.rotation, LayerMask.GetMask(new string[]
			{
				"Triggers"
			}));
			for (int i = 0; i < array.Length; i++)
			{
				PlaceItemTrigger component = array[i].GetComponent<PlaceItemTrigger>();
				if (component != null)
				{
					if (!this.list_0.Contains(component))
					{
						Debug.Log("<b>BPLACER.</b> Entered add: " + component.name);
						this.list_0.Add(component);
						this.Available = true;
					}
					list.Add(component);
				}
			}
			for (int j = this.list_0.Count - 1; j >= 0; j--)
			{
				PlaceItemTrigger placeItemTrigger = this.list_0[j];
				if (!list.Contains(placeItemTrigger))
				{
					Debug.Log("<b>BPLACER.</b> Entered removed: " + placeItemTrigger.name);
					this.list_0.Remove(placeItemTrigger);
					this.Available = false;
				}
			}
		}

		// Token: 0x0400AC1D RID: 44061
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x0400AC1E RID: 44062
		private BoxCollider boxCollider_0;

		// Token: 0x0400AC1F RID: 44063
		private DateTime dateTime_0;

		// Token: 0x0400AC20 RID: 44064
		private readonly List<PlaceItemTrigger> list_0 = new List<PlaceItemTrigger>();

		// Token: 0x0400AC21 RID: 44065
		private const float float_0 = 0.2f;
	}
}
