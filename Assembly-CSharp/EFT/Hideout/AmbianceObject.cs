using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x02001390 RID: 5008
	public abstract class AmbianceObject<T> : SerializedMonoBehaviour, GInterface242
	{
		// Token: 0x1700178E RID: 6030
		// (get) Token: 0x0600A013 RID: 40979 RVA: 0x001E2728 File Offset: 0x001E0928
		public EAreaType AreaType
		{
			get
			{
				return this._areaType;
			}
		}

		// Token: 0x0600A014 RID: 40980 RVA: 0x001E2730 File Offset: 0x001E0930
		public void Init(AreaTemplate areaTemplate)
		{
			this.dictionary_0 = areaTemplate.PowerDelays;
		}

		// Token: 0x0600A015 RID: 40981 RVA: 0x004E0FB8 File Offset: 0x004DF1B8
		public virtual bool ImmediateInteraction(ELightStatus status)
		{
			if (!this._isActive)
			{
				return false;
			}
			float probability = this.Patterns[status].Probability;
			return probability > 0f && (probability >= 100f || UnityEngine.Random.value < probability / 100f);
		}

		// Token: 0x0600A016 RID: 40982 RVA: 0x004E1004 File Offset: 0x004DF204
		public virtual Task<bool> PerformInteraction(ELightStatus status)
		{
			AmbianceObject<T>.Struct602 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder<bool>.Create();
			@struct.ambianceObject_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmbianceObject<T>.Struct602>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A017 RID: 40983 RVA: 0x001E273E File Offset: 0x001E093E
		public AmbianceObject()
		{
		}

		// Token: 0x040082D3 RID: 33491
		[SerializeField]
		private bool _isActive = true;

		// Token: 0x040082D4 RID: 33492
		[SerializeField]
		private EAreaType _areaType = EAreaType.NotSet;

		// Token: 0x040082D5 RID: 33493
		[SerializeField]
		protected Dictionary<ELightStatus, Pattern<T>> Patterns;

		// Token: 0x040082D6 RID: 33494
		private Dictionary<ELightStatus, float> dictionary_0 = new Dictionary<ELightStatus, float>();
	}
}
