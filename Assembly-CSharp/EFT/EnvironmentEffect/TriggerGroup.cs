using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using JetBrains.Annotations;
using UnityEngine;

namespace EFT.EnvironmentEffect
{
	// Token: 0x02001C0D RID: 7181
	public class TriggerGroup : MonoBehaviour, EnvironmentManagerBase.GInterface24
	{
		// Token: 0x0600D9C5 RID: 55749 RVA: 0x00208390 File Offset: 0x00206590
		public void OnValidate()
		{
			if (Application.isPlaying)
			{
				return;
			}
			this.Reinit();
		}

		// Token: 0x0600D9C6 RID: 55750 RVA: 0x0057E204 File Offset: 0x0057C404
		public void Awake()
		{
			if (this.Bounds.size.magnitude < Mathf.Epsilon)
			{
				this.Reinit();
			}
		}

		// Token: 0x0600D9C7 RID: 55751 RVA: 0x0057E234 File Offset: 0x0057C434
		public void Reinit()
		{
			this.Bounds = default(Bounds);
			this._childrenTriggers.Clear();
			this._childrenGroups.Clear();
			IEnumerable<IndoorTrigger> enumerable = base.gameObject.GetComponentsInChildren<IndoorTrigger>().Reverse<IndoorTrigger>();
			this._childrenGroups = base.gameObject.GetComponentsInChildren<TriggerGroup>().Where(new Func<TriggerGroup, bool>(this.method_1)).Reverse<TriggerGroup>().ToList<TriggerGroup>();
			foreach (IndoorTrigger indoorTrigger in enumerable)
			{
				this.method_0(indoorTrigger.Bounds);
				if (!(indoorTrigger.transform.parent != base.transform))
				{
					this._childrenTriggers.Add(indoorTrigger);
				}
			}
		}

		// Token: 0x0600D9C8 RID: 55752 RVA: 0x0057E304 File Offset: 0x0057C504
		[CanBeNull]
		public IndoorTrigger Check(Vector3 pos)
		{
			if (!this.Bounds.Contains(pos))
			{
				return null;
			}
			for (int i = 0; i < this._childrenGroups.Count; i++)
			{
				IndoorTrigger indoorTrigger = this._childrenGroups[i].Check(pos);
				if (indoorTrigger != null)
				{
					return indoorTrigger;
				}
			}
			for (int j = 0; j < this._childrenTriggers.Count; j++)
			{
				IndoorTrigger indoorTrigger2 = this._childrenTriggers[j].Check(pos);
				if (indoorTrigger2 != null)
				{
					return indoorTrigger2;
				}
			}
			return null;
		}

		// Token: 0x0600D9C9 RID: 55753 RVA: 0x0057E38C File Offset: 0x0057C58C
		public void method_0(Bounds bound)
		{
			if (this.Bounds.size.magnitude < Mathf.Epsilon)
			{
				this.Bounds = bound;
				return;
			}
			Vector3 min = bound.min;
			Vector3 max = bound.max;
			Vector3 b = new Vector3(Mathf.Min(min.x, this.Bounds.min.x), Mathf.Min(min.y, this.Bounds.min.y), Mathf.Min(min.z, this.Bounds.min.z));
			Vector3 a = new Vector3(Mathf.Max(max.x, this.Bounds.max.x), Mathf.Max(max.y, this.Bounds.max.y), Mathf.Max(max.z, this.Bounds.max.z));
			Vector3 center = 0.5f * (a + b);
			Vector3 size = a - b;
			this.Bounds = new Bounds(center, size);
		}

		// Token: 0x0600D9CA RID: 55754 RVA: 0x002083A0 File Offset: 0x002065A0
		public void OnDrawGizmosSelected()
		{
			Gizmos.color = new Color(0.4f, 0.2f, 0f, 0.2f);
			Gizmos.DrawCube(this.Bounds.center, this.Bounds.size);
		}

		// Token: 0x0600D9CC RID: 55756 RVA: 0x002083F9 File Offset: 0x002065F9
		[CompilerGenerated]
		public bool method_1(TriggerGroup t)
		{
			return t.transform.parent == base.transform;
		}

		// Token: 0x0400A69A RID: 42650
		[SerializeField]
		public Bounds Bounds;

		// Token: 0x0400A69B RID: 42651
		[SerializeField]
		public List<IndoorTrigger> _childrenTriggers = new List<IndoorTrigger>();

		// Token: 0x0400A69C RID: 42652
		[SerializeField]
		public List<TriggerGroup> _childrenGroups = new List<TriggerGroup>();
	}
}
