using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace ChartAndGraph
{
	// Token: 0x02000EE0 RID: 3808
	public class CharItemEffectController : MonoBehaviour
	{
		// Token: 0x1700108E RID: 4238
		// (get) Token: 0x060075A5 RID: 30117 RVA: 0x001C6C55 File Offset: 0x001C4E55
		// (set) Token: 0x060075A6 RID: 30118 RVA: 0x001C6C5D File Offset: 0x001C4E5D
		public bool Boolean_0 { get; set; }

		// Token: 0x1700108F RID: 4239
		// (get) Token: 0x060075A7 RID: 30119 RVA: 0x001C6C66 File Offset: 0x001C4E66
		// (set) Token: 0x060075A8 RID: 30120 RVA: 0x001C6C6E File Offset: 0x001C4E6E
		public bool Boolean_1 { get; set; }

		// Token: 0x17001090 RID: 4240
		// (get) Token: 0x060075A9 RID: 30121 RVA: 0x001C6C77 File Offset: 0x001C4E77
		public Transform Parent
		{
			get
			{
				if (this.transform_0 == null)
				{
					this.transform_0 = base.transform.parent;
				}
				return this.transform_0;
			}
		}

		// Token: 0x060075AA RID: 30122 RVA: 0x001C6C9E File Offset: 0x001C4E9E
		public CharItemEffectController()
		{
			this.Boolean_1 = true;
		}

		// Token: 0x060075AB RID: 30123 RVA: 0x001C6CB8 File Offset: 0x001C4EB8
		public void Start()
		{
			this.vector3_0 = base.transform.localScale;
		}

		// Token: 0x060075AC RID: 30124 RVA: 0x001C6CCB File Offset: 0x001C4ECB
		public void method_0()
		{
			this.vector3_0 = base.transform.localScale;
		}

		// Token: 0x060075AD RID: 30125 RVA: 0x00457208 File Offset: 0x00455408
		public void Update()
		{
			Transform transform = base.transform;
			if (this.Boolean_0)
			{
				transform = this.Parent;
				if (transform == null)
				{
					return;
				}
			}
			Vector3 localScale = new Vector3(1f, 1f, 1f);
			if (this.Boolean_1)
			{
				localScale = this.vector3_0;
			}
			Vector3 a = Vector3.zero;
			Quaternion lhs = Quaternion.identity;
			for (int i = 0; i < this.list_0.Count; i++)
			{
				ChartItemEffect chartItemEffect = this.list_0[i];
				if (!(chartItemEffect == null) && !(chartItemEffect.gameObject == null))
				{
					localScale.x *= chartItemEffect.Vector3_0.x;
					localScale.y *= chartItemEffect.Vector3_0.y;
					localScale.z *= chartItemEffect.Vector3_0.z;
					a += chartItemEffect.Vector3_1;
					lhs *= chartItemEffect.Quaternion_0;
				}
				else
				{
					this.list_0.RemoveAt(i);
					i--;
				}
			}
			transform.localScale = localScale;
		}

		// Token: 0x060075AE RID: 30126 RVA: 0x001C6CDE File Offset: 0x001C4EDE
		public void Unregister(ChartItemEffect effect)
		{
			this.list_0.Remove(effect);
			if (this.list_0.Count == 0)
			{
				base.enabled = false;
			}
		}

		// Token: 0x060075AF RID: 30127 RVA: 0x001C6D01 File Offset: 0x001C4F01
		public void Register(ChartItemEffect effect)
		{
			if (this.list_0.Contains(effect))
			{
				return;
			}
			if (!base.enabled)
			{
				base.enabled = true;
			}
			this.list_0.Add(effect);
		}

		// Token: 0x040064CF RID: 25807
		private List<ChartItemEffect> list_0 = new List<ChartItemEffect>();

		// Token: 0x040064D0 RID: 25808
		private Transform transform_0;

		// Token: 0x040064D1 RID: 25809
		[CompilerGenerated]
		private bool bool_0;

		// Token: 0x040064D2 RID: 25810
		[CompilerGenerated]
		private bool bool_1;

		// Token: 0x040064D3 RID: 25811
		private Vector3 vector3_0;
	}
}
