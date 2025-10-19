using System;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.ClientItems.ClientSpecItems
{
	// Token: 0x02001369 RID: 4969
	public class RadioTransmitterView : MonoBehaviour
	{
		// Token: 0x06009F30 RID: 40752 RVA: 0x004DE4A0 File Offset: 0x004DC6A0
		public void Initialiaze(Player player)
		{
			RadioTransmitterRecodableComponent radioTransmitterRecodableComponent;
			if (!player.RecodableItemsHandler.TryToGetRecodableComponent<RadioTransmitterRecodableComponent>(out radioTransmitterRecodableComponent))
			{
				return;
			}
			if (this.player_0 != null)
			{
				this.player_0.OnPlayerDeadOrUnspawn -= this.method_0;
			}
			this.player_0 = player;
			if (Singleton<AbstractGame>.Instance is Interface13)
			{
				((Interface13)Singleton<AbstractGame>.Instance).GetRadioTransmitterData(this.player_0.ProfileId);
			}
			RadioTransmitterHandlerClass handler = radioTransmitterRecodableComponent.Handler;
			if (this.gclass2402_0 == null)
			{
				this.gclass2402_0 = new GClass2402(this, base.transform, handler, this._greenLight, this._yellowLight, this._redLight, this._greenSoundSignal, this._yellowSoundSignal, this._redSoundSignal);
			}
			else
			{
				this.gclass2402_0.SetHandler(handler);
			}
			this.player_0.OnPlayerDeadOrUnspawn += this.method_0;
		}

		// Token: 0x06009F31 RID: 40753 RVA: 0x004DE57C File Offset: 0x004DC77C
		public void InitializeOnlyView()
		{
			this.gclass2402_0 = new GClass2402(this, base.transform, null, this._greenLight, this._yellowLight, this._redLight, this._greenSoundSignal, this._yellowSoundSignal, this._redSoundSignal);
			this.gclass2402_0.ForceSetStatus(RadioTransmitterStatus.Yellow);
		}

		// Token: 0x06009F32 RID: 40754 RVA: 0x001E1D17 File Offset: 0x001DFF17
		public void UpdateStatus(RadioTransmitterStatus transmitterStatus)
		{
			GClass2402 gclass = this.gclass2402_0;
			if (gclass == null)
			{
				return;
			}
			gclass.ForceSetStatus(transmitterStatus);
		}

		// Token: 0x06009F33 RID: 40755 RVA: 0x004DE5CC File Offset: 0x004DC7CC
		public void Disable()
		{
			if (this.player_0 != null)
			{
				this.player_0.OnPlayerDeadOrUnspawn -= this.method_0;
			}
			if (this.gclass2402_0 != null)
			{
				this.gclass2402_0.ClearData();
			}
			this.gclass2402_0 = null;
			this.player_0 = null;
		}

		// Token: 0x06009F34 RID: 40756 RVA: 0x001E1D2A File Offset: 0x001DFF2A
		public void method_0(Player player)
		{
			this.Disable();
		}

		// Token: 0x06009F35 RID: 40757 RVA: 0x001E1D32 File Offset: 0x001DFF32
		public void method_1(bool value)
		{
			this._greenLight.enabled = value;
			this._yellowLight.enabled = value;
			this._redLight.enabled = value;
		}

		// Token: 0x06009F36 RID: 40758 RVA: 0x001E1D58 File Offset: 0x001DFF58
		public void OnEnable()
		{
			if (this.gclass2402_0 != null)
			{
				this.gclass2402_0.OnEnable();
				return;
			}
			this.method_1(false);
		}

		// Token: 0x06009F37 RID: 40759 RVA: 0x001E1D75 File Offset: 0x001DFF75
		public void OnDisable()
		{
			if (this.gclass2402_0 != null)
			{
				this.gclass2402_0.OnDisable();
			}
		}

		// Token: 0x06009F38 RID: 40760 RVA: 0x001E1D8A File Offset: 0x001DFF8A
		public void OnDestroy()
		{
			if (this.gclass2402_0 != null)
			{
				this.gclass2402_0.OnDestroy();
			}
		}

		// Token: 0x0400811E RID: 33054
		[Header("Light signals")]
		[SerializeField]
		private Light _greenLight;

		// Token: 0x0400811F RID: 33055
		[SerializeField]
		private Light _yellowLight;

		// Token: 0x04008120 RID: 33056
		[SerializeField]
		private Light _redLight;

		// Token: 0x04008121 RID: 33057
		[Header("Sound signals")]
		[SerializeField]
		private AudioClip _greenSoundSignal;

		// Token: 0x04008122 RID: 33058
		[SerializeField]
		private AudioClip _yellowSoundSignal;

		// Token: 0x04008123 RID: 33059
		[SerializeField]
		private AudioClip _redSoundSignal;

		// Token: 0x04008124 RID: 33060
		private Player player_0;

		// Token: 0x04008125 RID: 33061
		private GClass2402 gclass2402_0;
	}
}
