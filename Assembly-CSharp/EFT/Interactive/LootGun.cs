using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT.CameraControl;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D20 RID: 7456
	public class LootGun : MonoBehaviour
	{
		// Token: 0x0600E458 RID: 58456 RVA: 0x005A419C File Offset: 0x005A239C
		public void Update()
		{
			if (Input.GetMouseButton(1))
			{
				this.method_0();
				return;
			}
			if (Input.GetMouseButtonDown(0))
			{
				this.method_2();
				return;
			}
			if (Input.GetKeyDown(KeyCode.C))
			{
				this.method_3();
				return;
			}
			if (!Mathf.Approximately(Input.GetAxis("Mouse ScrollWheel"), 0f))
			{
				this._force += this._forceStep * Input.GetAxis("Mouse ScrollWheel");
				this._force = Mathf.Clamp(this._force, this._forceRange.x, this._forceRange.y);
			}
		}

		// Token: 0x0600E459 RID: 58457 RVA: 0x005A4234 File Offset: 0x005A2434
		public void method_0()
		{
			RaycastHit raycastHit;
			if (Physics.Raycast(base.transform.position, base.transform.forward, out raycastHit, this._castDistance, LayerMaskClass.LootLayerMask, QueryTriggerInteraction.Collide))
			{
				LootItem componentInParent = raycastHit.collider.gameObject.GetComponentInParent<LootItem>();
				if (componentInParent == null)
				{
					Debug.LogError("No loot item on " + raycastHit.collider.gameObject.name);
					return;
				}
				this.method_1(componentInParent.Item);
			}
		}

		// Token: 0x0600E45A RID: 58458 RVA: 0x005A42BC File Offset: 0x005A24BC
		public void method_1(Item item)
		{
			if (this.item_0 == item)
			{
				return;
			}
			this.item_0 = item;
			if (this.item_0 == item)
			{
				return;
			}
			this.item_0 = item;
			if (this.gameObject_0 != null)
			{
				this.gameObject_0 = Singleton<PoolManagerClass>.Instance.CreateLootPrefab(this.item_0, ECameraType.Default, null);
			}
			this.gameObject_0.SetActive(true);
			this.gameObject_0.transform.parent = base.transform;
			this.gameObject_0.transform.localRotation = Quaternion.identity;
			Collider[] componentsInChildren = this.gameObject_0.GetComponentsInChildren<Collider>(true);
			Collider[] array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = true;
			}
			Bounds totalBounds = componentsInChildren.GetTotalBounds();
			array = componentsInChildren;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].enabled = false;
			}
			this.gameObject_0.transform.localPosition = this._localStartPoint + new Vector3(0f, totalBounds.extents.y, 0f) * this._boundsMult;
		}

		// Token: 0x0600E45B RID: 58459 RVA: 0x005A43D0 File Offset: 0x005A25D0
		public void method_2()
		{
			if (this.item_0 == null)
			{
				return;
			}
			Vector3 angularVelocity = new Vector3(UnityEngine.Random.Range(-3f, 3f), UnityEngine.Random.Range(-3f, 3f), 2f * Mathf.Sign((float)UnityEngine.Random.Range(-1, 2)));
			Item item = this.item_0.CloneItem(null);
			LootItem item2 = Singleton<GameWorld>.Instance.ThrowItem(item, null, base.transform.TransformPoint(this._localStartPoint), Quaternion.identity, base.transform.forward * this._force, angularVelocity, true, true, 0f);
			this.list_0.Add(item2);
		}

		// Token: 0x0600E45C RID: 58460 RVA: 0x005A4478 File Offset: 0x005A2678
		public void method_3()
		{
			foreach (LootItem loot in this.list_0)
			{
				Singleton<GameWorld>.Instance.DestroyLoot(loot);
			}
			this.list_0.Clear();
		}

		// Token: 0x0400AC76 RID: 44150
		[SerializeField]
		private float _castDistance = 50f;

		// Token: 0x0400AC77 RID: 44151
		[SerializeField]
		private Vector3 _localStartPoint = new Vector3(0f, 0.1f, 0.5f);

		// Token: 0x0400AC78 RID: 44152
		[SerializeField]
		private float _boundsMult = 1f;

		// Token: 0x0400AC79 RID: 44153
		[SerializeField]
		private float _force = 2f;

		// Token: 0x0400AC7A RID: 44154
		[SerializeField]
		private Vector2 _forceRange = new Vector2(0.1f, 50f);

		// Token: 0x0400AC7B RID: 44155
		[SerializeField]
		private float _forceStep = 5f;

		// Token: 0x0400AC7C RID: 44156
		private Item item_0;

		// Token: 0x0400AC7D RID: 44157
		private GameObject gameObject_0;

		// Token: 0x0400AC7E RID: 44158
		private List<LootItem> list_0 = new List<LootItem>();
	}
}
