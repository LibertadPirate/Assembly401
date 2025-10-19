using System;
using System.Collections.Generic;
using UnityEngine;

namespace GPUInstancer
{
	// Token: 0x02000C69 RID: 3177
	public class GPUInstancerModificationCollider : MonoBehaviour
	{
		// Token: 0x06006279 RID: 25209 RVA: 0x00412F28 File Offset: 0x00411128
		public void Awake()
		{
			this.list_0 = new List<GPUInstancerPrefab>();
			this.collider_0 = base.GetComponent<Collider>();
			if (this.prefabManager == null)
			{
				this.prefabManager = UnityEngine.Object.FindObjectOfType<GPUInstancerPrefabManager>();
			}
			if (this.prefabManager != null)
			{
				this.prefabManager.AddModificationCollider(this);
				return;
			}
			Debug.LogWarning("GPUInstancerModificationCollider does not have a GPUInstancerPrefabManager defined.");
		}

		// Token: 0x0600627A RID: 25210 RVA: 0x00412F8C File Offset: 0x0041118C
		public void Update()
		{
			if (this.prefabManager != null && this.prefabManager.isActiveAndEnabled)
			{
				for (int i = 0; i < this.list_0.Count; i++)
				{
					if (!this.IsInsideCollider(this.list_0[i]))
					{
						Rigidbody component = this.list_0[i].GetComponent<Rigidbody>();
						if (!(component != null) || component.IsSleeping())
						{
							GClass1257.EnableInstancingForInstance(this.prefabManager, this.list_0[i], true);
							this.list_0.Remove(this.list_0[i]);
							i--;
						}
					}
					else if (this.list_0[i].state != PrefabInstancingState.Disabled)
					{
						this.prefabManager.DisableIntancingForInstance(this.list_0[i], true);
					}
				}
			}
		}

		// Token: 0x0600627B RID: 25211 RVA: 0x00413070 File Offset: 0x00411270
		public void OnTriggerEnter(Collider collider)
		{
			if (this.prefabManager != null && this.prefabManager.isActiveAndEnabled && collider.gameObject)
			{
				GPUInstancerPrefab component = collider.gameObject.GetComponent<GPUInstancerPrefab>();
				if (component != null && component.prefabPrototype.enableRuntimeModifications && component.state != PrefabInstancingState.Disabled)
				{
					this.prefabManager.DisableIntancingForInstance(component, true);
					this.list_0.Add(component);
				}
			}
		}

		// Token: 0x0600627C RID: 25212 RVA: 0x004130EC File Offset: 0x004112EC
		public bool IsInsideCollider(GPUInstancerPrefab prefabInstance)
		{
			Collider component = prefabInstance.GetComponent<Collider>();
			return !(component == null) && this.collider_0.bounds.Intersects(component.bounds);
		}

		// Token: 0x0600627D RID: 25213 RVA: 0x001B9957 File Offset: 0x001B7B57
		public void AddEnteredInstance(GPUInstancerPrefab prefabInstance)
		{
			this.list_0.Add(prefabInstance);
		}

		// Token: 0x0600627E RID: 25214 RVA: 0x001B9965 File Offset: 0x001B7B65
		public int GetEnteredInstanceCount()
		{
			return this.list_0.Count;
		}

		// Token: 0x040057D5 RID: 22485
		public GPUInstancerPrefabManager prefabManager;

		// Token: 0x040057D6 RID: 22486
		private List<GPUInstancerPrefab> list_0;

		// Token: 0x040057D7 RID: 22487
		private Collider collider_0;
	}
}
