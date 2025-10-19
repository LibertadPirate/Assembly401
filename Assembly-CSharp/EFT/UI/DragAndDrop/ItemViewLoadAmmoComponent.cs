using System;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.DragAndDrop
{
	// Token: 0x0200201E RID: 8222
	public class ItemViewLoadAmmoComponent : SerializedMonoBehaviour
	{
		// Token: 0x0600FF1C RID: 65308 RVA: 0x00609B68 File Offset: 0x00607D68
		public void Show(float oneAmmoDuration, int ammoTotal, int ammoDone = 0)
		{
			base.gameObject.SetActive(true);
			if (!(this._loadMagazineLoader == null) && !(this._loadProgressSpinner == null))
			{
				this._loadMagazineLoader.gameObject.SetActive(ammoTotal > 1);
				this._loadProgressSpinner.transform.rotation = Quaternion.identity;
				this._loadProgressSpinner.Show();
				this._loadStopImage.SetActive(false);
				this.float_0 = oneAmmoDuration;
				this.double_2 = (double)(this.float_0 * (float)ammoDone);
				this.double_0 = (double)(this.float_0 * (float)ammoTotal) + this.double_2;
				this.double_1 = EFTDateTimeClass.UtcNowUnix - this.double_2;
				this.method_0().HandleExceptions();
				return;
			}
		}

		// Token: 0x0600FF1D RID: 65309 RVA: 0x00609C30 File Offset: 0x00607E30
		public Task method_0()
		{
			ItemViewLoadAmmoComponent.Struct1227 @struct;
			@struct.asyncTaskMethodBuilder_0 = AsyncTaskMethodBuilder.Create();
			@struct.itemViewLoadAmmoComponent_0 = this;
			@struct.int_0 = -1;
			@struct.asyncTaskMethodBuilder_0.Start<ItemViewLoadAmmoComponent.Struct1227>(ref @struct);
			return @struct.asyncTaskMethodBuilder_0.Task;
		}

		// Token: 0x0600FF1E RID: 65310 RVA: 0x00609C74 File Offset: 0x00607E74
		public void SetStopButtonStatus(bool active)
		{
			this._loadMagazineLoader.color = (active ? Color.red : Color.white);
			this._loadProgressSpinner.SetColor(active ? Color.red : Color.white);
			this._loadStopImage.SetActive(active);
		}

		// Token: 0x0600FF1F RID: 65311 RVA: 0x00224BC8 File Offset: 0x00222DC8
		public void Destroy()
		{
			CancellationTokenSource cancellationTokenSource = this.cancellationTokenSource_0;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			UnityEngine.Object.Destroy(base.gameObject);
		}

		// Token: 0x0400C3C5 RID: 50117
		[SerializeField]
		private Image _loadMagazineLoader;

		// Token: 0x0400C3C6 RID: 50118
		[SerializeField]
		private GameObject _loadStopImage;

		// Token: 0x0400C3C7 RID: 50119
		[SerializeField]
		private ProgressSpinner _loadProgressSpinner;

		// Token: 0x0400C3C8 RID: 50120
		private float float_0;

		// Token: 0x0400C3C9 RID: 50121
		private double double_0;

		// Token: 0x0400C3CA RID: 50122
		private double double_1;

		// Token: 0x0400C3CB RID: 50123
		private double double_2;

		// Token: 0x0400C3CC RID: 50124
		private CancellationTokenSource cancellationTokenSource_0;
	}
}
