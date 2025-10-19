using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;

namespace EFT.Hideout
{
	// Token: 0x0200138D RID: 5005
	public class AmbianceController : SerializedMonoBehaviour
	{
		// Token: 0x1700178C RID: 6028
		// (get) Token: 0x0600A008 RID: 40968 RVA: 0x001E26D3 File Offset: 0x001E08D3
		// (set) Token: 0x0600A009 RID: 40969 RVA: 0x001E26DB File Offset: 0x001E08DB
		public ELightStatus GlobalLightStatus { get; set; }

		// Token: 0x0600A00A RID: 40970 RVA: 0x004E0E34 File Offset: 0x004DF034
		public void Show(IEnumerable<AreaData> datas, bool isEnergyOn)
		{
			this.ienumerable_0 = datas;
			this.EnergySupplyChanged(isEnergyOn);
			Dictionary<EAreaType, AreaTemplate> dictionary = new Dictionary<EAreaType, AreaTemplate>();
			foreach (AreaData areaData in this.ienumerable_0)
			{
				this._audioBackground.InitArea(areaData);
				dictionary.Add(areaData.Template.Type, areaData.Template);
			}
			foreach (GInterface242 ginterface in this._ambianceObjects)
			{
				if (ginterface != null)
				{
					EAreaType areaType = ginterface.AreaType;
					if (areaType != EAreaType.NotSet && dictionary.ContainsKey(areaType))
					{
						ginterface.Init(dictionary[areaType]);
					}
				}
			}
			this._audioBackground.Play();
		}

		// Token: 0x0600A00B RID: 40971 RVA: 0x001E26E4 File Offset: 0x001E08E4
		public void EnergySupplyChanged(bool isOn)
		{
			this.method_0(isOn ? ELightStatus.Working : ELightStatus.OutOfFuel).HandleExceptions();
		}

		// Token: 0x0600A00C RID: 40972 RVA: 0x004E0F28 File Offset: 0x004DF128
		public Task method_0(ELightStatus status)
		{
			AmbianceController.Struct600 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.ambianceController_0 = this;
			@struct.status = status;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmbianceController.Struct600>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600A00D RID: 40973 RVA: 0x004E0F74 File Offset: 0x004DF174
		public Task method_1()
		{
			AmbianceController.Struct601 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.ambianceController_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<AmbianceController.Struct601>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x040082CC RID: 33484
		[SerializeField]
		private List<GInterface242> _ambianceObjects;

		// Token: 0x040082CD RID: 33485
		[SerializeField]
		private HideoutAudioBackground _audioBackground;

		// Token: 0x040082CE RID: 33486
		private IEnumerable<AreaData> ienumerable_0;

		// Token: 0x040082CF RID: 33487
		[CompilerGenerated]
		private ELightStatus elightStatus_0;
	}
}
