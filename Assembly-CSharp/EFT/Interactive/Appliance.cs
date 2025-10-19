using System;
using System.Collections.Generic;
using Sirenix.Serialization;
using UnityEngine;

namespace EFT.Interactive
{
	// Token: 0x02001D1C RID: 7452
	public class Appliance : InteractableObject, ISerializationCallbackReceiver, ISupportsPrefabSerialization
	{
		// Token: 0x17002770 RID: 10096
		// (get) Token: 0x0600E43F RID: 58431 RVA: 0x0020FC29 File Offset: 0x0020DE29
		public string ObjectId
		{
			get
			{
				return this._objectId;
			}
		}

		// Token: 0x17002771 RID: 10097
		// (get) Token: 0x0600E440 RID: 58432 RVA: 0x0020FC31 File Offset: 0x0020DE31
		public bool Enabled
		{
			get
			{
				return this.bool_0;
			}
		}

		// Token: 0x0600E441 RID: 58433 RVA: 0x005A3DFC File Offset: 0x005A1FFC
		public void Awake()
		{
			foreach (GInterface243 ginterface in this._ambianceObjects)
			{
				if (ginterface != null)
				{
					ginterface.SetEnable(GClass2452.GetStatus(this, true));
					this.bool_0 = ginterface.Enabled;
				}
			}
		}

		// Token: 0x0600E442 RID: 58434 RVA: 0x0020FC39 File Offset: 0x0020DE39
		public void TurnOn()
		{
			this.method_1(true);
		}

		// Token: 0x0600E443 RID: 58435 RVA: 0x0020FC42 File Offset: 0x0020DE42
		public void TurnOff()
		{
			this.method_1(false);
		}

		// Token: 0x0600E444 RID: 58436 RVA: 0x005A3E68 File Offset: 0x005A2068
		public void method_1(bool value)
		{
			this.bool_0 = value;
			foreach (GInterface243 ginterface in this._ambianceObjects)
			{
				if (ginterface != null)
				{
					ginterface.SetEnable(value);
				}
			}
			GClass2452.SaveStatus(this);
			base.SetStateUpdateTime();
		}

		// Token: 0x17002772 RID: 10098
		// (get) Token: 0x0600E445 RID: 58437 RVA: 0x0020FC4B File Offset: 0x0020DE4B
		// (set) Token: 0x0600E446 RID: 58438 RVA: 0x0020FC53 File Offset: 0x0020DE53
		public SerializationData SerializationData
		{
			get
			{
				return this._serializationData;
			}
			set
			{
				this._serializationData = value;
			}
		}

		// Token: 0x0600E447 RID: 58439 RVA: 0x0020FC5C File Offset: 0x0020DE5C
		public void OnAfterDeserialize()
		{
			UnitySerializationUtility.DeserializeUnityObject(this, ref this._serializationData, null);
		}

		// Token: 0x0600E448 RID: 58440 RVA: 0x0020FC6B File Offset: 0x0020DE6B
		public void OnBeforeSerialize()
		{
			UnitySerializationUtility.SerializeUnityObject(this, ref this._serializationData, false, null);
		}

		// Token: 0x0400AC61 RID: 44129
		[SerializeField]
		private List<GInterface243> _ambianceObjects = new List<GInterface243>();

		// Token: 0x0400AC62 RID: 44130
		[SerializeField]
		private string _objectId;

		// Token: 0x0400AC63 RID: 44131
		private bool bool_0;

		// Token: 0x0400AC64 RID: 44132
		[SerializeField]
		[HideInInspector]
		private SerializationData _serializationData;
	}
}
